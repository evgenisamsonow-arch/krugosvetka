using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Eteria {
// The coordinates are baked in metres against the original town, with the
// Archicad dining table centred on the street that leads to the fountain.
public sealed class Millennium {
 [Serializable] public class Finish {
  public int number;
  public string texture;
  public float[] tint;
  public bool glass,metal;
 }
 [Serializable] public class Palette { public Finish[] items; }
 public const float Table=1.248f, Floor=.576f;
 public const float TableZ=-14.7f;
 readonly Transform root;
 readonly Light key,accent;
 readonly List<Material> opaque=new List<Material>();
 readonly Shader timber=Resources.Load<Shader>("Millennium/Timber");
 readonly Shader glass=Resources.Load<Shader>("Millennium/Window");
 readonly Shader direct=Resources.Load<Shader>("Direct");
 public static bool Keep(Placement p){
  if(p.name=="garage")return false;
  // Grass tufts from the old side yards must not protrude through the floors.
  if(p.name.StartsWith("meadow")&&p.p[2]<-.25f&&p.p[2]>-25.2f&&Mathf.Abs(p.p[0])<17.6f)return false;
  if(p.name=="house0"||p.name=="house5"){
   p.p[0]=p.name=="house0"?-25:25;p.p[2]=-16;
  }else if(p.name=="samovar"){
   p.p[0]=.63f;p.p[1]=Table;p.p[2]=TableZ-.02f;
  }
  return true;
 }
 // The south utility run shares a mesh with the rampart. The new roof
 // occupies its old route, so carry this run on the south parapet.
 public static void RouteLines(Vector3[] vertices){
  for(int j=0;j<vertices.Length;j++){
   var v=vertices[j];
   if(Mathf.Abs(v.x)>=52||v.z< -3.5f||v.z>-.35f)continue;
   bool conduit=v.y<.12f&&v.z> -2.45f;
   v.z=conduit?-26+(v.z+1.665f)*.39f:-26+(v.z+3.15f)*.55f;
   v.y+=4.01f;
   vertices[j]=v;
  }
 }
 public Millennium(Transform town){
  root=new GameObject("Дом 2.0 • Милениум").transform;
  root.SetParent(town,false);
  var finishes=JsonUtility.FromJson<Palette>(Resources.Load<TextAsset>("Millennium/finishes").text).items;
  var data=Resources.Load<TextAsset>("Millennium/house");
  using(var b=new BinaryReader(new MemoryStream(data.bytes))){
   if(b.ReadUInt32()!=0x314c494d)throw new InvalidDataException("Millennium header");
   Collision(b,true);
   Collision(b,false);
   if(b.ReadInt32()!=finishes.Length)throw new InvalidDataException("Millennium material count");
   foreach(var finish in finishes)Surface(b,finish);
   if(b.BaseStream.Position!=b.BaseStream.Length)throw new InvalidDataException("Millennium trailing data");
  }
  Resources.UnloadAsset(data);
  key=Lamp("Свет над столом",new Vector3(.57f,3.52f,-13.4f),new Color(1,.77f,.50f),6.3f);
  accent=Lamp("Свет у окна",new Vector3(-2.87f,3.05f,-16.17f),new Color(1,.59f,.32f),5.5f);
 }
 GameObject Child(string name){
  var go=new GameObject(name);
  go.transform.SetParent(root,false);
  return go;
 }
 Light Lamp(string name,Vector3 pos,Color color,float range){
  var l=Child(name).AddComponent<Light>();
  l.transform.localPosition=pos;l.type=LightType.Point;l.range=range;l.color=color;
  l.shadows=LightShadows.None;l.enabled=false;
  return l;
 }
 public void Frame(bool inside,bool evening,bool simple){
  key.enabled=accent.enabled=inside&&!simple;
  key.intensity=evening?2.4f:1.75f;
  accent.intensity=evening?1.25f:.8f;
 }
 public void SetDirect(bool simple){
  foreach(var m in opaque)m.shader=simple||!timber.isSupported?direct:timber;
 }
 static int[] Indices(BinaryReader reader,int count){
  int[] indices=new int[count];
  Buffer.BlockCopy(reader.ReadBytes(count*4),0,indices,0,count*4);
  return indices;
 }
 static float[] Read(BinaryReader reader,int count){
  var data=new float[count];
  Buffer.BlockCopy(reader.ReadBytes(count*4),0,data,0,count*4);
  return data;
 }
 static Mesh Make(string name,int size)=>new Mesh{name=name,indexFormat=size>65534?IndexFormat.UInt32:IndexFormat.UInt16};
 void Collision(BinaryReader b,bool floor){
  int count=b.ReadInt32(),size=b.ReadInt32();
  var a=Read(b,count*3);var v=new Vector3[count];
  for(int j=0;j<count;j++)v[j]=new Vector3(a[j*3],a[j*3+1],a[j*3+2]);
  var t=Indices(b,size);
  // Register treads first. Relief.Height then returns the tread before
  // the underlying flat town paving. Camera uses the same geometry.
  if(floor)Relief.Add(v,t);
  var obj=Child(floor?"Пол и ступени":"Стены и обстановка");
  obj.layer=floor?8:9;
  var mesh=Make(obj.name,count);mesh.vertices=v;mesh.triangles=t;
  obj.AddComponent<MeshCollider>().sharedMesh=mesh;
 }
 void Surface(BinaryReader b,Finish p){
  int n=b.ReadInt32(),size=b.ReadInt32();
  var a=Read(b,n*8);var v=new Vector3[n];var norm=new Vector3[n];var uv=new Vector2[n];
  for(int j=0,k=0;j<n;j++,k+=8){
   v[j]=new Vector3(a[k],a[k+1],a[k+2]);norm[j]=new Vector3(a[k+3],a[k+4],a[k+5]);
   uv[j]=new Vector2(a[k+6],a[k+7]);
  }
  var go=Child("Милениум • "+p.number);
  var mesh=Make(go.name,n);mesh.vertices=v;mesh.normals=norm;mesh.uv=uv;
  mesh.triangles=Indices(b,size);mesh.UploadMeshData(true);
  go.AddComponent<MeshFilter>().sharedMesh=mesh;
  var painter=go.AddComponent<MeshRenderer>();
  var m=new Material(p.glass?glass:timber);
  var tint=new Color(p.tint[0],p.tint[1],p.tint[2],1);
  m.color=QualitySettings.activeColorSpace==ColorSpace.Gamma?tint.gamma:tint;
  if(p.glass){
   painter.shadowCastingMode=ShadowCastingMode.Off;
   painter.receiveShadows=false;
  }else{
   if(!String.IsNullOrEmpty(p.texture))m.mainTexture=Resources.Load<Texture2D>("Millennium/"+p.texture);
   m.SetFloat("_Metal",p.metal?.53f:0);
   m.SetFloat("_House",1);
   opaque.Add(m);
  }
  painter.sharedMaterial=m;
 }
}
}
