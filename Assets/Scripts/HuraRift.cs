using System;
using UnityEngine;
using UnityEngine.Rendering;
namespace Eteria {
[DefaultExecutionOrder(200)]
public sealed class HuraRift:MonoBehaviour {
 public const float OpeningSeconds=6,ClosingSeconds=1.65f;
 [Range(.8f,2.2f)]public float radius=1.55f;
 [Range(.1f,1f)]public float bloom=.43f;
 [Range(64,512)]public int portalParticles=320;
 [Range(24,160)]public int handParticles=96;
 public bool Active=>state!=0;public bool Casting=>state==1;public bool Stable=>state==2;public bool Closing=>state==3;
 public float Age=>age;
 int state;float age,closeAge,shape;Vector3 center,forward,right;Traveller caster;Camera cam;Light sun,fill,portalLight,handLight;
 float sunNormal,fillNormal;bool hdrBefore;DepthTextureMode depthBefore;
 Transform volume,lens;Material vm,lm,pm,bm;HuraBloom post;
 MaterialPropertyBlock bp,bl,br;
 readonly LineRenderer[] bolts=new LineRenderer[12];readonly LineRenderer[] rims=new LineRenderer[3];MeshRenderer ep,el,er;Mesh particlesP,particlesH;public bool Cinematic;AudioSource rumble,whisper,ones;AudioClip bass,fracture,collapse,sparks;bool initialized;
 static float S(float a,float b,float x)=>Mathf.SmoothStep(0,1,Mathf.Clamp01((x-a)/(b-a)));
 static float H(int n)=>Mathf.Repeat(Mathf.Sin(n*127.1f+31.7f)*43758.5453f,1);
 static readonly Color Violet=new Color(.54f,.06f,1f,1);
 static Material Mat(string name){var s=Resources.Load<Shader>(name);if(!s||!s.isSupported)throw new InvalidOperationException("Hura shader unsupported: "+name);return new Material(s){name=name};}
 public void Initialize(Traveller actor,Camera camera,Light daylight,Light backlight){
  if(initialized)return;bp=new MaterialPropertyBlock();bl=new MaterialPropertyBlock();br=new MaterialPropertyBlock();caster=actor;cam=camera;sun=daylight;fill=backlight;
  vm=Mat("HuraRiftVolume");lm=Mat("HuraRiftLens");pm=Mat("HuraRiftParticles");bm=Mat("HuraRiftBolt");
  volume=Primitive(PrimitiveType.Cube,"Rift volume",vm);lens=Primitive(PrimitiveType.Quad,"Rift refraction",lm);particlesP=ParticleMesh(portalParticles);particlesH=ParticleMesh(handParticles);ep=Emitter("Portal GPU swarm",particlesP);el=Emitter("Left hand GPU swarm",particlesH);er=Emitter("Right hand GPU swarm",particlesH);
  for(int i=0;i<bolts.Length;i++){var g=new GameObject("Rift arc "+i);g.transform.SetParent(transform,false);var l=g.AddComponent<LineRenderer>();l.useWorldSpace=true;l.positionCount=13;l.numCapVertices=2;l.sharedMaterial=bm;l.shadowCastingMode=ShadowCastingMode.Off;l.receiveShadows=false;l.enabled=false;bolts[i]=l;}
  for(int i=0;i<rims.Length;i++){var g=new GameObject("Fracture filament "+i);g.transform.SetParent(transform,false);var l=g.AddComponent<LineRenderer>();l.useWorldSpace=true;l.positionCount=43;l.sharedMaterial=bm;l.shadowCastingMode=ShadowCastingMode.Off;l.receiveShadows=false;l.enabled=false;l.widthCurve=new AnimationCurve(new Keyframe(0,0),new Keyframe(.13f,1),new Keyframe(.82f,1),new Keyframe(1,0));rims[i]=l;}portalLight=Lamp("Rift light",12);handLight=Lamp("Hand light",4.5f);rumble=Source();whisper=Source();ones=Source();
  rumble.clip=Sound("Rift sub bass",6,0);rumble.loop=true;whisper.clip=Sound("Rift whisper",6,1);whisper.loop=true;
  fracture=Sound("Reality fracture",1.2f,2);bass=Sound("Rift release",1.55f,3);collapse=Sound("Rift collapse",1.2f,4);sparks=Sound("Rift arc",.32f,5);
  post=cam.gameObject.AddComponent<HuraBloom>();post.Setup(Mat("HuraRiftBloom"));post.enabled=false;initialized=true;
 }
 Mesh ParticleMesh(int count){var m=new Mesh{name="GPU particle vertex IDs"};int n=count*6;var v=new Vector3[n];var idx=new int[n];for(int i=0;i<n;i++)idx[i]=i;m.vertices=v;m.SetIndices(idx,MeshTopology.Triangles,0,false);m.bounds=new Bounds(Vector3.zero,Vector3.one*25);return m;}
 MeshRenderer Emitter(string label,Mesh mesh){var g=new GameObject(label);g.transform.SetParent(transform,false);g.AddComponent<MeshFilter>().sharedMesh=mesh;var r=g.AddComponent<MeshRenderer>();r.sharedMaterial=pm;r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;r.enabled=false;return r;}
 Transform Primitive(PrimitiveType type,string label,Material m){var g=GameObject.CreatePrimitive(type);g.name=label;g.transform.SetParent(transform,false);var c=g.GetComponent<Collider>();if(c){c.enabled=false;Destroy(c);}var r=g.GetComponent<MeshRenderer>();r.sharedMaterial=m;r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;g.SetActive(false);return g.transform;}
 Light Lamp(string label,float range){var g=new GameObject(label);g.transform.SetParent(transform,false);var l=g.AddComponent<Light>();l.type=LightType.Point;l.color=Violet;l.range=range;l.intensity=0;l.shadows=LightShadows.None;l.enabled=false;return l;}
 AudioSource Source(){var a=gameObject.AddComponent<AudioSource>();a.playOnAwake=false;a.spatialBlend=1;a.rolloffMode=AudioRolloffMode.Linear;a.minDistance=1.5f;a.maxDistance=18;return a;}
 static AudioClip Sound(string name,float seconds,int mode){const int rate=32000;int count=Mathf.RoundToInt(seconds*rate);float[] data=new float[count];var rng=new System.Random(1907+mode);float low=0,mid=0,prev=0;
  for(int i=0;i<count;i++){float t=i/(float)rate,n=(float)(rng.NextDouble()*2-1);low+=.008f*(n-low);mid+=.20f*(n-mid);float edge=n-prev;prev=n;float fade=Mathf.Min(1,Mathf.Min(t/.04f,(seconds-t)/.08f)),env=Mathf.Exp(-t*(mode==3?4.2f:5.8f))*fade,val=0;
   switch(mode){case 0:val=(.22f*Mathf.Sin(2*Mathf.PI*42*t+.36f*Mathf.Sin(t*2*Mathf.PI/seconds))+.09f*Mathf.Sin(2*Mathf.PI*63*t)+low*.55f)*(.78f+.22f*Mathf.Sin(t*2*Mathf.PI/seconds))*fade;break;case 1:val=(mid-low)*.34f*(.35f+.65f*Mathf.Pow(.5f+.5f*Mathf.Sin(t*6.4f+Mathf.Sin(t*3.1f)),2))*fade;break;case 2:val=(.31f*edge+.19f*mid+.15f*Mathf.Sin(2*Mathf.PI*(220*t+75*t*t)))*env;break;case 3:val=(.43f*Mathf.Sin(2*Mathf.PI*(63*t-15*t*t))+.3f*low+.15f*mid)*env;break;case 4:val=(.38f*Mathf.Sin(2*Mathf.PI*(72*t+98*t*t))+.20f*mid+.18f*edge)*env;break;case 5:val=(.42f*edge+.16f*Mathf.Sin(t*4100))*env;break;}data[i]=Mathf.Clamp(val,-.86f,.86f);}
  var c=AudioClip.Create(name,count,1,rate,false);c.SetData(data,0);return c;}
 public bool Open(Vector3 at,Vector3 facing){if(!initialized||Active)return false;state=1;age=0;closeAge=0;shape=0;center=at;forward=Vector3.ProjectOnPlane(facing,Vector3.up).normalized;if(forward.sqrMagnitude<.1f)forward=Vector3.forward;right=Vector3.Cross(Vector3.up,forward).normalized;transform.position=center;sunNormal=sun.intensity;fillNormal=fill.intensity;hdrBefore=cam.allowHDR;depthBefore=cam.depthTextureMode;cam.allowHDR=true;cam.depthTextureMode|=DepthTextureMode.Depth;post.Gain=bloom;post.enabled=true;rumble.volume=whisper.volume=0;rumble.Play();whisper.Play();portalLight.enabled=handLight.enabled=true;return true;}
 public void Close(){if(!Active||Closing)return;state=3;closeAge=0;ones.PlayOneShot(collapse,.85f);}
 public void Clear(){if(!Active)return;state=0;volume.gameObject.SetActive(false);lens.gameObject.SetActive(false);foreach(var b in bolts)b.enabled=false;foreach(var b in rims)b.enabled=false;ep.enabled=el.enabled=er.enabled=false;portalLight.enabled=handLight.enabled=false;rumble.Stop();whisper.Stop();ones.Stop();sun.intensity=sunNormal;fill.intensity=fillNormal;cam.allowHDR=hdrBefore;cam.depthTextureMode=depthBefore;post.enabled=false;}
 Vector3 Hand(Transform arm)=>arm.TransformPoint(new Vector3(0,-.52f,.05f));
 void Pose(float s){caster.armL.localRotation=Quaternion.Euler(-67*s,31*s,-8*s);caster.armR.localRotation=Quaternion.Euler(-67*s,-31*s,8*s);caster.body.localRotation=Quaternion.Euler(-5*s,0,0);caster.head.localRotation=Quaternion.Euler(-7*s,0,0);}
 void Arc(int k,Vector3 a,Vector3 b,float weight,int seed,float bend){var l=bolts[k];l.enabled=weight>.02f;if(!l.enabled)return;for(int i=0;i<13;i++){float t=i/12f,f=Mathf.Sin(Mathf.PI*t);Vector3 off=(right*(H(seed+i*51)-.5f)+Vector3.up*(H(seed+i*89)-.5f)+forward*(H(seed+i*101)-.5f))*bend*f;l.SetPosition(i,Vector3.Lerp(a,b,t)+off);}l.startWidth=l.endWidth=.014f+.016f*weight;l.startColor=new Color(2.2f,1.68f,3.8f,weight);l.endColor=new Color(1.3f,.62f,2.6f,weight);}
 void Particles(MaterialPropertyBlock b,Vector3 at,float r,float e,float mode,int count,float spread,float contraction){
  var emitter=mode==0?ep:mode==1?el:er;emitter.enabled=e>.015f&&r>.01f;if(!emitter.enabled)return;b.SetVector("_Center",at);b.SetVector("_AxisRight",right);b.SetVector("_AxisUp",Vector3.up);b.SetVector("_AxisForward",forward);b.SetVector("_CamRight",cam.transform.right);b.SetVector("_CamUp",cam.transform.up);b.SetFloat("_Age",age);b.SetFloat("_Energy",e);b.SetFloat("_Radius",r);b.SetFloat("_Mode",mode);b.SetFloat("_Spread",spread);b.SetFloat("_Collapse",contraction);
  emitter.SetPropertyBlock(b);
 }
 void LateUpdate(){if(!Active)return;float dt=Mathf.Min(.08f,Time.unscaledDeltaTime),previous=age;age+=dt;if(state==1&&age>=6){state=2;age=6;}if(state==3){closeAge+=dt;if(closeAge>=ClosingSeconds){Clear();return;}}
  if(state!=3){if(previous<3&&age>=3)ones.PlayOneShot(fracture,.85f);if(previous<3.72f&&age>=3.72f)ones.PlayOneShot(bass,.92f);}
  float awaken=S(0,1.5f,age),accum=S(1.5f,3,age),rip=S(3,4,age),open=S(4,6,age),fade=state==3?1-S(0,ClosingSeconds,closeAge):1,gather=state==3?1-fade:0;
  float pose=state==1?S(0,.8f,age)*(1-.4f*S(5,6,age)):state==3?fade*.23f:0;if(pose>.01f)Pose(pose);
  Vector3 left=Hand(caster.armL),rh=Hand(caster.armR),middle=Vector3.Lerp(left,rh,.5f);
  float hand=state==1?S(0,.65f,age)*(1-S(3.1f,5.8f,age)):state==3?fade*.22f:0;
  Particles(bl,left,.29f+.19f*accum,hand,1,handParticles,.53f,0);Particles(br,rh,.29f+.19f*accum,hand,2,handParticles,.53f,0);
  Vector3 at=center;float energy=0,w=0,h=0,d=0;
  if(age<1.5f){shape=0;volume.gameObject.SetActive(false);lens.gameObject.SetActive(false);}
  else {if(age<3){shape=accum*.35f;energy=.8f+.5f*accum;w=.20f+.65f*accum;h=d=w;at=Vector3.Lerp(middle+forward*.45f,center,accum);}else if(age<4){shape=.36f;energy=1.3f+.55f*rip;w=.035f+.33f*rip;h=.55f+2.6f*rip;d=.22f+.4f*rip;}else{shape=.35f+.65f*open;energy=1.05f+.45f*(1-open);w=.34f+(radius*2-.34f)*open;h=3+(radius*2.27f-3)*open;d=.75f+open*.45f;}
   if(state==3){shape*=fade;energy=(1.1f+.62f*Mathf.Sin(Mathf.PI*gather))*Mathf.Max(.02f,fade);w*=Mathf.Max(.016f,fade*fade);h*=Mathf.Max(.06f,fade);d*=Mathf.Max(.03f,fade);}
   volume.gameObject.SetActive(true);volume.position=at;volume.rotation=Quaternion.LookRotation(forward);volume.localScale=new Vector3(w,h,d);vm.SetFloat("_Age",age);vm.SetFloat("_Power",energy);vm.SetFloat("_Rift",S(2.85f,3.3f,age));
   lens.gameObject.SetActive(true);lens.position=at+forward*.055f;lens.rotation=Quaternion.LookRotation(forward);lens.localScale=new Vector3(Mathf.Max(.8f,w*1.55f),Mathf.Max(.8f,h*1.45f),1);lm.SetFloat("_Age",age);lm.SetFloat("_Amount",Mathf.Clamp01(energy*.43f));lm.SetFloat("_Opening",open);lm.SetFloat("_Shock",age>=3.6f&&age<4.35f?(age-3.6f)/.75f:state==3?Mathf.Clamp01(closeAge/.7f):0);
   Particles(bp,at,Mathf.Max(.1f,radius*shape),Mathf.Min(1.2f,energy),0,portalParticles,d*1.7f,gather);}
  float flash=age>=3.65f&&age<=4.1f?Mathf.Exp(-12*(age-3.65f)):state==3?Mathf.Exp(-17*Mathf.Abs(closeAge-.78f)):0;
  portalLight.transform.position=at-forward*.25f;portalLight.color=Color.Lerp(Violet,new Color(.86f,.79f,1),flash);portalLight.intensity=(energy*1.35f+flash*3.8f)*fade;portalLight.range=7+shape*5;handLight.transform.position=middle;handLight.intensity=hand*1.25f;
  if(state==1){sun.intensity=sunNormal*(1-.58f*awaken);fill.intensity=fillNormal*(1-.48f*awaken);}else if(state==2){sun.intensity=sunNormal*.56f;fill.intensity=fillNormal*.62f;}else{sun.intensity=Mathf.Lerp(sunNormal,sunNormal*.56f,fade);fill.intensity=Mathf.Lerp(fillNormal,fillNormal*.62f,fade);}
  rumble.volume=.4f*Mathf.Max(hand,energy*.45f)*fade;whisper.volume=.23f*Mathf.Max(hand,open)*fade;
  int tick=Mathf.FloorToInt(age*23);
  for(int k=0;k<bolts.Length;k++){float r=H(tick*19+k*79);if(k<=2){Arc(k,k==0?left:rh,k==0?rh:middle+forward*.33f,hand*(r>.28f?.85f:0),tick*109+k*77,.15f);}else if(age>=3&&energy>.18f){float an=(k-3)*Mathf.PI/3+age*(.7f+.06f*k)+r*.4f,an2=an+.28f+.22f*H(tick+k*99);float reach=k>=9?(.58f+.17f*r):.43f;Vector3 a=at+right*Mathf.Cos(an)*w*.43f+Vector3.up*Mathf.Sin(an)*h*.43f,b=at+right*Mathf.Cos(an2)*w*reach+Vector3.up*Mathf.Sin(an2)*h*reach+forward*(H(tick+k*33)-.5f)*d;Arc(k,a,b,(r>.23f?1:0)*Mathf.Min(1,energy)*fade,tick*93+k*11,.11f+.07f*shape);}else bolts[k].enabled=false;}
  for(int k=0;k<rims.Length;k++){var l=rims[k];l.enabled=age>=3.7f&&energy>.16f;if(!l.enabled)continue;float start=k*2.094f+age*.17f;for(int j=0;j<43;j++){float f=j/42f,a=start+f*1.72f;float n=.42f+.022f*Mathf.Sin(a*8+age*3)+.015f*Mathf.Sin(a*23-age*2)+.009f*Mathf.Sin(a*49+age);l.SetPosition(j,at+right*Mathf.Cos(a)*w*n+Vector3.up*Mathf.Sin(a)*h*n+forward*Mathf.Sin(a*5+age)*d*.24f);}l.widthMultiplier=(.015f+.012f*Mathf.Sin(age*3+k)*Mathf.Sin(age*3+k))*fade;l.startColor=new Color(1.1f,.22f,2.6f,.9f*fade);l.endColor=new Color(2.7f,2.3f,3.3f,.85f*fade);}if(tick!=Mathf.FloorToInt(previous*23)&&H(tick+17)>.96f&&energy>.25f)ones.PlayOneShot(sparks,.25f);
  if(Cinematic){float orbit=Mathf.Lerp(49,20,S(0,6,age));if(state==2)orbit=20+9*Mathf.Sin((age-6)*.18f);Vector3 target=Vector3.Lerp(caster.root.position+Vector3.up*1.15f,center,.48f);Vector3 desired=target+Quaternion.AngleAxis(orbit,Vector3.up)*(-forward)*5.4f+Vector3.up*1.0f; if(Physics.Linecast(target,desired,out var hit,(1<<8)|(1<<9),QueryTriggerInteraction.Ignore))desired=hit.point+(target-hit.point).normalized*.28f;cam.transform.position=desired;cam.transform.LookAt(target);}if(flash>.03f&&state==1)cam.transform.position+=cam.transform.right*Mathf.Sin(age*72)*flash*.022f+cam.transform.up*Mathf.Sin(age*53)*flash*.015f;
  post.Gain=bloom*(.65f+.4f*Mathf.Min(1.5f,energy)+flash*.3f);
 }
 void OnDestroy(){if(!initialized)return;Clear();foreach(var m in new[]{vm,lm,pm,bm})if(m)Destroy(m);foreach(var a in new[]{rumble.clip,whisper.clip,bass,fracture,collapse,sparks})if(a)Destroy(a);if(particlesP)Destroy(particlesP);if(particlesH)Destroy(particlesH);if(post)Destroy(post);}
}
public sealed class HuraBloom:MonoBehaviour{Material mat;public float Gain=.4f;public void Setup(Material m){mat=m;}void OnRenderImage(RenderTexture src,RenderTexture dst){if(!mat){Graphics.Blit(src,dst);return;}int w=Mathf.Max(1,src.width/3),h=Mathf.Max(1,src.height/3);var a=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.DefaultHDR);var b=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.DefaultHDR);Graphics.Blit(src,a,mat,0);mat.SetVector("_BlurDir",new Vector2(1,0));Graphics.Blit(a,b,mat,1);mat.SetVector("_BlurDir",new Vector2(0,1));Graphics.Blit(b,a,mat,1);mat.SetTexture("_BloomTex",a);mat.SetFloat("_Gain",Gain);Graphics.Blit(src,dst,mat,2);RenderTexture.ReleaseTemporary(a);RenderTexture.ReleaseTemporary(b);}void OnDestroy(){if(mat)Destroy(mat);}}
public partial class EteriaGame {
 HuraRift huraRift;bool huraPreview;bool huraPreviewPending;
 bool HuraPortalInput(){
  if(huraPreview){if(huraPreviewPending){huraPreviewPending=false;BeginHuraRift();}if(Key(KeyCode.Escape)){huraPreview=false;if(huraRift)huraRift.Clear();sparring=false;ResetGame();menu=true;return true;}if(Held(KeyCode.Mouse1)){turn+=Input.GetAxisRaw("Mouse X")*3;tilt=Mathf.Clamp(tilt-Input.GetAxisRaw("Mouse Y")*2,-14,42);}zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*.48f,3,11);if(Key(KeyCode.P)){if(huraRift&&huraRift.Active)huraRift.Close();else BeginHuraRift();}return true;}
  bool allowed=PortalUnlocked&&leader==1&&!menu&&!paused&&!knocked&&!inAges&&!Weaving&&FieldWalk&&!atlasOpen&&rpgModal==0&&!InJournal&&threat==null;
  if(huraRift&&huraRift.Active){if(!allowed||Vector3.Distance(party[1].root.position,huraRift.transform.position)>10)huraRift.Close();if(Key(KeyCode.P))huraRift.Close();if(huraRift.Stable&&allowed&&Key(KeyCode.E)&&Vector3.Distance(party[1].root.position,huraRift.transform.position)<6){TravelHuraPortal();return true;}if(huraRift.Casting&&allowed){stride=0;dash=0;return true;}}
  else if(allowed&&Key(KeyCode.P))return BeginHuraRift();return false;
 }
 bool BeginHuraRift(){if(!huraRift){var g=new GameObject("Hura black magic");huraRift=g.AddComponent<HuraRift>();huraRift.Initialize(party[1],cam,sun,fill);}var dir=Quaternion.Euler(0,turn,0)*Vector3.forward;var at=World.Ground(side+dir.x*2.75f,z+dir.z*2.75f);if(float.IsNaN(Relief.Height(at.x,at.z))||!world.Clear(at.x,at.z)||Physics.Linecast(party[1].root.position+Vector3.up*1.1f,at+Vector3.up*1.1f,(1<<8)|(1<<9),QueryTriggerInteraction.Ignore)){notice="Хура: нужна свободная площадка";return false;}huraRift.Cinematic=huraPreview;return huraRift.Open(at+Vector3.up*1.65f,dir);}
 void HuraPreviewHUD(){Panel(24,28,615,95);GUI.Label(new Rect(45,35,580,38),"Хура · разлом реальности",copy);GUI.Label(new Rect(45,75,580,32),"P · открыть / закрыть     Esc · меню",small);} void HuraPortalHUD(){if(!PortalUnlocked||menu||atlasOpen||rpgModal!=0||InJournal||leader!=1||!FieldWalk)return;string label=huraRift&&huraRift.Stable?"E пройти · P закрыть":huraRift&&huraRift.Active?"Хура — разрыв пространства":"P  Открыть портал";Panel(760,92,482,40);GUI.Label(new Rect(776,96,459,34),label,small);}
}
}