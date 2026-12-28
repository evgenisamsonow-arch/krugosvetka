using System.Collections.Generic;
using UnityEngine;

namespace Eteria {
 public partial class EteriaGame {
  // Optional discoveries. No combat, chapter, currency or progression state changes.
  readonly List<Vector2> roadStops = new List<Vector2>();
  readonly List<string> roadNames = new List<string>();
  readonly List<string> roadNotes = new List<string>();
  int readStop = -1;
  float roadNoteUntil;
  static float ForkX(float zz){
   float t=(zz-ElevenLand.ValleyStart)/100f;
   if(t<=0||t>=4)return 0;
   float wave=Mathf.Sin(t*Mathf.PI);
   return -14*wave*Mathf.Abs(wave);
  }
  static float PathMargin(float x,float zz,float mid){
   if(zz>=ElevenLand.ValleyStart&&zz<ElevenLand.ValleyEnd&&x>=-90){
    return Mathf.Min(Mathf.Abs(x),Mathf.Abs(x-ForkX(zz)));
   }
   if(zz>=ElevenLand.ValleyStart&&zz<=ElevenLand.CoastJoin&&x<0)
    return Mathf.Min(Mathf.Abs(x),Mathf.Abs(x-ElevenLand.OuterCenter(zz))*.48f);
   return Mathf.Abs(x-mid);
  }
  static Vector2 ValleyApproach(Vector2 here,Vector2 goal){
   // End the turn west while both routes still share the broad southern plateau.
   if(here.x < -24 && here.y>=ElevenLand.ValleyStart){
    if(here.y>ElevenLand.CoastJoin+1 && !ElevenLand.IsOuter(here.x,here.y))
     return new Vector2(Mathf.Clamp(here.x,-52,52),ElevenLand.CoastJoin-15);
    float t=Mathf.InverseLerp(-42,-654,here.x);
    for(int i=0;i<6;i++)t=Mathf.Clamp01(t+.6f*(Mathf.InverseLerp(-42,-654,here.x)-t*t*(3-2*t)));
    float zNext=ElevenLand.ValleyStart+Mathf.Max(0,t*(ElevenLand.CoastJoin-ElevenLand.ValleyStart)-32);
    return new Vector2(Mathf.Min(0,here.x+48),Mathf.Max(ElevenLand.ValleyStart+23,zNext));
   }
   if(here.y>ElevenLand.ValleyStart+2)return new Vector2(here.x*.5f,Mathf.Max(ElevenLand.ValleyStart,here.y-55));
   return goal;
  }
  void BuildRoadStops(){
   if(roadStops.Count!=0)return;
   Physics.SyncTransforms();
   var occupied=new List<Bounds>();
   void Place(string key,float x,float zz,float scale,float yaw=0){
    var mesh=roads.models[key].mesh;
    var rot=Quaternion.Euler(0,yaw,0);
    var e=mesh.bounds.extents*scale;
    var offset=rot*(mesh.bounds.center*scale);
    float sx=Mathf.Abs((rot*Vector3.right).x)*e.x+Mathf.Abs((rot*Vector3.forward).x)*e.z;
    float sz=Mathf.Abs((rot*Vector3.right).z)*e.x+Mathf.Abs((rot*Vector3.forward).z)*e.z;
    bool tree=key.StartsWith("Fir");
    float baseY=Relief.Height(x,zz);
    if(float.IsNaN(baseY))return;
    var centre=V(x+offset.x,baseY+e.y,zz+offset.z);
    var bb=new Bounds(centre,V(2*sx+.32f,2*e.y+.05f,2*sz+.32f));
    foreach(var used in occupied)if(used.Intersects(bb))return;
    if(Physics.CheckBox(centre,e,rot,1<<9,QueryTriggerInteraction.Ignore))return;
    float lo=baseY,hi=baseY;
    for(int i=0;i<4;i++){
     float px=centre.x+(i<2?sx:-sx),pz=centre.z+(i%2==0?sz:-sz);
     if(pz<3000&&Mathf.Abs(px)<90&&Mathf.Min(Mathf.Abs(px),Mathf.Abs(px-ForkX(pz)))<2.75f)return;
     if(px< -280&&Mathf.Abs(px-ElevenLand.OuterCenter(pz))<4)return;
     var q=tree?V(x,0,zz):V(px,0,pz);
     float h=Relief.Height(q.x,q.z);
     if(float.IsNaN(h)||!Physics.Raycast(V(q.x,h+.6f,q.z),Vector3.down,out var support,1.2f,1<<8,QueryTriggerInteraction.Ignore))return;
     lo=Mathf.Min(lo,support.point.y);hi=Mathf.Max(hi,support.point.y);
    }
    if(hi-lo>Mathf.Clamp(e.y*.3f,.14f,.75f))return;
    float embed=tree?.20f*scale:.025f;
    float bottom=lo-embed;
    var model=Scenery(key,openWorldGround,V(x,bottom-mesh.bounds.min.y*scale,zz),yaw,Vector3.one*scale,key.StartsWith("Rock")?142:151,9);
    // Local mesh extents define the single collider. Do not collide with a tree canopy.
    if(tree){
     var stem=model.gameObject.AddComponent<CapsuleCollider>();
     stem.radius=.24f;stem.height=mesh.bounds.size.y*.66f;
     stem.center=Vector3.up*(mesh.bounds.min.y+stem.height*.5f);
    }else model.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh;
    occupied.Add(bb);
   }
   void Stop(float x,float zz,string title,string note){
    roadStops.Add(new Vector2(x,zz));roadNames.Add(title);roadNotes.Add(note);
   }
   for(int i=0;i<4;i++){
    float zz=ElevenLand.ValleyStart+50+100*i,sign=i%2==0?-1:1;
    float x=14*sign;
    if(i==0){
     Stop(x,zz,"Сосновая роща","Между соснами видны две тропы. Обе возвращаются на северную дорогу.");
     Place("Bench_2",x+sign*4,zz,1,90);
     Place("Bags",x+sign*4,zz+2,1);
    }else if(i==1){
     Stop(x,zz,"Старый двор","У колодца сохранились колеи от телег. Они выводят обратно к полям.");
     Place("Well",x+sign*5,zz,1);
     Place("Cart",x+sign*6,zz-6,1,28);
     Place("Lodge0",x+sign*13,zz,.8f,180);
     Place("Hay",x+sign*6,zz+4,1);
    }else if(i==2){
     Stop(x,zz,"Каменная гряда","С запада вдоль побережья тянется дорога. На востоке видны поля.");
     Place("Rock_2",x+sign*5,zz-3,3);
     Place("Bench_2",x+sign*4,zz,1,90);
     Place("Rock_1",x+sign*6,zz+4,2.5f);
    }else{
     Stop(x,zz,"Следы привала","У потухшего костра остались мешки и пустой котёл. Тропа уходит к подножию скал.");
     Place("Bonfire",x+sign*4,zz,1.2f);
     Place("Cauldron",x+sign*4,zz+2,1);
     Place("Bags",x+sign*5,zz-2,1.2f);
     Place("Tent",x+sign*9,zz,.72f,195);
    }
    for(int j=0;j<10;j++){
     float offset=(j%3)*8+((i==0)?6:9);
     float px=j<6?sign*(14+offset):-sign*(6+offset);
     Place("Fir"+((i+j)%4),px,zz+(j<6?j-3:j-8)*9,.78f+(i+j)%3*.13f,j*93);
    }
   }
   // Travellers see a distinct grouping about every 15 s at sprint speed.
   // Keep both ends of the east/west crossings free.
   int n=0;
   for(float zz=ElevenLand.CoastJoin+55;zz<11450;zz+=120,n++){
    float sign=(n%2==0?1:-1);
    if(Mathf.Abs(zz-3600)<26||Mathf.Abs(zz-6900)<26||Mathf.Abs(zz-9160)<26)sign=-1;
    float xx=ElevenLand.OuterCenter(zz)+sign*(11+n%3*3);
    int k=(n*7+n/5)%9;
    Place("Fir"+(n%4),xx+sign*7,zz-7,.82f+.13f*(n%4),23*n);
    if(k==0||k==5){
     Place("Well",xx,zz,1.12f,15*n);Place("Bags",xx,zz+3,1);
    }else if(k==1||k==7){
     Place("Tent",xx,zz,.64f,n*42);Place("Bonfire",xx,zz+5,1.1f);
    }else if(k==2||k==8){
     Place("Cart",xx,zz,1,n*53);Place("Crate",xx+sign*2,zz+3,1);
    }else if(k==3){
     Place("Bench_2",xx,zz,1.1f,90);Place("Rock_1",xx,zz+3,2);
    }else if(k==4){
     Place("Fir"+((n+2)%4),xx,zz,1.12f,13*n);Place("Fir1",xx+sign*10,zz+2,.89f);
    }else{
     Place("Lodge"+(n%3),xx,zz,.6f,n*28);Place("Barrel",xx,zz+4,1);
    }
   }
   Physics.SyncTransforms();
  }
  int NearbyStop(){
   if(!openWalkToV||paused||InJournal||z<ElevenLand.ValleyStart||z>=ElevenLand.ValleyEnd)return -1;
   for(int i=0;i<roadStops.Count;i++)if((roadStops[i]-Here).sqrMagnitude<30*30)return i;
   return -1;
  }
  bool InspectRoadStop(){
   if(!Key(KeyCode.E))return false;
   int i=NearbyStop();
   if(i<0||(roadStops[i]-Here).sqrMagnitude>4.25f*4.25f)return false;
   readStop=i;roadNoteUntil=Time.unscaledTime+6;return true;
  }
  void RoadStopUI(){
   int i=NearbyStop();if(i<0)return;
   var d=roadStops[i]-Here;
   string clue=(i==readStop&&Time.unscaledTime<roadNoteUntil)?roadNotes[i]:
    roadNames[i]+"    •    "+(d.magnitude<=4.25f?"E  Осмотреть":(d.x<0?"к западу":"к востоку")+"   "+Mathf.CeilToInt(d.magnitude)+" м");
   Panel(28,140,970,69);GUI.Label(new Rect(49,147,922,57),clue,small);
  }
 }
}
