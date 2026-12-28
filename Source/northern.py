"""Eteria V and VI. Mesh library, route, scenery and prop pivots. Units are metres."""
from pathlib import Path
exec((Path(__file__).parent/'sculpt.py').read_text().split('# Raven,')[0].replace("assert not any(o['group']=='Ворон' for o in items)","assert True"))
from scipy.interpolate import PchipInterpolator
raw=b'';count=0;items=[];rng.seed(90619)
def keep(name,group='stone',p=(0,0,0)):save(name,group,p)
def field(keys):
 a=np.array(keys);return PchipInterpolator(a[:,0],a[:,1])(np.arange(3101))
x=field([(0,0),(60,0),(192,39),(323,-3),(472,-59),(633,38),(705,46),(846,-23),(950,-43),(1092,28),(1230,-16),(1392,-80),(1510,8),(1610,47),(1682,13),(1740,-13),(1780,0),(1840,26),(1900,-6),(1978,25),(2050,-16),(2110,10),(2155,-4),(2186,-4),(2204,-3.8),(2219,0),(2345,0),(2400,22),(2458,-17),(2510,13),(2566,-9),(2635,31),(2700,-14),(2757,4),(2800,0),(2855,0),(2900,-25),(2975,19),(3045,-20),(3100,0)])
y=field([(0,3),(82,3),(205,8),(380,2),(504,10),(600,6),(880,21),(966,14),(1200,32),(1430,25),(1580,41),(1730,66),(1840,60),(1930,71),(2020,69),(2100,83),(2180,77),(2325,77),(2340,78),(2790,168),(2860,168),(2900,155),(2980,131),(3050,103),(3100,77)])
width=field([(0,64),(80,151),(350,181),(650,122),(941,170),(1260,144),(1460,115),(1670,96),(1780,46),(1840,13),(1900,5),(1950,8),(2010,4),(2078,11),(2118,4),(2165,8),(2180,6),(2192,1.42),(2208,1.42),(2217,3),(2243,17),(2296,24),(2312,19),(2328,6),(2341,2.42),(2380,3.6),(2500,2.87),(2550,5.1),(2600,3.35),(2760,3),(2796,10),(2811,9),(2823,3.1),(2848,17),(2860,11),(2896,3.1),(2921,7.3),(2966,4.1),(2993,6),(3045,4),(3100,12)])
fork=np.zeros(len(x))
for a,b,k in [(151,606,84),(762,1221,-91),(1282,1698,69)]:
 fork[a:b]=np.sin(np.arange(b-a)*pi/(b-a))**2*k
cols=np.linspace(-1,1,41)
# One shared height table is consumed by the terrain builder and the movement code.
h=np.zeros((len(x),len(cols)))
for z in range(len(x)):
 u=cols*width[z]
 rough=np.maximum(0,np.minimum(abs(u),abs(u-fork[z]))-4)
 w=np.clip((1820-z)/130,0,1)
 h[z]=y[z]+w*np.minimum(rough*.22,6)*(.58+.35*np.sin(u*.058+z*.030)+.26*np.cos(u*.109-z*.064))
 if 2340<=z<2790:h[z]=78+(z-2340)*.2
def at(z,d=0):return float(np.interp(d/width[z],cols,h[z]))
def xyz(z,d=0,dy=0):return (x[z]+d,at(z,d)+dy,z)
def lin(z,d):
 v=d/width[z]*20+20;j=np.clip(np.floor(v).astype(int),0,39)
 return h[z,j]+(h[z,j+1]-h[z,j])*(v-j)
def trail(start,end,side=False):
 zz=np.arange(start,end+1)[:,None];w=np.linspace(-1,1,4)
 r=1.54 if side else 2.72
 dx=(fork[zz] if side else 0)+r*w*(1+.092*np.sin(zz*.52+w))
 p=np.stack([x[zz]+dx,lin(zz,dx)+.058,np.broadcast_to(zz,dx.shape)],-1)
 sheet(p,'c69f6a' if start<810 else '897e71',141 if start<920 else 142,True,p[:,:,[0,2]]/4)
