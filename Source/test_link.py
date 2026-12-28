"""Inspect shipped meshes. Sweep the actor's envelope along all branch centerlines and through the dome."""
from pathlib import Path
import json, math, struct, numpy as np
out=Path(__file__).resolve().parents[1]/'Assets/Resources'
base=Path(__file__).with_name('test_north.py').read_text()
exec(base.split("for it in layout['instances']:")[0])
world.clear()
layout=json.loads((out/'relay_layout.json').read_text())
land=np.concatenate([land,np.fromfile(out/'relay_profile.bytes','<f4').reshape(-1,44)])
assert land.shape==(5241,44) and np.isfinite(land).all()
items=layout['items']
exec(base[base.index('with (out/'):base.index("for name in ['dais'")].replace('reach.bytes','relay.bytes').replace("name=='pylon'","name.startswith('gantry') or name=='span'"))
for name in ['relayDesk','sentinel','optic','barrier','hull','grille','shaft','canopy']:assert name in meshes
assert len({o['name'] for o in items})==len(items)
assert all(d['name'] in meshes for d in layout['instances'])
exec(base[base.index('def p(z'):base.index('# Conservative')])
print('Relay meshes, colliders, indices, unique ids and pivots:',len(items),len(layout['instances']))
issues=[]
for branch in [0,1]:
 z=np.arange(3045,5093.02,.1)
 z=z[(z<4099.19)|(z>4108.95)]
 grid=np.arange(5241)
 x=np.interp(z,grid,land[:,0]+branch*land[:,2]);y=np.interp(z,grid,land[:,23])
 x+=(-1 if branch else 1)*np.interp(z,[5076,5078,5083,5093],[0,3.05,3.05,0])
 for name,v,f,g in world:
  if g!='solid':continue
  lo=v.min(0);hi=v.max(0)
  a,b=np.searchsorted(z,(lo[2]-.34,hi[2]+.34))
  if a>=b or lo[0]>max(x[a:b])+.34 or hi[0]<min(x[a:b])-.34 or min(y[a:b])>hi[1] or max(y[a:b])+1.8<lo[1]:continue
  vv=v[f];mn=vv.min(1)-.32;mx=vv.max(1)+.32
  for j in range(a,b):
   if np.any((mn[:,0]<x[j])&(mx[:,0]>x[j])&(mn[:,2]<z[j])&(mx[:,2]>z[j])&(mn[:,1]<y[j]+1.39)&(mx[:,1]>y[j]+.36)):
    issues.append((name,round(float(z[j]),1),branch));break
print('Potential obstacles',issues)
for label,a,b,skip in [
 ('ridge vista',p(3492,land[3490,0]+land[3490,2]-land[3492,0],9),[-125,69,3412],['gantry0']),
 ('girder view',p(4320,land[4320,2],3.62),[32,22,4342],['gantry1']),
 ('ring view',p(4710,land[4710,2],69),[0,9,5080],['canopy']),
 ('sensor',[-1.64,7.21,4099.96],[0,6.85,4103.14],['optic','sentinel']),
 ('pass',[3.36,6.38,4103.49],[.13,5.72,4100.2],[]),
 ('basin',[-33,37,4909],[0,10,5080],['canopy']),
 ('door',[-3.8,5.79,5051],[0,5.44,5058],['hull']),
 ('worlds',[-4,8.64,5067],[0,6.91,5080.57],[]),
 ('projection',[3.14,6.66,5074.7],[0,6.91,5080.57],[]),
 ('screen',[.58,6.98,5078.18],[0,5.321,5079.697],[]),
 ('shaft',[3.13,6.29,5090.46],[0,5.47,5096.93],['grille'])]:
 hits=trace(np.array(a),np.array(b),skip)
 print(label,'occluders:',hits[:4]);issues+=hits
assert not issues,issues
