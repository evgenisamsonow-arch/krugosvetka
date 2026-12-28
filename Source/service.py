"""Service level mesh pack. All build inputs are local to this Unity project."""
from pathlib import Path
exec((Path(__file__).parent/'relay.py').read_text().split('# End of previous')[0])
rng.seed(8008)
def P(x,y,d):return (x,y,5400+d)
def X(d):return 8*(1-cos((d-25)*pi/55))*(1 if d<135 else -1) if 25<d<245 else 0
def end(n,p=(0,0,0),g='prop'):keep('srv.'+n,g,P(*p))
def band(p,r,w,c=iron,m=148,N=48):
 pipe([(p[0]+r*sin(a),p[1],p[2]+r*cos(a)) for a in np.linspace(0,tau,N+1)],w,c,m,8)
def light(p,size):box(p,size,amber,145)
copper='c77741';blue='517687';rubber='151a22';bone='bda67f'
# Twenty-metre vertical shaft. Front side is open at the landing.
box((0,13,-.41),(6,26,.64),cement,147)
for j in [-1,1]:
 box((j*2.98,13,1.78),(.32,26,3.82),ash,147)
 box((j*.45,12,.21),(.095,24,.13),iron,148)
 for i in range(5):
  x=j*(.95+.27*i)
  pipe([(x+.09*sin(q*.35+i),q,.13+.05*i) for q in range(26)],.061+i*.012,black if i!=1 else rust,148)
  for y in range(2,25,3):rod((x,y,.13+.05*i),(x,y+.22,.13+.05*i),.132,iron if y%2 else black,148)
for i in range(68):
 y=.32+i*.35
 pipe([(-.53,y,0),(-.47,y,.27),(.47,y,.27),(.53,y,0)],.045,alloy if i%5 else rust,148)
for h in range(2,26,4):
 for j in [-1,1]:
  box((1.83*j,h,.35),(1.96,.143,.5),iron,148)
  light((1.79*j,h,.626),(.46,.068,.064))
box((0,14.83,3.83),(5.82,22.43,.4),cement,147)
for j in (-1,1):
 for i in range(9):
  a=i*pi/18;b=(i+1)*pi/18
  v=[(j*2.85*cos(q),2.23+1.56*sin(q),4) for q in (a,b)]
  sheet([v,[(x,4.1,4) for x,y,z in v]],iron,148,j<0)
box((0,25.75,1.7),(6,.47,4.1),iron,148)
end('shaft',g='wall')
# Continuous barrel vault, seams, power bus and open water channels.
arc=[(-2.85,-.26)]+[(-2.85*cos(a),2.23+1.56*sin(a)) for a in np.linspace(0,pi,19)]+[(2.85,-.26)]
for a in range(0,250,25):
 def strip(coords,col,material,flip=False):
  v=np.array([[(X(d)+x,h,d) for x,h in coords] for d in range(a,a+26)])
  uv=np.stack(np.meshgrid(np.r_[0,np.cumsum(np.linalg.norm(np.diff(coords,axis=0),axis=1))],np.arange(a,a+26)),-1)
  sheet(v,col,material,flip,uv/2.28)
 strip([(-2.38,0),(2.38,0)],'858589',147,True)
 end('pavement'+str(a),g='ground')
 if a==0:
  # Open shaft above the first four metres. The sheet begins beyond the ladder.
  v=np.array([[(x,h,d) for x,h in arc] for d in range(4,26)])
  sheet(v,'838890',147,False,v[:,:,[0,2]]/2.28)
  for j in [-1,1]:box((2.93*j,1.8,3.91),(.34,4,.61),ash,147)
 else:strip(arc,'838890',147)
 end('arch'+str(a),g='wall')
 for j in [-1,1]:
  strip([(j*2.27,.014),(j*2.3,.044),(j*2.39,.044),(j*2.39,-.19)],iron,148,j>0)
  strip([(j*2.38,-.08),(j*2.86,-.08)],'345763',98,j>0)
  for i in range(5):
   def bus(d):return (X(d)+j*(2.65-i*.025),1.1+i*.227+.105*sin(d*.74+i*.21),d)
   pipe([bus(z) for z in range(a,a+26)],.054+i*.009,[rust,black,iron,black,blue][i],148,8)
   for d in range(a+2,a+25,8):rod(bus(d),bus(d+.18),.061+.009*i,black if i%2 else alloy,148,7)
  for d in range(a+1,a+25,3):
   box((X(d)+2.69*j,1.53,d),(.31,1.47,.093),rust,148)
   box((X(d)+2.52*j,1.53,d),(.055,1.38,.093),iron,148)
   slab((X(d)+2.13*j,.012,d),(.065,.012,1.86),'b28e53',100,yaw=np.arctan((X(d+1)-X(d-1))*.5))
 for d in range(a+1,a+25,5):
  if d>4:pipe([(X(d)+x*.967,h,d) for x,h in arc],.085,iron,148)
  box((X(d),.008,d),(4.61,.015,.024),dark,100)
  for j in [-1,1]:
   for k in range(3):
    p=(X(d)+j*rng.uniform(1.55,2.2),.027,d+rng.random())
    slab(p,(.08+rng.random()*.22,.052,.11),ash,147,k)
  x=X(d)+rng.uniform(-1.3,1.3)
  pipe([(x+.21*sin(i*4+d),.008,d+.24*i) for i in range(6)],.014,black,100,5)
 end('bus'+str(a))
