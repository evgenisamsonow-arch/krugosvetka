"""Studio relighting of the meshes and instances in crossing.bytes via Blender."""
from pathlib import Path
base=(Path(__file__).parent/'preview_trail.py').read_text()
pre=base[:base.index("place('dais'")].replace("'reach","'crossing").replace('101,142,146','101,142,146,147,148').replace('101,146)','101,146,148)').replace("if item['group'] not in ['template','prop']:place(name,p)","if item['group']!='template' and not name.endswith(('wrap','heat')):place(name,p)")
exec(pre)
exec(base[base.index('def area('):base.index('area((-4,2303')])
exec(base[base.index('def frame('):base.index("if '--basin'")])
s.cycles.samples=46;s.cycles.max_bounces=1;s.render.resolution_x=992;s.render.resolution_y=558
s.world.color=(.32,.384,.51);s.cycles.sample_clamp_indirect=1.45;s.cycles.sample_clamp_direct=3.6
b.ops.object.light_add(type='SUN',location=(0,7170,20))
o=b.context.object;o.data.energy=2.24;o.data.angle=.106;o.data.color=(1,.84,.63);o.rotation_euler=(.63,-1.04,-.43)
area((1.9,7194,5.13),(6.5,7200,.2),(.2,.78,1),1130,4)
area((9,7202,5.1),(5.5,7199,.6),(1,.44,.13),1500,3.14)
area((4.2,7198,-.28),(6.5,7198,-.78),(.18,.6,1),237,1.27)
area((-.2,7150,6.3),(-3.1,7159,1.3),(1,.38,.12),1480,5)
area((1,7152,5.2),(-2.3,7140,.47),(.24,.73,1),1220,6)
area((3.6,7849,4),(6.21,7852,1),(.31,.62,1),940,3.7)
area((10,7854,6.3),(6.3,7849,1),(1,.39,.12),2580,4.4)
frame((-.11,7192.57,2.58),(6.46,7199.68,.57),28,'Shuttle')
frame((1.51,7135.15,2.15),(-1.56,7157,3.24),24,'Platform')
frame((6.25,7843.5,2.46),(6.47,7852.73,2.34),24,'Break')
