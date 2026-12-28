using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
namespace Eteria {
public sealed class Valley {
 public readonly Transform root,dragon;
 readonly Dictionary<string,Transform> parts=new Dictionary<string,Transform>();
 public Transform this[string key]=>parts[key];
 public readonly Traveller[] farmers=new Traveller[3];
 public readonly Light flame;
 public const float Origin=ElevenLand.ValleyOrigin;
 public static Vector3 At(float x,float z)=>World.Ground(x,z+Origin);
 static Vector3 Read(BinaryReader f)=>new Vector3(f.ReadSingle(),f.ReadSingle(),f.ReadSingle());
 static Transform Node(string name,Transform parent){
  var n=new GameObject(name).transform;n.SetParent(parent,false);return n;
 }
 public Valley(World world){
  root=Node("Другая сторона Этерии",world.map);root.position=Vector3.forward*Origin;
  dragon=Node("Обсидиановый дракон",root);dragon.gameObject.SetActive(false);
  var layout=JsonUtility.FromJson<Layout>(Resources.Load<TextAsset>("valley_layout").text);
  using(var f=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("valley").bytes))){
   int count=f.ReadInt32();
   for(int i=0;i<count;i++){
    var entry=layout.items[i];
    var t=Node(entry.name,entry.group=="drake"?dragon:entry.group=="face"?this["headD"]:root);
    t.localPosition=entry.Position;
    parts[entry.name]=t;
    int n=f.ReadInt32();var v=new Vector3[n];var uv=new Vector2[n];var normals=new Vector3[n];var colors=new Color32[n];
    for(int j=0;j<n;j++){
     v[j]=Read(f);normals[j]=Read(f);uv[j]=new Vector2(f.ReadSingle(),f.ReadSingle());
     colors[j]=new Color(f.ReadSingle(),f.ReadSingle(),f.ReadSingle());
    }
    var m=new Mesh{name=entry.name,indexFormat=n>65534?IndexFormat.UInt32:IndexFormat.UInt16};
    m.vertices=v;m.normals=normals;m.uv=uv;m.colors32=colors;
    m.subMeshCount=f.ReadInt32();var mats=new Material[m.subMeshCount];
    for(int j=0;j<mats.Length;j++){
     mats[j]=world.Paint(f.ReadInt32());
     int[] ids=new int[f.ReadInt32()];System.Buffer.BlockCopy(f.ReadBytes(ids.Length*4),0,ids,0,ids.Length*4);
     if(entry.name=="Горизонт"){
      // Join the plateau at a shared row. The old backdrop used to climb through its floor.
      int nout=0;
      for(int k=0;k<ids.Length;k+=3){
       if(v[ids[k]].z>192||v[ids[k+1]].z>192||v[ids[k+2]].z>192)continue;
       ids[nout++]=ids[k];ids[nout++]=ids[k+1];ids[nout++]=ids[k+2];
      }
      System.Array.Resize(ref ids,nout);
     }
     m.SetTriangles(ids,j,false);
    }
    m.RecalculateBounds();m.RecalculateTangents();
    t.gameObject.AddComponent<MeshFilter>().sharedMesh=m;t.gameObject.AddComponent<MeshRenderer>().sharedMaterials=mats;
    if(entry.group=="house"||entry.name=="rock"){
     t.gameObject.layer=9;
     var box=t.gameObject.AddComponent<BoxCollider>();
     box.center=m.bounds.center;
     box.size=entry.name=="rock"?new Vector3(2.18f,1.48f,1.74f):new Vector3(5.64f,m.bounds.size.y,5.5f);
    }
    if(entry.name=="Горизонт"){t.gameObject.layer=8;t.gameObject.AddComponent<MeshCollider>().sharedMesh=m;}
   }
  }
  flame=Node("Угли",this["fire"]).gameObject.AddComponent<Light>();
  flame.type=LightType.Point;flame.color=new Color(1,.41f,.12f);flame.range=11;
  flame.transform.localPosition=Vector3.up*1.27f;
  for(int i=0;i<3;i++){
   var t=farmers[i]=new Traveller(world,new[]{"Марта","Остап","Смотритель"}[i]);
   t.root.SetParent(root,false);t.root.position=i==0?At(2.45f,25):i==1?At(-4.84f,57.96f):At(2,106);
   t.root.rotation=Quaternion.Euler(0,180,0);
  }
  root.gameObject.SetActive(false);
 }
}
}
