using UnityEngine;
using UnityEngine.Rendering;
namespace Eteria {
public partial class EteriaGame {
 Lessons lesson=new Lessons();
 Transform practice,seal,dome,targetOrb,pulseOrb,glyph;
 Material domeMat,circleMat,castMat;
 float finishTime;
 readonly Vector2 circle=new Vector2(2.33f,17.65f);
 Vector3 AimPoint=>targetOrb.position;
 Transform Rune(PrimitiveType kind,Transform parent,Vector3 local,float size,out Material material){
  var go=GameObject.CreatePrimitive(kind);
  Destroy(go.GetComponent<Collider>());
  var obj=go.transform;obj.SetParent(parent,false);
  obj.localPosition=local;obj.localScale=Vector3.one*size;
  var r=go.GetComponent<Renderer>();r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
  r.sharedMaterial=material=new Material(Resources.Load<Shader>("Sigil"));
  material.SetFloat("_Bubble",kind==PrimitiveType.Sphere?1:0);
  if(kind==PrimitiveType.Quad)obj.localRotation=Quaternion.Euler(90,0,0);
  return obj;
 }
 void BuildSchool(){
  practice=Node("Учебный двор",world.map,World.Ground(circle.x,circle.y));
  seal=Rune(PrimitiveType.Quad,practice,V(0,.025f,0),4.25f,out circleMat);
  for(int j=0;j<3;j++){
   float x=(j-1)*1.37f;
   var stand=Node("Печать",practice,V(x,0,j==1?2.44f:1.79f));
   float y=j==1?1.11f:.63f;
   Decor(stand,PrimitiveType.Cylinder,V(0,.07f,0),V(.55f,.07f,.55f),123);
   Decor(stand,PrimitiveType.Cylinder,V(0,y*.5f,0),V(.295f,y*.5f,.295f),125);
   foreach(float h in new[]{.159f,y-.14f,y})
    Decor(stand,PrimitiveType.Cylinder,V(0,h,0),V(.376f,.029f,.376f),108);
   for(int k=0;k<4;k++){
    float a=k*Mathf.PI/2;
    Thread(stand,V(.12f*Mathf.Cos(a),y, .12f*Mathf.Sin(a)),V(.22f*Mathf.Cos(a),y+.34f,.22f*Mathf.Sin(a)),.019f,108);
   }
   var crystal=Decor(stand,PrimitiveType.Cube,V(0,y+.34f,0),Vector3.one*(j==1?.215f:.137f),j==0?111:j==1?112:113);
   crystal.localRotation=Quaternion.Euler(35,0,45);
   if(j==1)targetOrb=crystal;
  }
  foreach(float depth in new[]{480f,539f}){
   var lamp=Node("Фонарь у развилки",world.map,V(-2.29f,2.2f,depth-.3f)).gameObject.AddComponent<Light>();
   lamp.type=LightType.Point;lamp.range=5.3f;lamp.intensity=2.88f;
   lamp.color=new Color(1,.58f,.24f);lamp.shadows=LightShadows.None;
  }
  var halo=Rune(PrimitiveType.Quad,practice,V(0,1.467f,2.48f),1.42f,out var mat);
  halo.localRotation=Quaternion.identity;mat.SetFloat("_Power",.84f);
  pulseOrb=Decor(practice,PrimitiveType.Sphere,Vector3.zero,Vector3.one*.174f,111);
  pulseOrb.gameObject.SetActive(false);
  dome=Rune(PrimitiveType.Sphere,world.map,Vector3.zero,3.08f,out domeMat);
  glyph=Rune(PrimitiveType.Quad,world.map,Vector3.zero,3.69f,out castMat);
  dome.gameObject.SetActive(false);glyph.gameObject.SetActive(false);
 }
 bool SchoolUpdate(float dt){
  if(story.Reading||failed||story.Next!=361||enemy!=0||beasts[0].gameObject.activeSelf)return false;
  if(!lesson.Active){
   if(z>11&&z<24&&Vector2.Distance(Here,circle)<2.63f){
    notice=lesson.Passed?"E   Повторить обучение отряда":"E   Войти в учебный круг";
    if(Key(KeyCode.E)&&altitude==0&&threat==null){
     lesson.Start();BeginLesson();ResetMagic();stride=0;side=circle.x;z=circle.y-.52f;dash=0;turn=tilt=heading=0;zoom=4.4f;
     Regroup();leader=2;audioFx.PlayOneShot(tones[1],.4f);
    }
    return true;
   }
   if(z<17&&!lesson.Passed)notice="Впереди справа • Учебный круг отряда";
   return false;
  }
  if(lesson.Step==Lessons.Stage.Done){
   finishTime+=dt;
   if(finishTime>4||ActionKey)LeaveSchool();
  }
  return true;
 }
 void LeaveSchool(){
  lesson.Leave();EndLesson();finishTime=0;ResetMagic();
  pulseOrb.gameObject.SetActive(false);
 }
 void DrawSchool(){
  string msg=lesson.Step==Lessons.Stage.Done?"Отряд готов    •    E — закончить":
   ((int)lesson.Step)+" / 7     "+(leader==lesson.Actor?TrainingHint[(int)lesson.Step-1]:"Tab — выберите героя    ·    "+names[lesson.Actor]);
  Panel(34,27,910,114);
  GUI.Label(new Rect(58,31,862,42),"УЧЕБНЫЙ КРУГ     /     "+names[leader]+"      •      Tab   сменить героя      Esc   выйти",small);
  GUI.Label(new Rect(58,71,872,61),msg,copy);
 }
 void SchoolView(bool walking,Vector3 hero){
  practice.gameObject.SetActive(!menu&&story.Next>=35&&z<70);
  float t=Time.time;
  targetOrb.localRotation=Quaternion.Euler(35,t*43,45);
  seal.localRotation=Quaternion.Euler(90,0,t*2.5f);
  circleMat.SetFloat("_Power",lesson.Active?.96f:.67f);
  pulseOrb.gameObject.SetActive(false);glyph.gameObject.SetActive(false);dome.gameObject.SetActive(false);
 }
}
}
