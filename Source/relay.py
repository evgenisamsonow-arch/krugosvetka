"""Mesh pack VII. Same coordinates and world units as northern.py. All prop pivots are local."""
from pathlib import Path
exec((Path(__file__).parent/'northern.py').read_text().split("def field(keys):")[0])
rng.seed(78276)
inst=[]
def put(name,pos,scale=(1,1,1),yaw=0):
 inst.append(dict(name=name,p=list(map(float,pos)),s=list(map(float,scale)),yaw=float(yaw)))
def rot(start,p=(0,0,0),yaw=0,roll=0,pitch=0):
 c,s=cos(yaw),sin(yaw);u,v=cos(roll),sin(roll);f,g=cos(pitch),sin(pitch)
 A=np.array([[c,0,s],[0,1,0],[-s,0,c]])@np.array([[u,-v,0],[v,u,0],[0,0,1]])@np.array([[1,0,0],[0,f,-g],[0,g,f]])
 for part in verts[start:]:
  part[:,:3]=part[:,:3]@A.T+p;part[:,3:6]=part[:,3:6]@A.T
def slab(p,sz,c,m=101,yaw=0,roll=0,pitch=0):
 i=len(verts);box((0,0,0),sz,c,m);rot(i,p,yaw,roll,pitch)
def cap(p,r,d,c,m=101,k=18,front=False):
 a,h=np.meshgrid(np.linspace(0,tau,k+1),[0,r*.88,r,r,r*.88,0])
 q=np.array([-.5,-.5,-.37,.37,.5,.5])[:,None]*d
 arr=np.stack([h*np.sin(a),np.broadcast_to(q,h.shape),h*np.cos(a)],-1)
 if front:arr=arr[:,:,[0,2,1]]
 sheet(arr+p,c,m,front)
ash='797578';cement='89847e';rust='a15134';iron='424451';black='1b232a';dark='242e36';alloy='6e878d';ochre='eeb35c';amber='ffae3f';ice='53e2da';red='ff2f21'
# End of previous chapter is unchanged down to the last vertex on the seam.
pre=np.fromfile(out/'profile.bytes','<f4').reshape(-1,44);end=5240
def field(k,pairs):
 return PchipInterpolator([(3100)]+[a for a,b in pairs],[pre[-1,k]]+[b for a,b in pairs])(np.arange(end+1).clip(3100,end))
x=field(0,[(3160,39),(3250,102),(3375,-9),(3475,-101),(3555,-64),(3650,35),(3720,16),(3850,-67),(3930,-16),(4010,49),(4070,0),(4100,0),(4140,0),(4230,-44),(4345,-71),(4460,24),(4560,53),(4650,-34),(4770,-68),(4890,10),(4950,0),(end,0)])
w=field(1,[(3150,15),(3240,23),(3330,17),(3450,70),(3510,54),(3670,10),(3740,16),(3840,24),(3950,26),(4030,14),(4090,5),(4110,5),(4145,45),(4260,127),(4420,145),(4560,144),(4720,160),(4890,124),(5060,150),(end,162)])
y=field(23,[(3170,68),(3300,63),(3480,47),(3610,43),(3760,29),(3830,20),(3960,12),(4070,4),(end,4)])
fork=np.zeros(end+1)
for a,b,k in [(3340,3640,42),(4160,4480,87),(4520,4900,-87)]:
 fork[a:b]=k*np.sin(np.arange(b-a)*pi/(b-a))**2
cols=np.linspace(-1,1,41)
h=np.zeros((end+1,41))
for j in range(3100,end+1):
 u=w[j]*cols
 r=np.clip((np.minimum(abs(u),abs(u-fork[j]))-5)*.12,0,3)
 h[j]=y[j]+r*(.57+.38*np.cos(.21*u+.072*j)+.17*np.cos(j*.17-u*.16))*np.clip((j-3100)/45,0,1)*np.clip((4960-j)/90,0,1)
h[3100]=pre[-1,3:]
(out/'relay_profile.bytes').write_bytes(np.column_stack([x,w,fork,h])[3101:].astype('<f4').tobytes())
def at(z,d=0):return float(np.interp(d/w[z],cols,h[z]))
def xyz(z,d=0,l=0):return (x[z]+d,at(z,d)+l,z)
def ground(a,b,base,mat):
 z=np.arange(a,b+1)[:,None]
 land=np.stack([x[z]+w[z]*cols,h[a:b+1],np.broadcast_to(z,h[a:b+1].shape)],-1)
 sheet(land,base,mat,True,land[:,:,[0,2]]/6.5)
