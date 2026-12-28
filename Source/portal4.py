"""blender --background --factory-startup --disable-autoexec -P Source/portal4.py"""
import bpy as b
from pathlib import Path
import numpy as np,json,struct,math
from mathutils import Vector,Matrix
base=Path(__file__).resolve().parent
assets=base.parent/'Assets/Resources'
b.ops.wm.open_mainfile(filepath=str(base/'Portal-original.blend'),use_scripts=False)
s=b.context.scene
s.frame_set(121)
items={a['id']:a for a in json.loads((assets/'layout.json').read_text())['items'] if a['group']=='Адриан'}
actor='Адриан'
f=open(assets/'world.bytes','rb')
def n():return struct.unpack('<i',f.read(4))[0]
for k in range(n()):
 v=np.fromfile(f,'<f4',n()*11).reshape(-1,11)
 ids=[]; polys=[]
 for j in range(n()):
  ids.append(n());polys.append(np.fromfile(f,'<i4',n()).reshape(-1,3))
 if k not in items:continue
 part=items[k];obj=s.objects[actor+' / '+part['name']]
 mesh=b.data.meshes.new('Этерия IV • '+part['name'])
 mesh.from_pydata(v[:,[0,2,1]].tolist(),[],np.concatenate(polys)[:,::-1].tolist())
 mesh.update()
 mesh.polygons.foreach_set('use_smooth',np.ones(len(mesh.polygons),bool))
 col=mesh.color_attributes.new(name='Pigment',type='FLOAT_COLOR',domain='POINT')
 col.data.foreach_set('color',np.column_stack([v[:,8:],np.ones(len(v))]).astype('f').ravel())
 for m in ids:
  mat=b.data.materials.get('Адриан • '+str(m))
  if mat is None:
   mat=b.data.materials.new('Адриан • '+str(m));mat.use_nodes=True
   nt=mat.node_tree;node=nt.nodes.new('ShaderNodeVertexColor');node.layer_name='Pigment';node.location=(-520,245)
   bs=nt.nodes.get('Principled BSDF')
   nt.links.new(node.outputs[0],bs.inputs['Base Color'])
   bs.inputs['Metallic'].default_value=.62 if m in (101,123) else .04
   bs.inputs['Roughness'].default_value=.32 if m in (101,123) else .59
   if m in (102,126):
    bs.inputs['Emission Color'].default_value=(.07,.77,1,1);bs.inputs['Emission Strength'].default_value=2.4
   if m in (123,124,125):
    tex=nt.nodes.new('ShaderNodeTexNoise');tex.location=(-620,-60);tex.inputs['Scale'].default_value=162
    bump=nt.nodes.new('ShaderNodeBump');bump.location=(-345,-65);bump.inputs['Strength'].default_value=.17;bump.inputs['Distance'].default_value=.002
    nt.links.new(tex.outputs[0],bump.inputs['Height']);nt.links.new(bump.outputs[0],bs.inputs['Normal'])
  mesh.materials.append(mat)
 mesh.polygons.foreach_set('material_index',np.repeat(np.arange(len(ids)),[len(ff) for ff in polys]).astype('i'))
 obj.data=mesh
 # New head socket is higher than the old one. Delta preserves the animation curves.
 obj.delta_location=Vector(part['p']).xzy-obj.location
 if part['name'] in ['armL','armR']:
  sign=1 if part['name']=='armR' else -1
  for fr,a in [(1,0),(29,.04),(54,.59),(80,.45),(126,.24),(150,.21),(168,.24),(180,.18),(205,0),(240,0)]:
   obj.delta_rotation_euler.z=a*sign
   obj.keyframe_insert('delta_rotation_euler',frame=fr,index=2)
for name,fr in [('Ладони',30),('Искра',57),('Рост шара',95),('Посыл',156),('Печать',201),('Открытие',217)]:
 s.timeline_markers.new(name,frame=fr)
s.frame_set(142)
s.render.fps=24
s.render.fps_base=1.
s.render.filepath='//Adrian-Portal/'
b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=str(base/'Adrian-Portal.blend'),compress=True)
# Sample evaluated curves and hierarchy in Blender, without any Unity importer dependency.
swap=Matrix(((1,0,0,0),(0,0,1,0),(0,1,0,0),(0,0,0,1)))
out=open(assets/'passage.bytes','wb')
def write(fmt,*args):out.write(struct.pack('<'+fmt,*args))
def txt(a):
 u=a.encode();write('H',len(u));out.write(u)
nodes=[s.objects[actor]]+[s.objects[actor+' / '+i] for i in ['body','head','armL','armR','legL','legR','gear']]+[s.camera]
nodes+=list(b.data.collections['Заклинание_портала'].objects)
nodes=[o for o in dict.fromkeys(nodes) if o.name!='Пол студии']
nodes+=[o for o in s.objects if o.name in ('Свет маны','Свет портала') and o not in nodes]
write('4i',404,len(nodes),240,24)
dg=b.context.evaluated_depsgraph_get()
for i,o in enumerate(nodes):
 txt(o.name)
 txt(o.active_material.name if o.active_material else '')
 if i<9 or o.type in ('EMPTY','LIGHT'):
  write('i',0);continue
 ev=o.evaluated_get(dg);me=ev.to_mesh()
 me.calc_loop_triangles()
 p=np.array([tuple(v.co) for v in me.vertices],dtype='<f4')
 assert len(p)
 write('i',len(p));out.write(p[:,[0,2,1]].astype('<f4').tobytes())
 idx=np.array([tuple(poly.vertices) for poly in me.loop_triangles],dtype='<i4')
 write('i',idx.size);out.write(idx[:,::-1].tobytes())
 ev.to_mesh_clear()
for frame in range(1,241):
 s.frame_set(frame)
 for i,o in enumerate(nodes):
  wm=o.matrix_local if i<8 else o.matrix_world
  q=swap@wm@swap
  p,rot,sc=q.decompose()
  w=0 if o.hide_render else 1
  if i==8:
   d=wm.to_quaternion()
   forward=(d@Vector((0,0,-1))).xzy
   up=(d@Vector((0,1,0))).xzy
   write('11f',*p,*forward,*up,o.data.lens,1)
  else:
   if o.type=='LIGHT':w=o.data.energy
   write('11f',*p,rot.x,rot.y,rot.z,rot.w,*sc,w)
out.close()
print('tracks',len(nodes),[o.name for o in nodes])
s.frame_set(146)
s.render.engine='CYCLES';s.cycles.samples=14;s.cycles.use_denoising=False
s.render.resolution_x=1120;s.render.resolution_y=630;s.render.resolution_percentage=100
s.render.image_settings.file_format='PNG';s.render.filepath=str(base.parent.parent/'Eteria-Adrian-Portal.png')
b.ops.render.render(write_still=True)
