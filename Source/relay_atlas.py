"""Generate both the printed and the dynamic map with one projection."""
from pathlib import Path
exec((Path(__file__).parent/'atlas.py').read_text().split('# Contour bands.')[0])
a=np.concatenate((a,np.fromfile(out/'relay_profile.bytes','<f4').reshape(-1,44)))
def x(s):return 60+.422*(s-3045)
def y(s,b=0):return 343+.89*(a[s,0]+b*a[s,2])
rect(0,0,1280,720,'#0e1d24')
rect(31,130,958,446,'url(#bg)')
v.append('<rect x="31" y="130" width="958" height="446" fill="url(#grid)"/>')
for side in [-1,1]:
 for j in range(37):
  points=[]
  for s in range(3045,5165,7):
   val=y(s)+side*(.89*a[s,1]+j*6)+math.sin(.038*s+j*.7)*6+2*math.cos(.097*s)
   if 132<val<574:points.append((x(s),val))
   else:
    if points:line(points,'#95c0bc',.76,.18 if j%4 else .37);points=[]
  if points:line(points,'#95c0bc',.76,.18 if j%4 else .37)
for i in range(208):
 s=r.randint(4112,4955);val=r.randint(162,552)
 if min(abs(val-y(s)),abs(val-y(s,1)))<18:continue
 u=x(s)
 v.append(f'<rect x="{u}" y="{val}" width="{r.randint(6,16)}" height="{r.randint(4,17)}" opacity=".46" stroke="#729293" stroke-width=".75" fill="#314447" transform="rotate({r.choice([8,-14,22])} {u} {val})"/>')
for i in range(180):
 s=r.randint(3075,4060);b=r.randint(151,547)
 if min(abs(b-y(s)),abs(b-y(s,1)))<18:continue
 u=x(s);k=r.uniform(4,17)
 line([(u-k,b),(u,b-k*1.52),(u+k,b),(u-k,b)],'#82a3a3',.87,.26)
for b in [0,1]:
 for f,g in ([(3340,3640),(4160,4480),(4520,4900)] if b else [(3045,5080)]):
  pts=[(x(s),y(s,b)) for s in range(f,g+1,2)]
  line(pts,'#0b151b',6);line(pts,gold if b else sea,2.26 if b else 3.45)
for s,ty,tx,name in [(3045,286,43,'Осыпь'),(3240,515,105,'Фермы'),(3490,181,178,'Скалы'),(4104,494,455,'Балка'),(4300,199,528,'Башни'),(4560,481,616,'Руины'),(4790,204,733,'Плиты'),(4980,468,818,'Вход')]:
 g=x(s);h=y(s);end=ty+8 if h>ty else ty-20
 line([(g,h),(g,end),(tx,end)],'#8dbdbd',1.1,.73);dot(g,h,5,'#091d23',sea,2);label(tx,ty,name,16,'#f2edde','bold')
for k in (3490,4320,4710):dot(x(k),y(k,1),6,'#182c30',gold,2)
u=x(5080)
dot(u,343,59,'url(#beam)')
for rr in [42,38,13,5]:dot(u,343,rr,'none',gold,1.4)
label(u,261,'Узел связи',16,gold,'bold','DejaVu Sans','middle')
label(37,46,'ЭТЕРИЯ    /    ГЛАВА VII',16,gold,'bold')
label(34,103,'Кольцо связи',47,'#eae9db','normal','DejaVu Serif')
label(989,79,'СЕВЕР',13,sea,'bold','DejaVu Sans','end')
line([(872,99),(990,99),(970,92),(973,99),(970,106),(990,99)],sea,1.61)
rect(1004,130,246,446,'#132a31')
label(1127,173,'КУПОЛ',15,gold,'bold','DejaVu Sans','middle')
for rr in (87,81,37,17):dot(1127,338,rr,'none','#668891',1)
for j in range(24):
 t=math.pi*j/12
 line([(1127+r0*math.cos(t),338+r0*math.sin(t)) for r0 in [66,81]],'#67838a',4,.64)
line([(1127,225),(1127,448)],'#719498',.68,.52)
line([(1019,338),(1235,338)],'#719498',.68,.52)
dot(1127,338,4,gold)
label(1127,469,'Ретранслятор',17,chalk,'normal','DejaVu Sans','middle')
for px,c,desc in ((37,sea,'Основная тропа'),(285,gold,'Боковые тропы')):
 line([(px,608),(px+37,608)],c,3);label(px+48,614,desc,16,chalk)
label(1246,614,'СХЕМА КОТЛОВИНЫ',14,'#92aeb7','bold','DejaVu Sans','end')
line([(37,636),(1246,636)],'#54717a')
def publish(name,path,width):
 f=src/(name+'.svg');f.write_text(''.join(v)+'</svg>')
 subprocess.run(['inkscape',str(f),'--export-width='+str(width),'-o',str(path)],check=True)
publish('relay_chart',out/'relay_chart.png',2048)
label(38,687,'СПУСК С ХРЕБТА',16,sea,'bold')
label(432,687,'ПРОВЕРКА ЖЕТОНОВ',16,sea,'bold')
label(847,687,'ЗАЛ СВЯЗИ',16,sea,'bold')
label(1246,687,'СЕРВИСНАЯ ШАХТА',16,sea,'bold','DejaVu Sans','end')
for u,b in [(1114,329),(1132,330),(1120,349)]:dot(u,b,4,'#77e995')
dot(1192,338,7,sea);label(1127,532,'Сервисный спуск',16,sea,'bold','DejaVu Sans','middle')
publish('relay_print',src.parents[1]/'Eteria-Map-VII.png',2560)