def trail(a,b,second=False):
 path=[]
 for k in range(a,b+1):
  path.append([xyz(k,(fork[k] if second else 0)+j*(1+.09*cos(.77*k+j)),.037) for j in np.linspace(-1.74 if second else -2.37,1.74 if second else 2.37,6)])
 p=np.array(path);sheet(p,'948881' if a<4090 else '8a8883',142 if a<4090 else 147,True,p[:,:,[0,2]]/3.67)
cuts=sorted(set(list(range(3100,end,64))+[3340,3640,4090,4160,4480,4520,4900,4950,4970,5096,5107,end]))
for a,b in zip(cuts,cuts[1:]):
 if a==5096:
  for ends in [(-168,-1.91),(1.91,168)]:
   t=np.array([[(q,4,z) for q in np.linspace(*ends,19)] for z in (5096,5107)])
   sheet(t,cement,147,True,t[:,:,[0,2]]/5)
 else:ground(a,b,'746e6b' if a<4090 else cement,142 if a<4090 else 147)
 keep('terrace'+str(a),'ground')
 if a<4970:
  trail(a,b)
  if (a>=3340 and b<=3640) or (a>=4160 and b<=4480) or (a>=4520 and b<=4900):trail(a,b,True)
  keep('lane'+str(a),'path')
 for side in (-1,1):
  edge=[]
  for k in range(a,b+1):
   high=18+6*sin(k*.058)+9*sin(k*.031)+rng.random()*3
   if side>0 and k<3960:high=-min(78,y[k]+3)
   if abs(k-4104)<45:high=9.7+2*sin(.522*k)
   if k>4120:high=13+5*cos(k*.067)+3*sin(k*.321)
   edge.append([(x[k]+side*(w[k]-.012+u*(7+.8*sin(k*1.38+u*6))),at(k,side*w[k])-.24+high*u,k) for u in np.linspace(0,1,5)])
  t=np.array(edge);sheet(t,'5c5a63',142,(side==1)^(high<0),t[:,:,[2,1]]/5)
 keep('bluff'+str(a),'wall')
# Valley floor, distant rim of the caldera. Sectional slab joints blend into the ring's apron.
for flank in (-1,1):
 t=np.array([[((670+48*sin(.035*k+u))*flank*u,(-4+(.6+.4*sin(k*.021))*120*u**7),k) for u in np.linspace(0,1,29)] for k in range(3100,5750,13)])
 sheet(t,'656064',142,flank==1,t[:,:,[0,2]]/25)
keep('farbed')
for k in range(34):
 d=(k-16)*39
 put('basalt'+str(k%5),(d,-20,5446+rng.randrange(-50,56)),(46,rng.uniform(90,290),75),k*9)
