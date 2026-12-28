"""Ember under glass. Creature in metres, facing -Z. Built by valley.py."""
obs='151521';stone='232131';facets=['252635','292334','1f1f31','37344a','302d3c']
edge='444153';horns='373143';violet='e247fc';core='ffdcff';dark='100e20';teeth='baa49b'
hard,hide,fire,ivory=132,133,135,136
# Uniform texel density for scales, even on very small pieces.
standard_sheet=sheet
def sheet(xyz,c,m=100,flip=False,uv=None):
 a=np.asarray(xyz)
 if uv is None and m in (132,133,136):
  h,w=a.shape[:2]
  spans=[np.median(np.sum(np.linalg.norm(np.diff(a,axis=i),axis=2),axis=i)) for i in (1,0)]
  uv=np.stack(np.meshgrid(np.linspace(0,spans[0],w),np.linspace(0,spans[1],h)),axis=-1)
 standard_sheet(a,c,m,flip,uv)
V=lambda *x:np.array(x,dtype=float)
def smooth(points,samples=4):
 p=np.array(points,float)
 m=np.gradient(p,axis=0)
 t=np.linspace(0,1,samples,endpoint=False)[:,None]
 spans=[(1-t)**2*((1+2*t)*p[i]+t*m[i])+t*t*((3-2*t)*p[i+1]-(1-t)*m[i+1]) for i in range(len(p)-1)]
 return np.concatenate(spans+[p[-1:]])
def shaft(path,width,c=stone,m=hard,k=13,depth=1,flute=0,steps=4):
 p=smooth(path,steps);ax=norm(np.gradient(p,axis=0))
 # Parallel transport keeps the ridges continuous across curved horns.
 u=[];basis=np.eye(3)[np.argmin(abs(ax[0]))]
 for d in ax:
  basis=norm(basis-d*np.dot(basis,d));u.append(basis)
 u=np.array(u);w=np.cross(ax,u)
 rad=np.broadcast_to(width,len(path));r=np.interp(np.linspace(0,len(path)-1,len(p)),np.arange(len(path)),rad)[:,None,None]
 a=np.linspace(0,tau,k+1)[None,:,None]
 r=r*(1+flute*np.cos(5*a))
 g=p[:,None,:]+r*(u[:,None,:]*np.cos(a)+depth*w[:,None,:]*np.sin(a))
 sheet(g,c,m)
def tooth(path,r,c=teeth,k=10,m=ivory):
 shaft(path,[r*(1-t)**.86+.002 for t in np.linspace(0,1,len(path))],c,m,k,1,.066,3)
def ridge(p,d,n,width,lift,c=None,m=hard):
 # An overlapping, keeled scute with a spearhead tip.
 p=np.array(p);d=np.array(d);n=norm(np.array(n,float))
 perp=norm(np.cross(n,d))
 u,v=np.meshgrid(np.linspace(-1,1,5),[0,.23,.52,.83,1])
 w=np.array([.39,.94,1,.56,.018])[:,None]
 h=np.array([-.38,.54,.98,.84,.06])[:,None]
 g=p+(v+.17*u*u*(1-v))[...,None]*d+(u*w*width)[...,None]*perp+((h-.75*abs(u)*w)*lift)[...,None]*n
 # Sheet's tangent order is lateral then longitudinal.
 sheet(g,c or rng.choice(facets),m,True)
def skull(rows,c,m=hard,k=32):
 # end-to-end loft from nose to nape
 loft=smooth(rows,3)
 a=np.linspace(0,tau,k+1)[None,:]
 sn=np.sign(np.sin(a))*abs(np.sin(a))**.79
 cs=np.sign(np.cos(a))*abs(np.cos(a))**.86
 z,h,xr,yr=[i[:,None] for i in loft.T]
 sheet(np.stack([sn*xr,h+cs*yr,z+sn*0],axis=2),c,m,True)
