"""Build the far shore with indexed, material-separated meshes and local pivots."""
from pathlib import Path
lib=(Path(__file__).parent/'sculpt.py').read_text().split('# Raven,')[0]
exec(lib.replace("assert not any(o['group']=='Ворон' for o in items)","assert True"))
count=0;items=[];raw=b''
def keep(name,p=(0,0,0),group='scenery'):save(name,group,p)
def shift(start,delta):
 for v in verts[start:]:v[:,:3]+=delta
def hill(x,z):
 u=np.clip((z-116)/22,0,1)
 return u*u*(3-2*u)*3.1+np.maximum(0,np.abs(x)-19)*(.18+.12*np.sin(z*.13+x*.14))+.13*np.maximum(0,z-183)+np.maximum(0,-z-8)*.42
def road(z):return 2.3*np.sin(z*.088)*np.clip((126-z)/18,0,1)
def field(x,z):
 h=hill(x,z)
 return np.stack([x,h,z],-1)
def tri(xyz,colors,m=134):
 global offset
 a=np.array(xyz).reshape(-1,3,3)
 co=np.repeat(np.array(colors).reshape(-1,3)**2,3,axis=0)
 normal=norm(np.cross(a[:,1]-a[:,0],a[:,2]-a[:,0]))
 normal[normal[:,1]<0]*=-1
 a=a.reshape(-1,3)
 verts.append(np.column_stack([a,np.repeat(normal,3,axis=0),a[:,[0,2]],co]))
 faces.setdefault(m,[]).append(np.arange(len(a))+offset);offset+=len(a)
rng.seed(475);np.random.seed(425)
x,z=np.meshgrid(np.arange(-85,86,1.),np.arange(-30,216,1.))
sheet(field(x,z),'9ec84e',130,True,np.stack([x/4,z/4],-1))
along=np.arange(-12.,186,.5)
u,z=np.meshgrid(np.linspace(-1,1,13),along);x=road(z)+u*(2.12+.16*np.sin(z*2+u))
path=field(x,z);path[:,:,1]+=.029
sheet(path,'d1a66a',131,True,np.stack([x/3,z/3],-1))
keep('Горизонт')
# Flowerbeds and planted strips. Each row alternates bent stems and blooms.
for low in range(-5,180,15):
 stems=[];flowers=[];greens=[];petals=[]
 for _ in range(1550):
  z=rng.uniform(low,low+15);x=rng.uniform(-28,28)
  if abs(x-road(z))<2.16 or (138<z<168 and abs(x)<7):continue
  if (abs(z-25)<9 or abs(z-65)<10 or abs(z-105)<9) and abs(x)>6:continue
  y=hill(x,z)
  col=rng.choice([[1,.58,.08],[1,.78,.23],[.93,.23,.12],[.81,.39,.94],[1,.97,.78],[.36,.57,1]])
  for j in range(3):
   dx=x+rng.uniform(-.28,.28);dz=z+rng.uniform(-.24,.24);h=rng.uniform(.12,.44)
   stems.append([(dx-.049,y,dz),(dx+.049,y,dz),(dx+.07,y+h,dz+.08)])
   greens.append([.38,rng.uniform(.51,.77),.16])
   if j==0 and rng.random()<.79:
    a=rng.random()*tau
    for t in range(4):
     q=a+t*pi/2
     flowers.append([(dx+.07,y+h-.04,dz+.08),(dx+.07+.103*sin(q),y+h+.05,dz+.08+.1*cos(q)),(dx+.07+.101*cos(q),y+h+.03,dz+.08-.1*sin(q))])
     petals.append(col)
 for side in [-1,1]:
  for j in range(8):
   x=side*(10+j*1.12)
   for z in np.arange(float(low)+.2,low+14,.28):
    if min(abs(z-i) for i in [25,64,105])<10:continue
    y=hill(x,z)
    for n in range(2):
     x1=x+rng.random()*.44
     stems.append([(x1-.105,y,z),(x1+.105,y,z+.05),(x1+.14,y+.61+rng.random()*.2,z+.13)])
     greens.append([.84,.72,.29] if j%3 else [.64,.73,.23])
 if stems:tri(stems,greens)
 if flowers:tri(flowers,petals)
 keep('Луга '+str(low))
# Wind catches the low grass at camp. Preserve the original random stream for the villages.
camp_rng=np.random.default_rng(143)
clump=[];green=[]
for x,z in camp_rng.uniform((-7,138),(7,168),(5500,2)):
 if (x*x+(z-144)**2)<2.52 or (abs(x)<.91 and z<143):continue
 for sign in (-1,1):
  h=camp_rng.uniform(.08,.26);dx=camp_rng.uniform(-.13,.13)
  clump.append([(x-.023,3.1,z),(x+.024,3.1,z),(x+dx,3.1+h,z+.075*sign)])
  green.append([.26,camp_rng.uniform(.44,.68),.16])
