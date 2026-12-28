"""Studio view of chapter IV meshes. Blender --background --python Source/preview4.py"""
from pathlib import Path
import numpy as np,struct,bpy as b,json
from mathutils import Vector
from math import radians
b.ops.wm.read_factory_settings(use_empty=True)
root=Path(__file__).resolve().parents[1];assets=root/'Assets/Resources'
s=b.context.scene
s.render.engine='CYCLES';s.cycles.samples=48;s.cycles.use_denoising=False
s.world=b.data.worlds.new('Ночь');s.world.color=(.026,.052,.127)
s.render.resolution_x=1400;s.render.resolution_y=788;s.render.resolution_percentage=100
def mat(m):
 mm=b.data.materials.get('M'+str(m))
 if mm:return mm
 mm=b.data.materials.new('M'+str(m));mm.use_nodes=True
 nodes=mm.node_tree.nodes;links=mm.node_tree.links
 bs=nodes.get('Principled BSDF')
 col=nodes.new('ShaderNodeVertexColor');col.layer_name='ink'
 links.new(col.outputs[0],bs.inputs['Base Color'])
 bs.inputs['Metallic'].default_value=.45 if m in (132,101,123) else .11
 bs.inputs['Roughness'].default_value=.35 if m in (132,101,123) else .69
 if m in (102,126):
  links.new(col.outputs[0],bs.inputs['Emission Color']);bs.inputs['Emission Strength'].default_value=5
 return mm
def load(name,layout):
 info=json.loads((assets/layout).read_text())['items']
 actors=['Хура','Рейман','Адриан']
 index={a['id']:a for a in info if a['group'] in actors or name=='valley'}
 f=open(assets/(name+'.bytes'),'rb')
 def n():return struct.unpack('i',f.read(4))[0]
 for i in range(n()):
  v=np.fromfile(f,'f',n()*11).reshape(-1,11)
  faces=[];mats=[]
  for j in range(n()):
   mats.append(n());faces.append(np.fromfile(f,'i',n()).reshape(-1,3))
  if i not in index:continue
  it=index[i];group=it['group'];key=it['name'];p=Vector(it['p']).xzy
  if group=='house' or key in ['wheel','cart','dam','millPond','Загон','Канава','torch'] or key.startswith(('slab','sheep')):continue
  if group in actors:
   part=actors.index(group)
   if key=='gear':p+=Vector([.276,0,1.39])
   p+=Vector([(-2.25,.33,2.92)[part],(147.65,149,147.92)[part],3.15])
  elif group in ['drake','face']:
   p+=Vector([0,158,3.14])
   if group=='face':p+=Vector([0,-2.04,3.52])
  elif key!='Хребет' and key!='Горизонт' and v[:,2].max()<124:continue
  mesh=b.data.meshes.new(key)
  mesh.from_pydata(v[:,[0,2,1]].tolist(),[],np.vstack(faces)[:,::-1].tolist());mesh.update()
  for m in mats:mesh.materials.append(mat(m))
  mesh.polygons.foreach_set('material_index',np.repeat(np.arange(len(mats)),[len(a) for a in faces]).astype('i'))
  color=mesh.color_attributes.new(name='ink',type='FLOAT_COLOR',domain='POINT')
  color.data.foreach_set('color',np.column_stack([v[:,8:],np.ones(len(v))]).astype('f').ravel())
  mesh.polygons.foreach_set('use_smooth',np.ones(len(mesh.polygons),bool))
  o=b.data.objects.new(key,mesh);s.collection.objects.link(o);o.location=p
  if key=='jaw':o.rotation_euler.x=radians(-19)
  if key in ('wing1','wing-1'):o.rotation_euler.y=radians(-11 if key=='wing1' else 11)
load('valley','valley_layout.json');load('world','layout.json')
for loc,col,energy,size in [((-5,153,13),(.33,.56,1),1700,8),((0,153,4),(1,.275,.035),310,4),((2,161,10),(.47,.56,1),3400,6),((0,146,7),(1,.47,.16),630,5)]:
 b.ops.object.light_add(type='AREA',location=loc)
 o=b.context.object;o.data.color=col;o.data.energy=energy;o.data.shape='DISK';o.data.size=size
 o.rotation_euler=(Vector((0,157 if loc[1]>150 else 149,4.8))-o.location).to_track_quat('-Z','Y').to_euler()
b.ops.object.camera_add(location=(-4.51,139.14,5.64))
s.camera=o=b.context.object;o.data.lens=32
o.rotation_euler=(Vector((.52,156,6.17))-o.location).to_track_quat('-Z','Y').to_euler()
s.render.filepath=str(root.parent/'Eteria-IV-Dragon.png')
b.ops.render.render(write_still=True)
