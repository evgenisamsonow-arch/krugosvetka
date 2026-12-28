"""Run in a directory with base.obj, skins.zip and MPFB2 targets listed in CREDITS.txt.
Only the faces above the neck and the samples of their coloration go into the game."""
from pathlib import Path
import numpy as np, zipfile,io
from PIL import Image
out=Path(__file__).resolve().parent/'Heads'
groups={};v=[];uv=[]
for l in open("base.obj"):
 if l.startswith('v '):v.append(list(map(float,l.split()[1:4])))
 if l.startswith('vt '):uv.append(list(map(float,l.split()[1:3])))
 if l.startswith('g '):g=groups.setdefault(l.split()[1],[])
 if l.startswith('f '):g.append([[int(n)-1 for n in t.split('/')[:2]] for t in l.split()[1:]])
base=np.array(v);uv=np.array(uv)
def morph(name,weight):
 m=np.loadtxt(name+'.gz')
 v[m[:,0].astype(int)]+=m[:,1:]*weight
pack=zipfile.ZipFile('skins.zip')
for hero,tone in enumerate(('Bronze','Ginger','Freckles')):
 v=base.copy()
 morph('man',1)
 if hero==0:
  morph('chin-width-incr',.33);morph('head-square',.27);morph('chin-prominent-incr',.18)
 if hero==1:
  morph('head-oval',.38);morph('nose-width1-decr',.25);morph('head-age-decr',.26)
 if hero==2:
  morph('head-square',.4);morph('chin-width-incr',.55)
 t=np.array(groups['body'])
 t=t[v[t[:,:,0],1].max(1)>6.83]
 # Bilinear sampling in each quad. Average normals across UV seams.
 im=np.array(Image.open(io.BytesIO(pack.read(next(a for a in pack.namelist() if a.endswith(tone+'.png'))))).convert('RGB'))
 u,w=np.meshgrid(np.linspace(0,1,4),np.linspace(0,1,4))
 weights=np.stack([(1-u)*(1-w),u*(1-w),u*w,(1-u)*w],-1).reshape(-1,4)
 points=(weights@v[t[:,:,0]]).reshape(-1,3)
 tex=(weights@uv[t[:,:,1]]).reshape(-1,2)
 color=im[((1-tex[:,1])*(im.shape[0]-1)).astype(int),(tex[:,0]*(im.shape[1]-1)).astype(int)]/255
 groupset,index=np.unique(points.round(5),axis=0,return_inverse=True)
 i=index.reshape(-1,4,4)
 f=np.stack([i[:,:-1,:-1],i[:,:-1,1:],i[:,1:,1:],i[:,:-1,:-1],i[:,1:,1:],i[:,1:,:-1]],-1).reshape(-1,3)
 xyz=groupset
 col=np.zeros_like(xyz)
 np.add.at(col,index.ravel(),color)
 col/=np.bincount(index.ravel())[:,None]
 # Smooth sample positions gently to remove base mesh planar facets.
 def soften(a):
  start=f.ravel();end=np.roll(f,1,1).ravel();acc=np.zeros_like(a)
  np.add.at(acc,start,a[end]);return .48*a+.52*acc/np.maximum(1,np.bincount(start,minlength=len(a)))[:,None]
 for _ in range(3):xyz=soften(xyz)
 N=np.zeros_like(xyz)
 normal=np.cross(xyz[f[:,1]]-xyz[f[:,0]],xyz[f[:,2]]-xyz[f[:,0]])
 for k in range(3):np.add.at(N,f[:,k],normal)
 N/=np.maximum(np.linalg.norm(N,axis=1,keepdims=True),1e-12)
 vtx=np.column_stack((xyz,N,xyz[:,:2],col**2))
 print(tone,len(t),vtx.shape,np.round(col.mean(0),2))
 np.savez_compressed(out/(tone+'.npz'),v=vtx.astype('<f4'),f=f.astype('<i4'))
