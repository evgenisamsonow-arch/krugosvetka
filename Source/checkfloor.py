import struct,math
f=open("Assets/Resources/world.bytes","rb")
def read():return struct.unpack("<i",f.read(4))[0]
read()
grid={}
for k in range(51):
 n=read()
 v=list(struct.iter_unpack("<3f32x",f.read(n*44)))
 for _ in range(read()):
  read();a=f.read(4*read())
  if k!=50:continue
  for i,j,l in struct.iter_unpack("<iii",a):
   A,B,C=v[i],v[j],v[l]
   if max(A[0],B[0],C[0])<-4 or min(A[0],B[0],C[0])>36:continue
   for z in range(math.floor(min(A[2],B[2],C[2])),math.ceil(max(A[2],B[2],C[2]))):grid.setdefault(z,[]).append((A,B,C))
def height(x,z):
 for (a,b,c),(d,e,f),(g,h,i) in grid.get(int(z),[]):
  det=(d-a)*(i-c)-(g-a)*(f-c)
  if abs(det)<.00001:continue
  u=((x-a)*(i-c)-(z-c)*(g-a))/det
  w=((d-a)*(z-c)-(f-c)*(x-a))/det
  if min(u,w,1-u-w)>=-.0001:return b+u*(e-b)+w*(h-b)
bad=[]
for j in range(100,4630):
 z=j/10
 if 304<=z<=336:continue
 x=max(0,min(32,(z-360)*4.5,(464-z)*1.6))+min(3.25,max(0,(6-abs(z-356))*1.3))
 if height(x,z)==None:bad.append(z)
print(len(bad),bad[:10],bad[-10:],[(z,height(0,z)) for z in [10,42,55,120,260,303,337,462]])
