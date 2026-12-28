from pathlib import Path
exec((Path(__file__).parent/'ritual_audio.py').read_text().split('start(8.4)')[0])
start(11)
for sign in [-1,1]:
 place(.19*air(54,487)+.055*air(450,5300)*(.85+.14*np.cos(2*t+sign)),sign*.62)
for i in range(61):
 q=rng.uniform(.02,10.7);place(.029*sine(987+i*43)*env(q,q+.003,q+.006,q+.045),rng.uniform(-.88,.88))
export('cataract')
for j in range(2):
 start(1.61)
 wave=smooth(t,.14,1.03)
 if j:wave=1-wave
 crack(.045,.78,.06)
 place(sine(124+955*wave**2)*.19*env(.1,.17,.96,1.18))
 place(.068*air(650,3600)*env(.11,.41,.86,1.13),.44*np.cos(3*t))
 if j:strike(1.024,.68)
 else:chime(1.06,1612,.091,.21,.56)
 export(['compress','unfold'][j])
start(7)
for freq,v in [(46,.192),(91,.094),(183,.046),(712,.023)]:place(sine(freq*(.25+.75*smooth(t,0,2.46)))*v*env(0,1.04,5.31,6.96))
place(air(229,3680)*env(.34,2.91,3.33,5.99)*.088,.84*np.sin(.98*t))
export('scanner')
start(1.71)
for q in [.04,.239,.76]:crack(q,.72,.44-q)
chime(.72,906,.087,-.2,.7)
chime(.79,1360,.062,.2,.62)
export('clasp')
