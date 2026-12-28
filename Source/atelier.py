"""Bake detailed character overlays after sculpt.py, preserving original mesh data."""
from pathlib import Path
root=Path(__file__).resolve().parent
exec((root/'sculpt.py').read_text().split('# Raven,')[0].replace("assert not any(o['group']=='Ворон'","assert not any(o['group']=='Архив'"))
for o in items:
 if o['group'] in ('Рейман','Хура','Адриан') and o['name'] in ['head','body','armR','armL','legR','legL']:o['group']='Архив'
# The actor rig and gear pivots stay in Blender coordinates converted to Unity.
steel,gilt,hide,buckle,thread='72889b','b88a49','513122','dfb365','ac815a'
def move(a,p):
 for obj in verts[a:]:obj[:,:3]+=p
def profile(zlines,c,m,x=0):
 i=len(verts);lathe(zlines,c,m,40);move(i,[x,0,0])
def head(hero):
 global offset
 model=np.load(root/'Heads'/(['Bronze','Ginger','Freckles'][hero]+'.npz'))
 b=model['v'];b[:,8:]*=[.83,1,1.07]
 verts.append(b);faces[120]=[model['f'].ravel()];offset=len(b)
 # eyes, iris, pupil, limbal ring and catch light
 for sign in [-1,1]:
  cx=sign*.293
  for zz,rad,depth,tint in [(1.304,.16,.151,'c9c1aa'),(1.445,.061,.012,'261c19'),(1.449,.051,.012,['406973','506848','70472d'][hero]),(1.456,.027,.006,'0f1215')]:
   oval((cx,8.198,zz),(rad,rad,depth),tint,121,k=24)
  oval((cx+.018,8.217,1.461),(.009,)*3,'fff8e6',102,k=10)
  a=np.linspace(0,1,21)
  for j in range(5):
   pipe([(sign*(.097+.445*t),8.363+.05*sin(3.5*t)+j*.006,1.554-.137*t*t+.004*j) for t in a],np.linspace(.013,.001,len(a)),'372420' if hero!=1 else '693d28',122,6)
 # Tapered locks covering a close fitting dark underlayer.
 shades=[['241614','341e18','40251b','533229'],['512919','6e3721','82472c','985538'],['211716','211b1c','312525','3c3133']][hero]
 def length(a):
  t=abs((a+pi)%tau-pi)
  return np.interp(t,[0,.65,1.23,1.64,2.2,pi],[1.15,1.32,1.79,1.65,2.05,2.5])
 def hair(a,b,r):
  return np.array([.806*sin(a)*sin(b),8.3+1.115*cos(b),.58+1.096*cos(a)*sin(b)])+r*np.array([sin(a)*sin(b),cos(b),cos(a)*sin(b)])
 sheet([[hair(a,t*length(a),.014) for a in np.linspace(-pi,pi,73)] for t in np.linspace(.001,1,22)],shades[0],122,True)
 for layer in range(3):
  for j in range(76):
   a=tau*(j+rng.random()*.7)/76;f=max(cos(a),0)
   stop=length(a)+rng.uniform(-.02,.21)-layer*.063
   curl=[.73,-.39,.58][hero]+rng.uniform(-.12,.12)
   start=stop*(.45 if layer==0 else (.16 if layer==1 else .002))
   amp=rng.uniform(.045,.105);bar=rng.uniform(.061,.11)
   ribbon=[]
   for t in np.linspace(0,1,13):
    ang=a+curl*(1-t)**1.3
    phi=start+(stop-start)*t
    width=bar*(1-t**3.6)+.001
    ribbon.append([hair(ang+width*k,phi,.015+.028*layer+amp*sin(pi*t)*(1+.6*f)-.043*k*k+.013*cos(10*k)-.04*t**8) for k in np.linspace(-1,1,7)])
   sheet(ribbon,rng.choice(shades),122,True)
 if hero==1:
  for k in range(18):
   a=k*tau/18
   pipe([(.16*sin(a+u*1.6),8.16-1.45*u,-.482+.16*cos(a+u*1.6)+.14*u) for u in np.linspace(0,1,17)],np.linspace(.066,.027,17),rng.choice(shades),122,7)
  oval((0,7.26,-.41),(.229,.083,.216),gilt,101)
 for part in verts:
  part[:,:3]=(part[:,:3]-[0,8.18,.515])*.125
 save('head',name,(0,1.708,.015))