# Heavy frames built from beams with broken walkways suspended between the columns.
for j in range(3):
 H=[62,94,128][j]
 for i in range(4):
  dx,dz=(-7 if i<2 else 7),(-7 if i%2==0 else 7)
  slab((dx,.5*H-3,dz),(1.27,H+8,1.25),iron,101,0,.008*j)
  box((dx,-.1,dz),(3.6,5,3.6),ash,147)
  for n in range(3):rod((dx+n*.28,H-4,dz),(dx+n*.29+.56,H+rng.uniform(.3,5),dz-.31),.087,rust,101,6)
 for i in range(H//12):
  v=12*i+4
  for sign in [-1,1]:
   box((0,v,7*sign),(16,.57,.75),rust,101)
   box((7*sign,v,0),(.75,.57,16),iron,101)
   d=6.9*(-1)**i
   if i>0:
    rod((d,v,7*sign),(-d,v-12,7*sign),.31,iron if i%3 else rust,101,5)
    rod((7*sign,v,d),(7*sign,v-12,-d),.34,rust,101,5)
  if i%2==0:box((0,v,0),(16,.65,15.9),ash,147)
 for m in range(9):
  box((7+3*m,27.54,-2),(2.98,.36,4.6),rust,101)
  for sign in [-1,1]:
   zz=-2+sign*2.17
   box((7+3*m,26,zz),(3,.28,.31),iron,101)
   rod((5.5+3*m,27.45,zz),(8.5+3*m,26,zz),.12,rust,101,5)
   rod((5.5+3*m,27.5,zz),(5.5+3*m,28.6,zz),.09,iron,101,6)
   rod((5.5+3*m,28.6,zz),(8.5+3*m,28.7,zz),.085,iron,101,6)
 for k in range(4):
  pipe([(32,27,-k),(36-k,25,-k),(38-2*k,20-k*2,-k),(36-k,15-k*2,-k-.49)],.083,black,100,6)
 box((0,H,0),(1.4,1.06,1.4),amber,102)
 keep('gantry'+str(j),'template')
for j in range(64):
 side=(-1)**j
 k=rng.randrange(3170,5400)
 d=side*(rng.uniform(244,490)+abs(x[min(end,k)]))
 put('gantry'+str(j%3),(d,0,k),(1.33,1.27,1.32),0 if side<0 else 180)
for j in range(17):
 k=4158+46*j
 d=(-1)**j*(.77*w[k])
 if abs(d-fork[k])<25:d=-d
 put('gantry'+str(j%3),xyz(k,d,-.72),(1,1,1),0 if d<0 else 180)
for k in (4280,4350,4645,4745):
 put('gantry1',xyz(k,fork[k]*.5,-1),(1,.83,1),3 if fork[k]>0 else 177)
for k in (3266,3412,3596,3769,3861,3962):
 put('gantry0',xyz(k,-w[k]-17,-4),(1,.75,1),13)
# Concrete slab fragments, bowed trusses and live grass growing along slab fractures.
for n in range(8):
 zz=(n-3.5)*1.96
 slab((0,0,zz),(5.2,.109,1.944),['716f6c','797775','88827c'][n%3],147)
 if n%3:box((-2,.065,zz),(.072,.014,1.596),'d9b472')
for i in range(14):box((1.71,.064,i-7),(.088,.01,.57),'d2b671')
keep('brokenRoad','template')
for i in range(8):
 for z0 in (-.47,.47):
  box((i*2,1,z0),(2,.21,.13),rust,101)
  box((i*2,2.92,z0),(2,.21,.13),rust,101)
  slab((i*2,1.96,z0),(.19,2.74,.12),iron,101,0,.79*(-1)**i)
keep('span','template')
def offroad(k,d,limit=7):return min(abs(d),abs(d-fork[k]))>limit
for k in range(3114,4960,5):
 for side in [-1,1]:
  d=side*rng.uniform(4,7)
  if not offroad(k,d,3.27):continue
  if k<4110:
   sz=rng.uniform(.29,1.23)
   put('basalt'+str(k%5),xyz(k,d),(.84*sz,.64*sz,.74*sz),rng.randrange(360))
  if k>3380 and k%3==0:put('tuft1',xyz(k,d),(.67,.76,.49),k)
for k in range(4174,4940,21):
 a=math.degrees(math.atan2(x[k+5]-x[k-5],10))
 put('brokenRoad',xyz(k,0,.024),(1,.98,1),a)
 if abs(fork[k])>16:put('tuft1',xyz(k,fork[k]+4),(.52,.76,.77),k)
 d=rng.uniform(16,w[k]-4)*(-1 if k%2 else 1)
 if offroad(k,d,21):put('span',xyz(k,d,-1.07),(1,.85,1),k)
for k in range(3160,4950,26):
 for side in (-1,1):
  d=side*rng.uniform(8,max(8,w[k]-3))
  if offroad(k,d,7) and abs(k-4104)>40:put('basalt'+str(k%5),xyz(k,d,-.57),(2,rng.uniform(1,6),2),k)
# Hanging service cables and damaged cross bracing over each of the three forks.
for k in [3420,3685,3827,4208,4370,4580,4795,4895]:
 d1=min(fork[k],0)-10;d2=max(fork[k],0)+10
 for d in [d1,d2]:
  box(xyz(k,d,7),(1.25,16,1.5),iron,101)
  box(xyz(k,d,1),(2.87,3.5,2.9),cement,147)
  for q in (4,6,8,10,12):box(xyz(k,d,q),(1.68,.22,1.81),rust,101)
 for i in range(3):
  pipe([xyz(k,d,13.8-5*sin((d-d1)*pi/(d2-d1))**2+i*.57) for d in np.linspace(d1,d2,29)],.13 if i else .24,black,100,9)
 put('span',xyz(k,d1,12),((d2-d1)/16,1,1),0)
keep('wireframes','solid')
exec((Path(__file__).parent/'relay_station.py').read_text())
(out/'relay.bytes').write_bytes(struct.pack('<i',count)+data.getvalue())
(out/'relay_layout.json').write_text(json.dumps(dict(items=items,instances=inst),ensure_ascii=False))
print('Relay',count,'meshes',len(inst),'instances',len(data.getvalue()),'bytes')
