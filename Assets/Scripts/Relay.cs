using UnityEngine;

namespace Eteria {
public partial class EteriaGame {
 AudioSource turbines,shaftWind;
 AudioClip sensor,passSound,powerOn,hinge,gravel;
 Light consoleLight,shaftLight;
 float fallTime;
 static Vector3 Station(float dx,float h,float d)=>V(dx,4+h,Profile.Origin+5080+d);
 static Vector3 Beam(float dx,float h,float d)=>V(dx,4+h,Profile.Origin+4104+d);
 static Light LampRelay(Transform root,Vector3 pos,Color tint,float radius){
  var lamp=new GameObject("Кольцо • свет").AddComponent<Light>();
  lamp.transform.SetParent(root,false);lamp.transform.position=pos;
  lamp.type=LightType.Point;lamp.shadows=LightShadows.None;lamp.color=tint;
  lamp.range=radius;lamp.intensity=0;return lamp;
 }
 void LoadRelay(bool on){
  reach.SwitchBasin(world,on);
  if(on&&turbines==null){
   turbines=TrackAudio("turbines",true);shaftWind=TrackAudio("downdraft",true);
   sensor=Sample("gimbal");passSound=Sample("two_tones");powerOn=Sample("terminal");
   hinge=Sample("grille");gravel=Sample("scree");
   consoleLight=LampRelay(reach.basin,Station(0,3.43f,-.88f),new Color(1,.531f,.21f),14);
   shaftLight=LampRelay(reach.basin,Station(0,1.89f,15.41f),new Color(.22f,.74f,1),11);
  }
  if(turbines){turbines.volume=shaftWind.volume=0;}
  fallTime=0;
 }
 void FallbackRelay(ref float s,ref float x){
  if(beat.at>=5093){s=5076;x=0;}
  else if(beat.at>=5069){s=5064;x=0;}
  else if(beat.at==4988){s=4962;x=0;}
  else if(beat.at==5054){s=4996;x=0;}
 }
 void GuideRelay(){
  float s=ahead;
  float next=Mathf.Min(beat.at,s+(s>=4107&&s<4988?4:12));
  float x=s>=4107&&s<4988?Profile.Center(next):Profile.Guide(s,side,next);
  if(beat.at==4099&&next>=4099)x=0;
  if(beat.at>=4957&&next>=4957)x=0;
  if(beat.at==4988&&s<4980){x=0;next=Mathf.Min(4980,s+8);}
  if(s>=4980&&s<5050&&Mathf.Abs(side)>14){next=Mathf.Min(s+7,5048);x=0;}
  if(beat.at==5093){
   float d=side<0?-1:1;
   if(s<5082){x=3.05f*d;next=s<5078?5078:5083;}
   else{x=0;next=5093;}
  }
  destination=new Vector2(x,Profile.Origin+next);
 }
 static bool MovedDuringScan()=>Held(KeyCode.W)||Held(KeyCode.S)||Held(KeyCode.A)||Held(KeyCode.D)
  ||Held(KeyCode.LeftArrow)||Held(KeyCode.RightArrow)||Held(KeyCode.UpArrow)||Held(KeyCode.DownArrow)
  ||Held(KeyCode.Space)||Held(KeyCode.Q)||Held(KeyCode.C);
 void RelayCue(){
  if(paragraph==50)leader=0;
  if(cue=="LockOn"){leader=0;audioFx.PlayOneShot(sensor,.95f);}
  if(cue=="Accepted"){take.clip=passSound;take.Play();}
  if(cue=="OverFx")audioFx.PlayOneShot(gravel,.67f);
  if(cue=="Go"&&beat.at==4460)OpenGates();
  if(cue=="EnterFx")audioFx.PlayOneShot(cloth,.77f);
  if(cue=="LightFx")audioFx.PlayOneShot(tones[2],.73f);
  if(cue=="Boot"){take.clip=powerOn;take.Play();}
  if(cue=="PlanFx")audioFx.PlayOneShot(cloth);
  if(cue=="Grate"){take.clip=hinge;take.Play();}
  if(cue=="Go"&&beat.at==4460){leader=0;RequireOpenLeg(0,Profile.Origin+4109);}
  if(cue=="Go"&&beat.at==5054)leader=0;
  if(cue=="Read"&&paragraph==60){leader=0;RequireOpenLeg(0,Profile.Origin+5064);}
  if(cue=="Go"&&beat.at==5093){leader=0;RequireOpenLeg(0,Profile.Origin+5076);}
 }
 void RelayPose(int i,ref Vector3 p,ref float yaw,ref float gait,ref float duck){
  if(hike.Walking)return;
  float rank=i==0?0:i==2?1:2;
  if((paragraph>=52&&paragraph<=57)||cue=="Over"||cue=="OverFx"){
   float dx=i==0?.13f:i==1?-1.69f:1.43f;
   float offset=i==0?-4.41f:i==1?-4.8f:-5.14f;
   float afraid=i==1&&!hike.Unlocked?Ramp(timeInStep,0,.84f):0;
   if(i==1&&cue!="LockOn"&&!hike.Unlocked)afraid=1;
   p=Beam(dx-afraid*.28f,.025f,offset);yaw=-dx*13;
   duck=afraid*.48f;
   if(cue=="OverFx"){
    float a=Ramp(fx,rank*.17f,.65f+rank*.17f);
    float u=Mathf.Lerp(offset,5-rank*1.12f,a);
    float hop=Mathf.Max(0,1-(u/2.06f)*(u/2.06f));
    p=Beam(dx,.025f+1.42f*hop,u);gait=23*Mathf.Sin(a*Mathf.PI);yaw=0;
   }
  }else if(cue=="Enter"||cue=="EnterFx"){
   float a=cue=="Enter"?0:Ramp(fx,rank*.19f,.601f+rank*.19f);
   float d=Mathf.Lerp(-25.71f-rank,-16.1f-rank*1.27f,a);
   p=Station((i==1?-1.2f:i==2?1.21f:0)*Ramp(Mathf.Abs(d+22),1,3.25f),.025f,d);
   yaw=48*(1-Ramp(Mathf.Abs(d+22),.4f,1.85f));gait=17*Mathf.Sin(a*Mathf.PI);
  }else if(paragraph>=62&&paragraph<75){
   float dx=i==0?-.27f:i==1?-1.73f:1.47f;
   p=Station(dx,.025f,i==0?-2.56f:-1.91f);yaw=-dx*24;
   if(i==0&&paragraph>=66&&paragraph<=69)duck=.56f;
   if(i==1&&paragraph==70)duck=.16f;
  }else if(paragraph==75){
   p=Station(i==0?0:i==1?-1.17f:1.25f,.025f,i==0?13.86f:12.28f);yaw=0;
  }
 }
 void RelayHands(){
  if(!hike.Walking&&paragraph==53)party[1].armR.localRotation=Quaternion.Euler(-26,0,14);
  if(cue=="TraceFx"){
   party[2].armR.localRotation=Quaternion.Euler(-79,12,-23+42*fx);
   party[2].head.localRotation=Quaternion.Euler(21,26*fx-12,0);
  }
  if(paragraph==70)party[1].armL.localRotation=Quaternion.Euler(-26,0,-19);
  if(paragraph==72&&cue!="Plan"){
   party[0].armL.localRotation=Quaternion.Euler(-62,0,-16);
   party[0].armR.localRotation=Quaternion.Euler(-62,0,16);
  }
  orbLevel=cue=="LightFx"?Ramp(fx,0,.55f):
   (paragraph==64&&cue=="Read"||paragraph>=65&&paragraph<=72)?1:
   cue=="Grate"?1-Ramp(fx,0,.25f):0;
 }
 void ViewRelay(){
  float inside=1-Ramp(Vector2.Distance(Here,new Vector2(0,Profile.Origin+5080)),20.6f,22.71f);
  if(cue=="EnterFx")inside=Ramp(fx,.12f,.53f);
  float vol=paused||overview?.12f:cue=="Read"?.61f:1;
  float shaftOpen=cue=="Grate"?Ramp(fx,.21f,.96f):paragraph>=73?1:0;
  float signal=hike.Unlocked?1:cue=="Accepted"?Ramp(fx,.47f,.93f):0;
  turbines.volume=vol*(.04f+.48f*inside)*Ramp(ahead,4975,5050);
  shaftWind.volume=vol*shaftOpen*Ramp(ahead,5072,5096)*.49f;
  gale.volume=vol*.3f*(1-inside);boughs.volume=0;
  if(hike.Walking&&!overview&&!paused&&stride>0&&ahead<4110&&travelClock>fallTime){
   audioFx.PlayOneShot(gravel,.29f);fallTime=travelClock+3.6f+Mathf.Sin(travelClock)*.76f;
  }
  float sunMix=1-.76f*inside;
  cam.farClipPlane=inside>.95f?100:Mathf.Lerp(2700,1940,Ramp(ahead,3090,3600));
  cam.nearClipPlane=.09f;
  float slope=Ramp(ahead,3050,3590);
  sun.intensity=Mathf.Lerp(.77f,.82f,slope)*sunMix;
  fill.intensity=Mathf.Lerp(.245f,.23f,slope)+.07f*inside;
  sun.transform.rotation=Quaternion.Slerp(Quaternion.Euler(58,-24,0),Quaternion.Euler(28,117,0),slope);
  RenderSettings.fogColor=Color.Lerp(new Color(.535f,.586f,.603f),new Color(.054f,.085f,.105f),inside);
  RenderSettings.fogDensity=Mathf.Lerp(Mathf.Lerp(.0004f,.00139f,Ramp(ahead,3090,3600)),.012f,inside);
  Shader.SetGlobalFloat("_Night",inside*.41f);

  RenderSettings.ambientSkyColor=Color.Lerp(new Color(.63f,.69f,.74f),new Color(.48f,.56f,.63f),inside);
  RenderSettings.ambientEquatorColor=RenderSettings.ambientSkyColor*.76f;
  RenderSettings.ambientGroundColor=RenderSettings.ambientSkyColor*.51f;
  consoleLight.intensity=direct?0:3.2f+.16f*Mathf.Cos(travelClock*1.7f);
  shaftLight.intensity=direct?0:1.1f+shaftOpen*2.61f;
  RenderSettings.fogColor=Color.Lerp(new Color(.461f,.497f,.536f),RenderSettings.fogColor,slope);
  cam.backgroundColor=RenderSettings.fogColor;
  Shader.SetGlobalColor("_Day",Color.Lerp(Color.white,Color.Lerp(new Color(.92f,.93f,.96f),new Color(.79f,.85f,.91f),inside),slope));
  reach.caseGlow.enabled=false;
  reach["grille"].position=Station(.028f*Mathf.Sin(timeInStep*54)*Mathf.Sin(shaftOpen*Mathf.PI),shaftOpen*3.62f,16.1f);
  var bot=reach["sentinel"];var eye=reach["optic"];
  float lockOn=cue=="LockOn"?Ramp(fx,.05f,.69f):paragraph>=52&&!hike.Walking||hike.Unlocked?1:0;
  float pitch=-12.5f*lockOn-32.6f*signal;
  // The drone powers off and settles onto the cables by the beam.
  bot.position=Beam(8.8f*signal,2.86f-1.12f*signal,-.16f);
  bot.rotation=Quaternion.Euler(-17*signal,0,-7*signal);
  eye.position=bot.TransformPoint(V(0,-.01f,-.7f));eye.rotation=Quaternion.Euler(pitch,49-49*lockOn,-6*signal);
  if(paragraph==72&&cue!="Plan"){
   var sheet=reach["chart"];var reiman=party[0].root;
   sheet.gameObject.SetActive(true);sheet.position=reiman.TransformPoint(V(0,1.139f,.56f));
   sheet.rotation=reiman.rotation*Quaternion.Euler(-28,0,0);
   sheet.localScale=Vector3.one*(cue=="PlanFx"?Ramp(fx,.12f,.87f):1);
  }
 }
 void RelayCamera(ref Vector3 eye,ref Vector3 aim,ref float lens){
  if(hike.Walking)return;
  if(paragraph==50||paragraph==58)return;
  if(cue=="LockOn"||paragraph==52){
   aim=reach["optic"].position;eye=aim+V(-1.64f,.36f,-3.18f);lens=46;
  }else if(cue=="Still"||cue=="Accepted"||paragraph>=53&&paragraph<=57){
   aim=Beam(.13f,1.72f,-3.8f);eye=Beam(3.36f,2.38f,-.51f);lens=60;
   if(cue=="Accepted"&&fx>.5f){aim=reach["sentinel"].position;eye=Beam(-1.65f,2.53f,-3.28f);lens=52;}
  }else if(cue=="Over"||cue=="OverFx"){
   eye=Beam(-4.16f,3.56f,-1.54f);aim=Beam(.32f,1.21f,0);lens=66;
  }else if(paragraph==59){
   eye=Station(-3.8f,1.79f,-29);aim=Station(0,1.44f,-22);lens=46;
  }else if(paragraph==60){
   eye=Station(3.2f,1.76f,-18.1f);aim=Station(0,1.13f,-21.4f);lens=68;
  }else if(paragraph==61){
   eye=Station(-4,4.64f,-13);aim=Station(.21f,1.94f,1.86f);lens=64;
  }else if(paragraph>=62&&paragraph<=72){
   eye=Station(3.14f,2.66f,-5.3f);aim=Station(.05f,2.14f,.11f);lens=52;
   if(paragraph>=65&&paragraph<=69){
    eye=Station(.58f,2.98f,-1.82f);aim=Station(0,1.29f,-.26f);lens=57;
   }else if(paragraph==72&&cue!="Plan"){
    aim=reach["chart"].position;eye=aim+V(.62f,.85f,.38f);lens=48;
   }
  }else if(paragraph>=73){
   eye=Station(3.13f,2.29f,10.46f);aim=Station(0,1.47f,16.93f);lens=57;
  }
 }
 void RelayInk(){
  if(ahead>=4130&&ahead<4970)ink.Ash(Num(World.Ground(side,z)),travelClock);
  else if(ahead<4130)ink.Debris(Num(World.Ground(side,z)),travelClock,stride>0&&hike.Walking);
  if(ahead>4030&&ahead<4155){
   var eye=reach["optic"];
   if(!hike.Unlocked&&(cue!="Accepted"||fx<.48f)){
    ink.Optic(Num(eye.TransformPoint(V(0,0,-.218f))),Num(party[0].root.TransformPoint(V(0,1.33f,.26f))),travelClock,paragraph>=52&&!hike.Walking);
   }
   if(cue=="Still"||cue=="Accepted")foreach(var t in party){
    float power=cue=="Still"?fx:1-Ramp(fx,.16f,.69f);
    ink.Token(Num(t.root.TransformPoint(V(0,1.267f,.313f))),power,travelClock);
   }
  }
  if(ahead>5032){
   ink.Worlds(Num(Station(0,2.91f,.57f)),travelClock);
   ink.Readout(Num(Station(0,1.321f,-.303f)),travelClock,cue=="Boot"?fx:hike.Circuit?1:0);
   if(orbLevel>0){
    var end=Station(0,1.39f,-.45f);
    ink.Globe(Num(mote),travelClock,orbLevel);
    if(cue=="LightFx")ink.LensBeam(Num(mote),Num(end),timeInStep-.91f);
   }
   if(paragraph==72&&cue!="Plan"){
    var sheet=reach["chart"];
    ink.MapNode(Num(sheet.TransformPoint(V(.179f,.023f,.083f))),travelClock);
   }
   if(paragraph>=73)ink.Vent(Num(Station(0,.45f,16.62f)),travelClock,cue=="Grate"?fx:1);
  }
 }
}
}
