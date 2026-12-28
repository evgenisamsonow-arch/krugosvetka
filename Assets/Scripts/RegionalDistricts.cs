using System;
using System.Collections.Generic;
using UnityEngine;
namespace Eteria {
 public partial class EteriaGame {
  // One streamed neighbourhood per work site. Build walkable streets first, then
  // parcels; no decorative wall is allowed to cross a validated street.
  sealed class DistrictPlan {
   public readonly List<Vector2> nodes=new List<Vector2>();
   public readonly List<Vector2[]> roads=new List<Vector2[]>();
   public readonly List<Vector2> plots=new List<Vector2>();
   public Vector2 center;public int roadIndex,plotIndex,decorIndex;public int radius;public float step;public bool ready;
  }
  static readonly Dictionary<Vector2Int,List<Vector2[]>> districtStreetReservations=new Dictionary<Vector2Int,List<Vector2[]>>();
  static Vector2Int DistrictCell(Vector2 p)=>new Vector2Int(Mathf.FloorToInt(p.x/64),Mathf.FloorToInt(p.y/64));
  static void RegisterDistrictRoad(Vector2[] e){
   var first=DistrictCell(Vector2.Min(e[0],e[1])-Vector2.one*3);var last=DistrictCell(Vector2.Max(e[0],e[1])+Vector2.one*3);
   for(int x=first.x;x<=last.x;x++)for(int z=first.y;z<=last.y;z++){var key=new Vector2Int(x,z);if(!districtStreetReservations.TryGetValue(key,out var list))districtStreetReservations[key]=list=new List<Vector2[]>();list.Add(e);}
  }
  public static bool DistrictRoadReserved(Vector2 p,float radius){var low=DistrictCell(p-Vector2.one*radius);var high=DistrictCell(p+Vector2.one*radius);for(int x=low.x;x<=high.x;x++)for(int z=low.y;z<=high.y;z++)if(districtStreetReservations.TryGetValue(new Vector2Int(x,z),out var list))foreach(var e in list)if(DistToSegment(p,e[0],e[1])<radius+2.15f)return true;return false;}
  readonly Dictionary<int,DistrictPlan> districtPlans=new Dictionary<int,DistrictPlan>();
  readonly HashSet<Vector2Int> districtDecor=new HashSet<Vector2Int>();
  float districtNext; int districtTotalBuildings,districtTotalRoads;
  bool DistrictTown(LivingSite s){
   // Camps, mines and isolated hunting sites keep their identities; settlements
   // and trade/production hubs get actual blocks comparable with Mili'on.
   return s.id==12||s.id==13||s.id==15||s.id==16||s.id==18||
    s.profile||s.outer||s.id>=43&&s.id<=54||s.id>=55;
  }
  bool DistrictProtected(LivingSite s,Vector2 p,float radius){
   if(RpgReserved(p,radius))return true;
   if(DistToSegment(p,s.join,s.at)<radius+2.1f||DistToSegment(p,s.at,s.marker)<radius+2.1f||
      DistToSegment(p,s.at,s.marker2)<radius+2.1f||s.loop&&DistToSegment(p,s.marker,s.marker2)<radius+2.1f||
      s.backRoute&&DistToSegment(p,s.marker2,s.exit)<radius+2.1f)return true;
   foreach(var other in livingSites)if(other!=s&&other.placed){
    if(Vector2.Distance(p,other.at)<radius+6||DistToSegment(p,other.join,other.at)<radius+2.1f||
     DistToSegment(p,other.at,other.marker)<radius+2.1f||DistToSegment(p,other.at,other.marker2)<radius+2.1f||
     other.backRoute&&DistToSegment(p,other.marker2,other.exit)<radius+2.1f)return true;
   }
   if(DistrictRoadReserved(p,radius+.15f))return true;
   return false;
  }
  DistrictPlan NewDistrict(LivingSite s){
   // Full 112 × 112 m street grid; founding square stays at the original
   // quest marker and every accepted street is connected to it.
   int r=DistrictTown(s)?(s.profile||s.anchor.y>=2380&&s.anchor.y<2592||s.id==53?6:4):2;float step=14;
   var plan=new DistrictPlan{radius=r,step=step,center=s.at};
   if(DistrictTown(s)&&!TeluriTerrain.Inside(s.at.x,s.at.y)){
    // Find an actual spacious terrain parcel connected to the founding square.
    // Prefer the area beyond the roadside, rather than filling the original narrow lane.
    Vector2 best=s.at,join=s.at;int bestScore=0;
    int Score(Vector2 q){int count=0;foreach(var axis in new[]{Vector2.right,Vector2.up,Vector2.left,Vector2.down}){if(RpgPath(q,q+axis*step,2.15f))count+=2;if(RpgPath(q+axis*step,q+axis*step*2,2.15f))count++;}
     foreach(int dx in new[]{-1,1})foreach(int dz in new[]{-1,1}){var sample=q+new Vector2(dx*21,dz*21);if(!RpgReserved(sample,5)&&DistrictFootprint(sample,3.2f,3.2f,out var sy)&&!Physics.CheckBox(V(sample.x,sy+1.8f,sample.y),V(3.2f,1.8f,3.2f),Quaternion.identity,1<<9,QueryTriggerInteraction.Ignore))count+=4;}
     return count;}
    bestScore=Score(s.at);
    if(bestScore<26){
     var outward=(s.at-s.join).normalized;if(outward.sqrMagnitude<.1f)outward=new Vector2(s.side,0);
     foreach(var entry in new[]{s.at,s.marker,s.marker2})for(int i=0;i<15;i++){
      float a=(i%3-1)*.55f;var v=new Vector2(outward.x*Mathf.Cos(a)-outward.y*Mathf.Sin(a),outward.x*Mathf.Sin(a)+outward.y*Mathf.Cos(a));
      var q=entry+v*(22+(i/3)*17);
      if(!RpgPlaza(q,3.0f)||!RpgPath(entry,q,2.15f))continue;
      int value=Score(q);if(value>bestScore){best=q;join=entry;bestScore=value;}if(bestScore>=28)break;
     }
    }
    plan.center=best;
    if(Vector2.Distance(best,join)>1&&best!=s.at){var road=new[]{join,best};plan.roads.Add(road);RegisterDistrictRoad(road);RpgDrawPath(s.root,join,best,"Подъезд к большому поселению",4.3f);var sign=Node("Указатель квартала",s.root,World.Ground(join.x,join.y)+V(0,2.9f,0));var text=sign.gameObject.AddComponent<TextMesh>();text.text=s.name+" — жилые кварталы";text.anchor=TextAnchor.MiddleCenter;text.fontSize=40;text.characterSize=.065f;text.color=new Color(.98f,.89f,.65f);s.roads++;districtTotalRoads++;}
   }
   plan.nodes.Add(plan.center);return plan;
  }
  static bool HasNode(DistrictPlan p,Vector2 q){foreach(var n in p.nodes)if((n-q).sqrMagnitude<.1f)return true;return false;}
  bool DistrictEdge(DistrictPlan p,Vector2 a,Vector2 b){foreach(var e in p.roads)if((e[0]-a).sqrMagnitude<.1f&&(e[1]-b).sqrMagnitude<.1f||(e[0]-b).sqrMagnitude<.1f&&(e[1]-a).sqrMagnitude<.1f)return true;return false;}
  void DistrictStreetStep(LivingSite s,DistrictPlan p){
   if(p.roadIndex>=p.nodes.Count){
    for(int x=-p.radius;x<p.radius;x++)for(int y=-p.radius;y<p.radius;y++){
     var q=p.center+new Vector2((x+.5f)*p.step,(y+.5f)*p.step);
     var nw=q+new Vector2(-p.step*.5f,-p.step*.5f);var ne=nw+new Vector2(p.step,0);
     // Building frontage faces the connected south/east-west street.
     if(DistrictEdge(p,nw,ne))p.plots.Add(q);
    }
    p.plots.Sort((a,b)=>(a-p.center).sqrMagnitude.CompareTo((b-p.center).sqrMagnitude));p.ready=true;return;
   }
   var a=p.nodes[p.roadIndex++];
   foreach(var delta in new[]{Vector2.up,Vector2.right,Vector2.down,Vector2.left}){
    var q=a+delta*p.step;
    var rel=q-p.center;if(Mathf.Abs(rel.x)>p.radius*p.step+.1f||Mathf.Abs(rel.y)>p.radius*p.step+.1f||DistrictEdge(p,a,q))continue;
    if(!RpgPath(a,q,2.15f))continue;
    var road=new[]{a,q};p.roads.Add(road);RegisterDistrictRoad(road);if(!HasNode(p,q))p.nodes.Add(q);
    RpgDrawPath(s.root,a,q,"Улица квартала",4.3f);s.roads++;districtTotalRoads++;
   }
  }
  bool DistrictFootprint(Vector2 p,float w,float d,out float baseY){
   baseY=float.MinValue;float min=float.MaxValue;
   for(int a=-1;a<=1;a++)for(int b=-1;b<=1;b++){if(!RpgGround(p+new Vector2(a*w,b*d),out var y))return false;baseY=Mathf.Max(baseY,y);min=Mathf.Min(min,y);}
   return baseY-min<=1.25f;
  }
  bool DistrictPlot(LivingSite s,Vector2 pos,int variant){
   float w=variant%3==0?5.8f:6.4f,d=variant%4==0?6.5f:5.8f;
   float reach=Mathf.Sqrt(w*w+d*d)/2;float ground;
   if(Vector2.Distance(Here,pos)<5)return false;if(DistrictProtected(s,pos,reach)||!DistrictFootprint(pos,w*.5f+.25f,d*.5f+.25f,out ground)){w=4.9f;d=4.4f;reach=Mathf.Sqrt(w*w+d*d)/2;if(DistrictProtected(s,pos,reach)||!DistrictFootprint(pos,w*.5f+.2f,d*.5f+.2f,out ground))return false;}
   float h=s.style==3?(variant%7==0?5.6f:variant%3==0?4.3f:3.45f):variant%5==0?4.8f:3.0f;
   // Exact aggregate building footprint, checked against every existing solid.
   if(Physics.CheckBox(V(pos.x,ground+h*.49f-.65f,pos.y),V(w*.5f+.12f,h*.5f+.75f,d*.5f+.12f),Quaternion.identity,1<<9,QueryTriggerInteraction.Ignore))return false;
   // A 3.8 m wide continuous porch leads from the lot to its validated street.
   var front=pos-new Vector2(0,d*.5f+.2f);var street=pos-new Vector2(0,7);
   if(!RpgPath(front,street,1.9f))return false;
   if(!TeluriTerrain.Inside(pos.x,pos.y)&&(s.style<=1&&variant%3!=0||s.style==3&&variant%3==0||s.style==2&&variant%4==0)){
    var original=world.DistrictHouse(s.root,pos,ground,w,d,variant);
    if(original){s.structures.Add(original);s.buildings++;s.districtBuildings++;districtTotalBuildings++;Physics.SyncTransforms();return true;}
   }
   var t=Node("Квартал "+s.name+" · "+variant,s.root,V(pos.x,ground,pos.y));
   Material wall=s.style==3?rpgMetal:s.style==1?rpgStone:rpgWall,roof=s.style==3?rpgMetal:s.style==2?rpgGlass:rpgRoof;
   if(variant%7==0)wall=rpgStone;
   // A low foundation reaches the measured corners, leaving the open frontage accessible.
   RpgPart(t,"Задняя стена",PrimitiveType.Cube,V(0,(h-1.35f)/2,d/2-.12f),V(w,h+1.35f,.25f),wall,true);
   foreach(int sign in new[]{-1,1}){
    RpgPart(t,"Боковая стена",PrimitiveType.Cube,V(sign*(w/2-.12f),(h-1.35f)/2,0),V(.25f,h+1.35f,d),wall,true);
    float frontHalf=(w-3.8f)/2;
    RpgPart(t,"Простенок фасада",PrimitiveType.Cube,V(sign*(1.9f+frontHalf/2),(h-1.35f)/2,-d/2+.12f),V(frontHalf,h+1.35f,.25f),wall,true);
    RpgPart(t,"Световое окно",PrimitiveType.Cube,V(sign*(w/2+.02f),h*.65f,0),V(.06f,.78f,1.6f),rpgGlass);
    if(s.style!=3){var slope=RpgPart(t,"Скат крыши",PrimitiveType.Cube,V(sign*w*.265f,h+.58f,0),V(w*.59f,.19f,d+.75f),roof);slope.localRotation=Quaternion.Euler(0,0,sign*-19);}
   }
   if(s.style==3){foreach(int edge in new[]{-1,1}){RpgPart(t,"Ребро корпуса",PrimitiveType.Cube,V(edge*(w/2-.08f),h*.5f,-d/2-.08f),V(.24f,h+1.35f,.25f),rpgTimber);for(int k=0;k<3;k++)RpgPart(t,"Световой модуль",PrimitiveType.Cube,V(edge*(w*.5f+.045f),h*.63f,(k-1)*d*.25f),V(.075f,.58f,.8f),rpgGlass);}RpgPart(t,"Плоская крыша",PrimitiveType.Cube,V(0,h+.16f,0),V(w+.35f,.32f,d+.35f),roof);RpgPart(t,"Вентиляция",PrimitiveType.Cube,V(w*.22f,h+.47f,d*.2f),V(.65f,.62f,.7f),rpgMetal);
    if(variant%3==0){foreach(int sign in new[]{-1,1}){var panel=RpgPart(t,"Скат с энергопанелями",PrimitiveType.Cube,V(sign*w*.25f,h+.72f,0),V(w*.55f,.20f,d+.2f),rpgGlass);panel.localRotation=Quaternion.Euler(0,0,sign*-18);}}
    else if(variant%3==1){RpgPart(t,"Второй технический этаж",PrimitiveType.Cube,V(0,h+.77f,d*.15f),V(w*.60f,1.25f,d*.57f),rpgStone);RpgPart(t,"Модуль верхнего света",PrimitiveType.Cube,V(0,h+1.57f,d*.15f),V(w*.65f,.2f,d*.63f),rpgMetal);}
    else{foreach(int sign in new[]{-1,1})RpgPart(t,"Боковой парапет",PrimitiveType.Cube,V(sign*w*.45f,h+.47f,0),V(.28f,.60f,d+.1f),rpgTimber);}
   }
   RpgPart(t,"Перемычка",PrimitiveType.Cube,V(0,h-.10f,-d/2),V(w,.30f,.28f),rpgTimber);
   // Real open entrance and readable visual character; no solid sill or table across the entry.
   if(variant%5==0){RpgPart(t,"Мастерская — вывеска",PrimitiveType.Cube,V(0,h-.58f,-d/2-.16f),V(2.3f,.48f,.10f),rpgTimber);RpgPart(t,"Вытяжка",PrimitiveType.Cube,V(w*.25f,h+.75f,d*.32f),V(.6f,1.5f,.6f),rpgStone);}
   RpgDrawPath(s.root,street,front,"Подход к дому",3.8f);
   s.structures.Add(t);s.buildings++;s.districtBuildings++;districtTotalBuildings++;Physics.SyncTransforms();return true;
  }
  void DistrictParcel(LivingSite s,Vector2 at,int variant){
   if(s.districtBuildings<60&&DistrictPlot(s,at,variant))return;
   // Unbuilt lots are yards, orchards, farm terraces and salvage spaces,
   // not an empty checkerboard. Decorative objects stay within the lot.
   if(DistrictProtected(s,at,2.8f)||Vector2.Distance(Here,at)<5||!RpgGround(at,out var h))return;
   if(Physics.CheckBox(V(at.x,h+1,at.y),V(2.7f,1.1f,2.7f),Quaternion.identity,1<<9,QueryTriggerInteraction.Ignore))return;
   if(s.style<=2&&!TeluriTerrain.Inside(at.x,at.y)){
    var combined=new List<CombineInstance>();
    for(int a=-2;a<=2;a++)for(int b=-2;b<=2;b++){var q=at+new Vector2(a*.95f,b*.85f);if(!RpgGround(q,out var y))continue;
     var mesh=DressMesh(variant%3==0?"flowers":variant%3==1?"grass":"bush",Math.Abs(a+b)%4);
     combined.Add(new CombineInstance{mesh=mesh,transform=Matrix4x4.TRS(V(q.x,y,q.y),Quaternion.Euler(0,variant*17+a*43,0),Vector3.one*.9f)});
    }
    if(combined.Count>0){var mesh=new Mesh{name="Посадки дворового участка",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};mesh.CombineMeshes(combined.ToArray(),true,true);var go=Node("Сад и огород",s.root,Vector3.zero);go.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;go.gameObject.AddComponent<MeshRenderer>().sharedMaterial=NorthVegetation();}
   }else{
    var yard=Node("Двор мастерской",s.root,V(at.x,h,at.y));
    for(int k=0;k<3;k++){float x=(k-1)*1.05f,d=k%2*.6f;if(RpgGround(at+new Vector2(x,d),out var floor))RpgPart(yard,"Запас деталей",PrimitiveType.Cube,V(x,floor-h+.44f,d),V(.82f,.88f,1.0f),variant%2==0?rpgTimber:rpgMetal);}
    if(variant%3==0&&DistrictFootprint(at,1.9f,1.4f,out var high)){float roof=high-h+2.3f;RpgPart(yard,"Навес склада",PrimitiveType.Cube,V(0,roof,.2f),V(4.5f,.16f,3.4f),rpgMetal);foreach(int x in new[]{-1,1})foreach(int d in new[]{-1,1})if(RpgGround(at+new Vector2(x*1.9f,d*1.4f),out var floor)){float baseY=floor-h;float leg=(roof-baseY)/2;RpgPart(yard,"Опора навеса",PrimitiveType.Cylinder,V(x*1.9f,baseY+leg,d*1.4f),V(.14f,leg,.14f),rpgMetal);}}
   }
  }
  void DistrictTick(){
   // Cost is bounded per frame, and the nearest active settlement wins.
   if(Time.unscaledTime<districtNext)return;districtNext=Time.unscaledTime+.055f;
   LivingSite next=null;float dist=190;
   foreach(var s in livingSites)if(s.placed&&!s.districtDone&&s.root&&s.root.gameObject.activeInHierarchy){
    float d=Vector2.Distance(Here,s.at);if(d<dist){dist=d;next=s;}
   }
   if(next==null)return;
   if(!districtPlans.TryGetValue(next.id,out var p))districtPlans[next.id]=p=NewDistrict(next);
   if(!p.ready){for(int i=0;i<3&&!p.ready;i++)DistrictStreetStep(next,p);return;}
   int done=0;
   while(p.plotIndex<p.plots.Count&&done++<3){var at=p.plots[p.plotIndex];DistrictParcel(next,at,p.plotIndex);p.plotIndex++;}
   if(p.plotIndex>=p.plots.Count){next.districtDone=true;Debug.Log("DISTRICT READY id="+next.id+" houses="+next.districtBuildings+" streets="+p.roads.Count+" grid="+(p.radius*p.step*2));}
  }
  string RegionalHook(int id){
   if(id<LocalHooks.Length)return LocalHooks[id];
   string[] hooks={"После восстановления связи заело распределительный узел. Хуре нужен проход к механизму.","Разведчик не вернулся с окраины, а дорога между руинами ещё опасна.","Проверить два сигнальных ориентира, чтобы переселенцы могли идти по безопасной дороге.","Садовод ищет стойкую к местной почве лечебную траву.","В мастерской обнаружен незнакомый остаточный след энергии. Адриан сможет изучить его.","Дозор просит обезопасить подход к старому городу."};
   return hooks[(id-LocalHooks.Length)%hooks.Length];
  }
  void DistrictRoadsOnAtlas(Func<Vector2,Vector2> loc){
   foreach(var pair in districtPlans){var s=livingSites[pair.Key];if(TeluriTerrain.Inside(s.at.x,s.at.y)!=OnTelluri)continue;
    foreach(var road in pair.Value.roads)AtlasLine(road[0],road[1],loc);}
  }
  // Low-poly grouped background dressing follows continuous land, rather than
  // circular decorative pockets. Uses existing meshes, physical trunks only.
  readonly Dictionary<Vector2Int,Transform> regionLandscape=new Dictionary<Vector2Int,Transform>();
  float regionNext;
  void RegionalLandscapeTick(){
   if(Time.unscaledTime<regionNext)return;regionNext=Time.unscaledTime+.32f;
   if(z<2400)return;RpgMats();
   int gx=Mathf.FloorToInt(side/48),gz=Mathf.FloorToInt(z/48);
   foreach(var kv in regionLandscape){bool visible=Mathf.Abs(kv.Key.x-gx)<=4&&Mathf.Abs(kv.Key.y-gz)<=4;if(kv.Value.gameObject.activeSelf!=visible)kv.Value.gameObject.SetActive(visible);}
   int best=100;Vector2Int chosen=default;
   for(int i=-3;i<=3;i++)for(int j=-3;j<=3;j++){var k=new Vector2Int(gx+i,gz+j);int d=i*i+j*j;if(!regionLandscape.ContainsKey(k)&&d<best){best=d;chosen=k;}}
   if(best==100)return;var root=Node("Регион "+chosen,world.map,Vector3.zero);regionLandscape[chosen]=root;
   var random=new System.Random(unchecked(chosen.x*92821+chosen.y*52163+531));
   int style=OnTelluri?3:z>=11484?ElevenLand.Area(chosen.x*48+24,chosen.y*48+24):Mathf.Abs(chosen.y)%4;
   for(int n=0;n<20;n++){
    var p=new Vector2(chosen.x*48+3+(float)random.NextDouble()*42,chosen.y*48+3+(float)random.NextDouble()*42);
    if(Vector2.Distance(p,Here)<9||RpgReserved(p,4)||DistrictRoadReserved(p,3)||!RpgGround(p,out var h))continue;
    bool reserved=false;
    foreach(var s in livingSites){var at=s.placed?s.at:RpgAnchor(s);if(Vector2.Distance(p,at)<(DistrictTown(s)?115:40)){reserved=true;break;}}
    if(reserved)continue;
    if(Physics.CheckBox(V(p.x,h+1.1f,p.y),V(1.8f,1.05f,1.8f),Quaternion.identity,1<<9,QueryTriggerInteraction.Ignore))continue;
    bool woods=!OnTelluri&&(style==0||style==2||style==3&&n%3==0);
    if(woods){
     float height=3+(float)random.NextDouble()*3;var trunk=RpgPart(root,"Дерево — ствол",PrimitiveType.Cylinder,V(p.x,h+height*.27f,p.y),V(.28f,height*.27f,.28f),rpgTimber,true);
     var tree=Node("Разветвлённая крона",root,V(p.x,h,p.y));var mesh=DressMesh("tree",n%4);tree.localScale=Vector3.one*(height/Mathf.Max(1,mesh.bounds.size.y));tree.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;tree.gameObject.AddComponent<MeshRenderer>().sharedMaterial=NorthVegetation();trunk.GetComponent<MeshRenderer>().enabled=false; 
    }else if(n%4==0){
     // Relics, wells and industrial remains are anchored outside roads.
     float hh=1.8f+(float)random.NextDouble()*2.6f;
     if(!RpgFootprint(p,1.1f,1.1f,out float baseY))continue;
     RpgPart(root,OnTelluri?"Остов сооружения":"Каменная опора",PrimitiveType.Cube,V(p.x,baseY+hh/2-.1f,p.y),V(1.7f,hh+.2f,1.65f),rpgStone,true);
    }else {
     float size=.5f+(float)random.NextDouble()*1.25f;
     RpgPart(root,"Обломок",PrimitiveType.Sphere,V(p.x,h+size*.24f,p.y),V(size,size*.52f,size*.8f),rpgStone);
    }
   }
   Physics.SyncTransforms();
  }
 }
}

