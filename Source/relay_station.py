# This file is evaluated by relay.py in its mesh-building context.
B=(0,4,4104);C=(0,4,5080)
def arch(r,start=0,end=tau,n=84,dy=0):
 return [(r*sin(a),dy,r*cos(a)) for a in np.linspace(start,end,n+1)]
def tor(r,h,b,c,m=101,k=72):
 pipe(arch(r,n=k,dy=h),b,c,m,8)
def ringpiece(r,h,a,s,c,m=101):
 slab((r*sin(a),h,r*cos(a)),s,c,m,a)
def casing(p,size,cut,c,m=101):
 sx,sy,sz=[v*.5 for v in size]
 shape=[(-sx+cut,-sy),(sx-cut,-sy),(sx,-sy+cut),(sx,sy-cut),(sx-cut,sy),(-sx+cut,sy),(-sx,sy-cut),(-sx,-sy+cut),(-sx+cut,-sy)]
 sheet(np.array([[(a*r,b*r,z0) for a,b in shape] for z0,r in [(-sz,.001),(-sz,.91),(-sz+cut,1),(sz-cut,1),(sz,.91),(sz,.001)]])+p,c,m,True)
# Collapsed girder; droid carried on a bent, cable-wrapped mast. Centre of the optic is its own pivot.
slab((.11,.48,0),(11.2,.92,.96),cement,147,0,-.035)
for x0 in [-4.32,-1.93,1.4,3.58]:
 box((x0,.49,0),(.15,1.04,1.13),rust,101)
 for y0 in [.3,.67]:cap((x0,y0,-.58),.054,.076,black,101,7,True)
for j in range(5):
 pipe([(u,.53+.579*sin(2.71*u+j*.47),.62*cos(2.71*u+j*.47)) for u in np.linspace(-4.5,4.8,103)],.073 if j!=1 else .116,black if j<4 else rust)
pipe([(2,-.6,.41),(2.13,1,.39),(2.5,3.64,.33),(1.46,4.62,.13),(.03,4.42,0),(.05,3.45,0)],.176,iron,101,12)
for i in range(4):
 pipe([(5,.16,.34+i*.27),(2.19,.94,.45),(2.18+.08*i,3.26,.29),(1.44,4.41,.1*i),(.16,4.21,.056*i),(-.43+.27*i,2.84,-.15)],.054,black)
keep('barrier','solid',B)
put('basalt1',(-4.16,3.8,4099.26),(2.08,4,2.3),82)
casing((0,.03,0),(1.49,.71,1.07),.174,'626c70')
casing((0,.26,-.184),(1.66,.289,1.165),.101,'38434a')
for d in [-1,1]:
 rod((d*.55,.097,.05),(d*1.36,.24,.12),.104,rust,101)
 cap((d*1.38,.24,.12),.186,.29,iron)
 for k in range(3):
  a=tau*k/3+.6
  i=len(verts)
  if d==1 and k==0:
   slab((.26,.39,0),(.49,.055,.14),black,101,.03)
   slab((.59,.22,0),(.51,.061,.13),alloy,101,.03,-.89)
  else:slab((.431,.39,0),(.804,.04,.132),black,101,.02,.085)
  rot(i,(d*1.38,0,.12),a)
 for j in range(4):slab((d*.61,.001,-.556),(.024,.185,.022),black,101,0,.36*j)
 slab((d*.71,.11,-.496),(.14,.052,.19),ochre,101)
for q in range(31):
 slab((rng.uniform(-.56,.56),rng.uniform(.17,.35),-.769),(.098,.006,.011),'968774',101,0,rng.uniform(-.86,-.4))
