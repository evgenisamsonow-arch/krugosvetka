import bpy as b, numpy as np,struct,json
from mathutils import Vector
from pathlib import Path
b.ops.wm.read_factory_settings(use_empty=True)
s=b.context.scene
s.render.engine='CYCLES';s.cycles.samples=7;s.cycles.use_denoising=True
s.render.resolution_x=1040;s.render.resolution_y=650;s.render.resolution_percentage=100
s.world=b.data.worlds.new('w');s.world.color=(.135,.18,.22)
b.ops.object.light_add(type='AREA',location=(-2,3,4));light=b.context.object;light.data.energy=535;light.data.color=(1,.84,.68);light.data.shape='DISK';light.data.size=3
b.ops.object.light_add(type='SUN',rotation=(.6,-.5,0));b.context.object.data.energy=1.7
b.ops.object.camera_add();cam=b.context.object;s.camera=cam
f=open('Assets/Resources/world.bytes','rb')
def n():return struct.unpack('<i',f.read(4))[0]
items=json.load(open('Assets/Resources/layout.json'))['items']
obs={}
for k in range(n()):
 a=np.fromfile(f,'<f4',n()*11).reshape(-1,11)
 faces=[];mats=[]
 for i in range(n()):
  m=n();mats.append(m);faces.append(np.fromfile(f,'<i4',n()).reshape(-1,3))
 o=next((item for item in items if item['id']==k and item['group'] in ['Рейман','Хура','Адриан']),None)
 if not o or o['name']=='gear':continue

 me=b.data.meshes.new(o['name']);me.from_pydata(a[:,[0,2,1]].tolist(),[],np.concatenate(faces)[:,::-1].tolist())
 me.polygons.foreach_set('use_smooth',np.ones(len(me.polygons),bool))
 col=me.color_attributes.new(name='pigment',type='FLOAT_COLOR',domain='POINT')
 col.data.foreach_set('color',np.column_stack([a[:,8:],np.ones(len(a))]).astype('f').ravel())
 mat=b.data.materials.new('mat');mat.use_nodes=True
 node=mat.node_tree.nodes.new('ShaderNodeVertexColor');node.layer_name='pigment'
 mat.node_tree.links.new(node.outputs[0],mat.node_tree.nodes['Principled BSDF'].inputs['Base Color']);me.materials.append(mat)
 for material in mats[1:]:me.materials.append(mat.copy())
 for index,(material,mm) in enumerate(zip(mats,me.materials)):
  nodes=mm.node_tree.nodes;links=mm.node_tree.links;bs=nodes['Principled BSDF']
  bs.inputs['Metallic'].default_value=.61 if material in (101,123) else .07
  bs.inputs['Roughness'].default_value=.36 if material in (101,123) else .57
  if material in (102,126):
   bs.inputs['Emission Color'].default_value=(.03,.85,1,1);bs.inputs['Emission Strength'].default_value=3
  if material==103:
   uv=me.uv_layers.new();uv.data.foreach_set('uv',a[np.concatenate(faces)[:,::-1].ravel(),6:8].ravel().copy())
   tex=nodes.new('ShaderNodeTexImage');tex.image=b.data.images.load(str(Path.cwd()/'Assets/Resources/cobblestone_floor_01_diff.jpg'))
   links.new(tex.outputs[0],bs.inputs['Base Color'])
  if material in (120,123,124,125):
   noise=nodes.new('ShaderNodeTexNoise');noise.inputs['Scale'].default_value =130
   bump=nodes.new('ShaderNodeBump');bump.inputs['Strength'].default_value=.19;bump.inputs['Distance'].default_value=.002
   links.new(noise.outputs[0],bump.inputs['Height']);links.new(bump.outputs[0],bs.inputs['Normal'])
 me.polygons.foreach_set('material_index',np.repeat(np.arange(len(faces)),[len(f) for f in faces]).astype('i'))
 ob=b.data.objects.new(o['name'],me);s.collection.objects.link(ob);ob.location=np.array(o['p'])[[0,2,1]]
 
 obs[k]=ob
for idx,(pos,target) in enumerate([((.52,1.24,1.68),(0,.0,1.59)),((.39,-1.93,1.51),(0,-.2,1.243)),((-.53,1.38,1.67),(0,.04,1.535)),((.35,1.36,1.68),(0,.04,1.55))]):
 a=idx
 for k,ob in obs.items():ob.hide_render=next(o for o in items if o['id']==k)['group']!=['Рейман','Рейман','Хура','Адриан'][idx]
 b.context.view_layer.update()
 cam.location=pos;cam.rotation_euler=(Vector(target)-Vector(pos)).to_track_quat('-Z','Y').to_euler()
 light.location=Vector(target)+Vector((-2,2,3));light.rotation_euler=(Vector(target)-light.location).to_track_quat('-Z','Y').to_euler()
 s.render.filepath=str(Path.cwd()/('portrait%d.png'%a));b.ops.render.render(write_still=True)
