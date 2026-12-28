"""Generate a seamless tangent normal field for the dragon's skin, stored in linear RGB."""
import numpy as np
from scipy.ndimage import gaussian_filter
from scipy.spatial import cKDTree
from pathlib import Path
from PIL import Image
n=1024;cols=26;rows=34
r=np.random.default_rng(975)
def noise(radius):
 v=gaussian_filter(r.normal(size=(n,n)),radius,mode='wrap')
 return v/v.std()
y,x=np.mgrid[:n,:n]/n
xy=np.column_stack([(x+.0021*noise(8)).ravel(),(y+.0021*noise(7)).ravel()])%1
cy,cx=np.mgrid[:rows,:cols]
points=(np.column_stack([((cx+.5*(cy%2))/cols).ravel(),(cy/rows).ravel()])+r.uniform(-.008,.008,(rows*cols,2)))%1
d,i=cKDTree(points,boxsize=1).query(xy,2)
rim=np.clip((d[:,1]-d[:,0])*140,0,1)
h=(rim*rim*(3-2*rim)*.71+.62-.65*d[:,0]*26+r.uniform(-.1,.1,len(points))[i[:,0]]).reshape(n,n)
h=gaussian_filter(h,.99,mode='wrap')+.051*noise(1.24)+.014*noise(.34)+.061*noise(4.2)
a=np.stack([(np.roll(h,1,1)-np.roll(h,-1,1))*1.38,(np.roll(h,-1,0)-np.roll(h,1,0))*1.38,np.ones_like(h)],axis=2)
a/=np.linalg.norm(a,axis=2,keepdims=True)
Image.fromarray(np.uint8(np.clip((a+1)*127.5,0,255))).save(Path(__file__).resolve().parents[1]/'Assets/Resources/Trim/onyx.jpg',quality=97,subsampling=0)
