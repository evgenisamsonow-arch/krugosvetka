using UnityEngine;
using UnityEngine.Rendering;
namespace Eteria {
public partial class EteriaGame {
 readonly Material[] skyMaterials=new Material[3];
 readonly Transform[] showers=new Transform[3];
 readonly Light[] streets=new Light[6];
 float rain,night,stormTimer=18,flash;
 static float Ramp(float value,float low,float high)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(low,high,value));
 void EnvironmentSetup(){
  var rand=new System.Random(317);
  for(int k=0;k<3;k++){
   int count=k==0?2230:k==1?270:236;
   var centers=new Vector3[count*4];var tex=new Vector2[count*4];
   var seeds=new Color[count*4];var ids=new int[count*6];
   for(int i=0;i<count;i++){
    var seed=new Color((float)rand.NextDouble(),(float)rand.NextDouble(),(float)rand.NextDouble(),(float)rand.NextDouble());
    var center=V(36*(float)rand.NextDouble(),0,36*(float)rand.NextDouble());
    for(int j=0;j<4;j++){
     centers[i*4+j]=center;seeds[i*4+j]=seed;
     tex[i*4+j]=new Vector2(j%2,j/2);
    }
    int v=i*4,a=i*6;
    ids[a]=v;ids[a+1]=v+1;ids[a+2]=v+2;ids[a+3]=v+2;ids[a+4]=v+1;ids[a+5]=v+3;
   }
   var mesh=new Mesh{name="Атмосфера",vertices=centers,uv=tex,colors=seeds,triangles=ids};
   mesh.bounds=new Bounds(Vector3.up*5,Vector3.one*60);
   showers[k]=Node("Погода",world.map,Vector3.zero);
   showers[k].gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
   var r=showers[k].gameObject.AddComponent<MeshRenderer>();
   r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
   r.sharedMaterial=skyMaterials[k]=new Material(Resources.Load<Shader>("Weather"));
   skyMaterials[k].SetFloat("_Kind",k);
  }
  for(int i=0;i<streets.Length;i++){
   Light l=streets[i]=Node("Тёплый свет",world.map,Vector3.zero).gameObject.AddComponent<Light>();
   l.type=LightType.Point;l.color=new Color(1,.56f,.21f);l.range=7.4f;l.shadows=LightShadows.None;
  }
  QualitySettings.pixelLightCount=5;
 }
 void Sky(bool inside,float dusk,float woods){
  float city=1-Ramp(z,39,61);
  float castle=Ramp(z,279,339)*(1-Ramp(z,425,470));
  float dark=Ramp(z,49,89)*(1-Ramp(z,209,279));
  night=Mathf.Max(woods,dark*.64f);
  float overcast=Mathf.Max(city,castle);
  float time=Time.time;
  rain=inside?0:overcast*(.77f+.15f*Mathf.Sin(.133f*time)+.07f*Mathf.Sin(.45f*time));
  if(!paused&&!menu&&!inside&&!Weaving&&overcast>.65f){
   stormTimer-=Time.deltaTime;
   if(stormTimer<=0){
    stormTimer=Random.Range(26f,52f);flash=subdued?.14f:1;
    thunder.PlayDelayed(1.45f);
   }
  }
  flash=Mathf.Max(0,flash-Time.deltaTime*1.8f);
  Shader.SetGlobalFloat("_Storm",inside?0:overcast);
  Shader.SetGlobalFloat("_Rain",rain);
  Shader.SetGlobalFloat("_Night",night);
  Shader.SetGlobalFloat("_Lightning",flash*overcast);
  var ground=World.Ground(side,z);
  for(int k=0;k<3;k++){
   float w=k==2?night:k==1?rain*Mathf.Max(city,castle):rain;
   showers[k].gameObject.SetActive(w>.03f);
   showers[k].position=menu?V(0,0,18):ground;
   skyMaterials[k].SetFloat("_Weight",w);
  }
  var mist=Color.Lerp(new Color(.60f,.72f,.8f),new Color(.34f,.415f,.49f),overcast);
  mist=Color.Lerp(mist,new Color(.046f,.102f,.13f),night);
  cam.backgroundColor=RenderSettings.fogColor=Color.Lerp(mist,new Color(.85f,.64f,.5f),dusk);
  RenderSettings.fog=!inside&&!direct&&(night>.02f||overcast>.05f);
  RenderSettings.fogDensity=.009f+.036f*night+.003f*rain;
  sun.color=Color.Lerp(Color.Lerp(new Color(1,.944f,.84f),new Color(.68f,.82f,1),Mathf.Max(overcast,night)),new Color(1,.72f,.49f),dusk);
  sun.intensity=(1.06f-.48f*overcast)*(1-.77f*night)+flash*overcast*.52f;
  sun.transform.rotation=Quaternion.Euler(48-29*dusk,-40+62*dusk,0);
  sun.shadowStrength=.66f-.27f*overcast;
  RenderSettings.ambientSkyColor=Color.Lerp(new Color(.65f,.72f,.84f),new Color(.24f,.36f,.45f),night);
  RenderSettings.ambientEquatorColor=Color.Lerp(new Color(.48f,.49f,.53f),new Color(.126f,.23f,.25f),night);
  RenderSettings.ambientGroundColor=Color.Lerp(new Color(.25f,.22f,.19f),new Color(.045f,.071f,.09f),night);
  fill.enabled=!inside&&(night>.1f||menu||speaker>=0||story.Reading);
  fill.intensity=story.Reading||speaker>=0?.71f:menu?.5f:.195f;
  for(int k=0;k<6;k++){
   var l=streets[k];bool town=z<60;
   l.enabled=!inside&&!direct&&(town||castle>.2f);
   if(!l.enabled)continue;
   float depth=town?(k<2?13:k<4?21:32):k<2?341:k<4?354:367;
   float width=town?(k<2?4.7f:k<4?4:3.48f):(k<2?4:k<4?4.2f:5);
   l.transform.position=World.Ground(k%2==0?width:-width,depth)+Vector3.up*3.01f;
   l.intensity=2.9f+.09f*Mathf.Sin(k+time*5);
  }
  Ambience(inside,dusk);
 }
}
}
