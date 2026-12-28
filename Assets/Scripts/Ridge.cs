using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Eteria {
[Serializable] public class CinderSite {public float x,k;public int s,kind,yaw;}
[Serializable] public class BurnMap {public CinderSite[] trees;}
public partial class EteriaGame {
 Transform mountains;
 Transform Surface(string label,Transform parent,Mesh mesh,int finish,int layer=0){
  var t=Node(label,parent,Vector3.zero);t.gameObject.layer=layer;
  t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
  t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=world.Paint(finish);
  return t;
 }
 Transform Scenery(string key,Transform parent,Vector3 local,float yaw,Vector3 size,int finish=100,int layer=0){
  var t=Surface(key,parent,roads.models[key].mesh,finish,layer);
  t.localPosition=local;t.localRotation=Quaternion.Euler(0,yaw,0);t.localScale=size;
  return t;
 }
 // Render nearby stands by cell, with one collision test per potential trunk, no per-tree GameObjects.
 sealed class Stands {
  readonly Dictionary<Vector2Int,List<CombineInstance>> cells=new Dictionary<Vector2Int,List<CombineInstance>>();
  public void Add(Mesh m,Vector3 p,float angle,float size){
   var cell=new Vector2Int(Mathf.FloorToInt(p.x/48),Mathf.FloorToInt(p.z/48));
   if(!cells.TryGetValue(cell,out var batch))cells.Add(cell,batch=new List<CombineInstance>());
   batch.Add(new CombineInstance{mesh=m,transform=Matrix4x4.TRS(p,Quaternion.Euler(0,angle,0),Vector3.one*size)});
  }
  public void Flush(EteriaGame game,Transform parent,int paint){
   foreach(var batch in cells.Values){
    var m=new Mesh{name="Роща",indexFormat=IndexFormat.UInt32};
    m.CombineMeshes(batch.ToArray());m.UploadMeshData(true);
    game.Surface("Роща",parent,m,paint,12);
   }
  }
 }
 static readonly Dictionary<Vector2Int,List<Vector3>> trunks=new Dictionary<Vector2Int,List<Vector3>>();
 static Vector2Int Bucket(float x,float z)=>new Vector2Int(Mathf.FloorToInt(x/8),Mathf.FloorToInt(z/8));
 static void Trunk(float x,float z,float radius){
  var key=Bucket(x,z);
  if(!trunks.TryGetValue(key,out var list))trunks.Add(key,list=new List<Vector3>());
  list.Add(V(x,radius+.21f,z));
 }
 public static bool Bark(float x,float z){
  if((z<7134||z>7980)&&z<13000)return false;
  var tile=Bucket(x,z);
  for(int a=-1;a<=1;a++)for(int b=-1;b<=1;b++)
   if(trunks.TryGetValue(new Vector2Int(tile.x+a,tile.y+b),out var list))
    foreach(var p in list)if((p.x-x)*(p.x-x)+(p.z-z)*(p.z-z)<p.y*p.y)return true;
  return false;
 }
 void BuildRidge(){
  if(mountains)return;
  var rng=new System.Random(351);
  mountains=Node("Гребни расколотого хребта",reach.basin,Vector3.zero);
  for(int sign=-1;sign<=1;sign+=2)for(int row=0;row<2;row++)
   for(int s=1280;s<=4090;s+=rng.Next(44,87)){
    float w=Profile.Width(s),y=Profile.Height(Profile.Center(s),s);
    float x=sign*(Mathf.Max(155,w+95)+row*192+rng.Next(43));
    if(s>2800)x=sign*(245+row*197+rng.Next(48));
    else x+=Profile.Center(s);
    Scenery("Peak"+rng.Next(6),mountains,V(x,y-31,s),rng.Next(360),
     V(rng.Next(94,139)+row*91,rng.Next(138,306)+row*196,rng.Next(111,215)),142);
   }
  var forest=new Stands();
  foreach(var c in JsonUtility.FromJson<BurnMap>(Resources.Load<TextAsset>("grove_map").text).trees){
   forest.Add(roads.models["Cinder"+c.kind].mesh,V(c.x,Profile.Height(c.x,c.s)-.06f,c.s),c.yaw,c.k);
   Trunk(c.x,Profile.Origin+c.s,.24f*c.k);
  }
  forest.Flush(this,mountains,151);
 }
}
}
