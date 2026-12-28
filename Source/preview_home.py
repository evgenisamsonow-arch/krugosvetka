"""Blender studio reference from the same packed meshes that Unity loads.
Run from EteriaUnity via blender -b -t 5 -P Source/preview_home.py -- [draft]
"""
import bpy as b,sys,numpy as np,json,struct,math
from mathutils import Vector,Quaternion
from pathlib import Path
b.ops.wm.read_factory_settings(use_empty=True)
r=Path(__file__).resolve().parents[1]/'Assets/Resources'
folder=r/'Millennium'
draft='draft' in sys.argv
s=b.context.scene
s.render.engine='CYCLES';s.cycles.samples=3 if draft else 24 if "outside" in sys.argv else 36;s.cycles.use_denoising=False
s.render.resolution_x=1024 if draft else 1440;s.render.resolution_y=576 if draft else 810;s.render.resolution_percentage=100
s.world=b.data.worlds.new('Вечер');s.world.color=(.49,.59,.7)
s.view_settings.exposure=.55;s.view_settings.look='AgX - Medium High Contrast'
s.render.image_settings.file_format='JPEG';s.render.image_settings.quality=94
def mesh(name,v,t):
 m=b.data.meshes.new(name);m.vertices.add(len(v));m.loops.add(t.size);m.polygons.add(len(t))
 m.vertices.foreach_set('co',v[:,[0,2,1]].astype('f').ravel())
 m.loops.foreach_set('vertex_index',t[:,::-1].astype('i').ravel())
 m.polygons.foreach_set('loop_start',np.arange(0,t.size,3,dtype='i'))
 if v.shape[1]>=8:
  uv=m.uv_layers.new();uv.data.foreach_set('uv',v[t[:,::-1].ravel(),6:8].ravel().copy())
 m.update()
 o=b.data.objects.new(name,m);s.collection.objects.link(o)
 return o
def paint(name,rgb=(.45,.38,.28),image=None,metal=False,glass=False,ink=False):
 ma=b.data.materials.new(name);ma.use_nodes=True
 tree=ma.node_tree;bs=tree.nodes['Principled BSDF']
 bs.inputs['Base Color'].default_value=(*rgb,1)
 if image:
  tx=tree.nodes.new('ShaderNodeTexImage');tx.image=b.data.images.load(str(image),check_existing=True)
  tree.links.new(tx.outputs[0],bs.inputs['Base Color'])
 if ink:
  col=tree.nodes.new('ShaderNodeVertexColor');col.layer_name='ink'
  tree.links.new(col.outputs[0],bs.inputs['Base Color'])
 bs.inputs['Roughness'].default_value=.14 if glass else .35 if metal else .64
 bs.inputs['Metallic'].default_value=.58 if metal else .02
 if glass:bs.inputs['Alpha'].default_value=.18
 return ma
with (folder/'house.bytes').open('rb') as f:
 assert f.read(4)==b'MIL1'
 for j in range(2):
  a,d=struct.unpack('<ii',f.read(8));f.seek(12*a+4*d,1)
 mats=json.loads((folder/'finishes.json').read_text())['items']
 assert struct.unpack('<i',f.read(4))[0]==len(mats)
 for p in mats:
  a,d=struct.unpack('<ii',f.read(8));v=np.fromfile(f,'<f4',8*a).reshape(-1,8);t=np.fromfile(f,'<i4',d).reshape(-1,3)
  o=mesh('Милениум '+str(p['number']),v,t)
  o.data.materials.append(paint(o.name,p['tint'],folder/(p['texture']+'.jpg') if p['texture'] else None,p['metal'],p['glass']))
 assert not f.read()
