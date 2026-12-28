using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 GUIStyle fourthText;
 static string TripClock115(int day)=>day<1?"До выхода · 90 дней":"День "+day+" из 90 · осталось "+(90-day);
 int EarlyDay115=>story.Next<35?0:story.Next<=36?1:story.Next==361?(story.Reading?2:1):story.Next<57?2:3;
 string NorthClock115=>JourneyClock();
 void FourUI(){
  if(fourthText==null)fourthText=Style(22,new Color(.96f,.97f,.99f));
  if(Weaving)return;
  if(FourCaptionPending&&!paused){ManuscriptCaption(four.Current.narration,"IV",()=>fourCaptionSeen=four.Index);return;}
  if(paused||act=="End"){
   Panel(56,151,654,423);
   GUI.Label(new Rect(92,178,570,77),paused?"Пауза":"Конец главы IV",title);
   GUI.Label(new Rect(94,264,573,58),paused?manuscript.title:"С рассветом выходим на север.",copy);
   if(Btn(94,342,531,paused?"Продолжить":"Глава V    ·    На север      E")){if(paused){paused=false;take.UnPause();}else OpenTransitToV();}
   if(Btn(94,412,531,paused?"Начать с первой главы":"Повторить главу IV")){if(paused)Begin();else StartFourth();}
   if(Btn(94,480,531,"Главное меню")){ResetGame();menu=true;}
   return;
  }
  if(act=="Read"){
   var page=four.Current;
   float extra=CaptionOverflow(page.text,fourthText,1089,114);
   Panel(67,463-extra,1146,222+extra);
   GUI.Label(new Rect(96,472-extra,920,32),page.speaker.ToUpperInvariant(),small);
   GUI.Label(new Rect(96,507-extra,1089,114+extra),page.text,fourthText);
   GUI.Label(new Rect(96,626,695,39),"IV    /    ДРУГАЯ СТОРОНА ЭТЕРИИ   •   "+JourneyClock(),small);
   if(Btn(959,621,224,"Далее     E"))Do4(ChapterFour.Command.Continue);
   return;
  }
  if(act=="Cast"||act=="Cross"){
   if(act=="Cross"&&elapsed>3.95f){
    GUI.color=new Color(.86f,.95f,1,Ramp(elapsed,3.95f,4.6f));
    GUI.DrawTexture(new Rect(-1600,-1000,4400,2700),Texture2D.whiteTexture);GUI.color=Color.white;
   }
   return;
  }
  if(four.Free){
   Panel(32,27,851,108);
   string line=act=="Bridge"?manuscript.title:line4<10?"IV     /     Деревни     ·     "+names[leader]:
       act=="Camp"?"Лепёшки и фляги получены     ·     "+names[leader]:"Обсидиановый дракон     ·     "+names[leader]+"     ·     Здоровье "+health;
   GUI.Label(new Rect(56,34,809,36),line+"   •   "+JourneyClock(),small);
   GUI.Label(new Rect(56,70,809,50),notice,copy);Compass();
   if(cargoEarned114>0&&line4<=10){Panel(32,143,535,49);GUI.Label(new Rect(53,145,497,43),"За перевозки: +"+cargoEarned114.ToString("N0")+" енг",small);}
   if(four.Roam)RoleHud(631);
   return;
  }
  if(act=="Gift")notice="Стадо в загоне     ·     Получены тёплые лепёшки и фляги с отваром";
  if(act=="Ash")notice="Хура перепутал две буквы. Из-за холма доносится рёв.";
  if(act=="Watch")notice="Адриан остаётся у огня.";
  if(act=="Cover"){
   Panel(270,502,740,59);
   GUI.Label(new Rect(297,510,695,41),(rollCount>0?"Повтор   ·   ":"")+"Здоровье "+health+"      Чёрное пламя через "+Mathf.Max(0,3.42f-elapsed).ToString("0.0")+" с",small);
  }
  if(notice.Length>0){
   Panel(209,588,862,74);
   GUI.Label(new Rect(242,596,814,58),notice,fourthText);
  }
 }
}
}