def tunnel(z):
 return 2214<=z<=2823
# Shared, finely divided land, with visible bluff and ravine edges.
cuts=sorted(set(list(range(0,3101,62))+[700,1200,1820,2180,2214,2340,2790,2823,2860,3100]))
for a,b in zip(cuts,cuts[1:]):
 z=np.arange(a,b+1)[:,None];u=width[z]*cols
 land=np.stack([x[z]+u,h[a:b+1],np.broadcast_to(z,u.shape)],-1)
 if a<2340 or a>=2790:
  sheet(land,'a4c45a' if a<700 else 'a89268' if a<1200 else '716d70',140 if a<700 else 141 if a<1200 else 142,True,land[:,:,[0,2]]/5)
 else:
  # Flat treads with bevelled risers. A continuous walking surface prevents camera judder.
  q=[]
  for k in range(a,b):
   for s in [0,.84,.99]:
    cx=x[k]*(1-s)+x[k+1]*s;w=width[k]*(1-s)+width[k+1]*s
    q.append([(cx+t*w,at(k)+(.19 if s>.9 else 0),k+s) for t in np.linspace(-1,1,5)])
  q.append([(x[b]+t*width[b],at(b),b) for t in np.linspace(-1,1,5)])
  q=np.array(q);sheet(q,'777475',142,True,q[:,:,[0,2]]/3)
 keep('ground'+str(a),'ground')
 if a<1820:
  trail(a,b)
  for start,end in [(151,606),(762,1221),(1282,1698)]:
   lo=max(start,a);hi=min(end,b)
   if hi>lo:trail(lo,hi,True)
  keep('trail'+str(a),'path')
 for sign in [-1,1]:
  wall=[]
  for k in range(a,b+1):
   outside=a<1820
   pit=sign==1 and (2180<=a<2214 or a>=2860)
   high=(42+14*sin(k*.034)+10*sin(k*.073)) if outside else (7 if a<2340 else 4.8)+1.02*cos(k*.04) if tunnel(a) else (84+16*sin(k*.08))
   if tunnel(a):high=(16 if a<2340 else 8.45)+.77*cos(.27*k)
   if a>=2860 and sign<0:high=5.4+1.82*sin(.19*k)+1.64*sin(.57*k)
   if pit:high=-57 if a<2214 else -244
   row=[]
   for j in range(8):
    t=j/7;dh=high*t
    spread=(t*50 if outside else 6*t if not tunnel(a) else 1.5*t)
    drift=(.15+t*.83)*(1.7+.66*cos(j*7+k*.69)+.44*sin(k*1.77-j*6))
    row.append((x[k]+sign*(width[k]+spread+drift-.31),at(k,sign*width[k])+dh-(.69 if j==0 else 0),k))
   wall.append(row)
  wall=np.array(wall)
  uv=np.broadcast_to(np.linspace(0,abs(high),8)[None,:],wall.shape[:2])
  sheet(wall,'625e67',142,(sign==1)^(high<0),np.stack([wall[:,:,2],uv],-1)/4)
 if tunnel(a):
  roof=[]
  for k in range(a,b+1):
   loft=14 if a<2340 else 7.4 if a>=2790 else 5.3
   roof.append([(x[k]+(width[k]+4)*t,at(k)+loft*(1-.41*t*t)+.49*sin(k*.73+t*11)+.42*cos(t*9+k*.23),k) for t in np.linspace(-1,1,13)])
  roof=np.array(roof);sheet(roof,'514752',142,False,roof[:,:,[0,2]]/5)
 keep('ridge'+str(a),'wall')
# Irregular stone, articulated support, crop and meadow templates, instanced per hectare.
inst=[]
def put(name,pos,scale=(1,1,1),yaw=0):
 inst.append(dict(name=name,p=list(map(float,pos)),s=list(map(float,scale)),yaw=float(yaw)))