actors=['Рейман','Хура','Адриан'];pos=[(0,-16.16,.586),(-2.22,-14.87,.586),(2.22,-14.87,.586)]
items=json.loads((r/'layout.json').read_text())['items']
wanted=[p for p in items if p['group'] in actors or p['group']=='map' and (p['name'] in ['samovar','rampart','house0','house5','lantern.040','lantern.051','house5.001','house4','fountain-round.004','relay','gem','oak1.370','oak0.362','oak1.369','oak2.376','house1.001','house0.001','lantern.041','lantern.052'] or p['name'].startswith('meadow') and abs(p['p'][0])<25 and -25<p['p'][2]<5 and (abs(p['p'][0])>17.6 or p['p'][2]>-.25))]
with (r/'world.bytes').open('rb') as f:
 def n():return struct.unpack('<i',f.read(4))[0]
 for k in range(n()):
  v=np.fromfile(f,'<f4',n()*11).reshape(-1,11);faces=[];paints=[]
  for _ in range(n()):
   paints.append(n());faces.append(np.fromfile(f,'<i4',n()).reshape(-1,3))
  for p in wanted:
   if p['id']!=k:continue
   key=p['name']
   if key=='rampart':
    mask=(abs(v[:,0])<52)&(v[:,2]>=-3.5)&(v[:,2]<=-.35)
    line=mask&(v[:,1]<.12)&(v[:,2]>-2.45)
    v[mask,1]+=4.01
    v[line,2]=-26+(v[line,2]+1.665)*.39
    v[mask&~line,2]=-26+(v[mask&~line,2]+3.15)*.55
   o=mesh(key,v,np.vstack(faces));m=o.data
   for idx in paints:m.materials.append(paint(str(idx),ink=True,metal=idx in [7,123]))
   m.polygons.foreach_set('material_index',np.repeat(np.arange(len(paints)),[len(a) for a in faces]).astype('i'))
   color=m.color_attributes.new(name='ink',type='FLOAT_COLOR',domain='POINT')
   color.data.foreach_set('color',np.column_stack([v[:,8:],np.ones(len(v))]).astype('f').ravel())
   if p['group'] in actors:m.polygons.foreach_set('use_smooth',np.ones(len(m.polygons),bool))
   xyz=Vector(p['p']).xzy
   if p['group'] in actors:
    i=actors.index(p['group']);ang=math.radians([0,-78,78][i])
    if key=='gear':xyz+=Vector((.276,0,1.39))
    o.location=Vector(pos[i])+Quaternion((0,0,1),ang)@xyz;o.rotation_euler.z=ang
   else:
    if key=='samovar':xyz=Vector((.63,-14.72,1.248))
    if key in ['house0','house5']:xyz=Vector((-25 if key=='house0' else 25,-16,0))
    o.location=xyz;o.scale=Vector(p['s']).xzy
    x,y,z,w=p['r'];o.rotation_mode='QUATERNION';o.rotation_quaternion=(w,-x,-z,-y)
for x,scale,col in [(-.6,(.48,.28,.33),(.2,.08,.025)),(0,(.48,.15,.34),(.09,.21,.3))]:
 b.ops.mesh.primitive_cube_add(size=1,location=(x,-14.7,1.248+scale[1]/2))
 o=b.context.object;o.dimensions=Vector(scale).xzy;o.data.materials.append(paint('pack',col))
b.ops.mesh.primitive_plane_add(size=150);o=b.context.object
o.data.materials.append(paint('Двор',image=r/'cobblestone_floor_01_diff.jpg'))
for uv in o.data.uv_layers[0].data:uv.uv*=42
b.ops.object.light_add(type='SUN',rotation=(math.radians(43),-.42,-.57));sun=b.context.object;sun.data.energy=1.65;sun.data.angle=.16
for origin,tint,w,size,goal in [((1,-13.15,3.69),(1,.78,.58),235,3.5,(0,-14.7,1.4)),((-3,-16.75,3.6),(1,.55,.23),211,2,(-1,-15,1.5)),((11,1,10),(.71,.84,1),900,8,(0,-13,4))]:
 b.ops.object.light_add(type='AREA',location=origin)
 o=b.context.object;o.data.color=tint;o.data.energy=w;o.data.shape='DISK';o.data.size=size
 o.rotation_euler=(Vector(goal)-o.location).to_track_quat('-Z','Y').to_euler()
b.ops.object.camera_add();camera=b.context.object;s.camera=camera
def render(key,eye,target,fov):
 camera.location=eye;camera.rotation_euler=(Vector(target)-camera.location).to_track_quat('-Z','Y').to_euler()
 camera.data.lens=36/(2*math.tan(math.radians(fov/2))*16/9)
 s.render.filepath=str(Path.cwd().parent/(key+'.jpg'))
 b.ops.render.render(write_still=True)
render('Home',(.10,10.4,11.7),(-.50,-10.7,-.72),62)
if 'outside' not in sys.argv:render('Inside',(.35,-10.94,2.81),(0,-14.85,1.30),54)
if 'detail' in sys.argv:render('Detail',(.95,-13.28,2.22),(.04,-14.77,1.39),53)