tri(clump,green)
keep('Трава у костра')
oak='563424';trim='edbd72';dark='30252a';bronze='c08c47'
def home(x,z,tone='e5c58b',clay='ad4227',mill=False):
 start=len(verts)
 box((0,1.44,0),(5.5,3.12,4.95),tone)
 for s in [-1,1]:
  for a in [-1,1]:box((s*2.73,1.45,a*2.43),(.21,3.27,.2),oak)
  box((0,2.73,2.48*s),(5.65,.18,.19),oak)
  box((0,.26,2.48*s),(5.6,.33,.2),'706354')
  for x1 in [-1.67,1.67]:
   box((x1,1.53,2.53*s),(1.14,1.31,.18),dark)
   box((x1,1.53,2.642*s),(.91,1.06,.05),'ffbf62',102)
   box((x1,1.53,2.67*s),(.066,1.14,.064),oak);box((x1,1.53,2.67*s),(1,.08,.06),oak)
   box((x1,.817,2.73*s),(1.37,.15,.37),oak)
  box((0,1.14,2.54*s),(1.19,2.36,.21),oak)
  for k in [-.41,-.21,0,.21,.41]:box((k,1.06,2.66*s),(.18,2.12,.08),'875033')
  for j in range(14):
   h=1.66-j*.19
   box((s*2.76,3+j*.12,0),(.12,.139,4.91-j*.34),tone)
  for j in range(11):
   box((0,4.75-j*.179,s*(j*.29+.13)),(6.35,.25,.405),clay if j%2 else '8e3723')
  for y in [1.25,2.4]:
   for k in [-1,1]:
    box((s*2.8,y,k*1.2),(.13,1.02,.81),oak)
    box((s*2.88,y,k*1.2),(.04,.81,.64),'ffce7d',102)
    box((s*2.92,y,k*1.2),(.049,.87,.062),oak)
 box((1.42,4.47,1.1),(.69,2.33,.68),'887568')
 box((1.42,5.6,1.1),(.86,.18,.84),'423a38')
 if mill:
  lathe([(0,1.4,1.4),(5.5,1.38,1.38),(7.3,1.83,1.83)],'f1dba4')
  lathe([(7.3,2,2),(9.2,.04,.04)],'65302c')
 shift(start,(x,hill(x,z),z))
 keep('Дом',(0,0,0),'house')
for j,z in enumerate([25,65,105]):
 for i,s in enumerate([-1,1]):
  for n in range(2):
   a=s*(9.6 if not n else 15.8)
   home(a,z+n*6,('eac27d','d5cdad','e29d7e')[j],('b44827','426576','bb7340')[j],j==1 and s<0 and not n)
# painted palisades, farm pond and race beneath the wheel
for a in np.arange(0,tau,.63):
 x=1.75*cos(a);y=1.75*sin(a)
 rod((0,0,0),(x,y,0),.087,oak,100,7)
 box((x,y,0),(.47,.36,.65),'99623b')
for q in [-.28,.28]:
 pipe([(1.59*cos(a),1.59*sin(a),q) for a in np.linspace(0,tau,37)],.092,bronze)
rod((0,0,-.6),(0,0,.83),.19,dark,101)
keep('wheel',(-9.6,1.8,61.64))
box((-10,.041,60.4),(11,.05,2.83),'479eaf',98)
for h in [0,.48,1]:box((-6,h+.22,60.5),(.31,.39,2.95),'965b32')
for zr in [59.39,61.63]:box((-6.19,.66,zr),(.28,1.55,.31),oak)
# pond stays fixed while the timber pivots beside it
keep('millPond')
for h in [0,.32,.64]:box((.68,h+.2,0),(1.62,.28,.16),'c88544')
for dx in [0,1.3]:box((dx,.52,-.13),(.14,1.13,.16),oak)
keep('dam',(-6.33,.01,58.98))
# Ditch, cart bed, spoked wheels and shafts.
oval((4.2,.03,25),(2.55,.064,1.16),'493b23',100,k=20)
keep('Канава')
for s in [-1,1]:
 box((s*.62,.69,-.65),(.12,.11,3.41),oak)
 for h in [.78,1.03,1.28]:box((s*.64,h,.21),(.09,.21,1.95),'9b673a')
 pipe([(s*.84,.61+.59*cos(a),.59*sin(a)) for a in np.linspace(0,tau,28)],.081,dark,101)
 for a in np.arange(0,tau,pi/5):
  rod((s*.84,.61,0),(s*.84,.61+.57*cos(a),.57*sin(a)),.035,oak)
 box((s*.64,1.01,1.12),(.14,1.07,.14),oak)
