# Called by valley.py. The resting dragon faces -Z. Wings, head, jaw and eyes have their own pivots.
obs='171528';ridge='393345';basalt='272538';ivory='baa18a';amber='ff711a'
def plate(p,r,c,angle=0):
 oval(p,r,c,132,angle,k=10)
def horn(path,r=.24,c='66576a'):
 pipe(path,np.linspace(r,.009,len(path)),c,132,8)
plate((0,2.03,.26),(1.43,1.25,2.34),obs)
pipe([(0,2.23,1),(0,2.3,-.36),(0,2.68,-1.02),(0,3.23,-1.43),(0,3.52,-2.08)],[1.31,1.24,.97,.7,.57],basalt,132,22)
pipe([(0,2,1.42),(0,1.42,2.4),(.6,.86,3.86),(1.8,.38,5.17),(3.8,.22,6.24),(5.4,.36,5.78),(6.57,1.09,4.86)],[1.18,.91,.59,.41,.26,.184,.021],obs,132,18)
for i in range(13):
 t=i/12
 z=3.37-t*5.31;h=3.2+.52*np.tanh((-z-.8)*2)-.69*max(0,z-1.1)
 horn([(0,h,z),(0,h+.48,z+.06),(0,h+.73+.21*sin(i),z+.57)],.27)
for side in [-1,1]:
 for i in range(7):
  z=.26+i*.316
  for j in range(5):
   a=.3+j*.46
   plate((side*1.32*sin(a)*(1-.015*i*i),2.1+1.21*cos(a)*(1-.014*i*i),z),(.23,.31,.46),rng.choice([ridge,basalt,'353247']),.27)
 for j in range(6):
  y=1.31+j*.269;z=-1.65+.057*abs(j-3)
  plate((side*.55,y,z),(.677,.209,.343),ridge if j%2 else basalt,-.12)
  horn([(side*.81,y+.04,z),(side*1.24,y+.15,z+.22),(side*1.53,y+.34,z+.72)],.16)
 for hind in [False,True]:
  z=1.36 if hind else -.92
  x=1.25 if hind else 1.48
  pipe([(side*.86,2.3,z),(side*x,1.73,z+.23),(side*(x+.28),1.12,z+.33),(side*(x+.14),.53,z-.21),(side*x,.24,z-.44)],[.73,.69,.42,.32,.33],basalt,132,15)
  plate((side*x,.31,z-.54),(.49,.31,.67),obs)
  for a in range(4):
   xo=side*x+(a-1.5)*.223
   plate((xo,.214,z-.94),(.149,.18,.32),ridge)
   horn([(xo,.25,z-1.09),(xo,.22,z-1.33),(xo,.062,z-1.58)],.143,ivory)
keep('bodyD',(0,0,0),'drake')
# Bat-like wing fingers, spurs and scalloped membrane.
for sign in [-1,1]:
 wrist=np.array([sign*2.96,2.08,.24])
 fore=np.array([sign*1.29,.63,-.26])
 pipe([(0,0,0),fore,wrist],[.4,.23,.164],basalt,132,12)
 horn([wrist,wrist+(sign*.13,.54,0),wrist+(sign*.51,.84,.13)],.18,ivory)
 tips=np.array([(sign*x,y,z) for x,y,z in [(7.13,.33,.82),(6.19,-.72,2.21),(4.83,-1.19,3.18),(3.15,-1.4,3.77),(1.56,-1.64,3.03),(.17,-1.02,1.24)]])
 for i,d in enumerate(tips):
  horn([wrist,(wrist+d)*.5+(0,.45,.14),d],.131)
  if i==0:continue
  def pos(a,q):
   edge=tips[i-1]*(1-q)+d*q
   return wrist*(1-a)+edge*a+[0,.42*sin(pi*q)*a**3+.43*sin(pi*a),.29*sin(pi*a)*sin(pi*q)]
  sheet([[pos(a,q) for a in np.linspace(.004,1,17)] for q in np.linspace(0,1,12)],'4c2541' if i%2 else '3e2039',133,sign==1)
  for j in [.26,.67]:pipe([pos(a,j) for a in np.linspace(.32,1,7)],.013,'824052',133,5)
 sheet([[wrist,tips[-1],(0,0,1)],[fore,(0,0,0),(.1,.16,0)]],basalt,133)
 keep('wing'+str(sign),(sign*.83,2.65,0),'drake')
# Brow, backward horns, nostrils, teeth, plates.
plate((0,.06,-.42),(.79,.668,.89),basalt)
plate((0,-.04,-1.16),(.59,.365,.85),ridge)
plate((0,-.067,-1.79),(.51,.257,.36),basalt)
for side in [-1,1]:
 horn([(side*.43,.39,-.42),(side*.66,.86,-.21),(side*.91,1.07,.46),(side*1.15,1.34,.92),(side*1.21,1.78,1.29)],.276,ivory)
 for j in range(3):horn([(side*.52,.17-j*.22,-.47),(side*.94,.15-j*.28,0),(side*1.23,.28-j*.32,.52)],.194)
 plate((side*.49,.34,-1.005),(.357,.118,.42),obs,.39)
 plate((side*.24,.091,-1.97),(.128,.062,.153),'0c0a11')
 for j in range(8):
  z=-.74-.169*j
  horn([(side*.404,-.19,z),(side*.406,-.317,z),(side*.36,-.436-.142*(j==6),z-.044)],.079,ivory)
keep('headD',(0,3.52,-2.04),'drake')
for side in [-1,1]:
 oval((side*.55,.158,-1.026),(.146,.105,.174),amber,102,k=16)
 oval((side*.586,.178,-1.176),(.023,.079,.025),'160b09',100)
keep('eyes',(0,0,0),'face')
plate((0,-.12,-.83),(.52,.19,.92),obs)
oval((0,-.016,-.88),(.39,.073,.77),'95202a',100,k=12)
keep('jaw',(0,-.314,-.34),'face')
pipe([(-.19,1.4,-1.92),(.101,1.79,-2.03),(-.033,2.08,-2.05),(.31,2.57,-1.923)],[.014,.06,.083,.004],'ffd26d',102)
keep('scar',(0,0,0),'drake')