def rock(k,col):
 a,b=np.meshgrid(np.linspace(0,tau,10),np.linspace(0,1,7))
 sh=.97-.82*b**2.7+.12*np.sin(a*3+b*2+k)+.074*np.sin(a*6-b*2)
 hgt=b*(.91+.12*np.sin(2*a+k)+.07*np.cos(3*a+5*k))
 sh[-1,:]=0;hgt[-1,:]=.98
 p=np.stack([sh*np.sin(a)+b*.26*cos(k),hgt-.137,sh*np.cos(a)+b*.16*sin(k)],-1)
 sheet(p,col,142,False,np.stack([a,b*3],-1))
 keep('basalt'+str(k),'template')
for k in range(5):rock(k,['6a6061','70686c','625c68','817371','544f57'][k])
def grass(kind):
 global offset
 g=[];colors=[]
 for k in range(150):
  px=rng.uniform(-2.8,2.8);pz=rng.uniform(-3.75,3.75)
  for j in range(3):
   dx=px+rng.uniform(-.14,.14);dz=pz+rng.uniform(-.11,.11);top=rng.uniform(.24,.92)
   g.append([(dx-.053,-.13,dz),(dx+.053,-.13,dz+.044),(dx+.18*rng.random(),top,dz+.18)])
   colors.append(rng.choice(['7c984f','799155','697e3e','c6c479'] if kind==0 else ['b19554','c0a161','d8b76a','8c793e']))
  if kind==0:
   for t in range(4):
    r=t*pi*.5
    g.append([(dx+.08,top-.06,dz+.1),(dx+.08+.132*sin(r),top+.06,dz+.1+.132*cos(r)),(dx+.08+.14*cos(r),top+.05,dz+.1-.14*sin(r))])
    colors.append(rng.choice(['ffcc41','ff8b39','ece5f7','ae9eff']))
 a=np.array(g).reshape(-1,3);co=np.array([list(bytes.fromhex(c)) for c in colors])/255
 verts.append(np.column_stack([a,np.tile([0,1,0],(len(a),1)),a[:,[0,2]],np.repeat(co*co,3,axis=0)]))
 faces[143]=[np.arange(len(a))];offset+=len(a);keep('tuft'+str(kind),'template')
grass(0);grass(1)
steel='524952';rust='995735';pale='c2b299';ink='292730';aqua='4effff';gold='ffb333'
for s in (-1,1):
 rod((s*1.1,-.5,0),(s*.59,4.8,.3),.166,rust,101,7)
 rod((s*.59,4.8,.3),(s*.26+1.29,7.8,.79),.163,steel,101,8)
 for j in range(4):rod((s*(1.02-j*.12),j*1.23,0),(-s*(.9-j*.12),(j+1)*1.23,.2),.045,rust,101,6)
box((1.47,7.69,.71),(4.2,.29,.36),rust,101)
pipe([(-.46,7.64,.73),(-.91,6,.65),(-.45,5.2,.28),(-.88,3.65,.19)],.052,ink)
keep('pylon','template')
for j in range(7):
 t=j*2.4
 rod((.02,0,0),(.55*cos(t),1.12+.3*sin(t),.54*sin(t)),.046,'63402d')
 oval((.59*cos(t),1.12+.31*sin(t),.54*sin(t)),(.67,.52,.53),'6a7434',140,k=6)
keep('bush','template')
for i in range(3):
 box((0,.036,i*1.976),(3.8,.105,1.944),'9f9b8c',142)
 for sign in (-1,1):box((sign*1.47,.091,i*1.976),(.083,.012,1.4),'ccb678')
keep('slabs','template')
for i in range(10):
 for j in range(2):box((0,.13,i*.094),(.2,.08,.046),'a8794c',101)
keep('scrap','template')
for k in range(35,1800,6):
 for side in [-1,1]:
  d=side*rng.uniform(5.87,10);typ=0 if k<490 else 1
  if abs(d-fork[k])>4 and k<1160:put('tuft'+str(typ),xyz(k,d),(1,rng.uniform(.82,1.65),1.06))
  if 160<k<1700 and abs(fork[k])>15 and k<1110:
   put('tuft'+str(typ),xyz(k,fork[k]+side*5.25),(1,.96,1))
  if k<1060 and k%2:
   d=side*rng.uniform(15,50)
   if abs(d-fork[k])>10:put('tuft'+str(typ),xyz(k,d),(1.79,1.22,1.22))
  if k>1080:
   d=side*rng.uniform(4.1,12)
   if abs(d-fork[k])>3:put('basalt'+str(k%5),xyz(k,d),(.75,rng.uniform(.33,1.79),.6),k)
