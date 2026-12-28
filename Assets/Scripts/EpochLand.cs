using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Eteria {
public static class EpochLand {
 public const int Zero=15000,Size=930,Step=5;
 public static int Quarter(float x,float d)=>d>0?x>0?0:1:x>0?3:2;
 public static float NodeHeight(float x,float d){
  float r=Mathf.Max(Mathf.Abs(x),Mathf.Abs(d));
  float t=Mathf.SmoothStep(0,1,(r-56)/160);
  return 8+t*(3.25f*Mathf.Sin(x*.021f)+1.93f*Mathf.Cos(d*.034f)+1.65f*Mathf.Sin(.037f*x+d*.023f))+
   38*Mathf.SmoothStep(0,1,(r-854)/76);
 }
 public static float Height(float x,float d){
  if(Mathf.Abs(x)>Size-1||Mathf.Abs(d)>Size-1)return float.NaN;
  float u=Mathf.Floor(x/Step)*Step,v=Mathf.Floor(d/Step)*Step;
  float a=(x-u)/Step,b=(d-v)/Step;
  float m=NodeHeight(u+Step,v),n=NodeHeight(u,v+Step);
  return a+b<=1?(1-a-b)*NodeHeight(u,v)+a*m+b*n:
    (a+b-1)*NodeHeight(u+Step,v+Step)+(1-b)*m+(1-a)*n;
 }
 public static Mesh Make(){
  int n=Size*2/Step+1;
  var m=new Mesh{name="Перекрёсток",indexFormat=IndexFormat.UInt32};
  var v=new Vector3[n*n];var tex=new Vector2[n*n];var col=new Color32[n*n];
  int p=0;var faces=new int[(n-1)*(n-1)*6];
  for(int j=0;j<n;j++)for(int i=0;i<n;i++){
   int k=j*n+i;
   float x=i*Step-Size,d=j*Step-Size;
   v[k]=new Vector3(x,NodeHeight(x,d),d);tex[k]=new Vector2(x,d)*.21f;
   float r=Mathf.Max(Mathf.Abs(x),Mathf.Abs(d)),s=Mathf.Min(Mathf.Abs(x),Mathf.Abs(d));
   int region=Quarter(x,d);
   Color grass=new Color(.24f,.34f,.18f);
   Color bio=region==0?new Color(.27f,.254f,.235f):region==1?new Color(.49f,.45f,.17f):region==2?new Color(.17f,.26f,.245f):new Color(.41f,.347f,.185f);
   Color floor=Color.Lerp(grass,bio,Mathf.SmoothStep(0,1,(s-30)/112)*Mathf.SmoothStep(0,1,(r-64)/135));
   float path=Mathf.Min(s,Mathf.Abs(s-r));
   if(region==0&&s>160)path=Mathf.Min(path,Mathf.Min(Mathf.Abs(Mathf.Repeat(x+60,120)-60),Mathf.Abs(Mathf.Repeat(d+60,120)-60)));
   float noise=Mathf.PerlinNoise(x*.043f+20,d*.043f+56);
   floor=Color.Lerp(floor,new Color(.48f,.387f,.271f),Mathf.Clamp01((6-path)/5)*.82f);
   col[k]=floor*(.68f+.46f*noise);
   if(i+1<n&&j+1<n){
    faces[p++]=k;faces[p++]=k+n;faces[p++]=k+1;
    faces[p++]=k+n;faces[p++]=k+n+1;faces[p++]=k+1;
   }
  }
  m.vertices=v;m.colors32=col;m.uv=tex;m.triangles=faces;m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();
  return m;
 }
}
public partial class EteriaGame {
 Transform eraWorld,flockLeader,engine,coil,ancientDragon,spinner;
 readonly Transform[] intrusions=new Transform[4],roadEcho=new Transform[4];
 readonly List<Vector3> fires=new List<Vector3>();
 readonly List<Behemoth> giants=new List<Behemoth>();
 readonly List<Traveller> citizens=new List<Traveller>();
 readonly List<Vector2> homes=new List<Vector2>();
 sealed class Behemoth {
  public Transform t;public Mesh mesh;public RoadModel model;public Vector2 home;
  public int frame=-1;
 }
 static Vector2 AgePoint(float x,float d)=>new Vector2(x,d+EpochLand.Zero);
 static Vector3 Landscape(float x,float d)=>V(x,EpochLand.Height(x,d),d);
 static Vector2 DestinationGate(int i)=>AgePoint(i==0||i==3?340:-340,i<2?324:-324);
 static Vector2 OriginGate(int i)=>AgePoint(i==0||i==3?21:-21,i<2?21:-21);
 static Vector2 HomeGate=>AgePoint(0,-17);
 Transform Landmark(string key,float x,float d,float yaw,float size=1,bool solid=false){
  var t=Scenery(key,eraWorld,Landscape(x,d)-Vector3.up*.065f,yaw,Vector3.one*size,key.StartsWith("Vehicle")||key.StartsWith("Shell")?150:151,12);
  if(solid){
   t.gameObject.layer=9;
   var mesh=roads.models[key].mesh;
   var box=t.gameObject.AddComponent<BoxCollider>();
   box.center=mesh.bounds.center;box.size=Vector3.Scale(mesh.bounds.size,V(.84f,.92f,.84f));
  }
  return t;
 }
 void Dino(string species,float x,float d,float size){
  var data=roads.models[species];var m=Instantiate(data.mesh);m.MarkDynamic();
  var t=Surface(species,eraWorld,m,100,12);t.localPosition=Landscape(x,d);t.localScale=Vector3.one*size;
  giants.Add(new Behemoth{t=t,model=data,mesh=m,home=AgePoint(x,d)});
 }
 void Hamlet(int region,float x,float d){
  for(int j=0;j<8;j++){
   float a=Mathf.PI*.25f*j;
   float u=x+Mathf.Sin(a)*(j%2==0?36:28),v=d+Mathf.Cos(a)*(j%2==0?36:28);
   if(region==0){
    Landmark("Shell"+(j%3),u,v,a*Mathf.Rad2Deg,.96f,true);
    var car=Landmark(j%2==0?"Vehicle_Pickup":"Vehicle_Truck",u+7,v-5,24*j,1,true);
    if(j%3==0)fires.Add(car.position+Vector3.up*.53f);
    Landmark("TrafficBarrier_2",u-6,v,j*43);
   }else if(region==1){
    Landmark("Lodge"+(j%3),u,v,180+a*Mathf.Rad2Deg,1,true);
    Landmark(j%2==0?"Cart":"Hay",u+6,v,31*j,1,true);
    for(int k=0;k<4;k++)Landmark("Crop"+(j%2),u-5-k*4,v+10,22*j);
   }else if(region==2){
    Landmark(j%2==0?"Lodge2":"Rock_2",u,v,180+a*Mathf.Rad2Deg,j%2==0?1:2,true);
    Landmark(j%3==0?"Cauldron":"Bonfire",u-6,v,33*j);
   }else{
    Landmark("Tent",u,v,180+a*Mathf.Rad2Deg,1,true);
    Landmark("Rock_1",u-7,v,31*j,1.5f,true);
   }
  }
  for(int j=0;j<3;j++){
   var h=new Traveller(world,region==3?"Незнакомец":region==2?"Смотритель":locals[(j+region)%4]);
   h.root.SetParent(eraWorld,false);
   homes.Add(AgePoint(x+j*4-4,d+j*4-5));citizens.Add(h);
  }
  Landmark(region==1?"Well":region==0?"StreetLights":region==2?"Cauldron":"Bonfire",x-8,d+7,25,1,true);
 }
 void RingMachine(){
  coil=Node("Ускоритель",eraWorld,Landscape(0,35));
  for(int ring=0;ring<2;ring++)for(int j=0;j<48;j++){
   float a=Mathf.PI*j/24,b=Mathf.PI*(j+1)/24;
   var v=V(5*Mathf.Cos(a),5+5*Mathf.Sin(a),ring*2.5f+1.8f);
   var w=V(5*Mathf.Cos(b),5+5*Mathf.Sin(b),v.z);
   Thread(coil,v,w,.23f,101);
   if(j%3==0){
    Thread(coil,v,w,.26f,99);
    if(ring==0)Thread(coil,v,v+Vector3.forward*2.5f,.119f,146);
   }
  }
  for(int sign=-1;sign<=1;sign+=2){
   Decor(coil,PrimitiveType.Cube,V(sign*5,1.63f,3),V(1.43f,3.41f,4.67f),101);
   Landmark("Pipes",sign*6,42,91,1.36f,true);
   Landmark("StreetLights",sign*8,29,180);
  }
  engine=Node("Станция",eraWorld,Landscape(0,151));
  Scenery("Container_Green",engine,V(4,0,0),90,Vector3.one,150);
  Scenery("WaterTower",engine,V(7,0,2),0,Vector3.one*.75f,150);
  for(int i=0;i<3;i++)Thread(engine,V(1+i*1.36f,.2f,-2),V(1+i*1.36f,3,-2),.41f,146);
 }
 bool Reserved(float x,float d){
  if(Mathf.Min(Mathf.Abs(x),Mathf.Abs(d))<8||Mathf.Abs(Mathf.Abs(x)-Mathf.Abs(d))<9)return true;
  for(int i=4;i<jobs.Length;i++)foreach(var t in jobs[i].steps)if(Mathf.Abs(x-t.x)<13&&Mathf.Abs(d-t.z)<13)return true;
  return Mathf.Abs(Mathf.Abs(x)-340)<14&&Mathf.Abs(Mathf.Abs(d)-324)<14;
 }
 static readonly string[] EchoItems={"Vehicle_Truck","Cart","Cauldron","Tent"};
 void MakeEchoes(){
  if(roadEcho[0])return;
  for(int i=0;i<4;i++){
   roadEcho[i]=Scenery(EchoItems[i],world.map,Vector3.zero,i*53,Vector3.one*.81f,150);
   roadEcho[i].gameObject.SetActive(false);
  }
 }
 void BuildEpoch(){
  MakeEchoes();
  if(eraWorld)return;
  if(valley==null)valley=new Valley(world);
  SetupJourney();if(!reach.service) {reach.Service(world,true);reach.Service(world,false);}
  eraWorld=Node("Этерия • Перекрёсток",world.map,Vector3.forward*EpochLand.Zero);
  var ground=EpochLand.Make();
  var surface=Surface("Дороги четырёх времён",eraWorld,ground,140,8);
  surface.gameObject.AddComponent<MeshCollider>().sharedMesh=ground;
  var rng=new System.Random(9783);
  for(int k=0;k<4;k++)for(int j=-940;j<=940;j+=55){
   float x=k<2?j:k==2?999:-999,d=k>1?j:k==0?999:-999;
   Scenery("Peak"+rng.Next(6),eraWorld,V(x,13,d),rng.Next(360),V(122,rng.Next(146,357),128),142);
  }
  var trees=new Stands();
  for(int k=0;k<6800;k++){
   float x=rng.Next(-901,901),d=rng.Next(-901,901);
   if(Reserved(x,d)||Mathf.Max(Mathf.Abs(x),Mathf.Abs(d))<88)continue;
   int region=EpochLand.Quarter(x,d);
   if(region==0&&k%4!=0||region==1&&k%3!=0)continue;
   if(Mathf.PerlinNoise(x*.016f+4,d*.016f+31)<.34f)continue;
   float r=.72f+rng.Next(85)*.01f;
   trees.Add(roads.models[region==0?"Cinder"+rng.Next(11):"Fir"+rng.Next(4)].mesh,Landscape(x,d),rng.Next(360),r);
   Trunk(x,d+EpochLand.Zero,.22f*r);
  }
  trees.Flush(this,eraWorld,151);
  for(int k=4;k<8;k++){
   var points=jobs[k].steps;
   for(int j=0;j<5;j++)Hamlet(k-4,points[j].x,points[j].z);
  }
  for(int i=0;i<160;i++){
   float x=rng.Next(110,863),d=rng.Next(97,857);
   if(!Reserved(x,d))Landmark(i%3==0?"Shell"+(i%7%3):i%3==1?"Vehicle_Sports":"Container_Red",x,d,rng.Next(360),1,true);
  }
  Landmark("Vehicle_Pickup",580,248,42,1,true);
  fires.Add(Foot(AgePoint(580,248))+Vector3.up*.7f);
  for(int i=0;i<4;i++){
   Landmark("Lodge"+i%3,(i<2?-1:1)*39,i%2==0?12:-12,i*90,1,true);
   Landmark("MarketStand_1",(i<2?-1:1)*29,i%2==0?9:-9,i*90,1,true);
   var key=EchoItems[i];
   intrusions[i]=Landmark(key,i<2?-13:13,i%2==0?3:-3,i*53);

  }
  spinner=Node("Ветряк",eraWorld,Landscape(-438,199)+V(0,7,0));
  Thread(eraWorld,Landscape(-438,199),spinner.localPosition,1.64f,101);
  spinner.localPosition+=Vector3.forward*1.83f;
  for(int i=0;i<4;i++){
   var t=Node("Крыло",spinner,Vector3.zero);t.localRotation=Quaternion.Euler(0,0,90*i);
   Decor(t,PrimitiveType.Cube,V(.29f,2.61f,0),V(.76f,4.45f,.17f),99);
  }
  flockLeader=Instantiate(valley["sheep0"],eraWorld,false);flockLeader.gameObject.SetActive(true);
  sheepPoint=log.sheepSaved?AgePoint(log.sheepX,log.sheepZ):AgePoint(-733,723);
  for(int i=0;i<12;i++)Dino(i%2==0?"Apatosaurus":"Triceratops",i%2==0?610+i*3:773-i*4,i%2==0?-189-i*4:-478+i*4,1.28f);
  ancientDragon=Instantiate(valley.dragon,eraWorld,false);
  ancientDragon.localPosition=Landscape(-751,-500);ancientDragon.localRotation=Quaternion.Euler(0,48,0);
  ancientDragon.Find("scar").gameObject.SetActive(false);ancientDragon.gameObject.SetActive(true);
  RingMachine();
  foreach(var p in jobs[6].steps){
   for(int i=0;i<8;i++){
    float a=i*Mathf.PI/4;
    var b=Landscape(p.x+Mathf.Sin(a)*7,p.z+Mathf.Cos(a)*7);
    Thread(eraWorld,b,b+V(.24f,2.93f,-.1f),.39f,101);
    Thread(eraWorld,b+V(.24f,2.93f,-.1f),b+V(.24f,3.18f,-.1f),.41f,99);
   }
  }
  Physics.SyncTransforms();
 }
}
}
