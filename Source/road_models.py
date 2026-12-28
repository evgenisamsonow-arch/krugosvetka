"""Run with Blender 4.3 --background --factory-startup --disable-autoexec -P Source/road_models.py -- <Quaternius files directory>"""
import bpy, sys, math, struct
from pathlib import Path
import numpy as np
root=Path(__file__).resolve().parents[1]
indir=Path(sys.argv[-1])
models=sorted(indir.glob('2_*.gltf'))+sorted(indir.glob('3_*.gltf'))
# Order of motion clips: idle, pursuit, attack, death
monsters={
 '6_Spider.fbx':(.505,'Idle Walk Attack Death'),
 '7_Bat.fbx':(.404,'Flying Flying Attack Death'),
 '8_Zombie_Arm.gltf':(1.17,'Idle Run_Arms Punch Death'),
 '6_Rat.fbx':(.35,'Idle Run Attack Death'),
 '5_Ghost_Skull.gltf':(.58,'Flying_Idle Fast_Flying Headbutt Death')}
models.extend(sorted(indir.glob("11_*.fbx")))
models.extend(indir/k for k in monsters)
out=open(root/'Assets/Resources/road.bytes','wb')
def ints(*n):out.write(struct.pack('<'+'i'*len(n),*n))
def data(a,t):out.write(np.asarray(a,dtype=t).tobytes())
def mesh_coords(o,graph):
 m=o.evaluated_get(graph)
 v=np.empty(len(m.data.vertices)*3,np.float32)
 m.data.vertices.foreach_get("co",v)
 a=np.asarray(m.matrix_world)
 return (v.reshape(-1,3)@a[:3,:3].T+a[:3,3])[:,[0,2,1]]*[-1,1,-1]
def pigment(m):
 if m.name=='Atlas':return None
 palette={'Black':'21232b','Eyes':'ff5227','Main':'403746','Belly':'756066','Nose':'883b34','Material':'2f3541','Material.001':'f04a20','Grey':'524440','Pink':'a86150','Light':'eeb66d','BrakeLight':'a21b0b','Headlights':'bdb0a2'}
 palette.update(dict(Wood='805330',WoodSide='976636',Wood_Side='976636',DarkWood='51301d',Red='8c3126',Beige='cfb78e',Stone_Light='8d8a83',Stone_Dark='464850',Bag='96704a',Stone='462e24',Soup='473519',DarkMetal='37353b',Orange='935026',Hay='bc8d41',RoofTiles_Red='883228'))
 return np.frombuffer(bytes.fromhex(palette[m.name]),dtype=np.uint8)/255
def salvage(name,v):
 x,y,z=v.T
 cab='Truck' in name
 sports='Sports' in name
 # Fold the nose asymmetrically, bring the roof down and cant the chassis over the lost wheel.
 w=np.clip((z-(.62 if cab else .99))/(1.36 if cab else 1.78),0,1)
 dents=np.sin(14*z+2*x)*np.cos(3*x+4*y)
 z-=w*(.61+.17*x+.093*dents)
 x+=w*(.18+.04*dents)
 y+=w*(.103+.117*dents-.146*x)-np.maximum(0,y-1.18)*(.38 if sports else .22)*np.clip(.71+x*.4,0,1)
 y-=np.clip(.62*x+.2,0,1)*np.clip(z*.19+.47,0,1)*.5
 # Let three tyres and the broken front side settle under their own weight.
 # Each quarter interpolates the adjustment near the chassis centre.
 z0=(z.min()+z.max())*.5
 for _ in range(6):
  for sx in (-1,1):
   for sz in (-1,1):
    side=(x*sx>0)&((z-z0)*sz>0)
    contact=y[side].min()
    y-=contact*np.clip(.5+x*sx*.81,0,1)*np.clip(.5+(z-z0)*sz*.78,0,1)
 # Bent pillars, collapsed hood and rim of the wheel arch, keeping contact vertices fixed.
 y-=np.clip(y-.88,0,.96)*np.clip(.42+x*.4,0,1)*np.clip(z*.38+.66,0,1)*.4
def animate(clip,k,n):
 a=next(a for a in bpy.data.actions if a.name.endswith('_'+clip) or a.name==clip+'_CharacterArmature')
 if rig.animation_data.action!=a:rig.animation_data.action=a
 f=a.frame_range[0]+(a.frame_range[1]-a.frame_range[0])*k/(n-1)
 scene.frame_set(int(f),subframe=f-int(f));bpy.context.view_layer.update()
 graph=bpy.context.evaluated_depsgraph_get()
 return np.vstack([mesh_coords(o,graph) for o in objs])*scale
