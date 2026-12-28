from pathlib import Path
import numpy as np,struct,json
p=Path(__file__).resolve().parents[1]/'Assets/Resources'
f=open(p/'world.bytes','rb')
def n():return struct.unpack('<i',f.read(4))[0]
items=json.load(open(p/'layout.json'))['items']
trail=next(i['id'] for i in items if i['name']=='Тропа')
boxes=[]
for j in range(n()):
 v=np.fromfile(f,'<f4',n()*11).reshape(-1,11)
 if j==trail:points=v[:,:3].reshape(-1,2,3).mean(axis=1)
 assert np.isfinite(v).all()
 lo,hi=v[:,:3].min(axis=0),v[:,:3].max(axis=0)
 boxes.append((lo,hi))
 for i in range(n()):
  k=n();a=np.fromfile(f,'<i4',n())
  assert a.max(initial=0)<len(v)
assert not f.read()
items=json.load(open(p/'layout.json'))['items']
X=np.arange(-40,40,.125)
Z=np.arange(10,655,.125)
valid=np.ones((len(Z),len(X)),bool)
for o in items:
 if o['group']!='map':continue
 x,y,z=o['p'];key=o['name']
 if key.startswith(('house','stall','fountain','Лавка')):
  lo,hi=boxes[o['id']]
  a,b=lo*o['s'],hi*o['s']
  angle=2*np.arctan2(o['r'][1],o['r'][3])
  size=np.abs([np.cos(angle),np.sin(angle)])
  w,h=((b-a)[[0,2]]/2)
  w,h=w*size[0]+h*size[1]+.3,w*size[1]+h*size[0]+.3
 elif key.startswith(('oak','pine','Могучий лес','Валун')):w=h=.6
 else:continue
 valid[np.ix_(np.abs(Z-z)<h,np.abs(X-x)<w)]=False
center=np.maximum(0,np.minimum(32,np.minimum((Z-360)*4.5,(464-Z)*1.6)))+np.clip((6-np.abs(Z-356))*1.3,0,3.25)
# Test the actual trail mesh. A reverse depth jump begins the other arm.
z=points[:,2]
arms=np.split(points,np.where(np.diff(z)<0)[0]+1)
assert len(arms)==3
def road(arm,a,b):
 pts=arm[(arm[:,2]>=a)&(arm[:,2]<=b)]
 return np.interp(Z,pts[:,2],pts[:,0])
from itertools import product
for i,j in product([0,1],repeat=2):
 line=center.copy()
 for a,b,idx in [(480,539,i),(539,601,j+1)]:
  take=(Z>=a)&(Z<=b)
  line[take]=road(arms[idx],a,b)[take]
  assert np.max(np.abs(line[take]))>9
 assert np.max(np.abs(np.diff(line)))<.6
 col=np.rint((line+40)*8).astype(int)
 mask=valid[np.arange(len(Z)),col]
 print('choices',i,j,'blocked',Z[~mask][:10])
 assert mask.all()
for group,parts in [('Гром','body head armL armR legL legR'),('Ворон','body head left right')]:
 models=[i for i in items if i['group']==group]
 assert sorted(i['name'] for i in models)==sorted(parts.split())
 if group=='Гром':
  top=max(o['p'][1]+boxes[o['id']][1][1] for o in models)
  bottom=min(o['p'][1]+boxes[o['id']][0][1] for o in models)
  print('height',top-bottom)
  assert abs(top-bottom-2.5)<.001