for n in range(41):
 d=13+n*6
 if d>=250:break
 x=X(d)
 box((x,3.59,d),(1.18,.18,.46),iron,148)
 box((x,3.469,d),(.94,.12,.34),amber if n%5==0 else '333331',145 if n%5==0 else 148)
 for i in range(-3,4):box((x+.14*i,3.42,d),(.023,.068,.39),dark,148)
 if n%5:
  slab((x-.41,3.27,d),(.25,.035,.32),alloy,148,roll=-.73)
  pipe([(x+.43,3.46,d),(x+.44,3.17,d),(x+.54,3.1,d+.15)],.016,rust,148)
end('fixtures')
for d in [63,145,215]:
 x=X(d)
 for j in range(3):
  path=[(x+2.63,1.64+j*.17,d+j*.32),(x+2.22,.84,d-.73+j*.3),(x+1.75,.15,d-1+j*.42),(x+1.24,.11,d-.39+.24*j)]
  pipe(path,.067,rubber,148);rod(path[-1],(x+.84,.19+.12*j,d+.06*j),.047,copper,148)
  for k in range(4):rod((x+.84,.19+.12*j,d+.06*j),(x+.56,.1+.135*j+k*.056,d+.14*k),.013,ochre,148)
  rod((x+1.76,.07,d+.59+j*.12),(x+1.67,.47,d+.3+j*.13),.032,rust,148)
end('exposed')
# Repair chamber and the offset passage. Actual apertures in the walls.
box((0,-.25,260),(13.5,.5,20.1),cement,147)
box((2.5,-.23,276),(5.5,.46,12.2),ash,147)
end('repair_floor',g='ground')
for j in [-1,1]:
 box((6.76*j,2.56,260),(.38,5.5,20),ash,147)
 box((4.76*j,2.57,250),(3.84,5.24,.33),cement,147)
 box((2.5+j*2.84,2.11,275.63),(.32,4.36,11.4),iron,148)
 for d in range(252,270,4):box((6.35*j,2.49,d),(.54,5,.66),iron,148)
for x,w in [(-2.97,7.48),(5.42,2.44)]:box((x,2.54,269.82),(w,5.18,.51),iron,148)
box((0,4.54,269.82),(13,1.56,.52),iron,148)
box((0,4.52,250),(13,1.42,.52),iron,148)
box((0,5.3,260),(13.6,.45,20),ash,147)
box((2.5,4.22,276),(5.88,.36,12.66),cement,147)
end('repair_shell',g='wall')
for i in range(7):
 x=-6.02+i*.97
 box((x,2.38,269.45),(.89,4.59,.19),dark if i%2 else iron,148)
 for h in [.33,3.72,4.41]:box((x,h,269.3),(.94,.12,.14),alloy,148)
for h in [1.1,2.21,3.61]:
 pipe([(-6.17,h,251),(-6.17,h,268),(-5.51,h,269),(.17,h,269)],.124,black,148)
