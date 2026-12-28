"""Validate the old relay and new geometry together, including the swept rail vehicle."""
import json, struct, math
from pathlib import Path
import numpy as np
out=Path(__file__).resolve().parents[1]/'Assets/Resources'
M={};entries=[]
def meshpack(stem):
 layout=json.loads((out/(stem+'_layout.json')).read_text())
 with open(out/(stem+'.bytes'),'rb') as f:
  def read():return struct.unpack('<i',f.read(4))[0]
  assert read()==len(layout['items'])
  for n,q in enumerate(layout['items']):
   assert n==q['id'] and q['name'] not in M
   v=np.fromfile(f,'<f4',11*read()).reshape(-1,11)
   assert np.isfinite(v).all()
   ids=[]
   for _ in range(read()):
    m=read();tri=np.fromfile(f,'<i4',read()).reshape(-1,3)
    assert tri.min()>=0 and tri.max()<len(v)
    ids.append(tri)
   t=v[np.concatenate(ids),:3]
   M[q['name']]=t
   if q['group']!='template':entries.append((q['name'],q['group'],t+q['p']))
  assert not f.read()
 for obj in layout['instances']:
  name=obj['name']
  if stem=='relay' and not (name.startswith('basalt') and obj['p'][2]>=4980):continue
  a=math.radians(obj['yaw']);u=math.cos(a);s=math.sin(a)
  t=(M[name]*obj['s'])@np.array([[u,0,-s],[0,1,0],[s,0,u]])+obj['p']
  entries.append((name,'solid' if stem=='relay' else 'instance',t))
 print(stem,len(layout['items']),'nodes',len(layout['instances']),'instances')
meshpack('reach');meshpack('relay');meshpack('crossing')
# One walk point every 10 cm. Conservative per-face AABBs can overestimate the edge of a rotated beam.
def path(points):
 return np.concatenate([np.linspace(a,b,math.ceil(np.linalg.norm(np.subtract(b,a))*10)+1) for a,b in zip(points,points[1:])])
def clear(walk,h,opened,kind='foot'):
 for name,g,t in entries:
  if name=='rampart0':continue
  if kind=='foot' and g!='solid':continue
  if kind=='walkway' and name not in ('line.fracture','line.pier','line.walkway'):continue
  if opened and 'curtain' in name:t=t+[(-1 if name.endswith('A') else 1)*2.63,0,0]
  if t[:,:,2].max()+.31<walk[:,1].min() or t[:,:,2].min()-.31>walk[:,1].max():continue
  lo=t.min(1);hi=t.max(1)
  ix=(lo[:,1]<h+1.63)&(hi[:,1]>h+.126)
  lo=lo[ix][:,[0,2]]-.235;hi=hi[ix][:,[0,2]]+.235
  for a,b in zip(lo,hi):
   if a[0]>walk[:,0].max() or b[0]<walk[:,0].min():continue
   hit=walk[(walk[:,0]>=a[0])&(walk[:,0]<=b[0])&(walk[:,1]>=a[1])&(walk[:,1]<=b[1])]
   assert not len(hit),(name,hit[0],a,b)
for j in [-1,1]:
 clear(path([(0,5093),(0,5084),(3.6*j,5082),(3.6*j,5076),(0,5062)]),4,False)
 clear(path([(0,5052),(25*j,5055),(31*j,5084),(31*j,5110),(0,5171),(0,5174)]),4,False)
clear(path([(0,5174),(0,5183)]),4,True)
print('North arch, doors, desk and both routes around the dome OK')
clear(path([(0,6006),(0,7066),(2.4,7080),(-2.38,7103),(-2.38,7173),(2.97,7176.7),(2.97,7182),(2.4,7199)]),0,True)
clear(path([(2.78,7840),(2.78,7849)]),-.09,True,'walkway')
print('Access to shuttle and route along the maintenance ledge OK')
# Bound the car, lever, rear railing and three actors with a conservative 4.98 m x 3.15 m prism.
def overlap(t,low,high):
 # Triangle intersection with the box in cross-section (2D separating axis test).
 t=t[:,:,:2]
 good=((t.max(1)>low)&(t.min(1)<high)).all(1)
 t=t[good]-.5*(high+low)
 half=.5*(high-low)
 for i in range(3):
  n=(t[:,i,:]-t[:,(i+1)%3,:])[:,::-1]*[1,-1]
  extent=np.abs(n)@half
  proj=np.sum(t*n[:,None,:],axis=2)
  good=(proj.min(1)<=extent)&(proj.max(1)>=-extent)
  t=t[good]
 return len(t)
car=M['line.car'].reshape(-1,3)
print('Body bounds',car.min(0),car.max(0))
assert abs(car[:,0]).max()<2.49 and car[:,1].min()>-1.12
box=(np.array([4.01,-.91]),np.array([8.99,2.24]))
for name,g,t in entries:
 if not name.startswith('line.') or name in ['line.car','line.idle','line.lever','line.block']:continue
 if t[:,:,2].max()<7195 or t[:,:,2].min()>8505:continue
 t=t[(t[:,:,2].min(1)<=8505)&(t[:,:,2].max(1)>=7195)]
 assert not overlap(t,*box),name
block=M['line.block']
assert overlap(block+[6.5,-.12,7851.6],*box)>0
assert not overlap(block*.054+[13.22,-1.29,7853.6],*box)
print('4.98 m shuttle envelope blocked before shrink, clear past beam and through the full 1,300 m afterward')
names=set(i['name'] for i in json.loads((out/'crossing_layout.json').read_text())['items'])
import re
for cs in (out.parent/'Scripts').glob('Line*.cs'):
 for key in re.findall(r'Part\("([^"]+)"\)',cs.read_text()):assert 'line.'+key in names,key
