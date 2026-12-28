using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using UnityEngine;
namespace Eteria {
[Serializable] public class RoadSite {
 public string name;
 public float x,z,yaw,scale,baseY;
 public Vector2 Point=>new Vector2(x,z);
}
[Serializable] public class RoadLayout { public RoadSite[] props,foes; }
sealed class RoadModel {
 public readonly Mesh mesh;
 public readonly Vector3[][][] clips;
 public RoadModel(string name,BinaryReader b,float scale=.00025f){
  int n=b.ReadInt32(),k=b.ReadInt32(),m=b.ReadInt32();
  var c=new Color32[n];var ix=new int[k];var p=new Vector3[n];
  for(int i=0;i<n;i++)c[i]=new Color32(b.ReadByte(),b.ReadByte(),b.ReadByte(),255);
  for(int i=0;i<k;i++)ix[i]=b.ReadUInt16();
  clips=new Vector3[m][][];
  for(int a=0;a<m;a++){
   var frames=clips[a]=new Vector3[b.ReadInt32()][];
   for(int j=0;j<frames.Length;j++){
    var pose=frames[j]=new Vector3[n];
    for(int i=0;i<n;i++)pose[i]=new Vector3(b.ReadInt16(),b.ReadInt16(),b.ReadInt16())*scale;
   }
  }
  if(m>0)p=clips[0][0];
  else for(int i=0;i<n;i++)p[i]=new Vector3(b.ReadSingle(),b.ReadSingle(),b.ReadSingle());
  mesh=new Mesh{name=name,vertices=p,colors32=c,triangles=ix};mesh.RecalculateNormals();
  var uv=new Vector2[n];var normal=mesh.normals;
  for(int i=0;i<n;i++){
   var q=p[i];var v=normal[i];
   uv[i]=Mathf.Abs(v.y)>.67f?new Vector2(q.x,q.z):new Vector2(Mathf.Abs(v.x)>.67f?q.z:q.x,q.y);
  }
  mesh.uv=uv;mesh.RecalculateTangents();mesh.RecalculateBounds();
 }
}
sealed class RoadWorld {
 public readonly RoadSite[] sites;
 public readonly Dictionary<string,RoadModel> models=new Dictionary<string,RoadModel>();
 readonly World world;
 sealed class Sector {
  public readonly List<RoadSite> props=new List<RoadSite>();
  public Transform root;
  public int area;
 }
 readonly Dictionary<int,Sector> sectors=new Dictionary<int,Sector>();
 bool dirty=true;
 int previous=-1;
 public RoadWorld(World w){
  world=w;
  var layout=JsonUtility.FromJson<RoadLayout>(Resources.Load<TextAsset>("road_layout").text);
  sites=layout.foes;
  // The IV data files retain author-space coordinates. Keep the exact IDs and order.
  foreach(var p in sites)if(p.z>=900&&p.z<=1192)p.z+=Valley.Origin-1000;
  foreach(var p in layout.props)if(p.z>=900&&p.z<=1192)p.z+=Valley.Origin-1000;
  foreach(string file in new[]{"road","grove","ages"})using(var b=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>(file).bytes))){
   if(b.ReadInt32()!=101)throw new InvalidDataException("Road library");
   int n=b.ReadInt32();
   for(int i=0;i<n;i++){
    var name=Encoding.UTF8.GetString(b.ReadBytes(b.ReadInt32()));
    models.Add(name,new RoadModel(name,b,file=="ages"?1f/1800:.00025f));
   }
   if(b.BaseStream.Position!=b.BaseStream.Length)throw new InvalidDataException("Road size");
  }
  foreach(var p in layout.props){
   int index=(int)(p.z/50)*16+Area(p.z);
   if(!sectors.TryGetValue(index,out var cell))sectors[index]=cell=new Sector{area=Area(p.z)};
   cell.props.Add(p);
  }
 }
 public static int Area(float z)=>z<900?1:z<3000?4:z<6045?5:z<8300?7:z<9000?8:10;
 float Ground(float x,float z,float fallback){
  float h=Relief.Height(x,z);
  return float.IsNaN(h)||Mathf.Abs(h-fallback)>.77f?fallback:h;
 }
 void Place(RoadSite p,Transform root){
  var m=models[p.name].mesh;
  float y=p.baseY==0?Relief.Height(p.x,p.z):p.baseY==1?0:p.baseY;
  if(float.IsNaN(y)||p.z<900&&y< -1.28f)return;
  var rotation=Quaternion.Euler(0,p.yaw,0);
  var s=m.bounds.extents*p.scale;
  if(p.baseY==0){
   float step=Mathf.Clamp(Mathf.Max(s.x,s.z)*.68f,.21f,1.15f);
   var up=new Vector3(Ground(p.x-step,p.z,y)-Ground(p.x+step,p.z,y),2*step,Ground(p.x,p.z-step,y)-Ground(p.x,p.z+step,y));
   rotation=Quaternion.FromToRotation(Vector3.up,Vector3.RotateTowards(Vector3.up,up.normalized,.32f,0))*rotation;
  }
  // Sample the four corners of each wreck again after aligning its body with the road.
  if(p.name.StartsWith("Vehicle")){
   float low=0;
   for(int i=0;i<4;i++){
    Vector3 d=rotation*new Vector3(s.x*(i<2?-.78f:.78f),0,s.z*(i%2==0?-.67f:.67f));
    low=Mathf.Min(low,Ground(p.x+d.x,p.z+d.z,y)-y-d.y);
   }
   y+=Mathf.Max(-.24f,low);
  }
  var pos=new Vector3(p.x,y-.025f,p.z);
  // Leave the full rotated footprint outside the travelled strip.
  float span=Mathf.Abs((rotation*Vector3.right).x)*s.x+Mathf.Abs((rotation*Vector3.up).x)*s.y+Mathf.Abs((rotation*Vector3.forward).x)*s.z;
  float pivot=pos.x+(rotation*(m.bounds.center*p.scale)).x;
  if(p.z>=5340&&p.z<=5790&&Mathf.Abs(pivot-Profile.Center(p.z-3000))<span+2.7f||
     p.z>=9000&&p.z<10060&&Mathf.Abs(pivot)<span+2.1f)return;
  bool solid=s.y>.163f&&p.baseY==0;if(solid&&EteriaGame.DistrictRoadReserved(new Vector2(pos.x,pos.z),Mathf.Sqrt(s.x*s.x+s.z*s.z)))return;
  // Buildings, trunks, lamps and rock meshes on layer 9 take precedence over set dressing.
  if(p.baseY==0&&Physics.CheckBox(pos+rotation*(m.bounds.center*p.scale),s*.94f,rotation,1<<9,QueryTriggerInteraction.Ignore))return;
  var obj=new GameObject(p.name);var t=obj.transform;t.SetParent(root,false);
  t.SetPositionAndRotation(pos,rotation);t.localScale=Vector3.one*p.scale;
  obj.AddComponent<MeshFilter>().sharedMesh=m;
  bool timber=p.name=="Bench_2"||p.name=="Bags"||p.name=="Crate"||p.name=="Cart"||p.name=="Well"||p.name.StartsWith("Rock")||p.name.StartsWith("Pallet")||p.name=="Fence"||p.name=="Hay"||p.name=="MarketStand_1";
  obj.AddComponent<MeshRenderer>().sharedMaterial=world.Paint(timber?151:150);
  if(solid){
   obj.layer=9;
   obj.AddComponent<MeshCollider>().sharedMesh=m;
  }
 }
 // Neighbourhood culling keeps parked vehicles off the draw list in distant chapters.
 public void Stream(float z,int area,bool detail){
  int index=(int)(z/50),token=area*10000+index+(detail?1000:0);
  if(!dirty&&token==previous)return;
  dirty=false;previous=token;
  foreach(var pair in sectors){
   var cell=pair.Value;
   bool on=cell.area==area&&Math.Abs(pair.Key/16-index)<=(detail?3:2);
   if(on&&!cell.root){
    cell.root=new GameObject("Дорога "+pair.Key).transform;
    cell.root.SetParent(world.map,false);
    foreach(var p in cell.props)Place(p,cell.root);
   }
   if(cell.root&&cell.root.gameObject.activeSelf!=on){cell.root.gameObject.SetActive(on);if(on)foreach(Transform child in cell.root)if(child.gameObject.activeSelf&&child.gameObject.layer==9){var render=child.GetComponent<Renderer>();if(render){var b=render.bounds;if(EteriaGame.DistrictRoadReserved(new Vector2(b.center.x,b.center.z),Mathf.Sqrt(b.extents.x*b.extents.x+b.extents.z*b.extents.z)))child.gameObject.SetActive(false);}}}
  }
  Physics.SyncTransforms();
 }
}
}
