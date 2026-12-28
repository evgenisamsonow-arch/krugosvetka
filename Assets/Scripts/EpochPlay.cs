using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 bool inAges,fromMenu,halfway,openingStory;
 float eraClock,warp,movie,homeTurn,homeTilt,homeZoom,homeFace,homeFar,homeNear,nextSheepSave;
 int gate=-1,travelGate,homeLeader;
 float[] oldCull;
 Vector2 returnPoint,sheepPoint;
 readonly string[] periods={"Будущее","XIX век","XV–XVII века","Каменный век","Перекрёсток"};
 readonly string[] shotNames={"Четыре времени","Город, который не погас","Тёплый хлеб","Дыхание дракона","До первого костра","Снова вместе"};
 bool Escorting=>log.progress[5]==3||log.progress[5]==4;
 bool Enterable=>!inAges&&!Weaving&&(menu||hike!=null&&cue=="End"||StoryWalk&&threat==null&&altitude<=0);
 Vector2 TrailGate(){
  if(z<900)return new Vector2(3.65f,36.25f);
  if(z<3000||!Profile.Ready)return new Vector2(-6,Valley.Origin+35);
  if(z>=8200)return new Vector2(1.58f,Profile.Origin+6030);
  float s=ahead<1920?59:ahead<4050?2902:4212;
  return new Vector2(Profile.Center(s)+3.82f,Profile.Origin+s);
 }
 Vector2 GateAt(int k)=>k==8?HomeGate:k>=4?DestinationGate(k-4):OriginGate(k);
 string GateName(int k)=>k==9?"Главное меню":k==8?(fromMenu?"Начать главу I":"Вернуться к сюжету"):k>=4?"Перекрёсток":periods[k];
 void RememberSheep(){
  log.sheepSaved=true;log.sheepX=sheepPoint.x;log.sheepZ=sheepPoint.y-EpochLand.Zero;
 }
 void BeginJump(int k){
  if(warp>0)return;
  openingStory=k==8&&fromMenu;travelGate=k;warp=.001f;halfway=false;epochMap=journal=false;
  audioFx.PlayOneShot(portalSound,.64f);
 }
 void CrossEpoch(){
  if(travelGate<0){
   fromMenu=menu;returnPoint=Here;homeLeader=leader;homeTurn=turn;homeTilt=tilt;homeZoom=zoom;homeFace=heading;
   homeFar=cam.farClipPlane;homeNear=cam.nearClipPlane;oldCull=cam.layerCullDistances;
   var limits=cam.layerCullDistances;limits[12]=470;cam.layerCullDistances=limits;
   BuildEpoch();menu=false;inAges=true;eraWorld.gameObject.SetActive(true);
   if(lineAir)lineAir.volume=traction.volume=0;
   if(waterSound)waterSound.volume=0;if(turbines)turbines.volume=shaftWind.volume=0;
   fireSound.volume=0;take.Pause();thunder.Stop();dome.gameObject.SetActive(false);
   ResetMagic();EnterArea(0,EpochLand.Zero-6);leader=0;
   Hint("M   Карта эпох      J   Задания      E   Войти в портал");
  }else if(travelGate==8||travelGate==9){
   if(Escorting)RememberSheep();KeepTasks();
   inAges=false;menu=fromMenu;eraWorld.gameObject.SetActive(false);
   EnterArea(returnPoint.x,returnPoint.y);leader=homeLeader;turn=homeTurn;tilt=homeTilt;zoom=homeZoom;heading=homeFace;
   cam.farClipPlane=homeFar;cam.nearClipPlane=homeNear;cam.layerCullDistances=oldCull;
   if(openingStory)Begin();
   else if(hike!=null)GuideNorth();
   take.UnPause();hintEnd=0;
  }else{
   int k=travelGate%4;
   log.Jump(k);KeepTasks();
   var target=GateAt(travelGate<4?k+4:k);
   float sign=target.y>EpochLand.Zero?1:-1;
   if(travelGate>=4)sign=-sign;
   EnterArea(target.x,target.y+sign*4.8f);turn=heading=sign>0?0:180;
   if(travelGate<4&&!Done(k+4))log.selected=k+4;
   if(log.jumps>=3&&log.progress[8]==0){log.selected=8;Hint("Мудрец ждёт на Перекрёстке. Миры начинают сливаться.");}
   else if(!Done(8))Hint("Из разлома на Перекрёсток попали вещи из другой эпохи.");
  }
  gate=-1;nearby=-1;
 }
 void WalkSheep(float dt){
  if(!Escorting)return;
  float dist=(Here-sheepPoint).magnitude;
  if(dist>2.65f&&dist<24){
   var delta=(Here-sheepPoint).normalized;
   for(int k=0;k<11;k++){
    float angle=(k%2==0?1:-1)*((k+1)/2)*.41f;
    var v=sheepPoint+new Vector2(delta.x*Mathf.Cos(angle)-delta.y*Mathf.Sin(angle),delta.y*Mathf.Cos(angle)+delta.x*Mathf.Sin(angle))*dt*6.85f;
    if(world.Clear(v.x,v.y)){sheepPoint=v;break;}
   }
   if(eraClock>nextSheepSave){RememberSheep();KeepTasks();nextSheepSave=eraClock+12;}
  }
 }
 bool EpochInput(float dt){
  if(knocked)return false;
  if(warp>0){
   warp+=dt;
   if(warp>=.81f&&!halfway){halfway=true;CrossEpoch();}
   if(warp>=1.62f)warp=0;
   return true;
  }
  if(movie>0){
   movie+=dt;
   if(movie>24||movie>1.5f&&Key(KeyCode.Escape)){movie=0;Hint("Этерия восстановлена. Путешествие можно продолжить.");}
   return true;
  }
  if(InJournal)return LogInput();
  if(!inAges){
   if(menu&&Enterable&&Key(KeyCode.B)){BeginJump(-1);return true;}
   if(TryGate())return true;
   if(StoryWalk)return LogInput();
   return false;
  }
  if(LogInput())return true;
  eraClock+=dt;
  gate=-1;
  for(int k=0;k<=8;k++)if((GateAt(k)-Here).sqrMagnitude<9){gate=k;break;}
  if(gate>=0&&(Key(KeyCode.E)||(GateAt(gate)-Here).sqrMagnitude<1.62f&&altitude>.11f)){
   BeginJump(gate);return true;
  }
  if(Key(KeyCode.B)){
   if(fromMenu)BeginJump(9);
   else if(gate==8)BeginJump(8);
   else Hint("Для возврата пройдите к центральному порталу Перекрёстка");
   return true;
  }
  if(!travelling&&Key(KeyCode.Tab))leader=(leader+1)%3;
  if(Held(KeyCode.Mouse1)){
   turn+=Input.GetAxisRaw("Mouse X")*3;
   tilt=Mathf.Clamp(tilt-Input.GetAxisRaw("Mouse Y")*2,-14,42);
  }
  zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*.48f,1.25f,9);
  var old=Here;
  for(float t=dt;t>0;t-=.0125f)Walk(Mathf.Min(t,.0125f),t==dt);
  Footfall((Here-old).magnitude);WalkSheep(dt);ArmGuard();SpellInput(dt);
  return true;
 }
 void EpochActors(float t){
  spinner.localRotation=Quaternion.Euler(0,0,14*t);
  int n=0;citizen=-1;float chatRange=3.4f;
  foreach(var h in citizens){
   var p=homes[n];float a=t*.151f+n*2.71f;n++;
   bool nearHome=(p-Here).sqrMagnitude<155*155||movie>0;
   h.root.gameObject.SetActive(nearHome);if(!nearHome)continue;
   float radius=8+n%4;
   h.root.position=Foot(p+new Vector2(Mathf.Sin(a),Mathf.Cos(a))*radius);
   h.root.rotation=Quaternion.Euler(0,a*Mathf.Rad2Deg+90,0);
   float dist=Vector3.Distance(h.root.position,World.Ground(side,z));
   if(dist<chatRange){citizen=n-1;chatRange=dist;}
   if(companion==n-1){
    var pos=World.Ground(side,z);pos.y=h.root.position.y;
    if((pos-h.root.position).sqrMagnitude>.01f)h.root.LookAt(pos);
   }
   h.Pose(t*5+n,companion==n-1?0:10,0,0,0,companion==n-1,false);
  }
  n=0;
  foreach(var d in giants){
   float a=t*.084f+n++*1.67f;
   if((d.home-Here).sqrMagnitude>255*255&&movie<=0)continue;
   d.t.position=Foot(d.home+new Vector2(Mathf.Sin(a),Mathf.Cos(a))*14);
   d.t.rotation=Quaternion.Euler(0,a*Mathf.Rad2Deg+90,0);
   var frames=d.model.clips[1];int f=Mathf.FloorToInt(t*14+n*2)%frames.Length;
   if(d.frame==f)continue;
   d.frame=f;d.mesh.vertices=frames[f];d.mesh.RecalculateNormals();d.mesh.RecalculateBounds();
  }
  ancientDragon.Find("wing1").localRotation=Quaternion.Euler(0,17,8+7*Mathf.Sin(t));
  ancientDragon.Find("wing-1").localRotation=Quaternion.Euler(0,-17,-8-7*Mathf.Sin(t));
  if(log.progress[5]<3)sheepPoint=AgePoint(-733,723);
  if(log.progress[5]>=5)sheepPoint=AgePoint(-197,486);
  flockLeader.position=Foot(sheepPoint)+Vector3.up*.061f*Mathf.Abs(Mathf.Sin(5*t));
  if(Escorting)flockLeader.rotation=Quaternion.Euler(0,Mathf.Atan2(side-sheepPoint.x,z-sheepPoint.y)*Mathf.Rad2Deg,0);
  engine.gameObject.SetActive(log.progress[8]>=3);
  float target=log.progress[8]==3?Mathf.Clamp01((Time.unscaledTime-spellStamp)*.7f):1;
  engine.localScale=Vector3.one*Mathf.SmoothStep(.04f,1,target);
 }
 void Echoes(){
  if(!eraWorld&&log.visits!=0&&!Done(8)&&StoryWalk){
   MakeEchoes();
  }
  if(!roadEcho[0])return;
  for(int k=0;k<4;k++){
   bool bleed=!Done(8)&&(log.visits&(1<<k))!=0;
   if(intrusions[k])intrusions[k].gameObject.SetActive(bleed);
   bool show=bleed&&!inAges&&StoryWalk&&((hike==null&&four==null&&z<292)||(hike!=null&&hike.Chapter<=7&&(ahead<1700||ahead>4135&&ahead<4920)));
   var t=roadEcho[k];t.gameObject.SetActive(show);
   if(show){
    float d=hike==null?63+k*47:ahead<1700?157+k*319:4180+k*182;
    float x=(hike==null?0:Profile.Center(d))+(k%2==0?1:-1)*(hike==null?5.6f:9);
    t.position=World.Ground(x,hike==null?d:Profile.Origin+d);
   }
  }
 }
 void EpochInk(){
  if(Tuning||Time.unscaledTime-spellStamp<1.35f){
   bool usingLens=Tuning?CharacterRole.Performer(TaskAt(modal).action)==CharacterRole.Hura:deviceStamp;
   if(usingLens)party[1].armR.localRotation=Quaternion.Euler(-52,0,9);
   else{
    var adrian=party[2];
    adrian.armL.localRotation=Quaternion.Euler(-88,0,-13);
    adrian.armR.localRotation=Quaternion.Euler(-88,0,13);
    if(Tuning)ink.Globe(Num(Hands(adrian)),Time.unscaledTime,.4f+aligned*.2f);
   }
  }
  if(Time.unscaledTime-spellStamp<1.35f){
   if(deviceStamp)ink.LensBeam(Num(lensGrip.position),Num(spellGoal),Time.unscaledTime-spellStamp);
   else ink.Globe(Num(spellGoal),Time.unscaledTime,.72f);
  }
  if(!inAges){
   if(StoryWalk&&(TrailGate()-Here).sqrMagnitude<80*80)ink.Rift(Num(Foot(TrailGate())),Time.time,4,warp);
   return;
  }
  for(int k=0;k<9;k++)if((GateAt(k)-Here).sqrMagnitude<108*108)
   ink.Rift(Num(Foot(GateAt(k))),Time.time,k==8?4:k%4,gate==k?warp:0);
  foreach(var p in fires)if((cam.transform.position-p).sqrMagnitude<135*135)ink.Pyre(Num(p),Time.time+p.x);
  if((cam.transform.position-coil.position).sqrMagnitude<146*146&&(log.progress[8]>=3||movie>0)){
   var p=coil.position+V(0,1.89f,3);
   ink.Rift(Num(p-Vector3.up*1.81f),Time.time*2,4,movie>0?.6f:0);
   ink.Globe(Num(p),Time.time,1);
  }
  if(!Done(8)&&log.jumps>0&&Mathf.Abs(z-EpochLand.Zero)<120&&Mathf.Abs(side)<120)
   for(int k=0;k<4;k++)if(intrusions[k].gameObject.activeSelf)ink.Globe(Num(intrusions[k].position+Vector3.up*2.7f),Time.time,.79f);
 }
 int MovieShot=>Mathf.Min(5,(int)(movie/4));
 void EpochView(){
  float t=eraClock+movie;
  var ground=World.Ground(side,z);
  float d=z-EpochLand.Zero;
  float factor=Mathf.Clamp01(Mathf.Min(Mathf.Abs(side),Mathf.Abs(d))/220);
  int region=EpochLand.Quarter(side,d);
  Sky(false,region==1?.39f*factor:0,region==2?.52f*factor:0);
  Shader.SetGlobalFloat("_Dusk",0);Shader.SetGlobalFloat("_Still",0);Shader.SetGlobalFloat("_Flatten",0);
  Shader.SetGlobalColor("_Day",region==0?Color.Lerp(Color.white,new Color(.79f,.73f,.69f),factor):Color.white);
  RenderSettings.fog=!direct;RenderSettings.fogDensity=.00296f;
  cam.nearClipPlane=.09f;cam.farClipPlane=1320;
  if(region==0){Shader.SetGlobalFloat("_Storm",factor);sun.intensity*=1-.29f*factor;}
  EpochActors(t);
  for(int i=0;i<3;i++){
   var h=party[i];int slot=(i-leader+3)%3;
   h.root.gameObject.SetActive(true);h.armR.Find("gear").gameObject.SetActive(i==0);
   h.root.position=slot==0?ground+Vector3.up*altitude:Foot(escorts[slot]);h.root.rotation=Quaternion.Euler(0,heading,0);
   h.Pose(phase+i,InJournal||movie>0?0:slot==0?stride:locomotion[slot],slot==0?crouch:0,slot==0?altitude:0,
    slot==0&&i==CharacterRole.Reyman?SwingPose:0,false,false);
   Shader.SetGlobalVector(i==0?"_FeetA":i==1?"_FeetB":"_FeetC",h.root.position);
  }
  var eye=Vector3.zero;var aim=eye;
  Orbit(ground,ref eye,ref aim);
  if(movie>0){
   int k=MovieShot;
   aim=k==0?coil.position+V(0,2.15f,3):k==1?fires[fires.Count-1]+Vector3.up*1.4f:k==2?spinner.position:
    k==3?ancientDragon.position+Vector3.up*3:k==4?giants[0].t.position+Vector3.up*2:ground+Vector3.up*1.3f;
   float a=Mathf.Repeat(movie,4)*.17f-.34f;
   eye=aim+Quaternion.Euler(0,a*Mathf.Rad2Deg,0)*(k==5?V(2,1.21f,5.7f):k==2?V(3,5,22):V(4,4,-17));
  }
  cam.fieldOfView=movie>0?49:60;cam.transform.position=eye;cam.transform.LookAt(aim);
  fill.transform.rotation=cam.transform.rotation;DrawInk(false,ground);
 }
 void TimeLens(){
  if(warp<=0)return;
  float alpha=Mathf.Sin(Mathf.PI*warp/1.62f);
  cam.fieldOfView=Mathf.Lerp(cam.fieldOfView,subdued?73:96,alpha);
  if(!subdued)cam.transform.Rotate(0,0,alpha*alpha*14);
 }
}
}
