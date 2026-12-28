"""Asset modelling and ecology. Run after epoch_animals.py, or regenerate from the checked-in ages.bytes."""
from road_data import *
import random
from math import cos,sin,tau,pi
r=random.Random(651246)
R=r.uniform
models=[]
v=[];f=[];co=[]
def tint(c,k=1):
 return np.array(list(bytes.fromhex(c)))*k/255
def tube(path,rad,c,n=6,jitter=0):
 pts=np.array(path,float)
 prev=None
 for j,p in enumerate(pts):
  d=pts[min(len(pts)-1,j+1)]-pts[max(0,j-1)];d=d/np.linalg.norm(d)
  ax=np.cross(d,([1,0,0] if abs(d[0])<.95 else [0,0,1]) if prev is None else prev)
  ax/=np.linalg.norm(ax);ay=np.cross(d,ax);prev=ay
  start=len(v)
  for i in range(n):
   a=tau*i/n
   q=p+(ax*cos(a)+ay*sin(a))*rad[j]*R(1-jitter,1+jitter)
   v.append(q);co.append(tint(c[j] if isinstance(c,list) else c,R(.76,1.17)))
   if j:
    a=start+i;b=start+(i+1)%n
    f.extend([(a-n,b-n,b),(a-n,b,a)])
  if j==0 or j==len(pts)-1:
   for l in range(1,n-1):f.append((start,start+l,start+l+1) if j else (start,start+l+1,start+l))
def post(a,b,d,c,n=7):tube([a,b],[d,d*.92],c,n)
def box(p,size,c,yaw=0,roll=0):
 u=np.array([[cos(yaw),0,sin(yaw)],[0,1,0],[-sin(yaw),0,cos(yaw)]])@np.array([[cos(roll),-sin(roll),0],[sin(roll),cos(roll),0],[0,0,1]])
 a=np.array([[-1,-1,-1],[1,-1,-1],[1,1,-1],[-1,1,-1],[-1,-1,1],[1,-1,1],[1,1,1],[-1,1,1]])*size*.5@u.T+p
 for face in [(0,3,2,1),(4,5,6,7),(0,1,5,4),(2,3,7,6),(4,7,3,0),(1,2,6,5)]:
  k=len(v);v.extend(a[list(face)]);co.extend([tint(c,R(.83,1.11))]*4)
  f.extend([(k,k+1,k+2),(k,k+2,k+3)])
def keep(name):
 models.append((name,np.array(v),np.array(f),np.array(co)))
 v.clear();f.clear();co.clear()
for j in range(11):
 h=R(7.5,15.1) if j<9 else R(2.1,4.1);rad=R(.17,.36)
 def p(t):return np.array([.41*sin(t*4+j)*t,h*t,.52*cos(3*t+j)*t])
 bark=r.choice(['332b2a','322c30','332c2d','494342','252125'])
 tube([p(x) for x in (-.05,.04,.31,.61,.83,1)],[rad*2,rad*1.11,rad,.71*rad,.39*rad,.09],[bark,bark,bark,'423b39','6c5b4f','847266'],8,.19)
 for k in range(6):
  a=j+k*1.04
  tube([p(.09),(.38*cos(a),.14,.38*sin(a)),(.98*cos(a),-.16,.98*sin(a))],[rad*.57,.16,.04],bark,4)
 for k in range(r.randint(8,14) if j<9 else 3):
  u=R(.23,.92);a=k*2.4+j;b=np.array([cos(a),R(.22,.92),sin(a)])*R(.6,2.37)*(1.38-u)
  w=p(u)
  q=w+b+[0,R(-.11,.43),0]
  tube([w,w+b*.36+[0,.22,0],q,q+.38*b+[0,R(.15,.71),0]],[.124,.078,.043,.014],bark,4)
  if k%3: tube([w+.5*b,q+[sin(a)*.6,.79,-cos(a)*.66]],[.05,.009],'615349',4)
 keep('Cinder'+str(j))
for j in range(4):
 h=R(7,12)
 post((0,-.24,0),(0,h,0),.23,'4e392b')
 for i in range(6):
  t=i/6;y=h*(.2+t*.76);rad=(1-t)*2.15+.45
  tube([(0,y-.06,0),(0,y+.41,0),(0,y+2.51,0)],[rad*.79,rad,.01],['223932','365344','53715a'],11,.29)
 keep('Fir'+str(j))
for j in range(6):
 n=25;seed=[R(.44,1.05) for i in range(n)]
 for t in range(11):
  u=t/10
  for i in range(n):
   a=tau*i/n
   k=(1-u**1.41)*seed[i]*R(.8,1.18)
   v.append([k*cos(a)+.26*u,u+R(-.079,.079)-.14,k*sin(a)+.12*u])
   co.append(tint('625f65' if u<.54 else '827b78' if u<R(.74,.99) else 'b9b8b4',R(.62,1.11)))
   if t:
    a=t*n+i;b=t*n+(i+1)%n
    f.extend([(a-n,a,b),(b,b-n,a-n)])
 keep('Peak'+str(j))
