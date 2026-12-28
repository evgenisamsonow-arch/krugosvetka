import numpy as np, json, math, struct
from pathlib import Path
from collections import Counter
out=Path(__file__).resolve().parents[1]/'Assets/Resources'
def library():
 models={}
 with open(out/'road.bytes','rb') as f:
  def i():return struct.unpack('<i',f.read(4))[0]
  assert i()==101
  for _ in range(i()):
   name=f.read(i()).decode()
   n,t,c=i(),i(),i()
   color=np.sqrt(np.fromfile(f,'u1',n*3).reshape(-1,3)/255.)
   faces=np.fromfile(f,'<u2',t).reshape(-1,3)
   assert faces.max()<n and n<65534
   anim=[np.fromfile(f,'<i2',i()*n*3).reshape(-1,n,3)/4000 for _ in range(c)]
   v=anim[0][0] if c else np.fromfile(f,'<f4',n*3).reshape(-1,3)
   assert np.isfinite(v).all() and all(np.ptp(a,axis=0).max()>.04 for a in anim)
   models[name]=v,faces,color,anim
  assert not f.read()
 return models
def forest():
 p=out
 items=json.load(open(p/'layout.json'))['items']
 trail=next(i['id'] for i in items if i['name']=='Тропа')
 with open(p/'world.bytes','rb') as f:
  def n():return struct.unpack('<i',f.read(4))[0]
  for j in range(n()):
   v=np.fromfile(f,'<f4',n()*11).reshape(-1,11)
   if j==trail:
    pts=v[:,:3].reshape(-1,2,3).mean(axis=1)
    return np.split(pts,np.where(np.diff(pts[:,2])<0)[0]+1)
   for k in range(n()):n();f.seek(n()*4,1)
P=np.vstack([np.fromfile(out/(k+'profile.bytes'),'<f4').reshape(-1,44) for k in ('','relay_')])
arms=forest()
def routes(z):
 if z<460:
  if 355<z<461:return [-32,32],3
  return [0],3.65
 if z<900:return [float(np.interp(z,q[:,2],q[:,0])) for q in arms if q[0,2]<=z<=q[-1,2]] or [0],1.9
 if z<3000:return [0],7.3
 d=z-3000
 if d<4975:
  a,b,c=P[max(0,min(round(d),5240)),:3]
  return [a,a+c],(1.32 if b<11 else 3.3)
 if d<5240:return [0,-31,31],5
 if d<5701:return [center(d)],1
 if d<7060:return [0],1.44
 if d<7221:return [0,2.4,6.5],3.2
 return [6.5],3.08
def center(d):
 k=d-5400
 return 8*(1-math.cos((k-25)*math.pi/55))*(1 if k<135 else -1) if 25<=k<=245 else 0
def bounds(rec,models):
 v=models[rec['name']][0]
 a=np.radians(rec['yaw']);u,s=np.cos(a),np.sin(a)
 w,h=np.max(abs(v[:,[0,2]]),0)*rec['scale']
 return abs(w*u)+abs(h*s),abs(w*s)+abs(h*u)
def clear(x,z,w,h):
 for q in np.linspace(z-h-.35,z+h+.35,int(8*h+5)):
  via,free=routes(q)
  if any(abs(x-a)<w+free for a in via):return False
  d=q-3000
  if 0<d<4975:
   a,b=P[round(d),:2]
   if abs(x-a)+w>b-.35:return False
 return True