def wire(p,r=.017,c=violet):shaft(p,r,c,fire,6,1,0,2)
# Torso, breastbone, neck. Separate scales follow the muscles.
oval((0,2.15,.49),(1.56,1.286,2.52),obs,hard,-.07,38)
shaft([(0,2.15,.54),(0,2.27,-.42),(0,2.65,-.93),(0,2.92,-1.13),(0,3.15,-1.32)],[1.31,1.31,1.07,.865,.61],stone,hard,30)
for s in (-1,1):
 for j in range(7):
  a=.24+j*.402
  for i in range(11):
   z=-.55+i*.298+.11*(j%2)
   t=math.sqrt(max(.008,1-((z-.49)/2.52)**2))
   d=V(s*sin(a),cos(a),0)
   p=V(1.55*d[0]*t,2.15+1.29*d[1]*t-.07*(z-.49),z)
   ridge(p,(s*.08,.07*cos(a),.54),d,.31*t+.03,.14)
 # Front collar sweeps to either side of an exposed seam.
 for j in range(9):
  h=1.12+j*.255
  z=-1.91+.083*abs(4-j)-.042*max(0,j-5)
  path=[(s*.075,h+.07,z-.06),(s*.48,h+.14,z+.044),(s*.98,h+.31,z+.31),(s*1.24,h+.54,z+.71)]
  shaft(path,[.12,.213,.19,.029],facets[j%4],hard,9,.72,.056)
  if j in (2,4,6,8):
   tooth([path[2],(s*1.37,h+.5,z+.46),(s*1.72,h+.75,z+.94)],.203,edge,10,hard)

 for j in range(4):
  z=-.33-j*.27;y=2.67+j*.2
  ridge((s*(1.05-.11*j),y,z),(s*.48,.54,.33),(s*.74,.4,-.42),.37,.18)
  if j==1:tooth([(s*(1-.1*j),y,z),(s*1.18,y+.4,z+.15),(s*1.51,y+.79,z+.24)],.225,edge,12,hard)
 # Digitigrade legs with an ankle, heel, back spur and individual talons
 for hind in (False,True):
  x=1.54 if not hind else 1.38
  z=-.83 if not hind else 1.76
  f=.52 if not hind else -.63
  P=lambda u,v,w:(s*(x+u),v,z+w)
  path=[P(-.62,2.41,0),P(-.14,2.03,.03),P(.15,1.42,f),P(.24,.82,f*.69+.13),P(.12,.45,-.37),P(.06,.24,-.71)]
  shaft(path,[.67,.671,.49,.384,.292,.255],stone,hard,19,1.07,.035)
  oval(P(-.24,2.03,-.081),(.72,.87,.74),obs,hard,.1,22)
  for j in range(4):
   a=.26+.28*j
   ridge(P(.09,2.37-.18*j,-.59),(.46*s,.085,.84),(s*.62,.16,-.49),.3,.24)
   ridge(P(.17,.66+.16*j,-.68+.15*j),(s*.34,.08,.44),(s*.39,.3,-.8),.214,.11)
  tooth([P(.17,1.24,f+.25),P(.44,1.43,f+.65),P(.49,1.72,f+.92)],.18,edge)
  oval(P(.04,.281,-.78),(.52,.262,.654),stone,hard,0,20)
  for k in range(4):
   dx=(k-1.5)*.246
   end=-1.45+.103*abs(k-1.5)
   shaft([P(dx*.72,.257,-.86),P(dx,.299,-1.072),P(dx*1.2,.176,end)],[.169,.19,.128],obs,hard,10)
   tooth([P(dx*1.12,.194,end+.179),P(dx*1.28,.195,end-.054),P(dx*1.36,.112,end-.247),P(dx*1.44,.014,end-.36)],.135)
   ridge(P(dx,.33,-1.27),(s*dx*.19,.12,.34),(0,1,0),.145,.049)
for j in range(14):
 z=-.95+j*.263
 h=3.3+.5*max(0,1-(z+.95)*.76)-.28*max(0,z-1.49)**2
 tooth([(0,h-.22,z),(0,h+.21,z+.08),(0,h+.46+.17*cos(j*.8),z+.33),(0,h+.32+.09*cos(j*.8),z+.73)],.248,edge,12,hard)
