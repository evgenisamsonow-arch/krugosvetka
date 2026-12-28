from pathlib import Path
exec((Path(__file__).parent/'ritual_audio.py').read_text().split('start(8.4)')[0])
# Four harmonics and a fine glass tone transform into the opening chord.
start(10.12)
for i,f in enumerate([82.407,123.47,164.81,246.94,329.63]):
 place(sine(f+.39*np.sin(t*3+i))*.112*env(0,1.93+i*.68,7.91,8.51),.64*np.cos(i))
for j,f in enumerate([659,987.77,1318,1760,659,1318,1975]):
 chime(2.26+j*.61,f,.104,.54*np.sin(j*3),2.38)
 crack(3.13+j*.654,.17+.024*j,.71*np.cos(j*1.9))
place(air(180,1630)*env(2.35,6.12,6.58,8.28)*.061,.67*np.sin(t*5))
place(sine(88+120*smooth(t,1.88,6.51)+460*smooth(t,6.51,8.18))*env(1.95,5.55,7.95,8.28)*.143)
place(air(60,667)*env(6.1,6.9,7.24,8.33)*.075,np.cos(t*5))
strike(8.336,1.03)
for i,f in enumerate([329.63,493.88,659.25,987.77]):
 chime(8.34+i*.05,f,.136,.59*np.cos(i),2.58)
place(air(550,3600)*env(8.28,8.4,8.55,9.93)*.045)
export('portal')
start(13.4)
place(.072*air(42,292))
place(.032*air(510,5700)*(.77+.24*np.sin(t*5)))
for i in range(245):
 j=rng.uniform(0,13.3);a=int(rate*j);n=int(rng.uniform(.005,.03)*rate)
 tt=np.arange(n)/rate
 crackle=rng.normal(size=n)*np.exp(-tt/.0021)*rng.uniform(.021,.34)
 mix[a:a+n]+=crackle[:,None]*rng.random((1,2))
export('camp')
start(1.28)
crack(.14,.5,.43);crack(.31,.38,-.43)
place(.102*air(640,4534)*env(0,.24,.41,1.15));place(.093*air(66,412)*env(.07,.18,.23,.77))
export('kindle')
start(2.05)
for j in [.04,.55,.95,1.43]:
 strike(j,.265);chime(j,136,.15,.56*np.cos(j*3),.26)
place(.041*air(106,722)*env(.05,.31,1.25,1.86))
export('timber')
start(3.15)
for j in [.04,.996,1.84]:
 place(air(44,225)*.16*env(j,j+.22,j+.35,j+.88))
 place(air(325,2172)*.071*env(j,j+.12,j+.14,j+.62),np.cos(t*4))
strike(2.19,1.35)
export('wing')
start(3.62)
growl=env(.0,.235,1.19,2.73)
freq=53+42*env(.025,.56,.77,1.73)+3*np.sin(t*24)+2.24*air(6,12)
for j in range(1,20):
 place(sine(freq*j)*(.58+.21*np.sin(t*61))*growl*.47/j**.79,.4*np.sin(j*1.46))
place(air(137,784)*growl*.14)
place(air(60,350)*env(.44,1.6,3,3.45)*.162)
place(air(900,4753)*env(.58,2,2.86,3.41)*.05)
export('dragon')
