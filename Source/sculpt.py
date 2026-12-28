"""After export.py --edited, bake the replacement Unity meshes. Uses x,y(up),z."""
from pathlib import Path
import numpy as np, math, json,struct,random,io
from math import sin,cos,pi,tau
out=Path(__file__).resolve().parents[1]/'Assets/Resources'
rng=random.Random(691)
items=json.loads((out/'layout.json').read_text())['items']
raw=(out/'world.bytes').read_bytes()
count=struct.unpack('<i',raw[:4])[0]
assert not any(o['group']=='Ворон' for o in items),'Run export.py --edited first'
data=io.BytesIO()
verts=[];faces={};offset=0
def save(name,group='map',p=(0,0,0)):
 global count,offset
 a=np.concatenate(verts).astype('<f4')
 assert np.isfinite(a).all()
 def n(i):data.write(struct.pack('<i',i))
 n(len(a));data.write(a.tobytes());n(len(faces))
 for m,ff in faces.items():
  t=np.concatenate(ff).astype('<i4')
  n(m);n(t.size);data.write(t.tobytes())
 items.append(dict(group=group,name=name,id=count,p=p,s=[1]*3,r=[0,0,0,1]))
 count+=1;verts.clear();faces.clear();offset=0
def norm(v):return v/np.maximum(np.linalg.norm(v,axis=-1,keepdims=True),1e-12)
def sheet(xyz,c,m=100,flip=False,uv=None):
 global offset
 v=np.array(xyz,float);h,w=v.shape[:2]
 a,b=np.gradient(v,axis=(0,1));N=norm(np.cross(b,a))*(-1 if flip else 1)
 grid=np.arange(h*w).reshape(h,w)+offset
 i=grid[:-1,:-1].ravel()[:,None]
 t=i+np.array([0,1,w,1,w+1,w])
 if flip:t=t.reshape(-1,3)[:,::-1]
 if uv is None:uv=np.stack(np.meshgrid(np.linspace(0,1,w),np.linspace(0,1,h)),axis=-1)
 rgb=np.array(list(bytes.fromhex(c)))/255
 verts.append(np.concatenate([v,N,uv,np.broadcast_to(rgb**2,v.shape)],axis=2).reshape(-1,11))
 faces.setdefault(m,[]).append(t.ravel());offset+=w*h
def lathe(rows,c,m=100,k=28,fold=0):
 v=[]
 for y,xr,zr,*extra in rows:
  z=extra[0] if extra else 0
  v.append([(xr*sin(a)*(1+fold*cos(12*a)),y,z+zr*cos(a)*(1+fold*cos(12*a))) for a in np.linspace(0,tau,k+1)])
 sheet(v,c,m)