for k in range(99,1800,15):
 for s in (-1,1):
  d=rng.uniform(13,width[k]-.5)*s
  if abs(d-fork[k])<11:continue
  n=rng.uniform(.7,2)
  if k>1120:put('basalt'+str(k%5),xyz(k,d),(2*n,5*n,2.4*n),k*3)
  elif k>370:put('bush',xyz(k,d),(n,n,n),k)
  else:put('tuft1',xyz(k,d),(3.5,1.1,1.91))
for s in [-1,1]:
 for k in range(85,625,26):
  for i in range(3):
   d=s*(17.5+i*8)
   if abs(d-fork[k])>11:put('tuft1',xyz(k,d),(1.38,1.21,3.35))
for k in range(881,1820,47):
 d=(1 if k%2 else -1)*rng.uniform(9,24)
 if abs(d-fork[k])<5:d+=math.copysign(14,d)
 put('pylon',xyz(k,d),(1,1+(k%3)*.18,1),k*2)
for k in range(1003,1790,34):
 put('slabs',xyz(k,0,.013),(1,1,1),math.degrees(math.atan((x[k+5]-x[k])*.2)))
for k in range(1113,1645,18):
 for d in [-3.8,3.8]:put('scrap',xyz(k,d),yaw=k)
for k in [342,983,1494]:
 d=fork[k]
 put('pylon' if k>600 else 'bush',xyz(k,d+4),(1.26,1.55,1),25)
# Survey spots on the alternative trails, all walkable.
for k in range(318,375,5):
 for i in range(4):put("tuft0",xyz(k,fork[k]+4.75+4.6*i),(1.2,1.3,1.2),k%31)
for k in range(961,1009,6):
 put("slabs",xyz(k,fork[k]+3.36,.023),(1,.84,1),math.degrees(math.atan((x[k+5]+fork[k+5]-x[k]-fork[k])*.2)))
for k in range(1484,1506,4):
 put("scrap",xyz(k,fork[k]-3.9),(.8,.62,1),k)
# Ring of an old wheel on the high ground.
rim=xyz(1262,1,.176)
pipe([(rim[0]+1.06*cos(t),rim[1]+.14*cos(t),rim[2]+1.06*sin(t)) for t in np.linspace(0,tau,40)],.088,rust,101)
for t in np.arange(6)*pi/3:rod(rim,(rim[0]+cos(t),rim[1]+.14*cos(t),rim[2]+sin(t)),.037,steel,101)
keep('rim')
# The ridge is visible for a long way along the plains. Its central cleft remains open.
for s in (-1,1):
 for k in range(32):
  d=s*(62+23.4*k)
  put('basalt'+str(k%5),(d,11+rng.uniform(-12,19),1867+rng.uniform(-11,61)),(rng.uniform(18,31),rng.uniform(127,280),rng.uniform(32,61)),s*17)
 for k in range(1850,2181,19):
  put('basalt'+str(k%5),xyz(k,s*(width[k]+34),-12),(12,rng.uniform(85,172),17),s*11)
# Ruined masonry tower. Open crown, staggered courses and broken lintel.
for j in range(24):
 for k in range(17):
  a=tau*(k+.5*(j%2))/17
  if (j>19+2.3*cos(a*3)+1.1*sin(a)) or (j<6 and k in [8,9]) or (j in (12,13,14) and k in (4,8,12)):continue
  p=(6.3*sin(a)+.146*j,1.31*j+.65,6.3*cos(a))
  i=len(verts);box(p,(2.392,1.26,1.19),'827d74' if (j+k)%2 else '938880',142)
  R=np.array([[cos(a),0,sin(a)],[0,1,0],[-sin(a),0,cos(a)]])
  for v in verts[i:]:v[:,:3]=(v[:,:3]-p)@R.T+p
