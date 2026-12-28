"""Geometry and route checks using packaged resources."""
from road_data import *
def read(file):
 with (out/file).open('rb') as f:
  def i():return struct.unpack('<i',f.read(4))[0]
  assert i()==101
  names=set();N=0
  for _ in range(i()):
   name=f.read(i()).decode();assert name not in names;names.add(name)
   n,t,c=i(),i(),i()
   colors=np.fromfile(f,'u1',n*3)
   assert colors.max()>0
   ix=np.fromfile(f,'<u2',t);assert ix.max()<n and len(ix)%3==0
   if c:
    assert c==4
    for j in range(c):
     frames=i()
     v=np.fromfile(f,'<i2',frames*n*3).reshape(-1,n,3)/1800
     assert frames>=9 and np.abs(v).max()<16
     N+=frames
     if j==1:
      assert np.max(np.ptp(v,axis=0))>.001
      print(name,'walk frames',frames,'dimensions',np.round(np.ptp(v[0],axis=0),2))
   else:
    v=np.fromfile(f,'<f4',n*3).reshape(-1,3)
    assert np.isfinite(v).all() and np.all(np.ptp(v,axis=0)>.001)
  assert not f.read()
  print(file,len(names),'models',N,'animation frames')
  return names
trees=read('grove.bytes')
assert read('ages.bytes')=={'Apatosaurus','Triceratops'}
for key in 'Cinder0 Cinder10 Fir3 Peak5 Lodge2 Shell2 Crop1 Tent'.split():assert key in trees
m=json.load(open(out/'grove_map.json'))['trees'];assert len(m)>5000
gap=1e6
for it in m:
 x,s=it['x'],it['s'];dx=x-P[s,0]
 assert abs(dx)<P[s,1]-2 and 4136<=s<=4972
 for d in range(s-4,s+5):
  a=x-P[d,0]
  gap=min(gap,math.hypot(min(abs(a),abs(a-P[d,2])),s-d))
assert gap>2
print(len(m),'charred trunks. Minimum distance to main/split samples in metres:',round(gap,2))
a=json.loads((out/'errands.json').read_text())['jobs'];dist=[]
for i,j in enumerate(a):
 pts=[]
 for t in j['steps']:
  x=t['x'];s=t['z']
  if i in (1,2):
   x+=P[s,0]+(P[s,2] if t['action'].startswith('spur') else 0)
   assert abs(x-P[s,0])<P[s,1]-.3
  if i>=4:assert abs(x)<=848 and abs(s)<=848
  pts.append((x,s))
 size=sum(math.dist(u,v) for u,v in zip(pts,pts[1:]))
 dist.append(size)
 print(j['title'],len(pts),'steps',round(size),'m between nominal goals')
assert len(a)==9 and min(dist[4:8])>1300 and min(dist[1:4])>900
print('Era chains in order, no shortcuts:',round(sum(dist[4:8])),'m')
# Trace the actual distant relay against the geometry from both original and extended profiles.
base=(Path(__file__).with_name('test_north.py')).read_text()
exec(base.split('for it in layout')[0])
world[:]=[it for it in world if it[0] not in ('basin','ring','ruins') and not it[0].startswith('skeleton')]
meshes.clear()
items=json.load(open(out/'relay_layout.json'))['items']
exec(base[base.index('with (out/'):base.index('for it in layout')].replace('reach.bytes','relay.bytes'))
exec(base[base.index('def p(z'):base.index('# Conservative')])
for s in [2857,3044]:
 hits=trace(p(s,0,4.46),np.array([0,16,5080]),['canopy']);print('view',s,'occluders',hits);assert not hits
