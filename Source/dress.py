from road_data import *
import random
r=random.Random(31337)
models=library()
props=[];encounters=[];occupied=[]
def add(name,x,z,yaw=0,k=1,base=0):
 t=dict(name=name,x=round(float(x),3),z=round(float(z),3),yaw=round(float(yaw),2),scale=round(k,3),baseY=base)
 w,h=bounds(t,models)
 if not clear(t['x'],t['z'],w,h):return
 for a,b,i,j in occupied[-140:]:
  if abs(a-x)<i+w+.05 and abs(b-z)<j+h+.05:return
 props.append(t);occupied.append((x,z,w,h))
def mob(name,x,z):
 encounters.append(dict(name=name,x=round(float(x),3),z=int(z)))
def group(x,z,items,spread=3,rot=0,base=0):
 for i,name in enumerate(items.split()):
  n=0 if not i else spread
  for rep in range(7 if i else 1):
   prev=len(props)
   add(name,x+r.uniform(-n,n),z+r.uniform(-n*1.29,n*1.29),rot+r.uniform(-16,16) if not i else r.uniform(-180,180),r.uniform(.86,1.09),base)
   if len(props)>prev:break
wreck=['Vehicle_Sports','Vehicle_Truck','Vehicle_Pickup_Armored','Vehicle_Pickup','Vehicle_Truck_Armored']
bits=' Wheel Wheels_Stack TrafficCone_2 CinderBlock Pallet_Broken'
junk=['Barrel Pipes Crate Pallet_Broken CinderBlock','Container_Green Pallet Barrel Barrel','TrafficBarrier_2 TrafficCone_2 TrashBag_2 PlasticBarrier','Container_Red Pipes CinderBlock Wheel','Pipes Crate CinderBlock Wheel']
farm=['Hay Hay Crate Fence Bags','Cart Bags Hay Crate','Bonfire Bench_2 Cauldron Bags','Well Bench_2 Bags','Fence Hay Hay Rock_1']
wild=['Rock_1 Rock_2 Bonfire','Rock_2 Pallet_Broken Wheel','Cart Bags Rock_1','Pipes CinderBlock Wheel']
# City streets, forest outskirts, protected plaza, two castle paths
group(-7.4,18,'Crate Bags Barrel',2)
group(8.86,9.3,'Bench_2 FireHydrant TrashBag_2',2)
group(-11.7,33,'MarketStand_1 Crate Bags',3)
group(7,36,'TrafficBarrier_2 Wheel TrafficCone_2',2)
for i,s in enumerate(range(54,298,19)):
 sign=(-1)**i
 group(sign*r.uniform(7.8,11),s,wreck[i%5]+bits if i%3!=2 else r.choice(junk),4.7,r.uniform(-66,65))
 group(-sign*r.uniform(9,21),s+4,r.choice(wild+junk),3)
 if i%3==0:group(-sign*7.8,s-2,'TrafficLight_2 FireHydrant' if i%2 else 'StreetLights Barrel',2.1)
for sign in [-1,1]:
 group(sign*35,359,'MarketStand_1 Bench_2 Crate Bags',4)
 for i,s in enumerate([379,401,421,444]):
  group(sign*39.4,s,(wreck[i]+bits) if i==2 else farm[i],4,r.uniform(-55,55))
for i,arm in enumerate(arms):
 for k in range(int(max(485,arm[0,2]))+6,int(min(600,arm[-1,2])),12):
  x=np.interp(k,arm[:,2],arm[:,0])
  group(x+(1 if x>0 else -1)*r.uniform(5,8),k,r.choice(wild),2.4)
for s in [58,126,204,279]:mob(['Rat','Zombie_Arm','Spider','Bat'][[58,126,204,279].index(s)],1.2 if s!=204 else -1.6,s)
for j in [-1,1]:
 mob('Ghost_Skull' if j<0 else 'Spider',j*32,415)
for n,x,z in [('Spider',-16,510),('Bat',12,514),('Ghost_Skull',-11,567),('Rat',17,574)]:mob(n,x,z)
# Village and farmland. No ruined cars before the player reaches the old road.
for i,s in enumerate([8,22,39,53,67,81,103,119,130]):
 group((-1)**i*(11.6+i%3*2),s+1000,farm[i%5],3.09)