keep('sentinel','actor',(0,6.86,4103.84))
casing((0,0,0),(.96,.289,.211),.078,black)
cap((0,0,-.116),.156,.114,alloy,101,20,True)
cap((0,0,-.182),.118,.034,'110e14',100,20,True)
box((0,0,-.209),(.166,.038,.011),'72232a',100)
keep('optic','actor',(0,6.85,4103.14))
# Spalled concrete ring, damaged top course, timber-form marks, patch panels, bolted cleats.
for i in range(110):
 a=tau*i/110
 if abs(i-55)<2:continue
 for j in range(3):
  damaged=(i*47+3)%17<5
  ht=(1.7+rng.random()*2.4 if damaged else 4.12+rng.uniform(-.09,.21)) if j==2 else 4.19
  ringpiece(99,4.16*j+ht/2-.15,a,(5.65,ht,3.32),[cement,'837e79','8a827b'][i%3],147)
  if j==2 and damaged:
   for k in [-1,1]:
    ringpiece(99,8+ht,a+k*.013,(.123,2+k*.47,.113),iron)
 if (i*17)%11<4:
  for k in range(12):
   ringpiece(100.745,4.61,a+.004*(k-5.5),(.414,7.57,.125 if k%2 else .264),rust if k%3 else '8a4933')
  for v0 in [1.34,4,7.8]:ringpiece(101,v0,a,(4.92,.194,.144),iron)
 if i%3==0:
  ringpiece(99,12.52,a,(.3,1.97,.33),black)
  ringpiece(99,13.6,a,(.44,.51,.44),amber,102)
 if i%10==0:keep('rampart'+str(i),'solid',C)
if verts:keep('rampartEnd','solid',C)
for side in [-1,1]:
 for j in range(13):
  put('basalt'+str(j%5),(side*rng.uniform(12,64),3.4,4986+rng.uniform(-15,10)),(rng.uniform(1.5,4),rng.uniform(1,5),rng.uniform(2,5)),j*34)
 slab((side*9.39,3.36,-99.12),(1.44,7.33,6.73),iron)
 for j in range(6):slab((side*9.39,.8+j,-102.5),(1.32,.284,.1),ochre,101,0,side*.37)
box((0,8.76,-99.45),(20.64,3.63,4.51),cement,147)
box((0,6.99,-101.31),(14.21,.14,.13),amber,102)
keep('gateway','solid',C)
# The roof and the empty hall share the same space. The access gap between the two leaves is 1.26 m.
for i in range(120):
 a=tau*i/120
 if abs(i-60)<4:continue
 ringpiece(22,2.44,a,(1.174,5.08,.84),dark if i%4 else iron,148)
 if i%3==0:
  ringpiece(21.36,2.43,a,(.263,5.12,.45),alloy)
  ringpiece(22.68,2.88,a,(.64,5.79,.579),rust)
for d in [-1,1]:
 box((d*2.356,1.73,-21.955),(3.45,3.54,1.17),iron,148)
 box((d*.721,1.76,-22.58),(.11,3.53,.097),ochre,102)
 for j in range(6):box((d*2.42,.35+.5*j,-22.56),(2.91,.13,.106),black)
 box((d*4.1,2.38,-22.3),(.79,4.85,1.42),dark,148)
box((0,4.18,-21.87),(8.75,1.47,1.42),dark,148)
box((0,3.67,-22.65),(2.71,.09,.11),amber,102)
keep('hull','solid',C)
roof=[(4.75,22.78),(5.34,22.61),(6.52,20.52),(8.73,16),(10.08,11),(10.62,5.77),(10.86,.026)]
lathe([(a,r,r) for a,r in roof],'303843',148,120)
for k in range(36):
 a=tau*k/36
 pipe([((r+.072)*sin(a),q+.08,(r+.072)*cos(a)) for q,r in roof[:-1]],.104,alloy if k%3 else dark,101,7)
 pipe([((r-.11)*sin(a),q-.17,(r-.11)*cos(a)) for q,r in roof[:-1]],.134,rust if k%4==0 else iron,101,6)
for a,r in [roof[0],roof[3],roof[5]]:
 tor(r,a,.21,iron);tor(r-.27,a-.28,.073,amber,102)
cap((0,10.73,0),3.9,1.2,iron)
for i in range(3):tor(3-i*.73,11.37+i*.24,.19,ochre,102)
keep('canopy','solid',C)
for i in range(12):
 if i==6:continue
 a=tau*i/12
 for j in range(4):
  path=[]
  for q in np.linspace(0,1,41):
   r=22+76*q
   theta=a+.062*sin(q*9)+.0033*j
   path.append((r*sin(theta),.14+(1-q)**48*2,r*cos(theta)))
  pipe(path,.149 if j else .219,black if j!=2 else '6e4c3d',101,7)
