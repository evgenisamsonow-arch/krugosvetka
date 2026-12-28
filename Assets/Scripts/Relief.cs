using UnityEngine;
using System.Collections.Generic;
namespace Eteria {
public static class Relief {
 struct Face {
  public Vector3 a,u,v;
  public float det;
 }
 static readonly Dictionary<int,List<Face>> cells=new Dictionary<int,List<Face>>();
 static int Key(int x,int z)=>x+4096*z;
 public static void Reset()=>cells.Clear();
 public static void Add(Vector3[] v,int[] indices){
  for(int i=0;i<indices.Length;i+=3){
   Vector3 a=v[indices[i]],b=v[indices[i+1]],c=v[indices[i+2]];
   if(Vector3.Cross(b-a,c-a).y<0){
    int old=indices[i+1];indices[i+1]=indices[i+2];indices[i+2]=old;
   }
   float det=(b.x-a.x)*(c.z-a.z)-(b.z-a.z)*(c.x-a.x);
   if(Mathf.Abs(det)<.00001f)continue;
   for(int x=Mathf.FloorToInt(Mathf.Min(a.x,Mathf.Min(b.x,c.x)));x<Mathf.CeilToInt(Mathf.Max(a.x,Mathf.Max(b.x,c.x)));x++)
   for(int z=Mathf.FloorToInt(Mathf.Min(a.z,Mathf.Min(b.z,c.z)));z<Mathf.CeilToInt(Mathf.Max(a.z,Mathf.Max(b.z,c.z)));z++){
    if(z>463)continue;
    int k=Key(x,z);
    if(!cells.TryGetValue(k,out var list))cells[k]=list=new List<Face>(2);
    list.Add(new Face{a=a,u=b-a,v=c-a,det=det});
   }
  }
 }
 public static float Height(float x,float z){if(TeluriTerrain.Inside(x,z))return TeluriTerrain.Height(x,z);
  if(ServiceRoute.Underground&&z>8050&&z<8430&&Mathf.Abs(x)<100){
   float d=z-ServiceRoute.Mouth;
   if(d<0||d>301||!ServiceRoute.Valid(x,ServiceRoute.Start+d))return float.NaN;
   return ServiceRoute.Floor;
  }
  float y=LegacyHeight(x,z);if(float.IsNaN(y)){float extra=LivingTerrain.Height(x,z);if(!float.IsNaN(extra))return extra;}
  if(!float.IsNaN(y)||!ElevenLand.WorldReady||z<1192||z>12780)return y;
  var ray=new Vector3(x,155,z);
  RaycastHit[] hits=Physics.RaycastAll(ray,Vector3.down,250,1<<8,QueryTriggerInteraction.Ignore);
  float best=float.NaN;
  foreach(var h in hits)if(h.normal.y>.45f){
   string n=h.collider.name;
    bool tiled=h.collider.transform.parent&&h.collider.transform.parent.name=="Цельная земля — открытая Этерия";
   if(!tiled&&!n.Contains("Подход")&&!n.Contains("набережная")&&!n.Contains("Равнина")&&!n.Contains("равнина")&&!n.Contains("берег")&&!n.Contains("земля")&&!n.Contains("дорога")&&!n.Contains("сход"))continue;
   if(float.IsNaN(best)||h.point.y>best)best=h.point.y;
  }
  return best;
 }
 static float LegacyHeight(float x,float z){
  if(ElevenLand.Applies(x,z))return ElevenLand.Height(x,z);
  if(z>13000)return EpochLand.Height(x,z-EpochLand.Zero);
  if(z>=8400&&z<9000)return float.NaN;
  if(z>=Profile.Origin-5)return Profile.Height(x,z-Profile.Origin);
  if(z>=900){
   float v=z-Valley.Origin;
   if(v< -18||v>192||Mathf.Abs(x)>68)return float.NaN;
   return .03f+3.1f*Mathf.SmoothStep(0,1,(v-116)/22)+Mathf.Max(0,Mathf.Abs(x)-19)*(.18f+.12f*Mathf.Sin(v*.13f+x*.14f))+Mathf.Max(0,v-183)*.13f+Mathf.Max(0,-v-8)*.42f;
  }
  if(z>=650&&z<=682)return Mathf.Abs(x)>3.15f?float.NaN:.086f+1.52f*Mathf.Pow(Mathf.Sin(Mathf.PI*(z-650)/32),2);
  if(z>=463)return Mathf.Abs(x)>95||z>765?float.NaN:z>682?.06f:.078f;
  if(z>=304&&z<=336)return Mathf.Abs(x)>2.83f?float.NaN:Mathf.Clamp01((16-Mathf.Abs(z-320))/3)*.25f;
  if(cells.TryGetValue(Key(Mathf.FloorToInt(x),Mathf.FloorToInt(z)),out var list))
   foreach(var f in list){
    float u=((x-f.a.x)*f.v.z-(z-f.a.z)*f.v.x)/f.det;
    float v=(f.u.x*(z-f.a.z)-f.u.z*(x-f.a.x))/f.det;
    if(u>=-.0001f&&v>=-.0001f&&u+v<=1.0001f)return f.a.y+u*f.u.y+v*f.v.y;
   }
  return float.NaN;
 }
}
}
