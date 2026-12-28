"""Render actual meshes and a frame of each deformation clip. This is an asset study, not a Unity screenshot."""
from pathlib import Path
import sys,math
sys.path.insert(0,str(Path(__file__).parent))
from road_data import library
p=(Path(__file__).parent/'preview_trail.py').read_text()
exec(p.split('layout=json')[0])
exec(p[p.index('def area('):p.index('area((-4,2303')])
s.render.resolution_x=1320;s.render.resolution_y=660;s.cycles.samples=29;s.cycles.max_bounces=2
lib=library()
def place(name,x,y,yaw,clip=0,k=0,scale=1):
 v,i,c,a=lib[name]
 if a:v=a[clip][k]
 mesh=b.data.meshes.new(name)
 mesh.from_pydata(v[:,[0,2,1]].tolist(),[],i[:,::-1].tolist())
 mesh.update();mesh.materials.append(mat(100 if a else 101))
 col=mesh.color_attributes.new(name='ink',type='FLOAT_COLOR',domain='POINT')
 col.data.foreach_set('color',np.column_stack([c**2.35,np.ones(len(c))]).astype('f').ravel())
 obj=b.data.objects.new(name,mesh);s.collection.objects.link(obj)
 obj.location=(x,y,-v[:,1].min()*scale if not a else 0)
 obj.scale=(scale,)*3;obj.rotation_euler.z=-math.radians(yaw)
 if not a:
  bevel=obj.modifiers.new('Edges','BEVEL');bevel.width=.004;bevel.segments=2
s.world.color=(.086,.115,.164)
b.ops.mesh.primitive_plane_add(size=800,location=(0,0,-.013))
m=b.data.materials.new('Slate');m.diffuse_color=(.084,.097,.113,1);b.context.object.data.materials.append(m)
area((1,0,9),(0,0,1),(.77,.88,1),1370,6)
area((-6,-3,4),(0,0,1),(1,.73,.58),723,4)
area((4,-3.8,3),(2,0,.7),(.84,.78,.69),467,6)
area((0,4,3),(0,0,.7),(.27,.71,1),2056,5)
area((-6,4,6),(-2,0,1),(1,.45,.13),1743,4)
b.ops.object.camera_add()
s.camera=b.context.object
def render(p,q,lens,key):
 s.camera.location=p;s.camera.data.lens=lens
 s.camera.rotation_euler=(Vector(q)-Vector(p)).to_track_quat('-Z','Y').to_euler()
 s.render.filepath=str(src.parent/('Eteria-'+key+'.jpg'));b.ops.render.render(write_still=True)
place('Zombie_Arm',.18,-.62,166,1,11,1.23)
place('Spider',-2.6,-1.41,152,2,7)
place('Rat',2.28,-2.21,215,1,2,1.3)
place('Ghost_Skull',3.72,.66,211,1,8,1.28)
place('Bat',-2.88,.59,164,1,5,1.44)
place('Vehicle_Sports',1.77,3,225,scale=.83)
place('TrafficCone_2',-4.86,-1.22,145)
place('Wheel',4,-1.23,167)
place('Barrel',-4.59,2,131)
place('Container_Red',-3.97,4.53,197)
place('StreetLights',5.49,2.75,266)
render((0,-11.14,3.41),(0,.3,1.05),41,'Road')
for o in list(s.objects):
 if o.type=='MESH' and o.name!='Plane':b.data.objects.remove(o,do_unlink=True)
place('Vehicle_Pickup_Armored',-3.71,1.68,142)
place('Vehicle_Sports',1.35,-.03,219)
place('Vehicle_Truck',2.52,6.51,202)
place('Vehicle_Pickup',-5.88,7.76,129)
place('Container_Green',-1.99,6.24,34)
place('Wheel',-.06,-2.58,13)
place('Pallet_Broken',-2.22,-1.77,259)
place('TrafficCone_2',4.36,-1.34,231)
place('TrafficBarrier_1',-5.12,-.51,187)
place('TrafficCone_2',-3.64,-1.18,234)
place('Barrel',5.48,2.13,254)
place('TrafficLight_2',5.88,3.12,221)
render((3.4,-13.44,5.10),(0,1.54,1.34),39,'Wrecks')
