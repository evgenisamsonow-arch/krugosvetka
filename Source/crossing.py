"""Eteria IX-X. The original relay hall, its north exit and the magnet line share metre units."""
from pathlib import Path
src=Path(__file__).parent
svc=(src/'service.py').read_text()
exec(svc.split('# Twenty-metre')[0])
exec((src/'relay_station.py').read_text().split('# Collapsed girder')[0])
rng.seed(9110)
cold='809397';pale='d7cfae';slate='354448';gold='e5a84e';mint='72e7d6'
def node(n,p=(0,0,0),g='prop'):keep('line.'+n,g,p)
def template(n):node(n,g='template')
def add(n,p,yaw=0,scale=(1,1,1)):put('line.'+n,p,scale,yaw)
def sigil(x,y,z,w=1,c=ochre,m=145):
 for a,b in [((0,-.7),(0,.69)),((-.4,.25),(0,.69)),((0,.69),(.4,.25)),((-.375,-.18),(.375,-.18))]:
  rod((x+a[0]*w,y+a[1]*w,z),(x+b[0]*w,y+b[1]*w,z),w*.048,c,m,8)
def number(text,x,y,z,h,c):
 for k,d in enumerate(text):
  u=x+(k-.5*(len(text)-1))*h*.79
  for j,(a,b,across) in enumerate([(0,1,1),(.29,.75,0),(.29,.25,0),(0,0,1),(-.29,.25,0),(-.29,.75,0),(0,.5,1)]):
   if str(j) in ['012345','12','01346','01236','1256','02356','023456','012','0123456','012356'][int(d)]:
    box((u+a*h,y+b*h,z),(.54*h if across else .077*h,.083*h if across else .44*h,.013),c,100)
# Duplicate the same power unit under a different parent. The original scene stays untouched.
O=(0,0,0)
def polar(a,r,y):return (sin(a)*r,y,cos(a)*r)
def end(name,p,g='prop'):node(name,(0,4.11,5082.27),g)
exec(svc[svc.index('cap((0,1.17,0),.907'):svc.index("(out/'service.bytes')")])
for r,h,col in [(1.54,.026,iron),(1.41,.071,copper),(1.23,.096,rubber)]:
 cap((0,h,0),r,.039,col,148,56)
for i in range(24):
 a=i*tau/24
 box(polar(a,1.325,.12),(.082,.074,.092),amber if i%3==0 else copper,145 if i%3==0 else 148)
for j in (-1,1):
 rod((j*.83,.156,-1.19),(j*1.29,.156,-1.19),.14,cold,148)
 box((1.25*j,.15,.39),(.21,.22,.66),rust,148)
node('socket',(0,4,5082.27))
for _ in range(1):
 i=len(verts)
 cap((0,.16,0),1.19,.11,blue,148,48)
 band((0,.222,0),.96,.024,copper)
 for a in range(8):cap(polar(tau*a/8,1.062,.235),.041,.031,cold,148,6)
 # Hinged lid. Offset the origin to its rear edge.
 rot(i,(0,0,1.18))
node('lid',(0,4,5081.09))
# Concrete vault and open throat through the missing middle segment of the ring.
for j in [-1,1]:
 box((j*2.855,1.58,0),(1.22,3.54,5.32),cement,147)
 box((j*2.86,1.2,-2.75),(1.22,2.68,.31),iron,148)
 for y in [.52,2.35,2.67]:box((j*2.84,y,-2.97),(1.18,.12,.24),rust,148)
 box((j*2.41,1.9,-2.95),(.071,2.46,.11),amber,145)
 for n in range(3):rod((j*(2.6+.16*n),2.65,-2.82),(j*(2.71+.16*n),4.13,-2.46),.036,rust,148)
 box((j*2.78,2.39,18.26),(.61,5.4,32.19),dark,147)
 for i in range(6):
  box((j*2.364,2.26,3+i*5),(.26,4.6,.35),iron,148)
  light((j*2.211,1.68,3+i*5),(.093,1.58,.13))
 for i in range(4):rod((j*2.39,.57+i*.15,2.58),(j*2.39,.57+i*.15,34),.055,iron,148)
