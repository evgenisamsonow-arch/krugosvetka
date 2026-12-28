"""Read the Unity payload and check its collision envelopes, shafts, aperture and scripted route."""
from pathlib import Path
import json, math, numpy as np
base=Path(__file__).with_name('test_north.py').read_text()
exec(base.split("for it in layout['instances']:")[0].replace('reach_layout','service_layout').replace('reach.bytes','service.bytes'))
for name in ['keeper','eye','right','head','core','left','rightClamp','charge','wrap','heat','bed','shaft','arch0','well','fixtures']:
 assert 'srv.'+name in meshes
assert not set(meshes).intersection({o['name'] for src in ['relay','reach'] for o in json.loads((out/(src+'_layout.json')).read_text())['items']})
# Intersect the walk strip from above. Barycentric xz projection works for the fan on the round floor too.
def triangles(groups):
 return np.concatenate([(v-[0,0,5400])[f] for name,v,f,g in world if g in groups])
floor=triangles(['ground'])
walls=triangles(['wall','solid'])
def cover(tris,points):
 hits=np.zeros(len(points),dtype=bool)
 for tri in tris:
  a,b,c=tri[:,[0,2]]
  det=np.linalg.det([b-a,c-a])
  if abs(det)<.000001:continue
  low=tri[:,[0,2]].min(0)-.0001;high=tri[:,[0,2]].max(0)+.0001
  idx=np.where((points[:,0]>=low[0])&(points[:,0]<=high[0])&(points[:,1]>=low[1])&(points[:,1]<=high[1]))[0]
  if not len(idx):continue
  u,v=((points[idx]-a)@np.linalg.inv(np.array([b-a,c-a]))).T
  hits[idx[(u>=-.0001)&(v>=-.0001)&(u+v<=1.0001)]]=True
 return hits
def center(d):
 return 8*(1-math.cos((d-25)*math.pi/55))*(1 if d<135 else -1) if 25<d<245 else 0
def line(a,b):
 return np.linspace(a,b,math.ceil(np.linalg.norm(np.array(a)-b)*10)+1)
p=[(center(d),d) for d in np.arange(2,248,.1)]
wp=[(0,248),(-2.46,264),(.86,264.98),(2.5,268),(2.5,284),(.09,288),(.09,291),(.09,288),(4.91,288),(4.91,291),(4.91,288),(2.5,284),(2.5,268),(.18,264),(0,248)]
points=np.vstack([p]+[line(a,b) for a,b in zip(wp,wp[1:])])
# Check floors beneath the character footprint and conservative wall bounds along the route.
floor=floor[np.max(abs(floor[:,:,1]),1)<.001]
for offset in [(0,0),(.225,0),(-.225,0),(0,.225),(0,-.225)]:
 check=points+offset;ok=cover(floor,check)
 assert ok.all(),check[~ok][:3]
for name,v,f,g in world:
 if g not in ('solid','wall'):continue
 tris=(v-[0,0,5400])[f]
 tris=tris[(tris[:,:,1].max(1)>.11)&(tris[:,:,1].min(1)<1.7)]
 if not len(tris):continue
 lo=tris[:,:,[0,2]].min(1)-.235;hi=tris[:,:,[0,2]].max(1)+.235
 for a,b in zip(lo,hi):
  hit=(points[:,0]>a[0])&(points[:,0]<b[0])&(points[:,1]>a[1])&(points[:,1]<b[1])
  assert not hit.any(),(name,points[hit][:2])
roof=walls[(walls[:,:,1].max(1)>2.1)&(walls[:,:,1].min(1)<23.6)]
assert not cover(roof,np.array([[0,.94],[.23,.94],[-.23,.94],[1.21,2.3]])).any()
for cue in ('rung','servos','speaker','coupling','insulator','seepage','overload'):
 assert (out/'Audio'/(cue+'.ogg')).read_bytes().startswith(b'OggS')
print('VIII:',len(meshes),'meshes,',sum(len(f) for v,f in meshes.values()),'triangles,',len(points)*5,'floor samples, side clearance, shaft and 7 audio files OK')