keep('bodyD',(0,0,0),'drake')
# Mobile neck. The paired inlaid tracks lie on its skin so they move with it.
joint=V(0,2.91,-.94)
neck=V(0,4.04,-3.13)-joint
up=norm(V(0,-neck[2],neck[1]))
def surface(t,a,extra=0):
 rad=1.014-.427*t+.036*cos(t*7)+.008*cos(t*126)+extra
 return t*neck+rad*(V(1,0,0)*sin(a)+up*cos(a))
sheet([[surface(t,a) for a in np.linspace(0,tau,41)] for t in np.linspace(-.08,1.084,66)],stone,hard,True)
for j in range(7):
 u=j/7
 p=surface(u,.0,-.09)
 tooth([p,p+V(0,.225,.185),p+V(0,.36-.014*j,.49)],.162,edge,10,hard)
for s in (-1,1):
 for j in range(9):
  u=j*.092
  for a in [.45,2.21,2.61,3.02]:
   p=surface(u,a*s)
   ridge(p+neck*.13,-neck*.178,norm(p-u*neck),.221-.077*u,.065)
 def inlay(seq,width=.018,c=violet):
  q=[]
  for (x,y),(u,v) in zip(seq,seq[1:]):
   for t in np.linspace(0,1,10,endpoint=False):
    q.append(surface(x+(u-x)*t,(y+(v-y)*t)*s,.018))
  q.append(surface(u,v*s,.018))
  shaft(q,width,c,fire,7,1,0,1)
 # A broken diamond and a pair of branching paths.
 inlay([(.08,.78),(.26,.78),(.355,1.137),(.60,1.137),(.742,1.55),(.89,1.55)])
 inlay([(.16,1.79),(.33,1.79),(.427,1.441),(.563,1.441),(.743,1.957),(.866,1.957)],.013)
 inlay([(.303,1.014),(.224,1.331),(.331,1.588),(.415,1.263),(.303,1.014)],.022)
 inlay([(.649,1.173),(.753,.804),(.943,.804)],.012,'ff8be7')
keep('neck',tuple(joint),'drake')
# A segmented, hooked tail with dorsal barbs and a split blade.
tail=[(0,0,0),(.21,-.36,.99),(.84,-.93,2.03),(2.08,-1.36,3.04),(3.59,-1.52,3.29),(5.03,-1.54,2.75),(5.98,-1.31,1.47),(6.11,-.96,.16),(5.69,-.54,-1.24)]
shaft(tail,[1.09,.88,.63,.452,.36,.24,.19,.14,.067],stone,hard,19,.96,.048)
p=smooth(tail,5)
for j in range(1,len(p)-2):
 r=1.04*(1-j/44)**2+.11
 center=p[j]+V(0,r*.8,0)
 tangent=norm(p[j+1]-p[j-1])
 if j%2:tooth([center-V(0,.1,0),center+tangent*.12+V(0,.39*r,0),center+tangent*.46+V(0,.63*r+.062,0)],.163*r+.042,edge,8,hard)
 for s in (-1,1):
  n=norm(np.cross(tangent,[0,1,0]))*s
  ridge(p[j]+n*r*.87+V(0,.31*r,0),tangent*.51,n,.56*r,.19*r)
for s in (-1,1):
 tooth([tail[-2],(6.04+s*.32,-.624,-.57),(5.98+s*.44,-.31,-1.11),(5.63+s*.2,.1,-1.86)],.179,edge,12,hard)
