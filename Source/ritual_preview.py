"""Offline stage for the same procedural triangles, poses and camera as in the Unity player.
Run from the project root after building Tests/StoryCheck.csproj in Release mode.
Requires numpy, scipy, Pillow, moderngl with EGL, dotnet 8 and ffmpeg.
No Unity capture or third-party footage is used."""
import json,sys,os,struct,subprocess as sp
import numpy as np
import moderngl as gl
from PIL import Image
from scipy.spatial.transform import Rotation
from pathlib import Path
samples=sys.argv[1:]
movie=not samples
fps=30
w,h=(1600,900) if movie else (1120,630)
asset=Path('Assets/Resources')
ctx=gl.create_standalone_context(backend='egl')
frame=ctx.simple_framebuffer((w,h),components=3)
frame.use()
vertheader='''#version 330
uniform mat4 vp;
uniform vec3 eye;
'''
hero=ctx.program(vertex_shader=vertheader+'''
in vec3 pos,normal,col;
in float material;
out vec3 wp,norm,tint;out float mat;
uniform mat3 rot;
uniform vec3 offset;
void main(){
 wp=rot*pos+offset;norm=rot*normal;mat=material;
 tint=col;gl_Position=vp*vec4(wp,1);
}''', fragment_shader='''#version 330
in vec3 wp,norm,tint;
in float mat;
uniform vec3 eye,source,shade;
uniform float power,reach,lift;
uniform sampler2D stone;
uniform sampler2D relief;
out vec4 color;
void main(){
 vec3 v=normalize(eye-wp);
 vec3 d=source-wp;
 vec3 l=normalize(d);
 vec3 n=normalize(norm);
 vec3 c=sqrt(clamp(tint,0.,1.));
 vec3 H=normalize(v+l);
 vec3 key=normalize(vec3(-.53,.89,.24));
 float lamp=1.-smoothstep(.0,reach,length(d));
 float metal=(abs(mat-123.)<.2||abs(mat-101.)<.2)?1.:.13;
 float glow=(abs(mat-126.)<.2||abs(mat-102.)<.2)?1.:0.;
 if(mat<0.){
  vec2 uv=wp.xz*.36;
  vec3 rocky=texture(relief,uv).xzy*2.-1.;
  n=normalize(mix(n,rocky,.73));
  c=mix(texture(stone,uv).rgb,vec3(.16,.19,.26),.29);
  c*=1.-(.93-lift*.63)*exp(-3.6*dot(wp.xz,wp.xz));
  metal=.37;
 }
 float fres=pow(1.-abs(dot(n,v)),3.);
 float spec=pow(max(0.,dot(n,H)),33.)*(.17+metal*.83);
 float keySpec=pow(max(0.,dot(n,normalize(v+key))),20.)*metal;
 vec3 base=c*(vec3(.28,.38,.57)+vec3(.52,.54,.59)*max(.0,dot(n,key)))+vec3(.47,.65,1)*(.17*fres+.41*keySpec);
 base+=shade*lamp*(spec+c*(.11+.56*max(0.,dot(n,l)))+fres*.29)*power*.76;
 base+=vec3(.11,.91,1.)*glow;
 float mist=1.-exp(-.005*pow(max(0.,length(eye-wp)-4.),2.));
 base=mix(base,vec3(.081,.141,.24),mist);
 color=vec4(base,1.);
}''')
ink=ctx.program(vertex_shader=vertheader+'''
in vec3 pos;in vec4 tint;in vec2 uv;
out vec2 st;out vec4 hue;
void main(){
 gl_Position=vp*vec4(pos,1);
 st=uv;hue=tint;hue.a*=smoothstep(.16,.53,distance(eye,pos));
}''',fragment_shader='''#version 330
in vec2 st;in vec4 hue;out vec4 color;
void main(){
 vec3 rgb=hue.rgb;
 if(st.y>2.5){color=vec4(rgb*hue.a,clamp(hue.a*2.2,0.,1.));return;}
 if(st.y<1.5){
  float d=dot(st,st);
  rgb*=exp2(-6.7*d)*clamp(2.-2.*d,0.,1.);
 }else if(st.y<2.5){
  float d=abs(st.x),aa=min(.45,.56*fwidth(st.x));
  float c=1.-smoothstep(.115-aa,.245+aa,d);
  float halo=.49*exp2(-6.*d*d)*clamp(2.-2.*d,0.,1.);
  rgb=mix(rgb,vec3(.94,.987,1),.41)*c+rgb*halo;
 }
 color=vec4(rgb*hue.a,0);
}''')
sky=ctx.program(vertex_shader='''#version 330
out vec2 p;
void main(){p=vec2((gl_VertexID<<1)&2,gl_VertexID&2)*2.-1.;gl_Position=vec4(p,0,1);}''',
fragment_shader='''#version 330
in vec2 p;out vec4 color;
uniform float dim,clock;
void main(){
 vec3 c=mix(vec3(.081,.141,.24),vec3(.016,.022,.066),smoothstep(-.12,1.,p.y));
 vec2 tile=(p*vec2(1.78,1)+vec2(.023,-.052)*clock)*11.;
 vec2 id=floor(tile);
 float q=fract(sin(dot(id,vec2(52.181,33.81)))*3904.112);
 float d=length(fract(tile)-vec2(.68*q+.14,.15+.68*fract(46.*q)));
 c+=vec3(.47,.79,1.)*exp(-d*d*1250.)*.92*pow(q,4.);
 color=vec4(mix(c,vec3(.081,.141,.24),1.-smoothstep(.11,.8,p.y)),1.);
}''')
skydraw=ctx.vertex_array(sky,[])
for i,(name,tex) in enumerate([('stone','diff'),('relief','nor_gl')]):
 img=Image.open(asset/('cobblestone_floor_01_'+tex+'.jpg')).convert("RGB")
 img.thumbnail((1536,1536))
 surf=ctx.texture(img.size,3,img.tobytes())
 surf.build_mipmaps();surf.use(i);hero[name]=i