def rivet(p,r=.011):oval(p,(r,)*3,buckle,101,k=10)
def gem(p,r):
 for z,w,t,c,m in [(0,r,.022,'35251c',125),(.013,r*.87,.018,gilt,101),(.021,r*.76,.015,'224455',123),(.033,.41*r,.011,gilt,101),(.041,.29*r,.01,'35ecee',126)]:
  oval(np.array(p)+[0,0,z],(w,w,t),c,m,k=24)
 for a in np.arange(8)*pi/4:
  rod(np.array(p)+[r*.4*sin(a),r*.4*cos(a),.036],np.array(p)+[r*.71*sin(a),r*.71*cos(a),.034],[.004,.001],buckle,101)
def clasp(x,y,z,w,h):
 corners=[(x+dx*w*.5,y+dy*h*.5,z) for dx,dy in [(-1,1),(1,1),(1,-1),(-1,-1),(-1,1)]]
 for a,b in zip(corners,corners[1:]):rod(a,b,.007,gilt,101)
 rod((x,y,z+.001),(x,y+h*.53,z+.001),.0035,buckle,101)
def outfit(i):
 # Pleats on the surcoat and a two-tone travelling cape.
 lathe([(.67,.252,.169),(.83,.235,.177),(.95,.194,.142),(1.09,.17,.139),(1.22,.204,.157),(1.334,.238,.171),(1.426,.247,.149),(1.477,.14,.115)],coat,124,64,.029)
 lathe([(1.402,.108,.093),(1.59,.089,.079),(1.68,.087,.078)],'a86445',120)
 for band in range(3):
  low=[0,.022,.036][band];high=[.022,.036,1][band]
  sheet([[(u*(.374-.153*t),.596+.86*t+.052*u*u,-.294+.154*t+.037*cos(21*u+.96*t)+.02*sin(7*t)) for u in np.linspace(-1,1,56)] for t in np.linspace(low,high,22)],[scarf,gilt,scarf][band],124 if band!=1 else 101,True)
 # Belt, braces and hand-sewn seams.
 lathe([(.872,.226,.183),(.963,.201,.158)],hide,125,48)
 clasp(0,.918,.184,.113,.085)
 for s in [-1,1]:
  for a in [-1,1]:
   lathe([(.916+a*.042,.217,.18),(.922+a*.042,.217,.18)],thread,125)
  for y in [.92,1.09,1.27]:
   rivet((s*.147,y,.127),.008)
  pipe([(s*x,y,z) for x,y,z in [(.123,.944,.12),(.123,1.094,.11),(.143,1.298,.125),(.169,1.444,.084),(.148,1.486,-.084)]],.035,hide,125,10)
  clasp(s*.132,1.116,.154,.066,.05)
  for y in np.arange(.966,1.311,.022):rod((s*.122,y,.15),(s*.122,y+.012,.15),.002,thread,124,5)
 # Folded scarf surrounds the collar; chest centre remains free for the story gem.
 def fold(a,t):
  bulge=.011*sin(7.6*pi*t+.8*sin(3*a))
  x=(.265-.167*t+bulge)*sin(a)
  y=1.425+.136*t-.113*max(0,cos(a))**3*(1-.78*t)+.016*sin(3*a+4*t)+.007*cos(5*a+6*t)
  z=(.21-.094*t+bulge)*cos(a)
  return (x,y,z)
 for bot,top in [(0,.038),(.038,1)]:
  sheet([[fold(a,t) for a in np.linspace(-pi,pi,72)] for t in np.linspace(bot,top,3 if not bot else 32)],scarf if bot else gilt,124 if bot else 101)
 lathe([(1.463,.121,.118),(1.516,.129,.13),(1.545,.119,.128),(1.55,.084,.086)],scarf,124)
 gem((-.144,1.39,.17),.059)
 # Leather pack with bedroll, tipped straps, stitches and a mechanical compass.
 box((0,1.183,-.256),(.423,.492,.171),hide,125)
 box((0,1.307,-.351),(.43,.202,.037),'442b21',125)
 box((0,1.034,-.362),(.345,.148,.06),'583928',125)
 box((0,1.254,-.377),(.105,.055,.008),'292728',123)
 box((0,1.254,-.383),(.069,.023,.006),'34e7ff',126)
 rod((-.285,1.46,-.27),(.285,1.46,-.27),.089,coat,124,32)
 for s in [-1,1]:
  oval((.284*s,1.46,-.27),(.005,.089,.089),coat,124)
  for x in [.249,.138]:
   rod((s*(x-.012),1.46,-.27),(s*(x+.012),1.46,-.27),.094,hide,125,24)
  box((s*.14,1.218,-.392),(.043,.484,.014),'351f19',125)
  for y in [1.053,1.338]:clasp(s*.14,y,-.405,.063,.051)
  for y in np.arange(.99,1.412,.021):
   rod((s*.124,y,-.4),(s*.124,y+.009,-.4),.0016,thread,124,5)
  rod((s*.244,1.03,-.235),(s*.244,1.337,-.235),.045,hide,125,16)
  for h in [1.058,1.29]:rod((s*.244,h,-.235),(s*.244,h+.018,-.235),.049,gilt,101)
 for z,r,color in [(-.392,.101,'231818'),(-.399,.093,gilt),(-.408,.084,'244556')]:oval((0,1.103,z),(r,r,.012),color,101,k=28)
 for a in np.arange(24)*pi/12:
  rod((.068*sin(a),1.103+.068*cos(a),-.424),(.081*sin(a),1.103+.081*cos(a),-.424),.0027,gilt,101,5)
 for s in [-1,1]:
  rod((0,1.103,-.428),(s*.021,1.103+s*.071,-.428),[.014,.001],'36e8f4' if s==1 else gilt,126 if s==1 else 101)
 rivet((0,1.103,-.437),.012)
 save('body',name)
 for s in [-1,1]:
  side='L' if s<0 else 'R'
  lathe([(-.58 if s<0 else -.674,.048,.053),(-.584,.059,.06),(-.49,.081,.078),(-.35,.066,.07),(-.24,.091,.084),(-.128,.096,.108),(.022,.108,.107)],coat,124,36,.027)
  lathe([(-.569,.061,.064),(-.365,.084,.085)],hide,125)
  for y in [-.56,-.405]:
   r=.068+(y+.56)*.124;lathe([(y,r,r),(y+.016,r+.002,r+.002)],gilt,101)
  if s<0:
   # Gloved palm faces the crystal when the free arm swings forward.
   oval((0,-.611,.002),(.053,.081,.031),'38241c',125,k=24)
   oval((.036,-.612,.014),(.026,.047,.027),hide,125,k=16)
   for u in range(4):
    x=(u-1.5)*.024
    run=[.068,.088,.096,.083][u]
    base=-.654 if u==0 else -.662
    q=np.array([[x*(1+.67*t),base-run*t,.004+.014*t+.039*t**2.6] for t in np.linspace(0,1,9)])
    pipe(q,[.014,.014,.013,.012,.012,.011,.011,.009,.005],hide,125,12)
    oval(q[-1],(.009,.009,.009),hide,125)
    rod(q[2],q[3],.0136,'261b18' if u!=2 else gilt,101 if u==2 else 125,14)
    oval(q[4],(.012,.012,.012),'47291e',125)
   pipe([(.026,-.583,.009),(.054,-.604,.036),(.071,-.619,.056),(.072,-.649,.08),(.067,-.657,.084)],[.022,.021,.018,.015,.006],hide,125,18)
   oval((.069,-.651,.08),(.013,.014,.012),hide,125)
   lathe([(-.588,.058,.053),(-.573,.06,.055)],'231816',125)
   lathe([(-.586,.059,.054),(-.581,.06,.055)],gilt,101)
  else:
   oval((0,-.638,.021),(.062,.091,.077),'38241c',125)
   for k in range(4):
    oval((-s*.024,-.666,-.024+.029*k),(.044,.054,.018),hide,125)
  for j in range(3):
   y=-.165+j*.07;r=.111+j*.012
   lathe([(y,r,.132+.009*j),(y+.035,r,.132+.009*j),(y+.068,r*.96,.12+.01*j),(y+.115,r*.73,.108),(y+.148,r*.44,.065),(y+.162,.002,.002)],steel if i==0 or j!=2 else coat,123 if i==0 or j!=2 else 124,48)
   lathe([(y-.003,r+.004,.136+.009*j),(y+.011,r+.003,.136+.009*j)],gilt,101,48)
   for a in np.arange(8)*pi/4:rivet((r*sin(a),y+.032,(.133+.009*j)*cos(a)),.007)
  for theta in [-.6,1.98]:
   pipe([(.138*sin(theta)*cos(a),.022+.116*sin(a),.156*cos(theta)*cos(a)) for a in np.linspace(0,pi,24)],.004,gilt,101)
  save('arm'+side,name,(s*.276,1.39,0))
  lathe([(-.831,.086,.143,.055),(-.792,.089,.154,.061),(-.715,.075,.104,.027),(-.623,.069,.072),(-.484,.086,.091),(-.372,.091,.097)],hide,125,28,.025)
  lathe([(-.847,.09,.153,.058),(-.814,.093,.16,.057)],'241c19',125)
  lathe([(-.41,.083,.088),(-.27,.102,.102),(.017,.109,.13),(.063,.11,.13)],'3b3434',124,28,.028)
  for y,r in [(-.72,.089),(-.44,.098)]:lathe([(y,r,r),(y+.029,r,r)],'281b1a',125)
  oval((0,-.383,.087),(.081,.099,.035),steel,123)
  save('leg'+side,name,(s*.118,.848,0))
