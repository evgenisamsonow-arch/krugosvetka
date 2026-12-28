"""Offline view of the 240 sampled frames. Run from EteriaUnity."""
from pathlib import Path
# Reuse the software GL studio lighting and game mesh reader.
lib=(Path(__file__).parent/'ritual_preview.py').read_text().split('def draw(')[0]
exec(lib.replace("=='Рейман'", "=='Адриан'").replace("1600,900","1280,720"))
import cv2
cv2.setNumThreads(1)
f=open(asset/'passage.bytes','rb')
def read(fmt='i'):return struct.unpack('<'+fmt,f.read(struct.calcsize('<'+fmt)))[0]
def text():return f.read(read("H")).decode()
v,count,length,fps=[read() for _ in range(4)]
geo={};labels=[]
for i in range(count):
 label=text();material=text();labels.append(label);n=read()
 if n:
  pos=np.fromfile(f,'f',3*n).reshape(-1,3);idx=np.fromfile(f,'i',read()).reshape(-1,3)
  pts=pos[idx];N=np.cross(pts[:,1]-pts[:,0],pts[:,2]-pts[:,0])
  normal=np.repeat(N/np.maximum(.0000001,np.linalg.norm(N,axis=1,keepdims=True)),3,axis=0)
  col={'Портал • камень':[.09,.121,.189],'Портал • бронза':[.54,.335,.12],'Мана • обод':[1,.71,.31],
       'Мана • ядро':[1,1,1],'Мана • руна':[.37,.97,1],'Мана • оболочка':[.01,.27,.56]}.get(material,[.02,.47,1.])
  a=pts.reshape(-1,3)
  attr=123 if material=='Портал • камень' else 101 if material=='Портал • бронза' else 126
  if attr==126:
   vao4=ctx.vertex_array(ink,[(ctx.buffer(np.column_stack([a,np.tile(col,(len(a),1)),np.full(len(a),.21 if material=='Мана • оболочка' else .86),np.zeros(len(a)),np.full(len(a),3.)]).astype('f').tobytes()),'3f 4f 2f','pos','tint','uv')])
  else:vao4=vao(np.column_stack([a,normal,np.tile(col,(len(a),1)),np.full(len(a),attr)]))
  geo[i]=vao4,attr
poses=np.fromfile(f,'f').reshape(length,count,11)
veil=ctx.program(vertex_shader=vertheader+'''
in vec3 pos;out vec3 p;
void main(){p=pos;gl_Position=vp*vec4(pos,1);}
''',fragment_shader='''#version 330
in vec3 p;out vec4 color;
uniform float at;
void main(){
 vec2 d=p.xy-vec2(0,1.64);
 float w=sin(31.*d.y+sin(6.*d.x+at*2.)+at*2.)+.52*sin(15.*d.x+17.*d.y-at*3.);
 float k=smoothstep(8.04,9.54,at);
 float b=abs(d.x)+.044*w-1.57*k;
 if(b<-.04)discard;
 vec3 c=vec3(.29,.36,.46)+.056*w+.055*sin(58.*length(d)+at*3.);
 c+=vec3(.23,.82,1.)*(exp(-46.*abs(b))*k+pow(min(1.,length(d)*.77),12.));
 color=vec4(c,1.);
}''')
disc=np.stack([[0,1.64,4.6]]+[[1.31*np.cos(a),1.64+1.31*np.sin(a),4.6] for a in np.linspace(0,2*np.pi,101)])
screen=ctx.vertex_array(veil,[(ctx.buffer(disc.astype('f').tobytes()),'3f','pos')])
def matrix(data):
 m=np.eye(4);m[:3,:3]=Rotation.from_quat(data[3:7]).as_matrix()*data[7:10];m[:3,3]=data[:3];return m
def solid(geo,m):
 setmat(hero,'rot',m[:3,:3]);hero['offset']=tuple(m[:3,3]);geo.render()
def render(frameNo):
 p=poses[frameNo]
 eye=p[8,:3];z=p[8,3:6];y=p[8,6:9];x=np.cross(y,z)
 scale=p[8,9]/18
 vp=np.eye(4);vp[:3,:3]=[x,y,z];vp[:3,3]=-vp[:3,:3]@eye
 vp=np.array([[scale,0,0,0],[0,scale*w/h,0,0],[0,0,1.001,-.1],[0,0,1.,0.]])@vp
 frame.clear();ctx.disable(gl.DEPTH_TEST|gl.BLEND);sky['clock']=frameNo/fps
 skydraw.render(vertices=3);ctx.enable(gl.DEPTH_TEST)
 hero['eye']=tuple(eye);ink['eye']=tuple(eye)
 hero['source']=tuple(p[9,:3]);hero['shade']=(.14,.75,1);hero['power']=float(p[9,7])*2.48;hero['reach']=3.5;hero['lift']=0
 setmat(hero,'vp',vp);solid(ground,np.eye(4))
 for j in range(1,8):
  rel=matrix(p[j]);parent=matrix(p[0])
  if j==7:parent=parent@matrix(p[4])
  solid(meshes[labels[j][9:]][0],parent@rel)
 setmat(veil,'vp',vp);veil['at']=frameNo/fps
 screen.render(mode=gl.TRIANGLE_FAN)
 for j,(m,k) in geo.items():
  if k!=126:solid(m,matrix(p[j]))
 ctx.enable(gl.BLEND);ctx.blend_func=gl.ONE,gl.ONE
 frame.depth_mask=False
 for j,(m,k) in geo.items():
  if k!=126 or not p[j,10] or p[j,7]<.001 or 'мембрана' in labels[j]:continue
  setmat(ink,'vp',vp@matrix(p[j]));m.render()
 frame.depth_mask=True
 full=np.frombuffer(frame.read(components=3,alignment=1),np.uint8).reshape(h,w,3)
 lit=cv2.subtract(full,(126,126,116,0))
 soft=cv2.resize(lit,(w//4,h//4),interpolation=cv2.INTER_AREA)
 blur=cv2.GaussianBlur(soft,(0,0),5.1)
 image=cv2.addWeighted(full,1,cv2.resize(blur,(w,h)),.99,0)
 return image[::-1].tobytes()
if samples:
 for s in samples:Image.frombytes('RGB',(w,h),render(int(s))).save('/tmp/portal'+s+'.png')
else:
 proc=sp.Popen(['ffmpeg','-y','-loglevel','error','-f','rawvideo','-pix_fmt','rgb24','-s',f'{w}x{h}','-framerate','24','-i','-','-i',str(asset/'Audio/portal.ogg'),'-af','afade=t=out:st=9.72:d=0.28','-t','10','-c:a','aac','-b:a','192k','-c:v','libx264','-pix_fmt','yuv420p','-crf','16','-preset','veryfast','-movflags','+faststart',str(Path.cwd().parent/'Adrian-Portal.mp4')],stdin=sp.PIPE)
 for i in range(length):proc.stdin.write(render(i))
 proc.stdin.close();assert proc.wait()==0
