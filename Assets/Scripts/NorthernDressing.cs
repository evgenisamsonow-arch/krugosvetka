using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
namespace Eteria {
public partial class EteriaGame {
 // All locations use the author's real world coordinates. This layer cannot alter story/terrain.
 Transform northernDressing,epilogueDressing;
 readonly List<Bounds> dressingSolid=new List<Bounds>();
 readonly List<Bounds> dressingExisting=new List<Bounds>();
 readonly List<DressRecord> dressingRecords=new List<DressRecord>();
 readonly List<Vector2>[] dressingBeats=new List<Vector2>[7];
 readonly Dictionary<string,DressBatch> dressingBatches=new Dictionary<string,DressBatch>();
 readonly Dictionary<string,Mesh> dressMeshes=new Dictionary<string,Mesh>();
 readonly int[] dressingCount=new int[7];
 int dressingRejected;
 sealed class DressRecord{public int zone;public string kind;public Bounds bounds;public bool solid;public Vector3 support;public float route;}
 sealed class DressBatch{public int mat;public Transform parent;public bool fine;public readonly List<CombineInstance> meshes=new List<CombineInstance>();public int vertices;}
 sealed class Form {
  public readonly List<Vector3> v=new List<Vector3>();public readonly List<int> ix=new List<int>();public readonly List<Color32> colors=new List<Color32>();public readonly List<Vector2> uv=new List<Vector2>();
  public void Tri(Vector3 a,Vector3 b,Vector3 c,Color col){int n=v.Count;v.Add(a);v.Add(b);v.Add(c);colors.Add(col);colors.Add(col);colors.Add(col);uv.Add(new Vector2(a.x,a.y));uv.Add(new Vector2(b.x,b.y));uv.Add(new Vector2(c.x,c.y));ix.Add(n);ix.Add(n+1);ix.Add(n+2);}
  public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color col){Tri(a,b,c,col);Tri(a,c,d,col);}
  public void Box(Vector3 c,Vector3 s,Color col,Quaternion q=default){if(q.x==0&&q.y==0&&q.z==0&&q.w==0)q=Quaternion.identity;var w=s*.5f;var a=new Vector3[8];for(int i=0;i<8;i++)a[i]=c+q*new Vector3((i&1)==0?-w.x:w.x,(i&2)==0?-w.y:w.y,(i&4)==0?-w.z:w.z);int[,] f={{0,2,3,1},{4,5,7,6},{0,4,6,2},{1,3,7,5},{0,1,5,4},{2,6,7,3}};for(int i=0;i<6;i++)Quad(a[f[i,0]],a[f[i,1]],a[f[i,2]],a[f[i,3]],col*(i==4?.82f:1));}
  public void Stem(Vector3 a,Vector3 b,float r,float r2,int n,Color c){var d=(b-a).normalized;var u=Vector3.Cross(d,Mathf.Abs(d.y)>.9f?Vector3.forward:Vector3.up).normalized;var w=Vector3.Cross(d,u);for(int i=0;i<n;i++){float x=i*Mathf.PI*2/n,y=(i+1)*Mathf.PI*2/n;var aa=u*Mathf.Cos(x)+w*Mathf.Sin(x);var bb=u*Mathf.Cos(y)+w*Mathf.Sin(y);Quad(a+aa*r,a+bb*r,b+bb*r2,b+aa*r2,c*(.84f+.16f*Mathf.Sin(x+1)));Tri(b,b+aa*r2,b+bb*r2,c);Tri(a,a+bb*r,a+aa*r,c*.8f);}}
  public void Blob(Vector3 c,Vector3 s,Color color,System.Random rng,int sides=7){Vector3[] q=new Vector3[sides*3];for(int j=0;j<3;j++){float y=(j-1)*.56f,rr=j==1?1:.56f;for(int k=0;k<sides;k++){float a=(k+j*.21f)*2*Mathf.PI/sides,noise=.84f+(float)rng.NextDouble()*.31f;q[j*sides+k]=c+Vector3.Scale(new Vector3(Mathf.Cos(a)*rr*noise,y,Mathf.Sin(a)*rr*noise),s);}}for(int j=0;j<2;j++)for(int k=0;k<sides;k++){int n=(k+1)%sides;Quad(q[j*sides+k],q[(j+1)*sides+k],q[(j+1)*sides+n],q[j*sides+n],color*(.85f+.18f*(float)rng.NextDouble()));}for(int k=0;k<sides;k++){int n=(k+1)%sides;Tri(c+Vector3.up*s.y*.85f,q[2*sides+n],q[2*sides+k],color);Tri(c-Vector3.up*s.y*.85f,q[k],q[n],color*.72f);}}
  public Mesh Finish(string name){var m=new Mesh{name=name,indexFormat=IndexFormat.UInt32};m.SetVertices(v);m.SetTriangles(ix,0);m.SetColors(colors);m.SetUVs(0,uv);m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();return m;}
 }
 static float DRand(System.Random rng,float a,float b)=>Mathf.Lerp(a,b,(float)rng.NextDouble());
 Mesh DressMesh(string type,int variation){
  string name=type+variation;if(dressMeshes.TryGetValue(name,out var stored))return stored;
  var f=new Form();var rng=new System.Random(641+variation*97+type.Length*19);Color leaf=new Color(.22f,.45f,.20f),bark=new Color(.23f,.15f,.09f),stone=new Color(.46f,.47f,.44f);
  switch(type){
   case "grass":case "reed":case "flowers":case "frost":
    for(int i=0;i<17;i++){float x=DRand(rng,-.35f,.35f),z=DRand(rng,-.35f,.35f),h=DRand(rng,.22f,.68f)*(type=="reed"?1.8f:1);Vector3 a=V(x,0,z),d=V(DRand(rng,-.2f,.2f),h,DRand(rng,-.2f,.2f));float w=DRand(rng,.012f,.038f);
     var c=type=="frost"?new Color(.55f,.59f,.55f):type=="reed"?new Color(.49f,.46f,.23f):leaf*DRand(rng,.65f,1.3f);
     f.Quad(a-V(w,0,0),a+V(w,0,0),a+d+V(w*.15f,0,0),a+d-V(w*.15f,0,0),c);f.Quad(a-V(0,0,w),a+V(0,0,w),a+d+V(0,0,w*.15f),a+d-V(0,0,w*.15f),c);f.Quad(a+V(w,0,0),a-V(w,0,0),a+d-V(w*.15f,0,0),a+d+V(w*.15f,0,0),c);f.Quad(a+V(0,0,w),a-V(0,0,w),a+d-V(0,0,w*.15f),a+d+V(0,0,w*.15f),c);
     if(type=="flowers"&&i%3==0){Color petal=variation%3==0?new Color(.89f,.62f,.26f):variation%3==1?new Color(.76f,.35f,.45f):new Color(.56f,.62f,.94f);f.Blob(a+d,V(.071f,.04f,.071f),petal,rng,5);}
     if(type=="reed"&&i%4==0)f.Stem(a+d-V(0,.07f,0),a+d+V(.02f,.12f,0),.032f,.017f,5,new Color(.38f,.24f,.10f));
    }break;
   case "bush":case "heather":
    for(int i=0;i<9;i++){float a=i*2.399f,r=DRand(rng,.1f,.37f),h=DRand(rng,.36f,.72f);Vector3 p=V(Mathf.Cos(a)*r,h,Mathf.Sin(a)*r);f.Stem(V(0,0,0),p,.026f,.009f,5,bark);Color c=type=="heather"?Color.Lerp(leaf,new Color(.53f,.32f,.48f),DRand(rng,.1f,.64f)):leaf*DRand(rng,.65f,1.4f);f.Blob(p,V(.25f,.22f,.27f),c,rng); }break;
   case "tree":case "dead":
    float height=DRand(rng,2.5f,3.7f);f.Stem(Vector3.zero,V(.09f,height*.83f,.06f),.18f,.048f,8,bark);
    for(int i=0;i<8;i++){float a=i*2.399f,h=height*(.42f+.057f*i),r=DRand(rng,.62f,1.1f),dy=DRand(rng,.2f,.7f);Vector3 end=V(Mathf.Cos(a)*r,h+dy,Mathf.Sin(a)*r);f.Stem(V(.06f,h,0),end,.065f,.012f,6,bark);if(type=="tree")f.Blob(end,V(.65f,.62f,.68f),leaf*DRand(rng,.6f,1.25f),rng);else f.Stem(end,end+V(.12f,.33f,.11f),.028f,.004f,5,bark);}
    if(type=="tree")f.Blob(V(.07f,height*.94f,.03f),V(.81f,.78f,.8f),leaf,rng);
    for(int i=0;i<5;i++){float a=i*6.283f/5;f.Stem(V(0,.16f,0),V(.54f*Mathf.Cos(a),.025f,.54f*Mathf.Sin(a)),.08f,.015f,5,bark);}break;
   case "salt":
    for(int i=0;i<9;i++){Vector3 a=V(DRand(rng,-.3f,.3f),0,DRand(rng,-.3f,.3f)),b=a+V(DRand(rng,-.12f,.12f),DRand(rng,.11f,.54f),DRand(rng,-.12f,.12f));Color c=Color.Lerp(new Color(.62f,.66f,.67f),new Color(.95f,.96f,.94f),DRand(rng,.2f,1));f.Stem(a,b,DRand(rng,.045f,.12f),.009f,5,c);}break;
   case "stone":case "rubble":
    for(int i=0;i<4;i++){float x=DRand(rng,-.38f,.38f),z=DRand(rng,-.38f,.38f),h=DRand(rng,.15f,.45f);f.Blob(V(x,h*.46f,z),V(.3f,h,.34f),stone*DRand(rng,.67f,1.18f),rng,6);}break;
   case "bed":
    f.Box(V(0,.08f,0),V(1.5f,.16f,.75f),new Color(.40f,.42f,.34f));f.Stem(V(-.68f,.16f,-.3f),V(-.68f,.16f,.3f),.15f,.15f,10,new Color(.38f,.32f,.24f));break;
   case "shelter":
    for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)f.Stem(V(a*1.7f,0,b*1.22f),V(a*1.7f,2.12f,b*1.22f),.085f,.085f,6,new Color(.30f,.32f,.29f));
    for(int a=-1;a<=1;a+=2){f.Box(V(a*.90f,2.33f,0),V(1.95f,.09f,2.76f),new Color(.27f,.29f,.31f),Quaternion.Euler(0,0,-a*13));f.Stem(V(a*1.7f,1.78f,-1.22f),V(a*1.0f,2.15f,-1.22f),.055f,.055f,5,stone);}
    f.Box(V(0,1.02f,1.22f),V(3.35f,1.84f,.09f),new Color(.25f,.27f,.26f));for(int i=0;i<5;i++)f.Box(V(-1.5f+i*.74f,2.09f,-1.37f),V(.05f,.1f,2.65f),new Color(.43f,.38f,.27f));break;
   case "trellis":
    for(int a=-1;a<=1;a+=2){f.Stem(V(a*.85f,0,0),V(a*.85f,1.8f,0),.055f,.035f,6,bark);f.Stem(V(a*.85f,1.8f,0),V(0,2.05f,0),.045f,.045f,6,bark);}
    for(int i=1;i<=4;i++){float y=i*.36f;f.Stem(V(-.85f,y,0),V(.85f,y,0),.026f,.026f,5,bark);f.Blob(V(DRand(rng,-.65f,.65f),y,0),V(.33f,.28f,.26f),leaf,rng);}break;
   case "column":
    f.Box(V(0,.14f,0),V(1.1f,.28f,1.1f),stone);f.Box(V(0,.66f,0),V(.67f,1.04f,.68f),stone*.8f,Quaternion.Euler(0,0,variation%2==0?7:-6));f.Blob(V(.05f,1.18f,0),V(.38f,.21f,.36f),stone,rng,6);break;
   case "relay":
    for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)f.Stem(V(a*.8f,0,b*.6f),V(a*.29f,3.5f,b*.29f),.075f,.052f,6,new Color(.32f,.21f,.14f));
    for(int i=0;i<4;i++){float y=.4f+i*.8f,r=Mathf.Lerp(.76f,.32f,y/3.5f);f.Stem(V(-r,y,-r*.7f),V(r,y,r*.7f),.05f,.05f,5,stone);f.Stem(V(-r,y,r*.7f),V(r,y,-r*.7f),.05f,.05f,5,stone);}f.Stem(V(0,3.4f,0),V(.14f,4.1f,.09f),.07f,.02f,6,stone);break;
   case "frame":
    for(int a=-1;a<=1;a+=2){f.Box(V(a*.93f,1,0),V(.12f,2,.12f),stone);f.Box(V(a*.93f,.95f,.47f),V(.12f,1.9f,.12f),stone);}
    for(int i=0;i<3;i++)f.Box(V(0,.28f+i*.82f,0),V(2,.11f,.11f),stone);
    f.Box(V(.35f,.9f,0),V(.8f,.63f,.065f),new Color(.27f,.43f,.47f),Quaternion.Euler(0,0,12));break;
  }
  return dressMeshes[name]=f.Finish(name);
 }
 static Bounds TransformedBounds(Bounds b,Matrix4x4 m){var r=new Bounds(m.MultiplyPoint3x4(b.center),Vector3.zero);for(int i=0;i<8;i++)r.Encapsulate(m.MultiplyPoint3x4(b.center+Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1))));return r;}
 void InitDressReservations(){
  var book=JsonUtility.FromJson<ElevenBook>(Resources.Load<TextAsset>("chapter11").text);
  for(int z=0;z<7;z++)dressingBeats[z]=new List<Vector2>();
  foreach(var b in book.steps)if(b.kind!="Read"&&b.zone>=0&&b.zone<7)dressingBeats[b.zone].Add(new Vector2(ElevenLand.OriginX(b.zone)+b.x,ElevenLand.OriginZ(b.zone)+b.z));
  foreach(var r in world.map.GetComponentsInChildren<Renderer>(true)){var b=r.bounds;bool north=b.center.z>=11455&&b.center.z<=12800,home=b.center.z>=-10&&b.center.z<=25&&Mathf.Abs(b.center.x)<24;if((!north&&!home)||b.size.x>52||b.size.z>52||b.size.y<.15f)continue;if(b.size.x<.15f&&b.size.z<.15f)continue;dressingExisting.Add(b);}
 }
 bool DressReserve(int z,Vector2 p,float reach,bool fine){
  if(z!=6&&NorthRoadDistance(p.x,p.y)<reach+(fine?2.5f:5.5f))return false;
  var points=dressingBeats[z];for(int i=0;i<points.Count;i++){if(Vector2.Distance(points[i],p)<reach+(fine?4:7))return false;
   if(i==0)continue;var a=points[i-1];var d=points[i]-a;if(d.sqrMagnitude<.01f||d.sqrMagnitude>85*85)continue;float t=Mathf.Clamp01(Vector2.Dot(p-a,d)/d.sqrMagnitude);if(Vector2.Distance(p,a+t*d)<reach+(fine?2.4f:4.5f))return false;}
  if(z==0&&Vector2.Distance(p,new Vector2(2,11503))<reach+18)return false;
  if(z==1&&Vector2.Distance(p,new Vector2(103,11991))<reach+14)return false;
  if(z==3&&Vector2.Distance(p,new Vector2(351,12279))<reach+16)return false;
  return true;
 }
 bool PlaceDress(int zone,string key,float x,float z,float height,float yaw,int mat,bool solid,bool fine,int variant=0){
  Mesh mesh;bool asset=roads.models.TryGetValue(key,out var model);if(asset)mesh=model.mesh;else mesh=DressMesh(key,variant);
  if(!mesh||mesh.vertexCount==0||mesh.bounds.size.y<.001f){dressingRejected++;return false;}
  if(zone<6&&(!ElevenLand.IsRidge(x,z)&&!ElevenLand.IsNorth(x,z)||ElevenLand.DeepWater(x,z))){dressingRejected++;return false;}
  float y=Relief.Height(x,z);if(float.IsNaN(y)||!Physics.Raycast(V(x,y+1,z),Vector3.down,out var support,2,1<<8,QueryTriggerInteraction.Ignore)||support.normal.y<.64f||Mathf.Abs(support.point.y-y)>.14f){dressingRejected++;return false;}
  float scale=height/mesh.bounds.size.y;if(scale<.025f||scale>15f){dressingRejected++;return false;}
  Quaternion q=Quaternion.Euler(0,yaw,0);if(!solid)q=Quaternion.FromToRotation(Vector3.up,Vector3.RotateTowards(Vector3.up,support.normal,.23f,0))*q;
  var raw=TransformedBounds(mesh.bounds,Matrix4x4.TRS(Vector3.zero,q,Vector3.one*scale));float reach=Mathf.Sqrt(raw.extents.x*raw.extents.x+raw.extents.z*raw.extents.z)+Mathf.Abs(raw.center.x)+Mathf.Abs(raw.center.z);
  if(!DressReserve(zone,new Vector2(x,z),reach,fine)){dressingRejected++;return false;}
  // Reserve uses the full horizontal footprint, plus at least 1.75m on each side.
  float lo=y,hi=y;
  for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2){float px=x+raw.center.x+a*raw.extents.x*.8f,pz=z+raw.center.z+b*raw.extents.z*.8f,g=Relief.Height(px,pz);if(float.IsNaN(g)){dressingRejected++;return false;}lo=Mathf.Min(lo,g);hi=Mathf.Max(hi,g);}
  if(hi-lo>(solid?Mathf.Max(.15f,reach*.15f):Mathf.Max(.24f,reach*.55f))){dressingRejected++;return false;}
  Vector3 p=V(x,(solid?lo:y)-raw.min.y-.025f,z);
  var matrix=Matrix4x4.TRS(p,q,Vector3.one*scale);var bounds=TransformedBounds(mesh.bounds,matrix);
  var check=bounds;check.Expand(fine?.04f:.15f);
  foreach(var b in dressingExisting)if(check.Intersects(b)){dressingRejected++;return false;}
  foreach(var b in dressingSolid)if(check.Intersects(b)){dressingRejected++;return false;}
  if(!fine){dressingSolid.Add(bounds);}
  if(solid){
   // Simplified physical footprint; no invisible collisions outside the visible object's bounds.
   var go=new GameObject("North prop collider "+key);go.transform.SetParent(zone==6?epilogueDressing:northernDressing,false);go.transform.position=bounds.center;go.layer=9;
   var box=go.AddComponent<BoxCollider>();if(key=="tree"||key=="dead"){go.transform.position=V(x,bounds.min.y+Mathf.Min(1.4f,bounds.size.y*.5f),z);box.size=V(Mathf.Min(.48f,bounds.size.x*.25f),Mathf.Min(2.8f,bounds.size.y),Mathf.Min(.48f,bounds.size.z*.25f));}else if(key=="relay"||key=="frame"){box.size=V(Mathf.Min(.28f,bounds.size.x),bounds.size.y*.92f,Mathf.Min(.28f,bounds.size.z));go.transform.position=V(bounds.min.x+.17f,bounds.center.y,bounds.min.z+.17f);for(int j=1;j<4;j++){var g=new GameObject("North structural post");g.transform.SetParent(go.transform.parent,false);g.layer=9;g.transform.position=V((j&1)==0?bounds.min.x+.17f:bounds.max.x-.17f,bounds.center.y,(j&2)==0?bounds.min.z+.17f:bounds.max.z-.17f);g.AddComponent<BoxCollider>().size=box.size;}}else box.size=bounds.size*.98f;
  }
  var parent=zone==6?epilogueDressing:northernDressing;
  int cx=Mathf.FloorToInt(x/38),cz=Mathf.FloorToInt(z/38);
  string batchKey=zone+"_"+cx+"_"+cz+"_"+mat+"_"+fine;
  if(!dressingBatches.TryGetValue(batchKey,out var batch)){batch=new DressBatch{mat=mat,parent=parent,fine=fine};dressingBatches[batchKey]=batch;}
  batch.meshes.Add(new CombineInstance{mesh=mesh,transform=matrix});batch.vertices+=mesh.vertexCount;dressingCount[zone]++;
  dressingRecords.Add(new DressRecord{zone=zone,kind=key,bounds=bounds,solid=solid,support=V(x,support.point.y,z),route=zone==6?999:NorthRoadDistance(x,z)});
  return true;
 }
 void DressScatter(int zone,float gx,float gz,int samples,float radius,System.Random rng){
  for(int i=0;i<samples;i++){
   float a=DRand(rng,0,Mathf.PI*2),r=radius*Mathf.Sqrt((float)rng.NextDouble()),x=gx+Mathf.Cos(a)*r,z=gz+Mathf.Sin(a)*r;
   int n=rng.Next(100),v=rng.Next(4);float yaw=DRand(rng,0,360);
   string key;float size;int mat;bool solid=false,fine=false;
   switch(zone){
    case 0:
     if(n<18){key="rubble";size=DRand(rng,.22f,.74f);mat=142;solid=size>.46f;}else if(n<44){key="frost";size=DRand(rng,.18f,.65f);mat=143;fine=true;}else if(n<68){key="dead";size=DRand(rng,1.3f,3.4f);mat=151;solid=true;}else{key=n<83?"Rock_2":"Rock_1";size=DRand(rng,.45f,1.3f);mat=142;solid=true;}break;
    case 1:
     if(n<58){key="salt";size=DRand(rng,.16f,.71f);mat=110;fine=size<.34f;}else if(n<83){key="stone";size=DRand(rng,.12f,.45f);mat=147;fine=true;}else{key="frost";size=DRand(rng,.13f,.38f);mat=143;fine=true;}break;
    case 2:
     if(n<48){key="grass";size=DRand(rng,.25f,.62f);mat=143;fine=true;}else if(n<73){key="bush";size=DRand(rng,.42f,1.1f);mat=11;}else if(n<94){key="flowers";size=DRand(rng,.3f,.65f);mat=100;fine=true;}else{key="tree";size=DRand(rng,2.1f,4.6f);mat=11;solid=true;}break;
    case 3:
     if(n<41){key="flowers";size=DRand(rng,.26f,.65f);mat=100;fine=true;}else if(n<60){key="heather";size=DRand(rng,.36f,.95f);mat=11;}else if(n<80){key="Rock_2";size=DRand(rng,.30f,1.5f);mat=142;solid=size>.55f;}else{key="tree";size=DRand(rng,1.5f,3.4f);mat=11;solid=true;}break;
    case 4:
     if(n<50){key="reed";size=DRand(rng,.41f,1.05f);mat=143;fine=true;}else if(n<72){key="stone";size=DRand(rng,.16f,.58f);mat=104;fine=size<.35f;}else if(n<88){key="grass";size=DRand(rng,.18f,.47f);mat=143;fine=true;}else{key="dead";size=DRand(rng,1.0f,2.2f);mat=151;solid=true;}break;
    default:
     if(n<61){key="stone";size=DRand(rng,.25f,.95f);mat=142;fine=size<.33f;solid=!fine;}else if(n<87){key="frost";size=DRand(rng,.18f,.45f);mat=143;fine=true;}else{key="Rock_2";size=DRand(rng,.7f,2.2f);mat=142;solid=true;}break;
   }
   PlaceDress(zone,key,x,z,size,yaw,mat,solid,fine,v);
  }
 }
 void DressObject(int zone,string key,float x,float d,float height,float yaw,int mat,bool solid=true,int variant=0){PlaceDress(zone,key,ElevenLand.OriginX(zone)+x,ElevenLand.OriginZ(zone)+d,height,yaw,mat,solid,false,variant);}
 void DressLandmarks(int zone){
  // Small, author-aligned dioramas outside the original interaction volumes.
  switch(zone){
   case 0:
    // Repair camp, salvaged stores, broken turbine stock and sleeping berths.
    DressObject(0,"shelter",-22,19,2.5f,15,151,false);DressObject(0,"shelter",33,19,2.4f,88,150,false);
    DressObject(0,"Container_Green",-27,25,2.8f,18,150);DressObject(0,"Vehicle_Truck",-32,18,2.8f,60,150);
    DressObject(0,"WaterTower",38,28,5.2f,0,150);DressObject(0,"Pallet_Broken",28,41,.38f,25,151);
    DressObject(0,"Barrel",-20,25,.88f,0,101);DressObject(0,"Crate",-24,25,.7f,20,151);
    DressObject(0,"bed",-18,20,.31f,60,124,false);DressObject(0,"bed",-19.2f,22,.31f,60,124,false);
    DressObject(0,"relay",-41,44,6.4f,0,150);DressObject(0,"Pipes",48,56,1.4f,80,150);
    DressObject(0,"Vehicle_Pickup",-35,54,1.7f,47,150);break;
   case 1:
    // Salt-caked pylons and abandoned transformer field outside the dangerous crust.
    foreach(float x in new[]{-32f,34f})foreach(float d in new[]{-38f,-4f,40f})DressObject(1,"relay",x,d,DRand(new System.Random((int)(x+d+100)),5,8),d,150);
    DressObject(1,"Pipes",19,34,.9f,22,150);DressObject(1,"Container_Red",-22,30,2.4f,90,150);
    DressObject(1,"WaterTower",22,-31,5.3f,0,150);DressObject(1,"Vehicle_Pickup",-29,-26,1.7f,18,150);
    DressObject(1,"Pallet_Broken",18,38,.4f,20,151);DressObject(1,"Crate",20,38,.65f,15,151);break;
   case 2:
    // Roofless greenhouse extension, seed storage and terraced growing beds.
    for(int i=0;i<5;i++){DressObject(2,"trellis",-29,-16+i*7,2.2f,90,151,false,i%4);DressObject(2,"trellis",29,-15+i*7,2.2f,90,151,false,(i+1)%4);}
    DressObject(2,"shelter",-33,22,2.45f,0,151,false);DressObject(2,"WaterTower",31,27,4.6f,0,150);
    DressObject(2,"Barrel",-29,24,.85f,0,101);DressObject(2,"Well",34,-20,1.4f,10,104);
    DressObject(2,"Cart",26,33,1.45f,35,151);DressObject(2,"Crate",-25,30,.62f,18,151);
    DressObject(2,"Bench_2",23,31,.9f,90,151);break;
   case 3:
    // Ancient stone witness posts, flower-rich overlook and the equipment of the relay.
    foreach(float x in new[]{-24f,24f})foreach(float d in new[]{-27f,26f})DressObject(3,"column",x,d,1.9f,d,142,true,1);
    DressObject(3,"Tent",-22,37,2.25f,50,124,false);DressObject(3,"Pipes",24,42,1f,25,150);
    DressObject(3,"relay",34,48,5.4f,0,150);DressObject(3,"Crate",-18,41,.64f,30,151);
    DressObject(3,"Bench_2",-17,29,.86f,80,151);DressObject(3,"Pallet_Broken",28,37,.45f,58,151);break;
   case 4:
    // Dry shoreline, broken window frames and supplies from the evacuated buildings.
    for(int i=0;i<5;i++){DressObject(4,"frame",-26,-42+i*6,2.5f,7+i*8,150,true);DressObject(4,"frame",26,35+i*5,2.5f,90-i*6,150,true);}
    DressObject(4,"Cart",-21,-32,1.4f,14,151);DressObject(4,"shelter",21,-38,2.4f,20,150,false);
    DressObject(4,"Barrel",23,-33,.85f,10,101);DressObject(4,"Bags",-22,47,.5f,10,124);
    DressObject(4,"Pallet",20,46,.22f,23,151);DressObject(4,"Bench_2",-22,-37,.9f,20,151);
    DressObject(4,"column",-33,-44,2.3f,0,142);break;
   case 5:
    // Broken ancient support pylons and abandoned stone signal platforms, never revealing the finale.
    foreach(float x in new[]{-18f,20f})foreach(float d in new[]{-37f,21f})DressObject(5,"column",x,d,2.15f,d,142,true,2);
    DressObject(5,"relay",-35,34,5.2f,20,150);DressObject(5,"Pipes",24,-28,1.05f,30,150);
    DressObject(5,"bed",14,21,.32f,30,124,false);DressObject(5,"Crate",-16,24,.57f,8,151);
    DressObject(5,"Rock_2",36,25,2.9f,65,142);break;
  }
 }
 void FlushDressing(){
  foreach(var p in dressingBatches){var b=p.Value;if(b.meshes.Count==0)continue;
   var mesh=new Mesh{name="North "+p.Key,indexFormat=IndexFormat.UInt32};mesh.CombineMeshes(b.meshes.ToArray(),true,true,false);mesh.UploadMeshData(true);
   var node=Surface("North biome "+p.Key,b.parent,mesh,b.mat,b.fine?12:0);
   var r=node.GetComponent<MeshRenderer>();if(b.mat==11||b.mat==143||b.mat==100&&b.fine)r.sharedMaterial=NorthVegetation();r.shadowCastingMode=b.fine?ShadowCastingMode.Off:ShadowCastingMode.On;
   if(b.fine){var lod=node.gameObject.AddComponent<LODGroup>();lod.SetLODs(new[]{new LOD(.018f,new Renderer[]{r})});lod.RecalculateBounds();}
  }
  dressingBatches.Clear();Physics.SyncTransforms();
 }
 void DressVerge(){
  var rng=new System.Random(911702);var road=ElevenLand.NorthRoad;
  for(int i=1;i<road.Length;i++){Vector2 a=new Vector2(road[i-1].x,road[i-1].z),b=new Vector2(road[i].x,road[i].z);float len=Vector2.Distance(a,b);if(len<12)continue;Vector2 right=new Vector2(-(b-a).y,(b-a).x).normalized;int n=Mathf.CeilToInt(len/13);
   for(int j=0;j<n;j++){Vector2 mid=Vector2.Lerp(a,b,(j+.5f)/n);int zone=ElevenLand.Area(mid.x,mid.y);if(zone>5)continue;
    for(int k=0;k<(zone==1?5:11);k++){int sign=k%2==0?-1:1;Vector2 pt=mid+right*sign*DRand(rng,5.5f,12.7f)+(b-a).normalized*DRand(rng,-4,4);int v=rng.Next(4);
     string key=zone==1?"salt":zone==0||zone==5?"frost":zone==3?k%4==0?"heather":"flowers":zone==4?"reed":"grass";
     float h=zone==1?DRand(rng,.22f,.42f):zone==0||zone==5?DRand(rng,.23f,.52f):DRand(rng,.35f,.85f);
     int mat=key=="salt"?110:key=="flowers"||key=="heather"?100:143;PlaceDress(zone,key,pt.x,pt.y,h,DRand(rng,0,360),mat,false,true,v);
    }
   }
  }
 }
 void DressFeaturePockets(){
  var rng=new System.Random(7718);
  // A dense, hand-authored distribution of diverse plants on the inner edges of each living district.
  for(int z=2;z<=4;z++){
   float ox=ElevenLand.OriginX(z),oz=ElevenLand.OriginZ(z);
   for(int side=-1;side<=1;side+=2)for(int k=0;k<9;k++){
    float gx=ox+side*(z==4?34:17+DRand(rng,3,19)),gz=oz-47+k*11+DRand(rng,-3,3);
    for(int j=0;j<15;j++){
     float x=gx+DRand(rng,-4.2f,4.2f),d=gz+DRand(rng,-4.2f,4.2f);
     string key=z==4?(j%4==0?"bush":"reed"):(j%7==0?"tree":j%3==0?"bush":"flowers");
     float h=key=="tree"?DRand(rng,3.8f,6.6f):key=="bush"?DRand(rng,.95f,1.9f):DRand(rng,.4f,.9f);
     PlaceDress(z,key,x,d,h,DRand(rng,0,360),key=="tree"||key=="bush"?11:key=="reed"?143:100,key=="tree",key=="reed"||key=="flowers",rng.Next(4));
    }
   }
  }
  // Camp supply islands at the existing ridge, and identifiable ruins in the barren districts.
  for(int z=0;z<=5;z++){
   if(z==2||z==3||z==4)continue;
   float ox=ElevenLand.OriginX(z),oz=ElevenLand.OriginZ(z);int groups=z==0?4:3;
   for(int k=0;k<groups;k++){
    float x=ox+(k%2==0?-1:1)*(26+8*k),d=oz+(k<2?36+10*k:-28);
    bool placed=false;for(int n=0;n<16&&!placed;n++){float gx=x+DRand(rng,-8,8),gz=d+DRand(rng,-8,8);
     string prop=z==0?"shelter":z==1?"relay":"column";float height=z==0?2.5f:z==1?6.8f:2.8f;
     if(!PlaceDress(z,prop,gx,gz,height,DRand(rng,0,360),z==5?142:150,z!=0,false,k))continue;
     placed=true;
     string[] keys=z==0?new[]{"Crate","Bags","Barrel","Pallet","Pipes","Wheels_Stack"}:z==1?new[]{"Pipes","Crate","Pallet_Broken","salt","Rock_1"}:new[]{"rubble","Rock_1","Pipes","Rock_2"};
     for(int q=0;q<keys.Length;q++){
      float angle=q*6.283f/keys.Length;float rr=3.1f+DRand(rng,0,1.7f);float h=keys[q]=="Pipes"?1.1f:keys[q]=="Rock_2"?1.7f:keys[q]=="Pallet"||keys[q]=="Pallet_Broken"?.31f:.65f;
      PlaceDress(z,keys[q],gx+Mathf.Cos(angle)*rr,gz+Mathf.Sin(angle)*rr,h,DRand(rng,0,360),z==0?151:z==1?150:142,true,false,q%4);
     }
    }
   }
  }
 }
 void DressHome(){
  // Final-state-only low furniture; find genuinely clear paving outside the route.
  var rng=new System.Random(2142);string[] keys={"Bench_2","Bags","Crate","Cauldron","Barrel"};int found=0;
  for(int i=0;i<90&&found<keys.Length;i++){
   float x=(i%2==0?-1:1)*DRand(rng,5.3f,13),z=DRand(rng,-4,17);
   string key=keys[found];float h=key=="Bench_2"?.85f:key=="Cauldron"?.36f:.44f;
   if(PlaceDress(6,key,x,z,h,0,151,false,true,0))found++;
  }
 }
 void BuildNorthernDressing(){
  if(northernDressing)return;
  northernDressing=Node("Northern environmental storytelling",world.map,Vector3.zero);
  epilogueDressing=Node("Epilogue details",world.map,Vector3.zero);
  InitDressReservations();var rng=new System.Random(1172026);
  for(int zone=0;zone<6;zone++)DressLandmarks(zone);
  var road=ElevenLand.NorthRoad;
  // Continuous roadside biomes with authored focal objects and seeded natural clusters.
  for(int i=1;i<road.Length;i++){
   var a=new Vector2(road[i-1].x,road[i-1].z);var b=new Vector2(road[i].x,road[i].z);
   float length=Vector2.Distance(a,b);if(length<24)continue;
   Vector2 n=new Vector2(-(b-a).y,(b-a).x).normalized;
   int count=Mathf.Max(1,Mathf.CeilToInt(length/37));
   for(int j=0;j<count;j++){
    Vector2 p=Vector2.Lerp(a,b,(j+.5f)/count);
    int zone=ElevenLand.Area(p.x,p.y);if(zone>5)continue;
    for(int sign=-1;sign<=1;sign+=2){Vector2 g=p+n*sign*DRand(rng,13,30);DressScatter(zone,g.x,g.y,26,11,rng);}
   }
  }
  // Distinct local districts: dense cultivation, sparse salt, vegetation around ravines and lake.
  for(int zone=0;zone<6;zone++){
   float x=ElevenLand.OriginX(zone),z=ElevenLand.OriginZ(zone);
   for(int k=0;k<12;k++){float a=k*2.39996f,rad=DRand(rng,24,60);DressScatter(zone,x+Mathf.Cos(a)*rad,z+Mathf.Sin(a)*rad,zone==2||zone==3||zone==4?33:22,DRand(rng,8,15),rng);}
  }
  // Epilogue only: everyday supplies around the familiar city square, not new events.
  DressVerge();DressFeaturePockets();DressHome();
  FlushDressing();DenseMeadows();SaltPools();epilogueDressing.gameObject.SetActive(false);
  for(int i=0;i<7;i++)Debug.Log("NORTH-DRESS zone="+i+" count="+dressingCount[i]);
  foreach(var g in dressingRecords.GroupBy(x=>x.kind))Debug.Log("NORTH-KIND "+g.Key+" "+g.Count());Debug.Log("NORTH-DRESS total="+dressingRecords.Count+" rejected="+dressingRejected+" solid="+dressingRecords.Count(x=>x.solid));
 }
 Mesh Crag(int variant){
  string key="crag"+variant;if(dressMeshes.TryGetValue(key,out var old))return old;
  int rows=14,sides=32;var vertices=new Vector3[(rows+1)*sides];var colors=new Color32[vertices.Length];var uv=new Vector2[vertices.Length];var triangles=new List<int>();
  for(int j=0;j<=rows;j++){float t=j/(float)rows;for(int k=0;k<sides;k++){
   float a=k*Mathf.PI*2/sides;float taper=Mathf.Pow(1-t,.72f)*.94f+.055f;
   float noise=.88f+.17f*Mathf.Sin(a*3+variant*1.7f+t*7)+.1f*Mathf.Sin(a*7+t*17+variant)+.052f*Mathf.Sin(a*13+t*29);
   float rad=taper*noise;
   float x=Mathf.Cos(a)*rad+.18f*t*Mathf.Sin(variant+1),z=Mathf.Sin(a)*rad*.78f+.13f*t*Mathf.Cos(variant);
   float y=t*(1+.07f*Mathf.Sin(a*3+variant)*t);
   int id=j*sides+k;vertices[id]=V(x,y,z);uv[id]=new Vector2(a*.75f,t*3);colors[id]=Color.Lerp(new Color(.29f,.32f,.34f),new Color(.65f,.68f,.67f),.43f+.22f*Mathf.Sin(t*14+Mathf.Sin(a*4))*Mathf.Cos(a));
   if(j<rows){int n=j*sides+(k+1)%sides;triangles.Add(id);triangles.Add(id+sides);triangles.Add(n+sides);triangles.Add(id);triangles.Add(n+sides);triangles.Add(n);}
  }}
  var mesh=new Mesh{name=key,vertices=vertices,colors32=colors,uv=uv,triangles=triangles.ToArray()};mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();return dressMeshes[key]=mesh;
 }
 void NaturalCrag(Transform root,int region,float x,float d,float width,float height,int variant){
  Mesh m=Crag(variant);float y=ElevenLand.Ground(region,x,d,true,true);for(int k=0;k<8;k++){float a=k*6.283f/8;float q=ElevenLand.Ground(region,x+width*.68f*Mathf.Cos(a),d+width*.68f*Mathf.Sin(a),true,true);if(!float.IsNaN(q))y=Mathf.Min(y,q);}
  if(float.IsNaN(y))return;
  var t=Surface("Grounded rock massif",root,m,142);t.localPosition=V(x,y-.25f,d);t.localScale=V(width,height,width*.9f);t.localRotation=Quaternion.Euler(0,variant*73,0);
 }
 void NorthPlateauPlatform(Transform root){
  var v=new List<Vector3>();var colors=new List<Color32>();var uv=new List<Vector2>();var ix=new List<int>();const int ring=7,n=64;
  for(int rr=0;rr<=ring;rr++)for(int j=0;j<n;j++){float a=j*2*Mathf.PI/n,r=rr*9f/ring,x=r*Mathf.Cos(a),z=r*Mathf.Sin(a);float y=ElevenLand.Ground(5,x,z,true,true)+.032f;
   v.Add(V(x,y,z));uv.Add(new Vector2(x,z)*.30f);float shade=.36f+.08f*Mathf.PerlinNoise(x*.55f+4,z*.55f+20);colors.Add(new Color(shade,shade*1.06f,shade*1.12f));
   if(rr==ring)continue;int k=rr*n+j,m=rr*n+(j+1)%n;ix.Add(k);ix.Add(m+n);ix.Add(k+n);ix.Add(k);ix.Add(m);ix.Add(m+n);}
  var mesh=new Mesh{name="Contoured ancient platform",indexFormat=IndexFormat.UInt32};mesh.SetVertices(v);mesh.SetTriangles(ix,0);mesh.SetColors(colors);mesh.SetUVs(0,uv);mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
  var deck=Surface("Dark stone platform",root,mesh,104);var dark=new Material(world.Paint(104));dark.color=new Color(.37f,.38f,.39f);deck.GetComponent<MeshRenderer>().sharedMaterial=dark;
 }
 void PlateauCable(Transform root,float x,float d,float gy){
  Vector3 from=V(x,gy+.12f,d);
  for(int i=1;i<=8;i++){float t=i/8f,xx=x*(1+t*1.9f),zz=d*(1+t*1.9f);float y=ElevenLand.Ground(5,xx,zz,true,true);if(float.IsNaN(y))break;Vector3 to=V(xx,y+.10f,zz);XIRod(root,from,to,.095f,150);from=to;}
 }
 void GreenhouseRibs(Transform root){
  // Each broken roof rib starts at an existing structural post, not mid-air.
  for(int k=0;k<18;k+=3){
   float angle=(k+.5f)*Mathf.PI/9,x=23*Mathf.Sin(angle),z=23*Mathf.Cos(angle);
   for(int i=0;i<12;i++){float t=i/12f,u=(i+1)/12f;
    Vector3 a=V(x*(1-.36f*t),6.1f+2.0f*Mathf.Sin(t*Mathf.PI/2),z*(1-.36f*t));
    Vector3 b=V(x*(1-.36f*u),6.1f+2.0f*Mathf.Sin(u*Mathf.PI/2),z*(1-.36f*u));
    XIRod(root,a,b,.065f,148);
   }
  }
 }
 Material northernVegetation;
 Material NorthVegetation(){if(northernVegetation)return northernVegetation;var shader=Resources.Load<Shader>("NorthernVegetation");northernVegetation=shader?new Material(shader){name="Grounded northern vegetation"}:world.Paint(100);return northernVegetation;}
 int meadowBlades,meadowPatches;
 void DenseMeadows(){
  var rng=new System.Random(47117);
  for(int region=2;region<=4;region++){
   float ox=ElevenLand.OriginX(region),oz=ElevenLand.OriginZ(region);
   for(int side=-1;side<=1;side+=2)for(int row=0;row<9;row++){
    float gx=ox+side*(region==4?35:16+row%3*11),gz=oz-44+row*10;
    var f=new Form();int added=0;
    for(int j=0;j<230;j++){
     float x=gx+DRand(rng,-5.3f,5.3f),z=gz+DRand(rng,-4.6f,4.6f);
     if(DressReserve(region,new Vector2(x,z),.06f,true)==false||ElevenLand.DeepWater(x,z))continue;
     float y=Relief.Height(x,z);if(float.IsNaN(y)||!Physics.Raycast(V(x,y+.58f,z),Vector3.down,out var hit,1.15f,1<<8,QueryTriggerInteraction.Ignore)||hit.normal.y<.6f||Mathf.Abs(hit.point.y-y)>.12f)continue;
     Vector3 p=hit.point+Vector3.up*.008f;bool overlap=false;foreach(var b in dressingSolid)if(b.Contains(p+Vector3.up*.1f)){overlap=true;break;}if(overlap)continue;
     float h=DRand(rng,.14f,region==4?.68f:.58f),w=DRand(rng,.018f,.035f),a=DRand(rng,0,6.283f);Vector3 axis=V(Mathf.Cos(a)*w,0,Mathf.Sin(a)*w),top=p+V(DRand(rng,-.08f,.08f),h,DRand(rng,-.08f,.08f));
     Color c=region==4?new Color(.32f,.39f,.20f):region==3?new Color(.18f,.34f,.12f):new Color(.16f,.39f,.14f);c*=DRand(rng,.74f,1.23f);
     f.Quad(p-axis,p+axis,top+axis*.13f,top-axis*.13f,c);
     // UV.y is local height in procedural meshes; dense patches are grounded independently.
     if(region==3&&j%6==0){Color flower=j%3==0?new Color(.82f,.51f,.17f):j%3==1?new Color(.66f,.18f,.28f):new Color(.43f,.46f,.79f);f.Blob(top,V(.052f,.028f,.052f),flower,rng,5);}
     added++;
    }
    if(added<12)continue;
    var mesh=f.Finish("Conforming meadow");var uv=mesh.uv;var verts=mesh.vertices;for(int i=0;i<uv.Length;i++){float g=Relief.Height(verts[i].x,verts[i].z);uv[i]=new Vector2(0,float.IsNaN(g)?0:Mathf.Clamp01(verts[i].y-g));}mesh.uv=uv;mesh.UploadMeshData(true);
    var node=Surface("Ground-conforming field",northernDressing,mesh,100,12);var render=node.GetComponent<MeshRenderer>();render.sharedMaterial=NorthVegetation();render.shadowCastingMode=ShadowCastingMode.Off;
    var lod=node.gameObject.AddComponent<LODGroup>();lod.SetLODs(new[]{new LOD(.025f,new Renderer[]{render})});lod.RecalculateBounds();meadowBlades+=added;meadowPatches++;dressingCount[region]++;
   }
  }
  Debug.Log("NORTH-DRESS meadow patches="+meadowPatches+" grounded stems="+meadowBlades);
 }
 Material northGroundMaterial;
 Material NorthGroundMaterial(){if(northGroundMaterial)return northGroundMaterial;var shader=Resources.Load<Shader>("NorthernGround");if(!shader||!shader.isSupported)return world.Paint(153);northGroundMaterial=new Material(shader){name="Northern biome terrain"};
 northGroundMaterial.SetTexture("_Soil",Resources.Load<Texture2D>("forest_ground_04_diff"));northGroundMaterial.SetTexture("_Rock",Resources.Load<Texture2D>("rocky_terrain_02_diff"));northGroundMaterial.SetTexture("_Mud",Resources.Load<Texture2D>("brown_mud_leaves_01_diff"));northGroundMaterial.SetTexture("_EarthNormal",Resources.Load<Texture2D>("brown_mud_leaves_01_nor_gl"));northGroundMaterial.SetTexture("_RockNormal",Resources.Load<Texture2D>("rocky_terrain_02_nor_gl"));return northGroundMaterial;}
 void NorthAtmosphere(int areaOverride=-1){
  int r=areaOverride>=0?areaOverride:ElevenLand.Area(side,z);Color c;float haze;
  switch(r){case 0:c=new Color(.87f,.84f,.76f);haze=.009f;break;case 1:c=new Color(.96f,.97f,1);haze=.0045f;break;case 2:c=new Color(.97f,.94f,.79f);haze=.0038f;break;case 3:c=new Color(1,.88f,.72f);haze=.0047f;break;case 4:c=new Color(.79f,.91f,1);haze=.0065f;break;case 5:c=new Color(1,.91f,.77f);haze=.0037f;break;default:return;}
  if(eleven.Current.kind=="Rest"){c=Color.Lerp(c,new Color(.62f,.72f,.93f),.43f);haze+=.002f;sun.intensity=.85f;}else sun.intensity=1.08f;
  sun.color=c;Shader.SetGlobalColor("_Day",c);RenderSettings.fogDensity=haze;
  RenderSettings.fogColor=Color.Lerp(new Color(.60f,.72f,.82f),c,r==5?.71f:r==1?.52f:.25f);cam.backgroundColor=RenderSettings.fogColor;
 }
 void SaltPools(){
  var shader=Resources.Load<Shader>("NorthernWater");if(!shader)return;var mat=new Material(shader){name="Shallow salt-water mirror"};mat.color=new Color(.72f,.80f,.83f,.53f);
  // Paint shallow, unwalkable depressions, never the dry main trail.
  for(int k=0;k<8;k++){
   float x=ElevenLand.OriginX(1)+(k%2==0?1:-1)*(10+(k%4)*4),z=ElevenLand.OriginZ(1)-16+k*4.6f;
   if(NorthRoadDistance(x,z)<7)continue;
   float y=ElevenLand.NorthTerrain(x,z),level=Mathf.Min(ElevenLand.SiteY(1)+.08f,y+.22f);
   var v=new List<Vector3>();var tris=new List<int>();var uv=new List<Vector2>();v.Add(V(x,level,z));uv.Add(Vector2.zero);
   for(int j=0;j<48;j++){float a=j*Mathf.PI/24,rx=2.4f,rz=1.4f;float px=x+rx*Mathf.Cos(a),pz=z+rz*Mathf.Sin(a);float g=ElevenLand.NorthTerrain(px,pz);v.Add(V(px,Mathf.Max(level,g+.018f),pz));uv.Add(new Vector2(px,pz));tris.Add(0);tris.Add((j+1)%48+1);tris.Add(j+1);}
   var mesh=new Mesh{name="Salt puddle "+k};mesh.SetVertices(v);mesh.SetTriangles(tris,0);mesh.SetUVs(0,uv);mesh.RecalculateNormals();mesh.RecalculateBounds();
   var node=Surface("Salt mirror",northernDressing,mesh,101);node.GetComponent<MeshRenderer>().sharedMaterial=mat;node.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;dressingCount[1]++;
  }
 }
 void UpdateEpilogueDressing(){
  if(epilogueDressing){bool on=eleven!=null&&eleven.Passed("foundCross");if(epilogueDressing.gameObject.activeSelf!=on)epilogueDressing.gameObject.SetActive(on);}
 }
}
}