for i in range(19):
 a=(i+.5)*pi/19
 slab((2.925*cos(a),3.11+2.925*sin(a),0),(.46,1.31,5.44),ash if i%2 else cement,147,roll=a-pi*.5)
box((0,8.36,1.98),(5.76,5.86,3.31),cement,147)
box((0,5.22,18),(5.53,.6,32),cement,147)
box((0,6.42,-2.82),(2.43,2.46,.44),dark,148)
sigil(0,6.45,-3.061,1.31)
sigil(-2.85,1.47,-3.04,.73,bone,101)
box((0,2.42,34),(5.02,5,.4),'deb88c',145)
node('arch',(0,4,5178),'solid')
for j in [-1,1]:
 for i in range(27):
  x=j*rng.uniform(4.13,11)
  slab((x,rng.random()*.52,rng.uniform(-6,0)),(rng.uniform(.67,2),rng.uniform(.38,1.09),1.06),cement if i%3 else iron,147,rng.random()*3,.43,rng.uniform(-.34,.5))
 for i in range(19):
  slab((j*(4.62+i*.169),1.74,-2.45),(.23,4.26,.28 if i%2 else .143),rust if i%4 else copper,148,.24,j*.32)
 for i in range(14):
  x=j*rng.uniform(4.64,9)
  pipe([(x,.26,-5),(x+.74,1.87,-2.79),(x+.16,3.63,-1.4),(x+rng.uniform(-1.17,1.42),5.46,-3.67)],.053,iron,148)
node('scrap',(0,4,5178),'solid')
for j,k in [(-1,'A'),(1,'B')]:
 box((j*1.225,2.42,0),(2.45,5,.18),'69605a',147)
 for i in range(7):box((j*(.13+i*.33),2.46,-.1),(.047,4.99,.09),iron,148)
 box((j*.084,2.44,-.196),(.045,4.82,.065),amber,145)
 node('curtain'+k,(0,4,5176.71),'solid')
# Distinct concrete and steel stretches, numbered cable runs and utility lights.
for kind in [0,1]:
 box((0,-.16,0),(7.36,.32,20),cement if kind==0 else cold,147 if kind==0 else 148)
 box((0,4.49,0),(7.72,.41,20),iron,147)
 for j in [-1,1]:
  box((j*3.73,2,0),(.39,4.74,20),ash,147)
  for k in range(4):
   y=.8+k*.36
   if kind:box((j*3.34,y,0),(.215,.116,20),[rust,iron,alloy,iron][k],148)
   else:pipe([(j*(3.31-.12*cos(d+k)),y+.15*sin(d*.89+k),d) for d in range(-10,11)],.083 if k else .14,black if k!=2 else rust,148)
  for d in [-9.6,-4.6,.4,5.4]:
   box((3.42*j,2.08,d),(.42,4.35,.33),dark,148)
   slab((j*2.941,3.62,d),(.28,1.615,.39),iron,148,roll=j*-.72)
   box((j*2.547,.01,d+2.33),(.056,.013,3.76),ochre,100)
   box((j*3.16,.49,d),(.11,.23,.053),amber,145)
 for d in [-9.6,-4.6,.4,5.4]:box((0,4.18,d),(6.89,.28,.36),dark,148)
 for d in np.arange(-9.8,10,.33 if kind else 2):
  box((0,.008,d),(6.74,.017,.056 if kind else .035),iron if kind else black,148)
 for j in [-1,1]:box((j*3.07,.067,0),(.26,.12,20),iron,148)
 for d in [-5,5]:
  box((0,4.028,d),(1.62,.26,.43),iron,148)
  box((0,3.874,d),(1.43,.063,.27),amber if d>0 else cold,145 if d>0 else 148)
 for i in range(8):
  x=rng.uniform(-2,2);d=rng.uniform(-9,8)
  pipe([(x+.23*sin(k*4+i),.014,d+k*.24) for k in range(5)],.017,black,100,4)
 template('pass'+str(kind))
