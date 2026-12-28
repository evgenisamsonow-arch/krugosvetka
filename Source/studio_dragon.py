"""Blender studio scene with the nine articulated pieces from the Unity asset.
Run blender -b --factory-startup --disable-autoexec -P Source/studio_dragon.py.
"""
import math
from pathlib import Path
import sys
sys.argv.append('--face')
exec((Path(__file__).parent/'preview_onyx.py').read_text().split("s.render.filepath=")[0].replace('if key=="scar" or (','if ('))
def obj(name):return b.data.objects[name]
def empty(name):
 t=b.data.objects.new(name,None);s.collection.objects.link(t)
 return t
root_dragon=empty('Этерия • Дракон')
pivot=Vector((0,158,3.14))
for item in list(s.objects):
 if item!=root_dragon:item.location-=pivot
 if item.type=='MESH':
  item.parent=root_dragon
  for m in item.data.materials:
   if m:m.diffuse_color=(.78,.062,.91,1) if m.name=='M135' else (.26,.21,.34,1) if m.name=='M136' else (.118,.094,.156,1)
# Parent relative to the real pivots, before applying animated offsets.
neck=obj('neck');head=obj('headD');eyes=obj('eyes');jaw=obj('jaw')
for child,owner in [(eyes,head),(jaw,head),(head,neck)]:
 child.location-=owner.location
 child.parent=owner
scar=obj('scar');scar.hide_render=True;scar.hide_set(True)
for ob in list(s.objects):
 if ob.type=='LIGHT' and ob.data.type=='POINT' and ob.data.color.b>.74:
  ob.location-=neck.location+head.location
  ob.parent=head
for ob in list(s.objects):
 if ob.type!='MESH':continue
 uv=ob.data.uv_layers.new(name='Eteria')
 ob.data.update()
# Carry the game UVs across, independent of the studio's procedural bump maps.
with open(assets/'valley.bytes','rb') as f:
 n=lambda:struct.unpack('<i',f.read(4))[0]
 count=n()
 for entry in json.loads((assets/'valley_layout.json').read_text())['items']:
  attr=np.fromfile(f,'f',11*n()).reshape(-1,11)
  for _ in range(n()):
   n();f.seek(n()*4,1)
  if entry['group'] not in ('drake','face'):continue
  me=obj(entry['name']).data
  idx=np.empty(len(me.loops),np.int32);me.loops.foreach_get("vertex_index",idx)
  me.uv_layers.active.data.foreach_set("uv",attr[idx,6:8].astype('f').ravel())
 assert not f.read()
def ramp(t,a,c):
 u=max(0,min(1,(t-a)/(c-a)))
 return u*u*(3-2*u)
def euler(o,x,y,z,f):
 o.rotation_euler=tuple(radians(i) for i in (x,y,z));o.keyframe_insert('rotation_euler',frame=f)
def position(o,p,f):
 o.location=p;o.keyframe_insert('location',frame=f)
s.render.fps=24;s.frame_start=1;s.frame_end=156
for k,v in [('Снижение',1),('Касание земли',47),('Вдох',69),('Рёв',95),('Затихание',138)]:s.timeline_markers.new(k,frame=v)
for f in range(1,157):
 t=(f-1)/24
 air=1-ramp(t,.26,1.99);sweep=1-ramp(t,1.48,2.51)
 shock=math.sin(math.pi*ramp(t,1.87,2.45))
 roar=ramp(t,2.83,3.88)*(1-ramp(t,4.77,5.92))
 breath=math.sin(2.4*t)
 position(root_dragon,(0,air*3,air*5-.128*shock+.022*breath),f)
 euler(root_dragon,-air*6,0,0,f)
 for sign in (-1,1):
  sweep_angle=7+32*math.sin(t*7.1)*sweep-7*shock+8*roar+1.89*breath
  euler(obj('wing'+str(sign)),-sweep*9,-sign*sweep_angle,sign*sweep*15,f)
 euler(obj('tail'),5*air,0,-7*math.sin(t*1.63+.76),f)
 euler(neck,5*shock-2.3*breath+6*roar,0,-4*math.sin(1.62*t)-roar*6,f)
 euler(head,8-13*roar-1.96*breath,2.7*math.cos(t*1.75),-4*math.sin(t*1.42)+4*roar,f)
 euler(jaw,4+7*shock+roar*(22+4*math.sin(t*8.2))+6*air,0,0,f)
 blink=math.sin(math.pi*ramp(t,2.32,2.56))**2
 eyes.scale=(1,1,1-.95*blink);eyes.location.z=.211*blink
 eyes.keyframe_insert('scale',frame=f);eyes.keyframe_insert('location',frame=f)
 close=ramp(t,1.85,4.52)
 target=Vector((0,-.63-3.21*close,3.08+1.45*close+air*4.4))
 camera=s.camera;camera.data.lens=31+20*close;camera.data.keyframe_insert('lens',frame=f)
 position(camera,Vector((-3.22+14.28*close,-20.18+8.49*close,3.7+1.6*air+.88*close)),f)
 camera.rotation_euler=(target-camera.location).to_track_quat('-Z','Y').to_euler()
 camera.keyframe_insert('rotation_euler',frame=f)
for ob in [root_dragon,neck,head,jaw,eyes,obj('wing-1'),obj('wing1'),obj('tail'),s.camera]:
 assert ob.animation_data and ob.animation_data.action
for name,label in [('wing-1','Крыло Л'),('wing1','Крыло П'),('neck','Шея • печать'),('bodyD','Корпус'),('headD','Голова'),('eyes','Глаза'),('jaw','Челюсть'),('tail','Хвост'),('scar','Шрам • скрыт')]:
 obj(name).name=label
s.frame_set(112)
s.render.filepath='//Onyx/';s.render.image_settings.file_format='PNG'
s.cycles.samples=32
for area in b.context.screen.areas:
 if area.type=='VIEW_3D':
  space=area.spaces.active
  space.region_3d.view_perspective='CAMERA'
  space.overlay.show_overlays=False
  space.shading.color_type='MATERIAL'
b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=str(root.parent/'Onyx.blend'),compress=True)
print('Saved rigged chapter IV model',len([a for a in s.objects if a.type=='MESH']))
