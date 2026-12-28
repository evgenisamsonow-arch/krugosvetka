using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 // Replay the same three opponents as the road encounter. No journey,
 // task or checkpoint input is processed inside the drill.
 bool sparring;
 static readonly int[] drillIds={1,57,58};
 int Tally(){
  int n=0;foreach(int id in drillIds)if(Hunt.Marked(hunted,id))n++;
  return n;
 }
 void StartDrill(){
  Begin();story=Story.Practice(book);sparring=true;enemy=3;
  EnterArea(0,116);zoom=4.65f;roadHurt=.55f;
 }
 void DrillTick(float dt){
  if(Key(KeyCode.Escape)){sparring=false;ResetGame();menu=true;return;}
  if(Key(KeyCode.Backspace)||leader==0&&Key(KeyCode.R)){StartDrill();return;}
  if(!knocked&&!travelling&&Key(KeyCode.Tab))leader=(leader+1)%3;
  if(knocked)return;
  if(Held(KeyCode.Mouse1)){
   turn+=Input.GetAxisRaw("Mouse X")*3;
   tilt=Mathf.Clamp(tilt-Input.GetAxisRaw("Mouse Y")*2,-14,42);
  }
  zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*.48f,1.25f,9);
  if(Tally()==drillIds.Length){stride=0;RoadTick(dt);return;}
  var old=Here;
  for(float t=dt;t>0;t-=.0125f)Walk(Mathf.Min(t,.0125f),t==dt);
  Footfall((Here-old).magnitude);
  RoadTick(dt);if(!knocked)SpellInput(dt);
 }
 void DrillUI(){
  int n=Tally();bool done=n==drillIds.Length;
  Panel(28,28,652,96);
  GUI.Label(new Rect(49,36,610,38),knocked?"Отряд повержен":done?"Бой окончен   /   Все трое повержены":
   "Тренировка   /   Побеждено "+n+" из 3       Здоровье "+health,copy);
  GUI.Label(new Rect(49,78,610,34),"Backspace  Повторить    Tab  Герой    K  Приёмы    Esc  Выход",small);
  if(knocked||done)return;
  RoadHud();SpellHud();
  GUI.Label(new Rect(46,583,850,41),spells.Guarding?"Нажми Ctrl перед самым ударом, чтобы ответить мечом.":
   "Z / Y   Приёмы героя    •    Tab   Смена героя    •    K   Описание",small);
 }
}
}