def oval(p,r,c,m=100,angle=0,k=16,yaw=0):
 a,b=np.meshgrid(np.linspace(0,tau,k+1),np.linspace(-1.565,1.565,k//2+1))
 x,y,z=r[0]*np.sin(a)*np.cos(b),r[1]*np.sin(b),r[2]*np.cos(a)*np.cos(b)
 y,z=y*cos(angle)-z*sin(angle),y*sin(angle)+z*cos(angle)
 x,z=x*cos(yaw)+z*sin(yaw),-x*sin(yaw)+z*cos(yaw)
 sheet(np.stack([x,y,z],-1)+p,c,m)
def pipe(path,r,c,m=100,k=9):
 v=np.array(path);axis=norm(np.gradient(v,axis=0))
 u=norm(np.cross(axis,[0,1,0] if abs(axis[0,1])<.92 else [1,0,0]))
 w=np.cross(axis,u)
 a=np.linspace(0,tau,k+1)[None,:,None]
 sheet(v[:,None,:]+np.broadcast_to(r,(len(path),))[:,None,None]*(u[:,None,:]*np.cos(a)+w[:,None,:]*np.sin(a)),c,m)
def rod(a,b,r,c,m=100,k=9):pipe([a,b],r,c,m,k)
def box(p,s,c,m=100):
 for i in range(3):
  for sign in [-1,1]:
   v=np.roll(np.array([[[-1,-1,sign],[1,-1,sign]],[[-1,1,sign],[1,1,sign]]]),i,axis=2)
   sheet(v*np.array(s)*.5+p,c,m,sign<0)
# Raven, hooked bill, layered primaries, wedge tail and articulated feet
ink='182131';quill='27364a';black='10141c';brass='bc894b';steel='475467';edge='849199'
oval((0,.175,-.028),(.084,.092,.171),ink,100,-.42,32)
oval((0,.254,.063),(.068,.086,.062),ink,100,.25,24)
for i in range(-4,5):
 oval((i*.012,.104,-.205+abs(i)*.011),(.019,.008,.117),ink if i%2 else quill,100,-.32,12,-i*.063)
for s in [-1,1]:
 pipe([(s*.041,.16,-.047),(s*.046,.069,-.035),(s*.051,.012,.012)],[.014,.009,.006],black)
 for j in [-1,0,1]:
  pipe([(s*.051,.012,.012),(s*.051+j*.015,.014,.048),(s*.051+j*.026,.005,.073-abs(j)*.01)],[.006,.004,.001],quill)
 rod((s*.051,.012,.012),(s*.051,.003,-.037),[.006,.001],black)
for i in range(13):
 a=i*.38-2.28
 oval((sin(a)*.056,.237,.076+.049*cos(a)),(.011,.046,.012),quill if i%3==0 else ink,100,-.27,10)
save('body','Ворон')
oval((0,0,0),(.069,.067,.085),ink,100,0,32)
pipe([(0,.004,.052),(0,.003,.097),(0,-.002,.15),(0,-.022,.176)],[.038,.027,.014,.001],quill,100,16)
pipe([(0,-.026,.052),(0,-.027,.098),(0,-.021,.165)],[.021,.014,.002],black)
for s in [-1,1]:
 oval((s*.058,.013,.04),(.013,.016,.017),'080a0d',101)
 oval((s*.067,.018,.046),(.004,.004,.004),'dedacf',102)
 oval((s*.023,.013,.099),(.004,.004,.009),black)
save('head','Ворон',(0,.327,.085))
for s in [-1,1]:
 oval((s*.14,0,-.028),(.17,.028,.091),ink,100,0,20)
 for row in range(3):
  for j in range(14):
   f=j/13
   base=np.array([s*(.018+.24*f),.013*row,.03+.013*sin(pi*f)])
   end=base+np.array([s*(.015+.305*f),-.013,-.225+.065*f])*(1-.26*row)
   d=end-base
   oval((base+end)*.5,(.024,.008,np.linalg.norm(d)*.53),[ink,quill,'1c293c'][(j+row)%3],100,0,12,math.atan2(d[0],d[2]))
 save('left' if s<0 else 'right','Ворон',(s*.059,.212,.039))
# Warrior. Recessed socket sculpted directly into the face grid.
iron='323e4e';leather='492f28';gold='ce9858';bone='b99976'
lathe([(.15,.41,.24,-.175),(.84,.345,.235,-.14),(1.81,.47,.245,-.084),(2.02,.325,.194,-.04)],'421e27',100,80,.085)
lathe([(1.84,.16,.14),(2.13,.16,.15)],leather)
for i in range(5):
 y=1.18+i*.105;w=.308+.03*i
 lathe([(y,w,.22),(y+.045,w+.009,.247),(y+.15,w-.02,.215)],iron if i%2 else steel,101)
 lathe([(y,w+.003,.225),(y+.019,w+.012,.24)],brass,101)
lathe([(1.63,.402,.25),(1.77,.46,.292),(1.91,.446,.258),(2.01,.237,.203),(2.016,.16,.15)],steel,101,48)
lathe([(1.96,.32,.255),(2,.31,.254),(2.052,.28,.222)],iron,101)
lathe([(2.042,.29,.235),(2.06,.288,.231)],gold,101)
lathe([(1.12,.341,.249),(1.25,.345,.252)],leather)
for s in [-1,1]:
 pipe([(s*.39,1.885,.146),(s*.26,1.813,.25),(0,1.666,.276)],.016,gold,101)
 for j in range(6):
  x=.067*j
  oval((s*x,1.878-.08*x,.269*math.sqrt(1-(x/.457)**2)),(.014,)*3,brass,101,k=10)
 for j in range(4):
  x=s*(.075+j*.093)
  pipe([(x,1.91,.257-.31*abs(x)),(x-.016,1.861,.277-.32*abs(x)),(x+.013,1.84,.291-.35*abs(x)),(x-.023,1.79,.294-.36*abs(x))],.003,black)
for y,z,r in [(1.195,.25,.08),(1.72,.286,.064)]:
 oval((0,y,z),(r,r,.027),gold,101)
 oval((0,y,z+.024),(r*.65,r*.65,.019),'314655',101)
for j in range(13):
 a=(j-6)*.21
 pipe([(sin(a)*.334,1.135,.245*cos(a)),(sin(a)*.4,.815+.043*cos(j),.288*cos(a))],[.07,.096],iron if j%2 else steel,101,8)
save('body','Гром')
for s in [-1,1]:
 lathe([(-1.12,.112,.194,.06),(-1.045,.119,.204,.058),(-.93,.106,.106),(-.71,.128,.136),(-.57,.114,.122),(-.12,.158,.157),(.01,.135,.121)],iron,101)
 for y in [-.96,-.69,-.48,-.25]:
  lathe([(y,.134,.153),(y+.028,.136,.16)],brass,101)
 oval((0,-.555,.096),(.134,.153,.089),steel,101)
 save('legL' if s<0 else 'legR','Гром',(s*.193,1.12,0))
 lathe([(-.836,.09,.116),(-.563,.136,.146),(-.43,.095,.102),(-.21,.135,.148),(0,.132,.136)],leather)
 oval((0,-.888,.031),(.102,.145,.114),iron,101)
 for j in range(4):
  y=-.819+j*.077;w=.107+j*.012
  lathe([(y,w,.131),(y+.095,w+.014,.15)],steel,101)
  lathe([(y,w+.005,.139),(y+.016,w+.01,.142)],brass,101)
 for j in range(3):
  y=-.225+j*.104;w=.18+j*.018
  lathe([(y,w,.22),(y+.078,w*.96,.211),(y+.148,w*.73,.162),(y+.191,.013,.026)],steel if j==2 else iron,101,32)
  lathe([(y,w+.008,.227),(y+.024,w+.007,.226)],gold,101)
  for a in [-.65,0,.65]:oval((w*.97*sin(a),y+.049,.221*cos(a)),(.012,)*3,brass,101,k=10)
 save('armL' if s<0 else 'armR','Гром',(s*.485,1.814,0))
# front faces +Z; the damaged side is -X
def front(x,y):
 d=((x+.078)/.06)**2+((y-.012)/.05)**2
 return .198*math.sqrt(max(.006,1-(x/.186)**2-(y/.244)**2))-.111*math.exp(-d*1.65)+.012*cos(x*35)*sin(y*39)
for s in [-1,1]:
 v=[]
 for y in np.linspace(-.174,.157,60):
  width=.174*math.sqrt(1-(y/.23)**2)
  v.append([(x,y,front(x,y)) for x in np.linspace(.009*sin(103*y)+.004*sin(230*y),s*width,45)])
 sheet(v,bone if s<0 else '93634c',100,s<0)
 face=verts[-1]
 xx,yy=face[:,0],face[:,1]
 seam=np.abs(xx-.009*np.sin(103*yy)-.004*np.sin(230*yy))
 weather=.85+.12*np.sin(97*xx)*np.cos(81*yy)
 if s<0:
  d=np.hypot((xx+.076)/.052,(yy-.014)/.041)
  weather*=np.clip((d-.8)*2.1,.001,1)
  weather*=1-.55*np.exp(-((yy+.07)/.017)**2)
 else:
  weather*=1-.64*np.exp(-((xx-.076)/.055)**2-((yy-.012)/.031)**2)
 face[:,8:]*=(weather*np.clip(seam*53,.35,1))[:,None]
oval((0,0,-.075),(.176,.204,.125),leather)
oval((.02,-.031,.185),(.027,.053,.036),'9e6048',100,-.22)
oval((.075,.011,.181),(.032,.014,.012),'ceb796')
for sign in [-1,1]:
 pipe([(.075+.035*cos(a),.011+sign*.012*sin(a),.187-.009*cos(a)) for a in np.linspace(0,pi,16)],.0048,'704635')
for j in range(3):
 pipe([(x,.065+j*.009+.004*sin(x*38),front(x,.065+j*.009)+.001) for x in np.linspace(.019,.131,22)],.0019,'653d33')
oval((.073,.01,.192),(.012,.013,.006),'543525')
oval((.072,.01,.197),(.006,.008,.003),black)
oval((.069,.015,.201),(.002,)*3,'fff1cd',102)
pipe([(.01,.036,.201),(.067,.051,.181),(.139,.064,.126)],[.014,.022,.009],'372421')

for a in [0,pi]:
 pipe([(x,y,front(x,y)+.006) for t in np.linspace(a,a+pi,24) for x,y in [(-.076+.055*cos(t),.014+.043*sin(t))]],.0045,'87664c')
pipe([(-.11,-.105,.111),(-.05,-.107,.17),(0,-.103,.179),(.083,-.099,.15)],.014,'352124')
for j in range(6):
 x=-.094+.016*j
 oval((x,-.104,front(x,-.104)+.012),(.008,.013+rng.random()*.004,.013),'dbbf96',k=12)
for i in range(31):
 x=.006+.004*i
 pipe([(x,-.073-.014*cos(x*44),front(x,-.081)+.009),(x,-.128,front(x,-.128)+.03),(x*.67,-.22+.034*rng.random(),.128+.013*sin(80*x))],[.011,.013,.001],'403532' if i%2 else '54443b')
lathe([(.086,.205,.226),(.152,.207,.212),(.212,.151,.171),(.246,.078,.091),(.25,.001,.001)],iron,101,48)
lathe([(.084,.211,.235),(.105,.216,.236),(.115,.207,.23)],brass,101,48)
for s in [-1,1]:
 pipe([(s*.171,.11,.103),(s*.166,.002,.093),(s*.145,-.134,.087)],[.048,.039,.014],steel,101)
 pipe([(s*.153,.108,.164),(s*.113,.158,.179),(0,.225,.13)],.011,brass,101)
save('head','Гром',(0,2.25,0))
# Bridge: slightly cambered deck, stone voussoirs, gilded tracery and hanging lights.
def deck(z):return .086+1.52*sin(pi*(z-650)/32)**2
def rail(x,h,a,b,r,c,m=101):
 pipe([(x,deck(z)+h,z) for z in np.linspace(a,b,int((b-a)*3)+1)],r,c,m)
for j in range(64):
 z=650+j*.5
 for a,b in [(-3.36,-2.78),(-2.78,2.78),(2.78,3.36)]:
  v=[[(x,deck(t),t) for x in (a,b)] for t in (z,z+.5)]
  sheet(v,'a39b92' if a==-2.78 else '454554',103,True,np.array(v)[:,:,[0,2]]*.34)
for s in [-1,1]:
 x=s*3.44
 for a in [2.4,2.79,3.22]:rail(s*a,.008,650,682,.022,brass)
 for a in [.19,1.09,1.17]:rail(x,a,650,682,.055,brass)
 rail(x,1.215,650,682,.018,'ffce73',102)
 rail(x,-.16,650,682,.218,iron)
 for j in range(32):
  z=650+j
  rod((x,deck(z),z),(x,deck(z)+1.16,z),.039,gold,101)
  for h in [.45,.9]:
   pipe([(x,deck(t)+h+.19*cos(a),t) for a in np.linspace(0,tau,18) for t in [z+.5+.36*sin(a)]],.019,brass,101,6)
  pipe([(x,deck(t)+.69+.43*sin(a),t) for a in np.linspace(0,tau,6+1) for t in [z+.5+.48*cos(a)]],.023,gold,101,6)
  oval((x,deck(z+.5)+.67,z+.5),(.064,)*3,'ffe19b',102,k=10)
 for j in range(9):
  z=650+4*j;y=deck(z)
  for h,w,l,c in [(.22,.42,.44,iron),(.47,.44,.08,gold),(.93,.261,.90,steel),(1.4,.38,.08,gold),(1.51,.29,.15,iron)]:
   box((x,y+h,z),(w,l,w),c,101)
  oval((x,y+1.83,z),(.128,.254,.128),'ffe4a1',102)
  for a in np.linspace(0,tau,7):
   pipe([(x+r*cos(a),y+h,z+r*sin(a)) for h,r in [(1.56,.1),(1.82,.18),(2.04,.106),(2.22,.003)]],.019,gold,101)
  if j%2==0:
   rod((x,-1.6,z),(x,y,z),[.59,.31],steel,101,12)
 for z in [650,658,666,674]:
  pipe([(x,-1.7+(deck(z+4)+1.28)*sin(a),z+4-4*cos(a)) for a in np.linspace(0,pi,35)],.18,brass,101)
 for z in [652,666,680]:
  y=deck(z)
  for d in [-.33,.33]:
   pipe([(s*a,y+h,z+d) for a,h in [(3.84,-.72),(3.91,2.23),(3.74,4.46),(3.53,6.23),(3.72,8.53)]],[.42,.264,.168,.11,.004],steel,101,12)
   pipe([(s*a,y+h,z+d-.086) for a,h in [(3.49,.03),(3.62,2.23),(3.54,4.46),(3.4,6.23),(3.72,8.53)]],.045,gold,101)
   for H in [0,.34]:
    pipe([(s*3.57*cos(a),y+3.68+H+2.65*sin(a)+.77*sin(a)**10,z+d) for a in np.linspace(0,pi/2,40)],.075 if H else .098,brass,101)
  for h in [2.32,3.56,5.53,6.43]:
   box((s*3.77,y+h,z),(.69,.16,1.08),gold,101)
  for h in [5.86,6.05]:
   pipe([(s*.74*sin(a),y+h+.77*cos(a),z) for a in np.linspace(0,pi,32)],.043,gold,101)
  if z!=652:continue
  for a in [0,.19]:
   pipe([(s*3.79,deck(t)+5.67-3.14*sin(pi*(t-652)/14)**2+a,t) for t in np.linspace(652,680,86)],.037,brass,101)
 for t in range(653,680):
  rod((s*3.44,deck(t)+1.17,t),(s*3.79,deck(t)+5.67-3.14*sin(pi*(t-652)/14)**2,t),.017,gold,101)
for z in [652,666,680]:
 y=deck(z)
 rod((0,y+6.94,z),(0,y+6.23,z),.027,brass,101)
 oval((0,y+5.95,z),(.188,.41,.188),'ffe8b2',102)
for x in (-3.28,3.28):rail(x,-.12,650,682,.172,iron)
for z in [650,682]:
 box((0,deck(z)-.11,z),(6.66,.21,.04),iron,101)
save('Мост судеб')
# Rebuild chapter III. Two branching loops; bowed paths, shaded leaf litter, ferns.
def branches(z):
 for a,b,l,r in [(480,539,17,13),(539,601,11,18)]:
  if a<z<b:
   u=(z-a)/(b-a)
   return [-l*sin(pi*u)**1.45+1.9*sin(4*pi*u),r*sin(pi*u)**1.4+.8*sin(5*pi*u)]
 return [0]
def dist(x,z):
 return min(abs(x-a) for a in branches(z))
def clear(x,z):return dist(x,z)<3.55 or (598<z<621 and abs(x)<12) or (z>636 and abs(x)<15)
for a,b in [(464,480),(480,539),(539,601),(601,650)]:
 for j in range(len(branches((a+b)/2))):
  v=[]
  for z in np.linspace(a,b,4*(b-a)+1):
   x=branches(z)[min(j,len(branches(z))-1)]
   w=1.89+.21*sin(z*1.3)+.19*sin(z*.54)
   v.append([(x+s*w,.087+j*.007,z) for s in [-1,1]])
  sheet(v,'e0d2bd',104,True,np.array(v)[:,:,[0,2]]*.32)
save('Тропа')
# A gradual scatter of small stones at the edge of each trail.
for z in np.arange(470,645,.42):
 for cx in branches(z):
  x=cx+rng.choice([-1,1])*rng.uniform(1.52,2.38)
  r=rng.uniform(.017,.093)
  oval((x,.074,z),(r,r*.64,r*1.17),rng.choice(['736c5d','555756','634736']),100,k=8)
save('Галька')
old=items[:]
items=[]
for o in old:
 name=o['name'].split('.')[0];x,y,z=o['p']
 if o['group']=='Гром' and o['id']<struct.unpack('<i',raw[:4])[0]:continue
 if o['group']=='map':
  if name in ('Арка','Золотой узор','Вензель','Свет перил','Лесная трава','Прогалина') or (name in ('Тропа','Мост судеб') and o['id']<struct.unpack('<i',raw[:4])[0]):continue
  if name in ('Могучий лес','Валун'):
   o['p'][0]+=rng.uniform(-1.65,1.65);o['p'][2]+=rng.uniform(-1.32,1.32)
   if clear(o['p'][0],o['p'][2]):continue
  if name=='Дальний берег':
   o['p'][2]+=rng.uniform(0,20)
   if abs(x)<9:continue
  if name.startswith(('oak','pine','stone')) and z>462 and clear(x,z):continue
 items.append(o)
trees=[o for o in items if o['name'].startswith('Могучий лес')]
for z in np.arange(466,648,4.5):
 for x in np.arange(-90,91,5.3):
  if 3<abs(x)<36:continue
  xx=x+rng.uniform(-1.4,1.4);zz=z+rng.uniform(-1.6,1.6)
  if clear(xx,zz):continue
  o=dict(rng.choice(trees));o['p']=[xx,.066,zz];items.append(o)
# Add natural ground cover in clumps, combined into local chunks
for start in range(466,646,15):
 for _ in range(115):
  z=rng.uniform(start,start+15);x=rng.choice(branches(z))+rng.choice([-1,1])*rng.uniform(1.96,6.2)
  if dist(x,z)<1.94 or (598<z<621 and abs(x)<6):continue
  for j in range(8):
   a=rng.random()*tau;l=rng.uniform(.18,.57);w=l*.084
   sheet([[(x+u*l*cos(a)+s*w*b*sin(a),.061+l*h,z+u*l*sin(a)-s*w*b*cos(a)) for s in (-1,1)] for u,h,b in [(0,0,.11),(.37,.66,1),(.78,.54,.54),(.96,.24,.018)]],rng.choice(['627337','384d32','758243','566843']))
 save('Папоротник')
# Keep original Blender assets intact, replace their runtime instances only.
(out/'layout.json').write_text(json.dumps(dict(items=items),ensure_ascii=False))
(out/'world.bytes').write_bytes(struct.pack('<i',count)+raw[4:]+data.getvalue())
print(count,len(items))
