using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 readonly string[] locals={"Марта","Остап","Страж","Смотритель"};
 string[] lines;
 Traveller[] residents;
 int speaker=-1,near=-1;
 bool second;
 Texture2D shade;
 GUIStyle brand,accent;
 void Populate(){
  lines=Resources.Load<TextAsset>("residents").text.Replace("\r","").Split('\n');
  residents=new Traveller[4];
  float[] xs={-2.6f,2.7f,-2, -1.9f},zs={16,26,39,340};
  for(int i=0;i<4;i++){
   var a=residents[i]=new Traveller(world,locals[i]);
   a.root.position=World.Ground(xs[i],zs[i]);a.root.rotation=Quaternion.Euler(0,xs[i]>0?220:145,0);
  }
  shade=new Texture2D(256,1,TextureFormat.RGBA32,false);
  for(int x=0;x<256;x++)shade.SetPixel(x,0,new Color(.012f,.047f,.078f,.96f*(1-Mathf.SmoothStep(0,1,x/224f))));
  shade.wrapMode=TextureWrapMode.Clamp;shade.Apply();
  QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowDistance=52;
  QualitySettings.shadowResolution=ShadowResolution.High;
  sun.shadows=LightShadows.Soft;sun.shadowStrength=.72f;
  RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
  RenderSettings.ambientSkyColor=new Color(.65f,.72f,.84f);
  RenderSettings.ambientEquatorColor=new Color(.48f,.49f,.53f);
  RenderSettings.ambientGroundColor=new Color(.25f,.22f,.19f);
  // Render directly to the back buffer, without OnRenderImage or HDR intermediates.
  cam.renderingPath=RenderingPath.Forward;
  cam.allowHDR=false;cam.allowMSAA=true;QualitySettings.antiAliasing=4;
  ApplyDisplay(PlayerPrefs.GetInt("Eteria31.Direct",0)==1);
 }
 bool direct;
 float statusUntil;
 void ApplyDisplay(bool simple){
  direct=simple||!world.SupportsFullLighting;
  world.SetDirect(direct);
  cam.clearFlags=direct?CameraClearFlags.SolidColor:CameraClearFlags.Skybox;
  RenderSettings.fog=!direct;
  sun.shadows=direct?LightShadows.None:LightShadows.Soft;
  cam.allowMSAA=!direct;
  Debug.Log("Eteria 11.10 | rendering: "+(direct?"direct":"forward")+" | "+SystemInfo.graphicsDeviceType);
 }
 void Chat(){
  near=-1;if(story.Reading||failed)return;
  float best=3.1f;
  for(int i=0;i<4;i++){
   float distance=Vector3.Distance(World.Ground(side,z),residents[i].root.position);
   if(distance<best){best=distance;near=i;}
  }
  if(near<0)return;
  notice="E    Поговорить • "+locals[near];
  if(Key(KeyCode.E)&&altitude<=0){
   speaker=near;second=false;dash=0;stride=0;
  }
 }
 void TownView(ref Vector3 eye,ref Vector3 target){
  for(int i=0;i<4;i++){
   var a=residents[i];bool visible=!menu&&story.Next>=35&&Mathf.Abs(a.root.position.z-z)<58;
   a.root.gameObject.SetActive(visible);if(!visible)continue;
   a.Pose(0,0,0,0,0,i==speaker,false);
   if(i!=speaker)continue;
   var dir=party[leader].root.position-a.root.position;dir.y=0;
   if(dir.sqrMagnitude>.001f)a.root.rotation=Quaternion.LookRotation(dir);
   target=a.root.position+Vector3.up*1.26f;
   eye=target+a.root.forward*2.3f+a.root.right*1.12f+Vector3.up*.31f;
  }
 }
 void Welcome(){
  if(brand==null){
   brand=Style(83,Color.white);brand.fontStyle=FontStyle.Bold;
   accent=Style(19,new Color(.52f,.99f,.92f));accent.fontStyle=FontStyle.Bold;
  }
  GUI.DrawTexture(new Rect(-950,-650,950,2040),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,new Color(.012f,.047f,.078f,.96f),0,0);
  GUI.DrawTexture(new Rect(0,-650,1280,2040),shade);
  GUI.Label(new Rect(80,153,660,40),"М И Л И ’ О Н     /     М И Н Ь Х А У С",accent);
  GUI.Label(new Rect(74,192,760,118),"Кругосветка",brand);
  GUI.Label(new Rect(83,314,590,42),"Рейман     ·     Хура     ·     Адриан",copy);
  Rect hit=new Rect(83,395,307,62);
  GUI.color=hit.Contains(Event.current.mousePosition)?Color.white:new Color(.49f,.97f,.91f);
  GUI.DrawTexture(hit,Texture2D.whiteTexture);GUI.color=Color.white;
  var style=new GUIStyle(copy){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold};
  style.normal.textColor=new Color(.02f,.12f,.16f);
  GUI.Label(hit,"Начать игру     →",style);
  if(GUI.Button(hit,"",GUIStyle.none))Begin();
  Rect demo=new Rect(411,395,348,62);
  GUI.color=demo.Contains(Event.current.mousePosition)?Color.white:new Color(.64f,.83f,1);
  var play=new GUIStyle(copy){alignment=TextAnchor.MiddleCenter};
  if(GUI.Button(demo,"T     Свет Адриана",play))StartWeave();
  GUI.color=Color.white;
  if(GUI.Button(new Rect(820,394,382,62),"B    Перекрёсток эпох",accent))BeginJump(-1);
  if(GUI.Button(new Rect(820,458,425,44),"F4    Тренировка отряда",accent))StartDrill();
  Rect chapter=new Rect(83,461,505,44);
  GUI.color=chapter.Contains(Event.current.mousePosition)?Color.white:new Color(1,.82f,.49f);
  if(GUI.Button(chapter,"4    Глава IV   ·   Другая сторона Этерии",copy))StartFourth();
  GUI.color=new Color(.72f,.93f,1f);
  if(GUI.Button(new Rect(83,502,291,44),"5    Черный водопад",copy))StartJourney(5);
  if(GUI.Button(new Rect(403,502,304,44),"6    За хребтом",copy))StartJourney(6);
  if(GUI.Button(new Rect(670,502,287,44),"7    Кольцо связи",copy))StartJourney(7);
  if(GUI.Button(new Rect(958,502,309,44),"8    Сервисный тоннель",copy))StartJourney(8);
  if(GUI.Button(new Rect(850,549,396,40),"9    Северный край",copy))StartJourney(9);
  if(GUI.Button(new Rect(850,592,396,40),"0    Пепельный перрон",copy))StartJourney(10);
  if((HasEleven||HasTrail)&&GUI.Button(new Rect(83,353,624,40),"F10    Продолжить с контрольной точки",accent))ResumeLatest();
  GUI.color=Color.white;
  if(GUI.Button(new Rect(631,468,150,44),"Выход",copy))Application.Quit();
  if(GUI.Button(new Rect(83,550,430,40),VideoText(),small))ToggleDetail();
  if(GUI.Button(new Rect(525,550,318,40),VolumeText(),small))CycleAudio();
  if(HasEleven&&GUI.Button(new Rect(798,343,435,43),"Продолжить с главы XI и далее",accent))StartEleven(true,false);
  GUI.Label(new Rect(83,592,830,40),"11.5    /    F8    "+(direct?"Простое освещение":"Обычное освещение")+"     /     F6    "+(subdued?"Мягкое свечение":"Полное свечение"),small);
  GUI.Label(new Rect(82,638,1180,48),"WASD   движение      Shift   бег      Пробел   прыжок      C   присесть      Q   рывок      E   разговор      Tab   герой    J   журнал",small);
 }
}
}