ints(101,len(models))
for path in models:
 bpy.ops.wm.read_factory_settings(use_empty=True)
 name=path.stem.split("_",1)[1]
 animated=path.name in monsters
 if path.suffix=='.fbx':bpy.ops.import_scene.fbx(filepath=str(path))
 else:bpy.ops.import_scene.gltf(filepath=str(path))
 scene=bpy.context.scene
 objs=[m for m in scene.objects if m.type=='MESH' and m.data.materials and not(name.startswith('Vehicle') and m.name=='FrontWheel_R')]
 png=next((i for i in bpy.data.images if i.size[0] and 'Atlas' in i.name),None)
 if png:
  img=np.array(png.pixels[:]).reshape(png.size[1],png.size[0],4)[:,:,:3]
 idx=[];verts=[];colors=[];ind=[];off=0;mapping={}
 for ob in objs:
  mesh=ob.data;mesh.calc_loop_triangles()
  verts.append(mesh_coords(ob,bpy.context.evaluated_depsgraph_get()))
  mats=[pigment(m) for m in mesh.materials]
  for f in mesh.loop_triangles:
   for li in list(f.loops)[::-1]:
    i=mesh.loops[li].vertex_index+off
    c=mats[f.material_index]
    if c is None:
     u,v=mesh.uv_layers.active.data[li].uv
     c=img[int(v*len(img))%len(img),int(u*img.shape[1])%img.shape[1]]
    if name=='Ghost_Skull':c=c*.54+np.array([.012,.052,.073])
    elif name=='Zombie_Arm':c=c*[.55,.91,1.11]+[.012,.031,.078]
    key=(i,tuple(np.round(c,3)))
    if key not in mapping:
     mapping[key]=len(idx);idx.append(i);colors.append(c)
    ind.append(mapping[key])
  off+=len(mesh.vertices)
 v=np.vstack(verts)
 clips=[]
 if animated:
  rig=next(o for o in scene.objects if o.type=='ARMATURE')
  if not rig.animation_data:rig.animation_data_create()
  for t in rig.animation_data.nla_tracks:t.mute=True
  scale,keys=monsters[path.name]
  for k,clip in enumerate(keys.split()):
   n=[19,15,19,20][k]
   poses=np.stack([animate(clip,i,n) for i in range(n)])
   assert np.amax(abs(poses))<7,(name,np.amax(abs(poses)))
   clips.append(poses[:,idx])
  v=clips[0][0]
  shift=0 if name in ['Bat','Ghost_Skull'] else v[:,1].min()
  for frames in clips:frames[:,:,1]-=shift
  print('CLIPS',name,[np.round(np.ptp(c,axis=0).max(),3) for c in clips],v.min(0),v.max(0))
 else:
  v=v[idx]
  if path.name.startswith("11_"):v*=dict(Hay=5.4,Crate=4.6,Bags=4.5,Well=2.25,Cart=3.08,MarketStand_1=2.59).get(name,3.1)
  if name.startswith('Vehicle'):salvage(name,v)
  v[:,1]-=v[:,1].min()
  v[:,[0,2]]-=(v[:,[0,2]].min(0)+v[:,[0,2]].max(0))/2
 colors=np.array(colors)
 if not animated:
  x,y,z=v.T
  dust=np.clip(.4-.58*y+.16*np.sin(9.1*z+.37*x),0,.57)
  if name.startswith('Vehicle'):
   dust+=.24*np.clip(z*.6,0,1)
   damage=(.46+.24*np.cos(x*13+y*7)+.30*np.sin(y*6+z*12))*np.clip(z*.45+.7,0,1)
   colors=colors*(1-.77*damage[:,None])+np.array([.17,.055,.026])*damage[:,None]
  colors=colors*.83+.032
  colors=colors*(1-dust[:,None])+np.array([.31,.202,.132])*dust[:,None]
 elif name=='Spider':
  colors+=np.clip(v[:,1:2]-.42,0,.6)*[.23,.044,.013]
 # Quantized animation samples use absolute positions. No external loader, skeleton or hidden Blender objects.
 b=name.encode();ints(len(b));out.write(b);ints(len(v),len(ind),len(clips))
 data(np.rint(np.clip(colors,0,1)**2*255),'u1');data(ind,'<u2')
 if clips:
  for frames in clips:
   ints(len(frames));data(np.rint(frames*4000),'<i2')
 else:data(v,'<f4')
 print('EXPORTED',name,len(v),len(ind)//3,np.round(np.mean(colors,axis=0),2))
out.close()