for hero,name in enumerate(['Рейман','Хура','Адриан']):
 coat=['21577a','255979','723335'][hero]
 scarf=['923522','79542e','3c5550'][hero]
 head(hero);outfit(hero)
# Low lanterns at the forks, two wooden arrows and a trail of toadstools.
pathCode=(root/'sculpt.py').read_text()
exec(pathCode[pathCode.index('def branches('):pathCode.index('def clear(x,z)')])
for z in [480,539]:
 x=-2.29
 rod((x,.05,z),(x,2.06,z),[.103,.078],hide,125,16)
 for y in [.18,1.12,1.94]:rod((x,y,z),(x,y+.056,z),.109,gilt,101)
 for s,h in [(-1,1.71),(1,1.35)]:
  box((x+.24*s,h,z-.108),(1.04,.235,.067),'513726',125)
  box((x+.24*s,h+.087,z-.146),(.98,.012,.02),gilt,101)
  ax=x+.32*s
  rod((ax-.24*s,h,z-.15),(ax+.24*s,h,z-.15),.012,'efce8b',102)
  for dy in [-1,1]:rod((ax+.24*s,h,z-.15),(ax+.14*s,h+.063*dy,z-.15),.013,'efce8b',102)
  rivet((x-.14*s,h,z-.15),.021)
 rod((x,2,z),(x,2.45,z),.128,'f09e49',102,12)
 for a in np.linspace(0,tau,7)[:-1]:
  q=x+.126*sin(a);p=z+.126*cos(a)
  rod((q,2,z+.126*cos(a)),(q,2.44,p),.012,'332a22',101)
 rod((x,2.43,z),(x,2.66,z),[.204,.002],steel,101,12)
 save('Указатель развилки')
