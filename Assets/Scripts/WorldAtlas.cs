using System;
using System.Collections.Generic;
using UnityEngine;
namespace Eteria {
 // Dedicated post-story planet. The existing time-epoch world at z=15000 is not Telluri.
 public static class TeluriTerrain {
  public const float Origin=20000, Half=360, Step=4;
  public static bool Inside(float x,float z)=>Mathf.Abs(x)<=Half&&Mathf.Abs(z-Origin)<=Half;
  public static float Raw(float x,float z){
   float d=z-Origin; float r=Mathf.Max(Mathf.Abs(x),Mathf.Abs(d));
   float field=4+3.1f*Mathf.Sin(x*.019f)*Mathf.Cos(d*.017f)+1.8f*Mathf.PerlinNoise(x*.025f+34,d*.025f+52);
   return Mathf.Lerp(5,field,Mathf.SmoothStep(0,1,(r-150)/90)) + 12*Mathf.SmoothStep(0,1,(r-320)/40);
  }
  public static float Height(float x,float z){
   if(!Inside(x,z))return float.NaN;
   float a=Mathf.Floor(x/Step)*Step,b=Origin+Mathf.Floor((z-Origin)/Step)*Step;
   float u=(x-a)/Step,v=(z-b)/Step;
   return u+v<=1?(1-u-v)*Raw(a,b)+u*Raw(a+Step,b)+v*Raw(a,b+Step):(u+v-1)*Raw(a+Step,b+Step)+(1-u)*Raw(a,b+Step)+(1-v)*Raw(a+Step,b);
  }
 }
 public partial class EteriaGame {
  bool telluriBuilt;
  Transform freeHomeBridge;
  static readonly Vector2 FreeBridgeHome=new Vector2(0,661.4f),FreeBridgeValley=new Vector2(0,Valley.Origin+1);
  void EnsureFreeBridge(){
   if(!living.freeWorld)return;
   if(!freeHomeBridge){
    freeHomeBridge=Node("Восстановленный Мост судеб",world.map,World.Ground(0,661.4f)+V(0,2.05f,0));
    for(int i=0;i<56;i++){float a=i*Mathf.PI/28,b=(i+1)*Mathf.PI/28;XIRod(freeHomeBridge,V(2*Mathf.Cos(a),2*Mathf.Sin(a),0),V(2*Mathf.Cos(b),2*Mathf.Sin(b),0),.052f,145);}
   }
   freeHomeBridge.gameObject.SetActive(true);XISet("returnPortal",true);
  }
  bool AtFreeBridge=>living.freeWorld&&(Vector2.Distance(Here,FreeBridgeHome)<5||Vector2.Distance(Here,FreeBridgeValley)<5);
  bool FreeBridgeInput(){
   if(!AtFreeBridge||!Key(KeyCode.E)||altitude>.1f)return false;
   Vector2 dest=Vector2.Distance(Here,FreeBridgeHome)<5?new Vector2(0,Valley.Origin+3):new Vector2(0,663.8f);
   roads.Stream(dest.y,RoadWorld.Area(dest.y),fullDetail);Physics.SyncTransforms();
   if(!world.Clear(dest.x,dest.y))dest=FindClear(dest.x,dest.y);
   if(!world.Clear(dest.x,dest.y)){Hint("Проход закрыт препятствием.");return true;}
   EnterArea(dest.x,dest.y);rpgFade=1;AtlasExplore(true);XISave();Debug.Log("FREE BRIDGE crossed at "+Here);return true;
  }
  bool PortalUnlocked=>eleven!=null&&storyRiftStatus==2&&!StoryRiftActive&&eleven.Index>=eleven.CityArrivalIndex;
  bool storyRiftRestorePermitted(string key)=>PlayerPrefs.GetInt(key+StoryRiftSave,0)==2;
  bool OnTelluri=>TeluriTerrain.Inside(side,z);
  void LeaveFinale(){
   if(eleven==null||!eleven.Final)return;
   living.freeWorld=true;paused=false;openMap=false;atlasOpen=false;XIHideCombat();destination=Here;storyDistance=0;EnsureFreeBridge();XISave();
   Debug.Log("POSTGAME open world at "+Here);
  }
  void FreeWorldTick(float dt){
   if(InJournal){LogInput();return;}
   if(Key(KeyCode.Escape)){paused=!paused;return;}
   if(paused)return;
   if(knocked){if(ActionKey){health=100;knocked=false;ResetMagic();}return;}
   if(Key(KeyCode.F5)){if(world.Clear(side,z)&&altitude<=.01f)XISave();return;}
   if(Key(KeyCode.F10)){StartEleven(true,false);return;}
   if(FreeBridgeInput()||FieldInteractions())return;
   if(Key(KeyCode.Tab)&&!storm.Active){leader=(leader+1)%3;spells.Switch();ClearBlade();}
   if(Held(KeyCode.Mouse1)){turn+=Input.GetAxisRaw("Mouse X")*3;tilt=Mathf.Clamp(tilt-Input.GetAxisRaw("Mouse Y")*2,-15,42);}
   zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*.46f,1.35f,10);
   var old=Here;for(float t=dt;t>0;t-=.0125f)Walk(Mathf.Min(.0125f,t),t==dt);
   Footfall((Here-old).magnitude);
   roadHurt=Mathf.Max(0,roadHurt-dt);ArmGuard();StormTick(dt);ArtsTick(dt);RpgFightTick(dt);SpellInput(dt);
  }
  void FreeWorldHUD(){
   if(paused){Panel(257,165,766,383);GUI.Label(new Rect(289,187,706,76),"Пауза",title);if(Btn(295,282,690,"Продолжить"))paused=false;if(Btn(295,361,690,"Сохранить и выйти в меню")){XISave();ExitEleven();ResetGame();menu=true;}return;}
   Panel(28,22,820,82);GUI.Label(new Rect(49,28,780,36),OnTelluri?"Теллури · Свободное исследование":"Этерия · Свободное исследование",copy);
   GUI.Label(new Rect(49,62,780,34),"Сюжет завершён · "+JourneyClock(),small);RoleMessages();RoleHud(628);SkillStrip();
   if(AtFreeBridge){Panel(740,200,504,52);GUI.Label(new Rect(760,208,465,38),"E  Перейти через Мост судеб",copy);}GUI.Label(new Rect(815,673,435,35),"M карта   J задания   F5 сохранить",small);
  }
  void TravelHuraPortal(){
   if(!PortalUnlocked||leader!=1||!huraRift||!huraRift.Stable)return;
   bool was=OnTelluri;Vector2 destinationPoint;
   if(!was){living.returnX=side;living.returnZ=z;BuildTeluri();destinationPoint=new Vector2(0,TeluriTerrain.Origin-18);}
   else destinationPoint=new Vector2(living.returnX,living.returnZ);
   roads.Stream(destinationPoint.y,RoadWorld.Area(destinationPoint.y),fullDetail);Physics.SyncTransforms();
   if(!world.Clear(destinationPoint.x,destinationPoint.y))destinationPoint=FindClear(destinationPoint.x,destinationPoint.y);
   if(!world.Clear(destinationPoint.x,destinationPoint.y)||was==TeluriTerrain.Inside(destinationPoint.x,destinationPoint.y)){Hint("Нет безопасной точки выхода.");return;}
   huraRift.Clear();RpgClearFoes();EnterArea(destinationPoint.x,destinationPoint.y);rpgFade=1;AtlasExplore(true);XISave();
   Debug.Log("HURA FREE TRANSIT to "+(OnTelluri?"Telluri":"Eteria")+" at "+Here);
  }
  void BuildTeluri(){
   if(telluriBuilt)return;telluriBuilt=true;RpgMats();
   GridRegion("Теллури — поверхность",-TeluriTerrain.Half,TeluriTerrain.Half,TeluriTerrain.Origin-TeluriTerrain.Half,TeluriTerrain.Origin+TeluriTerrain.Half,TeluriTerrain.Step,TeluriTerrain.Raw);
   Physics.SyncTransforms();RpgCatalog();Debug.Log("TELLURI supported terrain ready");
  }
  void CreateQuestSign(LivingSite s){
   var t=Node("Задание жителя",s.npc,V(0,2.55f,0));
   s.questSign=t.gameObject.AddComponent<TextMesh>();s.questSign.anchor=TextAnchor.MiddleCenter;s.questSign.alignment=TextAlignment.Center;
   s.questSign.fontSize=60;s.questSign.characterSize=.048f;s.questSign.color=new Color(1,.86f,.29f);
  }
  void UpdateQuestSign(LivingSite s){
   if(!s.questSign)return;int state=living.progress[s.id];s.questSign.text=state==0?"!":state==2?"?":state==1?"•":"";
   s.questSign.color=state==2?new Color(.45f,1,.64f):new Color(1,.86f,.29f);
   s.questSign.transform.rotation=cam.transform.rotation;
  }
  Vector2 journalScroll;
  void AtlasQuestJournal(){
   Panel(84,44,1112,635);GUI.Label(new Rect(108,65,1064,65),"Журнал поручений",title);
   GUI.Label(new Rect(108,130,880,35),"Выберите поручение для отслеживания. Знак ! над жителем — новое задание.",small);
   if(Btn(970,105,188,"Сюжет и эпохи")){rpgModal=0;journal=true;page=TrackId();if(page<0)page=0;return;}
   var active=new List<LivingSite>();foreach(var s in livingSites)if(living.progress[s.id]>0||living.visited[s.id]>0)active.Add(s);
   journalScroll=GUI.BeginScrollView(new Rect(108,180,1055,423),journalScroll,new Rect(0,0,1028,Mathf.Max(420,active.Count*75)));
   if(active.Count==0)GUI.Label(new Rect(10,12,990,50),"Поговорите с жителем, над которым виден знак !. E — разговор, U — действия поручения.",copy);
   for(int i=0;i<active.Count;i++){
    var s=active[i];float y=i*75;int st=living.progress[s.id];
    GUI.Label(new Rect(10,y,645,31),s.name+"  ·  "+QuestNames[s.work],copy);
    GUI.Label(new Rect(10,y+31,650,36),st==0?"Доступно у жителя":st==1?"Выполнить поручение":st==2?"Вернуться за наградой":"Завершено",small);
    if(st>0&&st<3&&Btn(700,y+6,285,living.selected==s.id?"Отслеживается":"Отслеживать")){living.selected=s.id;RpgSave();}
   }
   GUI.EndScrollView();if(Btn(864,617,288,"Закрыть Esc"))rpgModal=0;
  }
  // Real world coordinates at 12/4 m respectively; separate persistent fog masks.
  bool atlasOpen;Texture2D atlasEt,atlasTe;HashSet<int> atlasKnownE,atlasKnownT;Vector2 atlasCenter;float atlasZoom=1;float atlasLast=-100;
  static readonly Color32 Unknown=new Color32(22,27,29,255);
  const int EWidth=176,EHeight=1076,TWidth=180,THeight=180;
  int AtlasW=>OnTelluri?TWidth:EWidth;
  int AtlasH=>OnTelluri?THeight:EHeight;
  float AtlasCell=>OnTelluri?4:12;
  float AtlasMinX=>OnTelluri?-360:-960;
  float AtlasMinZ=>OnTelluri?19640:-96;
  HashSet<int> Known=>OnTelluri?atlasKnownT:atlasKnownE;
  List<int> Discovery=>OnTelluri?living.exploredT:living.exploredE;
  void AtlasReset(){if(freeHomeBridge)freeHomeBridge.gameObject.SetActive(false);XISet("returnPortal",false);atlasOpen=false;atlasLast=-100;atlasKnownE=null;atlasKnownT=null;if(atlasEt)Destroy(atlasEt);if(atlasTe)Destroy(atlasTe);atlasEt=atlasTe=null;}
  void AtlasEnsure(){
   if(atlasKnownE==null)atlasKnownE=new HashSet<int>(living.exploredE);
   if(atlasKnownT==null)atlasKnownT=new HashSet<int>(living.exploredT);
  }
  int AtlasKey(Vector2 pos){int x=Mathf.FloorToInt((pos.x-AtlasMinX)/AtlasCell),y=Mathf.FloorToInt((pos.y-AtlasMinZ)/AtlasCell);return x<0||x>=AtlasW||y<0||y>=AtlasH?-1:x+y*AtlasW;}
  Vector2 AtlasPoint(int index)=>new Vector2(AtlasMinX+(index%AtlasW+.5f)*AtlasCell,AtlasMinZ+(index/AtlasW+.5f)*AtlasCell);
  bool AtlasDiscovered(Vector2 p){int n=AtlasKey(p);return n>=0&&Known.Contains(n);}
  Color32 AtlasTint(int index){
   Vector2 p=AtlasPoint(index);float h=Relief.Height(p.x,p.y);
   if(float.IsNaN(h))return new Color32(39,65,74,255);
   Color color=OnTelluri?Color.Lerp(new Color(.30f,.32f,.34f),new Color(.53f,.47f,.52f),Mathf.Clamp01(h/30)):Color.Lerp(new Color(.36f,.46f,.31f),new Color(.68f,.68f,.56f),Mathf.Clamp01(h/75));
   if(!OnTelluri&&ElevenLand.IsNorth(p.x,p.y)){int region=ElevenLand.Area(p.x,p.y);if(region==1)color=Color.Lerp(color,new Color(.72f,.72f,.65f),.55f);if(ElevenLand.DeepWater(p.x,p.y))color=new Color(.26f,.49f,.55f);}
   float slope=Relief.Height(p.x+AtlasCell*.35f,p.y+AtlasCell*.35f)-h;if(!float.IsNaN(slope))color*=1-Mathf.Clamp(slope*.026f,-.17f,.24f);
   return color;
  }
  void AtlasExplore(bool forced=false){
   if(menu||inAges||Weaving||sparring||StoryRiftActive||!loaded)return;
   if(!forced&&Time.unscaledTime<atlasLast)return;atlasLast=Time.unscaledTime+.4f;
   AtlasEnsure();int k=AtlasKey(Here);if(k<0)return;
   int cx=k%AtlasW,cy=k/AtlasW,r=Mathf.CeilToInt((OnTelluri?30:35)/AtlasCell);bool added=false;
   var tex=OnTelluri?atlasTe:atlasEt;
   for(int x=-r;x<=r;x++)for(int y=-r;y<=r;y++){
    if(x*x+y*y>r*r||cx+x<0||cx+x>=AtlasW||cy+y<0||cy+y>=AtlasH)continue;
    int index=cx+x+(cy+y)*AtlasW;if(!Known.Add(index))continue;Discovery.Add(index);added=true;
    if(tex)tex.SetPixel(index%AtlasW,index/AtlasW,AtlasTint(index));
   }
   if(added&&tex)tex.Apply(false);
  }
  Texture2D AtlasTexture(){
   AtlasEnsure();Texture2D tex=OnTelluri?atlasTe:atlasEt;
   if(tex)return tex;
   tex=new Texture2D(AtlasW,AtlasH,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
   var pixels=new Color32[AtlasW*AtlasH];for(int i=0;i<pixels.Length;i++)pixels[i]=new Color32((byte)(22+Mathf.PerlinNoise(i%AtlasW*.09f,i/AtlasW*.09f)*7),(byte)(27+Mathf.PerlinNoise(i%AtlasW*.09f,i/AtlasW*.09f)*7),(byte)(29+Mathf.PerlinNoise(i%AtlasW*.09f,i/AtlasW*.09f)*6),255);
   foreach(int k in Known)if(k>=0&&k<pixels.Length)pixels[k]=AtlasTint(k);
   tex.SetPixels32(pixels);tex.Apply(false);if(OnTelluri)atlasTe=tex;else atlasEt=tex;return tex;
  }
  bool AtlasInput(){
   if(atlasOpen){if(Key(KeyCode.Escape)||Key(KeyCode.M)){atlasOpen=false;return true;}return true;}
   if(Key(KeyCode.M)&&!Held(KeyCode.LeftShift)&&!Held(KeyCode.RightShift)&&!overview&&!menu&&!inAges&&!Weaving&&!paused&&!InJournal&&!StoryRiftActive&&!sparring&&rpgModal==0&&!skillsOpen&&(!huraRift||!huraRift.Active)&&!(eleven!=null&&eleven.Final&&!living.freeWorld)){
    AtlasExplore(true);atlasOpen=true;openMap=false;stride=0;atlasCenter=Here;atlasZoom=OnTelluri?1.5f:8;return true;
   }
   return false;
  }
  void AtlasDot(Vector2 p,Func<Vector2,Vector2> loc,Color c,float size,string label=""){
   if(!AtlasDiscovered(p))return;var q=loc(p);Block(q.x-size/2,q.y-size/2,size,size,c,2);if(label!=""&&atlasZoom>=3)GUI.Label(new Rect(q.x+8,q.y-13,240,29),label,small);
  }
  void AtlasLine(Vector2 a,Vector2 b,Func<Vector2,Vector2> loc){
   float len=Vector2.Distance(a,b);int n=Mathf.Max(1,Mathf.CeilToInt(len/AtlasCell));for(int i=0;i<=n;i++){Vector2 p=Vector2.Lerp(a,b,i/(float)n);if(AtlasDiscovered(p)){Vector2 q=loc(p);Block(q.x-1,q.y-1,2,2,new Color(.89f,.76f,.48f,.9f));}}
  }
  bool AtlasHUD(){
   if(!atlasOpen)return false;AtlasEnsure();Texture2D tex=AtlasTexture();
   Block(0,0,1280,720,new Color(.015f,.027f,.032f,1));
   GUI.Label(new Rect(44,19,725,70),OnTelluri?"Теллури":"Этерия",title);
   GUI.Label(new Rect(46,78,900,44),"Карта мира  ·  открытые территории  ·  "+JourneyClock(),small);
   Rect viewport=new Rect(46,129,1188,494);
   float scale=Mathf.Min(viewport.width/(AtlasW*AtlasCell),viewport.height/(AtlasH*AtlasCell))*atlasZoom;
   Event ev=Event.current;
   if(viewport.Contains(ev.mousePosition)&&ev.type==EventType.ScrollWheel){float last=scale;float factor=Mathf.Pow(1.25f,-ev.delta.y);atlasZoom=Mathf.Clamp(atlasZoom*factor,1,OnTelluri?12:96);float now=Mathf.Min(viewport.width/(AtlasW*AtlasCell),viewport.height/(AtlasH*AtlasCell))*atlasZoom;Vector2 delta=ev.mousePosition-viewport.center;atlasCenter+=new Vector2(delta.x,-delta.y)*(1/last-1/now);ev.Use();scale=now;}
   if(viewport.Contains(ev.mousePosition)&&ev.type==EventType.MouseDrag&&(ev.button==0||ev.button==1)){atlasCenter-=new Vector2(ev.delta.x,-ev.delta.y)/scale;ev.Use();}
   if(Btn(905,21,110,"Весь мир")){atlasZoom=1;atlasCenter=new Vector2(AtlasMinX+AtlasW*AtlasCell*.5f,AtlasMinZ+AtlasH*AtlasCell*.5f);}
   if(Btn(1025,21,209,"К персонажу")){atlasZoom=OnTelluri?2:12;atlasCenter=Here;}
   atlasCenter.x=Mathf.Clamp(atlasCenter.x,AtlasMinX,AtlasMinX+AtlasW*AtlasCell);atlasCenter.y=Mathf.Clamp(atlasCenter.y,AtlasMinZ,AtlasMinZ+AtlasH*AtlasCell);
   GUI.BeginGroup(viewport);Block(0,0,viewport.width,viewport.height,new Color(.06f,.08f,.09f,1));
   Vector2 center=new Vector2(viewport.width/2,viewport.height/2);
   Func<Vector2,Vector2> loc=p=>center+new Vector2(p.x-atlasCenter.x,atlasCenter.y-p.y)*scale;
   Vector2 ul=loc(new Vector2(AtlasMinX,AtlasMinZ+AtlasH*AtlasCell));
   GUI.DrawTexture(new Rect(ul.x,ul.y,AtlasW*AtlasCell*scale,AtlasH*AtlasCell*scale),tex,ScaleMode.StretchToFill);
   if(!OnTelluri){
    for(int i=1;i<ElevenLand.NorthRoad.Length;i++){var a=ElevenLand.NorthRoad[i-1];var b=ElevenLand.NorthRoad[i];AtlasLine(new Vector2(a.x,a.z),new Vector2(b.x,b.z),loc);}
    if(Profile.Ready)for(int k=0;k<5240;k+=40)AtlasLine(new Vector2(Profile.Center(k),3000+k),new Vector2(Profile.Center(k+40),3040+k),loc);
    for(int k=0;k<760;k+=24)AtlasLine(new Vector2(0,k),new Vector2(0,k+24),loc);
   }
   if(!OnTelluri){
    var landmarks=new[]{new Vector2(0,10),new Vector2(0,345),new Vector2(0,614),new Vector2(0,666),new Vector2(0,2440),new Vector2(0,3005),new Vector2(0,8000),new Vector2(0,8240),new Vector2(0,10200),new Vector2(0,11500),new Vector2(100,11965),new Vector2(230,12098),new Vector2(350,12245),new Vector2(530,12388),new Vector2(685,12550)};
    var labels=new[]{"Мили’он","Миньхаус","Прогалина Грома","Мост судеб","Долина Этерии","Чёрный водопад","Кольцо связи","Сервисный тоннель","Пепельный перрон","Лагерь у ветряков","Зеркальные солончаки","Оранжерея","Цветущий каньон","Стеклянный город","Облачная гряда"};
    for(int k=0;k<landmarks.Length;k++)AtlasDot(landmarks[k],loc,new Color(.92f,.82f,.56f),9,labels[k]);
   }
   DistrictRoadsOnAtlas(loc);foreach(var s in livingSites)if(s.placed&&TeluriTerrain.Inside(s.at.x,s.at.y)==OnTelluri){
    AtlasLine(s.join,s.at,loc);AtlasLine(s.at,s.marker,loc);AtlasLine(s.at,s.marker2,loc);if(s.backRoute)AtlasLine(s.marker2,s.exit,loc);
    AtlasDot(s.at,loc,living.selected==s.id?new Color(1,.73f,.29f):new Color(.87f,.87f,.73f),7,living.visited[s.id]>0?s.name:"");
   }
   if(eleven!=null&&!eleven.Final&&!living.freeWorld)AtlasDot(openGoal,loc,new Color(1,.65f,.26f),12,"Цель");
   Vector2 me=loc(Here);Block(me.x-6,me.y-6,12,12,new Color(.22f,1,.88f),5);GUI.Label(new Rect(me.x+8,me.y-12,95,32),"Вы",small);GUI.EndGroup();
   GUI.Label(new Rect(46,630,940,48),"Колесо — масштаб · Перетаскивание — обзор · Серая область — не исследована",small);
   if(hike!=null&&Btn(780,639,228,"Схема участка")){atlasOpen=false;overview=true;}if(Btn(1025,639,209,"Закрыть M"))atlasOpen=false;
   return true;
  }
 }
}

