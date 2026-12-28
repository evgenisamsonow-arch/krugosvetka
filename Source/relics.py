# Pivots: the hinge of the case is at the back, the device lens faces local +Z.
for i in range(18):
 a=tau*i/18;oval((.69*sin(a),.093,.69*cos(a)),(.17,.14,.213),'514e51',142,k=9)
for j in range(6):rod((.51*sin(j),.14,.51*cos(j)),(-.41*sin(j),.21,-.41*cos(j)),.094,'201b23')
keep('ashes','prop')
for j in range(4):oval((.053*j,.059*j,0),(.21,.042,.191),'ce8e48',100,k=16)
keep('bread','prop')
for s in [-1,1]:rod((s*.1,-.22,.05),(s*.1,.076,.05),.013,'4d332a',101)
oval((0,-.18,0),(.168,.209,.114),'683b27',125,k=18)
rod((0,-.06,0),(0,.025,0),[.13,.062],'70472a',125)
rod((0,-.053,0),(0,-.029,0),.116,'cbb493')
keep('pouch','prop')
box((0,0,0),(.14,.16,.34),rust,101)
for k in range(4):box((0,0,-.12+k*.063),(.16,.172,.046),ink)
rod((.08,.02,0),(.132,.02,0),.062,pale,101)
rod((0,0,.11),(0,0,.22),[.094,.069],steel,101,16)
oval((0,0,.218),(.053,.053,.025),aqua,145,k=16)
rod((0,.08,-.09),(0,.128,-.063),.015,pale,101)
keep('lens','prop')
# Coins, pale circlet and the actual shrinking groups.
oval((0,.26,.42),(5.62,.51,2.8),'656270',142,k=19)
box((0,.681,.05),(9.11,.23,3.05),'766861',142)
# Flat radial caps, with separate rim normals so relief stays sharp.
def coin_face(x,y,z,r,c,k=12,front=False):
 a,b=np.meshgrid(np.linspace(0,tau,k+1),np.array([.0001,r]))
 points=np.stack([x+b*np.sin(a),y+np.zeros_like(a),z+b*np.cos(a)],-1)
 if front:points=np.stack([x+b*np.sin(a),y+b*np.cos(a),z+np.zeros_like(a)],-1)
 sheet(points,c,146,not front or z<0)
for i in range(279):
 xx=rng.uniform(-4.5,4.5);zz=rng.uniform(-1.3,1.51);hgt=.81+rng.random()*.046
 r=rng.uniform(.037,.094);tone=rng.choice(['ce7b22','eba83c','d79636','af7841'])
 hgt=.798+(i%5)*.004
 rod((xx,hgt,zz),(xx,hgt+.025,zz),r,tone,146,12)
 coin_face(xx,hgt+.025,zz,r,tone)
 coin_face(xx,hgt+.026,zz,.73*r,'d5993a' if i%3 else 'ffce75')
 if i%3:box((xx,hgt+.028,zz),(.013,.005,r*.84),'ffdb80',146)
pipe([(3+.44*sin(a),.924+.055*cos(a),.64+.44*cos(a)) for a in np.linspace(0,tau,54)],.026,'c6d5d2',146)
keep('dais','prop')
for level in range(3):
 for j in range(4-level):
  for k in range(2):
   p=((j-(3-level)*.5)*.44,.083+.146*level,k*.27-.14)
   box(p,(.43,.132,.243),'ffc548',146)
   box((p[0],p[1]+.07,p[2]),(.37,.012,.18),'ffd579',146)
keep('bars','prop')
for j in range(18):
 xx=rng.uniform(-.55,.55);zz=rng.uniform(-.34,.34)
 i=len(verts)
 lathe([(0,.015,.015),(.128,.149,.148),(.175,.141,.14),(.26,.078,.077),(.261,.0001,.0001)],rng.choice(['4bebe2','428acd','c53648','71e99c','9367e6']),146,6)
 for v in verts[i:]:v[:,:3]+=(xx,.02,zz)
keep('gems','prop')
for j in range(4):
 xx=(j-1.5)*.26
 rod((xx,.124,-.35),(xx,.124,.35),.121,'71838a',101,17)
 for w in [-1,1]:
  coin_face(xx,.124,w*.35,.121,'a99572',17,True)
  coin_face(xx,.124,w*.351,.088,'394553',17,True)
  box((xx,.124,w*.357),(.077,.063,.014),'bd9855',146)
  for n in range(3):box((xx-.023+.021*n,.124,w*.366),(.011,.03+.01*n,.006),'ebd49a',102)
 for q in [-.31,.27]:rod((xx,.124,q),(xx,.124,q+.044),.131,pale,146,16)
 for k in range(3):box((xx+.025*k,.248,-.08),(.012,.015,.082+k*.029),'b0cecc',101)
keep('seals','prop')
box((0,.113,0),(1.032,.214,.703),'43535a',101)
box((0,.228,0),(.97,.041,.65),'21212b')
for s in [-1,1]:
 for j in [-1,1]:box((s*.47,.135,j*.32),(.114,.234,.071),'a79066',146)
 box((s*.314,.161,-.363),(.089,.127,.047),pale,146)
box((0,.126,-.37),(.25,.081,.046),ink,101)
keep('case','prop')
box((0,.034,-.346),(1.055,.073,.716),'51626c',101)
for j in [-1,1]:box((j*.314,.083,-.346),(.09,.03,.721),'9c865e',146)
box((0,-.015,-.346),(.899,.027,.535),'262233')
keep('lid','prop')
box((0,0,0),(.13,.026,.016),gold,102)
keep('led','prop')
for i in range(3):
 box((0,0,0),(.087,.014,.172),'9f9782',146)
 pipe([(0,.009,-.068),(-.013,.009,-.012),(.01,.009,.017),(-.004,.009,.067)],.005,'11161b',100,5)
 for k in range(4):box((.033,.011,k*.009-.052),(.011,.009,.005),gold,146)
 rod((0,.009,.044),(0,.016,.044),.011,aqua,145)
 pipe([(.056*sin(a),0,.129+.081*cos(a)) for a in np.linspace(0,tau,23)],.0051,'797364',100,5)
 keep('pass'+str(i),'prop')
box((0,0,0),(.66,.009,.46),'18272e',101)
for j in range(15):box((-.31+j*.044,.008,0),(.002,.003,.438),'1ecab9',145)
for j in range(10):box((0,.008,-.205+j*.045),(.64,.003,.002),'1ecab9',145)
for j in range(5):
 r=.061+j*.012
 pipe([(r*sin(q),.011,.052+r*cos(q)) for q in np.linspace(0,tau,50)],.0017,aqua,145,5)
pipe([(-.15,.014,-.19),(-.121,.014,-.146),(-.14,.014,-.056),(0,.014,.052)],.004,aqua,145)
oval((0,.017,.052),(.017,.014,.017),gold,102)
keep('chart','prop')
