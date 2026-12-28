using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Eteria {
[Serializable] public class TrailInstance {public string name; public float[] p,s; public float yaw;}
[Serializable] public class ReachLayout {public Placement[] items;public TrailInstance[] instances;}
public sealed class Reach {
 public readonly Transform root;
 public readonly Light orb,caseGlow;
 public readonly Transform[] relic=new Transform[3],passes=new Transform[3];
 public readonly Dictionary<string,Transform> nodes=new Dictionary<string,Transform>();
 public Transform this[string key]=>nodes[key];
 public static Vector3 At(float s,float dx=0,float lift=0)=>World.Ground(Profile.Center(s)+dx,s+Profile.Origin)+Vector3.up*lift;
 public static Vector3 Pos(float x,float s,float lift=0)=>World.Ground(x,s+Profile.Origin)+Vector3.up*lift;
 static Vector3 Read(BinaryReader f)=>new Vector3(f.ReadSingle(),f.ReadSingle(),f.ReadSingle());
 static Vector3 P(float[] v)=>new Vector3(v[0],v[1],v[2]);
 static Light Lamp(Transform t,string name,Color color,float range){
  var l=new GameObject(name).AddComponent<Light>();l.transform.SetParent(t,false);
  l.type=LightType.Point;l.shadows=LightShadows.None;l.range=range;l.color=color;l.intensity=0;return l;
 }
 public Transform distant,basin,service; public bool KeepOpen;
 public void Service(World world,bool active){
  active|=KeepOpen;
  if(active&&!service){
   service=new GameObject("VIII • Сервисный тоннель").transform;
   service.SetParent(root,false);service.localPosition=new Vector3(0,ServiceRoute.Floor,ServiceRoute.Delta);service.gameObject.SetActive(false);
   LoadPack(world,"service",service);
  }
  if(service)service.gameObject.SetActive(active);
 }
 public void SwitchBasin(World world,bool active){
  active|=KeepOpen;
  if(active&&!basin){
   basin=new GameObject("VII • Кольцо связи").transform;
   basin.SetParent(root,false);basin.gameObject.SetActive(false);
   Profile.Extend(Resources.Load<TextAsset>("relay_profile").bytes);
   LoadPack(world,"relay",basin);
  }
  Profile.UseBasin(active);
  distant.gameObject.SetActive(!active);
  if(basin)basin.gameObject.SetActive(active);
 }
 public Transform crossing;
 public void EnableLine(World world,bool on){
  on|=KeepOpen;
  if(on&&!crossing){
   crossing=new GameObject("IX • X — Северная линия").transform;
   crossing.SetParent(root,false);crossing.gameObject.SetActive(false);
   LoadPack(world,"crossing",crossing);
  }
  if(crossing)crossing.gameObject.SetActive(on);
  if(basin)this["rampart0"].gameObject.SetActive(!on);
 }
 public Reach(World world){
  Profile.Load(Resources.Load<TextAsset>("profile").bytes);
  root=new GameObject("Север • V–VI").transform;root.SetParent(world.map,false);
  root.position=Vector3.forward*Profile.Origin;root.gameObject.SetActive(false);
  distant=new GameObject("Котловина • дальний план").transform;
  distant.SetParent(root,false);LoadPack(world,"reach",root);
  orb=Lamp(root,"Мана",new Color(.22f,.86f,1),16);
  caseGlow=Lamp(root,"Отражение",new Color(1,.53f,.14f),8);
  for(int i=0;i<3;i++){relic[i]=this[i==0?"bars":i==1?"gems":"seals"];passes[i]=this["pass"+i];}
  this["dais"].position=At(2304);this["ashes"].position=At(45);this["bread"].position=At(44,1.21f,.041f);
  foreach(string name in new[]{"lid","led"})this[name].SetParent(this["case"],false);
  this["lid"].localPosition=new Vector3(0,.25f,.346f);this["led"].localPosition=new Vector3(0,.134f,-.402f);
 }
 void LoadPack(World world,string pack,Transform container){
  var layout=JsonUtility.FromJson<ReachLayout>(Resources.Load<TextAsset>(pack+"_layout").text);
  using(var f=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>(pack).bytes))){
   int count=f.ReadInt32();if(count!=layout.items.Length)throw new InvalidDataException();
   foreach(var e in layout.items){
    var t=new GameObject(e.name).transform;nodes.Add(e.name,t);
    bool distantMesh=pack=="reach"&&(e.name=="basin"||e.name=="ring"||e.name=="ruins"||e.name.StartsWith("skeleton"));
    t.SetParent(distantMesh?distant:container,false);t.localPosition=e.Position;
    int n=f.ReadInt32();var v=new Vector3[n];var normal=new Vector3[n];var uv=new Vector2[n];var color=new Color32[n];
    for(int i=0;i<n;i++){
     v[i]=Read(f);normal[i]=Read(f);
     if(pack=="crossing"&&e.name=="line.ridge"){float x=e.Position.x+v[i].x,z=Profile.Origin+e.Position.z+v[i].z;float d=z-3000;float original=Mathf.Min(0,(d-8512)*.22f)-2+.137f*(d-8512)+2.1f*Mathf.Sin(d*.044f+x*.029f)+1.16f*Mathf.Sin(d*.07f+x*.093f);v[i].y+=ElevenLand.RidgeRaw(x,z)-original;}if(pack=="service"){
      float d=e.Position.z+v[i].z-5400;
      // Match the shaft head to the sill, retaining the physical ladder and handrails.
      if(e.name=="srv.shaft")v[i].y*=19f/26;
      
      float a=Mathf.Clamp01((d-264)/2)*Mathf.Clamp01((285-d)/3);
      if(a>0)v[i].x=2.5f-e.Position.x+(v[i].x+e.Position.x-2.5f)*(1+.72f*a);
     }
     if(pack=="reach"&&e.group!="template")v[i].x=Profile.Widen(v[i].x+e.Position.x,v[i].z+e.Position.z)-e.Position.x;
     if(e.name.StartsWith("girders")){
      float d=v[i].z+e.Position.z,c=Profile.Center(d);
      v[i].x+=(v[i].x+e.Position.x-c)*.26f;
     }
     // Retain the blue frame. Remove the original decorative dead-end stair insert
     // below its sill, as the real service ladder now occupies that space.
     if(e.name=="hull"&&v[i].z< -21&&Mathf.Abs(v[i].x)<4)
      v[i].x=Mathf.Sign(v[i].x)*Mathf.Lerp(2.25f,4,Mathf.InverseLerp(.62f,4,Mathf.Abs(v[i].x)));
     if(e.name=="line.station"&&i>=24&&i<912)v[i].x-=2.25f;
     if(e.name=="line.numbers"&&i<24&&v[i].y<0)v[i].y=3.1f;
     if(e.name=="line.arch"&&v[i].z>33.7f&&v[i].z<34.3f&&v[i].y<0)v[i].y=3;
     if(e.name=="line.barriers"&&i>=696)v[i].x-=5;
     if(pack=="crossing"&&e.name=="line.walkway")v[i].x=3.56f+(v[i].x-3.65f)*1.48f;uv[i]=new Vector2(f.ReadSingle(),f.ReadSingle());
     color[i]=new Color(f.ReadSingle(),f.ReadSingle(),f.ReadSingle());
    }
    // Each bank is a strip of eight vertices per cross section. Keep the inner
    // seam against ground0, roll over the crest, then descend on its far side.
    bool approach=pack=="reach"&&e.name.StartsWith("ridge")&&n%8==0&&v[0].z<496;
    if(approach)for(int row=0;row<n;row+=8){
     var foot=v[row];float d=foot.z;
     float weight=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(276,496,d));
     float height=Mathf.Lerp(0,22+5*Mathf.Sin(d*.039f+Mathf.Sign(foot.x))+3*Mathf.Sin(d*.084f),Mathf.SmoothStep(0,1,d/112));
     for(int k=1;k<8;k++){
      ref var point=ref v[row+k];float u=k/7f;
      float breadth=1+Mathf.SmoothStep(0,1,d/105)*1.42f;
      float hill=foot.y+height*Mathf.Sin(u*Mathf.PI)-u*u*6;
      point.x=Mathf.Lerp(point.x,foot.x+(point.x-foot.x)*breadth,weight);
      point.y=Mathf.Lerp(point.y,hill,weight);
     }
    }
    var mesh=new Mesh{name=e.name,indexFormat=n>65534?IndexFormat.UInt32:IndexFormat.UInt16};
    mesh.vertices=v;mesh.uv=uv;mesh.normals=normal;mesh.colors32=color;
    mesh.subMeshCount=f.ReadInt32();var mats=new Material[mesh.subMeshCount];
    for(int i=0;i<mats.Length;i++){
     mats[i]=world.Paint(f.ReadInt32());
     var ids=new int[f.ReadInt32()];Buffer.BlockCopy(f.ReadBytes(ids.Length*4),0,ids,0,ids.Length*4);if(e.name=="shaft"){
      int used=0;
      for(int t0=0;t0<ids.Length;t0+=3){
       if(ids[t0]>=168||ids[t0+1]>=168||ids[t0+2]>=168)continue;
       ids[used++]=ids[t0];ids[used++]=ids[t0+1];ids[used++]=ids[t0+2];
      }
      System.Array.Resize(ref ids,used);
     }
     mesh.SetTriangles(ids,i,false);
    }
    if(pack=="service"||pack=="crossing"||e.name=="hull"||approach)mesh.RecalculateNormals();mesh.RecalculateBounds();mesh.RecalculateTangents();
    t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
    var renderer=t.gameObject.AddComponent<MeshRenderer>();renderer.sharedMaterials=mats;
    if(e.group=="ground"||e.group=="wall"||e.group=="path"||e.name.StartsWith("tuft"))renderer.shadowCastingMode=ShadowCastingMode.Off;
    if(e.group=="template")t.gameObject.SetActive(false);
    if(e.group=="ground"||e.group=="wall"||e.group=="building"||e.group=="solid"||e.name=="dais"||e.name=="grille"){
     t.gameObject.layer=e.group=="ground"||e.group=="wall"?8:9;
     t.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh;
    }
   }
   if(f.BaseStream.Position!=f.BaseStream.Length)throw new InvalidDataException();
  }
  foreach(var e in layout.instances){
   // Old distant backdrop spires extended straight through the coastal route and service tunnel.
   if(e.name.StartsWith("basalt")&&(e.p[2]>5210||Mathf.Abs(e.p[0])>400||Mathf.Abs(e.p[2]-4100)<14&&Mathf.Abs(e.p[0])<12))continue;
   var t=UnityEngine.Object.Instantiate(this[e.name],pack=="reach"&&e.p[2]>=3100?distant:container,false);
   t.localPosition=P(e.p);t.localScale=P(e.s);t.localRotation=Quaternion.Euler(0,e.yaw,0);
   if(e.name=="pylon"||e.name.StartsWith("basalt")||e.name.StartsWith("gantry")||e.name=="span"){
    t.gameObject.layer=9;
    if(!t.GetComponent<MeshCollider>())t.gameObject.AddComponent<MeshCollider>().sharedMesh=t.GetComponent<MeshFilter>().sharedMesh;
   }
   if(e.name=="line.pier"&&(e.p[2]==7830||e.p[2]==7850)){
    // The extended walkway at the fracture must clear the two near-side columns.
    var filter=t.GetComponent<MeshFilter>();
    var adjusted=UnityEngine.Object.Instantiate(filter.sharedMesh);
    var v=adjusted.vertices;
    if(v.Length==888){
     for(int j=96;j<384;j++)v[j].x-=3.56f;
     adjusted.vertices=v;adjusted.RecalculateBounds();
    }
    filter.sharedMesh=adjusted;
   }
   if(e.name=="line.derelict"&&e.p[2]==7830)t.localPosition-=Vector3.forward*7;
   if(e.name.StartsWith("line.pass")||e.name=="line.glass"||e.name=="line.pier"){
    t.gameObject.layer=8;
    if(!t.GetComponent<MeshCollider>())t.gameObject.AddComponent<MeshCollider>().sharedMesh=t.GetComponent<MeshFilter>().sharedMesh;
   }
   if(e.name.StartsWith("tuft"))t.gameObject.layer=11;
   else if(e.name=="brokenRoad"||e.name=="scrap"||e.name=="slabs"||e.name=="bush")t.gameObject.layer=12;
   t.gameObject.SetActive(true);
  }
 }
}
}