mob('Rat',-1.8,1042);mob('Bat',1.5,1080)
for j,(a,b,stride) in enumerate([(77,1777,24),(1845,2160,32),(3052,3994,28),(4140,4930,23)]):
 for i,s in enumerate(range(a,b,stride)):
  x,w,f=P[s,:3]
  for q in [0,1]:
   if q and abs(f)<14:continue
   sign=r.choice([-1,1])
   wide=w>16
   cat=farm if s<593 else wild if s<833 else wild+junk
   item=r.choice(cat)
   if wide and s>833 and i%3==1:item=r.choice(wreck)+bits
   dx=sign*(r.uniform(7.9,12.3) if wide else w*.71)
   if not wide:item='Barrel CinderBlock' if s%2 else 'Rock_1 Rock_2'
   group(x+dx+q*f,3000+s,item,4.12 if wide else 1.26,r.uniform(-75,75))
   if wide and i%2==0 and not q:
    group(x-dx*1.76,s+3008,r.choice(cat),4.57)
   if w>55 and not q and not i%6:
    group(x+sign*34,3000+s+14,'WaterTower Fence Barrel' if s>810 else 'Well Cart Fence',5)
for s in [2258,2269,2382,2436,2510,2577,2644,2707,2768,2809,2880,2924,2990]:
 x,w=P[s,:2]
 group(x-w*.69,3000+s,'Barrel CinderBlock Wheel' if s%2 else 'Crate Wheel Rock_2',1.34)
for i,s in enumerate([162,350,517,702,876,1020,1175,1338,1498,1635,1783,1933,2090,2415,2656,2951,3180,3340,3510,3680,3872,4240,4407,4572,4746,4880]):
 x,w,f=P[s,:3]
 kind=r.choice(['Bat','Spider','Rat'] if s<800 else ['Ghost_Skull','Spider','Bat','Zombie_Arm'])
 mob(kind,x+(-1)**i*min(w*.21,1.42),3000+s)
 if abs(f)>37 and s in [350,1020,1498,3510,4407,4746]:mob('Spider' if i%2 else 'Ghost_Skull',x+f,s+3000)
# Service tunnel, relay perimeter, northern corridor, stations, and service shelves beneath the guideway
for j in [-1,1]:
 for i,s in enumerate([5023,5051,5083,5114,5141]):
  group(j*(54 if i%2 else 46),3000+s,r.choice(junk+[r.choice(wreck)+bits]),5)
 mob('Ghost_Skull' if j<0 else 'Zombie_Arm',j*31,8084)
for i,d in enumerate([19,41,77,97,119,132,160,180,200,227,239]):
 add('CinderBlock' if i%2 else 'Wheel',center(d+5400)+(-1)**i*1.56,8400+d,34*i,.72)
for d in (48,112,190):mob('Rat' if d!=112 else 'Spider',center(d+5400),8400+d)
for i,d in enumerate(range(6020,7053,17)):
 for j in range(1+i%3):
  x=(-1)**i*r.uniform(2.21,2.51)
  add(r.choice('Wheel Crate Barrel CinderBlock Pallet_Broken TrashBag_2 Wheels_Stack PlasticBarrier Pipes'.split()),x,3000+d+j*2.19,r.uniform(-8,8),r.uniform(.68,.94))
for i,d in enumerate([6083,6242,6370,6510,6672,6847,7007,7132]):
 mob(['Rat','Zombie_Arm','Ghost_Skull','Spider'][i%4],(-1)**i*1.21,3000+d)
for i,d in enumerate(range(7071,7170,14)):
 group(-11,3000+d,r.choice(junk),3.66)
 group(15,3004+d,r.choice(junk),3.2,0,1)
for i in range(2,59):
 if i%4==3 or i in (30,31,32):continue
 for j in [-1,1]:
  add(r.choice(['Pipes','Barrel','Wheels_Stack','PlasticBarrier','Pallet_Broken','Crate']),6.5+7.64*j,10210+i*20,0,.94,-1.425)
for d in [8463,8475,8481,8522,8535]:group(-9.6,3000+d,r.choice(junk),3,0,1)
# Keep 0–56 stable for previous saves. Slots 1, 57 and 58 also power F4.
assert len(encounters)==57
for kind,x,z in [('Rat',-1.24,123.5),('Bat',-.45,128.6),('Rat',42.46,3699.5),
                 ('Zombie_Arm',46.7,3704.1),('Bat',26.19,6678),('Rat',30.86,6682)]:
 encounters.append(dict(name=kind,x=x,z=z))
assert len(encounters)<=63
(out/'road_layout.json').write_text(json.dumps(dict(props=props,foes=encounters),ensure_ascii=False,separators=(',',':')))
print('Placements, unique props, cars, monsters:',len(props),len(set(t['name'] for t in props)),sum(t['name'].startswith('Vehicle') for t in props),len(encounters))
print(Counter(t['name'] for t in encounters))
