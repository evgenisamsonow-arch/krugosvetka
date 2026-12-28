"""Studio view of chapter IV meshes. Blender --background --python Source/preview4.py"""
from pathlib import Path
import sys
import numpy as np,struct,bpy as b,json
from mathutils import Vector
from math import radians
b.ops.wm.read_factory_settings(use_empty=True)
root=Path(__file__).resolve().parents[1];assets=root/'Assets/Resources'
s=b.context.scene
s.render.engine='CYCLES';s.cycles.samples=46 if '--face' in sys.argv else 25;s.cycles.max_bounces=3;s.cycles.use_adaptive_sampling=True;s.cycles.adaptive_threshold=.043;s.cycles.adaptive_min_samples=5;s.cycles.sample_clamp_indirect=2;s.cycles.use_denoising=False
s.world=b.data.worlds.new('Ночь');s.world.color=(.026,.052,.127)
s.render.resolution_x=1440;s.render.resolution_y=810;s.render.resolution_percentage=100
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
 if m in (132,133,136):
  nt=nodes.new('ShaderNodeTexVoronoi');nt.feature='DISTANCE_TO_EDGE';nt.inputs['Scale'].default_value=23 if m==132 else 54
  nt.location=(-810,123)
  noise=nodes.new('ShaderNodeTexNoise');noise.inputs['Scale'].default_value=118;noise.location=(-810,-286)
  uv=nodes.new('ShaderNodeTexCoord');uv.location=(-1120,83)
  links.new(uv.outputs['Object'],nt.inputs['Vector']);links.new(uv.outputs['Object'],noise.inputs['Vector'])
  ramp=nodes.new('ShaderNodeValToRGB');ramp.location=(-539,124)
  ramp.color_ramp.elements[1].position=.19
  links.new(nt.outputs[0],ramp.inputs[0])
  mix=nodes.new('ShaderNodeMixRGB');mix.blend_type='MULTIPLY';mix.inputs[0].default_value=.86;mix.location=(-279,154)
  links.new(noise.outputs[0],mix.inputs[1]);links.new(ramp.outputs[0],mix.inputs[2])
  bump=nodes.new('ShaderNodeBump');bump.inputs['Strength'].default_value=.51 if m==132 else .26;bump.inputs['Distance'].default_value=.012 if m==132 else .004;bump.location=(-19,-242)
  links.new(mix.outputs[0],bump.inputs['Height']);links.new(bump.outputs['Normal'],bs.inputs['Normal'])
 if m in (102,126,135):
  links.new(col.outputs[0],bs.inputs['Emission Color']);bs.inputs['Emission Strength'].default_value=4.052 if m==135 else 3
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
  if key=="scar" or ('--face' in sys.argv and group not in ('drake','face')) or group=='house' or key in ['wheel','cart','dam','millPond','Загон','Канава','torch'] or key.startswith(('slab','sheep')):continue
  if group in actors:
   part=actors.index(group)
   if key=='gear':p+=Vector([.276,0,1.39])
   p+=Vector([(-2.25,.33,2.92)[part],(147.65,149,147.92)[part],3.15])
  elif group in ['drake','face']:
   p+=Vector([0,158,3.14])
   if group=='face':p+=Vector([0,-3.13,4.04])
  elif key!='Хребет' and key!='Горизонт' and v[:,2].max()<124:continue
  mesh=b.data.meshes.new(key)
  mesh.from_pydata(v[:,[0,2,1]].tolist(),[],np.vstack(faces)[:,::-1].tolist());mesh.update()
  for m in mats:mesh.materials.append(mat(m))
  mesh.polygons.foreach_set('material_index',np.repeat(np.arange(len(mats)),[len(a) for a in faces]).astype('i'))
  color=mesh.color_attributes.new(name='ink',type='FLOAT_COLOR',domain='POINT')
  color.data.foreach_set('color',np.column_stack([v[:,8:],np.ones(len(v))]).astype('f').ravel())
  mesh.polygons.foreach_set('use_smooth',np.ones(len(mesh.polygons),bool))
  o=b.data.objects.new(key,mesh);s.collection.objects.link(o);o.location=p
  if key=='jaw':o.rotation_euler.x=radians(18)
  if key in ('wing1','wing-1'):o.rotation_euler.y=radians(-11 if key=='wing1' else 11)
load('valley','valley_layout.json');load('world','layout.json')
for loc,col,energy,size in [((6,150,14),(.33,.56,1),1330,8),((0,153,4),(1,.275,.035),310,4),((2,161,10),(.47,.56,1),1270 if '--face' in sys.argv else 2170,6),((0,146,7),(1,.47,.16),630,5)]:
 b.ops.object.light_add(type='AREA',location=loc)
 o=b.context.object;o.data.color=col;o.data.energy=energy;o.data.shape='DISK';o.data.size=size
 o.rotation_euler=(Vector((0,157 if loc[1]>150 else 149,4.8))-o.location).to_track_quat('-Z','Y').to_euler()

for loc,col,power in [((.49,153.22,7.32),(.86,.035,1),227),((0,151,4.83),(1,.325,.1),186)]:
 b.ops.object.light_add(type='POINT',location=loc)
 lamp=b.context.object.data;lamp.color=col;lamp.energy=power;lamp.shadow_soft_size=1.8
b.ops.object.camera_add(location=(-6.75,138,6.66))
s.camera=o=b.context.object;o.data.lens=33
o.rotation_euler=(Vector((.12,156,6.16))-o.location).to_track_quat('-Z','Y').to_euler()
s.use_nodes=True;t=s.node_tree
g=t.nodes.new('CompositorNodeGlare');g.glare_type='FOG_GLOW';g.quality='HIGH';g.size=7;g.threshold=1.5;g.mix=0
t.links.new(t.nodes.get('Render Layers').outputs[0],g.inputs[0])
t.links.new(g.outputs[0],t.nodes.get('Composite').inputs[0])
if '--face' in sys.argv:
 s.world.use_nodes=True
 wn=s.world.node_tree.nodes;wl=s.world.node_tree.links
 sc=wn.new('ShaderNodeTexCoord')
 tint=wn.new('ShaderNodeTexGradient');tint.gradient_type='SPHERICAL'
 color=wn.new('ShaderNodeValToRGB')
 color.color_ramp.elements[0].color=(.006,.004,.014,1)
 color.color_ramp.elements[1].color=(.074,.072,.139,1)
 off=wn.new('ShaderNodeVectorMath');off.operation='DISTANCE';off.inputs[1].default_value=(.52,.47,0)
 wl.new(sc.outputs['Window'],off.inputs[0]);wl.new(off.outputs['Value'],color.inputs[0])
 color.color_ramp.elements[0].position=.12;color.color_ramp.elements[1].position=.78
 color.color_ramp.elements[0].color=(.042,.032,.073,1);color.color_ramp.elements[1].color=(.004,.005,.012,1)
 bg=wn.get('Background')
 wl.new(color.outputs[0],bg.inputs[0])
 o.location=Vector((11.33,146.83,7.76));o.data.lens=55
 o.rotation_euler=(Vector((.0,154.16,7.55))-o.location).to_track_quat('-Z','Y').to_euler()
if '--test' in sys.argv:
 s.render.resolution_percentage=52;s.cycles.samples=5
s.render.filepath=str(root.parent/('Onyx-head.png' if '--face' in sys.argv else 'Onyx.png'))
b.ops.render.render(write_still=True)
