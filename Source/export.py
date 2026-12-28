from pathlib import Path
import sys,math,random,struct,json
import numpy as np
import bpy as b
from mathutils import Vector
base=Path(__file__).resolve().parent
out=base.parent/'Assets/Resources'
edited='--edited' in sys.argv
b.ops.wm.open_mainfile(filepath=str(base/('Этерия-Могучий-лес.blend' if edited else 'Этерия.blend')))
scene=b.data.scenes['01 • Этерия • Шестой голос']
b.context.window.scene=scene
obj=b.data.objects
def center(z):
 return max(0,min(32,(z-360)*4.5,(464-z)*1.6))
terrain=obj['Покрытие • тропы и брусчатка']
if not edited:
 extra=b.data.collections.new('11 • Могучий лес и мост судеб')
 scene.collection.children.link(extra)
 rng=random.Random(947)
 def copy(key,name,x,z,y,scale=1,rot=0):
  o=obj[key].copy();o.animation_data_clear();o.name=name;o.location=(x,z,y);o.rotation_euler=(0,0,rot)
  o.scale=(scale,)*3 if isinstance(scale,(int,float)) else scale
  extra.objects.link(o);return o
 # Extend the same terrain beyond the northern bank; preserve the original source.
 for v in terrain.data.vertices:
  x,z,h=v.co
  if 359<z<465 and abs(x-center(z))<5:v.co.z=0
  if z>=458 and abs(x)<65:v.co.z=min(.05,max(0,.05*(z-458)))
 terrain.data.update()
 for c in scene.collection.children:
  if c.name.startswith('03'):
   for o in c.objects:
    x,z,_=o.location
    if abs(x-center(z))<3.5:o.location.x=center(z)+(4.9 if x>=center(z) else -4.9)
 copy('stall-green.002','Лавка оберегов',3.5,348,0,1,math.pi)
 for z in range(380,466,14):copy('lantern.048','Обход замка',center(z)+3,z,0)
 def strip(name,verts,faces,material):
  m=b.data.meshes.new(name);m.from_pydata(verts,[],faces);m.update()
  m.materials.append(b.data.materials['Этерия • '+material])
  uv=m.uv_layers.new(name='Surface')
  for l in m.loops:
   p=m.vertices[l.vertex_index].co;uv.data[l.index].uv=(p.x*.27,p.y*.27)
  o=obj.new(name,m);extra.objects.link(o);return o
 def rect(name,x0,x1,z0,z1,h,material):
  return strip(name,[(x0,z0,h),(x1,z0,h),(x1,z1,h),(x0,z1,h)],[(0,1,2),(0,2,3)],material)
 rect('Берег',-95,95,463,650,.065,'Трава')
 rect('Тропа',-2.5,2.5,465,650,.085,'Дуб')
 rect('Прогалина',-10,10,599,620,.10,'Скала')
 rect('Другой берег',-95,95,682,765,.06,'Трава')
 for z in range(465,650,4):
  for side in [-1,1]:
   for i in range(6):
    x=side*(5+6*i+rng.random()*2)
    if abs(x)<13 and (597<z<621 or z>=637):continue
    copy(rng.choice(['pine0','oak0','pine1','oak1']),'Могучий лес',x,z+rng.uniform(-1,1),.06,rng.uniform(.85,1.45),rng.random()*6)
   if z%8==1:copy('stone2','Валун',side*(8 if 597<z<621 else 3.9),z,.06,.65)
 bridge=copy('bridge','Мост судеб',0,666,.02)
 bridge.data=bridge.data.copy()
 gold=b.data.materials.new('Золото');gold.diffuse_color=(1,.56,.095,1)
 for i in range(len(bridge.data.materials)):bridge.data.materials[i]=gold
 for side in [-1,1]:
  x=side*3
  for i in range(16):
   z=650+i*2
   for direction in [-1,1]:
    a=z+1+direction
    strip('Золотой узор',[(x,a,.4),(x,a,.49),(x,z+1,1.22),(x,z+1,1.13)],[(0,1,2,3)],'Свет эфира').data.materials[0]=gold
 gold.use_nodes=True
 bs=gold.node_tree.nodes.get('Principled BSDF')
 bs.inputs['Base Color'].default_value=(.95,.52,.065,1)
 bs.inputs['Metallic'].default_value=.72
 bs.inputs['Roughness'].default_value=.31
 bs.inputs['Emission Color'].default_value=(1,.41,.035,1)
 bs.inputs['Emission Strength'].default_value=.38
 def ribbon(name,x,points,w):
  vs=[];fs=[]
  for i,(z,h) in enumerate(points):
   vs.extend([(x-w,z,h-w),(x+w,z,h-w),(x+w,z,h+w),(x-w,z,h+w)])
   if i:
    for j in range(4):
     u=4*i+j;v=4*i+(j+1)%4;fs.append((u-4,v-4,v,u))
  o=strip(name,vs,fs,'Дуб');o.data.materials[0]=gold
 for side in [-1,1]:
  x=side*2.765
  ribbon('Свет перил',x,[(650,1.57),(682,1.57)],.046)
  for i in range(16):
   start=650+i*2
   ribbon('Арка',x,[(start+j/12,.56+.93*math.sin(j*math.pi/24)) for j in range(25)],.032)
   ribbon('Вензель',x,[(start+j/12,.62+.34*math.sin(j*math.pi/6)) for j in range(25)],.024)
  for j in range(24):
   copy('oak0','Дальний берег',side*(5+rng.random()*46),687+rng.random()*22,.07,rng.uniform(.82,1.25))
 for z in range(468,640,3):
  if 597<z<621:continue
  for side in [-1,1]:
   copy('meadow0','Лесная трава',side*(2.6+rng.random()*1.4),z,.09,.85)
 b.context.view_layer.update()
 b.ops.wm.save_as_mainfile(filepath=str(base/'Этерия-Могучий-лес.blend'),compress=True,copy=True)