for low in range(467,602,15):
 for j in range(12):
  zz=rng.uniform(low,low+14)
  xx=rng.choice(branches(zz))+rng.choice([-1,1])*rng.uniform(2.1,4.8)
  if dist(xx,zz)<1.9:continue
  for i in range(3):
   x=xx+rng.uniform(-.24,.24);z=zz+rng.uniform(-.24,.24);r=rng.uniform(.045,.105)
   rod((x,.065,z),(x,.065+r*1.32,z),[r*.26,r*.16],'d5b781',100,7)
   oval((x,.057+r*1.34,z),(r,.54*r,r),'a44524' if i==0 else '945424',100,k=10)
 save('Грибы у тропы')
 # tapered leafy ground cover drawn in batches
 blades=[]
 for _ in range(190):
  z=rng.uniform(low,low+15)
  x=rng.choice(branches(z))+rng.choice([-1,1])*rng.uniform(1.91,4.9)
  if dist(x,z)<1.86 or z>601:continue
  for _ in range(10):
   a=rng.random()*tau;r=rng.uniform(.05,.34);height=rng.uniform(.085,.36)
   center=np.array([x+r*sin(a),.066,z+r*cos(a)])
   width=np.array([.009*cos(a),0,-.009*sin(a)])
   bend=np.array([.41*height*sin(a),height,.41*height*cos(a)])
   blades.extend([center-width,center+width,center+bend])
 if blades:
  pv=np.array(blades)
  cols=np.array([.125,.207,.049])*np.tile([.26,.4,1.32],len(pv)//3)[:,None]
  verts.append(np.column_stack((pv,np.broadcast_to([0,1.,0],pv.shape),np.tile([[0.,0],[1.,0],[.5,1]],(len(pv)//3,1)),cols)))
  faces[127]=[np.arange(len(pv))]
  save('Кромка тропы')

(out/'layout.json').write_text(json.dumps(dict(items=items),ensure_ascii=False))
(out/'world.bytes').write_bytes(struct.pack('<i',count)+raw[4:]+data.getvalue())
print('actors baked',count,len(items))
