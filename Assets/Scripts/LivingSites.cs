using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Eteria {
 public partial class EteriaGame {
  sealed class LivingSite {
   public int id,style,work,side; public string name;
   public Vector2 anchor,at,marker,marker2,join,exit;public bool loop,backRoute;public readonly List<Transform> structures=new List<Transform>();public Transform root,flag,flag2,npc,escort,merchantNpc,craftNpc,innNpc;
   public Light lamp; public TextMesh questSign; public int districtBuildings; public bool districtDone; public bool profile,outer,placed,unavailable;public int roads,buildings,nextTrial;
  }
  readonly List<LivingSite> livingSites=new List<LivingSite>();
  float rpgStreamAt;Material rpgRoadMat,rpgWall,rpgTimber,rpgRoof,rpgStone,rpgMetal,rpgGlass;
  Stalker[] rpgFoes=Array.Empty<Stalker>(),rpgCombined=Array.Empty<Stalker>();
  int rpgFightSite=-1;
  static readonly string[] WorkNames={"Травник","Хранитель архивов","Механик","Проводник","Староста","Начальник дозора"};
  static readonly string[] QuestNames={"Лекарственные травы","Исчезнувшая запись","Сломанный механизм","Две отметки на карте","Заплутавший путник","Дозорная тревога"};
  static readonly string[] LocalHooks={
   "Пасечница потеряла запас лечебных трав после холодного тумана.",
   "Дозорный заметил мародёров у старого дерева, где собираются проводники.",
   "Рабочий ушёл за дровами и не смог найти дорогу обратно.",
   "Пчёлы перестали возвращаться к ульям после дождя. Нужны ароматные лекарственные растения.",
   "Каменная заслонка перекосилась и мешает открывать старый водосборник.",
   "Посланник из Миньхауса заблудился по пути к постоялому двору.",
   "Книги давно исчезли, но на медной табличке осталась магическая запись.",
   "У лесной заставы появились чужие следы, а часовые боятся идти вдвоём.",
   "Проводник хочет сравнить две отметки, чтобы безопасно вести людей через чащу.",
   "На древнем утёсе мерцает забытая надпись, не видимая обычным взглядом.",
   "Пасечник ждёт родственника, который забрёл слишком далеко в городские переулки.",
   "Садовник ищет траву для лекарственного настоя после простуды.",
   "В пшеничной слободе заболел ребёнок; целебные растения растут у дальней межи.",
   "Колесо перевозной установки заклинило, а возчик не может сдвинуть тяжёлую деталь.",
   "Садовница ждёт сборщика яблок, который сбился с тропы в холмах.",
   "Гончар отмечал два безопасных выхода к залежам глины, но потерял записи.",
   "Хозяин таверны просит привести запоздавшего гостя с дорожной развилки.",
   "Травник с высоких нив ищет молодые побеги, спасшие урожай прошлой весной.",
   "Старый источник тихо гудит. На камне остались следы древнего заклинания.",
   "У Чёрных ключей питьевую воду очищают местными травами; запас закончился.",
   "Проводники спорят, где безопаснее обойти скользкие камни. Нужны две отметки.",
   "В сланцевом хуторе нашли камень с записью исчезнувшего мастера.",
   "Караванщик отстал от спутников и ждёт помощи в соседней долине.",
   "Мастер горного убежища обнаружил сломанную тяжёлую защёлку.",
   "Чужаки присвоили ремонтную площадку на подходе к каменным воротам.",
   "У ворот остались две старые метки безопасной дороги между скалами.",
   "Архивисту нужны горные растения, которыми сушат и защищают бумагу.",
   "Рабочий горной артели не вернулся с дальнего измерения.",
   "В обломках инструмента сохранилась короткая магическая запись.",
   "Дальний дозор заметил двух мародёров рядом с запасами провизии.",
   "Подмастерье не справляется с тяжёлой деталью сломанного подъёмника.",
   "На забытой сигнальной собирают растения для отваров дежурных.",
   "Нужно сверить две метки, чтобы восстановить безопасную линию обхода.",
   "У Медного ручья найдено старое сообщение, которое может прочесть маг.",
   "Путник у ручья потерял ориентир после внезапного тумана.",
   "Торговцы нашли сломанный механизм весов, но он слишком тяжёлый.",
   "Наглые мародёры мешают менять товары на каменной стоянке.",
   "Мастерские связистов ищут две точки, где тропа не проседает.",
   "Смотрительница мастерской просит собрать лекарственные растения после ожогов.",
   "Высотный караван ждёт носильщика, пропавшего за развилкой.",
   "У старой заставы лежит осколок с еле заметным магическим следом.",
   "У релейной слободы разбойники пытаются занять сторожевой пост.",
   "Сломанное устройство связи нужно разобрать, не задев соседние провода.",
   "Релейная башня обесточена из-за заклиненной вспомогательной детали.",
   "Начальник ремесленной слободы просит убрать мародёров с площадки.",
   "Караванщики ждут проводника, который ушёл проверить обход насыпи.",
   "В станционной артели застрял тяжёлый скрепляющий блок.",
   "Кузнец прибрежной мастерской не может поднять старую деталь горна.",
   "На торговом мысу ищут лодочника, заблудившегося у тропы.",
   "Наблюдатель береговой башни нашёл остаток непонятной магической записи.",
   "Рыбакам нужны травы для настоя и сохранения свежего улова.",
   "У крепости появились мародёры, не дающие пройти смотрителям.",
   "Караван у соли просит сверить два указателя безопасного берега.",
   "Смотрители ветряков нашли заклинивший запасной редуктор.",
   "Путник у горного приюта не нашёл обратную дорогу после ветра.",
   "Соляная артель хочет отметить два сухих прохода между соляными пятнами.",
   "В Синей соли заболел сборщик, для него ищут горькие травы.",
   "В садовой слободе пытаются спасти редкие растения после непогоды.",
   "Архив семян хранит старую метку с магическим следом.",
   "У крайней заставы двое мародёров прячутся за остатками стены.",
   "В Медном дворе сломался старый блок крепления инструмента.",
   "Рыбаки ждут помощника, который ушёл осматривать берег.",
   "Стеклянные ремесленники просят освободить заклинившую оправу.",
   "У Святилища ветра обнаружен камень с забытым магическим следом.",
   "Монастырь хочет обозначить два безопасных подъёма для путников."
  };
  void RpgAdd(string name,float x,float z,int side,int style,int quest,bool profile=false,bool outer=false){
   livingSites.Add(new LivingSite{id=livingSites.Count,name=name,anchor=new Vector2(x,z),style=style,work=quest,side=side,profile=profile,outer=outer});
  }
  void RpgCatalog(){
   if(livingSites.Count>0)return;
   // The regions have distinct building forms and functions; all are on real traversable ground.
   RpgAdd("Лесная пасека",0,66,1,0,0);RpgAdd("Сторожевой бор",0,116,-1,1,5);RpgAdd("Усадьба на просеке",0,183,1,0,4);
   RpgAdd("Пчелиная долина",0,215,1,0,0);RpgAdd("Каменный родник",0,270,1,1,2);RpgAdd("Постоялый двор Миньхауса",-24,373,-1,1,4);
   RpgAdd("Старая читальня",25,412,1,2,1);RpgAdd("Лесная застава",0,524,1,0,5);RpgAdd("Тихий ручей",0,546,1,0,3);
   RpgAdd("Утёс над чащей",0,585,-1,2,1);RpgAdd("Медвежья пасека",26,445,1,0,4);RpgAdd("Сад у старого пути",-29,398,-1,0,0);
   RpgAdd("Пшеничная слобода",0,2420,-1,0,0);RpgAdd("Перевозная деревня",0,2456,1,0,2);RpgAdd("Яблоневый двор",0,2491,-1,0,4);
   RpgAdd("Гончарное поселение",0,2553,1,1,3);RpgAdd("Таверна у холмов",0,2628,-1,0,4);RpgAdd("Высокие нивы",0,2715,1,0,0);RpgAdd("Водяные ключи",0,2865,-1,2,1);
   string[] names={"Чёрные ключи","Сланцевый хутор","Горная стоянка","Каменные ворота","Горная артель","Дальний дозор","Забытая сигнальная","Медный ручей","Каменный рынок","Мастерские связистов","Высотный караван","Релейная слобода"};
   for(int i=0;i<livingValleys.Length;i++){
    float at=livingValleys[i]+(i==11?50:i==5?43:88);
    RpgAdd(names[i],0,at,1,1+i%3,i%6,true);
    RpgAdd("Спутник — "+names[i].ToLowerInvariant(),0,at-22,-1,1+(i+1)%3,(i+3)%6,true);
   }
   // Surface bank and transport areas: no village inside subterranean rooms or across rails.
   RpgAdd("Посёлок у релейной башни",0,8750,1,3,2);RpgAdd("Северная ремесленная слобода",22,9220,1,3,5);
   RpgAdd("Караванный двор на насыпи",22,9680,1,3,4);RpgAdd("Станционная артель",32,10100,1,3,2);
   RpgAdd("Прибрежная кузница",0,3500,-1,1,2,false,true);RpgAdd("Торговый мыс",0,4800,1,0,4,false,true);
   RpgAdd("Береговая наблюдательная",0,6100,-1,2,1,false,true);RpgAdd("Рыбацкие огни",0,7430,1,0,0,false,true);
   RpgAdd("Крепость выветренных плит",0,8760,-1,1,5,false,true);RpgAdd("Караван у соли",0,10040,1,3,3,false,true);
   RpgAdd("Смотрители ветряков",36,11625,1,3,2);RpgAdd("Горный приют",75,11765,-1,1,4);
   RpgAdd("Соляная артель",100,11942,1,3,3);RpgAdd("Посёлок Синяя соль",110,12015,1,1,0);
   RpgAdd("Садовая слобода",230,12061,-1,0,0);RpgAdd("Архив семян",230,12140,1,2,1);
   RpgAdd("Крайняя застава",350,12204,-1,1,5);RpgAdd("Медный двор",350,12290,1,3,2);
   RpgAdd("Рыбацкая пристань",530,12347,-1,0,4);RpgAdd("Стеклянные ремесленники",564,12336,1,3,2);
   RpgAdd("Святилище ветра",633,12476,-1,2,1);RpgAdd("Монастырь над облаками",685,12504,1,2,3); 
   RpgAdd("Пристань возвращения",0,19958,1,3,2);
   RpgAdd("Посёлок стального контура",-126,19942,-1,3,4);
   RpgAdd("Восстановительная станция",118,20015,1,3,3);
   RpgAdd("Сады под серебристым небом",-92,20128,-1,2,0);
   RpgAdd("Мастерские восточных руин",133,20137,1,3,1);
   RpgAdd("Дозор старого города",0,20240,-1,3,5);
  }
  void RpgMats(){
   if(rpgRoadMat)return;
   rpgRoadMat=new Material(Resources.Load<Shader>("LivingPath"));rpgRoadMat.name="Тропа — гравий и мягкая кромка";rpgRoadMat.mainTexture=Resources.Load<Texture2D>("brown_mud_leaves_01_diff");
   rpgWall=XIColor("Кремовая штукатурка",new Color(.76f,.67f,.50f));rpgTimber=XIColor("Тёмное дерево",new Color(.28f,.16f,.095f));
   rpgRoof=XIColor("Медная кровля",new Color(.38f,.18f,.115f));rpgStone=XIColor("Каменная кладка",new Color(.48f,.51f,.48f));
   rpgMetal=XIColor("Матовый металл",new Color(.26f,.32f,.35f));rpgTimber.mainTexture=Resources.Load<Texture2D>("weathered_brown_planks_diff");rpgStone.mainTexture=Resources.Load<Texture2D>("rocky_terrain_02_diff");rpgWall.mainTexture=Resources.Load<Texture2D>("cobblestone_floor_01_diff");rpgGlass=XIColor("Зеленоватое стекло",new Color(.40f,.68f,.53f),true);
  }
  bool RpgFarFromStory(){return hike!=null&&ahead<5240&&(ElevenLand.IsOuter(side,z)||(!float.IsNaN(LivingTerrain.Height(side,z))&&float.IsNaN(Profile.Height(side,ahead))));}
  Vector2 RpgAnchor(LivingSite s){if(s.profile)return new Vector2(Profile.Center(s.anchor.y-3000),s.anchor.y);if(s.outer)return new Vector2(ElevenLand.OuterCenter(s.anchor.y),s.anchor.y);return s.anchor;}
  bool RpgGround(Vector2 p,out float y){y=Relief.Height(p.x,p.y);if(float.IsNaN(y)||!world.Clear(p.x,p.y))return false;
   if(!Physics.Raycast(V(p.x,y+.65f,p.y),Vector3.down,out var hit,1.3f,1<<8,QueryTriggerInteraction.Ignore))return false;
   return hit.normal.y>.55f&&Mathf.Abs(hit.point.y-y)<.24f;
  }
  bool RpgPath(Vector2 a,Vector2 b,float margin=1.8f){
   var dir=b-a;float length=dir.magnitude;if(length<.1f)return false;var across=new Vector2(-dir.y,dir.x)/length;
   int n=Mathf.CeilToInt(length/.8f);float last=0;var orientation=Quaternion.LookRotation(V(dir.x,0,dir.y));
   for(int i=0;i<=n;i++){
    var p=Vector2.Lerp(a,b,i/(float)n);float h=0;
    for(int k=-2;k<=2;k++){if(!RpgGround(p+across*(k*margin/2),out var y))return false;if(k==0)h=y;}
    if(i>0&&Mathf.Abs(h-last)>.64f)return false;last=h;if(Physics.CheckBox(V(p.x,h+.82f,p.y),V(margin+.24f,.79f,.46f),orientation,1<<9,QueryTriggerInteraction.Ignore))return false;
   }return true;
  }
  bool RpgPlaza(Vector2 p,float radius=3.2f){float low=float.MaxValue,high=float.MinValue;
   for(int x=-2;x<=2;x++)for(int z=-2;z<=2;z++){var q=p+new Vector2(x,z)*(radius/2);if(!RpgGround(q,out var h))return false;low=Math.Min(low,h);high=Math.Max(high,h);}
   return high-low<1.45f;
  }
  void RpgDrawPath(Transform root,Vector2 a,Vector2 b,string label,float width=3.8f){
   var d=b-a;float length=d.magnitude;int n=Mathf.CeilToInt(length/.65f);var side=new Vector2(-d.y,d.x)/length;
   var vv=new Vector3[(n+1)*3];var uv=new Vector2[vv.Length];var idx=new int[n*12];int k=0;
   for(int i=0;i<=n;i++)for(int j=0;j<3;j++){
    var p=Vector2.Lerp(a,b,i/(float)n)+side*((j-1)*width*.5f);float y=Relief.Height(p.x,p.y);
    vv[i*3+j]=V(p.x,y+.045f,p.y);uv[i*3+j]=new Vector2(j*.5f,i*.3f);
    if(i<n&&j<2){int t=i*3+j;idx[k++]=t;idx[k++]=t+1;idx[k++]=t+3;idx[k++]=t+1;idx[k++]=t+4;idx[k++]=t+3;}
   }
   var go=new GameObject(label);go.transform.SetParent(root,false);var mesh=new Mesh{name=label,vertices=vv,uv=uv,triangles=idx};mesh.RecalculateNormals();
   // Double-sided material via reversed winding when the road direction points the other way.
   if(mesh.normals[0].y<0){for(int i=0;i<idx.Length;i+=3){int t=idx[i];idx[i]=idx[i+1];idx[i+1]=t;}mesh.triangles=idx;mesh.RecalculateNormals();}
   go.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=rpgRoadMat;renderer.shadowCastingMode=ShadowCastingMode.Off;
  }
  Transform RpgPart(Transform root,string name,PrimitiveType type,Vector3 pos,Vector3 scale,Material mat,bool solid=false){var o=XIObj(root,name,type,pos,scale,100,solid);o.GetComponent<MeshRenderer>().sharedMaterial=mat;return o;}
  bool RpgFootprint(Vector2 p,float w,float d,out float baseY){
   baseY=float.MinValue;float min=float.MaxValue;
   for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++){if(!RpgGround(p+new Vector2(i*w,j*d),out var h))return false;baseY=Math.Max(baseY,h);min=Math.Min(min,h);}
   return baseY-min<.72f;
  }
  readonly List<Vector2> livingStoryPoints=new List<Vector2>();
  static readonly Vector2[][] OverlandStableRoutes={
   new[]{new Vector2(0,8093),new Vector2(-3.6f,8084),new Vector2(-3.6f,8075),new Vector2(0,8063),new Vector2(0,7960),new Vector2(117,7960),new Vector2(117,8190),new Vector2(35,8236),new Vector2(0,8239)},
   new[]{new Vector2(0,8239),new Vector2(-12,8309),new Vector2(-12,8402),new Vector2(-5,8402)},
   new[]{new Vector2(0,8402),new Vector2(0,8780),new Vector2(0,9006),new Vector2(0,10066),new Vector2(1.15f,10080),new Vector2(1.15f,10199),new Vector2(1.15f,10164),new Vector2(0,10158),new Vector2(0,10078),new Vector2(0,8970),new Vector2(-54,8950),new Vector2(-54,10250),new Vector2(30,10275),new Vector2(30,11484),new Vector2(35,11500),new Vector2(6,11500),new Vector2(2,11500)}
  };
  bool RpgReserved(Vector2 p,float radius){if(p.y>=7925-radius&&p.y<=8435+radius&&Mathf.Abs(p.x)<=72+radius)return true;
   if(p.y>=7900&&p.y<=11555){foreach(var route in OverlandStableRoutes)for(int i=1;i<route.Length;i++)if(DistToSegment(p,route[i-1],route[i])<radius+3.2f)return true;}if(ElevenLand.IsOuter(p.x,p.y)&&Mathf.Abs(p.x-ElevenLand.OuterCenter(p.y))<5+radius)return true;
   if(p.y<800){
    if(Mathf.Abs(p.x)<6+radius)return true;
    if(p.y>345&&p.y<470){foreach(int sign in new[]{-1,1}){if(DistToSegment(p,new Vector2(sign*4.15f,349),new Vector2(sign*4.15f,364))<4+radius||DistToSegment(p,new Vector2(sign*4.15f,364),new Vector2(sign*32,364))<4+radius||DistToSegment(p,new Vector2(sign*32,364),new Vector2(sign*32,455))<4+radius||DistToSegment(p,new Vector2(sign*32,455),new Vector2(0,460))<4+radius)return true;}}
    foreach(float zz in ambush)if(Vector2.Distance(p,new Vector2(0,zz))<10+radius)return true;
   }else if(p.y>=2380&&p.y<3000){
    if(Mathf.Abs(p.x)<10+radius)return true;
    if(p.y>2530&&p.y<2592&&Mathf.Abs(p.x)<16+radius)return true;
   }else if(p.y>=3000&&p.y<8240&&!ElevenLand.IsOuter(p.x,p.y)){
    float at=p.y-3000,c=Profile.Center(at),spur=Profile.Spur(at);
    if(Mathf.Abs(p.x-c)<5+radius||Mathf.Abs(spur)>1&&Mathf.Abs(p.x-c-spur)<5+radius)return true;
   }else if(p.y>=8240&&p.y<11484&&!ElevenLand.IsOuter(p.x,p.y)){
    if(Mathf.Abs(p.x)<14+radius)return true;
   }else if(p.y>=11484){
    if(NorthRoadDistance(p.x,p.y)<5.2f+radius)return true;
    if(Vector2.Distance(p,new Vector2(44,11515))<15+radius||Vector2.Distance(p,new Vector2(100,12003))<12+radius||Vector2.Distance(p,new Vector2(350,12291))<12+radius)return true;
   }
   if(livingStoryPoints.Count==0){
    var data=JsonUtility.FromJson<ElevenBook>(Resources.Load<TextAsset>("chapter11").text);
    foreach(var b in data.steps)if(b.kind!="Read")livingStoryPoints.Add(new Vector2(ElevenLand.OriginX(b.zone)+b.x,ElevenLand.OriginZ(b.zone)+b.z));
   }
   foreach(var q in livingStoryPoints)if((p-q).sqrMagnitude<(radius+3.8f)*(radius+3.8f))return true;
   return false;
  }
  void RpgBuilding(LivingSite s,Vector2 pos,int variant){
   float width=variant%2==0?5.6f:6.2f,depth=s.style==3?6.4f:4.8f,height=s.style==2?4.15f:s.style==3?3.3f:2.65f;
   if(DistrictProtected(s,pos,Mathf.Sqrt(width*width+depth*depth)*.5f)||!RpgFootprint(pos,width/2+.25f,depth/2+.25f,out var y)||Physics.CheckBox(V(pos.x,y+height*.5f,pos.y),V(width*.5f+.05f,height*.5f,depth*.5f+.05f),Quaternion.identity,1<<9,QueryTriggerInteraction.Ignore))return;
   var root=Node("Открытый двор "+variant,s.root,V(pos.x,y,pos.y));
   var wall=s.style==0?rpgWall:s.style==1?rpgStone:s.style==2?rpgStone:rpgMetal;
   var roof=s.style==3?rpgMetal:s.style==2?rpgGlass:rpgRoof;
   // Open 3.8 m frontage; no door collider. Foundation meets measured ground, the porch is walkable.
   // Original terrain stays exposed; walls extend down to the measured lower corner.
   RpgPart(root,"Задняя стена",PrimitiveType.Cube,V(0,(height-.75f)*.5f,depth*.5f-.15f),V(width,height+.75f,.3f),wall,true);
   foreach(int side in new[]{-1,1}){
    RpgPart(root,"Боковая стена",PrimitiveType.Cube,V(side*(width*.5f-.15f),(height-.75f)*.5f,0),V(.3f,height+.75f,depth),wall,true);
    RpgPart(root,"Стойка навеса",PrimitiveType.Cube,V(side*(width*.5f-.16f),(height-.75f)*.5f,-depth*.5f),V(.23f,height+.75f,.23f),rpgTimber,true);
    var top=RpgPart(root,"Кровля",PrimitiveType.Cube,V(side*width*.26f,height+.52f,0),V(width*.59f,.18f,depth+.55f),roof);
    top.localRotation=Quaternion.Euler(0,0,side*-17);
   }
   foreach(int side in new[]{-1,1}){RpgPart(root,"Угол каркаса",PrimitiveType.Cube,V(side*(width*.5f-.12f),height*.5f,depth*.5f-.25f),V(.24f,height,.25f),rpgTimber);RpgPart(root,"Световое окно",PrimitiveType.Cube,V(side*(width*.5f+.008f),height*.62f,.30f),V(.045f,.74f,1.10f),rpgGlass);RpgPart(root,"Рама окна",PrimitiveType.Cube,V(side*(width*.5f+.035f),height*.62f,.3f),V(.07f,.045f,1.16f),rpgTimber);}RpgPart(root,"Верхняя балка",PrimitiveType.Cube,V(0,height-.11f,-depth*.5f),V(width,.25f,.24f),rpgTimber);RpgPart(root,"Рабочий стол",PrimitiveType.Cube,V(0,.72f,depth*.5f-1.0f),V(2.3f,.88f,.55f),rpgTimber,true);
   RpgPart(root,"Фонарь",PrimitiveType.Sphere,V(0,2.28f,-depth*.35f),V(.25f,.28f,.25f),rpgWall);
   s.structures.Add(root);s.buildings++;Physics.SyncTransforms();
  }
  void RpgStall(LivingSite s,Vector2 join,Vector2 exit){
   for(int i=0;i<24;i++){
    float a=i*2.39996f,r=5.5f+(i/6)*2;var p=s.at+new Vector2(Mathf.Sin(a)*r,Mathf.Cos(a)*r);
    if(DistrictProtected(s,p,2.2f)||DistToSegment(p,join,s.at)<4.4f||DistToSegment(p,s.at,s.marker)<4.4f||DistToSegment(p,s.at,s.marker2)<4.4f||DistToSegment(p,s.marker,s.marker2)<4.4f||DistToSegment(p,s.marker2,exit)<4.4f||!RpgFootprint(p,1.7f,1.35f,out float y))continue;
    var root=Node("Навес ремесленника",s.root,V(p.x,y,p.y));var material=s.style==3?rpgMetal:rpgTimber;
    foreach(int x in new[]{-1,1})foreach(int z in new[]{-1,1})RpgPart(root,"Опора",PrimitiveType.Cube,V(x*1.55f,1.05f,z*1.1f),V(.16f,2.6f,.16f),material,true);
    RpgPart(root,"Навес",PrimitiveType.Cube,V(0,2.52f,0),V(3.45f,.15f,2.65f),s.style==3?rpgMetal:rpgRoof);
    RpgPart(root,"Прилавок",PrimitiveType.Cube,V(0,.62f,.66f),V(2.7f,.85f,.52f),rpgTimber,true);
    s.structures.Add(root);s.buildings++;Physics.SyncTransforms();return;
   }
  }
  void RpgAnimateNpc(Transform actor){
   if(!actor||!actor.gameObject.activeInHierarchy)return;
   var delta=World.Ground(side,z)-actor.position;
   if(delta.sqrMagnitude<64){var flat=Vector3.ProjectOnPlane(delta,Vector3.up);if(flat.sqrMagnitude>.01f)actor.rotation=Quaternion.RotateTowards(actor.rotation,Quaternion.LookRotation(flat),Time.deltaTime*90);}
   var head=actor.Find("head");if(head)head.localRotation=Quaternion.Euler(0,Mathf.Sin(Time.time*.8f+actor.position.x)*6,Mathf.Sin(Time.time*.54f)*1.5f);
  }
  Transform RpgLocalNpc(LivingSite s,Vector2 offset,string title){var point=s.at+offset; if(!world.Clear(point.x,point.y))point=FindClear(point.x,point.y);if(!world.Clear(point.x,point.y))return null;var npc=new Traveller(world,title=="Торговец"?"Марта":title=="Кузнец"?"Остап":title=="Наставник"?"Смотритель":"Незнакомец");npc.root.name=title;npc.root.SetParent(s.root,false);npc.root.position=World.Ground(point.x,point.y);npc.root.rotation=Quaternion.Euler(0,180,0);return npc.root;}
  Transform RpgMarker(LivingSite s,Vector2 p,string label,int style){
   var t=Node(label,s.root,World.Ground(p.x,p.y));
   RpgPart(t,"Каменная отметка",PrimitiveType.Cylinder,V(0,.13f,0),V(.7f,.25f,.7f),rpgStone);
   RpgPart(t,"Стойка отметки",PrimitiveType.Cylinder,V(0,.53f,0),V(.19f,.64f,.19f),rpgStone);RpgPart(t,"Сигнал",PrimitiveType.Sphere,V(0,.98f,0),V(.3f,.31f,.3f),rpgRoof);
   return t;
  }
  bool RpgPlace(LivingSite s,int budget=162){
   if(s.placed||s.unavailable)return s.placed;
   Vector2 anchor=RpgAnchor(s),point=anchor,join=anchor,marker=anchor,marker2=anchor;
   bool found=false;
   int stop=Math.Min(162,s.nextTrial+budget);for(int trial=s.nextTrial;trial<stop&&!found;trial++){s.nextTrial=trial+1;
    int band=trial/27,turnIndex=trial%27;float offset=(band==0?0:((band+1)/2)*7*(band%2==0?1:-1));
    var a=anchor+new Vector2(0,offset);float ang=(turnIndex%9-4)*.18f;
    var dir=new Vector2(s.side*Mathf.Cos(ang),Mathf.Sin(ang));float dist=turnIndex<9?13:turnIndex<18?21:31;
    var p=a+dir*dist;
    if(!RpgPlaza(p)||!RpgPath(a,p))continue;
    var tangent=new Vector2(-dir.y,dir.x);
    bool m=false;
    for(int k=0;k<8;k++){
     var q=p+dir*(5+k%2*3)+tangent*((k/2-1.5f)*3);
     if(RpgPlaza(q,1.1f)&&RpgPath(p,q)){marker=q;m=true;break;}
    }
    if(!m)continue;
    marker2=p+tangent*6;
    if(!RpgPlaza(marker2,1.1f)||!RpgPath(p,marker2))marker2=p-tangent*6;
    if(!RpgPlaza(marker2,1.1f)||!RpgPath(p,marker2))continue;
    point=p;join=a;found=true;
   }
   if(!found){if(s.nextTrial<162)return false;s.unavailable=true;Debug.Log("LIVING SITE BLOCKED id="+s.id+" "+s.name+" anchor="+anchor);return false;}
   RpgMats();s.at=point;s.marker=marker;s.marker2=marker2;s.join=join;s.root=Node("Living "+s.name,world.map,Vector3.zero);
   RpgDrawPath(s.root,join,point,"Главная ветка");RpgDrawPath(s.root,point,marker,"Тропа к месту исследования");RpgDrawPath(s.root,point,marker2,"Вторая тропа");s.roads=3;
   if(RpgPath(marker,marker2)){s.loop=true;RpgDrawPath(s.root,marker,marker2,"Обходная тропа");s.roads++;}
   // A second junction makes an actual alternative route, not a dead-end spur.
   var exit=join+new Vector2(0,14);s.exit=exit;if(RpgPath(marker2,exit)){s.backRoute=true;RpgDrawPath(s.root,marker2,exit,"Возвратная дорога");s.roads++;}
   for(int k=0;k<30&&s.buildings<4;k++){float a=k*2.39996f;float radius=7.6f+(k/7)*3.0f;var q=point+new Vector2(Mathf.Sin(a)*radius,Mathf.Cos(a)*radius);
    // No wall within the complete 3.8-metre reserved strips.
    if(DistToSegment(q,join,point)<6.5f||DistToSegment(q,point,marker)<6.5f||DistToSegment(q,point,marker2)<6.5f||DistToSegment(q,marker,marker2)<6.5f||DistToSegment(q,marker2,exit)<6.5f)continue;
    RpgBuilding(s,q,k);
   }
   if(s.buildings==0)RpgStall(s,join,exit);
   var npc=new Traveller(world,new[]{"Марта","Смотритель","Остап","Незнакомец","Марта","Страж"}[s.work]);npc.root.name=WorkNames[s.work];npc.root.SetParent(s.root,false);
   var off=point+new Vector2(.9f,0);if(!world.Clear(off.x,off.y))off=point;
   npc.root.position=World.Ground(off.x,off.y);npc.root.rotation=Quaternion.Euler(0,180,0);s.npc=npc.root;CreateQuestSign(s);s.merchantNpc=RpgLocalNpc(s,new Vector2(-2.15f,1.1f),"Торговец");s.craftNpc=RpgLocalNpc(s,new Vector2(2.15f,1.1f),s.style==2?"Наставник":"Кузнец");if(s.buildings>0&&(s.style==0||s.work==4))s.innNpc=RpgLocalNpc(s,new Vector2(0,-2.15f),"Хозяин таверны");
   var sign=Node("Вывеска "+s.name,s.root,World.Ground(point.x,point.y)+V(0,2.65f,0));
   var tm=sign.gameObject.AddComponent<TextMesh>();tm.text=s.name+"\n"+WorkNames[s.work];tm.fontSize=36;tm.characterSize=.073f;tm.anchor=TextAnchor.MiddleCenter;tm.alignment=TextAlignment.Center;tm.color=new Color(.98f,.91f,.65f);
   var lp=point+new Vector2(-2.6f,0);if(RpgGround(lp,out float ground)){var lampRoot=Node("Уличный фонарь "+s.name,s.root,V(lp.x,ground,lp.y));RpgPart(lampRoot,"Стойка фонаря",PrimitiveType.Cylinder,V(0,1.1f,0),V(.09f,2.2f,.09f),rpgMetal);RpgPart(lampRoot,"Плафон",PrimitiveType.Sphere,V(0,2.22f,0),V(.28f,.4f,.28f),rpgWall);s.lamp=Node("Тёплый свет",lampRoot,V(0,2.30f,0)).gameObject.AddComponent<Light>();s.lamp.type=LightType.Point;s.lamp.range=10;s.lamp.color=new Color(1,.67f,.33f);s.lamp.shadows=LightShadows.None;s.lamp.enabled=false;}s.flag=RpgMarker(s,marker,"Место задания",s.style);s.flag2=RpgMarker(s,marker2,"Вторая отметка",s.style);
   if(s.style==2){RpgPart(s.flag,"Резонатор",PrimitiveType.Sphere,V(0,1.25f,0),V(.65f,.65f,.65f),rpgGlass);}
   if(s.style==3){RpgPart(s.flag,"Старая установка",PrimitiveType.Cylinder,V(0,.49f,0),V(1,.92f,1),rpgMetal);}
   if(s.style==0){for(int j=0;j<4;j++)RpgPart(s.flag,"Целебные растения",PrimitiveType.Sphere,V(.45f*Mathf.Sin(j*1.57f),.17f,.45f*Mathf.Cos(j*1.57f)),V(.23f,.34f,.23f),rpgWall);}
   s.placed=true;Physics.SyncTransforms();if(!RpgSitePathsClear(s)){foreach(var structure in s.structures)structure.gameObject.SetActive(false);Physics.SyncTransforms();foreach(var structure in s.structures){structure.gameObject.SetActive(true);Physics.SyncTransforms();if(!RpgSitePathsClear(s)){structure.gameObject.SetActive(false);s.buildings--;Physics.SyncTransforms();}}}Debug.Log("LIVING SITE READY id="+s.id+" buildings="+s.buildings+" roads="+s.roads+" at="+s.at+" "+s.name);return true;
  }
  bool RpgSitePathsClear(LivingSite s){
   return RpgPath(s.join,s.at)&&RpgPath(s.at,s.marker)&&RpgPath(s.at,s.marker2)&&(!s.loop||RpgPath(s.marker,s.marker2))&&(!s.backRoute||RpgPath(s.marker2,s.exit));
  }
  static float DistToSegment(Vector2 p,Vector2 a,Vector2 b){var d=b-a;return Vector2.Distance(p,a+d*Mathf.Clamp01(Vector2.Dot(p-a,d)/Mathf.Max(.0001f,d.sqrMagnitude)));}
  void RpgStream(){
   if(menu||inAges||!StoryWalk)return;RpgCatalog();
   if(Time.unscaledTime>=rpgStreamAt){rpgStreamAt=Time.unscaledTime+.20f;LivingSite pending=null;float nearestDistance=260;
    foreach(var s in livingSites){
     if((s.profile||s.outer||s.anchor.y>=2592)&&!ElevenLand.WorldReady)continue;
     var anchor=RpgAnchor(s);float dist=Vector2.Distance(Here,anchor);
     bool visible=dist<260;
     if(visible&&!s.placed&&!s.unavailable&&dist<nearestDistance){nearestDistance=dist;pending=s;}
     if(s.root&&s.root.gameObject.activeSelf!=visible)s.root.gameObject.SetActive(visible);
    }
    if(pending!=null)RpgPlace(pending,14);
   }
   foreach(var s in livingSites)if(s.placed&&s.root.gameObject.activeSelf){
    if(s.lamp){float nightFactor=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.16f,.36f,Mathf.Sin((living.Hour-6)*15*Mathf.Deg2Rad)));s.lamp.intensity=nightFactor*2.5f;s.lamp.enabled=nightFactor>.08f&&Vector2.Distance(Here,s.at)<50;}RpgAnimateNpc(s.npc);UpdateQuestSign(s);RpgAnimateNpc(s.merchantNpc);RpgAnimateNpc(s.craftNpc);RpgAnimateNpc(s.innNpc);if(Vector2.Distance(Here,s.at)<6)living.Visit(s.id);
    if(s.work==4&&living.progress[s.id]==2)RpgEscort(s);
    if(s.work==5&&living.progress[s.id]==1&&Vector2.Distance(Here,s.marker)<18&&rpgFightSite!=s.id)RpgSpawnFoes(s);
   }
  }
  void RpgEscort(LivingSite s){
   if(!s.escort){var npc=new Traveller(world,"Незнакомец");s.escort=npc.root;s.escort.SetParent(s.root,false);var saved=new Vector2(living.escortX[s.id],living.escortZ[s.id]);if(saved==Vector2.zero||!world.Clear(saved.x,saved.y))saved=s.marker;s.escort.position=World.Ground(saved.x,saved.y);}
   var p=new Vector2(s.escort.position.x,s.escort.position.z);var d=Here-p;
   if(d.magnitude>1.7f&&d.magnitude<16){var q=p+d.normalized*Mathf.Min(d.magnitude-1.7f,Time.deltaTime*3.5f);if(world.Clear(q.x,q.y)){s.escort.position=World.Ground(q.x,q.y);living.escortX[s.id]=q.x;living.escortZ[s.id]=q.y;s.escort.rotation=Quaternion.LookRotation(V(d.x,0,d.y));}}
  }
  LivingSite RpgNearSite(){LivingSite best=null;float distance=5.1f;foreach(var s in livingSites)if(s.placed&&s.root.gameObject.activeSelf){float d=Vector2.Distance(Here,s.at);foreach(var a in new[]{s.npc,s.merchantNpc,s.craftNpc,s.innNpc})if(a)d=Mathf.Min(d,Vector2.Distance(Here,new Vector2(a.position.x,a.position.z)));if(d<distance){best=s;distance=d;}}return best;}
  void RpgSiteHint(){if(living.selected>=0&&living.selected<livingSites.Count){var chosen=livingSites[living.selected];if(chosen.placed){var goal=living.progress[chosen.id]==2?chosen.at:chosen.work==3&&(living.gathered[chosen.id]&1)!=0?chosen.marker2:chosen.marker;var delta=goal-Here;float bearing=Mathf.DeltaAngle(turn,Mathf.Atan2(delta.x,delta.y)*Mathf.Rad2Deg);string arrow=Mathf.Abs(bearing)<45?"↑":bearing>45&&bearing<135?"→":bearing< -45&&bearing> -135?"←":"↓";GUI.Label(new Rect(704,590,560,36),"Побочное: "+QuestNames[chosen.work]+" "+arrow+" "+Mathf.CeilToInt(delta.magnitude)+" м",small);}}var s=RpgNearSite();if(s!=null){Panel(736,505,513,50);GUI.Label(new Rect(749,511,490,40),"E / U  поговорить  ·  "+s.name,small);}if(s!=null)GUI.Label(new Rect(720,628,540,35),"U  "+s.name+" · "+WorkNames[s.work],small);else foreach(var a in livingSites)if(a.placed&&a.root.gameObject.activeSelf&&living.progress[a.id]==1&&Vector2.Distance(Here,a.marker)<4.2f){GUI.Label(new Rect(720,628,540,35),"U  Исследовать: "+QuestNames[a.work],small);break;}}
  bool RpgInteract(){
   foreach(var s in livingSites)if(s.placed&&s.root.gameObject.activeSelf&&living.progress[s.id]==1){
    bool near=Vector2.Distance(Here,s.marker)<4.2f,near2=Vector2.Distance(Here,s.marker2)<4.2f;
    if(!near&&!near2)continue;
    if(s.work==5){Hint("Защитите дозорную площадку от двух мародёров.");return true;}
    if(s.work==3){int mask=living.gathered[s.id];if(near&&(!near2||Vector2.Distance(Here,s.marker)<=Vector2.Distance(Here,s.marker2)))mask|=1;else if(near2)mask|=2;living.gathered[s.id]=mask;if(mask!=3){Hint("Осталась вторая отметка.");RpgSave();return true;}}
    else if(!near)continue;
    if(s.work==1){if(leader!=2){Hint("Адриан прочитает магические следы. Tab — смена героя.");return true;}if(!Spend(Skill.Orb))return true;}
    if(s.work==2){if(leader!=1){Hint("Хура использует уменьшитель. Tab — смена героя.");return true;}if(!UseDevice(18))return true;}
    if(s.work==0)living.herbs++;if(s.work==1)living.artifacts++;
    if(s.work==2)living.ore+=2;
    living.progress[s.id]=2;Hint(s.work==4?"Путник пойдёт за вами. Вернитесь в поселение.":"Цель выполнена. Вернитесь к жителю.");RpgSave();return true;
   }
   var nearSite=RpgNearSite();if(nearSite==null)return false;rpgSite=nearSite.id;rpgModal=2;rpgTab=0;rpgNotice="";float nearDistance=Vector2.Distance(Here,new Vector2(nearSite.npc.position.x,nearSite.npc.position.z));int tab=0;foreach(var actor in new[]{nearSite.merchantNpc,nearSite.craftNpc,nearSite.innNpc}){tab++;if(!actor)continue;float d=Vector2.Distance(Here,new Vector2(actor.position.x,actor.position.z));if(d<nearDistance){nearDistance=d;rpgTab=tab;}}living.Visit(rpgSite);return true;
  }
  string RpgSiteTitle()=>rpgSite>=0&&rpgSite<livingSites.Count?livingSites[rpgSite].name:"Поселение";
  void RpgQuestButton(LivingSite s){
   int stage=living.progress[s.id];
   if(stage==0){living.progress[s.id]=1;living.selected=s.id;rpgNotice="Следуйте боковой тропе к отметке. Основной сюжет не заблокирован.";RpgSave();}
   else if(stage==2){if(s.work==4&&(!s.escort||Vector2.Distance(new Vector2(s.escort.position.x,s.escort.position.z),s.at)>7))rpgNotice="Дождитесь путника.";
    else{living.progress[s.id]=3;living.Earn(14000+s.work*2500,75);if(s.escort)Destroy(s.escort.gameObject);living.ore++;if(living.selected==s.id)living.selected=-1;rpgNotice="Получено вознаграждение, опыт и руда.";RpgSave();}}
  }
  void RpgMapDots(Func<Vector2,Vector2> loc,float minX,float maxX,float minZ,float maxZ){
   foreach(var s in livingSites){
    if(!s.placed||s.at.x<minX||s.at.x>maxX||s.at.y<minZ||s.at.y>maxZ)continue;
    Vector2 q=loc(s.at);bool selected=living.selected==s.id;Color c=selected?new Color(1,.82f,.25f):living.visited[s.id]>0?new Color(.35f,.85f,.56f):new Color(.65f,.73f,.66f);
    Block(q.x-3,q.y-3,6,6,c,3);
    if(selected||Vector2.Distance(Here,s.at)<65)GUI.Label(new Rect(q.x+6,q.y-16,220,30),s.name,small);
   }
  }
  void RpgSiteUI(){
   if(rpgSite<0||rpgSite>=livingSites.Count)return;var s=livingSites[rpgSite];
   GUI.Label(new Rect(200,159,860,40),WorkNames[s.work]+" · "+living.money.ToString("N0")+" енг · "+JourneyClock(),small);
   if(Btn(200,202,200,"Задание"))rpgTab=0;if(Btn(415,202,200,"Торговля"))rpgTab=1;if(Btn(630,202,200,s.style==2?"Наставник":"Кузница"))rpgTab=2;if(s.innNpc&&Btn(845,202,225,"Гостиница"))rpgTab=3;
   if(rpgTab==0){
    int stage=living.progress[s.id];string[] descriptions={"Знахарю нужны травы с поляны. Найдите растения и принесите их.","В старой башне остался след записи. Адриан сможет прочесть его.","В мастерской сломался механизм. Хура уменьшит тяжёлую деталь.","Осмотрите обе отметки на соседних тропах и вернитесь.","За поселением заблудился путник. Найдите и проводите его до двора.","Возле дозорного поста заметили мародёров. Обезвредьте обоих."};
    GUI.Label(new Rect(200,265,860,105),QuestNames[s.work]+"\n"+RegionalHook(s.id)+"\n"+descriptions[s.work],copy);
    if(stage==0&&Btn(200,381,550,"E · Принять необязательное задание"))RpgQuestButton(s);
    if(stage==1)GUI.Label(new Rect(200,391,860,55),"Место задания: "+Mathf.RoundToInt(Vector2.Distance(Here,s.marker))+" м от вас. Подойдите и нажмите U.",small);
    if(stage==2&&Btn(200,381,550,"E · Завершить задание"))RpgQuestButton(s);
    if(stage==3)GUI.Label(new Rect(200,391,860,45),"Задание выполнено. Спасибо за помощь!",copy);
   }else if(rpgTab==1){if(living.Hour>=22||living.Hour<6){GUI.Label(new Rect(205,285,850,140),"Торговец отдыхает с 22:00 до 06:00. Путешествовать ночью можно; таверна и лагеря открыты.",copy);return;}
    int[] prices={3500,9500,7000,4500,45000};string[] items={"Провизия","Лечебное зелье","Руда","Травы","Редкий осколок"};int[] counts={living.food,living.potions,living.ore,living.herbs,living.artifacts};
    for(int i=0;i<5;i++){int index=i;int price=prices[i]+((s.style+i)%3)*500;if((s.style==0&&(i==0||i==3))||(s.style==3&&i==2)||(s.style==2&&i==1))price=price*80/100;float y=260+i*55;GUI.Label(new Rect(200,y,360,48),items[i]+" ×"+counts[i]+" · "+price+" енг",copy);if(Btn(570,y,220,"Купить")){rpgNotice=living.Buy(index,price)?"Куплено.":"Не хватает денег.";RpgSave();}if(Btn(815,y,240,"Продать "+(price*55/100))){rpgNotice=living.Sell(index,price*55/100)?"Продано.":"Нет предмета.";RpgSave();}}
   }else if(rpgTab==2){
    if(s.style==2){GUI.Label(new Rect(200,275,855,100),"Магическая школа: уроки Адриана, работа с рунами. Уроки ускоряют восстановление маны.\nОпыт "+living.xp+" · уровень "+Rank+" / 6",copy);if(Btn(200,392,850,"Обучение · "+(14000+living.lessons*6000)+" енг + трава")){rpgNotice=living.Study()?"Урок освоен, опыт получен.":"Нужны деньги и трава; максимум шесть уроков.";RpgSave();}}
    else{
     GUI.Label(new Rect(200,260,855,55),"Меч +"+living.sword+" · Броня +"+living.armor+" · Охлаждение Хуры +"+living.cooling+" · Руда "+living.ore,small);
     if(Btn(200,317,430,"Ковка меча · "+(18000+living.sword*12000)+" + руда")){rpgNotice=living.Forge(true)?"Меч улучшен.":"Не хватает ресурсов или достигнут максимум.";RpgSave();}
     if(Btn(645,317,430,"Ковка брони · "+(18000+living.armor*12000)+" + руда")){rpgNotice=living.Forge(false)?"Броня улучшена.":"Не хватает ресурсов или достигнут максимум.";RpgSave();}
     if(Btn(200,373,430,"Купить улучшение меча")){rpgNotice=living.BuyGear(true)?"Меч улучшен.":"Не хватает денег или достигнут максимум.";RpgSave();}
     if(Btn(645,373,430,"Купить улучшение брони")){rpgNotice=living.BuyGear(false)?"Броня улучшена.":"Не хватает денег или достигнут максимум.";RpgSave();}
     if(Btn(200,429,430,"Продать улучшение меча")){rpgNotice=living.SellGear(true)?"Улучшение продано. Основной меч сохранён.":"Нет улучшения.";RpgSave();}
     if(Btn(645,429,430,"Продать улучшение брони")){rpgNotice=living.SellGear(false)?"Улучшение продано.":"Нет улучшения.";RpgSave();}
     if(Btn(200,485,875,"Охладитель прибора Хуры · "+(12000+living.cooling*8000)+" енг + "+(2+living.cooling)+" руды")){rpgNotice=living.TuneDevice()?"Охлаждение ускорено. Перегрев остаётся.":"Не хватает материалов или достигнут максимум.";RpgSave();}
    }
   }else{
    GUI.Label(new Rect(200,275,865,75),"Отдых в комнате добровольный. Припасы не расходуются, цена зависит от времени.",copy);if(Btn(200,369,850,"1 час — 5500 енг"))RpgRest(1,false,true);if(Btn(200,426,850,"4 часа — 7000 енг"))RpgRest(4,false,true);if(Btn(200,483,850,"8 часов — 9000 енг"))RpgRest(8,false,true);
   }
  }
  bool RpgSideFoe(Stalker a)=>a!=null&&a.id>=1000;bool RpgSideCombat=>rpgFoes.Any(a=>a!=null&&a.brain.Alive&&a.root&&a.root.gameObject.activeInHierarchy);
  Stalker[] RpgFightPool(){if(eleven!=null&&eleven.Combat)return xiCombatTargets;if(RpgSideCombat)return rpgCombined;return eleven!=null?xiCombatTargets:packRoad;}
  void RpgClearFoes(){foreach(var a in rpgFoes)if(a!=null&&a.root)Destroy(a.root.gameObject);rpgFoes=Array.Empty<Stalker>();rpgCombined=Array.Empty<Stalker>();rpgFightSite=-1;}
  void RpgSpawnFoes(LivingSite s){
   if(rpgFightSite>=0)RpgClearFoes();rpgFightSite=s.id;var a=new List<Stalker>();
   for(int i=0;i<2;i++){if((living.gathered[s.id]&(1<<i))!=0)continue;Vector2 p=s.marker+new Vector2(i==0?-1.8f:1.8f,0);if(!world.Clear(p.x,p.y))p=FindClear(p.x,p.y);if(!world.Clear(p.x,p.y))continue;
    var h=new Traveller(world,"Страж");h.root.SetParent(s.root,false);h.root.position=World.Ground(p.x,p.y);a.Add(new Stalker{id=1000+s.id*2+i,brain=new Hunt("XI_Raider"),root=h.root,xiHuman=h,nest=p,at=p});
   }
   rpgFoes=a.ToArray();rpgCombined=eleven==null?packRoad.Concat(rpgFoes).ToArray():rpgFoes;
  }
  void RpgFightTick(float dt){
   if(rpgFightSite<0||!StoryWalk||eleven!=null&&eleven.Combat||knocked)return;
   if(eleven==null&&rpgCombined.Length>=packRoad.Length)Array.Copy(packRoad,rpgCombined,packRoad.Length);var s=livingSites[rpgFightSite];if(!s.root.gameObject.activeSelf||Vector2.Distance(Here,s.marker)>45){RpgClearFoes();return;}
   foreach(var a in rpgFoes)if(a!=null&&a.brain.Alive){float d=Vector2.Distance(a.at,Here);TrackHunter(a,dt,d);if((threat==null||d<Vector2.Distance(threat.at,Here))&&Sight(a))threat=a;}
  }
  bool RpgFinishFoe(Stalker a){
   if(!RpgSideFoe(a))return false;int id=(a.id-1000)/2,bit=(a.id-1000)%2;living.gathered[id]|=1<<bit;
   living.Earn(2500,20);if(a.root)a.root.gameObject.SetActive(false);
   if(living.gathered[id]==3){living.progress[id]=2;Hint("Дозорная площадка защищена. Вернитесь к жителю.");}
   RpgSave();return true;
  }
 }
}