for i in range(53):add('pass'+str(int(i>=20)),(0,0,6010+i*20))
box((0,1.98,6000),(7.85,4.32,.36),iron,148)
for i in range(21):
 x=(-1)**i*2.31;d=6023+i*50
 box((x,3.19,d),(1.41,1.44,.169),dark,148)
 number('%02d'%(i+1),x,3.29,d-.107,.467,bone)
 sigil(x,2.901,d-.11,.43,mint,145)
 for j in [-1,1]:rod((x+j*.436,3.82,d),(x+j*.436,4.31,d),.028,alloy,148)
node('numbers',g='wall')
# Covered platform, platforms on both sides of a deep guideway, worn chevrons, open roof panels.
def station():
 box((-8,-1.44,0),(22.79,2.88,162),ash,147)
 box((-19,3.17,0),(.48,7.15,161),slate,147)
 box((16,-1.44,0),(12.6,2.88,162),ash,147)
 for x in [3.04,10.11]:
  box((x,.015,0),(.23,.032,161.7),gold,100)
  for d in range(-79,81,2):slab((x-.42,.013,d),(.14,.022,.72),bone,100,-.46)
 for i,d in enumerate(range(-76,80,12)):
  for x in [-16,-5.82,12.54]:
   slab((x,4.17,d),(.47,8.91,.48),rust,148,roll=rng.uniform(-.047,.048))
   box((x,.54,d),(.81,1.1,.82),iron,148)
   for j in [-1,1]:
    slab((x+j*.964,7.31,d),(.26,3,.28),iron,148,roll=-j*.74)
   for y in [.91,1.25,5.5,5.76]:box((x,y,d),(.73,.097,.78),ochre,148)
  box((-1.5,8.52,d),(37,.46,.35),dark,148)
  box((-1.5,7.78,d),(37,.086,.12),iron,148)
  for j in range(30):slab((-18.4+j*1.13,8.1,d),(.085,1.3,.1),rust,148,roll=.979*(-1)**j)
  if i%2==0:
   box((-1.2,6.44,d),(4.8,1.7,.19),slate,148)
   number("06",-2.4,5.94,d-.116,.973,bone)
   sigil(-.03,6.46,d-.14,.87)
   for x in [-3,.64]:rod((x,7.21,d),(x,8.35,d),.038,black)
  for j in range(9):
   if (j*7+3*i)%11<3:continue
   slab((-17.8+j*4,8.89,d+4.4),(3.94,.17,11.94),ash if j%3 else iron,148,pitch=.038 if j%5 else -.103)
  for x in [-8.2,1.31,11]:box((x,7.78,d),(.96,.11,.39),amber,145)
station()
node('perron',(0,0,7140),'wall')
# Real blockers around struts, booths and sagging girder.
for d in range(-76,80,12):
 for x in [-16,-5.82]:box((x,1.13,d),(.681,2.27,.7),dark,148)
for x in [-11.11,11.54]:box((x,3,-80.14),(14.99,6,.46),ash,147)
box((-8,1.57,81.1),(22.67,3.38,.42),iron,148)
slab((-1.8,.81,39.2),(7.84,.88,1.04),cement,147,yaw=.13,roll=.17)
for j in range(6):
 rod((1.84,1.33+j*.065,38.7),(2.49,1.18+j*.052,38.57),.032,rust,148)
node('barriers',(0,0,7140),'solid')
for i,d in enumerate(range(-65,66,19)):
 box((-15.14,1.34,d),(2.48,2.81,6.39),blue,148)
 box((-13.36,.65,d),(1.38,1.32,7.02),dark,148)
 box((-13.36,1.328,d),(1.49,.117,7.06),cold,148)
 box((-13.8,3.07,d),(4.46,.38,7.2),rust,148)
 for q in [-3.3,0,3.3]:box((-13.3,2.21,d+q),(.16,1.97,.18),iron,148)
 for q in [-2.51,1.04]:
  slab((-13.17,1.62,d+q),(.4,.531,.88),black,148,roll=1.17)
  for j in [-1,1]:slab((-13.17,1.62,d+q+.18*j),(.431,.58,.08),alloy,148,roll=1.17)
  for j in range(11):slab((-12.97+rng.random()*.19,1.412,d+q+rng.random()),(.141,.026,.079),mint,148,j*7)
 for a in range(3):
  box((-11.01,.31,d+a+.71),(.861,.61,.86),rust,148)
  for j in [-1,1]:box((-11,.34,d+a+.71+.25*j),(.89,.67,.077),iron,148)