for j in range(6):
 a=-.28+j*.18
 cord=[(3+sin(a)*7,26,-cos(a)*7),(1+sin(a)*9,21,-8.1),(sin(a)*11,10+j,-7.71),(sin(a)*10,3+j,-8)]
 pipe(cord,.151,ink,101)
 for q in [.14,.39,.61]:oval(np.array(cord[1])*q+np.array(cord[2])*(1-q),(.242,.322,.18),'8a864a',100,k=8)
keep('tower','building',xyz(1796,-17,-1))
# Pool, waterfall and the negative space behind the curtain.
oval((14,58,2201),(17,1.2,24),'172630',98,k=32)
keep('pool')
for k in range(2):
 u,t=np.meshgrid(np.linspace(-4.78,29,57),np.linspace(0,1,34))
 layer=np.stack([u,57+t*105,2204+k*.424+np.sin(u*5+t*3)*.18+t*1.68],-1)
 sheet(layer,'191c2b',144,False,np.stack([u*.285,t*11],-1))
keep('fall')
for k in range(7):put('basalt'+str(k%5),(4+k*5,128,2216),(7.2,38,9),k)
# Ancient ribbed structure under the mountain, cable trays and broken instruments.
for a,b in [(2218,2339),(2342,2790),(2790,2820)]:
 for k in range(a,b,12 if a==2218 else 15):
  i=len(verts)
  w=width[k];H=10.26 if a==2218 else (6.39 if a==2790 else 4.02)
  for s in (-1,1):
   d=s*(w-.36)
   for j in (-1,0,1):pipe([(d,0,j*.16),(d,H*.64,j*.16),(.77*d,H*.94,j*.16),(.51*d,H,j*.16),(0,H,j*.16)],.132 if j else .184,steel,101,8)
   box((d,.34,0),(.63,.75,.66),rust,101)
   for t in [.24,.57,.67]:box((d,H*t,0),(.46,.114,.66),'716453',101)
   box((d,H*.57,-.345),(.117,.28,.05),gold,102)
  if a==2342:
   for q in [-1,1]:
    rod((q*.36,H-.37,-.26),(0,H-.1,-.26),.055,pale)
   for j in range(5):box((-.71+.09*j,H-.146,-.29),(.052,.08+.06*(j%3),.034),pale)
   box((-w+.59,2.55,-.35),(.531,.355,.235),'514842',101)
   oval((-w+.59,2.54,-.5),(.084,.081,.064),gold,102,k=9)
  for v in verts[i:]:v[:,:3]+=xyz(k)
  if (k-a)%60==0:keep('girders'+str(k),'solid')
 if verts:keep('ribs'+str(a),'solid')
for a in range(2342,2784,24):
 for j in range(4):
  p=[(x[k]-width[k]+.62+.09*j,at(k)+2.92-.35*sin((k-a)*pi/24)**2,k) for k in range(a,min(a+23,2788))]
  if j==1:p[-1]=(p[-1][0]+.46,p[-1][1]-.82,p[-1][2])
  pipe(p,.043 if j<3 else .072,ink if j else rust,101,6)
keep('trays')
for s in [-1,1]:
 for j in range(3):rod((s*.89,81.01+j*.29,2336.85),(0,81.75+j*.29,2336.85),.077,'dac289',145)
box((0,81.993,2337.12),(5.61,2.18,.34),steel,101)
keep('arrow')
# Entrance lintel and shelter at the eastern exit.
for d in [-1,1]:put('basalt2',xyz(2837,d*16,-3),(8,20,11),d*21)
put('basalt3',xyz(2843,-8,6.54),(16,6.68,15),4)
# The west edge of the descent falls away below a broken stone lip.
q=[]
for k in range(2860,3101):
 q.append([(x[k]-width[k]+.13,at(k)-.26,k),(x[k]-width[k]-6,at(k)+2+2*cos(.25*k),k),(x[k]-width[k]-12,at(k)-15,k),(-128,-10,k)])