tooth([(6.08,-.838,.28),(6,-.59,-.54),(5.64,-.298,-1.48)],.14,horns)
keep('tail',(0,1.97,1.62),'drake')
# Sail fingers. The transverse scallops have a shared curve on the spars;
# a web of mineral veins fans out from the carpal joint.
for s in (-1,1):
 W=lambda x,y,z:V(x*s,y,z)
 w=W(3.34,2.69,.08)
 fore=W(1.72,.85,.54)
 shaft([W(-.14,0,0),W(.93,.54,.07),fore,W(2.4,1.86,.37),w],[.49,.352,.26,.247,.16],obs,hard,16,1.07,.059)
 for j in range(7):
  u=j/7;p=w*u+fore*(1-u)
  ridge(p+W(-.127,.113,-.164),W(.45,.548,.038),W(-.49,.56,-.7),.244,.144)
 tooth([w-W(.084,.129,0),w+W(.22,.157,-.226),w+W(.49,.19,-.35),w+W(.86,.11,-.58)],.177,edge,12,hard)
 tooth([w-W(.01,.125,.014),w+W(.31,.17,.09),w+W(.57,.235,.184)],.125,teeth)
 tips=[W(x,y,z) for x,y,z in [(8.45,.21,.21),(7.34,-1.27,1.46),(6.02,-1.78,2.77),(4.32,-2.12,3.88),(2.57,-2.04,4.31),(.89,-1.51,3.29),(.09,-.63,1.56)]]
 def spar(j,u):return (1-u)*w+tips[j]*u+sin(pi*u)*W(.112,.79-.062*j,.166+.05*j)
 for j in range(len(tips)):
  pts=[spar(j,t) for t in np.linspace(0,1,9)]
  shaft(pts,np.linspace(.142 if j==0 else .119,.024,9),facets[j%3],hard,10,1,.061,2)
  tooth([pts[-2],pts[-1],pts[-1]+.36*(pts[-1]-pts[-2])-W(0,.087,0)],.058,edge)
  if j==0:continue
  def web(u,v):
   return (1-v)*spar(j-1,u)+v*spar(j,u)+W(.012,.54*u**3+.118*sin(pi*u),.159*sin(pi*u)+.094*u**2)*sin(v*pi)+W(0,.022,.032)*sin(v*pi*5)*u*u
  sheet([[web(u,v) for u in np.linspace(.004,1,26)] for v in np.linspace(0,1,16)],['251c34','251929','291e3a'][j%3],hide,s==1)
  for k in [.19,.39,.67,.849]:
   us=np.linspace(.12+.06*j,.96-.11*rng.random(),10)
   q=[web(u,k+sin(12*u)*.021)+V(0,0,-.014) for u in us]
   shaft(q,np.linspace(.018,.003,len(q)),'483857',hide,5,1,0,1)
  seam=[web(1,v) for v in np.linspace(0,1,15)]
  shaft(seam,.029,stone,hard,7,1,0,1)
 sheet([[spar(6,u)*(1-v)+((1-u)*w+u*W(.04,-.08,.07)+sin(pi*u)*W(.095,-.45,.38))*v for u in np.linspace(.01,1,18)] for v in np.linspace(0,1,7)],'2a1f38',hide,s==1)
 keep('wing'+str(s),(s*.91,2.81,.1),'drake')
# Wedge muzzle. Interlocking orbital blades, a swept crown and a second
# smaller pair of recurved cheek horns provide a clean silhouette.
skull([(-2.34,-.142,.028,.02),(-2.194,-.059,.358,.174),(-1.97,-.022,.51,.208),(-1.63,.041,.519,.245),(-1.32,.097,.562,.303),(-.89,.17,.764,.47),(-.442,.165,.859,.61),(.038,.09,.711,.576),(.436,.018,.526,.41),(.72,.032,.142,.128)],stone)
for j in range(6):
 t=j/5
 ridge((0,.154+.51*t,-1.976+1.225*t),(0,.115+.038*t,.336),(0,1,-.27),.181+.13*t,.036+.025*t,facets[j%4])
