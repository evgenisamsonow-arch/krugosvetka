using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Eteria {
 public partial class EteriaGame {
  readonly Transform[] xiZones=new Transform[7];
  readonly Dictionary<string,Transform> xiProps=new Dictionary<string,Transform>();
  readonly List<Traveller> xiRefugees=new List<Traveller>();
  Material xiGlass,xiWater,xiSalt,xiGreen,xiBlue,xiRed,xiGlow,xiCloud,xiStructure,xiSoil;
  Vector3 XPos(int region,float x,float d,float lift=0){
   float y=ElevenLand.Ground(region,x,d,true,true);if(float.IsNaN(y))y=.12f;
   return V(ElevenLand.OriginX(region)+x,y+lift,ElevenLand.OriginZ(region)+d);
  }
  Material XIColor(string label,Color color,bool transparent=false){
   var shader=transparent?Resources.Load<Shader>("ElevenGlass"):Shader.Find("Standard");if(!shader)shader=world.Paint(100).shader;var m=new Material(shader);m.name=label;m.color=color;m.SetFloat("_Glossiness",transparent?.84f:.35f);
   if(transparent){m.SetFloat("_Mode",3);m.SetInt("_SrcBlend",(int)BlendMode.SrcAlpha);m.SetInt("_DstBlend",(int)BlendMode.OneMinusSrcAlpha);m.SetInt("_ZWrite",0);m.EnableKeyword("_ALPHABLEND_ON");m.renderQueue=3000;}
   return m;
  }
  Transform XIObj(Transform root,string name,PrimitiveType shape,Vector3 local,Vector3 size,int mat,bool solid=false){
   var go=GameObject.CreatePrimitive(shape);go.name=name;var o=go.transform;o.SetParent(root,false);o.localPosition=local;o.localScale=size;
   go.GetComponent<MeshRenderer>().sharedMaterial=world.Paint(mat);
   var collider=go.GetComponent<Collider>();
   if(solid){go.layer=9;if(!collider)collider=go.AddComponent<BoxCollider>();collider.enabled=true;}
   else if(collider){collider.enabled=false;Destroy(collider);}
   return o;
  }
  Transform XIBOX(Transform root,string name,float x,float y,float d,float w,float h,float l,int mat,bool solid=false)=>XIObj(root,name,PrimitiveType.Cube,V(x,y,d),V(w,h,l),mat,solid);
  Transform XIPlain(Transform root,string name,PrimitiveType shape,Vector3 p,Vector3 s,Material m){
   var o=XIObj(root,name,shape,p,s,100);o.GetComponent<Renderer>().sharedMaterial=m;return o;
  }
  Transform XIProp(Transform root,string key,float x,float y,float d,float scale=1,float yaw=0,int mat=151){
   var o=Scenery(key,root,V(x,y,d),yaw,Vector3.one*scale,mat);int region=Array.IndexOf(xiZones,root);
   if(region>=0&&region<=5&&!(region==4&&key.StartsWith("Rock")&&y<0)){
    float ground=ElevenLand.Height(o.position.x,o.position.z);
    float local=ElevenLand.SiteLocal(region,x,d);
    if(!float.IsNaN(ground)){
     float lift=region==0?Mathf.Max(0,y):region==5?Mathf.Max(0,y-local):Mathf.Max(0,y-local);
     if(key.StartsWith("Peak"))lift=0;
     var bounds=o.GetComponent<MeshRenderer>().bounds;
     o.position+=Vector3.up*(ground+lift-bounds.min.y-.025f);
    }
   }
   return o;
  }
  void XIRod(Transform root,Vector3 a,Vector3 b,float r,int material)=>Thread(root,a,b,r,material);
  void XICross(Transform root,Vector3 at,float size,int mat=145){
   XIRod(root,at+V(0,-size*.6f,0),at+V(0,size*.45f,0),size*.045f,mat);
   XIRod(root,at+V(0,size*.45f,0),at+V(-size*.25f,size*.17f,0),size*.045f,mat);
   XIRod(root,at+V(0,size*.45f,0),at+V(size*.25f,size*.17f,0),size*.045f,mat);
   XIRod(root,at+V(-size*.44f,0,0),at+V(size*.44f,0,0),size*.045f,mat);
  }
  Transform XICoil(Transform root,string label,float x,float y,float d){
   var o=Node(label,root,V(x,y,d));
   XIObj(o,"медная катушка",PrimitiveType.Cylinder,V(0,.48f,0),V(.83f,.51f,.83f),108);
   for(int j=0;j<9;j++)XIObj(o,"обмотка",PrimitiveType.Cylinder,V(0,.15f+j*.081f,0),V(.95f,.042f,.95f),106);
   for(int j=-1;j<=1;j+=2)XIObj(o,"фланец",PrimitiveType.Cylinder,V(0,.48f+j*.51f,0),V(1.16f,.06f,1.16f),101);
   xiProps[label]=o;return o;
  }
  Traveller XIResident(Transform root,string model,string label,Vector3 p,float scale=1){
   var t=new Traveller(world,model);t.root.name=label;t.root.SetParent(root,false);t.root.localPosition=p;t.root.localScale=Vector3.one*scale;return t;
  }
  void XILamp(Transform parent,Vector3 local,Color tint,float range){
   var g=Node("свет узла",parent,local);var l=g.gameObject.AddComponent<Light>();l.color=tint;l.range=range;l.intensity=1.24f;l.shadows=LightShadows.None;
  }
  float XISlope(float d)=>ElevenLand.Ground(5,0,d,true,true);
  void XILandscape(Transform root,int region,Color tint){
   // The actual walkable height function and the visible ground use the same sampled grid.
   var vv=new List<Vector3>();var uv=new List<Vector2>();var cc=new List<Color>();var faces=new List<int>();
   for(int x=-34;x<34;x++)for(int d=-38;d<45;d++){
    if(region==3&&d>-12&&d<12)continue;
    if(region==4&&d>6&&d<22&&Math.Abs(x)<3)continue;
    int k=vv.Count;for(int t=0;t<4;t++){
     float xx=x+t%2,dd=d+t/2;
     float y=ElevenLand.Ground(region,xx,dd,false,false);if(float.IsNaN(y))y=region==1?.12f:region==4?-4.1f:0;
     vv.Add(V(xx,y-.035f,dd));uv.Add(new Vector2(xx,dd)*.23f);
     float noise=Mathf.PerlinNoise(xx*.14f+15,dd*.14f+13);cc.Add(tint*(.83f+.23f*noise));
    }
    faces.AddRange(new[]{k,k+2,k+1,k+2,k+3,k+1});
   }
   var mesh=new Mesh{name="Ландшафт XI "+region,indexFormat=IndexFormat.UInt32};mesh.SetVertices(vv);mesh.SetUVs(0,uv);mesh.SetColors(cc);mesh.SetTriangles(faces,0);mesh.RecalculateNormals();mesh.RecalculateBounds();mesh.RecalculateTangents();
   var g=Surface("Почва",root,mesh,region==1?147:region==2?140:region==3?142:region==4?104:147,8);
   g.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh;
  }
  void XIEnsureMaterials(){
   if(xiGlass)return;
   xiGlass=XIColor("Стеклянный город",new Color(.45f,.88f,1,.34f),true);
   xiWater=XIColor("Прозрачная вода",new Color(.22f,.74f,.82f,.45f),true);
   var waterShader=Resources.Load<Shader>("NorthernWater");if(waterShader){xiWater.shader=waterShader;xiWater.color=new Color(.24f,.48f,.57f,.52f);}
   xiSalt=XIColor("Зеркальная соль",new Color(.89f,.94f,.96f,.72f),true);
   xiGreen=XIColor("Цветущие растения",new Color(.21f,.69f,.22f));
   xiBlue=XIColor("Синие кусты",new Color(.18f,.38f,.94f));
   xiRed=XIColor("Алые кусты",new Color(.94f,.11f,.29f));
   xiStructure=XIColor("Weathered structural metal",new Color(.27f,.31f,.31f));xiSoil=XIColor("Moist garden soil",new Color(.15f,.09f,.045f));var cloudShader=Resources.Load<Shader>("NorthernCloud");xiCloud=cloudShader?new Material(cloudShader){color=new Color(.90f,.94f,.98f,.58f)}:xiGlass;
   xiGlow=XIColor("Свечение восстановленного контура",new Color(.23f,1,.81f,.73f),true);
  }
  void XIMap(int region){
   if(xiZones[region])return;
   XIEnsureMaterials();
   var root=xiZones[region]=Node("Глава XI — "+XIZoneName(region),world.map,V(ElevenLand.OriginX(region),ElevenLand.SiteY(region),ElevenLand.OriginZ(region)));
   var rng=new System.Random(1140+region);
   if(region==0){
    // Existing line.station, line.ridge, camp and windmills remain under Reach.crossing.
    XIProp(root,"TrafficBarrier_2",-.1f,0,-8,.8f,90);
    XIProp(root,"Wheels_Stack",-.1f,0,-4,.8f,0);
    XIProp(root,"Bonfire",4,0,14,.75f);
    XIProp(root,"Bench_2",4,0,16,1,90);
    XIProp(root,"Pallet",5,0,16,1);
    var disc=XIObj(root,"тормозной диск",PrimitiveType.Cylinder,V(3,.16f,-4),V(.48f,.07f,.48f),101);xiProps["raidDisc"]=disc;
    xiProps["droneCloth"]=XIBOX(root,"мокрый брезент",4,.18f,6,.5f,.15f,.5f,124);
    var tagor=XIResident(root,"Остап","Тагор",V(5,0,8));xiProps["tagor"]=tagor.root;
    for(int i=0;i<3;i++)XIProp(root,"Tent",-10+i*4,0,19,.9f,i*30);
   }else if(region==1){
    for(int i=0;i<9;i++)XIProp(root,"StreetLights",(i%2==0?1:-1)*(10+rng.Next(15)),.1f,-20+i*6,1.2f,i*27);
    for(int i=0;i<4;i++)XIBOX(root,"сваи",i%2==0?2:8,1.1f,22+i/2*5,.4f,2.2f,.4f,101,true);
    XIBOX(root,"подстанция",5,.22f,26,9,.35f,9,103);
    XIBOX(root,"перемычка выхода",5,4.65f,30,8,1.6f,.45f,147,true);
    for(int side=-1;side<=1;side+=2)XIBOX(root,"стойка выхода",5+side*3.5f,2,30,1,3.7f,.45f,147,true);
    for(int s=-1;s<=1;s+=2)XIBOX(root,"боковая стена",5+s*4,2.8f,26,.4f,5.3f,7,147,true);
    XIBOX(root,"крыша верхнего яруса",5,5.3f,26,9,.26f,9,101);
    for(int i=0;i<5;i++)XIProp(root,"Pipes",8.25f,.42f,23+i*1.3f,.52f,0,150);
    XICoil(root,"coil",5,.25f,25);
    xiProps["crawlerSalt"]=XIBOX(root,"мешок технической соли",4,.37f,22,.5f,.5f,.5f,124);
    XIProp(root,"Bonfire",5,.1f,24,.8f);
    XIProp(root,"Bags",6,.16f,25,.8f);
   }else if(region==2){
    for(int i=0;i<18;i++){
     float t=(i+.5f)*Mathf.PI/9,x=23*Mathf.Sin(t),d=23*Mathf.Cos(t);
     var supportPost=XIBOX(root,"Стойка старой оранжереи",x,3,d,.76f,6.5f,.76f,147,true);supportPost.GetComponent<Renderer>().sharedMaterial=xiStructure;
     var rim=XIBOX(root,"остаток арочного ребра",x,5,d,.45f,.5f,5.8f,101);
     rim.localRotation=Quaternion.Euler(0,i*20,0);rim.GetComponent<Renderer>().sharedMaterial=xiStructure;
     if(i%3!=0)XIPlain(root,"лиана",PrimitiveType.Capsule,V(x+.6f,2.2f,d+.3f),V(.75f,2.3f,.6f),xiGreen);
    }
    GreenhouseRibs(root);for(int k=0;k<6;k++)for(int i=0;i<5;i++){
     float x=(k%2==0?-1:1)*(5+Mathf.Floor(k/2)*5),d=-12+i*5;
     XIBOX(root,"Грядка с почвой",x,.19f,d,2.65f,.22f,2.25f,5);var soil=XIBOX(root,"Плодородная земля",x,.32f,d,2.32f,.07f,1.96f,140);soil.GetComponent<Renderer>().sharedMaterial=xiSoil;
     for(int plant=0;plant<5;plant++){float px=x+(plant%3-1)*.72f,pd=d+(plant/3-.5f)*.76f;var crop=Surface("Листья культур",root,DressMesh("bush",(plant+i)%4),11);crop.localPosition=V(px,.36f,pd);crop.GetComponent<Renderer>().sharedMaterial=NorthVegetation();crop.localScale=Vector3.one*(.78f+.1f*(plant%3));crop.localRotation=Quaternion.Euler(0,plant*51+i*17,0);}
    }
    XIObj(root,"распределительный колодец",PrimitiveType.Cylinder,V(3.35f,.3f,2),V(2,.3f,2),103);
    XIProp(root,"Pipes",3.35f,.1f,3,1.3f,90,150);
    XIProp(root,"WaterTower",-8,.12f,13,.65f,0,150);
    var pump=XIBOX(root,"старый водяной насос",2.85f,.6f,2.5f,1.5f,1.1f,.8f,101);xiProps["pump"]=pump;
    XICoil(root,"installedCoil",2.85f,1.1f,2.5f);
    var water=Node("поступление чистой воды",root,Vector3.zero);xiProps["waterGarden"]=water;
    for(int i=0;i<4;i++)XIPlain(water,"живой поток",PrimitiveType.Cube,V((i-1.5f)*3,.15f,7.5f),V(.65f,.05f,13),xiWater);
    XIPlain(water,"вода в колодце",PrimitiveType.Cylinder,V(3.35f,.65f,2),V(1.75f,.025f,1.75f),xiWater);
    var mira=XIResident(root,"Марта","Мира",V(-2.6f,.08f,1));xiProps["mira"]=mira.root;
    for(int i=0;i<3;i++)XIResident(root,i==0?"Остап":"Незнакомец","местный житель",V(-3-i*1.3f,.08f,5.3f));
    var ins=Node("связка изоляторов",root,V(-2.5f,.29f,4));xiProps["gardenInsulators"]=ins;
    for(int i=0;i<4;i++)XIObj(ins,"изолятор",PrimitiveType.Cylinder,V(i*.18f,0,0),V(.14f,.21f,.14f),110);
    XIProp(root,"Bench_2",3,.1f,6,1,90);
    var gold=Node("подаренные три монеты",root,V(3,.58f,6));xiProps["gardenGold"]=gold;
    for(int i=0;i<3;i++)XIObj(gold,"золотая монета",PrimitiveType.Cylinder,V(i*.23f,0,0),V(.19f,.028f,.19f),108);
    XIProp(root,"Bonfire",4,.1f,10,.65f);
   }else if(region==3){
    // Three suspension bridges, side decks visibly fractured; only middle is traversable.
    for(int side=-1;side<=1;side++){
     float xx=side*9;
     for(int i=0;i<48;i++){
      if(side!=0&&(i>13&&i<28||i>37&&i<44))continue;
      XIBOX(root,"деревянная доска моста",xx,-.095f,-12+i*.5f,side==0?4.6f:3.1f,.16f,.53f,5);
     }
     for(int end=-1;end<=1;end+=2)for(int k=-1;k<=1;k+=2){
      XIBOX(root,"бетонный пилон моста",xx+k*(side==0?2.7f:2),2.1f,end*12,.53f,4.2f,.53f,147,true);
      XICross(root,V(xx+k*(side==0?2.7f:2),2.4f,end*12+.28f),.65f,101);
     }
     for(int k=-1;k<=1;k+=2)for(int i=0;i<24;i++){
      float d=-12+i,x=xx+k*(side==0?2.32f:1.67f);
      float yy=1.18f+1.9f*Mathf.Pow(d/12,2);
      float next=1.18f+1.9f*Mathf.Pow((d+1)/12,2);
      XIRod(root,V(x,yy,d),V(x,next,d+1),.064f,101);
      if(i%2==0)XIRod(root,V(x,.04f,d),V(x,yy,d),.024f,101);
     }
    }
    var centerDeck=XIBOX(root,"Единая опора центрального моста",0,-.075f,0,4.55f,.15f,30f,5,true);centerDeck.gameObject.layer=8;
    for(int i=0;i<26;i++){
     float x=(i%2==0?-1:1)*(16+rng.Next(13)),d=-9+rng.Next(18);
     if(i%2==0)NaturalCrag(root,region,x,d,2.8f+rng.Next(3),6f+rng.Next(5),i);else XIProp(root,"Rock_2",x,ElevenLand.SiteLocal(region,x,d),d,2.2f+rng.Next(3),rng.Next(360),142);
    }
    XIPlain(root,"река внизу",PrimitiveType.Cube,V(0,-15.2f,0),V(62,.04f,14),xiWater);
    XIProp(root,"Tent",-5,.1f,20,1.2f,90);
    XIProp(root,"Bonfire",4,.1f,37,.7f);
    var mast=Node("мачта ретранслятора",root,V(1,0,36));
    for(int k=-1;k<=1;k+=2)for(int j=-1;j<=1;j+=2)XIRod(mast,V(k*1.2f,.1f,j*1.2f),V(k*.28f,8,j*.28f),.09f,101);
    for(int i=0;i<7;i++){float y=i*1.1f;XIRod(mast,V(-1,y,-1),V(1,y,1),.054f,101);XIRod(mast,V(-1,y,-1),V(-1,y+1,1),.054f,101);}
    XICross(mast,V(0,6.5f,.25f),1,146);
    xiProps["relayBox"]=XIBOX(mast,"тяжёлый распределительный короб",0,.85f,.45f,1.2f,1.4f,.75f,101);
    xiProps["relayChain"]=Node("цепь на дверце",mast,V(0,.85f,.86f));
    for(int i=0;i<6;i++)XIObj(xiProps["relayChain"],"звено",PrimitiveType.Cylinder,V(-.48f+i*.18f,0,0),V(.17f,.06f,.12f),101);
    xiProps["relayLight"]=XIPlain(mast,"индикатор мачты",PrimitiveType.Sphere,V(0,7.9f,.2f),V(.4f,.4f,.4f),xiGlow);
    XIProp(root,"Bags",-1,.12f,34,1,0,151);
    xiProps["marauderThorn"]=XIPlain(root,"дикий терновник",PrimitiveType.Sphere,V(-2,.53f,33),V(.7f,1,.7f),xiGreen);
    XIResident(root,"Незнакомец","посыльный",V(3,.02f,36));
   }else if(region==4){
    XIPlain(root,"поверхность прозрачного озера",PrimitiveType.Cube,V(0,-.34f,1),V(67,.022f,81),xiWater);
    for(int i=0;i<16;i++){
     float x=(i%2==0?-1:1)*(9+(i/2)%4*5),d=-7+i*2.1f;
     float gy=ElevenLand.Ground(region,x,d,true,true),h=4+(i%3)*1.5f;
     var tower=Node("Каркас затопленного дома",root,V(x,gy,d));
     for(int j=0;j<4;j++)XIBOX(tower,"Несущая стойка",(j%2==0?-1.65f:1.65f),h*.5f,(j<2?-1.65f:1.65f),.18f,h,.18f,101);
     for(int j=0;j<3;j++)XIBOX(tower,"Межэтажное перекрытие",0,h*(j+1)/3f,0,3.48f,.18f,3.48f,147);
     for(int side=-1;side<=1;side+=2){XIPlain(tower,"Уцелевшая стеклянная панель",PrimitiveType.Cube,V(side*1.61f,h*.54f,0),V(.065f,h*.83f,3.12f),xiGlass);}
     if(i%3!=0)XIPlain(tower,"Треснувшее остекление",PrimitiveType.Cube,V(0,h*.42f,1.61f),V(3.1f,h*.68f,.065f),xiGlass);
     for(int j=0;j<2;j++)XIRod(tower,V(-1.62f,h*(j+1)/3f,1.65f),V(1.62f,h*(j+1)/3f,1.65f),.055f,101);
    }
    XIBOX(root,"сухая набережная",0,.15f,-16,14,.22f,27,3);
    var plate=XIBOX(root,"плита чертежей",8.25f,-.82f,-15,2.2f,.09f,2.6f,101);xiProps["blueprintPlate"]=plate;
    var glyphs=Node("линии чертежа брони",root,V(8.25f,-.76f,-15));xiProps["blueprintLines"]=glyphs;
    for(int i=0;i<10;i++){float t=i*Mathf.PI/5;XIRod(glyphs,V(0,0,0),V(Mathf.Sin(t),0,Mathf.Cos(t)),.026f,145);}
    XIObj(root,"расколотый древний нагрудник",PrimitiveType.Cube,V(9.25f,-.82f,-14.2f),V(.8f,.35f,.6f),101);
    foreach(float d in new[]{6f,22f})for(int k=-1;k<=1;k+=2)XIBOX(root,"пилон старой переправы",k*2.85f,1.7f,d,.65f,3.4f,.65f,147,true);
    var bridge=Node("просевший настил",root,V(0,-.8f,14));xiProps["lakeBridge"]=bridge;
    for(int i=0;i<32;i++)XIBOX(bridge,"доска переправы",0,-.08f,-7.75f+i*.5f,4.6f,.16f,.51f,5);
    for(int k=-1;k<=1;k+=2)XIRod(bridge,V(k*2.3f,.45f,-8),V(k*2.3f,.45f,8),.055f,101);
    var lakeSupport=XIBOX(bridge,"Единая опора переправы",0,-.075f,0,4.55f,.15f,16f,5,true);lakeSupport.gameObject.layer=8;
    for(int sign=-1;sign<=1;sign+=2){
     var ramp=XIBOX(root,"сходни переправы",0,0,14+sign*9,4.55f,.15f,2,5,true);
     ramp.gameObject.layer=8;xiProps["lakeRamp"+sign]=ramp;
    }
    xiProps["lakeRock"]=XIProp(root,"Rock_2",0,-.45f,10,1.7f,25,104);
    xiProps["lakeStrap"]=XIBOX(root,"перекрученная стяжка",.7f,-.1f,9,.2f,.24f,1.8f,101);
    XIBOX(root,"крыша островка",0,.15f,26,10,.26f,11,103);
    for(int i=0;i<12;i++){
     var model=i==0?"Остап":i==1?"Марта":"Незнакомец";
     var h=XIResident(root,model,i==0?"паромщик":i==1?"девочка с семенами":"выживший "+(i+1),V((i%4-1.5f)*1.25f,.28f,25+(i/4)*1.2f),i==1||i==2?.66f:1f);
     xiRefugees.Add(h);
    }
    XIProp(root,"Bonfire",-2,.28f,-4,.75f);
    xiProps["oldMap"]=XIBOX(root,"потёртая карта", -2,.35f,-4,.5f,.028f,.37f,124);
   }else if(region==5){
    for(int k=-1;k<=1;k+=2){NaturalCrag(root,5,k*27,-7,8.5f,15,2+k);NaturalCrag(root,5,k*35,10,8.1f,19,6+k);NaturalCrag(root,5,k*39,-18,6.5f,12,9+k);}
    for(int i=0;i<15;i++)XIPlain(root,"облако под грядой",PrimitiveType.Sphere,V(-30+i*4,2.4f,-18+(i%3)*20),V(10,2.5f,9),xiCloud);
    float y=XISlope(0);
    NorthPlateauPlatform(root);
    for(int i=0;i<3;i++){
     float t=(i*2+0.5f)*Mathf.PI/3,xx=8*Mathf.Sin(t),zz=8*Mathf.Cos(t);
     var pillar=XIBOX(root,"Старый пилон",xx,ElevenLand.Ground(5,xx,zz,true,true)+2.15f,zz,1.2f,4.3f,1.2f,147,true);pillar.GetComponent<Renderer>().sharedMaterial=xiStructure;
     XICross(root,V(xx,y+3,zz+.62f),1,101);
     PlateauCable(root,xx,zz,ElevenLand.Ground(5,xx,zz,true,true));
    }
    var mark=Node("свет знаков пилонов",root,V(0,y,0));xiProps["pylonGlow"]=mark;
    for(int i=0;i<3;i++){float t=(i*2+0.5f)*Mathf.PI/3;XICross(mark,V(8*Mathf.Sin(t),3,8*Mathf.Cos(t)+.65f),1,145);}
    XIObj(root,"пустое посадочное кольцо",PrimitiveType.Cylinder,V(0,y+.08f,0),V(2.5f,.08f,2.5f),101);
    xiProps["coreSeal"]=XIBOX(root,"стальная пломба",0,y+.5f,0,1.66f,.23f,.28f,101);
    var core=Node("центральный блок",root,V(0,XISlope(-8),-8));xiProps["coreBlock"]=core;
    XIObj(core,"тяжёлая сборка",PrimitiveType.Cylinder,V(0,.55f,0),V(1.1f,.55f,1.1f),101);
    for(int j=0;j<7;j++)XIObj(core,"медная оплётка",PrimitiveType.Cylinder,V(0,.2f+j*.12f,0),V(1.2f,.044f,1.2f),108);
    var globe=Node("голографическая сфера Теллури",root,V(0,y+2.8f,0));xiProps["globeCore"]=globe;
    XIPlain(globe,"объемная прозрачная карта",PrimitiveType.Sphere,Vector3.zero,V(3.5f,3.5f,3.5f),xiGlass);
    for(int i=0;i<26;i++){
     float q=i*Mathf.PI*2/13,lat=(i%5-2)*.45f;Vector3 at=V(Mathf.Cos(q)*1.65f,lat,Mathf.Sin(q)*1.65f);
     XIPlain(globe,i<13?"зелёные точки живых поселений":"линии новой сети",PrimitiveType.Sphere,at,Vector3.one*.12f,i<13?xiGreen:xiGlow);
     if(i>=13)XIRod(globe,at,Vector3.zero,.018f,145);
    }
    var link=Node("линия между мирами",globe,Vector3.zero);xiProps["worldLink"]=link;
    XIRod(link,V(-1.7f,0,0),V(1.7f,0,0),.045f,145);
    XIProp(root,"Bonfire",0,XISlope(12),12,.7f);
   }else if(region==6){
    // The chapter IV portal is owned by Passage. Only the return scene needs a rim.
    var rim=Node("Круг возвращения",root,World.Ground(0,Valley.Origin+1)+Vector3.up*2.05f);
    xiProps["returnPortal"]=rim;
    for(int i=0;i<56;i++){
     float a=i*Mathf.PI/28,b=(i+1)*Mathf.PI/28;
     XIRod(rim,V(2*Mathf.Cos(a),2*Mathf.Sin(a),0),V(2*Mathf.Cos(b),2*Mathf.Sin(b),0),.052f,145);
    }
    float y=World.Ground(3.9f,4).y+.035f;
    var chalk=Node("знак Крестного прохода у фонтана",root,V(3.9f,y,4));xiProps["chalkCross"]=chalk;
    // Arrow lies on the original paving, not on a replacement square.
    XIRod(chalk,V(0,0,-.45f),V(0,0,.45f),.026f,110);
    XIRod(chalk,V(0,0,.45f),V(-.25f,0,.18f),.026f,110);
    XIRod(chalk,V(0,0,.45f),V(.25f,0,.18f),.026f,110);
    XIRod(chalk,V(-.45f,0,0),V(.45f,0,0),.026f,110);
    var kid=XIResident(root,"Незнакомец","подросток",World.Ground(4.8f,5),.76f);xiProps["homeKid"]=kid.root;
    var listener=XIResident(root,"Марта","слушатель",World.Ground(4.5f,6));xiProps["homeListener"]=listener.root;
   }
   if(region==0){
    foreach(Transform t in root){
     // Existing station, tents and objects use the actual ridge mesh instead of a floating y=0.
     if(t==xiProps["tagor"])continue;
     var rend=t.GetComponentInChildren<Renderer>();if(!rend)continue;
     float g=ElevenLand.Ridge(t.position.x,t.position.z);
     if(Mathf.Abs(rend.bounds.min.y-g)>.15f)t.position+=Vector3.up*(g-rend.bounds.min.y);
    }
    if(xiProps.TryGetValue("tagor",out var tagor))tagor.position=V(tagor.position.x,ElevenLand.Ridge(tagor.position.x,tagor.position.z)+.025f,tagor.position.z);
   }
   Physics.SyncTransforms();
  }
  void XISet(string key,bool active){if(xiProps.TryGetValue(key,out var t)&&t)t.gameObject.SetActive(active);}
  void XIStateVisuals(){
   UpdateEpilogueDressing();
   bool P(string key)=>eleven!=null&&eleven.Passed(key);
   XISet("raidDisc",!P("raidDisc"));XISet("droneCloth",!P("droneCloth"));XISet("tagor",P("tagorPeace"));
   XISet("coil",!P("coilShrink"));XISet("crawlerSalt",!P("crawlerSalt"));
   XISet("installedCoil",P("coilInstall"));XISet("waterGarden",P("pumpOn"));XISet("gardenInsulators",!P("insulators"));XISet("gardenGold",P("goldGift"));
   XISet("relayChain",!P("relayCut"));XISet("relayLight",P("relayOn"));XISet("marauderThorn",!P("marauderThorn"));
   if(xiProps.TryGetValue("relayBox",out var box))box.localScale=P("relayBoxShrink")&&!P("relayBoxFit")?Vector3.one*.09f:V(1.2f,1.4f,.75f);
   XISet("blueprintLines",P("blueprint"));XISet("lakeRock",!P("stoneShrink"));XISet("lakeStrap",!P("bridgeCut"));XISet("oldMap",P("leaveMap"));
   ElevenLand.BridgeCut=P("stoneShrink");ElevenLand.BridgeReady=P("bridgeDry");
   if(xiProps.TryGetValue("lakeBridge",out var b)){
    float level=ElevenLand.LakeDeck(14,ElevenLand.BridgeReady,ElevenLand.BridgeCut);
    b.localPosition=V(0,level,14);b.localRotation=Quaternion.identity;
    for(int sign=-1;sign<=1;sign+=2){
     var ramp=xiProps["lakeRamp"+sign];float rise=.28f-level;
     var rotation=Quaternion.Euler(-sign*Mathf.Atan2(rise,2)*Mathf.Rad2Deg,0,0);
     ramp.localRotation=rotation;ramp.localScale=V(4.55f,.15f,Mathf.Sqrt(4+rise*rise));
     ramp.localPosition=V(0,.28f-rise*.5f,14+sign*9)-rotation*Vector3.up*.075f;
    }
    Physics.SyncTransforms();
   }
   XISet("coreSeal",!P("coreCut"));XISet("coreBlock",!P("coreShrink")||P("coreFit"));
   if(xiProps.TryGetValue("coreBlock",out var core))core.localPosition=P("coreFit")?V(0,XISlope(0),0):V(0,XISlope(-8),-8);
   XISet("pylonGlow",P("pylons"));XISet("globeCore",P("coreFit"));XISet("worldLink",P("linkWorlds"));
   XISet("returnPortal",eleven!=null&&eleven.Current.zone==6&&!P("openHome"));XISet("chalkCross",P("foundCross"));XISet("homeKid",P("foundCross"));XISet("homeListener",P("foundCross"));
   for(int i=0;i<xiRefugees.Count;i++)if(xiRefugees[i]!=null){xiRefugees[i].root.localPosition=eleven!=null&&i<eleven.Rescued?V((i%4-1.5f)*1.35f,.28f,-1-(i/4)*1.4f):V((i%4-1.5f)*1.25f,.28f,25+(i/4)*1.2f);}
  }
 }
}