node('booths',(0,0,7140),'solid')
for i in range(89):
 x=rng.uniform(-17.9,-4.8) if i%3 else rng.uniform(-3,2)
 oval((x,-.037,rng.uniform(-79,79)),(rng.uniform(.4,1.82),.095 if x>-4 else rng.uniform(.21,.68),rng.uniform(1.3,3.4)),'aaa59d',147,k=10)
node('ash',(0,0,7140))
# One modular guideway. The textured matte strip is the only track.
box((0,-1.59,0),(6.34,.59,20.02),dark,147)
for j in [-1,1]:
 box((j*2.16,-1.25,0),(1.88,.21,20),slate,148)
 for k in range(6):box((j*2.18,-1.139,-8.25+3.31*k),(1.89,.027,.13),black,148)
 box((j*1.11,-1.17,0),(.118,.061,20),ice,145)
box((0,-1.23,0),(2.08,.184,20),cold,148)
for j in range(10):box((0,-1.133,-9+j*2),(.53,.019,.069),mint,145)
template('glass')
for i in range(-7,69):add('glass',(6.5,0,7210+i*20))
for j in [-1,1]:
 box((j*9.88,3.66,0),(.41,12.7,20),cement,147)
 for y in [.41,1.02,6.91]:box((j*9.4,y,0),(.32,.39,20),rust,148)
 for d in [-5,5]:
  box((j*5.41,3.76,d),(1.68,11.02,1.77),ash,147)
  for y in [-.5,1,8.2]:box((j*5.41,y,d),(2.09,.67,2.25),iron,148)
  box((j*4.492,3.42,d),(.118,1.43,.427),amber if d<0 else alloy,145 if d<0 else 148)
  slab((j*3.62,7.27,d),(.57,4.41,.91),iron,148,roll=j*.891)
 box((j*6.44,-1.7,0),(6.72,.55,20),iron,148)
box((0,9.55,0),(20,.6,20),iron,148)
for d in [-5,5]:box((0,8.81,d),(15.8,1.08,1.24),cement,147)
template('pier')
for i in range(1,60):add('pier',(6.5,0,7210+i*20))
box((0,-.57,0),(4.6,.74,10),iron,148)
for i in range(4):
 d=i*2.48-3.61
 box((0,.32,d),(1.64,.95,1.08),rust,148)
 cap((0,1.07,d),.79,.78,dark,148)
 cap((0,1.23,d),.812,.116,rust,148)
 cap((0,1.43,d),.411,.32,alloy,148)
 for j in [-1,1]:
  rod((0,1.21,d),(j*1.41,1.46,d+.49),.111,iron,148)
  band((j*1.37,1.46,d+.49),.628,.063,iron,148,20)