for d in [251,256,261,266,269]:
 box((0,4.72,d),(13,.46,.27),iron,148)
 pipe([(x,4.48-.56*cos(x*.37),d+.5*sin(x)) for x in range(-6,7)],.057,black,148)
 light((.79,4.39,d),(2.45,.086,.084))
for j in [-1,1]:
 x=2.5+1.85*j
 box((x,1.81,269.52),(.45,3.89,.61),rust,148)
 for i in range(7):slab((x, .2+i*.5,269.2),(.41,.2,.068),ochre,148,roll=.42)
slab((4.91,1.91,268.99),(2.09,3.82,.35),dark,148,roll=.089)
for r in [.46,.41]:
 pipe([(4.9+r*sin(a),2.19+r*cos(a),268.798) for a in np.linspace(.55,tau-.55,32)],.033,bone,101)
box((4.9,2.59,268.79),(.1,.61,.034),bone,101)
for i in range(4):
 x=-5.5 if i%2 else 5.41;d=255+3*i
 cap((x,.58,d),.56,.98,iron,148,30)
 for y in [.12,.44,1.05]:cap((x,y,d),.85,.14,rust,148,30)
 for j in range(4):band((x,.57+.08*j,d),.56,.04,copper,148)
for _ in range(32):
 x=rng.uniform(3.56,5.98)*rng.choice([-1,1]);d=rng.uniform(251,266)
 slab((x,.037,d),(.42,.07,.29),'365951',101,rng.random()*3)
 for j in range(4):box((x-.12+j*.074,.089,d),(.051,.04,.083),black,148)
for z in [271,274,277,280]:
 for j in [-1,1]:
  box((2.5+2.58*j,1.9,z),(.26,4,.36),iron,148)
  light((2.5+2.43*j,1.6,z),(.038,2.62,.089))
end('repair_details')
box((-1.16,.29,266.25),(.79,.58,.74),blue,148)
for j in [-1,1]:box((-1.16+j*.31,.296,266.25),(.067,.605,.78),alloy,148)
box((-2.49,.29,267.82),(1.46,.58,1.06),iron,148)
box((-2.49,1.25,268.21),(1.52,2.47,.30),dark,148)
end('crate',g='solid')
# Warden: the exposed sternum, copper sutures, service socket, loudspeaker and missing left hand.
K=(-2.49,.01,267.46)
lathe([(.51,.23,.23),(.62,.36,.29),(.83,.29,.21),(1.17,.42,.29),(1.39,.44,.24),(1.47,.19,.17)],rubber,148,24)
for i in range(7):
 cap((0,.74+.082*i,0),.28+.014*i,.037,iron,148)
for j in [-1,1]:
 a=(j*.185,.59,.006);b=(j*.286,.51,-.64);c=(j*.34,.154,-.76)
 rod(a,b,.168,blue,148,14);rod(b,c,.138,dark,148,14)
 oval(b,(.173,.18,.175),iron,148)
 slab((j*.24,.665,-.3),(.275,.09,.52),iron,148,yaw=-j*.17,pitch=-.15)
 cap((j*.29,.51,-.79),.107,.088,alloy,148,14,True)
 box((j*.35,.106,-.91),(.312,.19,.49),black,148)
 for q in range(4):box((j*.35,.167,-1.11+.067*q),(.32,.088,.031),alloy,148)
 oval((j*.46,1.32,.016),(.203,.201,.197),iron,148)
 cap((j*.461,1.42,.016),.212,.23,blue,148)
 cap((j*.461,1.46,.016),.219,.039,rust,148)
 for q in range(4):cap((j*(.36+.062*q),1.445,-.18),.017,.046,bone,148,8,True)
for i in range(10):
 x=.15+.08*cos(i*1.75)
 pipe([(x,1.346,-.207),(x+.06,1.18,-.32),(x-.085,.93,-.27),(.17,.83,-.19)],.014,copper if i%2 else black,148)
slab((-.17,1.21,-.262),(.361,.454,.135),blue,148,roll=.12)
slab((.32,1.21,-.22),(.094,.29,.123),blue,148,roll=-.22)
for i in range(6):
 y=.981+i*.071
 pipe([(-.072,y,-.32),(.014,y+.026,-.354),(.24,y+(-1)**i*.065,-.351),(.37,y+.017,-.21)],.012,copper,148)
