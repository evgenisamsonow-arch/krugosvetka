"""Audio for the ring, recorded into Assets/Resources/Audio as stereo Vorbis."""
from pathlib import Path
exec((Path(__file__).parent/'ritual_audio.py').read_text().split('start(8.4)')[0])
start(1.54)
crack(.12,.78,0)
place((sine(256+670*env(.12,.3,.42,.61))*.136+air(550,1800)*.105)*env(.1,.14,.51,.72))
crack(.69,.6,.4)
export('gimbal')
start(2.46)
for s in (.36,.77):
 place((.28*sine(1220)+.082*sine(2440)+.036*sine(358))*env(s,s+.004,s+.083,s+.107))
place(sine(188-141*smooth(t,1,1.97))*.21*env(.97,1.04,1.58,2.04))
strike(1.97,.5)
export('two_tones')
start(4.8)
for k in range(29):
 a=.1+.078*k
 place(sine(rng.choice([220,330,550,660,770,990]))*.11*env(a,a+.003,a+.031,a+.079),rng.uniform(-.66,.66))
place(air(130,1750)*.09*env(0,.49,2.32,2.75))
for k in range(3):chime(2.66+k*.18,220*(1.5**k),.141,-.41+k*.41,.84)
export('terminal')
start(4.56)
strike(.21,.62);crack(.21,.83,.42)
e=env(.59,.83,3.61,4.02)
place(e*(.108*air(79,355)+sine(72+4*sine(.68))*.153+.072*sine(610+61*sine(2)+8*sine(14))+.057*air(430,3431)))
for i in range(11):crack(.88+i*.27,.32,.26)
strike(3.99,.96)
export('grille')
start(1.63)
for j in range(8):
 a=rng.uniform(.04,.89);crack(a,rng.uniform(.18,.42),rng.uniform(-1,1))
 place(air(95,647)*env(a,a+.007,a+.02,a+.29)*.13)
export('scree')
for name in ['turbines','downdraft']:
 start(12)
 for d in (-1,1):
  if name=='turbines':
   place(.09*air(40,167)+.045*air(290,1200)+(.16*sine(54)+.07*sine(109+d*.25)+.045*sine(219))*(.82+.16*sine(1)),d*.69)
  else:
   place((.147*air(83,627)+.059*air(1150,4302))*(.75+.21*sine(.42+d*.11))+.056*sine(416+6*sine(.52)),d*.7)
 export(name)
