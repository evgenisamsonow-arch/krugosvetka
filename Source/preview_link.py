"""Read the Unity mesh packs. A Blender studio view of the hall, sentry and ring."""
from pathlib import Path
base=(Path(__file__).parent/'preview_trail.py').read_text()
exec(base.split("layout=json.loads")[0].replace('101,142,146','101,142,146,147,148').replace("3.6 if m==142 else 86","2 if m in (142,147) else 63").replace('if m in (102,145):','''if m not in (102,145):
  links.new(col.outputs[0],bs.inputs['Emission Color']);bs.inputs['Emission Strength'].default_value=.105
 if m in (102,145):
  mm.cycles.emission_sampling='NONE' '''))
s.render.resolution_x=1280;s.render.resolution_y=720
s.cycles.samples=12;s.cycles.max_bounces=1;s.cycles.sample_clamp_direct=5
s.world.color=(.32,.418,.52);s.world.cycles.sampling_method='NONE'
s.view_settings.look='AgX - Medium High Contrast'
s.use_nodes=True; tree=s.node_tree;tree.nodes.clear()
rl=tree.nodes.new('CompositorNodeRLayers');gl=tree.nodes.new('CompositorNodeGlare');gl.glare_type='FOG_GLOW';gl.quality='HIGH';gl.size=7;gl.threshold=.92
out=tree.nodes.new('CompositorNodeComposite')
tree.links.new(rl.outputs[0],gl.inputs[0]);tree.links.new(gl.outputs[0],out.inputs[0])
for key in ['reach','relay']:
 libcode=base[base.index('layout=json.loads'):base.index("for d in layout['instances']")].replace("'reach", "'"+key)
 if key=='reach':libcode=libcode.replace("if item['group'] not in ['template','prop'] and v[:,2].max()+p[2]<2209:continue","if item['group']!='template':continue")
 else:libcode=libcode.replace("lib={}","")
 exec(libcode)
for d in layout['instances']:
 if d['p'][2]>3990:place(d['name'],d['p'],d['s'],d['yaw'])
exec(base[base.index("b.ops.object.light_add(type='SUN'"):base.index("area((-4,2303,81)")])
exec(base[base.index("def frame("):base.index("if '--basin'")])
def lightmat(name,col,energy):
 m=b.data.materials.new(name);m.use_nodes=True;bs=m.node_tree.nodes.get('Principled BSDF')
 bs.inputs['Emission Color'].default_value=(*col,1);bs.inputs['Emission Strength'].default_value=energy
 m.cycles.emission_sampling='NONE';return m
gold=lightmat('Два мира',(1,.386,.057),6.1);dim=lightmat('Меридианы',(1,.34,.06),1.53)
cyan=lightmat('Экран',(.036,.563,.671),1.82);hot=lightmat('Слежение',(1,.028,.016),8)
def line(pts,r,m):
 cr=b.data.curves.new('Проекция','CURVE');cr.dimensions='3D';cr.bevel_depth=r;cr.bevel_resolution=1;cr.resolution_u=2
 sp=cr.splines.new('POLY');sp.points.add(len(pts)-1)
 sp.points.foreach_set('co',np.column_stack([pts,np.ones(len(pts))]).astype(np.float32).flatten())
 obj=b.data.objects.new('Линия',cr);s.collection.objects.link(obj);cr.materials.append(m)
from math import sin,cos,tau,sqrt
for d in [-1,1]:
 c=1.14*d
 for i in range(7):
  a=i*tau/14
  line([(c+.588*cos(t)*cos(a),5080.57+.588*cos(t)*sin(a),6.91+.588*sin(t)) for t in np.linspace(0,tau,87)],.005 if i else .01,dim if i else gold)
 for j in range(-4,5):
  h=j*.122;r=sqrt(.588**2-h*h)
  line([(c+r*cos(t),5080.57+r*sin(t),6.91+h) for t in np.linspace(0,tau,87)],.004,dim)
line([(-.56,5080.57,6.91),(.56,5080.57,6.91)],.012,gold)
line([(.117*cos(t),5080.57,6.91+.117*sin(t)) for t in np.linspace(0,tau,60)],.014,gold)
line([(0,5080.57,5.6),(0,5080.57,6.91)],.006,dim)
for j in range(11):
 a=-.85+j*.109
 line([(-.952,5080+a,5.393+.27*a),(.952,5080+a,5.393+.27*a)],.004,cyan)
line([(-.078,4102.923,6.85),(.078,4102.923,6.85)],.024,hot)
area((0,5078,7.45),(0,5080,5.19),(1,.46,.139),84,3)
area((3,5082,8),(0,5080,5),(.24,.64,1),190,4)
area((-4,5089,10),(0,5094,6),(.22,.61,1),570,6)
area((0,4100,6.6),(0,4103,6.6),(.66,.77,1),88,3)
area((1,4105,9),(0,4103,6.6),(1,.41,.128),251,3)
if '--outside' not in sys.argv:frame((1.57,5074.62,6.83),(0,5080,6.12),37,'Link')
if '--hall' not in sys.argv:
 frame((-1.77,4099.52,6.55),(0,4103.42,6.86),39,'Sentry')
 frame((-48,4924,69),(0,5065,5),31,'Ring')
