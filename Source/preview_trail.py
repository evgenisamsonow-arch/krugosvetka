"""Studio lighting, actual mesh pack. blender -b --factory-startup -P Source/preview_trail.py"""
from pathlib import Path
import bpy as b,numpy as np,struct,math,json,sys
from mathutils import Vector
b.ops.wm.read_factory_settings(use_empty=True)
src=Path(__file__).resolve().parents[1];assets=src/'Assets/Resources'
s=b.context.scene
s.render.engine='CYCLES';s.cycles.samples=32;s.cycles.use_denoising=False;s.cycles.max_bounces=3
s.world=b.data.worlds.new('Этерия');s.world.color=(.46,.55,.71)
s.render.resolution_x=1440;s.render.resolution_y=810;s.render.resolution_percentage=100
s.render.image_settings.file_format='JPEG';s.render.image_settings.quality=93
def mat(m):
 mm=b.data.materials.get('M'+str(m))
 if mm:return mm
 mm=b.data.materials.new('M'+str(m));mm.use_nodes=True
 nodes=mm.node_tree.nodes;links=mm.node_tree.links
 bs=nodes.get('Principled BSDF')
 col=nodes.new('ShaderNodeVertexColor');col.layer_name='ink'
 links.new(col.outputs[0],bs.inputs['Base Color'])
 bs.inputs['Metallic'].default_value=.67 if m in (101,146) else .05
 bs.inputs['Roughness'].default_value=.31 if m in (101,146) else .67
 if m in (102,145):
  links.new(col.outputs[0],bs.inputs['Emission Color']);bs.inputs['Emission Strength'].default_value=4
 if m in (101,142,146):
  coords=nodes.new('ShaderNodeTexCoord')
  tex=nodes.new('ShaderNodeTexNoise');tex.inputs['Scale'].default_value=3.6 if m==142 else 86
  links.new(coords.outputs['Object'],tex.inputs['Vector'])
  bump=nodes.new('ShaderNodeBump');bump.inputs['Strength'].default_value=.63 if m==142 else .29
  bump.inputs['Distance'].default_value=.17 if m==142 else .005
  links.new(tex.outputs[0],bump.inputs['Height']);links.new(bump.outputs[0],bs.inputs['Normal'])
  mul=nodes.new('ShaderNodeMixRGB');mul.blend_type='MULTIPLY';mul.inputs[0].default_value=.69
  links.new(tex.outputs[0],mul.inputs[1]);links.new(col.outputs[0],mul.inputs[2]);links.new(mul.outputs[0],bs.inputs['Base Color'])
 return mm
layout=json.loads((assets/'reach_layout.json').read_text())
lib={}
def place(name,p,scale=(1,1,1),yaw=0):
 o=b.data.objects.new(name,lib[name]);s.collection.objects.link(o)
 o.location=Vector(p).xzy;o.scale=Vector(scale).xzy;o.rotation_euler.z=-math.radians(yaw)
with open(assets/'reach.bytes','rb') as f:
 def n():return struct.unpack('i',f.read(4))[0]
 for i in range(n()):
  v=np.fromfile(f,'f',n()*11).reshape(-1,11)
  faces=[];mats=[]
  for j in range(n()):
   mats.append(n());faces.append(np.fromfile(f,'i',n()).reshape(-1,3))
  item=layout['items'][i];name=item['name'];p=item['p']
  if item['group'] not in ['template','prop'] and v[:,2].max()+p[2]<2209:continue
  mesh=b.data.meshes.new(name);lib[name]=mesh
  mesh.from_pydata(v[:,[0,2,1]].tolist(),[],np.vstack(faces)[:,::-1].tolist());mesh.update()
  for m in mats:mesh.materials.append(mat(m))
  mesh.polygons.foreach_set('material_index',np.repeat(np.arange(len(mats)),[len(a) for a in faces]).astype('i'))
  color=mesh.color_attributes.new(name='ink',type='FLOAT_COLOR',domain='POINT')
  color.data.foreach_set('color',np.column_stack([v[:,8:],np.ones(len(v))]).astype('f').ravel())
  if item['group'] not in ['template','prop']:place(name,p)
for d in layout['instances']:
 if d['p'][2]>2214:place(d['name'],d['p'],d['s'],d['yaw'])
place('dais',(0,77.025,2304))
for i,w in enumerate(['bars','gems','seals']):place(w,(-3.05+i*1.621,77.936,2303.57))
place('case',(2.19,77.919,2303.14));place('lid',(2.19,78.169,2303.486));place('led',(2.19,78.053,2302.738))
b.ops.object.light_add(type='SUN',location=(0,0,290))
o=b.context.object;o.data.energy=2.8;o.data.angle=.14;o.data.color=(1,.78,.57)
o.rotation_euler=(.55,-1.02,-.2)
def area(p,q,c,energy,size):
 b.ops.object.light_add(type='AREA',location=p)
 o=b.context.object;o.data.energy=energy;o.data.size=size;o.data.color=c
 o.rotation_euler=(Vector(q)-Vector(p)).to_track_quat('-Z','Y').to_euler()
area((-4,2303,81),(0,2305,77),(1,.61,.26),580,5)
area((1,2300,80),(2,2303,78),(.26,.63,1),470,3)
area((2,2306,80),(2,2303,78),(1,.51,.23),530,4)
area((-1,2312,84),(0,2316,79),(.2,.41,.82),1490,6)
for i in range(5):area((0,2328-i*7,79),(0,2327-i*7,84),(.25,.49,1),270,3)
def frame(p,q,lens,name):
 b.ops.object.camera_add(location=p)
 s.camera=o=b.context.object;o.data.lens=lens;o.data.clip_end=3000
 o.rotation_euler=(Vector(q)-Vector(p)).to_track_quat('-Z','Y').to_euler()
 s.render.filepath=str(src.parent/('Eteria-'+name+'.jpg'))
 b.ops.render.render(write_still=True)
if '--basin' not in sys.argv:
 s.render.resolution_x=1152;s.render.resolution_y=648
 s.cycles.max_bounces=1;s.cycles.samples=24;s.cycles.sample_clamp_direct=3
 s.world.cycles.sampling_method='NONE'
 s.cycles.use_light_tree=True
 frame((-3.76,2298.69,80.54),(-.66,2303.73,78.27),34,'Grotto')
 s.cycles.samples=32;s.cycles.max_bounces=3;s.cycles.sample_clamp_direct=0;s.world.cycles.sampling_method='AUTOMATIC'
 s.render.resolution_x=1440;s.render.resolution_y=810
if '--grotto' not in sys.argv:frame((0,2857,172.46),(0,3640,58),44,'Basin')
