"""Geometric regression test on the actual bytes loaded by Reach.cs."""
import json, math, numpy as np, struct
from pathlib import Path
out=Path(__file__).resolve().parents[1]/'Assets/Resources'
layout=json.loads((out/'reach_layout.json').read_text())
land=np.fromfile(out/'profile.bytes','<f4').reshape(-1,44)
assert land.shape==(3101,44) and np.isfinite(land).all()
items=layout['items'];meshes={};world=[]
def mesh(name,v,faces,p,group):
 if name=='dais':p=[0,77.025,2304]
 world.append((name,v+p,faces,group))
with (out/'reach.bytes').open('rb') as stream:
 def n():return struct.unpack('<i',stream.read(4))[0]
 assert n()==len(items)
 for k,it in enumerate(items):
  name=it['name']
  assert it['id']==k and name not in meshes
  v=np.fromfile(stream,'<f4',11*n()).reshape(-1,11)
  assert np.isfinite(v).all()
  indices=[]
  for _ in range(n()):
   m=n();ids=np.fromfile(stream,'<i4',n()).reshape(-1,3)
   assert ids.min()>=0 and ids.max()<len(v)
   indices.append(ids)
  f=np.concatenate(indices)
  meshes[name]=(v[:,:3],f)
  if it['group']!='template':mesh(name,v[:,:3],f,it['p'],it['group'])
 assert not stream.read()
for it in layout['instances']:
 name=it['name'];v,f=meshes[name]
 if not (name.startswith('basalt') or name=='pylon'):continue
 a=math.radians(it['yaw']);c,s=math.cos(a),math.sin(a)
 mesh(name,(v*it['s'])@np.array([[c,0,-s],[0,1,0],[s,0,c]]),f,it['p'],'solid')
for name in ['dais','ring','fall','arrow','lens','lid','led','case','bars','gems','seals','chart','pouch','bread','pass0','pass1','pass2']:assert name in meshes
t=json.loads((out/'valley_layout.json').read_text())['items']
for name in ['scar','neck','headD','jaw','eyes','wing-1','wing1','tail']:assert any(e['name']==name and e['group'] in ('drake','face') for e in t)
print(len(items),'unique meshes,',len(layout['instances']),'instances. All vertex, index, pivot and resource checks passed.')
def p(z,dx=0,h=0):return np.array([land[z,0]+dx,land[z,23]+h,z])
def trace(a,b,skip):
 d=b-a;hits=[]
 for name,v,f,g in world:
  if name in skip or g=='prop' or np.any(v.min(0)>np.maximum(a,b)) or np.any(v.max(0)<np.minimum(a,b)):continue
  tri=v[f];v0=tri[:,0];e1=tri[:,1]-v0;e2=tri[:,2]-v0
  h=np.cross(d,e2);dot=lambda u,v:np.einsum('ij,ij->i',u,v)
  det=dot(e1,h);good=np.abs(det)>1e-8;det[~good]=1
  u=dot(a-v0,h)/det;q=np.cross(a-v0,e1);t=dot(e2,q)/det;w=q@d/det
  ok=good&(u>=0)&(w>=0)&(u+w<=1)&(t>.0001)&(t<.9999)
  if np.any(ok):hits.append((round(float(min(t[ok])),4),name))
 return sorted(hits)
# Conservative envelope of each obstacle triangle against a continuous chain of player capsules.
issues=[]
for branch in [0,1]:
 z=np.arange(43,3045.01,.10)
 z=z[(z<2299.46)|(z>2308.26)]
 if branch:z=z[z<1721]
 grid=np.arange(3101);x=np.interp(z,grid,land[:,0]+branch*land[:,2]);y=np.interp(z,grid,land[:,23])
 for name,v,f,g in world:
  if (g not in ['solid','building'] and name!='dais') or v[:,2].min()>3046:continue
  lo=v.min(0);hi=v.max(0)
  a,b=np.searchsorted(z,(lo[2]-.32,hi[2]+.32))
  if a>=b or lo[0]>max(x[a:b])+.32 or hi[0]<min(x[a:b])-.32 or min(y[a:b])>hi[1] or max(y[a:b])+1.73<lo[1]:continue
  vv=v[f];mn=vv.min(1)-.32;mx=vv.max(1)+.32
  for j in range(a,b):
   if np.any((mn[:,0]<x[j])&(mx[:,0]>x[j])&(mn[:,2]<z[j])&(mx[:,2]>z[j])&(mn[:,1]<y[j]+1.39)&(mx[:,1]>y[j]+.36)):
    issues.append((name,round(z[j],1),branch));break
print('Potential obstacles near main and secondary paths:',issues)
assert not issues,issues
for label,a,b,skip in [('field',p(338,land[342,2]+land[342,0]-land[338,0]+4,2.23),p(346,land[342,2]+land[342,0]-land[346,0]+8,1.3),[]),('road',p(976,land[983,2]+land[983,0]-land[976,0]-4,3.69),p(983,land[983,2]+3.5,1.63),[]),('view',p(1495,land[1494,2]+land[1494,0]-land[1495,0],29),p(1796,-16,12),['tower']),('tower',p(1751,12,5),p(1796,-15,12),['tower']),('water',p(2172,1,2.59),p(2203,4,5.5),['fall']),('arrow',p(2324,0,2.84),p(2337,0,4),['arrow']),('scanner',p(2857,0,4.46),np.array([0,58,3640]),['ring']),('descent',p(3044,0,4.46),np.array([0,58,3640]),['ring'])]:
 hits=trace(a,b,skip)
 print(label,'occluders:',hits[:4]);issues+=hits
assert not issues
