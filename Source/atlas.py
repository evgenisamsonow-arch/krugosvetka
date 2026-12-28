"""Draw the in-game navigation chart directly from profile.bytes. North is to the right."""
import numpy as np,random,math,subprocess
from pathlib import Path
src=Path(__file__).resolve().parent;out=src.parent/'Assets/Resources'
r=random.Random(207)
a=np.fromfile(out/'profile.bytes','<f4').reshape(-1,44)
def x(s):return 64+s*.307
def y(s,branch=0):return 350+.665*(a[s,0]+branch*a[s,2]) if s<=3100 else 350
v=['''<svg xmlns="http://www.w3.org/2000/svg" width="1280" height="720" viewBox="0 0 1280 720"><defs>
<linearGradient id="bg"><stop stop-color="#112e2e"/><stop offset=".53" stop-color="#202e31"/><stop offset="1" stop-color="#0c1925"/></linearGradient>
<pattern id="grid" width="40" height="40" patternUnits="userSpaceOnUse"><path d="M0,40V0H40" stroke="#6ebfc6" stroke-opacity=".165" fill="none"/></pattern>
<radialGradient id="beam"><stop stop-color="#fba845" stop-opacity=".56"/><stop offset="1" stop-color="#ee9320" stop-opacity="0"/></radialGradient>
</defs><rect width="1280" height="720" fill="url(#bg)"/>''']
def line(us,c,w=1,op=1,ex=''):
 v.append('<polyline fill="none" stroke-linejoin="round" stroke-linecap="round" stroke="%s" opacity="%s" stroke-width="%s" %s points="%s"/>'%(c,op,w,ex,' '.join('%.1f,%.1f'%p for p in us)))
def label(u,b,msg,size,col='#ebead3',weight='400',font='DejaVu Sans',where='start'):
 v.append(f'<text x="{u}" y="{b}" text-anchor="{where}" font-size="{size}" font-weight="{weight}" font-family="{font}" fill="{col}">{msg}</text>')
def dot(u,b,d,fill,stroke='none',w=1):
 v.append(f'<circle cx="{u}" cy="{b}" r="{d}" fill="{fill}" stroke="{stroke}" stroke-width="{w}"/>')
def rect(u,b,w,h,fill):v.append(f'<rect x="{u}" y="{b}" width="{w}" height="{h}" fill="{fill}"/>')
sea='#76e4d8';gold='#ffc97f';chalk='#c0d3c9'
# Contour bands. Curves in metres from the pass.
for k in [-1,1]:
 for j in range(29):
  pts=[]
  for s in range(0,3100,13):
   rad=a[s,1]*.6+7.4*j+6*math.sin(s*.033+j*.39)+3*math.sin(s*.074)
   pts.append((x(s),y(s)+k*rad))
  line(pts,'#709296',.8,.26 if j%4 else .47)
for j in range(1200):
 s=r.randrange(30,1710);u=x(s);b=350+r.uniform(-152,152)
 if min(abs(b-y(s)),abs(b-y(s,1)))<13:continue
 if s<920:
  line([(u-1.9,b-2.4),(u,b),(u+.41,b-4.8)],'#bdb461',.92,.49)
 else:
  line([(u-3,b+1),(u,b-2),(u+2,b+1)],'#979997',1,.39)
for j in range(124):
 u=r.uniform(562,896);b=r.uniform(162,542)
 if 286<b<411:continue
 h=r.uniform(9,41)
 v.append(f'<path d="M{u-h*.65},{b} l{h*.65},{-h} l{h*.56},{h} Z" fill="#25393e" stroke="#577278" stroke-width=".9"/>')
 line([(u,b-h),(u-1,b-h*.43),(u+3,b-h*.36),(u,b)],'#6c8383',.75,.81)
for i in range(116):
 u=r.randrange(987,1265);b=r.randrange(155,540)
 if abs(b-350)<80:continue
 rect(u,b,r.randrange(3,19),r.randrange(7,27),'#31424a')
