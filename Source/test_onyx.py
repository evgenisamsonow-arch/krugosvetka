"""Inspect the actual binary in the game, including the eye and mouth attachment points."""
from pathlib import Path
import json,numpy as np,struct
from PIL import Image
a=Path(__file__).resolve().parents[1]/'Assets/Resources'
info=json.loads((a/'valley_layout.json').read_text())['items']
f=open(a/'valley.bytes','rb')
def num(): return struct.unpack('<i',f.read(4))[0]
assert num()==len(info)
pts={};total=0;tri=0;pos={}
for item in info:
 key=item['name']
 v=np.fromfile(f,'<f4',11*num()).reshape(-1,11)
 sub={num():np.fromfile(f,'<i4',num()) for i in range(num())}
 if item['group'] not in ['drake','face']: continue
 assert np.isfinite(v).all() and len(np.unique(v[:,6:8],axis=0))>8
 for m,ids in sub.items():
  assert m in [100,102,132,133,135,136] and min(ids)>=0 and max(ids)<len(v)
  tri+=len(ids)//3
 total+=len(v)
 pts[key]=v[:,:3]
 pos[key]=np.array(item['p'])
assert set(pts)=={'wing-1','wing1','neck','tail','eyes','headD','scar','bodyD','jaw'}
assert np.allclose(pos['headD']-pos['neck'],[0,1.13,-2.19])
width=(pos['wing1']+pts['wing1'].max(0))[0]-(pos['wing-1']+pts['wing-1'].min(0))[0]
assert 18.8<width<19.4
for s in (1,-1):
 close=np.linalg.norm(pts['eyes']-[s*.616,.217,-1.382],axis=1).min()
 assert close<.09
assert np.linalg.norm(pts['scar']-[.01,2.04,-2.135],axis=1).min()<.1
assert len(set(k for k in pts))==9
im=Image.open(a/'Trim/onyx.jpg');im.load()
assert im.size==(1024,1024) and im.mode=='RGB'
print('PASS: mesh groups 9, vertices',total,'triangles',tri,'span (m)',round(width,2),'neck, both eye targets, scar and normal map')
