"""Convert the original supplied 2-0.zip (ArchiCAD KMZ) for the Unity player."""
from pathlib import Path
from zipfile import ZipFile
from io import BytesIO
from lxml import etree as XML
from PIL import Image
import numpy as np
import json, sys, struct, re
base=Path(__file__).resolve().parents[1]
out=base/'Assets'/'Resources'/'Millennium'
def read_source(path):
 with ZipFile(path) as outer:
  kmz=ZipFile(BytesIO(outer.read(next(s for s in outer.namelist() if s.lower().endswith('.kmz')))))
 dae=kmz.read('models/ArchiCADmodel.dae')
 root=XML.fromstring(dae,XML.XMLParser(huge_tree=True,resolve_entities=False,no_network=True))
 for el in root.iter():el.tag=XML.QName(el).localname
 assert root.find('asset/up_axis').text=='Z_UP' and float(root.find('asset/unit').get('meter'))==1
 assert len(root.findall('.//node'))==1 and not root.findall('.//matrix')
 images={t.get('id'):t.findtext('init_from').split('/')[-1] for t in root.iter('image')}
 def num(s):return int(s.removeprefix('Material').split('-')[0])
 mats={}
 for el in root.iter('effect'):
  p=el.find('.//phong')
  n=num(el.get('id'))
  im=images.get(el.findtext('.//surface/init_from'),'')
  mats[n]=(im if '.' in im else '',list(map(float,(p.findtext('diffuse/color') or '1 1 1 1').split()))[:3])
 points=[]; faces=[]; codes=[]; start=0
 for g in root.iter('geometry'):
  m=g.find('mesh')
  if m.find('triangles') is None:continue
  gid=int(g.get('id')[8:])
  data={el.get('id').split('-')[-1]:np.fromstring(el.findtext('float_array') or '',sep=' ',dtype='f').reshape(-1,int(el.find('.//accessor').get('stride'))) for el in m.findall('source')}
  inds=[]; keys=[]
  for tri in m.iter('triangles'):
   t=np.fromstring(tri.findtext('p'),sep=' ',dtype='i').reshape(-1,len(tri.findall('input')))
   if t.shape[1]==2:t=np.pad(t,((0,0),(0,1)),constant_values=-1)
   inds.append(t)
   keys.append(np.tile(np.array([gid,num(tri.get('material'))],np.int32),(len(t)//3,1)))
  ind=np.concatenate(inds)
  unique,ix=np.unique(ind,axis=0,return_inverse=True)
  uv=np.vstack([data['texcoord'],np.zeros((1,2),'f')])
  v=np.column_stack([data['position'][unique[:,0]],data['normal'][unique[:,1]],uv[unique[:,2]]])
  points.append(v);faces.append(ix.reshape(-1,3).astype('i')+start);codes.append(np.concatenate(keys));start+=len(v)
 return kmz,mats,np.concatenate(points),np.concatenate(faces),np.concatenate(codes)

# All vertices in this one-node scene are metres in CAD coordinates. Keep the
# centre of the existing dining table on the axis of the fountain.
def map_to_town(v):
 a=v[:,[0,2,1,3,5,4,6,7]].copy()
 a[:,:3]=(a[:,:3]-[568.6635,-.60,46.3748])*[-.96,.96,-.96]+[0,0,-14.70]
 a[:,3:6]*=[-1,1,-1]
 return a

def unique(a):
 return np.unique(a,axis=0,return_inverse=True)
def reduce_faces(p,idx,ratio,error):
 import meshoptimizer
 idx=np.ascontiguousarray(idx.ravel(),dtype='I')
 target=np.empty_like(idx)
 n=meshoptimizer.simplify(target,idx,np.ascontiguousarray(p[:,:3],dtype='f'),target_index_count=int(len(idx)*ratio),target_error=error,options=4)
 return target[:n].reshape(-1,3)
def cleaned(v,t):
 a,b,c=(v[t[:,i],:3] for i in range(3))
 return t[np.linalg.norm(np.cross(b-a,c-a),axis=1)>1e-7]
def compact(v,t):
 idx,remap=np.unique(t.ravel(),return_inverse=True)
 return v[idx],remap.reshape(-1,3).astype('<i4')
def simplified(v,t,m):
 p,idx=compact(v,t)
 if m in (67,68,69,30,57,58,59,60,15,18,49,13):
  # CAD exports all facets with hard edges. Weld by position for the
  # simplification, then restore hard edges for timber, tiles and ironwork.
  q,j=unique(p[:,:3])
  ix=reduce_faces(q,j.reshape(-1)[idx],.09 if m in (67,68,69) else .19,.024 if m>=67 else .006)
  ix=cleaned(q,ix)
  t=q[ix];n=np.cross(t[:,1]-t[:,0],t[:,2]-t[:,0])
  n/=np.linalg.norm(n,axis=1)[:,None]
  pairs,j=unique(np.column_stack([ix.ravel().astype('i'),np.repeat(np.rint(n*180).astype('i'),3,axis=0)]))
  n=pairs[:,1:].astype('f');n/=np.linalg.norm(n,axis=1)[:,None]
  return np.column_stack([q[pairs[:,0]],n,np.zeros((len(n),2),'f')]),j.reshape(-1,3)
 if m in (64,33,28,19,2,3):
  idx=reduce_faces(p,idx,.37,.008)
 return compact(p,cleaned(p,idx))
def write_image(kmz,name):
 from PIL import ImageOps
 tag=Path(name).stem.split('_')[-1]
 target=out/(tag+'.jpg')
 with Image.open(BytesIO(kmz.read('models/ArchiCADmodel/'+name))) as im:
  im=im.convert('RGB')
  im.thumbnail((2048,2048),Image.Resampling.LANCZOS)
  im.save(target,quality=92,optimize=True,subsampling=0)
 return tag
def build(kmz,mats,v,f,c):
 out.mkdir(exist_ok=True)
 a=map_to_town(v)
 f=f[:,::-1].copy() # coordinate reflection
 t=a[f,:3]
 n=np.cross(t[:,1]-t[:,0],t[:,2]-t[:,0])
 good=np.linalg.norm(n,axis=1)>1e-7
 hi=t[:,:,1].max(1);lo=t[:,:,1].min(1)
 # Prioritise the visible tread over the supporting slab below it.
 floor=good&(n[:,1]>.0001)&(hi<=.58)&(lo>=.004)&(hi-lo<.001)
 tf=f[floor][np.argsort(-hi[floor])]
 # The main steps, beams and windows remain physical. Do not collide with
 # invisible boxes, eaves, buried foundations, or tiny decorative hardware.
 solid=good&(hi>.665)&(lo<4.75)&(np.linalg.norm(n,axis=1)>.00003)
 wall=a[f[solid],:3].reshape(-1,3)
 q,j=unique(wall)
 wallidx=reduce_faces(q,j.reshape(-1,3),.15,.029)
 q,wallidx=compact(q,cleaned(q,wallidx))
 levels,steps=compact(a[:,:3],tf)
 def save_collision(stream,p,ix):
  stream.write(struct.pack('<ii',len(p),ix.size));stream.write(p.astype('<f4').tobytes());stream.write(ix.astype('<i4').tobytes())
 parts=[];materials=[]
 for m in sorted(set(c[:,1].tolist())):
  src=f[(c[:,1]==m)&good]
  p,idx=simplified(a,src,m)
  if not len(idx):continue
  filename,rgb=mats[m]
  tex=write_image(kmz,filename) if filename else ''
  if m==16:rgb=[.42,.29,.185] # dangling directory instead of a texture in the supplied DAE
  if m in (67,68,69):rgb=(np.array(rgb)*[.58,.54,.53]).tolist()
  if m in (22,27,29):rgb=[.35,.59,.66]
  materials.append(dict(number=m,texture=tex,tint=rgb,glass=m in (22,27,29),metal=m in (9,10,17,18,26,30,57,58)))
  parts.append((p,idx))
  print(m,filename,len(src),'->',len(idx),flush=True)
 with (out/'house.bytes').open('wb') as stream:
  stream.write(b'MIL1')
  save_collision(stream,levels,steps)
  save_collision(stream,q,wallidx)
  stream.write(struct.pack('<i',len(parts)))
  for p,ix in parts:
   assert np.isfinite(p).all() and ix.max()<len(p)
   stream.write(struct.pack('<ii',len(p),ix.size))
   stream.write(p.astype('<f4').tobytes())
   stream.write(ix.astype('<i4').tobytes())
 (out/'finishes.json').write_text(json.dumps(dict(items=materials),indent=1),encoding='utf8')
 print('Total',sum(len(p) for p,ix in parts),sum(len(ix) for p,ix in parts),'floor',len(steps),'obstacles',len(wallidx))
if __name__=='__main__':build(*read_source(sys.argv[1]))
