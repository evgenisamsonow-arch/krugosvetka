using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Eteria {
 public partial class EteriaGame {
  Transform openWorldGround;
  bool openMap;
  float openDay=1;
  Vector2 openGoal;
  string openGoalText="";
  bool openWalkToV;
  // These meshes have disjoint horizontal footprints. A tile owns exactly one support collider.
  void BuildGroundTile(string label,float x0,float z0,int nx,int nz,float dx,float dz,Func<float,float,float> height,bool strip=false, bool north=false){
   int n=(nx+1)*(nz+1),k=0;
   var vv=new Vector3[n];var uv=new Vector2[n];var col=new Color32[n];var ix=new int[nx*nz*6];int f=0;
   for(int j=0;j<=nz;j++)for(int i=0;i<=nx;i++){
    float z=z0+j*dz,u=x0+i*dx;
    float x=strip?ElevenLand.OuterCenter(z)+u*ElevenLand.OuterWidth(z):u;
    float y=height(x,z);
    vv[k]=new Vector3(x,y,z);uv[k]=new Vector2(x,z)*.14f;
    Color tint=new Color(.33f,.39f,.25f);
    if(north){
     int r=ElevenLand.Area(x,z);float a=x-ElevenLand.OriginX(r),b=z-ElevenLand.OriginZ(r);
         {
      Color regional=r==1?new Color(.74f,.77f,.71f):r==2?new Color(.30f,.49f,.25f):r==3?new Color(.63f,.58f,.44f):r==4?new Color(.45f,.54f,.58f):r==5?new Color(.43f,.44f,.45f):tint;
      float blend=1-Mathf.SmoothStep(0,1,Mathf.Sqrt(a*a+b*b)/210f);
      tint=Color.Lerp(tint,regional,blend);
      if(r==1&&Mathf.Abs(a)<34&&Mathf.Abs(b)<24&&y<ElevenLand.SiteY(1)-.3f)tint=Color.Lerp(tint,new Color(.38f,.43f,.47f),.7f);
     }
     // A visible gravel road over the shared terrain; no invisible corridor.
     float path=NorthRoadDistance(x,z);
     tint=Color.Lerp(tint,new Color(.60f,.55f,.41f),Mathf.Clamp01((5.3f-path)*.30f)*.8f);
    }else{
     float mid=strip?ElevenLand.OuterCenter(z):0;
     tint=Color.Lerp(tint,new Color(.54f,.48f,.34f),Mathf.Clamp01((6-PathMargin(x,z,mid))*.32f)*.86f);
    }
    float q=.82f+.27f*Mathf.PerlinNoise(x*.025f+12,z*.023f+22);
    col[k]=north?tint*q:tint*tint*q;k++;
    if(i<nx&&j<nz){
     int a=j*(nx+1)+i,b=a+nx+1;
     ix[f++]=a;ix[f++]=b;ix[f++]=a+1;ix[f++]=b;ix[f++]=b+1;ix[f++]=a+1;
    }
   }
   var mesh=new Mesh{name=label,indexFormat=IndexFormat.UInt32,vertices=vv,uv=uv,colors32=col,triangles=ix};
   mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
   var o=Surface(label,openWorldGround,mesh,153,8);if(north)o.GetComponent<MeshRenderer>().sharedMaterial=NorthGroundMaterial();
   o.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh;
  }
  float NorthRoadDistance(float x,float z){
   var points=ElevenLand.NorthRoad;Vector2 p=new Vector2(x,z);
   float best=10000;
   for(int i=1;i<points.Length;i++){
    Vector2 a=new Vector2(points[i-1].x,points[i-1].z),b=new Vector2(points[i].x,points[i].z),d=b-a;
    float t=Mathf.Clamp01(Vector2.Dot(p-a,d)/Mathf.Max(.0001f,d.sqrMagnitude));
    best=Mathf.Min(best,(p-(a+d*t)).sqrMagnitude);
   }
   return Mathf.Sqrt(best);
  }
  void GridRegion(string label,float xmin,float xmax,float zmin,float zmax,float step,Func<float,float,float> h,bool north=false){
   const int tile=32;
   int xcount=Mathf.RoundToInt((xmax-xmin)/step),zcount=Mathf.RoundToInt((zmax-zmin)/step);
   for(int i=0;i<xcount;i+=tile)for(int j=0;j<zcount;j+=tile)
    BuildGroundTile(label,xmin+i*step,zmin+j*step,Mathf.Min(tile,xcount-i),Mathf.Min(tile,zcount-j),step,step,h,false,north);
  }
  // A public overland connection around the old isolated relay/tunnel/perron meshes.
  // These banks do not replace the existing floors or passages.
  float ConnectorFloor(float x,float z){
   if(z<8240)return 4;
   if(z<8394)return 4*(1-Mathf.SmoothStep(0,1,(z-8238)/156));
   if(z<11100)return 0;
   return Mathf.Lerp(0,ElevenLand.RidgeBase(x,11484),Mathf.SmoothStep(0,1,(z-11100)/384));
  }
  // The rail bed in crossing.bytes has a bottom at -1.885 and a crown at -1.123.
  // Two independent support surfaces: track below, walkable tunnel roof above.
  float RailBank(float x,float z){
   float y=ConnectorFloor(x,z);
   float approach=Mathf.SmoothStep(0,1,(z-10222)/18)*Mathf.SmoothStep(0,1,(11440-z)/60);
   float blend=x<0?Mathf.InverseLerp(-36,-4,x):Mathf.InverseLerp(47,18,x);
   return Mathf.Lerp(y,10.08f,approach*Mathf.SmoothStep(0,1,blend));
  }
  float RailBed(float x,float z){
   float baseY=-1.885f;
   if(z<=11400)return baseY;
   // Match the exposed hillside, not the station deck sitting above the cut.
   float ground=ElevenLand.RidgeRaw(x,11484);
   return Mathf.Lerp(baseY,Mathf.Min(baseY,ground),Mathf.SmoothStep(0,1,(z-11400)/84));
  }
  void MakeRailTerrain(){
   // Native platform spans x -19.395..3.395 and 9.7..22.3. The gap carries the rail.
   BuildGroundTile("Западный откос перрона",-100,10060,40,81,80.605f/40,2,ConnectorFloor);
   BuildGroundTile("Восточный откос перрона",22.3f,10060,39,81,77.7f/39,2,ConnectorFloor);
   BuildGroundTile("Путевое основание под перроном",3.395f,10060,4,81,6.305f/4,2,RailBed);
   GridRegion("Западный берег магнитного пути",-100,-4,10222,11484,2,RailBank);
   GridRegion("Восточный берег магнитного пути",18,100,10222,11484,2,RailBank);
   GridRegion("Путевое основание под рельсами",-4,18,10222,11484,2,RailBed);
   GridRegion("Свод магнитной линии",-4,18,10240,11380,2,(x,z)=>10.08f);
   // Only the last metre beyond the platform needs a transition to the two banks.
   BuildGroundTile("Северная кромка перрона",-19.395f,10221,8,1,15.395f/8,1,ConnectorFloor);
   BuildGroundTile("Северная кромка перрона",18,10221,3,1,4.3f/3,1,ConnectorFloor);
  }
  void MakeOldConnectors(){
   GridRegion("Подход к сервисному тоннелю",-94,94,8240,8400,2,ConnectorFloor);
   GridRegion("Земля над сервисным тоннелем",-26,26,8400,8702,2,ConnectorFloor);
   GridRegion("Западная набережная сервисного тоннеля",-100,-26,8400,8702,2,ConnectorFloor);
   GridRegion("Восточная набережная сервисного тоннеля",26,100,8400,8702,2,ConnectorFloor);
   GridRegion("Открытая равнина у перрона",-100,100,8702,9000,2,ConnectorFloor);
   GridRegion("Западный берег вдоль пути",-100,-4,9000,10060,2,ConnectorFloor);
   GridRegion("Восточный берег вдоль пути",4,100,9000,10060,2,ConnectorFloor);
   MakeRailTerrain();
   // Physical branching road between the open coastal land and the old northern trail.
   for(int k=0;k<3;k++){
    float zz=k==0?3600:k==1?6900:9160;
    float left=ElevenLand.OuterCenter(zz)+ElevenLand.OuterWidth(zz);
    float right=k==2?-100:Profile.Center(zz-3000)-Profile.Width(zz-3000);
    float y0=ElevenLand.OuterRaw(left,zz);
    float y1=k==2?0:Profile.Height(right+.18f,zz-3000);
    if(float.IsNaN(y1))y1=4;
    Func<float,float,float> q=(x,z)=>Mathf.Lerp(y0,y1,Mathf.SmoothStep(0,1,(x-left)/(right-left)));
    int n=Mathf.Max(1,Mathf.RoundToInt((right-left)/4));
    BuildGroundTile("Поперечная открытая дорога",left,zz-12,n,6,(right-left)/n,4,q);
   }
  }
  void MakeConnectedLand(){
   if(openWorldGround)return;
   openWorldGround=Node("Цельная земля — открытая Этерия",world.map,Vector3.zero);
   float y=Profile.Height(Profile.Center(3),3);
   if(!float.IsNaN(y))ElevenLand.ValleyEndHeight=y;
   GridRegion("Северное открытое плато",ElevenLand.NorthMinX,ElevenLand.NorthMaxX,ElevenLand.NorthMinZ,ElevenLand.NorthMaxZ,2,ElevenLand.NorthRaw,true);
   GridRegion("Южное плато и ответвления",-820,90,ElevenLand.ValleyStart,ElevenLand.CoastJoin,2,ElevenLand.SouthRaw);
   GridRegion("Дорога от деревень к Черному водопаду",-90,90,ElevenLand.CoastJoin,ElevenLand.ValleyEnd,2,ElevenLand.ValleyLink);
   // A coastal land route joins the old northern railway and the other side of the Bridge.
   // Wide terrain with hills and a usable road, not a teleport or a thin boxed tunnel.
   for(float z=ElevenLand.CoastJoin;z<ElevenLand.OuterEnd;z+=128){
    int nz=Mathf.Max(1,Mathf.RoundToInt(Mathf.Min(128,ElevenLand.OuterEnd-z)/4));
    BuildGroundTile("Открытая прибрежная земля",-1,z,40,nz,.05f,Mathf.Min(128,ElevenLand.OuterEnd-z)/nz,ElevenLand.OuterRaw,true,false);
   }
   // Physical boarding landing at the original station. Its top exactly matches the existing platform.
   var landing=GameObject.CreatePrimitive(PrimitiveType.Cube);
   landing.name="Настил высадки со станции";landing.transform.SetParent(openWorldGround,false);
   stationCrossing=landing.transform;SetStationCrossing(10200);
   landing.layer=8;landing.GetComponent<MeshRenderer>().sharedMaterial=world.Paint(101);
   BuildGroundTile("Пологий сход со станции",8.8f,11495,24,10,.8f,1,ElevenLand.Ridge);
   MakeOldConnectors();
   ElevenLand.WorldReady=true;
   BuildRoadStops();
   Physics.SyncTransforms();
  }
  public static bool StepSlope(float from,float next,float distance,float lift){
   if(float.IsNaN(from)||float.IsNaN(next))return false;
   return Mathf.Abs(next-from)<=Mathf.Max(.43f,distance*1.45f)+Mathf.Max(0,lift*.38f);
  }
  bool WalkableStep(float x,float d,float fromX,float fromZ,float lift){
   if(!world.Clear(x,d,lift))return false;
   if(!ElevenLand.WorldReady)return true;
   if(!ElevenLand.Applies(x,d)&&!ElevenLand.Applies(fromX,fromZ)&&float.IsNaN(LivingTerrain.Height(x,d))&&float.IsNaN(LivingTerrain.Height(fromX,fromZ))&&!(d>=8240&&d<=11484))return true;
   if(ElevenLand.DeepWater(x,d)&&ElevenLand.IsNorth(x,d))return false;
   float prev=Relief.Height(fromX,fromZ),next=Relief.Height(x,d);
   return StepSlope(prev,next,Vector2.Distance(new Vector2(fromX,fromZ),new Vector2(x,d)),lift);
  }
  void OpenGates(){
   SyncStationCrossing();
   // The fallen beam and the shutters are real scene colliders. Once passed they stay open.
   if(reach==null||!reach.basin||!reach.crossing)return;
   bool cleared=eleven!=null||hike!=null&&(paragraph>58||paragraph==58&&cue!="Over"&&cue!="OverFx");
   reach["barrier"].localPosition=V(cleared?8.8f:0,4,4104);
   bool lifted=eleven!=null||hike!=null&&paragraph>=73;
   reach["grille"].position=Station(0,lifted?3.62f:0,16.1f);
   float opening=eleven!=null||hike!=null&&hike.ArchOpen?2.63f:0;
   Part("curtainA").position=Station(-opening,0,96.71f);
   Part("curtainB").position=Station(opening,0,96.71f);
   Physics.SyncTransforms();
  }
  void PreparePhysicalWorld(){
   if(valley==null)valley=new Valley(world);
   if(reach==null)SetupJourney();
   reach.KeepOpen=true;
   valley.root.gameObject.SetActive(true);reach.root.gameObject.SetActive(true);
   if(openWorldGround){OpenGates();foreach(var t in xiZones)if(t)t.gameObject.SetActive(true);return;}
   LoadRelay(true);BuildRidge();
   LoadService(true);LoadLine(true);
   reach.distant.gameObject.SetActive(false);
   MakeConnectedLand();OpenGates();
   for(int i=0;i<7;i++){XIMap(i);xiZones[i].gameObject.SetActive(true);}
   BuildNorthernDressing();BuildLivingLand();
   XIStateVisuals();
   Physics.SyncTransforms();
  }
  Vector2 OpenGuide(Vector2 here,Vector2 goal){
   if(goal.y==11999&&here.y>=11986&&here.y<11996&&here.x>101&&here.x<109){
    if(here.y<11994&&Mathf.Abs(here.x-105)>1.7f)return new Vector2(105,11993);
    return new Vector2(105,11996.8f);
   }
   if((here-goal).sqrMagnitude<32*32)return goal;
   bool toNorth=goal.y>=11484,atNorth=here.y>=11484;
   bool targetOuter=ElevenLand.IsOuter(goal.x,goal.y)||ElevenLand.IsSouth(goal.x,goal.y);
   if(toNorth&&atNorth&&goal.x>-300&&here.x>-300){
    var p=ElevenLand.NorthGuide(here.x,here.y,goal.x,goal.y);return new Vector2(p.x,p.z);
   }
   // Return follows the same open road until the natural portal on the other side.
   if(!toNorth&&atNorth){
    if(here.y>11900){var p=ElevenLand.NorthGuide(here.x,here.y,22,11526);return new Vector2(p.x,p.z);}
    if(here.x>-440)return new Vector2(Mathf.Max(-455,here.x-100),11494);
    return new Vector2(-455,11460);
   }
   if((ElevenLand.IsOuter(here.x,here.y)||here.x<-280||targetOuter)&&here.y>ElevenLand.CoastJoin+1){
    float zz=Mathf.Clamp(here.y+(toNorth?76:-76),ElevenLand.CoastJoin,11484);
    if(Mathf.Abs(here.x-ElevenLand.OuterCenter(here.y))>35)return new Vector2(ElevenLand.OuterCenter(here.y),here.y);
    return new Vector2(ElevenLand.OuterCenter(zz),zz);
   }
   if(!toNorth&&goal.y<ElevenLand.ValleyStart&&here.y>=ElevenLand.ValleyStart)
    return ValleyApproach(here,goal);
   if(toNorth&&here.y<ElevenLand.CoastJoin){
    if(here.y<ElevenLand.ValleyStart)return new Vector2(-35,ElevenLand.ValleyStart);
    float zz=Mathf.Min(ElevenLand.CoastJoin+40,here.y+38);return new Vector2(ElevenLand.OuterCenter(zz),zz);
   }
   return goal;
  }
  void OpenTransitToV(bool resume=false){
   // The previous camp remains behind the party. Walk to the next region in the same world.
   openWalkToV=true;PreparePhysicalWorld();
   if(four!=null)EndChapter();
   readStop=-1;
   valley.root.gameObject.SetActive(true);
   menu=paused=false;leader=0;openGoal=new Vector2(Profile.Center(43),Profile.Origin+43);
   openGoalText="Идите на север к Чёрному водопаду";
   cam.farClipPlane=620;threat=null;finds=0;
   if(!resume)SaveTrail();
  }
  bool OpenTransitUpdate(float dt){
   if(!openWalkToV)return false;
   if(InspectRoadStop())return true;
   if(WalkControls(dt))return true;
   if(Key(KeyCode.Escape)){paused=!paused;return true;}if(paused)return true;
   if(Key(KeyCode.Tab)){leader=(leader+1)%3;spells.Switch();ClearBlade();}
   if(Held(KeyCode.Mouse1)){turn+=Input.GetAxisRaw("Mouse X")*3;tilt=Mathf.Clamp(tilt-Input.GetAxisRaw("Mouse Y")*2,-15,42);}
   zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*.46f,1.35f,10);
   var old=Here;for(float t=dt;t>0;t-=.0125f)Walk(Mathf.Min(.0125f,t),t==dt);Footfall((Here-old).magnitude);if(RpgSideCombat){roadHurt=Mathf.Max(0,roadHurt-dt);ArmGuard();StormTick(dt);ArtsTick(dt);RpgFightTick(dt);SpellInput(dt);if(knocked)return true;}
   destination=z>=openGoal.y-40?openGoal:new Vector2(Mathf.Clamp(side,-30,30)*.6f,Mathf.Min(openGoal.y,z+50));
   if((Here-openGoal).sqrMagnitude<9){openWalkToV=false;StartJourney(5,true);}
   return true;
  }
  void OpenTransitView(){
   Sky(false,0,0);var hero=party[leader].root;
   if(hike!=null&&Mathf.Abs(z-8080)<24){
    RenderSettings.ambientSkyColor=new Color(.48f,.56f,.63f);
    RenderSettings.ambientEquatorColor=new Color(.34f,.39f,.43f);
    consoleLight.intensity=direct?0:3.3f;shaftLight.intensity=direct?0:2.9f;
   }
   for(int i=0;i<3;i++){
    int slot=(i-leader+3)%3;var q=slot==0?Here:escorts[slot];var h=party[i];
    h.root.gameObject.SetActive(true);h.root.position=World.Ground(q.x,q.y)+Vector3.up*(slot==0?altitude:0);
    h.root.rotation=Quaternion.Euler(0,heading,0);h.Pose(phase+i,slot==0?stride:locomotion[slot],slot==0?crouch:0,slot==0?altitude:0,0,false,false);
   }
   if(reach!=null){
    // Open legs use a different camera update, but the carried objects still belong to the party.
    var h=party[1].root;
    reach["pouch"].SetPositionAndRotation(h.TransformPoint(V(-.304f,.863f,.103f)),h.rotation);
    reach["lens"].SetPositionAndRotation(h.TransformPoint(V(.32f,.83f,.113f)),h.rotation);
    reach["chart"].gameObject.SetActive(false);
    for(int i=0;i<3;i++){
     var r=party[i].root;var badge=reach.passes[i];
     badge.gameObject.SetActive(hike!=null&&paragraph>45);
     badge.SetPositionAndRotation(r.TransformPoint(V(0,1.244f,.226f)),r.rotation*Quaternion.Euler(-90,0,0));
    }
   }
   Vector3 eye=Vector3.zero,aim=Vector3.zero;Orbit(hero.position,ref eye,ref aim);cam.fieldOfView=61;cam.transform.position=eye;cam.transform.LookAt(aim);fill.transform.rotation=cam.transform.rotation;
   DrawInk(true,hero.position);
  }
  void OpenTransitUI(){
   RoadStopUI();
   Panel(28,22,970,112);GUI.Label(new Rect(49,27,900,38),"V   /   Северная дорога     •     День 5 из 90 — осталось 85 суток",small);
   GUI.Label(new Rect(49,68,900,54),openGoalText+"    "+Mathf.CeilToInt(Vector2.Distance(Here,openGoal))+" м",copy);
   Compass();RoleHud(628);
   WalkSaveUI();
  }

  string XIChapter(ElevenBeat b)=>b.DisplayTitle;
  void OpenWorldMapUI(){
   Block(0,0,1280,720,new Color(.024f,.041f,.050f,.98f));
   GUI.Label(new Rect(68,37,1120,70),"Карта путешествия",title);
   GUI.Label(new Rect(70,112,1110,45),XIChapter(eleven.Current)+" · "+JourneyClock(),copy);
   float width=1040,height=432,left=120,top=172;
   bool northern=Here.y>11484&&openGoal.y>11484;
   float minX=northern?-250:-840,maxX=northern?960:900,minZ=northern?11460:0,maxZ=northern?12780:12800;
   Func<Vector2,Vector2> loc=q=>new Vector2(left+(q.x-minX)/(maxX-minX)*width,top+height-(q.y-minZ)/(maxZ-minZ)*height);
   for(int i=0;i<=10;i++){Block(left+i*width/10,top,1,height,new Color(.18f,.25f,.24f,.6f));Block(left,top+i*height/10,width,1,new Color(.18f,.25f,.24f,.6f));}
   Action<Vector2,Vector2> line=(a,b)=>{var aa=loc(a);var bb=loc(b);var dd=bb-aa;float len=dd.magnitude;for(float t=0;t<len;t+=3){var pp=aa+dd.normalized*t;Block(pp.x-1,pp.y-1,3,3,new Color(.64f,.61f,.43f,.8f));}};
   if(northern){for(int i=1;i<ElevenLand.NorthRoad.Length;i++){var a=ElevenLand.NorthRoad[i-1];var b=ElevenLand.NorthRoad[i];line(new Vector2(a.x,a.z),new Vector2(b.x,b.z));}}
   else {for(int j=0;j<11480;j+=240)line(new Vector2(ElevenLand.OuterCenter(j),j),new Vector2(ElevenLand.OuterCenter(j+240),j+240));}
   RpgMapDots(loc,minX,maxX,minZ,maxZ);var hero=loc(Here);var target=loc(openGoal);
   Block(hero.x-7,hero.y-7,14,14,new Color(.2f,.87f,.91f),7);
   Block(target.x-8,target.y-8,16,16,new Color(1,.64f,.23f),8);
   GUI.Label(new Rect(70,624,880,48),"Голубой — вы   •   Золотой — цель   •   "+Mathf.CeilToInt(Vector2.Distance(Here,openGoal))+" м",copy);
   if(Btn(965,621,236,"Закрыть  M"))openMap=false;
  }

  bool openLeg;
  Vector2 openLegGoal;
  void RequireOpenLeg(float x,float zz){
   var goal=new Vector2(x,zz);
   if(Vector2.Distance(goal,Here)<(goal==ShaftGate?.48f:2.2f))return;
   PreparePhysicalWorld();openLegGoal=destination=goal;openLeg=true;threat=null;travelSavedAt=Here;
  }
  bool OpenLegUpdate(float dt){
   if(!openLeg)return false;
   if(WalkControls(dt))return true;
   if(Key(KeyCode.Escape)){paused=!paused;return true;}if(paused)return true;
   if(Key(KeyCode.Tab)){leader=(leader+1)%3;spells.Switch();ClearBlade();}
   if(Held(KeyCode.Mouse1)){turn+=Input.GetAxisRaw("Mouse X")*3;tilt=Mathf.Clamp(tilt-Input.GetAxisRaw("Mouse Y")*2,-16,42);}
   zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*.46f,1.35f,10);
   var old=Here;for(float t=dt;t>0;t-=.0125f)Walk(Mathf.Min(.0125f,t),t==dt);Footfall((Here-old).magnitude);if(RpgSideCombat){roadHurt=Mathf.Max(0,roadHurt-dt);ArmGuard();StormTick(dt);ArtsTick(dt);RpgFightTick(dt);SpellInput(dt);if(knocked)return true;}
   destination=openLegGoal;
   if(openLegGoal.y>=9000&&openLegGoal.y<10000)destination=new Vector2(0,Mathf.Min(z+48,openLegGoal.y));
   if(Vector2.Distance(Here,openLegGoal)<(openLegGoal==ShaftGate?.48f:openLegGoal.y==11500?1f:2.2f)){openLeg=false;Regroup();GuideNorth();if(hike.CanSave)SaveTrail();}
   return true;
  }
  void OpenLegUI(){
   Panel(28,22,960,100);GUI.Label(new Rect(49,27,900,40),(openLegGoal==ShaftGate?"К решётке сервисной шахты":"Пеший переход")+"     •     "+NorthClock115,copy);
   GUI.Label(new Rect(49,69,920,40),(openLegGoal==ShaftGate?"Идите к светящейся раме. Затем W — спуск по лестнице    |   ":"Следуйте метке • WASD идти • Shift бежать   |   ")+Mathf.CeilToInt(Vector2.Distance(Here,openLegGoal))+" м",small);
   Compass();RoleHud(628);
   WalkSaveUI();
  }
 }
}

