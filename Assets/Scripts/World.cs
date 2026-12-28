using UnityEngine;
using UnityEngine.Rendering;
using System;
using System.Collections.Generic;
using System.IO;

namespace Eteria {
[Serializable] public class Placement {
 public string group,name;
 public int id;
 public float[] p,r,s;
 public Vector3 Position => new Vector3(p[0],p[1],p[2]);
}
[Serializable] public class Layout { public Placement[] items; }

public sealed class World {
 readonly Layout layout;
 readonly Mesh[] meshes;
 readonly Material[][] paints;
 readonly Dictionary<int,Material> surfaces=new Dictionary<int,Material>();

 readonly Shader shader;
 readonly Shader simple=Resources.Load<Shader>("Direct");
 bool direct;
 public bool SupportsFullLighting=>shader!=null&&shader.isSupported;
 public void SetDirect(bool value){
  direct=value;
  house.SetDirect(value);
  foreach(var material in surfaces.Values){
   if(material.shader.name=="Eteria/BlackWater")continue;
   material.shader=direct?simple:shader;
   material.enableInstancing=false;
  }
 }
 public Transform samovar,gate;
 public readonly Millennium house;
 public readonly Transform map;
 public World(){
  map=new GameObject("Этерия").transform;
  shader=Resources.Load<Shader>("Eteria");
  layout=JsonUtility.FromJson<Layout>(Resources.Load<TextAsset>("layout").text);
  Relief.Reset();
  house=new Millennium(map);
  int terrain=Array.Find(layout.items,p=>p.name.StartsWith("Покрытие •")).id;
  int rampart=Array.Find(layout.items,p=>p.name=="rampart").id;
  var decks=new HashSet<int>();
  foreach(var o in layout.items)if(o.name=="Берег"||o.name=="Тропа"||o.name=="bridge")decks.Add(o.id);
  var banks=new HashSet<int>();
  foreach(var o in layout.items)if(o.name=="Берег"||o.name=="Другой берег")banks.Add(o.id);
  using(var b=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("world").bytes))){
   int count=b.ReadInt32();meshes=new Mesh[count];paints=new Material[count][];
   for(int k=0;k<count;k++){
    int n=b.ReadInt32();
    var v=new Vector3[n];var normals=new Vector3[n];var uv=new Vector2[n];var colors=new Color32[n];
    for(int j=0;j<n;j++){
     v[j]=Read3(b);normals[j]=Read3(b);
     uv[j]=new Vector2(b.ReadSingle(),b.ReadSingle());
     colors[j]=new Color(b.ReadSingle(),b.ReadSingle(),b.ReadSingle());
    }
    var m=new Mesh{name="Этерия "+k,indexFormat=n>65534?IndexFormat.UInt32:IndexFormat.UInt16};
    if(k==rampart)Millennium.RouteLines(v);
    if(k==terrain)for(int i=0;i<n;i++)if(normals[i].y<0)normals[i]=-normals[i];
    m.vertices=v;m.normals=normals;m.uv=uv;m.colors32=colors;
    m.subMeshCount=b.ReadInt32();paints[k]=new Material[m.subMeshCount];
    for(int t=0;t<m.subMeshCount;t++){
     int id=b.ReadInt32();paints[k][t]=Paint(id==13&&banks.Contains(k)?105:id);
     var a=new int[b.ReadInt32()];Buffer.BlockCopy(b.ReadBytes(a.Length*4),0,a,0,a.Length*4);
     if(k==terrain)Relief.Add(v,a);
     if(decks.Contains(k))for(int j=0;j<a.Length;j+=3){
      var u=v[a[j]];var b1=v[a[j+1]];var c1=v[a[j+2]];
      if(u.y>=0&&b1.y>=0&&c1.y>=0&&Vector3.Cross(b1-u,c1-u).y<0){
       int old=a[j+1];a[j+1]=a[j+2];a[j+2]=old;
      }
     }
     m.SetTriangles(a,t,false);
    }
    m.RecalculateBounds();m.RecalculateTangents();meshes[k]=m;
   }
  }
  foreach(var p in layout.items){
   if(p.group!="map"||!Millennium.Keep(p))continue;
   Transform t=Place(p,map);
   string key=p.name;
   if(t.position.z>461&&t.position.z<650&&(key.StartsWith("Могучий лес")||key.StartsWith("oak")||key.StartsWith("pine")||key.StartsWith("Валун"))){
    float x=t.position.x;
    if(Mathf.Abs(x)<2.5f)t.position+=Vector3.right*((x<0?-3:3)-x);
   }
   if(t.position.z>363&&t.position.z<365&&Mathf.Abs(t.position.x)<7&&(key.StartsWith("oak")||key.StartsWith("pine")))t.position+=Vector3.forward*3;
   // Leave a full walking lane between the house and the fountain.
   if(key=="house5.009")t.position+=Vector3.left*1.55f;
   if(key=="samovar")samovar=t;
   if(key.StartsWith("Северные ворота"))gate=t;
   if(key.StartsWith("Покрытие")||key=="bridge"||key=="Мост судеб"||key=="Тропа"||key=="Берег"||key=="Прогалина"){
    t.gameObject.layer=8;
    t.gameObject.AddComponent<MeshCollider>().sharedMesh=meshes[p.id];
   }
   if(key.StartsWith("house")||key.StartsWith("stall")||key.StartsWith("fountain")||key.StartsWith("Лавка")||
      key.StartsWith("arch")||key.StartsWith("spire")||key=="fortress"||key=="rampart"||key.StartsWith("Валун")||key.StartsWith("stone")){
    t.gameObject.layer=9;
    t.gameObject.AddComponent<MeshCollider>().sharedMesh=meshes[p.id];
   }else if(key.StartsWith("oak")||key.StartsWith("pine")||key.StartsWith("Могучий лес")||key.StartsWith("Дальний берег")){
    // Use only the trunk for collision, never the canopy.
    var stem=new GameObject("Ствол");stem.layer=9;
    stem.transform.position=t.position+Vector3.up*2.35f;stem.transform.SetParent(map,true);
    var c=stem.AddComponent<CapsuleCollider>();c.radius=.29f*Mathf.Abs(p.s[0]);c.height=5.1f;
   }
  }
  Physics.SyncTransforms();
 }
 static Vector3 Read3(BinaryReader b)=>new Vector3(b.ReadSingle(),b.ReadSingle(),b.ReadSingle());
 public Material Paint(int id){
  if(surfaces.TryGetValue(id,out var old))return old;
  var m=new Material(shader);
  if(id>=0&&id<98)m.mainTexture=Resources.Load<Texture2D>(id.ToString("00"));
  m.SetFloat("_Smoothness",id==7||id==99?.58f:id==98?.78f:.17f);
  m.SetFloat("_Metal",id==7||id==99?.48f:0);
  if(id==99||id==102){m.color=new Color(1,.86f,.63f);m.SetFloat("_Glow",.58f);}
  if(id==101){m.mainTexture=Resources.Load<Texture2D>("00");m.SetFloat("_Patina",1);m.SetFloat("_Metal",.54f);m.SetFloat("_Smoothness",.61f);}
  if(id==153){
   m.mainTexture=Resources.Load<Texture2D>("forest_ground_04_diff");
   m.SetTexture("_Surface",Resources.Load<Texture2D>("brown_mud_leaves_01_nor_gl"));
   m.SetFloat("_Strata",1);m.SetFloat("_Trim",.42f);m.color=new Color(.53f,.54f,.50f);
  }
  if(id==100)m.SetFloat("_Smoothness",.26f);
  string tex=id==1?"forest_ground_04":id==2?"forest_floor":id==3||id==103?"cobblestone_floor_01":id==5?"weathered_brown_planks":id==9?"bark_brown_01":id==105?"brown_mud_leaves_01":id==104?"rocky_terrain_02":null;
  if(tex!=null){
   m.mainTexture=Resources.Load<Texture2D>(tex+"_diff");
   m.SetTexture("_Surface",Resources.Load<Texture2D>(tex+"_nor_gl"));
   m.SetFloat("_Relief",id==103?.42f:.73f);
  }
  if(id==98)m.SetFloat("_Water",1);
  if(id==150||id==151){m.mainTexture=Resources.Load<Texture2D>(id==150?"rocky_terrain_02_diff":"weathered_brown_planks_diff");m.SetFloat("_Patina",id==150?2:1);m.SetFloat("_Smoothness",id==150?.32f:.17f);m.SetFloat("_Metal",id==150?.37f:.02f);}
  if(id==152){m.SetFloat("_Glow",.09f);m.SetFloat("_Smoothness",.29f);}
  if(id>=140&&id<=142){
   var texName=id==140?"forest_ground_04":id==141?"brown_mud_leaves_01":"rocky_terrain_02";
   m.mainTexture=Resources.Load<Texture2D>(texName+"_diff");m.SetTexture("_Surface",Resources.Load<Texture2D>(texName+"_nor_gl"));m.SetFloat("_Strata",1);m.SetFloat("_Trim",id==142?.68f:.36f);
  }
  if(id==147){
   m.mainTexture=Resources.Load<Texture2D>("rocky_terrain_02_diff");
   m.SetTexture("_Surface",Resources.Load<Texture2D>("rocky_terrain_02_nor_gl"));
   m.SetFloat("_Strata",1);m.SetFloat("_Trim",.34f);m.SetFloat("_Smoothness",.29f);
  }
  if(id==148){m.SetTexture("_Surface",Resources.Load<Texture2D>("Trim/metal_plate"));m.SetFloat("_Trim",.29f);m.SetFloat("_Metal",.58f);m.SetFloat("_Smoothness",.37f);}
  if(id==143)m.SetFloat("_Grass",1);
  if(id==144){m.shader=Resources.Load<Shader>("Cascade");m.mainTexture=Resources.Load<Texture2D>("forest_ground_04_diff");surfaces[id]=m;return m;}
  if(id==145)m.SetFloat("_Glow",.94f);
  if(id==146){m.SetFloat("_Metal",.68f);m.SetFloat("_Smoothness",.71f);m.SetFloat("_Glow",.13f);}
  if(id==11||id==12||id==13)m.SetFloat("_Foliage",1);
  if(id==98)m.color=new Color(.18f,.47f,.58f);
  if(id==14)m.SetFloat("_Glow",.91f);
  if(id>=106&&id<=113){
   Color[] palette={new Color(.23f,.115f,.055f),new Color(.115f,.38f,.46f),new Color(.85f,.56f,.2f),
    new Color(.56f,.96f,1),new Color(.78f,.92f,.99f),new Color(1,.43f,.085f),new Color(.27f,.76f,1),new Color(.24f,1,.58f)};
   m.color=palette[id-106];
   m.SetFloat("_Metal",id==108?.61f:0);
   m.SetFloat("_Smoothness",id==107?.83f:.31f);
   m.SetFloat("_Glow",id==110?.25f:id>=109?.89f:.0f);
  }
  if(id==2||id==3||id==103||id==104)m.SetFloat("_Paving",1);
  if(id==124)m.SetFloat("_Cloth",1);
  if(id>=120&&id<=126){
   if(id>=123&&id<=125){
    m.SetTexture("_Surface",Resources.Load<Texture2D>("Trim/"+(id==123?"metal_plate":id==124?"fabric_pattern_07":"leather_white")));
    m.SetFloat("_Trim",id==123?.29f:.42f);
   }
   m.SetFloat("_Smoothness",id==123?.63f:id==121?.72f:id==125?.35f:.22f);
   if(id==123)m.SetFloat("_Metal",.6f);
   if(id==126)m.SetFloat("_Glow",.93f);
  }
  if(id==130||id==131){
   m.mainTexture=Resources.Load<Texture2D>(id==130?"forest_ground_04_diff":"brown_mud_leaves_01_diff");
  }
  if(id==134)m.SetFloat("_Meadow",1);
  if(id==135)m.SetFloat("_Glow",1);
  if(id==132||id==133||id==136){
   m.SetFloat("_Metal",id==132?.31f:.11f);
   m.SetFloat("_Smoothness",id==132?.52f:id==136?.48f:.29f);
   m.SetTexture("_Surface",Resources.Load<Texture2D>(id==132?"Trim/onyx":"Trim/leather_white"));
   m.SetFloat("_Trim",id==132?.91f:.28f);
  }
  if(direct)m.shader=simple;
  surfaces[id]=m;return m;
 }
 Transform Place(Placement p,Transform parent){
  var o=new GameObject(p.name);var t=o.transform;
  t.SetParent(parent,false);t.localPosition=p.Position;
  t.localRotation=new Quaternion(p.r[0],p.r[1],p.r[2],p.r[3]);
  t.localScale=new Vector3(p.s[0],p.s[1],p.s[2]);
  o.AddComponent<MeshFilter>().sharedMesh=meshes[p.id];
  o.AddComponent<MeshRenderer>().sharedMaterials=paints[p.id];
  return t;
 }
 public Transform DistrictHouse(Transform parent,Vector2 center,float ground,float width,float depth,int variant){
  // Reuse the original detailed city meshes/materials, not duplicate geometry.
  var houses=Array.FindAll(layout.items,q=>q.group=="map"&&q.name.StartsWith("house")&&q.p[2]>-30&&q.p[2]<55);
  if(houses.Length==0)return null;
  var source=houses[Math.Abs(variant*13+3)%houses.Length];var mesh=meshes[source.id];var bounds=mesh.bounds;
  if(bounds.size.x<.1f||bounds.size.z<.1f)return null;
  float scale=Mathf.Min(width/bounds.size.x,depth/bounds.size.z);if(scale<=0)return null;
  float actualH=bounds.size.y*scale;
  if(Physics.CheckBox(new Vector3(center.x,ground+actualH*.5f-.7f,center.y),new Vector3(bounds.size.x*scale*.5f+.1f,actualH*.5f+.7f,bounds.size.z*scale*.5f+.1f),Quaternion.identity,1<<9,QueryTriggerInteraction.Ignore))return null;
  var foundation=GameObject.CreatePrimitive(PrimitiveType.Cube);foundation.name="Опора дома";foundation.layer=9;foundation.transform.SetParent(parent,false);foundation.transform.position=new Vector3(center.x,ground-.70f,center.y);foundation.transform.localScale=new Vector3(bounds.size.x*scale,1.4f,bounds.size.z*scale);foundation.GetComponent<MeshRenderer>().sharedMaterial=Paint(104);
  var obj=new GameObject("Дом — исходная архитектура "+source.name);obj.transform.SetParent(parent,false);
  obj.transform.position=new Vector3(center.x-bounds.center.x*scale,ground-bounds.min.y*scale-.035f,center.y-bounds.center.z*scale);
  obj.transform.localScale=Vector3.one*scale;obj.AddComponent<MeshFilter>().sharedMesh=mesh;obj.AddComponent<MeshRenderer>().sharedMaterials=paints[source.id];
  obj.layer=9;obj.AddComponent<MeshCollider>().sharedMesh=mesh;return obj.transform;
 }
 public Transform Actor(string name){
  var t=new GameObject(name).transform;
  foreach(var p in layout.items)if(p.group==name&&p.name!="gear")Place(p,t);
  foreach(var p in layout.items)if(p.group==name&&p.name=="gear"&&name!="Незнакомец")Place(p,t.Find("armR"));
  return t;
 }
 public static Vector3 Ground(float x,float z){
  float y=Relief.Height(x,z);
  if(!float.IsNaN(y))return new Vector3(x,y+.025f,z);
  if(Physics.Raycast(new Vector3(x,65,z),Vector3.down,out var hit,100,1<<8))
   return new Vector3(x,hit.point.y+.018f,z);
  return new Vector3(x,.11f,z);
 }
 // The old stone staircase has 20 cm risers, keep the same headroom on every step.
 public static float FootOffset(float z)=>z>=5340&&z<=5790?.48f:.36f;
 public bool Clear(float x,float z,float lift=0){
  float y=Relief.Height(x,z);
  if(float.IsNaN(y)||(z<1192&&y< -1.28f)||EteriaGame.Bark(x,z))return false;
  if(ElevenLand.WorldReady&&(TeluriTerrain.Inside(x,z)||ElevenLand.Applies(x,z)||!float.IsNaN(LivingTerrain.Height(x,z))||ServiceRoute.Underground&&z>=8096&&z<=8397)){
   if(ElevenLand.DeepWater(x,z))return false;
   var ray=new Vector3(x,y+.58f,z);
   if(!Physics.Raycast(ray,Vector3.down,out var support,1.12f,1<<8,QueryTriggerInteraction.Ignore))return false;
   if(support.normal.y<.37f){
    // At a bridge seam the ray can touch the steep lip a few mm before the deck.
    // Require a second, horizontal support at the actual walking height.
    if(!ElevenLand.IsBridge(x,z,3)&&!ElevenLand.IsBridge(x,z,4))return false;
    bool deck=false;
    foreach(var hit in Physics.RaycastAll(ray,Vector3.down,1.12f,1<<8,QueryTriggerInteraction.Ignore))
     if(hit.normal.y>.75f&&Mathf.Abs(hit.point.y-y)<.045f){deck=true;break;}
    if(!deck)return false;
   }
  }
  var foot=new Vector3(x,y+lift+FootOffset(z),z);
  return !Physics.CheckCapsule(foot,new Vector3(x,y+lift+1.39f,z),.235f,(1<<8)|(1<<9),QueryTriggerInteraction.Ignore);
 }
}
}
