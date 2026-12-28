using UnityEngine;
using System.Collections.Generic;
namespace Eteria {
public partial class EteriaGame {
 sealed class Necklace {
  public Transform cord,stone,vein;
  public Transform[] halves=new Transform[2];
  public Vector3[] launch=new Vector3[2];
  public bool broken,landed,rang;
 }
 readonly Necklace[] gems=new Necklace[3];
 float breakTime=-1;
 const float EndOfShot=ShardFlight.Duration;
 bool Breaking=>story.Fracture&&breakTime>=0&&breakTime<EndOfShot;
 AudioClip glass;
 Transform Node(string name,Transform parent,Vector3 p){
  var t=new GameObject(name).transform;
  t.SetParent(parent,false);t.localPosition=p;return t;
 }
 Transform Thread(Transform parent,Vector3 a,Vector3 b,float radius,int material){
  var t=Decor(parent,PrimitiveType.Cylinder,(a+b)*.5f,V(radius*2,(b-a).magnitude*.5f,radius*2),material);
  t.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);
  return t;
 }
 // Both bevelled pieces share exactly the same jagged fracture.
 static readonly Vector3[] seam={new Vector3(0,.095f,0),new Vector3(-.013f,.037f,0),new Vector3(.012f,.018f,0),new Vector3(-.008f,-.016f,0),new Vector3(.007f,-.035f,0),new Vector3(0,-.09f,0)};
 Mesh Facet(int sign){
  var outline=new List<Vector3>(seam);
  outline.AddRange(new[]{V(.049f*sign,-.045f,0),V(.068f*sign,.022f,0),V(.041f*sign,.073f,0)});
  var vertices=new List<Vector3>();var indices=new List<int>();
  void Tri(Vector3 a,Vector3 b,Vector3 c){
   int n=vertices.Count;
   vertices.Add(a);vertices.Add(b);vertices.Add(c);
   indices.Add(n);indices.Add(sign>0?n+1:n+2);indices.Add(sign>0?n+2:n+1);
  }
  for(int j=0;j<outline.Count;j++){
   var a=outline[j];var b=outline[(j+1)%outline.Count];
   var back=Vector3.back*.023f;
   Tri(a,b,V(sign*.031f,.008f,.032f));Tri(b+back,a+back,V(sign*.031f,.008f,-.035f));
   Tri(a,a+back,b);Tri(b,a+back,b+back);
  }
  var mesh=new Mesh{name="Камень • грань"};
  mesh.SetVertices(vertices);mesh.SetTriangles(indices,0);
  mesh.colors=System.Array.ConvertAll(vertices.ToArray(),p=>Color.white);
  mesh.uv=System.Array.ConvertAll(vertices.ToArray(),p=>new Vector2(p.x,p.y));
  mesh.RecalculateNormals();mesh.RecalculateTangents();return mesh;
 }
 void Craft(){
  var cuts=new[]{Facet(-1),Facet(1)};
  for(int i=0;i<3;i++){
   var gem=gems[i]=new Necklace();
   gem.cord=Node("Шнурок",party[i].body,Vector3.zero);
   gem.stone=Node("Оберег",gem.cord,V(0,1.218f,.207f));
   gem.vein=Node("Линия раскола",gem.stone,V(0,0,.01f));
   for(int j=1;j<seam.Length;j++)Thread(gem.vein,seam[j-1],seam[j],.0035f,109);
   for(int j=0;j<2;j++){
    int s=2*j-1;
    var pts=new[]{V(s*.11f,1.53f,.014f),V(s*.131f,1.474f,.151f),V(s*.105f,1.409f,.189f),V(0,1.315f,.207f)};
    for(int k=1;k<pts.Length;k++)Thread(gem.cord,pts[k-1],pts[k],.006f,106);
    var half=gem.halves[j]=Node("Грань",gem.stone,Vector3.zero);
    half.gameObject.AddComponent<MeshFilter>().sharedMesh=cuts[j];
    half.gameObject.AddComponent<MeshRenderer>().sharedMaterial=world.Paint(107);
    var border=new[]{seam[0],V(.041f*s,.073f,0),V(.068f*s,.022f,0),V(.049f*s,-.045f,0),seam[5]};
    for(int k=1;k<border.Length;k++)Thread(half,border[k-1],border[k],.0046f,108);
   }
   Decor(gem.cord,PrimitiveType.Sphere,V(0,1.315f,.207f),V(.025f,.034f,.026f),108);
  }

 }
 void ResetJewels(){
  breakTime=-1;
  foreach(var g in gems){
   g.cord.gameObject.SetActive(false);g.broken=g.landed=g.rang=false;
   g.vein.gameObject.SetActive(false);
   foreach(var part in g.halves){
    part.gameObject.SetActive(true);part.SetParent(g.stone,false);part.localPosition=Vector3.zero;
    part.localRotation=Quaternion.identity;
    part.GetComponent<Renderer>().sharedMaterial=world.Paint(107);
   }
  }
 }
 void StageClearing(){
  heading=0;Regroup();
  escorts[1]=Here+new Vector2(-.88f,-.13f);
  escorts[2]=Here+new Vector2(.88f,-.13f);
 }
 void Jewels(){
  for(int i=0;i<3;i++){
   var g=gems[i];float t=breakTime-ShardFlight.SplitAt[i];
   g.cord.gameObject.SetActive(!g.broken&&story.Charms>0);
   if(!g.broken&&story.Charms==0)continue;
   float snap=Mathf.SmoothStep(0,1,(t+.27f)/.2f);
   g.stone.localPosition=V(.009f*Mathf.Sin(Time.time*2.3f+i)*(1-snap),1.218f+.029f*snap,.207f+.094f*snap);
   g.stone.localRotation=Quaternion.Euler(0,0,snap*9*Mathf.Sin(66*t));
   g.vein.gameObject.SetActive(t>-.26f&&t<0);
   if(t<0)continue;
   if(!g.broken){
    g.broken=true;
    for(int j=0;j<2;j++){
     var part=g.halves[j];g.launch[j]=part.position;
     part.SetParent(null,true);
     part.GetComponent<Renderer>().sharedMaterial=world.Paint(110);
    }
    g.cord.gameObject.SetActive(false);story.Shatter();
    audioFx.PlayOneShot(crack,.48f);
   }
   if(g.landed)continue;
   for(int j=0;j<2;j++){
    float sign=j*2-1;
    var p=g.launch[j];
    float floor=World.Ground(p.x,p.z).y+.023f;
    float hit=ShardFlight.Impact(p.y-floor,j);
    float u=Mathf.Min(hit,t)+.4f*Mathf.Clamp(t-hit,0,.19f);
    float x=p.x+sign*(.43f+.11f*j)*u;
    float depth=p.z+(.61f+.12f*i+.15f*j)*u;
    float y=floor+ShardFlight.Height(t,p.y-floor,j);
    g.halves[j].position=V(x,y,depth);
    if(!g.rang&&t>=hit){audioFx.PlayOneShot(glass,.35f);g.rang=true;}
    float a=Mathf.Clamp01(t/.76f);
    g.halves[j].rotation=Quaternion.Euler(450*a,sign*161*a,sign*360*a);
   }
   if(t>=.92f)g.landed=true;
  }
 }
 void JewelCamera(ref Vector3 eye,ref Vector3 target){
  float t=breakTime;
  float widen=t<0?1:Mathf.SmoothStep(0,1,(t-.90f)/.54f);
  float floor=Mathf.SmoothStep(0,1,(t-1.74f)/.82f);
  float settle=Mathf.SmoothStep(0,1,(t-3.08f)/.67f);
  var anchor=party[0].root.position;
  target=anchor+V(0,Mathf.Lerp(1.235f,1.34f,widen),.24f);
  eye=target+V(.06f,.07f+.21f*widen,Mathf.Lerp(.57f,2.28f,widen));
  target=Vector3.Lerp(target,anchor+V(0,.04f,.69f),floor);
  eye=Vector3.Lerp(eye,anchor+V(.22f,1.02f,2.51f),floor);
  target=Vector3.Lerp(target,anchor+V(0,.95f,.25f),settle);
  eye=Vector3.Lerp(eye,anchor+V(-.12f,1.54f,3.1f),settle);
 }
 void ShopView(){
  Panel(60,385,1160,311);
  GUI.Label(new Rect(92,394,1080,39),"МИНЬХАУС    /    ЛАВКА НЕЗНАКОМЦА",small);
  GUI.Label(new Rect(92,435,1100,62),story.Current.text,copy);
  GUI.Label(new Rect(92,501,1030,46),"Три оберега     •     3 × 500 000     •     1 500 000 енг",copy);
  var format=new System.Globalization.CultureInfo("ru-RU");
  GUI.Label(new Rect(92,548,1030,47),"В кошельке    "+story.Money.ToString("N0",format)+"           После покупки    "+(story.Money-Story.Price).ToString("N0",format),small);
  if(Btn(92,615,692,"Купить для всей группы    B")){Purchase();return;}
  if(Btn(821,615,350,"Вернусь позже    Esc"))story.LeaveShop();
 }
 void Purchase(){
  if(!story.Buy())return;
  sceneTime=0;audioFx.PlayOneShot(coin,.59f);
 }
}
}
