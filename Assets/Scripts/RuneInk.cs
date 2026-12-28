using System;
using System.Runtime.InteropServices;
using V=System.Numerics.Vector3;
using static System.MathF;

namespace Eteria {
// All marks share one dynamic vertex stream. Positions are world space.
// UV.y distinguishes a line (2), a cut crystal (3), and a soft spot (-1..1).
[StructLayout(LayoutKind.Sequential, Pack=4)]
public struct InkVertex {
 public V Position, Tint;
 public float Energy, U, Kind;
 public InkVertex(V p,V color,float power,float u,float kind){
  Position=p;Tint=color;Energy=power;U=u;Kind=kind;
 }
}
public sealed partial class RuneInk {
 public const int Capacity=32768;
 public readonly InkVertex[] Vertices=new InkVertex[Capacity];
 public readonly ushort[] Indices=new ushort[Capacity*3/2];
 public int Count {get;private set;}
 public int Elements=>Count/4*6;
 public bool Clipped {get;private set;}
 public V LightAt,LightColor;
 public float Strength,Range;
 public bool Quiet;
 public float Dim;
 V eye,right,vertical;
 const float Tau=2*PI;
 static readonly V Up=V.UnitY, X=V.UnitX, Z=V.UnitZ;
 static readonly V Blue=new V(.17f,.45f,1), Ice=new V(.34f,.81f,1), Lilac=new V(.51f,.35f,1),
  Pearl=new V(.79f,.95f,1), Sea=new V(.09f,.95f,.73f), Honey=new V(1,.61f,.24f);
 static float Clip(float x)=>Max(0,Min(1,x));
 static float S(float x,float a,float b){float v=Clip((x-a)/(b-a));return v*v*(3-2*v);}
 static float Envelope(float t,float a,float b,float c,float d)=>S(t,a,b)*(1-S(t,c,d));
 static float Fract(float x)=>x-Floor(x);
 static V Rad(float a)=>new V(Cos(a),0,Sin(a));
 static V Unit(V d)=>d/Sqrt(Max(.00000001f,d.LengthSquared()));
 static float Rand(int a){
  unchecked {
   uint x=(uint)a*0x9E3779B9u+0xFEDCBA98u;
   x=(x^(x>>16))*0x7FEB352Du;x=(x^(x>>15))*0x846CA68Bu;
   return (x^(x>>16))*(1f/4294967296f);
  }
 }
 public RuneInk(){
  for(int i=0,j=0;i<Capacity;i+=4){
   Indices[j++]=(ushort)i;Indices[j++]=(ushort)(i+1);Indices[j++]=(ushort)(i+2);
   Indices[j++]=(ushort)(i+2);Indices[j++]=(ushort)(i+3);Indices[j++]=(ushort)i;
  }
 }
 public void Begin(V camera,V axis,V sky,bool muted){
  eye=camera;right=axis;vertical=sky;Quiet=muted;
  Count=0;Clipped=false;Strength=0;Dim=0;LightColor=Blue;LightAt=V.Zero;Range=1;
 }
 void Light(V at,V col,float intensity,float reach){
  if(intensity<=Strength)return;
  Strength=intensity;LightAt=at;LightColor=col;Range=reach;
 }
 void Mark(InkVertex a,InkVertex b,InkVertex c,InkVertex d){
  int i=Count;
  if(i+4>Capacity){Clipped=true;return;}
  Vertices[i]=a;Vertices[i+1]=b;Vertices[i+2]=c;Vertices[i+3]=d;Count=i+4;
 }
 void Glow(V p,float size,V c,float energy,float aspect=1){
  if(size<.0002f||energy<.001f)return;
  var u=right*size;var v=vertical*(size*aspect);
  Mark(new InkVertex(p-u-v,c,energy,-1,-1),new InkVertex(p+u-v,c,energy,1,-1),
   new InkVertex(p+u+v,c,energy,1,1),new InkVertex(p-u+v,c,energy,-1,1));
 }
 void Star(V p,float size,float power,V c){
  Glow(p,size*2.85f,c,.36f*power);
  Glow(p,size*.49f,c,power);
  Glow(p,size*.17f,Pearl,power*1.6f);
  Glow(p,size*1.93f,Ice,.86f*power,.034f);
  Glow(p,size*.039f,Pearl,.7f*power,19);
 }
 // Consecutive strokes share both edges, even through a turn.
 V last,edge;float intensity;
 void Move(V p){last=p;intensity=-1;}
 void To(V p,float width,V tint,float energy){
  V delta=p-last,view=eye-p;
  V tangent=Unit(V.Cross(delta,view));
  float w=Max(width,view.Length()*.00145f);
  float gain=energy*Min(1,width/w);
  V normal=tangent*w;
  if(intensity<0){edge=normal;intensity=gain;}
  else if(V.Dot(edge,normal)<0)normal=-normal;
  Mark(new InkVertex(last-edge,tint,intensity,-1,2),new InkVertex(last+edge,tint,intensity,1,2),
       new InkVertex(p+normal,tint,gain,1,2),new InkVertex(p-normal,tint,gain,-1,2));
  edge=normal;last=p;intensity=gain;
 }
 void Stroke(V p,V q,float w,V color,float e){Move(p);To(q,w,color,e);}
 void Hoop(V center,V a,V b,float r,float start,float sweep,float width,V color,float e,int steps=64,bool brush=false,float rise=0){
  if(e<.003f||r<.001f)return;
  Move(center+r*(a*Cos(start)+b*Sin(start)));
  for(int j=1;j<=steps;j++){
   float f=(float)j/steps,q=start+sweep*f;
   float shape=brush?Max(.016f,Sin(PI*f)*(.72f+.31f*Sin(q*3+f))):1;
   V end=center+r*(a*Cos(q)+b*Sin(q))+Up*(f*rise);
   To(end,width*shape,color,e*(brush?Min(1,shape*3.2f):1));
  }
 }
 void Ring(V center,float r,float w,V color,float e,int steps=72)=>Hoop(center,X,Z,r,0,Tau,w,color,e,steps);
 // Spark branches evolve in discrete poses, with a short overlap at each change.
 static V Jitter(int k)=>new V(Rand(k)-.5f,Rand(k+52)-.5f,Rand(k+171)-.5f);
 static V Bend(int k,float f)=>V.Lerp(Jitter(k),Jitter(k+1019),f);
 void Bolt(V a,V b,int id,float t,float width,float noise,float e,bool fork=true){
  if(e<.01f)return;
  float clock=t*(Quiet?5:12)+Rand(id);
  int k=id*1787+(int)Floor(clock)*1019;
  float blend=S(Fract(clock),.28f,1);
  V limb=a;
  Move(a);
  for(int j=1;j<=16;j++){
   float f=j/16f;
   V p=V.Lerp(a,b,f);
   if(j!=16){
    V coarse=V.Lerp(Bend(k+j/4,blend),Bend(k+j/4+1,blend),(j%4)*.25f);
    p+=noise*(coarse+.43f*Bend(k+j+8,blend))*Sin(f*PI);
   }
   if(j==7)limb=p;
   To(p,width*(1-.67f*f)*(.6f+.7f*Rand(j+id)),Ice,e);
  }
  if(fork&&!Quiet){
   V tip=limb+.23f*(b-a)+noise*Jitter(id+75);
   Bolt(limb,tip,id+413,t,width*.36f,noise*.33f,e*.71f,false);
  }
 }
 // Each rune is a sequence of nib positions on a three-by-five grid.
 static readonly string[] Signs={"magfkn","mdic","kanhme","adjlifc","nbimg","kgdbfil","namic","balhf","mjdbfig","mdcgk","kajgb","amdih","migdl","kdbcim","ghbneg","jbfmo"};
 void Sign(V center,V x,V y,int id,float w,V c,float power){
  string code=Signs[id%Signs.Length];
  for(int i=0;i<code.Length;i++){
   int pos=code[i]-'a';
   V p=center+x*(pos%3-1)+y*(2-pos/3);
   if(i==0)Move(p);
   else To(p,w*(i%2==0?.84f:1),c,power);
  }
 }
 void Script(V center,float r,int count,float spin,float size,float t,float e,bool stand){
  if(e<.003f||r<.01f)return;
  for(int i=0;i<count;i++){
   float a=spin+i*Tau/count;
   V dir=Rad(a),cross=Rad(a+PI*.5f);
   float f=(.77f+.22f*Sin(t*4.3f+i*5));
   V p=center+r*dir;
   if(stand)p+=Up*(size*.97f*Sin(t*3+i*4.3f));
   Sign(p,cross*size,(stand?Up:dir)*size,i*7+count,size*.64f,i%4==1?Ice:Blue,e*f*.81f);
   if(stand)Glow(p,size*5,Blue,.23f*e*f);
  }
 }
 void Gem(V p,float size,float t,float power){
  if(size<.0005f)return;
  var axis=Unit(Up+Rad(t*3)*.28f);
  var side=Unit(V.Cross(axis,Z));var forward=V.Cross(side,axis);
  var tip=p+axis*size*1.09f;var tail=p-axis*size*.92f;
  for(int j=0;j<6;j++){
   float a=t*3+j*Tau/6;
   var q=p+(side*Cos(a)+forward*Sin(a))*size*.45f;
   var r=p+(side*Cos(a+Tau/6)+forward*Sin(a+Tau/6))*size*.45f;
   V c=j%2==0?Ice:new V(.026f,.23f,.97f);
   Mark(new InkVertex(q,c,.32f*power,0,3),new InkVertex(tip,c,.7f*power,0,3),
        new InkVertex(r,c,.21f*power,0,3),new InkVertex(tail,c,.12f*power,0,3));
   Stroke(q,tip,size*.09f,c,power*.55f);
   Stroke(q,tail,size*.059f,c,power*.38f);
  }
  Glow(p,size*4.9f,Blue,.2f*power);
 }
}
}
