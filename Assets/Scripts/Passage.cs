using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;
namespace Eteria {
// Transforms for the actor are relative to the seven original pivots.
// All spell meshes, lights and the camera use Blender stage coordinates.
sealed class Passage {
 struct Pose {
  public Vector3 p,s;
  public Quaternion q;
  public float weight;
 }
 sealed class Track {
  public string label;
  public Transform obj;
  public Light lamp;
  public Pose[] frames;
 }
 readonly Track[] tracks;
 readonly Transform root;
 readonly Material veil;
 readonly int count,fps;
 readonly Transform[] parts;
 readonly Vector3[] rest=new Vector3[8];
 readonly Quaternion[] angles=new Quaternion[8];
 public Vector3 Orb,Gate;
 public float Radius;
 public static readonly Vector3 Base=World.Ground(0,661.4f);
 static Vector3 Read(BinaryReader r)=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
 static string String(BinaryReader r)=>Encoding.UTF8.GetString(r.ReadBytes(r.ReadUInt16()));
 public Passage(Traveller actor,World world){
  parts=new[]{actor.root,actor.body,actor.head,actor.armL,actor.armR,actor.left,actor.right,actor.armR.Find("gear")};
  for(int i=1;i<8;i++){rest[i]=parts[i].localPosition;angles[i]=parts[i].localRotation;}
  root=new GameObject("IV • Проём на мосту").transform;root.position=Base;
  veil=new Material(Resources.Load<Shader>("Veil"));
  using(var f=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("passage").bytes))){
   if(f.ReadInt32()!=404)throw new InvalidDataException("Portal header");
   tracks=new Track[f.ReadInt32()];count=f.ReadInt32();fps=f.ReadInt32();
   for(int i=0;i<tracks.Length;i++){
    var node=tracks[i]=new Track{label=String(f),frames=new Pose[count]};
    var mat=String(f);
    int n=f.ReadInt32();
    if(i<9)continue;
    var go=new GameObject(node.label);node.obj=go.transform;node.obj.SetParent(root,false);
    if(node.label.StartsWith("Свет ")){
     node.lamp=go.AddComponent<Light>();node.lamp.type=LightType.Point;
     node.lamp.range=4;node.lamp.color=new Color(.24f,.65f,1);node.lamp.shadows=LightShadows.None;
    }
    if(n==0)continue;
    var v=new Vector3[n];var col=new Color[n];var uv=new Vector2[n];
    int id=mat=="Портал • камень"?123:mat=="Портал • бронза"?108:mat=="Мана • ядро"?110:mat=="Мана • обод"?102:112;
    for(int j=0;j<n;j++){
     v[j]=Read(f);col[j]=id==123?new Color(.12f,.17f,.23f):Color.white;uv[j]=new Vector2(v[j].x,v[j].z);
    }
    var ix=new int[f.ReadInt32()];System.Buffer.BlockCopy(f.ReadBytes(ix.Length*4),0,ix,0,ix.Length*4);
    var mesh=new Mesh{name=node.label,vertices=v,uv=uv,colors=col,triangles=ix};
    mesh.RecalculateNormals();mesh.RecalculateTangents();
    go.AddComponent<MeshFilter>().sharedMesh=mesh;
    var mr=go.AddComponent<MeshRenderer>();mr.shadowCastingMode=ShadowCastingMode.Off;
    if(node.label=="Портал • мембрана"){
     mr.sharedMaterial=veil;
    }else if(mat=="Мана • оболочка"){
     var m=new Material(Resources.Load<Shader>("Sigil"));m.SetFloat("_Bubble",1);m.SetFloat("_Power",.81f);mr.sharedMaterial=m;
    }else mr.sharedMaterial=world.Paint(id);
   }
   for(int k=0;k<count;k++)for(int i=0;i<tracks.Length;i++){
    var pose=new Pose{p=Read(f)};
    if(i==8){
     pose.q=Quaternion.LookRotation(Read(f),Read(f));pose.s=Vector3.one*f.ReadSingle();
    }else{
     pose.q=new Quaternion(f.ReadSingle(),f.ReadSingle(),f.ReadSingle(),f.ReadSingle());
     pose.s=Read(f);
    }
    pose.weight=f.ReadSingle();tracks[i].frames[k]=pose;
   }
  }
  Hide();
 }
 public void Restore(){
  for(int i=1;i<8;i++){
   parts[i].localPosition=rest[i];parts[i].localRotation=angles[i];parts[i].localScale=Vector3.one;
   parts[i].gameObject.SetActive(i!=7);
  }
 }
 public void Hide(){root.gameObject.SetActive(false);Restore();}
 public void Draw(float seconds,bool animate,bool quiet,ref Vector3 eye,ref Vector3 target,ref float fov){
  root.gameObject.SetActive(true);
  float frame=Mathf.Clamp(seconds*fps,0,count-1);int a=(int)frame,b=Mathf.Min(count-1,a+1);
  float u=frame-a;
  veil.SetFloat("_Break",Mathf.SmoothStep(0,1,(frame-193)/36));
  veil.SetFloat("_Clock",seconds);
  for(int i=0;i<tracks.Length;i++){
   Track node=tracks[i];
   Pose l=node.frames[a],r=node.frames[b];
   Vector3 pos=Vector3.Lerp(l.p,r.p,u),size=Vector3.Lerp(l.s,r.s,u);
   Quaternion rot=Quaternion.Slerp(l.q,r.q,u);
   if(i<8){
    if(!animate||i==7)continue;
    if(i==0){parts[0].position=Base+pos;parts[0].rotation=rot;}
    else{parts[i].localPosition=pos;parts[i].localRotation=rot;parts[i].localScale=size;}
    continue;
   }
   if(i==8){
    if(animate){
     eye=Base+pos;target=eye+rot*Vector3.forward*5;
     fov=2*Mathf.Rad2Deg*Mathf.Atan(18/Mathf.Max(1,size.x)/Mathf.Min(1.78f,Screen.width/(float)Mathf.Max(1,Screen.height)));
    }
    continue;
   }
   if(node.label=="Сгусток маны"){Orb=Base+pos;Radius=size.x;}
   if(node.label=="Портал между сушами")Gate=Base+pos;
   if(node.label=="Портал • мембрана"){
    // The manuscript calls for a closed, grey surface before the orb lands.
    size=Vector3.one*1.02f;rot=node.frames[count-1].q;
   }
   node.obj.localPosition=pos;node.obj.localRotation=rot;node.obj.localScale=size;
   bool show=l.weight>0&&size.sqrMagnitude>.00001f;
   if(node.obj.gameObject.activeSelf!=show)node.obj.gameObject.SetActive(show);
   if(node.lamp)node.lamp.intensity=Mathf.Min(3.4f,Mathf.Lerp(l.weight,r.weight,u)/155)*(quiet?.37f:1);
  }
 }
}
}
