"""Original synthetic stereo effects for RuneInk. Run with Python, numpy, scipy and ffmpeg."""
from pathlib import Path
import numpy as np, subprocess as sp
from scipy.signal import butter,sosfilt,fftconvolve
rate=48000
tau=2*np.pi
rng=np.random.default_rng(73)
def start(duration):
 global mix,t
 t=np.arange(round(duration*rate))/rate
 mix=np.zeros((len(t),2))
def place(s,pan=0):
 mix[:,0]+=s*np.sqrt(.5-.5*pan)
 mix[:,1]+=s*np.sqrt(.5+.5*pan)
def smooth(t,a,b):
 k=np.clip((t-a)/(b-a),0,1)
 return k*k*(3-2*k)
def env(a,b,c,d):return smooth(t,a,b)*(1-smooth(t,c,d))
def air(lo,hi):
 sig=sosfilt(butter(3,[lo,hi],btype='bandpass',fs=rate,output='sos'),rng.standard_normal(len(t)))
 return sig/sig.std()
def sine(f):return np.sin(tau*f*t) if np.isscalar(f) else np.sin((tau/rate)*np.cumsum(f))
def chime(at,freq,gain,pan,length):
 dt=np.maximum(t-at,0)
 for partial,v in [(1,1),(2.013,.31),(2.984,.135),(4.85,.067),(6.19,.025)]:
  tone=np.sin(tau*freq*partial*(dt+.00012*np.sin(dt*21)))
  place(tone*v*gain*np.exp(-dt*2.4*partial**.62/length)*smooth(dt,0,.004),pan)
def crack(at,v,pan):
 for j in range(9):
  a=at+rng.random()**1.8*.093
  q=env(a,a+.0014,a+.002,a+.012+rng.random()*.016)
  place(q*v*air(1450,9500)*rng.uniform(.07,.23),pan)
 place(v*.21*env(at,at+.002,at+.004,at+.055)*sine(540+3800*np.exp(-np.maximum(t-at,0)*114)),pan)
def strike(at,gain):
 dt=np.maximum(0,t-at)
 e=smooth(dt,0,.008)*np.exp(-dt*3.2)
 place(gain*(.76*sine(54+157*np.exp(-dt*28))+.42*sine(79+112*np.exp(-dt*24)))*e)
 place(gain*.28*air(62,326)*e)
 place(gain*.094*air(360,5400)*e**2.7)
def export(name):
 for i in [0,1]:
  kernel=rng.standard_normal(int(rate*1.35))
  x=np.arange(len(kernel))/rate
  kernel*=smooth(x,.017,.074)*np.exp(-x*4.6)
  kernel*=.26/np.linalg.norm(kernel)
  mix[:,i]+=fftconvolve(mix[:,i],kernel)[:len(t)]
 out=np.tanh(mix*1.43)*.87
 out*=(smooth(t,0,.004)*(1-smooth(t,t[-1]-.17,t[-1])))[:,None]
 print(name,len(t)/rate,round(np.max(np.abs(out)),4),round(10*np.log10((out**2).mean()),2))
 sp.run(['ffmpeg','-loglevel','error','-f','f32le','-ar',str(rate),'-ac','2','-i','-','-c:a','libvorbis','-q:a','6','-y',str(Path('Assets/Resources/Audio')/(name+'.ogg'))],input=out.astype('<f4').tobytes(),check=True)
start(8.4)
# At 0.33 s the stone lights, at 1.3 s it takes off, at 6.56 s the sky breaks.
place(air(560,3100)*env(0,.295,.302,.51)*.083)
place(sine(174+700*smooth(t,0,.34))*env(0,.29,.31,.415)*.069)
chime(.31,880,.18,-.34,1.8);chime(.38,1318.5,.089,.37,1.46)
crack(.313,.51,-.39);crack(.89,.33,.22)
for i,f in enumerate([110,164.81,220,261.63,329.63,493.88]):
 e=env(.34+i*.14,2.14+i*.33,5.98,6.47)
 place(e*sine(f+.68*np.sin(t*(1.73+i)))*.082/(1+i*.22),(-1)**i*.61)
 place(e*sine(f*.996+.45*np.sin(t*(.41+i)))*.067/(1+i*.26),(-1)**i*-.63)
for j,at in enumerate([1.39,1.925,2.82,3.87,4.87,5.41,5.97]):
 pan=np.sin(3.3*t+j)
 e=env(at-.54,at,at+.07,at+.55)
 place((air(95,510)*.061+air(820,2300)*.019)*e,pan*.86)
strike(1.38,.52)
place(air(41,138)*env(1.28,2.8,5.63,6.4)*.083)
place(air(260,3270)*(.032+.019*np.sin(t*7))*env(1.35,2.29,5.96,6.43),.72*np.cos(t*4))
for j,at in enumerate([1.54,2.08,2.55,3.91,4.68,5.32,5.8,6.09]):
 chime(at,[440,659.255,880,987.77,1318.51,880,1318.51,1760][j],.076,-.72*np.cos(at*6),1.44)
 crack(at+.06,.32+.17*np.sin(at),.6*np.sin(at*4))
place(env(4.36,6.23,6.27,6.47)*sine(89+350*smooth(t,4.66,6.65))*.10)
place(env(5.29,6.32,6.41,6.55)*air(580,4800)*.078)
strike(6.55,1.15);crack(6.58,.9,.19)
for i,f in enumerate([220,440,659.25,880,1318.5]):
 chime(6.58+i*.048,f,.139-i*.017,(-1)**i*.51,1.73)
for j in range(12):
 chime(6.92+rng.random()**2*1.04,1760*rng.choice([1,1.5,1.125]),.022,rng.uniform(-.65,.65),.4)
export('ritual')
start(1.33)
strike(.018,.76);crack(.013,.7,-.2);crack(.079,.42,.66)
place(.08*air(590,2440)*env(0,.04,.1,.47))
chime(.036,660,.127,-.23,1.21);chime(.071,989,.09,.5,.76)
export('breakwave')
start(1.18)
strike(.01,.42);crack(.04,.53,.01)
for j,f in enumerate([554.365,830.609,1108.73,1661.22]):
 chime(.018+.025*j,f,.149-j*.018,(-1)**j*.62,.83)
place(.062*air(750,3210)*env(.05,.186,.23,.72),.75*np.sin(14*t))
export('deflect')