for j in range(3):slab((-.223,1.325-j*.053,-.334),(.167,.023,.018),bone if j==0 else black,148,roll=.12)
cap((0,1.51,0),.159,.34,iron,148)
cap((0,1.463,-.207),.127,.14,black,148,18,True)
for j in range(6):box((0,1.392+j*.027,-.287),(.172,.012,.02),alloy,148)
rod((.51,1.34,0),(.58,.81,-.17),.125,iron,148)
oval((.58,.81,-.17),(.148,.151,.149),dark,148)
rod((.58,.81,-.17),(.47,.69,-.54),.117,blue,148)
rod((.47,.69,-.54),(.43,.656,-.65),.058,copper,148)
rod((.334,.656,-.65),(.51,.656,-.65),.079,alloy,148)
for j in range(3):pipe([(.47+j*.019,.62,-.57),(.49,.41,-.65),(.42+j*.05,.33,-.72)],.012,rust,148)
end('keeper',K)
rod((0,0,0),(-.09,-.44,-.096),.129,iron,148)
oval((-.09,-.44,-.096),(.14,.145,.141),black,148)
rod((-.09,-.44,-.096),(.11,-.55,-.57),.114,blue,148)
oval((.11,-.55,-.57),(.114,.087,.114),dark,148)
for i in range(4):
 a=(.048+i*.038,-.56,-.605)
 pipe([a,(a[0]+.02,-.581,-.74),(a[0]+.013,-.65 if i else -.56,-.77 if i else -.93)],.025,alloy,148)
end('right',(-2.98,1.353,267.46))
lathe([(.01,.137,.16,-.04),(.112,.202,.21,-.036),(.23,.225,.21),(.37,.19,.19),(.406,.09,.11)],iron,148,24)
cap((0,.263,-.04),.254,.176,dark,148,24)
cap((0,.337,-.046),.265,.048,alloy,148,24)
for j in [-1,1]:
 cap((j*.103,.191,-.235),.102,.111,rust if j<0 else iron,148,14,True)
 cap((j*.103,.191,-.289),.079,.04,black,148,16,True)
 rod((.204*j,.211,-.026),(.264*j,.211,-.026),.103,copper,148)
 slab((.112*j,.302,-.256),(.23,.045,.089),blue,148,roll=j*.109)
for a in [.12,.66,1.74,2.08,2.83,4,4.82,5.2]:
 slab((-.1+.093*sin(a),.191+.093*cos(a),-.305),(.031,.042,.03),alloy,148,roll=-a)
for i in range(5):box((-.08+.04*i,.077,-.247),(.022,.071,.04),black,148)
cap((.103,.191,-.313),.024,.021,ochre,148,14,True)
end('head',(-2.49,1.538,267.46))
cap((0,0,0),.067,.034,ice,145,24,True)
cap((0,0,-.019),.038,.027,'cbfff6',145,18,True)
end('eye',(-2.593,1.729,267.135))
# Machine hall. Leave an arc open for the passage at the south.
O=(2.5,0,291)
cap((0,-.37,0),10.65,.74,ash,147,72)
end('roundfloor',O,'ground')
def polar(a,r,y):return (sin(a)*r,y,cos(a)*r)
for a in np.linspace(-pi+.296,pi-.296,41):
 slab(polar(a,10.54,4.61),(1.49,9.64,.49),cement,147,a)
 slab(polar(a,10.14,4.54),(.24,9.71,.49),iron,148,a)
cap((0,9.57,0),10.81,.69,black,148,64)
box((0,6.67,-10.05),(5.3,5.26,.33),iron,148)
end('well',O,'wall')
for r in [2.2,3.1,6.87,7.19,9.39]:
 band((0,.008,0),r,.033,ochre if r==3.1 else dark,148,96)