for j in range(3):
 wood='583827';wall=['dfc39a','9c7753','8c7770'][j]
 box((0,2,0),(7,4,6),wall)
 for sign in (-1,1):
  box((sign*1.83,5,0),(4.48,.28,7.11),['883b2c','78523a','384053'][j],roll=-sign*.52)
  for d in [-3,3]:
   box((0,4.92,d),(4.03,1.86,.16),wall)
   for x in (-3.5,-1.2,1.2,3.5):box((x,2,d),(.23,4.2,.27),wood)
   for y in (.26,2.91,3.96):box((0,y,d),(7.28,.2,.3),wood)
   box((0,1.23,d*1.034),(1.54,2.46,.18),wood)
   box((sign*2.21,1.88,d*1.044),(1.38,1.38,.21),'efb666')
   for h in [0,.65,-.65]:box((sign*2.21+h,1.88,d*1.09),(.094,1.48,.09),wood)
   box((sign*2.21,1.9,d*1.09),(1.48,.11,.1),wood)
 box((2.57,5.4,.73),(.87,2.94,.9),'694c40')
 keep('Lodge'+str(j))
for j in range(3):
 for i in range(4):
  x=(i%2-.5)*6;z=(i//2-.5)*7
  h=R(10,34);box((x,h/2,z),(.68,h,.74),'5b4e49')
  for b in range(4):
   post((x+.1*b,h,z),(x+.14*b,h+R(.37,2),z-.1*b),.046,'542c23')
  for k in range(1,6):
   if k*4>h:break
   box((x*.54,k*4,z*.54),(3.71,.31,4.09),'847d78',roll=R(-.13,.13))
   if r.random()<.69:box((x,k*4-1.86,z*.53),(.48,3.8,3.49),'6f6965')
 box((0,.36,0),(7,.96,8),'4b4443')
 for i in range(14):box((R(-4,4),R(.23,1),R(-4,4)),(R(.45,2.2),R(.4,1.42),1.03),'6c6460',R(-3,3),R(-2,2))
 keep('Shell'+str(j))
tube([(0,0,0),(0,1,0),(0,4.11,0)],[3.13,2.68,.45],['553426','a2744d','8a623b'],16,.06)
for k in range(9):
 a=tau*k/9;post((3.33*cos(a),0,3.33*sin(a)),(-.37*cos(a),5.37,-.37*sin(a)),.093,'4d3826')
box((0,.81,2.81),(1.28,1.69,.38),'312522')
keep('Tent')
for j in range(2):
 for a in range(52):
  rad=R(.04,4);q=tau*a/52;h=R(.4,1.5)
  w=(rad*cos(q),0,rad*sin(q));post(w,np.array(w)+[.17,h,0],.043,'afa55b' if j else '597845',4)
  tube([np.array(w)+[.17,h,0],np.array(w)+[.21,h+.28,0]],[.11,.031],'e0b461' if j else '96ac58',4)
 keep('Crop'+str(j))
with open(out/'grove.bytes','wb') as b:
 b.write(struct.pack('<ii',101,len(models)))
 for name,pts,tri,c in models:
  b.write(struct.pack('<i',len(name))+name.encode()+struct.pack('<iii',len(pts),tri.size,0))
  b.write(np.rint(np.clip(c,0,1)**2*255).astype('u1').tobytes());b.write(tri.astype('<u2').tobytes());b.write(pts.astype('<f4').tobytes())
# Scatter around both roads. Keep the exposed cable, the scan site and all junctions open.
stands=[];cells=set()
for _ in range(11200):
 s=r.randrange(4090,4972);x,w,fork=P[s,:3];dx=R(-w+1,w-1)
 if min(abs(dx),abs(dx-fork))<5.1 or s<4136 or abs(dx)>w-3:continue
 if abs(s-4320)<11 or abs(s-4710)<11:continue
 if min(abs(dx),abs(dx-fork))<11 and r.random()<.56:continue
 if sin(s*.041)+cos(dx*.094)>.99 and r.random()<.76:continue
 X=round(float(x+dx),2);key=(int(X//4),int(s//4))
 if key in cells:continue
 cells.add(key);stands.append(dict(x=X,s=s,kind=r.randrange(11),yaw=r.randrange(360),k=round(R(.65,1.33),2)))
(out/'grove_map.json').write_text(json.dumps(dict(trees=stands),separators=(',',':')))
print(len(models),'templates;',len(stands),'trees')