for s in (-1,1):
 H=lambda x,y,z:V(s*x,y,z)
 # Two swept, fluted horns. Strata near the base taper away towards their tips.
 crown=[H(.48,.39,-.146),H(.677,.74,-.178),H(.846,1.009,-.65),H(1.052,1.172,-1.374),H(1.256,1.431,-2.112),H(1.328,1.77,-2.853),H(1.298,2.057,-3.292)]
 shaft(crown,[.326,.294,.238,.171,.11,.058,.004],horns,136,24,.96,.051)
 tooth([H(.66,.732,-.42),H(.696,.837,.075),H(.753,.72,.55)],.201,horns,13,136)
 for j,p in enumerate(smooth(crown,4)[2:10:2]):
  tangent=norm(smooth(crown,4)[j*2+3]-smooth(crown,4)[j*2+1])
  radius=.331-.032*j
  shaft([p-tangent*.062,p,p+tangent*.044],[radius*.883,radius*1.025,radius*.934],edge,136,18,1,.024,2)
 for j in range(2):
  z=-.75+j*.195;h=.142-j*.344
  p=H(.592,h,z)
  tip=H(1.01-.045*j,h+.296-.537*j,.292-.282*j)
  shaft([p,p+H(.234,.054-.047*j,.275),tip-H(.094,.13-.149*j,.291),tip],[.199,.143,.079,.005],facets[j%4],hard,12,.85,.052)
  ridge(p,H(.416,.19-j*.132,.611),H(.61,.46,-.62),.191,.12,facets[(j+1)%5])
 # Dark socket, sharp orbital shelf and infraorbital chipped plates.
 oval(H(.543,.181,-1.134),(.195,.166,.301),dark,hard,.32,22,-s*.53)
 shaft([H(.274,.2,-1.655),H(.43,.285,-1.398),H(.637,.431,-1.112),H(.859,.562,-.772),H(.92,.613,-.41)],[.045,.094,.119,.096,.021],stone,hard,10,.77,.064)
 shaft([H(.412,.095,-1.405),H(.622,.076,-1.16),H(.864,.126,-.866),H(1,.179,-.55)],[.04,.097,.127,.029],facets[0],hard,9)

 for k in range(4):
  ridge(H(.321+k*.048,-.03,-2.107+k*.189),H(.176,.047,.32),H(.84,.33,-.29),.138,.083)
 oval(H(.298,.086,-2.096),(.084,.054,.153),'0b0712',hard,.37,16,-s*.39)
 shaft([H(.21,.115,-2.189),H(.309,.189,-2.055),H(.464,.144,-1.974)],[.026,.058,.031],edge,hard,9)
 for j in range(11):
  x=.458-.14*max(0,(j-7)/3)
  z=-.728-.141*j
  h=.202+.067*(j in (2,8))
  tooth([H(x,-.126,z),H(x+.017,-.26,z-.044),H(x-.031,-.12-h,z+.04)],.057+.014*(j in (2,8)))
keep('headD',(0,4.04,-3.13),'drake')
for s in (-1,1):
 # An emissive eye with a white centre and violet limbus.
 center=V(s*.603,.228,-1.233)
 oval(center,(.16,.114,.205),'e333ff',fire,.39,24,-s*.64)
 oval(center+V(s*.04,.002,-.052),(.137,.085,.178),'ffabff',fire,.33,20,-s*.62)

 oval(center+V(s*.052,.038,-.205),(.021,.016,.014),'fff5ff',fire,k=9)
keep('eyes',(0,0,0),'face')
skull([(-1.844,-.126,.05,.02),(-1.768,-.109,.278,.101),(-1.46,-.1,.446,.173),(-1.08,-.115,.457,.154),(-.65,-.109,.531,.191),(-.19,-.04,.674,.224),(.24,.02,.381,.17),(.44,.05,.09,.064)],obs)
oval((0,.022,-.898),(.394,.086,.83),'4b103b',hide,.075,28)
oval((0,.092,-.474),(.35,.097,.428),'bc39d2',fire,.07,20)
for s in (-1,1):
 for j in range(9):
  z=-.348-.145*j;x=.37-.077*max(0,(j-5)/3)
  tooth([H(x,-.056,z),H(x+.015,.021,z),H(x-.042,.146+.059*(j%3==1),z+.058)],.06)
 for j in range(5):
  ridge(H(.29,-.106,-1.637+.216*j),H(.231+.033*j,.04,.39),H(.62,-.61,-.16),.146,.095)
 tooth([H(.18,-.166,-1.44),H(.26,-.36,-1.43),H(.194,-.439,-1.238)],.118,edge)
keep('jaw',(0,-.252,-.411),'face')
# The broken scale only lights up after the hit near the eye.
shaft([(-.166,1.32,-1.84),(.081,1.71,-2.019),(-.046,1.85,-2.106),(.024,2.11,-2.123),(-.13,2.31,-2.054),(.223,2.764,-1.92)],[.003,.036,.059,.073,.041,.002],'ffbc42',102,8)
keep('scar',(0,0,0),'drake')