for im in b.data.images:
 if im.packed_file and im.name.endswith('.png'):(out/im.name).write_bytes(im.packed_file.data)
# Record one mesh per datablock. Unity uses X,Z,Y coordinates.
meshes=[];ids={};items=[]
def record(o,group,part,pos,rot,scale):
 if o.data not in ids:ids[o.data]=len(meshes);meshes.append(o.data)
 items.append(dict(group=group,name=part,id=ids[o.data],p=[pos.x,pos.z,pos.y],r=[-rot.x,-rot.z,-rot.y,rot.w],s=[scale.x,scale.z,scale.y]))
for c in scene.collection.children:
 if c.name[:2] not in ('01','02','03','04','05','06','11'):continue
 for o in c.objects:
  if o.type!='MESH':continue
  pos,rot,scale=o.matrix_world.decompose()
  if c.name.startswith('04') and abs(pos.x-center(pos.y))>35:continue
  record(o,'map',o.name,pos,rot,scale)
for k,alias in [('Рейман.001','Рейман'),('Хура.001','Хура'),('Адриан.001','Адриан'),('Дед Фадей','Незнакомец'),('Страж ворот','Гром'),('Клыкач','Клыкач'),('Марта.001','Марта'),('Остап.001','Остап'),('Смотритель Миньхауса','Смотритель'),('Страж ворот','Страж')]:
 for o in obj[k].children_recursive:
  if o.type=='MESH':
   pos,rot,scale=o.matrix_local.decompose()
   record(o,alias,o.name.split(' / ')[-1],pos,rot,scale)
(out/'layout.json').write_text(json.dumps(dict(items=items),ensure_ascii=False),encoding='utf8')
def array(seq,field,size,dtype=np.float32):
 a=np.empty(len(seq)*size,dtype=dtype);seq.foreach_get(field,a);return a.reshape(-1,size)
with (out/'world.tmp').open('wb') as f:
 def integer(n):f.write(struct.pack('<i',n))
 integer(len(meshes))
 for m in meshes:
  m.calc_loop_triangles()
  tri=array(m.loop_triangles,'loops',3,np.int32)
  vi=array(m.loops,'vertex_index',1,np.int32).ravel()
  co=array(m.vertices,'co',3)[vi][:,[0,2,1]]
  normal=array(m.corner_normals,'vector',3)[:,[0,2,1]]
  uv=array(m.uv_layers.active.data,'uv',2) if m.uv_layers.active else np.zeros((len(vi),2))
  attr=m.color_attributes.get('Pigment')
  col=array(attr.data,'color',4)[:,:3] if attr else np.ones_like(co)
  if attr and attr.domain=='POINT':col=col[vi]
  verts=np.hstack((co,normal,uv,col)).astype('<f4')
  if m.materials and m.materials[0].name=='Золото':verts[:,8:]=1
  indices=array(m.loop_triangles,'material_index',1,np.int32).ravel()
  if m==terrain.data:
   kind=array(m.color_attributes['Вид долины'].data,'color',4)[tri[:,0]]
   indices=np.where(kind[:,0]<.3,0,np.where(kind[:,1]>.4,2,1))
   mats=[1,2,3]
   verts[:,8:]=array(m.color_attributes['Вид долины'].data,'color',4)[:,:3]
   verts,index=np.unique(verts,axis=0,return_inverse=True);tri=index.reshape(-1)[tri].astype('<i4')
  else:
   mats=[]
   for ma in m.materials:
    tex=next((int(n.image.name[:2]) for n in ma.node_tree.nodes if n.type=='TEX_IMAGE'),-1) if ma.node_tree else -1
    mats.append(99 if ma.name=='Золото' else 98 if 'Река' in ma.name else tex)
  integer(len(verts));f.write(verts.tobytes())
  integer(len(mats))
  for i,id in enumerate(mats):
   t=tri[indices==i];integer(id);integer(t.size);f.write(t.astype('<i4').tobytes())
(out/'world.tmp').replace(out/'world.bytes')
print(len(items),len(meshes))
