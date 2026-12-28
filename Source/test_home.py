"""Offline regression for the packed Unity model and opening cameras."""
from pathlib import Path
import numpy as np,struct,json
p=Path(__file__).resolve().parents[1]/'Assets'/'Resources'/'Millennium'
def part(f,width):
 n,idx=struct.unpack('<ii',f.read(8))
 v=np.fromfile(f,'<f4',n*width).reshape(n,width)
 t=np.fromfile(f,'<i4',idx).reshape(-1,3)
 assert t.min()>=0 and t.max()<n and np.isfinite(v).all()
 return v[t,:3]
with (p/'house.bytes').open('rb') as stream:
 assert stream.read(4)==b'MIL1'
 ground=part(stream,3);walls=part(stream,3)
 finishes=json.loads((p/'finishes.json').read_text())['items']
 assert len(finishes)==struct.unpack('<i',stream.read(4))[0]
 for item in finishes:
  if item['texture']:assert (p/(item['texture']+'.jpg')).is_file()
 tris=np.vstack([part(stream,8) for item in finishes])
 assert stream.read()==b''
print(len(finishes),'finishes,',len(tris),'visual triangles,',len(ground),'ground faces,',len(walls),'solid faces')
print('Bounds',tris.min((0,1)),tris.max((0,1)))
assert tris[:,:,2].max()<-.5 and tris[:,:,2].min()>-25.27
assert abs(tris[:,:,0]).max()<17.7
def cross(a,b):return a[...,0]*b[...,1]-a[...,1]*b[...,0]
a=ground[:,0,::2]
u=ground[:,1,::2]-a
v=ground[:,2,::2]-a
d=cross(u,v)
def height(x,z):
 sub=np.array([x,z])-a
 c=cross(sub,v)/d;e=cross(u,sub)/d
 matches=np.flatnonzero((c>=-.0001)&(e>=-.0001)&(c+e<=1.0001))
 return float(ground[matches[0],0,1]) if len(matches) else 0
wl,wh=walls.min(1),walls.max(1)
def clear(x,z,r=.24):
 h=height(x,z)
 # Project the candidate wall faces at body height, including their edges.
 t=walls[(wh[:,1]>h+.10)&(wl[:,1]<h+1.67)&(wh[:,0]>x-r)&(wl[:,0]<x+r)&(wh[:,2]>z-r)&(wl[:,2]<z+r)]
 if not len(t):return True
 q=t[:,:,::2]-np.array([x,z])
 edge=np.roll(q,-1,axis=1)-q
 d=cross(q,edge)
 if np.any((d>0).all(1)|(d<0).all(1)):return False
 w=np.clip(-np.sum(q*edge,2)/np.maximum(np.sum(edge*edge,2),1e-10),0,1)
 return np.min(np.linalg.norm(q+edge*w[:,:,None],axis=2))>r
for x,z in [(0,-16.16),(-2.22,-14.87),(2.22,-14.87)]:
 print('Actor',x,z,'floor',height(x,z),'clear',clear(x,z))
 assert abs(height(x,z)-.576)<.001 and clear(x,z)
def view(start,end):
 a=np.array(start);dir=np.array(end)-a
 f=tris[(tris.max(1)>=np.minimum(a,end)).all(1)&(tris.min(1)<=np.maximum(a,end)).all(1)]
 e=f[:,1]-f[:,0];w=f[:,2]-f[:,0];q=a-f[:,0];c=np.cross(dir,w)
 dot=lambda x,y:np.sum(x*y,axis=1)
 det=dot(e,c)
 det[abs(det)<1e-9]=np.nan
 u=dot(q,c)/det;v=dot(dir,np.cross(q,e))/det;t=dot(w,np.cross(q,e))/det
 mask=(u>=0)&(v>=0)&(u+v<1)&(t>0)&(t<.998)
 assert not mask.any(),(start,end,t[mask])
for end in [(0,2.2,-16.16),(-2.22,2.2,-14.87),(2.22,2.2,-14.87),(.63,1.55,-14.72),(0,1.32,-14.7)]:
 view((.35,2.81,-10.94),end)
for end in [(-.60,1.388,-14.7),(0,1.32,-14.7),(.63,1.55,-14.72)]:
 view((.95,2.22,-13.28),end)
print('Wide shot and table close-up unobstructed')
for x in (-7.2,6.69):
 path=[(x,z) for z in np.arange(-5.4,1.01,.035)]
 heights=np.array([height(*s) for s in path])
 print('Stairs',x,sorted(set(np.round(heights,3))))
 assert abs(heights[0]-.55)<.03 and np.abs(np.diff(heights)).max()<.17
 path.extend([(np.sign(x)*k,1) for k in np.arange(3,abs(x),.05)])
 path.extend([(np.sign(x)*3,k) for k in np.arange(1,9,.05)])
 blocked=[s for s in path if not clear(*s)]
 assert not blocked,blocked[:5]
print('Both staircases connect to the square')