template('derelict')
for i in range(3,58,4):add('derelict',(6.5+(-1)**(i//4)*6.06,0,7210+20*i))
# Low magnetic tender, open load deck, instrument island and pivoted drive lever.
car=(6.5,0,7200)
paint='476472'
for y,w,h,d,c in [(-.747,3.29,.56,7.8,black),(-.49,4.17,.58,8.75,iron),(-.129,4.57,.25,9.26,paint)]:
 casing((0,y,0),(w,h,d),min(.20,h*.26),c,148)
for i in range(17):
 z=-4.27+i*.532
 box((0,-.023,z),(4.27,.048,.468),cold if i%3 else alloy,148)
 for j in [-1,1]:
  slab((j*1.81,.01,z),(.46,.017,.128),bone,100,-.52*j)
  for x in [.37,1.44,2.03]:cap((j*x,.012,z),.032,.017,iron,148,6)
for j in [-1,1]:
 for d in [-3.16,0,3.16]:
  casing((j*1.97,-.53,d),(.84,.719,2.54),.136,black,148)
  for i in range(7):
   slab((2.4*j,-.544,d-.952+.318*i),(.096,.561,.139),paint,148,pitch=.36)
  box((j*2.431,-.59,d),(.056,.064,2.3),ice,145)
  for k in [-1,1]:
   rod((j*2.45,-.23,d+k*1.041),(j*2.45,-.67,d+k*1.041),.039,rust,148)
  for i in range(17):
   box((j*2.397,-.31+rng.random()*.16,d+rng.uniform(-1,1)),(.018,.035,rng.uniform(.02,.19)),rust if i%2 else cold,148)
 for d in [-4.27,-2.45,1.0,2.94,4.12]:
  rod((j*2.061,0,d),(j*2.061,.936,d),.048,rust,148)
  rod((j*2.061,.12,d),(j*2.061,.39,d),.073,iron,148)
 for h in [.48,.92]:
  for a,b in [(-4.27,-2.45),(1,4.12)]:
   rod((j*2.061,h,a),(j*2.061,h,b),.045,ochre,148)
 for q in [1.49,3.32]:
  casing((j*1.742,.371,q),(.653,.739,1.08),.077,blue,148)
  for i in range(6):box((j*1.742,.739,q-.381+.15*i),(.51,.039,.061),dark,148)
  box((j*1.742,.399,q-.56),(.394,.163,.03),amber,145)
 for n in range(6):box((j*1.76,.321+.092*n,-4.135),(.44,.048,.138),iron,148)
 rod((j*1.74,.27,-4.07),(j*1.74,1.17,-4.07),.064,iron,148)
 cap((j*1.74,.984,-4.19),.177,.25,black,148,16,True)
 cap((j*1.74,.984,-4.33),.113,.06,amber,145,16,True)
pipe([(-2.2,-.13,4.42),(-1.86,-.167,4.71),(-.53,-.39,4.69),(.11,-.266,4.59),(1.9,-.14,4.69),(2.19,-.099,4.42)],.119,ochre,148)
for y in [.56,1.024]:rod((-2.068,y,-4.27),(2.068,y,-4.27),.051,ochre,148)
casing((0,.49,-4.19),(1.98,1.011,.32),.108,paint,148)
sigil(0,.638,-4.375,.416)
number('06',-.56,.369,-4.375,.31,pale)
for i in range(12):slab((-.986+i*.181,.149,-4.36),(.08,.177,.054),gold,148,roll=.51)
casing((0,.571,2.614),(2.39,1.16,.89),.149,paint,148)
slab((-.276,1.194,2.553),(1.62,.167,.864),dark,148,pitch=-.39)
slab((-.276,1.284,2.512),(1.428,.043,.71),'101922',148,pitch=-.39)
for i in range(6):cap((-.924+i*.178,1.096,2.126),.054,.065,amber if i%2 else ice,145,10)
for i in range(3):pipe([(-.6+i*.16,1,2.114),(-.61+i*.14,.668,1.9),(-.51+i*.17,.081,2.017)],.041,black,148)
for j in [-1,1]:
 box((j*.94,1.44,3.36),(.113,.286,.28),dark,148)
 cap((j*.94,1.48,3.54),.094,.16,mint,145,12,True)
 rod((j*.94,.048,3.36),(j*.94,1.51,3.36),.044,iron,148)
box((-2.341,.096,-.43),(.16,.266,.928),alloy,148)
box((-2.437,.091,-.43),(.051,.177,.819),black,148)
node('car',car)
cap((0,0,0),.126,.12,iron,148,16,True)
rod((0,0,0),(0,.511,0),.048,copper,148)
rod((-.193,.511,0),(.192,.511,0),.072,black,148)
for j in [-1,1]:rod((j*.154,.511,0),(j*.193,.511,0),.074,ochre,148)
node('lever',(7.28,1.119,7202.32))
box((0,0,0),(.061,.103,.36),amber,145)
node('idle',(4.018,.106,7199.57))
# Failed cantilever: a high diagonal fracture and an independent lower fragment across the glass.
box((2.07,-.261,0),(3.66,.342,20.39),alloy,148)
for i in range(21):
 box((1.84,-.093,i-10),(3.63,.02,.039),iron,148)
 box((.421,.49,i-10),(.05,1.22,.062),rust,148)
rod((.421,1.064,-10),(.421,1.064,10),.036,ochre,148)
node('walkway',(0,0,7844),'wall')
# Closest point in the overhead fracture is x=3.76 for the 4.9 m wide body on x=6.5.
slab((-5.01,3.22,0),(2.01,10.93,2.38),cement,147,roll=-.298)
slab((-1.65,5.09,0),(8.59,1.31,2.04),ash,147,roll=.44)
slab((3.91,7.63,0),(3.77,1.58,2.04),ash,147,roll=-.112)
for i in range(9):pipe([(-4.37,3.3,-.793+i*.21),(-2.86,3.04,-.731+i*.21),(-2.31,3.42,-.712+i*.22)],.053,rust,148)
for j in range(3):pipe([(4.91,7.41,-.84+j*.67),(3.68,3.82,-1.2+j*.72),(3.24,2.74,-.66+j*.54)],.07,black,148)
for i in range(3):slab((-3.56,4.13+i*.33,-1.07),(.92,.117,.05),ochre,145,roll=.44)
node('fracture',(6.5,0,7852))
slab((0,0,0),(4.81,1.56,1.93),cement,147,.139,.077,.168)
for i in range(18):
 slab((rng.uniform(-2.27,2.26),rng.uniform(-.351,.53),-.91),(rng.uniform(.31,.62),.491,.42),ash if i%2 else cement,147,rng.random(),rng.random())
for j in [-1,1]:
 for i in range(6):rod((2.01*j,.069*i,-.65+i*.19),(2.85*j,.21*i-.44,-.45+i*.117),.062,rust,148)
node('block',(6.5,-.12,7851.6))
# Low terminal and ridge with skeletal windmills. Smoke is drawn in RuneInk.
box((-6.35,-1.56,0),(19.47,3.12,94),ash,147)
box((-3.75,1.31,2),(9.37,2.71,29),slate,147)
for i in range(7):
 box((-3.36,1.54,-12.61+i*.016),(6.78,.086,.089),iron,148)
 for j in [-1,1]:box((1.01,1.63,-9.16+i*3.79),(.153,1.39,2.61),amber if i%3==1 else dark,145 if i%3==1 else 148)
slab((-3.85,3.11,2.04),(14.7,.48,32.11),rust,148,roll=-.07)
slab((-2.71,3.97,-7.06),(4.83,.22,5.23),slate,148,pitch=-.31)
box((-2.39,4.32,-10.59),(3.79,2.76,.21),iron,148)
sigil(-2.39,4.32,-10.73,1.54,bone,101)
for d in range(-41,46,3):
 box((3.082,.028,d),(.173,.041,2.43),amber,145)
node('station',(0,0,8500),'wall')
def rise(x,d):return min(0,(d-8512)*.22)-2+.137*(d-8512)+2.1*sin(d*.044+x*.029)+1.16*sin(d*.07+x*.093)
land=np.array([[(x,rise(x,d),d) for x in np.linspace(-480,480,161)] for d in range(8484,8901,4)])
sheet(land,'74836c',140,True,land[:,:,[0,2]]/13)
node('ridge',g='ground')
for j in range(4):
 x,z=[(-.96,-.96),(-.96,.96),(.96,-.96),(.96,.96)][j]
 rod((x*3.6,-2,z*3.6),(x*.62,29,z*.62),.25,iron,148)
 for k in range(7):
  y=4*k;f=3.6-.1*y
  rod((x*f,y,z*f),(-x*(f-.4),y+4,z*(f-.4)),.116,rust,148)
  rod((x*f,y,z*f),(x*(f-.4),y+4,-z*(f-.4)),.089,iron,148)
cap((0,28.94,-.52),1.46,4.2,ash,148,18,True)
cap((0,28.94,-2.81),.91,1.3,rust,148,12,True)
for j in range(3):
 a=tau*j/3+.52
 for k in [-1,1]:
  rod((0,28.94,-3.28),(sin(a)*(10 if j==2 else 17)+k*cos(a),28.94+cos(a)*(10 if j==2 else 17)-k*sin(a),-3.28),.119,iron,148)
 for n in range(4,9 if j==2 else 16):
  if (n+2*j)%7<4:slab((sin(a)*n,28.94+cos(a)*n,-3.3),(.119*n,1,.13),rust if n%4 else ash,148,roll=-a)
template('mill')
for i in range(27):
 x=rng.choice([-1,1])*rng.uniform(41,232);d=rng.uniform(8534,8760);q=rng.uniform(.64,1.71)
 add('mill',(x,rise(x,d),d),rng.uniform(-65,63),(q,q,q))
for i in range(15):
 x=14+(i%5-2)*8;d=8620+(i//5)*11
 y=rise(x,d)
 box((x,y+1,d),(6.42,3.38,6.46),rust if i%2 else iron,147)
 for j in [-1,1]:
  slab((x+1.75*j,y+3.44,d),(4.03,.43,7.06),dark,148,roll=-j*.46)
  box((x+j*1.76,y+1.68,d-3.26),(1.18,.845,.081),amber,145)
 if i<5:rod((x,y+3,d),(x,y+5.86,d),.331,dark,148)
node('camp')
# Cloister-like exterior disclosed through the broken roof and beyond the opposite edge.
for j in [-1,1]:
 box((j*38,1.34,7140),(2.47,10.51,246),slate,147)
 for d in range(7047,7244,12):
  h=rng.uniform(8.5,31.04)
  box((32*j,h*.5,d),(4.85,h,4.85),iron,147)
  for y in [6,7.5,h*.61,h-1.9]:
   box((31.96*j,y,d),(5.93,.43,5.43),rust,148)
  for q in [-1,1]:rod((j*30,h,d+q),(j*30.3,h+3+q,d+q),.077,iron,148)
  pipe([(j*29,h*.56,d),(j*27,h*.32,d+5.4),(j*29,h*.72,d+11.93)],.097,black,148)
for i in range(22):
 d=7060+i*7.92
 box((20.61,2.81,d),(1.12,8.16,1.11),iron,148)
 box((20.66,5.9,d),(1.48,.32,8.5),rust,148)
 slab((20.61,3.11,d+3.89),(.36,9.62,.36),rust,148,pitch=.894*(-1)**i)
 oval((18.14,.47,d),(4.17,rng.uniform(.59,2.37),7.16),'908b82',147,k=12)
 for y in [1.28,2.71,4.39]:box((19.91,y,d),(.16,.12,8.21),dark,148)
 if i%2==0:box((19.83,5.41,d),(.36,.84,.43),amber,145)
# Missing wall sections beside the train portal.
for x in [-7.67,15.39]:box((x,4.71,7220.62),(15.21 if x<0 else 10.23,10.72,1.94),ash,147)
box((6.52,10,7221),(22.53,2.33,2.14),iron,148)
node('kilns')
# Cloth carrier, with the small core tied under the flap while climbing.
casing((0,0,0),(.56,.67,.284),.067,'5a3c31',100)
casing((0,.158,.146),(.538,.252,.061),.023,'88503b',100)
for x in [-.178,.178]:
 box((x,-.019,.184),(.052,.601,.029),rubber,148)
 box((x,.084,.211),(.082,.082,.021),bone,148)
box((0,-.085,.172),(.219,.196,.056),blue,148)
node('carrier')

(out/'crossing.bytes').write_bytes(struct.pack('<i',count)+data.getvalue())
(out/'crossing_layout.json').write_text(json.dumps(dict(items=items,instances=inst),ensure_ascii=False,indent=1))
print('IX/X',count,'parts',len(inst),'instances',data.tell())