q=np.array(q);sheet(q,'6d6872',142,False,q[:,:,[1,2]]/5)
keep('talus','wall')
# Side walls and portals meet at the threshold, with no daylight gaps along the tunnel.
for k,near,inner,outer in [(2214,1,16,112),(2823,-1,8.96,49)]:
 def portalpoint(i,j):
  u=i/35; t=j/5
  d=(2*u-1)*(width[k]+4.6+15*t)
  return (x[k]+d,at(k)+(1-t)*(inner*(1-.41*(2*u-1)**2)-2.2)+t*outer,k+near*t*4+.29*sin(i*2.18+j))
 a=np.array([[portalpoint(i,j) for i in range(36)] for j in range(6)])
 sheet(a,'676471',142,near==1,a[:,:,[0,1]]/6)
keep('portalStone','wall')
oval((2.59,.34,0),(1.75,.49,1.277),'6b6561',142,k=16)
box((2.59,.719,0),(2.61,.22,1.77),'817771',142)
keep('shelf','solid',xyz(2848))
# The valley far below. Towers and missing sections of elevated roads frame a concrete ring.
box((0,-4,3685),(2060,8,1360),'6c6966',142)
keep('basin')
for j in range(85):
 xx=rng.uniform(-645,640);k=rng.uniform(3100,4110)
 if abs(xx)<170 and k<3830:continue
 put('basalt'+str(j%5),(xx,-8,k),(rng.uniform(24,75),rng.uniform(15,81),rng.uniform(20,63)),j)
for j in range(29):
 xx=(-1 if j%2 else 1)*rng.uniform(112,507);k=rng.uniform(3120,3950);H=rng.uniform(62,213)
 for dx in [-13,13]:
  for dz in [-13,13]:rod((xx+dx,0,k+dz),(xx+dx+H*.075,H+rng.uniform(-13,12),k+dz),3.11,steel,101,7)
 for n in range(8):
  v=H*n/8;box((xx+.075*v,v,k),(33,2.2,33),rust if n%2 else steel,101)
  if n<6:rod((xx+.075*v-13,v,k-13),(xx+.075*v+13,v+H/8,k-13),1.44,rust,101)
 box((xx+H*.075,H,k-13),(2.1,4,2.1),gold,102)
 if j%3==0:
  m=-1 if xx>0 else 1
  box((xx+m*31,H*.54,k),(74,3.44,14),rust,101)
  for i in range(4):rod((xx+m*(54+3*i),H*.54,k-6),(xx+m*(70+i*3),H*.54-13,k-6),.71,rust,101)
 if j%6==0:keep('skeleton'+str(j))
if verts:keep('ruins')
for a in np.linspace(0,tau,81)[:-1]:
 b=a+tau/80
 for hgt in [6,12,18]:
  rod((99*cos(a),hgt,99*sin(a)),(99*cos(b),hgt,99*sin(b)),4.72,'b5aaa0',142,8)
 if int(a*80/tau)%4==0:box((99*cos(a),22,99*sin(a)),(2,3,2),gold,102)
rod((0,0,0),(0,58,0),[16,5],steel,101,14)
oval((0,58,0),(5.35,5.35,5.35),gold,102)
keep('ring','stone',(0,0,3640))
for i in range(34):
 a=rng.uniform(0,tau)
 put('basalt'+str(i%5),(100*cos(a),0,3640+100*sin(a)),(14,rng.uniform(6,21),13),i)
exec((Path(__file__).parent/'relics.py').read_text())
(out/'reach.bytes').write_bytes(struct.pack('<i',count)+data.getvalue())
(out/'reach.json.tmp').write_text(json.dumps(dict(items=items,instances=inst),ensure_ascii=False))
(out/'reach.json.tmp').rename(out/'reach_layout.json')
(out/'profile.bytes').write_bytes(np.column_stack((x,width,fork,h)).astype('<f4').tobytes())
print('north',count,len(inst),'instances',len(data.getvalue()),'bytes')