for y in [.3,3.9,4.21,6.85,8.1]:band((0,y,0),9.84,.145,rust if y==4.21 else dark,148,80)
for i in range(24):
 a=tau*i/24
 if i!=12:
  slab(polar(a,9.88,4.4),(.69,8.95,.37),dark,148,a)
  slab(polar(a,9.67,5.11),(.16,2.36,.089),amber if i%3==0 else blue,145 if i%3==0 else 148,a)
  for y in [1.22,1.43,1.64,1.85,2.06,2.27,2.48]:slab(polar(a,9.56,y),(.73,.091,.17),alloy,148,a)
 slab(polar(a,5,.018),(.036,.022,6.13),dark,148,a)
 for j in range(3):slab(polar(a+j*.05,3.32,.021),(.065,.02,.36),ochre,100,a+.53)
for j in range(6):
 a=tau*j/6+.35
 pipe([polar(a,1.79,.31),polar(a,2.2,.064),polar(a+.25,4,.063),polar(a+.18,9,.079),polar(a+.17,9.32,3.81)],.071,dark,148)
end('gallery',O)
for h,r,w,c in [(.09,1.89,.174,dark),(.214,1.69,.111,iron),(.298,1.54,.1,rust),(.374,1.19,.113,black)]:
 cap((0,h,0),r,w,c,148,56)
for i in range(16):cap(polar(i*tau/16,1.51,.336),.064,.088,alloy,148,6)
end('bed',O,'solid')
for j in [-1,1]:
 box((1.49*j,.73,0),(.34,1.09,.54),iron,148)
 for s in [-1,1]:
  pipe([(j*1.48,.76,.21*s),(j*1.57,.57,.56*s),(j*1.18,.19,1.22*s)],.106,rubber,148)
end('couplings',O)
for j,name in [(-1,'left'),(1,'rightClamp')]:
 rod((-.07*j,0,0),(.21*j,0,0),.264,dark,148)
 rod((-.44*j,0,0),(.01*j,0,0),.173,alloy,148)
 box((0,.32,0),(.207,.64,.19),rust,148)
 box((0,.634,0),(.22,.134,.7),ochre,148)
 for i in range(-2,3):box((0,.634,.12*i),(.225,.135,.041),black,148)
 end(name,(2.5+1.46*j,1.23,291))
cap((0,1.17,0),.907,2.36,dark,148,56)
for y,r in [(.06,.81),(.17,1.028),(.34,1.053),(.45,1.01),(1.86,1.04),(2.01,1.053),(2.22,.976),(2.35,.78),(2.43,.58)]:
 cap((0,y,0),r,.116,iron if y<2.03 else alloy,148,52)
 band((0,y+.055,0),r-.06,.022,copper,148)
for i in range(18):
 a=i*tau/18
 slab(polar(a,.919,1.163),(.236,1.337,.127),blue if i%3 else iron,148,a)
 slab(polar(a,.988,1.193),(.052,.996,.018),amber,145,a)
 for y in [.575,1.706]:cap(polar(a,.957,y),.045,.067,alloy,148,6)
 if i%3==0:
  pipe([polar(a+.32*((y-.4)/1.68),1.08+.114*sin((y-.32)*1.78),y) for y in np.linspace(.32,2.08,18)],.074,rubber,148)
  for y in [.34,.392,2.02,2.07]:cap(polar(a if y<1 else a+.32,1.09,y),.113,.043,copper,148,12)
 cap(polar(a,.657,2.434),.047,.103,ochre,148,7)
end('core',(2.5,.432,291))
for y in [.24,2.105,2.408]:band((0,y,0),1.031 if y<2.2 else .56,.031,amber,145)
end('charge',(2.5,.432,291))
lathe([(0,.082,.087),(.026,.14,.14),(.219,.146,.146),(.309,.106,.106),(.326,.013,.016)],'ab987a',100,24,.063)
for h in [.088,.12,.218]:band((0,h,0),.144,.008,rust,148,24)
end('wrap',(2.5,.432,291))
cap((0,0,0),.026,.045,red,145,12,True)
end('heat',(2.5,.432,291))
(out/'service.bytes').write_bytes(struct.pack('<i',count)+data.getvalue())
(out/'service_layout.json').write_text(json.dumps(dict(items=items,instances=inst),ensure_ascii=False,indent=1))
print(len(items),'meshes',data.tell(),'bytes')
