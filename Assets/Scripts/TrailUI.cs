using UnityEngine;
using JInput=Eteria.Journey.Input;
namespace Eteria {
public partial class EteriaGame {
 Texture2D atlas;
 GUIStyle trailCaption;
 string TitleNorth=>Beyond?(hike.Chapter==9?"IX   /   Северный край":"X   /   Пепельный перрон"):Eight?"VIII   /   Сервисный тоннель":Seven?"VII   /   Кольцо связи":hike.Chapter==5?"V   /   Черный водопад":"VI   /   За хребтом";
 int Visits=>Seven?finds>>3:finds;
 int FoundNorth=>(Visits&1)+((Visits>>1)&1)+((Visits>>2)&1);
 void Block(float x,float y,float w,float h,Color inkColor,float radius=0){
  GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,inkColor,0,radius);
 }
 void AtlasUI(){
  if(Beyond){LineAtlas();return;}
  if(Eight){ServiceAtlas();return;}
  if(Seven){RelayAtlas();return;}
  if(!atlas)atlas=Resources.Load<Texture2D>("north_chart");
  GUI.DrawTexture(new Rect(0,0,1280,720),atlas);
  if(!CarryMap){
   Block(1012,149,268,406,new Color(.06f,.12f,.15f));
   GUI.Label(new Rect(1046,268,208,94),"За хребтом",copy);
   GUI.Label(new Rect(1046,343,194,69),"Для этого участка нужна схема",small);
  }
  for(int j=0;j<3;j++){
   float s=NorthViews[j];
   if((finds&(1<<j))!=0)Block(64+.307f*s-6,350+.665f*(Profile.Center(s)+Profile.Spur(s))-6,12,12,new Color(.93f,.69f,.24f),6);
  }
  float u=64+.307f*ahead,v=350+.665f*side,rad=14+Mathf.Sin(Time.unscaledTime*4)*3;
  Block(u-rad,v-rad,2*rad,2*rad,new Color(.34f,.95f,.94f,.33f),rad);
  Block(u-9,v-9,18,18,Color.white,9);
  Block(u-5,v-5,10,10,new Color(.04f,.28f,.32f),5);
  GUI.Label(new Rect(45,642,472,51),TitleNorth,copy);
  GUI.Label(new Rect(526,642,453,51),"Боковые тропы    "+FoundNorth+" / 3"+(paragraph>=46?"      Жетоны    3 / 3":""),small);
  if(Btn(994,642,239,"Закрыть    M"))overview=false;
 }
 // Grow upwards only, keeping the footer and the Next button in place.
 static float CaptionOverflow(string text,GUIStyle style,float width,float height)=>
  Mathf.Max(0,Mathf.Ceil(style.CalcHeight(new GUIContent(text),width))+4-height);
 void TrailUI(){
  if(overview){AtlasUI();return;}
  if(Weaving)return;
  if(JourneyCaptionPending&&!paused){ManuscriptCaption(beat.narration,TitleNorth,()=>journeyCaptionSeen=hike.Index);return;}
  if(surveying){
   Panel(40,576,674,91);
   GUI.Label(new Rect(65,580,612,46),ViewNames[lookout],copy);
   GUI.Label(new Rect(65,622,612,38),"E    Вернуться к отряду",small);
   return;
  }
  if(paused||cue=="End"){
   if(!paused&&Btn(731,343,468,"B    Продолжить на Перекрёстке эпох"))BeginJump(-1);
   Panel(56,151,640,423);
   GUI.Label(new Rect(92,178,570,77),paused?"Пауза":"Пепельный перрон",title);
   GUI.Label(new Rect(94,254,562,75),paused?TitleNorth:"Конец главы X     /     День 6 из 90\nВ запасе 84 дня.",copy);
   if(Btn(94,342,531,paused?"Продолжить":"Главное меню     Enter")){
    if(paused)TogglePauseNorth();else{ResetGame();menu=true;}return;
   }
   if(Btn(94,412,531,paused?(HasTrail?"К сохранению":"С начала главы"):"Повторить главу X")){
    StartJourney(paused&&HasTrail?-1:hike.Chapter);return;
   }
   if(Btn(94,480,531,paused?"Главное меню":"Северный край    ·    Глава IX")){
    if(paused){ResetGame();menu=true;}else StartJourney(9);
   }
   return;
  }
  if(Beyond&&LineHUD())return;
  if(cue=="Read"){
   if(trailCaption==null)trailCaption=Style(22,new Color(.96f,.97f,.99f));
   float extra=beat.text.Length>191?CaptionOverflow(beat.text,trailCaption,1088,116):0;
   Panel(67,463-extra,1146,222+extra);
   GUI.Label(new Rect(96,472-extra,920,32),beat.speaker.ToUpperInvariant(),small);
   GUI.Label(new Rect(96,504-extra,1088,116+extra),beat.text,trailCaption);
   GUI.Label(new Rect(96,626,823,39),TitleNorth+"   ·   "+NorthClock115+(Beyond?"       M    Схема пути":Eight?"       M    Схема тоннеля":CarryMap?"       M    Схема котловины":""),small);
   if(Btn(959,621,224,"Далее     E"))ActNorth(JInput.Next);
   return;
  }
  if(hike.Walking){
   Panel(32,27,758,101);
   GUI.Label(new Rect(56,33,695,35),TitleNorth+"   ·   "+names[leader]+"   ·   "+NorthClock115+(flashSave>0?"  /  Сохранено":""),small);
   GUI.Label(new Rect(56,67,715,54),notice!=""?notice:beat.text,copy);
   Block(36,125,754*Mathf.Clamp01(Beyond?LineProgress:Eight?ServiceProgress:Seven?(ahead-3045)/2048:(ahead-43)/3002),3,new Color(.23f,.91f,.87f));
   float delta=Vector2.SignedAngle(new Vector2(Mathf.Sin(turn*Mathf.Deg2Rad),Mathf.Cos(turn*Mathf.Deg2Rad)),destination-Here);
   string direction=Mathf.Abs(delta)>136?"Назад":delta>22?"Левее":delta< -22?"Правее":"Вперёд";
   Panel(975,32,268,55);
   GUI.Label(new Rect(993,36,245,46),direction+"    ·    "+Mathf.CeilToInt(Vector2.Distance(Here,Beyond?LineGoal:Eight?ServiceGoal:new Vector2(Profile.Center(beat.at),Profile.Origin+beat.at)))+" м",small);
   if(travelClock-bookmark<3.15f){
    Panel(32,143,448,52);
    GUI.Label(new Rect(56,144,402,49),"Боковая тропа исследована     "+FoundNorth+" / 3",small);
   }
   if(lookout>=0){
    Panel(32,559,682,57);
    GUI.Label(new Rect(55,563,632,49),"E    Осмотреть     /     "+ViewNames[lookout],small);
   }
   if(!OnFootway)RoleHud(628);
   Panel(826,633,425,65);
   GUI.Label(new Rect(840,635,400,62),"M    карта    F5    сохранить     "+(FreeMarch?"Tab    герой":"ПКМ    обзор"),small);
   return;
  }
  if(cue=="Rungs"){
   Panel(271,568,738,98);
   GUI.Label(new Rect(297,581,680,54),"Удерживайте W или S для спуска     ·     "+Mathf.CeilToInt(19*(1-fx))+" м",copy);
   Block(297,644,677*fx,4,new Color(.23f,.91f,.87f));return;
  }
  if(cue=="Still"){ScanUI();return;}
  if(beat.duration>0)return;
  bool cast=hike.CastKey;
  Panel(188,586,904,86);
  GUI.Label(new Rect(210,599,147,55),beat.speaker,small);
  if(Btn(355,605,708,(cast?"R":"E")+"      "+beat.text))ActNorth(cast?JInput.Spell:JInput.Use);
 }
}
}