keep('feedLines','stone',C)
# Curved bank of terminals. Half the screens are cold. The glass has branching fractures.
for i in range(40):
 if i%20 in (0,1,19):continue
 a=tau*i/40
 start=len(verts)
 casing((0,1.39,0),(2.49,2.91,1.11),.16,'384048',148)
 box((0,1.91,-.568),(2.06,1.34,.084),black)
 box((0,1.91,-.618),(1.89,1.18,.013),'0e181b' if i%2 else '295155',100 if i%2 else 102)
 if i%2==0:
  for j in range(7):box((-.36+rng.random()*.2,1.61+.118*j,-.63),(rng.uniform(.17,.95),.029,.012),alloy,145)
 for j in range(3):
  dx=rng.uniform(-.86,.86)
  pipe([(dx,2.48,-.641),(dx*.55,2.11,-.64),(.14,2,-.64),(dx*.3,1.78,-.64),(-dx,1.4,-.64)],.011,black,100,5)
 box((0,1.1,-.73),(2.15,.184,.79),iron)
 for j in range(6):
  box((-.79+.309*j,1.207,-.916),(.186,.05,.141),amber if j==0 else black,102 if j==0 else 101)
 for j in range(4):box((0,.32+j*.13,-.56),(1.66,.074,.078),black)
 rot(start,(19.68*sin(a),0,19.68*cos(a)),a)
 if i%10==8:keep('rack'+str(i),'solid',C)
if verts:keep('rackLast','solid',C)
for r in [5.21,5.54,12.4,15.83,16.07]:
 tor(r,.008,.027,iron,101,128)
for j in range(12):
 a=tau*(j+.5)/12
 for i in range(3):
  d=(i-1)*.11
  pipe([((1.15+t*17)*sin(a)+d+.64*sin(t*7.4)*sin(a),.042,(1.15+t*17)*cos(a)+d+.64*sin(t*5.9)) for t in np.linspace(0,1,33)],.058,black if i else rust,101,6)
 for k in range(3):ringpiece(15.4,.012,a+.013*k,(.081,.013,.47),ochre,102)
keep('conduit','stone',C)
# Raised console, angled live pane, controls and projector.
for j in [-1,1]:
 box((1.04*j,.474,0),(.33,1.01,1.27),dark,148)
 for k in range(6):box((j*1.04,.23+k*.12,-.637),(.219,.048,.022),rust,101)
casing((0,.61,0),(2.02,1.23,1.54),.15,iron,148)
slab((0,1.14,-.27),(2.96,.241,1.85),black,148,pitch=-.265)
slab((0,1.275,-.303),(2.117,.034,1.28),'0a1b21',100,pitch=-.265)
for j in [-1,1]:
 for k in range(7):slab((1.23*j,1.121+k*.051,-.909+.181*k),(.16,.046,.089),amber if k in [1,6] else rust,102 if k in [1,6] else 101,pitch=-.265)
for i in range(5):cap((0,1.42+i*.046,.656),.54-i*.076,.081,amber if i in (2,4) else black,102 if i in (2,4) else 148)
keep('relayDesk','solid',C)
# A genuine hole in the floor with a descending flight of steps, blocked beyond this chapter.
for d in [-1,1]:
 box((d*2.35,1.96,17.41),(.647,4.19,1.38),iron,148)
 box((d*2.35,2.24,16.695),(.195,2.88,.063),ice,145)
 box((d*1.964,-2.62,18.54),(.14,5.24,5.058),cement,147)
 for j in range(8):
  put('basalt'+str(j%5),(d*(3.08+rng.random()*2.44),4,5096+rng.uniform(-1.67,1.76)),(.94,rng.uniform(.8,2.43),1.247),i)
box((0,4.19,17.4),(5.28,.75,1.51),dark,148)
for j in range(16):
 box((0,-.18-j*.249,16.178+j*.341),(3.83,.26,.351),iron,148)
 if j%3==0:box((0,-.067-j*.249,16.024+j*.341),(3.43,.029,.033),ice,145)
box((0,-1.67,21.55),(4.2,5.2,.3),black)
keep('shaft','solid',C)
for j in range(15):box((-1.93+.275*j,1.97,0),(.091,3.97,.119),rust,101)
for j in range(5):box((0,.08+j*.941,0),(4.04,.146,.213),dark,148)
for j in range(14):slab((-1.78+j*.274,.16,-.123),(.148,.27,.015),ochre,101,roll=.42)
keep('grille','actor',(0,4,5096.1))
