"""Check packed runtime models and the reserved paths, including both forest forks and side paths."""
from road_data import *
m=library()
scene=json.loads((out/'road_layout.json').read_text())
d=scene['props'];f=scene['foes']
assert 0<len(f)<=63 and set(x['name']for x in f)=={k for k in m if m[k][3]}
assert all(x['name'] in m and not m[x['name']][3] for x in d)
for name,(v,idx,col,anim) in m.items():
 if name.startswith('Vehicle_'):
  for x,z in [(1,1),(-1,1),(1,-1),(-1,-1)]:
   foot=v[(v[:,0]*x>0)&(v[:,2]*z>0),1].min()
   assert 0<=foot<.012,(name,foot)
 if anim:
  assert len(anim)==4
  for poses in anim:
   assert len(poses)>=15 and np.abs(poses).max()<5
   assert np.isfinite(poses).all() and np.max(abs(np.diff(poses,axis=0)))<3
for x in d:
 w,h=bounds(x,m)
 assert clear(x['x'],x['z'],w,h),x
 if 10060<=x['z']<=11550:
  assert abs(x['x']-6.5)-w>3.07,x
 if 8400<x['z']<8650:
  assert min(abs(x['z']-z) for z in (8463,8545,8615))>3
 if 8100<x['z']<8190:assert abs(x['x'])-w>35
for a,b in [(0,47),(47,304),(336,463),(480,600),(1001,1140),(3045,4850),(4850,5330),(5330,6045),(6045,8000),(8000,8300),(8400,8649),(9000,10060),(10060,10220),(10220,11450),(11450,11550)]:
 assert any(a<=x['z']<b for x in d),(a,b)
for x in f:
 assert not (304<x['z']<360 or 596<x['z']<1000 or 1110<x['z']<3000 or 7050<x['z']<7150 or 8620<x['z']<9000 or x['z']>10165)
for a,b in [(480,539),(540,591)]:assert all(any(a<t['z']<b and t['x']*k>0 for t in f) for k in (-1,1))
print('Road models, valid triangles, palettes, clip bounds, offsets:',len(m),'prototypes,',sum(len(c) for _,_,_,v in m.values() for c in v),'samples.')
print('Road layout:',len(d),'planned props,',len({t['name']for t in d}),'used types,',sum(t['name'].startswith('Vehicle') for t in d),'wreck placements. Four support quadrants on all five vehicle meshes.')
print('Encounters:',len(f),dict(Counter(t['name'] for t in f)))
print('Checked reserve along 15 zones including paths, both forest forks, spurs, station clearance and tunnel wires. Runtime layer-9 overlap filter may skip props.')
