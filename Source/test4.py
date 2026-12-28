"""Check the Blender bake, stage geometry, traversal and unique Unity resource IDs."""
import struct,math,json,numpy as np
from pathlib import Path
root=Path(__file__).resolve().parents[1]
a=root/'Assets/Resources'
paths=[p.relative_to(a).with_suffix('') for p in a.rglob('*') if p.is_file() and p.suffix!='.meta']
assert len(paths)==len(set(paths))
def n():return struct.unpack('<i',f.read(4))[0]
def name():return f.read(struct.unpack('<H',f.read(2))[0]).decode()
def geo(v,idx):
 assert np.isfinite(v).all() and np.min(idx)>=0 and np.max(idx)<len(v) and len(idx)%3==0
f=(a/'passage.bytes').open('rb')
assert n()==404
cnt,frames,rate=n(),n(),n()
assert cnt==54 and frames==240 and rate==24
labels=[]
for _ in range(cnt):
 labels.append(name());name()
 nv=n()
 if nv:geo(np.fromfile(f,'f',nv*3).reshape(-1,3),np.fromfile(f,'i',n()))
sample=np.fromfile(f,'f').reshape(frames,cnt,11)
assert np.isfinite(sample).all() and labels[0]=='Адриан' and labels[8]=='Камера заклинания'
assert [x[9:] for x in labels[1:8]]==['body','head','armL','armR','legL','legR','gear']
mana=sample[:,labels.index('Сгусток маны')]
assert mana[0,7]<.01 and mana[160,7]>1 and mana[-1,7]<.01
assert np.linalg.norm(mana[-1,:3]-sample[-1,labels.index("Портал между сушами"),:3])<.01
assert np.linalg.norm(sample[0,8,:3]-sample[120,8,:3])>.45
print('PASS: Blender, 54 tracks x 240 samples, joints, animated camera, orb arrives inside gate')
info=json.loads((a/'valley_layout.json').read_text())['items']
f=(a/'valley.bytes').open('rb');assert n()==len(info)
boxes=[]
for i,o in enumerate(info):
 assert o['id']==i
 v=np.fromfile(f,'f',n()*11).reshape(-1,11)
 for j in range(n()):
  m=n()
  geo(v,np.fromfile(f,'i',n()))
 if o['group']=='house' or o['name']=='rock':
  c=(v[:,:3].min(0)+v[:,:3].max(0))/2+o['p']
  boxes.append((c[0],c[2],1.09 if o['name']=='rock' else 2.82,.87 if o['name']=='rock' else 2.75))
assert not f.read()
for key in ['bodyD','neck','tail','headD','wing1','wing-1','eyes','jaw','scar','dam','cart','wheel','sheep0','sheep1','sheep2','slab0','slab1','slab2','torch','fire']:
 assert sum(o['name']==key for o in info)==1
def free(x,z):
 return not any(abs(x-i)<w+.24 and abs(z-j)<d+.24 for i,j,w,d in boxes)
targets=[(0,1),(3.15,24),(-5.52,58.66),(-5.3,94),(5,99),(-4.3,110),(4.2,108.5),(0,144),(-1.5,155.37),(-1.88,151.46),(-4,149),(4.5,153),(-3.63,149.26)]
for (x,z),(u,v) in zip(targets,targets[1:]):
 for t in np.arange(0,1.0001,.0025):
  p=x+(u-x)*t;q=z+(v-z)*t
  if x==-1.88 and u==-4:
   p+=1.19*math.sin(t*math.pi)
   q+=.55*math.sin(2*math.pi*t)
  assert free(p,q),(p,q)
print("PASS: all IV meshes and obstacles, 12 navigable connections in the fields, villages and arena")