def vao(m):
 buf=ctx.buffer(np.ascontiguousarray(m,dtype='f4').tobytes())
 return ctx.vertex_array(hero,[(buf,'3f 3f 3f 1f','pos','normal','col','material')])
items=json.loads((asset/'layout.json').read_text())['items']
actor={item['id']:item for item in items if item['group']=='Рейман'}
meshes={}
f=open(asset/'world.bytes','rb')
def num():return struct.unpack('i',f.read(4))[0]
for k in range(num()):
 data=np.fromfile(f,'<f4',num()*11).reshape(-1,11)
 parts=[]
 for j in range(num()):
  m=num()
  ids=np.fromfile(f,'<i4',num())
  if k in actor:
   v=data[ids]
   parts.append(np.column_stack([v[:,:6],v[:,8:],np.full(len(ids),m)]))
 if k in actor:
  it=actor[k]
  meshes[it['name']]=(vao(np.vstack(parts)),np.array(it['p']))
ground=vao([[i*75,-.008,j*75,0,1,0,1,1,1,-1] for i,j in [(-1,-1),(-1,1),(1,1),(1,1),(1,-1),(-1,-1)]])
buffer=ctx.buffer(reserve=32768*36,dynamic=True)
idx=np.array([0,1,2,2,3,0])+np.arange(0,32768,4)[:,None]
flow=ctx.vertex_array(ink,[(buffer,'3f 4f 2f','pos','tint','uv')],ctx.buffer(idx.astype('u2').tobytes()),index_element_size=2)
def norm(x):return x/np.linalg.norm(x)
def setmat(p,name,m):p[name].write(np.ascontiguousarray(m.T,dtype='f4').tobytes())
def rotate(v):return Rotation.from_euler('yxz',[-v[1],-v[0],-v[2]],degrees=True).inv().as_matrix()
def draw(t,stream):
 count=struct.unpack('i',stream.read(4))[0]
 data=np.frombuffer(stream.read(4*32),dtype='<f4')
 eye=data[:3];aim=data[3:6];fov=data[6]
 pose={'armL':rotate(data[7:10]),'armR':rotate(data[10:13]),'head':rotate(data[13:16])}
 pose.update(legL=rotate(data[26:29]),legR=rotate(data[29:32]))
 rise=data[16]
 z=norm(aim-eye);x=norm(np.cross([0,1,0],z));y=np.cross(z,x)
 scale=1/np.tan(fov*np.pi/360)
 vp=np.eye(4);vp[:3,:3]=[x,y,z];vp[:3,3]=-vp[:3,:3]@eye
 vp=np.array([[scale*h/w,0,0,0],[0,scale,0,0],[0,0,1.001,-.1],[0,0,1,0]])@vp
 for p in [hero,ink]:
  setmat(p,'vp',vp);p['eye']=tuple(eye)
 hero['source']=tuple(data[17:20]);hero['shade']=tuple(data[20:23]);hero['power']=data[23];hero['reach']=data[24];hero['lift']=rise
 frame.clear();ctx.disable(gl.DEPTH_TEST|gl.BLEND);sky['clock']=t
 skydraw.render(vertices=3);ctx.enable(gl.DEPTH_TEST)
 setmat(hero,'rot',np.eye(3));hero['offset']=(0,0,0);ground.render()
 for name,(mesh,base) in meshes.items():
  mat=pose.get(name,np.eye(3))
  if name=='gear':
   mat=pose['armR']
   base=meshes['armR'][1]+mat@base
  setmat(hero,'rot',mat)
  hero['offset']=tuple(base+[0,rise,0]);mesh.render()
 if count:
  ctx.enable(gl.BLEND)
  ctx.blend_func=gl.ONE,gl.ONE_MINUS_SRC_ALPHA
  frame.depth_mask=False
  buffer.write(stream.read(count*36))
  flow.render(vertices=count//4*6)
  frame.depth_mask=True
 return frame.read(components=3,alignment=1)
src=sp.Popen([os.getenv('DOTNET','dotnet'),'Tests/bin/Release/net8.0/StoryCheck.dll','--ink']+(samples or [str(fps)]),stdout=sp.PIPE)
if movie:
 encoder=sp.Popen(['ffmpeg','-loglevel','error','-y','-f','rawvideo','-s',f'{w}x{h}','-pix_fmt','rgb24','-framerate',str(fps),'-i','-','-i','Assets/Resources/Audio/ritual.ogg','-vf','vflip,scale=1280:720:flags=lanczos','-pix_fmt','yuv420p','-c:v','libx264','-threads','2','-preset','veryfast','-crf','16','-af','volume=-1.7dB','-c:a','aac','-b:a','192k','-movflags','+faststart','Eteria-Ritual.mp4'],stdin=sp.PIPE)
 for n in range(int(fps*8.4)):
  encoder.stdin.write(draw(n/fps,src.stdout))
 encoder.stdin.close()
 assert encoder.wait()==0
else:
 for stamp in samples:
  img=Image.frombytes('RGB',(w,h),draw(float(stamp),src.stdout))
  img.transpose(Image.Transpose.FLIP_TOP_BOTTOM).save('/tmp/ink'+stamp+'.png')
assert src.wait()==0
