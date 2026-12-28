using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 GUIStyle teal,quiet,headingStyle,centered;
 static readonly Color Tide=new Color(.42f,.97f,.88f),Ochre=new Color(1,.78f,.42f),Slate=new Color(.035f,.079f,.1f,.978f);
 void LogStyles(){
  if(teal!=null)return;
  teal=Style(19,Tide);quiet=Style(17,new Color(.74f,.82f,.85f));headingStyle=Style(30,Color.white);
  centered=Style(22,Color.white);centered.alignment=TextAnchor.MiddleCenter;
 }
 string PreviousNotes(int id){
  int end=log.progress[id];var list=jobs[id].steps;string result="";
  for(int i=Mathf.Max(0,end-3);i<end;i++)result+=list[i].talk+"\n";
  return result.TrimEnd();
 }
 string GateCondition(){
  if(Done(8))return "Времена разделены. Этерия восстановлена.";
  if(log.progress[8]==0&&log.jumps<3)return "Пройдите через порталы три раза. Осталось переходов — "+(3-log.jumps)+".";
  if(log.progress[8]>0&&!log.Ready(jobs,8)){
   string missing="Для дежурного ещё нужны находки";
   for(int i=4;i<8;i++)if(!Done(i))missing+="\n• "+jobs[i].prize;
   return missing;
  }
  return TaskAt(8).title;
 }
 string TravelBonuses(){
  int dashCount=(Done(0)?1:0)+(Done(2)?1:0);
  int runCount=(Done(1)?1:0)+(Done(3)?1:0);
  string dashText=dashCount==0?"":"Перезарядка обычного рывка  −"+(dashCount==1?"0,15":"0,30")+" с";
  string runText=runCount==0?"":"Бег  +"+(runCount==1?"0,4":"0,8")+" м/с";
  return dashText+(dashCount>0&&runCount>0?"   •   ":"")+runText;
 }
 void JournalUI(){
  Block(0,0,1280,720,Slate);
  GUI.Label(new Rect(54,13,460,74),"Путевой журнал",title);
  string earned=TravelBonuses();
  if(earned.Length>0)GUI.Label(new Rect(526,32,698,44),earned,teal);
  GUI.Label(new Rect(60,88,940,31),"ДОРОГИ ЭТЕРИИ      /      "+(inAges?"ЭПОХИ":"ГЛАВЫ I–XX")+"       ·       K    Мастерство отряда",teal);
  Block(57,128,1167,1,new Color(.36f,.51f,.52f));
  for(int i=0;i<jobs.Length;i++){
   int y=144+52*i;
   var r=new Rect(56,y,402,47);
   bool on=page==i;
   if(on||r.Contains(Event.current.mousePosition))Block(56,y,402,47,new Color(.1f,.23f,.264f));
   if(on)Block(56,y,4,47,Tide);
   GUI.Label(new Rect(72,y,306,46),jobs[i].title,on?teal:copy);
   GUI.Label(new Rect(387,y,69,46),Done(i)?"готово":log.progress[i]+" / "+jobs[i].steps.Length,quiet);
   if(GUI.Button(r,"",GUIStyle.none))page=i;
  }
  var j=jobs[page];
  GUI.Label(new Rect(500,139,716,38),j.zone,small);
  GUI.Label(new Rect(500,177,713,49),j.title,headingStyle);
  bool ready=log.Ready(jobs,page);
  string goal=page==8?GateCondition():Done(page)?"Завершено":TaskAt(page).title;
  if(!Done(page)&&Local(page)&&ready)goal+="    ·    "+Mathf.RoundToInt((places[page]-Here).magnitude)+" м";
  GUI.Label(new Rect(500,225,710,118),goal,copy);
  GUI.Label(new Rect(500,358,713,27),"ЗАПИСИ ОТРЯДА",teal);
  GUI.Label(new Rect(500,389,713,142),log.progress[page]>0?PreviousNotes(page):"Найдите первую отметку в указанной локации. На развилке следите за бирюзовым указателем. Подойдите к цели и нажмите E.",quiet);
  GUI.Label(new Rect(500,548,720,46),"Награда   /   "+j.prize,small);
  if(ready&&Btn(500,620,339,log.selected==page?"Отслеживается":"Выбрать цель")){
   log.selected=page;KeepTasks();journal=false;
   if(!Local(page))Hint("Цель в другой локации   ·   "+j.zone);
  }
  if(Btn(884,620,330,"Закрыть    J"))journal=false;
  if(!inAges&&Btn(56,620,402,"Поручения жителей")){journal=false;rpgModal=4;}if(inAges&&Btn(56,620,402,"Открыть карту эпох    M")){journal=false;epochMap=true;}
 }
 void TaskUI(){
  int id=modal;var task=jobs[id].steps[stageIndex];
  if(Tuning){
   Panel(177,392,926,276);
   Panel(177,344,926,46);GUI.Label(new Rect(215,345,844,42),MeterText,small);
   GUI.Label(new Rect(215,411,826,45),totalChecks==3?"Адриан   /   Удержать шар маны":"Хура   /   Удержать давление линзы",headingStyle);
   GUI.Label(new Rect(215,457,820,44),"Зафиксируйте стрелку в бирюзовой зоне.   "+aligned+" из "+totalChecks,copy);
   float c=Threads.Match(modal,stageIndex,aligned),r=Threads.Width(failedTries);
   float a=failedTries>=5?0:Mathf.Max(0,c-r),b=failedTries>=5?1:Mathf.Min(1,c+r);
   Block(220,526,832,13,new Color(.17f,.27f,.32f));
   Block(220+832*a,526,832*(b-a),13,Tide);
   Block(217+Signal*832,513,6,40,Ochre);
   GUI.Label(new Rect(221,576,420,61),failedTries==0?"Esc    Отойти от устройства":"Мимо. Зона захвата расширена.",quiet);
   if(Btn(671,579,379,"Зафиксировать    E"))Capture();
   return;
  }
  if(CodePanel){
   Panel(158,91,964,551);
   GUI.Label(new Rect(197,116,873,51),task.title,headingStyle);
   GUI.Label(new Rect(197,179,876,186),PreviousNotes(id),copy);
   GUI.Label(new Rect(199,376,845,38),"Введите три числа по порядку     /     "+digits.PadRight(3,'–'),teal);
   for(int i=1;i<=3;i++)if(Btn(196+(i-1)*174,435,161,i.ToString())){Digit(i);break;}
   if(Btn(745,435,320,"Стереть"))digits="";
   GUI.Label(new Rect(197,502,879,50),Time.unscaledTime<hintEnd?hint:"Ошибку можно исправить без потери записей.",small);
   if(Btn(198,565,255,"Вернуться    Esc"))modal=-1;
   return;
  }
  Panel(93,426,1094,252);
  GUI.Label(new Rect(132,442,983,41),jobs[id].title+"     /     "+(stageIndex+1)+" из "+jobs[id].steps.Length,teal);
  GUI.Label(new Rect(132,490,1000,102),task.talk,copy);
  bool takeTask=stageIndex==0;
  if(takeTask&&Btn(133,607,309,"Вернусь позже    Esc"))modal=-1;
  if(Btn(779,607,354,takeTask?"Взять задание    E":"Продолжить    E"))SubmitTask();
 }
 static Vector2 Paper(Vector2 p)=>new Vector2(374+p.x*.308f,361-(p.y-EpochLand.Zero)*.308f);
 void MapDot(Vector2 q,Color c,float r){
  var p=Paper(q);
  Block(p.x-r-1,p.y-r-1,2*r+2,2*r+2,Color.black,r+1);
  Block(p.x-r,p.y-r,2*r,2*r,c,r);
 }
 void AgeMap(){
  Block(0,0,1280,720,Slate);
  GUI.Label(new Rect(67,8,580,52),"Карта времён",headingStyle);
  Color[] hues={new Color(.245f,.209f,.188f),new Color(.18f,.28f,.22f),new Color(.157f,.178f,.258f),new Color(.282f,.238f,.143f)};
  for(int k=0;k<4;k++){
   float x=k==0||k==3?374:87,y=k<2?74:361;
   Block(x,y,286,286,hues[k]);
   GUI.Label(new Rect(x+16,y+12,245,33),periods[k],copy);
  }
  for(int k=0;k<13;k++){
   Block(88+k*47.67f,74,1,572,new Color(1,1,1,.086f));
   Block(88,74+k*47.67f,572,1,new Color(1,1,1,.086f));
  }
  for(int k=0;k<9;k++)MapDot(GateAt(k),Tide,k>3?5:3);
  for(int k=4;k<=8;k++)if(log.Ready(jobs,k))MapDot(places[k],Ochre,7);
  if(Escorting)MapDot(sheepPoint,new Color(1,.47f,.38f),6);
  MapDot(Here,Color.white,5);
  GUI.Label(new Rect(89,656,600,34),"Север ↑     /     Сторона квадрата ≈ 155 м",quiet);
  GUI.Label(new Rect(705,67,542,51),"Перекрёсток эпох",headingStyle);
  GUI.Label(new Rect(708,125,493,79),"Белая точка — отряд. Золотая — задание. Бирюзовая — проход. Овца отмечена красным.",copy);
  GUI.Label(new Rect(708,217,502,97),"Прыгните в портал или нажмите E. Южный проход у центра ведёт к сюжету. В каждую эпоху можно дойти пешком.",quiet);
  GUI.Label(new Rect(708,323,478,39),"ПЕРЕХОДОВ    /    "+log.jumps,teal);
  GUI.Label(new Rect(708,365,493,180),GateCondition(),copy);
  if(Btn(708,559,493,"Путевой журнал    J")){epochMap=false;journal=true;page=8;}
  if(Btn(708,622,493,"Закрыть    M"))epochMap=false;
 }
 void Pointer(Vector2 target,Color tint,float y,string label){
  var delta=target-Here;
  float angle=Mathf.DeltaAngle(turn,Mathf.Atan2(delta.x,delta.y)*Mathf.Rad2Deg);
  var prev=GUI.matrix;var pivot=V(826,y+23,0);
  GUI.matrix=prev*Matrix4x4.Translate(pivot)*Matrix4x4.Rotate(Quaternion.Euler(0,0,angle))*Matrix4x4.Translate(-pivot);
  for(int j=0;j<10;j++)Block(826-j,y+10+j,1+2*j,1.5f,tint);
  Block(824,y+17,5,17,tint);GUI.matrix=prev;
  GUI.Label(new Rect(850,y,365,48),label+"   ·   "+Mathf.RoundToInt(delta.magnitude)+" м",quiet);
 }
 readonly string[] voices={
  "Связист: Пикап сгорел до рассвета. Помню, техники ставили номер под колёсной аркой.",
  "Механик: Нажмите тумблеры в порядке обхода. Стоит перепутать провода, и схема гаснет. Начните заново.",
  "Сторож: По ночам за башнями звенит овечий колокольчик. Но откуда в этом городе овцы?",
  "Пастушка: Если овца останется позади, подойдите к ней. Рядом с вами ей будет спокойнее.",
  "Писец: Все мои часы отстают на одну минуту всякий раз, когда кто-то приходит издали.",
  "Мельник: Тут за стеной утром стояла телега без лошадей. И всё железное, даже колёса.",
  "Чародей: Руны поют, когда рядом Адриан. Послушайте их у камней за деревней.",
  "Травница: Дракона лучше не тревожить. Ему снится, будто он стоит на гребне железной башни.",
  "Ученик: Сколько лучей на камне, столько раз надо повернуть ключ. Читайте руны по порядку.",
  "Охотник чертит пальцем длинную шею на земле и показывает на поляну за палатками.",
  "Девушка держит у уха тёмный камень. Сквозь треск костра доносится ровный ход часов.",
  "Старейшина накрывает угли рукой. В его ладони на мгновение вспыхивает бирюзовая точка."
 };
 void StatusTasks(){
  int id=TrackId();
  if(inAges){
   Panel(37,31,680,107);
   float r=Mathf.Max(Mathf.Abs(side),Mathf.Abs(z-EpochLand.Zero));
   GUI.Label(new Rect(60,37,625,46),periods[r<165?4:EpochLand.Quarter(side,z-EpochLand.Zero)],headingStyle);
   GUI.Label(new Rect(60,85,636,41),names[leader]+"      /      "+(Done(8)?"Мир восстановлен":"Переходы   "+log.jumps)+"      ·      Tab   герой",teal);
   RoleHud(560);
   GUI.Label(new Rect(58,650,1195,48),"J    журнал        M    карта        E    действие        ПКМ    обзор        B    "+(fromMenu?"в меню":"у портала — к сюжету")+"        Esc    журнал",small);
  }
  if(threat!=null)return;
  if(id>=0){
   Panel(794,231,450,129);
   GUI.Label(new Rect(815,239,407,31),"J   /   "+jobs[id].title,teal);
   GUI.Label(new Rect(815,271,412,45),TaskAt(id).title,quiet);
   Pointer(places[id],Tide,310,jobs[id].zone.Split('•')[0].Trim());
  }
  if(inAges&&Escorting){
   Panel(794,372,450,54);Pointer(sheepPoint,Ochre,375,(sheepPoint-Here).magnitude>=24?"Овца ждёт":"Овца");
  }
  string text="";
  if(nearby>=0)text=Requirement(nearby)==""?"E    "+TaskAt(nearby).title:Requirement(nearby);
  else if(inAges&&gate>=0)text="E    Войти в портал    /    "+GateName(gate);
  else if(inAges&&citizen>=0)text="E    Поговорить с местным жителем";
  else if(localResident>=0)text="E    Поговорить • "+locals[localResident];
  else if(!inAges&&(TrailGate()-Here).sqrMagnitude<7)text="G    Войти в портал    /    Перекрёсток эпох";
  else if(Time.unscaledTime<hintEnd)text=hint;
  else if(!inAges)text="J   Задания      G   у портала — в эпохи";
  if(text!=""){
   if(inAges||nearby>=0||localResident>=0||Time.unscaledTime<hintEnd||text.StartsWith("G ")){
    Panel(217,451,844,65);GUI.Label(new Rect(233,455,809,57),text,centered);
   }else{
    Panel(794,373,450,46);GUI.Label(new Rect(813,377,420,38),text,quiet);
   }
  }
 }
 bool EpochUI(){
  LogStyles();
  if(warp>0){
   float f=Mathf.Sin(Mathf.PI*warp/1.62f);
   Block(-1300,-890,4000,2500,new Color(.02f,.1f,.14f,Mathf.Clamp01(f*f*1.23f)));
   GUI.Label(new Rect(160,300,960,90),travelGate<0?"Перекрёсток эпох":GateName(travelGate),centered);return true;
  }
  if(movie>0){
   Block(-1200,-620,3600,700,Color.black);Block(-1200,616,3600,800,Color.black);
   GUI.Label(new Rect(83,19,1000,49),"ЭТЕРИЯ     /     Последнее совпадение",teal);
   GUI.Label(new Rect(85,625,800,48),shotNames[MovieShot],headingStyle);
   GUI.Label(new Rect(86,671,966,36),"Рейман     ·     Хура     ·     Адриан         /         Модели животных — Quaternius",small);
   GUI.Label(new Rect(1023,646,226,34),"Esc    Пропустить",quiet);return true;
  }
  if(visitor>=0){
   Panel(92,404,1096,272);GUI.Label(new Rect(126,421,1000,39),locals[visitor],small);
   GUI.Label(new Rect(126,462,1014,137),lines[visitor*2]+"\n"+lines[visitor*2+1],copy);
   if(Btn(791,605,357,"Попрощаться    E"))visitor=-1;
   return true;
  }
  if(companion>=0){
   Panel(93,453,1094,206);
   GUI.Label(new Rect(128,478,1012,96),voices[3*(companion/15)+companion%3],copy);
   if(Btn(774,589,361,"Попрощаться    E"))companion=-1;
   return true;
  }
  if(modal>=0){TaskUI();return true;}
  if(journal){JournalUI();return true;}
  if(epochMap){AgeMap();return true;}
  if(OpenTrail)StatusTasks();
  return inAges;
 }
}
}
