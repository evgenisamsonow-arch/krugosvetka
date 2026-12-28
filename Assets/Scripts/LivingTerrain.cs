using System;
using System.Collections.Generic;
using UnityEngine;
namespace Eteria {
 // Additional side valleys share the original profile edge; no second travelling surface.
 public static class LivingTerrain {
  public sealed class Strip {
   public float z0,dz;public int sign,rows,cols;public Vector3[] vertices;
   public float Height(float x,float z){
    float row=(z-z0)/dz;if(row<0||row>rows)return float.NaN;
    int j=Math.Min(rows-1,(int)row), stride=cols+1;float v=row-j;
    float a=Mathf.Lerp(vertices[j*stride].x,vertices[(j+1)*stride].x,v);
    float b=Mathf.Lerp(vertices[j*stride+cols].x,vertices[(j+1)*stride+cols].x,v);
    float u=(x-a)/(b-a)*cols;if(float.IsNaN(u)||u<0||u>cols)return float.NaN;
    int i=Math.Min(cols-1,(int)u);float w=u-i;
    int n=j*stride+i;
    // Solve the same two triangles used by the actual MeshCollider (x interpolates with row).
    Vector3 l=vertices[n],r=vertices[n+1],nl=vertices[n+stride],nr=vertices[n+stride+1];
    float boundary=Mathf.Lerp(r.x,nl.x,v);
    if(sign*(x-boundary)<=0)return Triangle(x,z,l,r,nl);
    return Triangle(x,z,r,nr,nl);
   }
   static float Triangle(float x,float z,Vector3 a,Vector3 b,Vector3 c){
    float dx=b.x-a.x,dz=b.z-a.z,ex=c.x-a.x,ez=c.z-a.z,det=dx*ez-ex*dz;if(Mathf.Abs(det)<.00001f)return a.y;
    float u=((x-a.x)*ez-(z-a.z)*ex)/det,v=(dx*(z-a.z)-dz*(x-a.x))/det;return a.y+u*(b.y-a.y)+v*(c.y-a.y);
   }
  }
  public static readonly List<Strip> Strips=new List<Strip>();
  public static float Height(float x,float z){foreach(var s in Strips){float h=s.Height(x,z);if(!float.IsNaN(h))return h;}return float.NaN;}
 }
 public partial class EteriaGame {
  bool livingLandBuilt;
  // Deliberate pockets on the two long profile sections, preserving stairs, tunnels and plot landmarks.
  static readonly int[] livingValleys={3100,3390,3770,4160,4510,4890,6060,6410,6930,7190,7550,7870};
  void BuildLivingLand(){
   if(livingLandBuilt||!Profile.Ready)return;livingLandBuilt=true;
   const int tile=128;const int width=160;
   // A continuous belt of side terrain, not 24 disconnected islands.
   // Every 2 m row shares the original profile edge exactly; neighboring
   // tiles have exactly the same edge samples.
   for(int start=3000;start<8240;start+=tile)for(int sign=-1;sign<=1;sign+=2){
    int length=Math.Min(tile,8240-start);
    var strip=new LivingTerrain.Strip{z0=start,dz=2,sign=sign,rows=length/2,cols=40};
    int stride=strip.cols+1;var vv=new Vector3[(strip.rows+1)*stride];var uv=new Vector2[vv.Length];var colors=new Color32[vv.Length];var indices=new int[strip.rows*strip.cols*6];int n=0;
    bool valid=true;
    for(int j=0;j<=strip.rows;j++){
     float z=start+j*2,s=z-Profile.Origin,c=Profile.Center(s),w=Profile.Width(s);
     float edge=c+sign*(w-.135f),h=Profile.Height(edge,s);
     if(float.IsNaN(h)){valid=false;break;}
     float taper=Mathf.SmoothStep(.08f,1,Mathf.Min(z-3000,8240-z)/48f);
     float average=0;int samples=0;
     for(int a=-2;a<=2;a++){float ss=Mathf.Clamp(s+a*20,0,5240);float ex=Profile.Center(ss)+sign*(Profile.Width(ss)-.135f);float gh=Profile.Height(ex,ss);if(!float.IsNaN(gh)){average+=gh;samples++;}}
     if(samples==0)average=h;else average/=samples;
     float townZ=livingValleys[0]+88;foreach(var hub in livingValleys){float candidate=hub+88;if(Mathf.Abs(z-candidate)<Mathf.Abs(z-townZ))townZ=candidate;}
     float tz=Mathf.Clamp(townZ-Profile.Origin,0,5240);float tx=Profile.Center(tz)+sign*(Profile.Width(tz)-.135f);float townHeight=Profile.Height(tx,tz);
     if(float.IsNaN(townHeight))townHeight=average;
     for(int i=0;i<=strip.cols;i++){
      float f=i/(float)strip.cols,d=f*width*taper,x=edge+sign*d;
      float y=Mathf.Lerp(h,average,Mathf.SmoothStep(0,1,f*1.75f))+Mathf.Sin(f*Mathf.PI)*(.82f+.65f*Mathf.Sin(z*.012f+sign*3))+Mathf.SmoothStep(0,1,f)*1.15f*Mathf.PerlinNoise(z*.013f,x*.018f);float pad=Mathf.SmoothStep(0,1,(f-.12f)/.23f)*(1-Mathf.SmoothStep(0,1,(Mathf.Abs(z-townZ)-67)/50));y=Mathf.Lerp(y,townHeight,pad);
      int index=j*stride+i;vv[index]=V(x,y,z);uv[index]=new Vector2(x,z)*.15f;
      float biome=Mathf.PerlinNoise(x*.007f+64,z*.004f);colors[index]=Color.Lerp(new Color(.35f,.40f,.28f),new Color(.52f,.49f,.36f),biome);
      if(i<strip.cols&&j<strip.rows){
       if(sign>0){indices[n++]=index;indices[n++]=index+stride;indices[n++]=index+1;indices[n++]=index+1;indices[n++]=index+stride;indices[n++]=index+stride+1;}
       else{indices[n++]=index;indices[n++]=index+1;indices[n++]=index+stride;indices[n++]=index+1;indices[n++]=index+stride+1;indices[n++]=index+stride;}
      }
     }
    }
    if(!valid)continue;
    strip.vertices=vv;LivingTerrain.Strips.Add(strip);
    var go=new GameObject("Широкий регион "+start+" "+sign);go.transform.SetParent(openWorldGround,false);
    var mesh=new Mesh{name=go.name,vertices=vv,uv=uv,colors32=colors,triangles=indices};mesh.RecalculateNormals();mesh.RecalculateBounds();
    go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=NorthGroundMaterial();go.layer=8;go.AddComponent<MeshCollider>().sharedMesh=mesh;
   }
   BuildValleyBanks();
   Debug.Log("REGIONAL TERRAIN continuous strips="+LivingTerrain.Strips.Count);
   Physics.SyncTransforms();
  }
  void BuildValleyBanks(){
   const float start=2382, length=210, edge=67.86f;
   for(int sign=-1;sign<=1;sign+=2){
    var strip=new LivingTerrain.Strip{z0=start,dz=2,sign=sign,rows=105,cols=36};
    int stride=strip.cols+1;var vv=new Vector3[(strip.rows+1)*stride];var uv=new Vector2[vv.Length];var color=new Color32[vv.Length];var triangles=new int[strip.rows*strip.cols*6];int k=0;
    for(int j=0;j<=strip.rows;j++){
     float z=start+j*2;float width=Mathf.Lerp(1.2f,145,Mathf.SmoothStep(0,1,Mathf.Min(z-start,start+length-z)/28));
     float h=Relief.Height(sign*edge,z);if(float.IsNaN(h))h=.03f;
     for(int i=0;i<=strip.cols;i++){
      float f=i/(float)strip.cols;float x=sign*(edge+f*width);
      float y=Mathf.Lerp(h,5.5f+1.2f*Mathf.Sin(z*.046f),Mathf.SmoothStep(0,1,f*1.7f));
      int n=j*stride+i;vv[n]=V(x,y,z);uv[n]=new Vector2(x,z)*.15f;
      color[n]=Color.Lerp(new Color(.38f,.52f,.28f),new Color(.62f,.57f,.36f),Mathf.PerlinNoise(z*.018f,x*.016f));
      if(i<strip.cols&&j<strip.rows){if(sign>0){triangles[k++]=n;triangles[k++]=n+stride;triangles[k++]=n+1;triangles[k++]=n+1;triangles[k++]=n+stride;triangles[k++]=n+stride+1;}else{triangles[k++]=n;triangles[k++]=n+1;triangles[k++]=n+stride;triangles[k++]=n+1;triangles[k++]=n+stride+1;triangles[k++]=n+stride;}}
     }
    }
    strip.vertices=vv;LivingTerrain.Strips.Add(strip);var go=new GameObject("Долина — широкие боковые поля "+sign);go.transform.SetParent(openWorldGround,false);
    var mesh=new Mesh{name=go.name,vertices=vv,uv=uv,colors32=color,triangles=triangles};mesh.RecalculateNormals();mesh.RecalculateBounds();
    go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=NorthGroundMaterial();go.layer=8;go.AddComponent<MeshCollider>().sharedMesh=mesh;
   }
  }
 }
}