box((0,.683,.16),(1.39,.18,2),oak)
for j in range(4):oval((-.31+.64*(j%2),1.03,-.41+j//2*.8),(.33,.48,.39),'dfb270',124)
keep('cart',(4.25,.01,25))
for k in range(5):
 x=1.9+k*1.52
 for z in [107,111.8]:
  if z==107 and k in (1,2):continue
  box((x,.53,z),(.135,1.2,.14),oak)
  for h in [.42,.86]:
   if k<4 and (z>110 or k>=3):box((x+.76,h,z),(1.59,.102,.087),'ae8050')
for x in [1.9,7.98]:
 for h in [.42,.86]:box((x,h,109.4),(.11,.107,4.81),'af754b')
keep('Загон')
for i in range(3):
 oval((0,.66,0),(.4,.392,.64),'e6d8b4',124)
 for j in range(19):
  a=rng.random()*tau
  oval((.32*cos(a),rng.uniform(.55,.84),.5*sin(a)),(.113,.18,.152),'f2e5c9',124,k=8)
 oval((0,.78,.55),(.22,.25,.31),'4c3a2e')
 for s in [-1,1]:
  oval((s*.21,.9,.59),(.127,.071,.062),'68482a')
  oval((s*.136,.846,.776),(.038,.042,.037),'19171c',101)
  for f in [-1,1]:rod((s*.245,.02,f*.32),(s*.22,.53,f*.32),.064,'564030')
 keep('sheep'+str(i))
# Enclosing trees, north skyline and old tower with broken battlements.
for i in range(114):
 x=rng.choice([-1,1])*rng.uniform(14,46);z=rng.uniform(-9,171)
 if any(abs(z-q)<11 and abs(x)<21 for q in [25,65,105]):continue
 h=hill(x,z);k=rng.uniform(.54,1.23)
 rod((x,h-.3,z),(x,h+5*k,z),[.44*k,.18*k],oak,100,8)
 for a in range(5):
  oval((x+sin(4*a)*1.42*k,h+k*(4.4+a*.54),z+cos(4*a)*k),(2.55*k,1.97*k,2.13*k),rng.choice(['617931','456839','849437','b59736']),100,k=9)
 if i%16==0:keep('Роща '+str(i))
for s in [-1,1]:
 for j in range(13):
  x=s*(6+j*4.8);z=rng.uniform(188,206)
  rod((x,-5,z),(x+s*3,rng.uniform(17,32)-j*.49,z+5),[rng.uniform(8,16),.4],'455677',100,7)
lathe([(0,2.61,2.61),(15,1.96,1.96),(15.3,2.37,2.37)],'48404c',100,14)
for a in np.arange(10)*tau/10:
 box((2.1*sin(a),15.55,2.1*cos(a)),(.67,1.6,.71),'554b4a')
box((0,13,-1.98),(.66,1.8,.14),'ffd786',102)
shift(len(verts)-67,(5,3,183))
keep('Хребет')
# Campfire and cover.
for i in range(14):
 a=i*tau/14
 oval((.84*sin(a),.125,.84*cos(a)),(.25,.19,.23),'5a4c49',100,k=9)
for i in range(9):
 a=i*2.4
 rod((.61*sin(a),0,.61*cos(a)),(-.37*sin(a),.66,-.37*cos(a)),.108,'502c1b')
oval((0,.24,0),(.52,.105,.5),'ff5d12',102)
keep('fire',(0,3.125,144))
oval((0,.58,0),(1.36,1.24,1.17),'645e64',100,k=10)
oval((.68,.4,-.31),(.92,.72,.98),'736b66',100,k=8)
keep('rock',(-4,3.1,151))
for i in range(3):
 box((0,0,0),(.21,.278,.042),'a97a32',101)
 for a in [0,2.094,4.189]:
  rod((.078*sin(a),.09*cos(a),-.03),(.078*sin(a+2.094),.09*cos(a+2.094),-.03),.008,'5ffcff',102)
 keep('slab'+str(i))
rod((0,0,-.6),(0,0,.6),[.043,.061],oak)
oval((0,0,-.566),(.091,.122,.097),'ff7231',102)
keep('torch')
exec((Path(__file__).parent/'onyx.py').read_text())
(out/'valley.bytes').write_bytes(struct.pack('<i',count)+data.getvalue())
(out/'valley_layout.json').write_text(json.dumps(dict(items=items),ensure_ascii=False))
print('far shore',count,len(data.getvalue()))