v.append('<rect y="149" width="1280" height="404" fill="url(#grid)"/>')
for i in [0,1]:
 for start,end in ([(43,3045)] if not i else [(151,606),(762,1221),(1282,1698)]):
  pts=[(x(s),y(s,i)) for s in range(start,end+1,4)]
  line(pts,'#081b21',7 if i==0 else 5);line(pts,sea if not i else '#eaae75',3.1 if not i else 1.9)
line([(x(3045),y(3045)),(1030,373),(1082,326),(1124,350),(x(3640),350)],gold,1.75,.9,'stroke-dasharray="5,7"')
u=x(3640)
dot(u,350,77,'url(#beam)')
for d in [41,36,21,13]:dot(u,350,d,'none',gold,1 if d!=36 else 3)
dot(u,350,4,gold)
line([(u-52,350),(u+52,350)],gold,.9);line([(u,295),(u,406)],gold,.9)
for s,dy,name,tx in [(45,243,'Привал',47),(342,474,'Поля',123),(983,197,'Старые плиты',294),(1262,480,'Обод',425),(1796,235,'Башня',558),(2204,495,'Водопад',621),(2304,198,'Грот',725),(2557,453,'Лестница',794),(2848,244,'Навес',906),(3045,505,'Спуск',973),(3640,455,'Узел связи',1123)]:
 u=x(s);b=y(s)
 if s in (342,983):b=y(s,1)
 label(tx,dy,name,17,'#e4eee7','bold')
 c=gold if s>=3045 else sea
 k=dy+12 if dy<b else dy-24
 line([(tx+11,k),(u,k),(u,b)],c,1.15,.67)
 dot(u,b,6,'#102228',c,2);dot(u,b,2,c)
for s in [342,983,1494]:
 u=x(s);b=y(s,1)
 line([(u,b-7),(u+7,b),(u,b+7),(u-7,b),(u,b-7)],gold,1.89)
rect(0,0,1280,148,'#0e1d24')
label(47,51,'ЭТЕРИЯ    /    ПУТЕВОЙ АТЛАС    •    ГЛАВЫ V — VI',15,gold,'bold')
label(44,110,'Расколотый хребет',45,'#eff3e9','normal','DejaVu Serif')
label(1186,60,'СЕВЕР',13,sea,'bold','DejaVu Sans','end')
line([(1074,87),(1229,87),(1207,79),(1211,87),(1207,95),(1229,87)],sea,1.8)
rect(0,555,1280,165,'#0c1a21')
for x0,c,msg in [(47,sea,'Основная тропа'),(320,gold,'Боковые тропы'),(566,gold,'Дальше по карте')]:
 line([(x0,593),(x0+42,593)],c,2.71,1,'stroke-dasharray="4,5"' if x0==566 else '')
 label(x0+53,599,msg,16,chalk)
label(1233,599,'СХЕМА МАРШРУТА',13,'#90a7ae','bold','DejaVu Sans','end')
line([(47,627),(1233,627)],'#577178',.74)
v.append('</svg>')
path=src/'north.svg';path.write_text(''.join(v))
subprocess.run(['inkscape',str(path),'--export-width=2048','-o',str(out/'north_chart.png')],check=True)
# Print copy. The live version reserves the same area for a dynamic legend.
v.pop()
label(46,680,'3,3 КМ   /   ОСНОВНАЯ ТРОПА',16,sea,'bold')
label(478,680,'3 РАЗВИЛКИ',16,sea,'bold')
label(756,680,'450 СТУПЕНЕЙ',16,sea,'bold')
label(1230,680,'ПОДЪЁМ В СКАЛЕ   +90 М',16,sea,'bold','DejaVu Sans','end')
v.append('</svg>')
path=src/'north_print.svg';path.write_text(''.join(v))
subprocess.run(['inkscape',str(path),'--export-width=2560','-o',str(src.parents[1]/'Eteria-North-Map.png')],check=True)
