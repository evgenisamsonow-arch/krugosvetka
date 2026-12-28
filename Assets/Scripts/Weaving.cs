using UnityEngine;
using UnityEngine.Rendering;
using N=System.Numerics.Vector3;

namespace Eteria {
public partial class EteriaGame {
 static N Num(Vector3 v)=>new N(v.x,v.y,v.z);
 static Vector3 Vec(N v)=>new Vector3(v.X,v.Y,v.Z);
 readonly RuneInk ink=new RuneInk();
 Mesh magicMesh;
 MeshRenderer strokes;
 Material brush;
 AudioSource chant;
 AudioClip discharge,deflect;
 float ritual=-1,blockAge=5;
 bool subdued;
 float gainUntil;
 Vector3 parryPoint;
 bool Weaving=>ritual>=0;
 Vector3 RitualOrigin=>menu?World.Ground(0,18):World.Ground(side,z);
 bool InBattle=>enemy<beasts.Length&&beasts[enemy].gameObject.activeSelf;
 void SetupInk(){
  subdued=PlayerPrefs.GetInt("Eteria34.Subdued",0)==1;
  chant=TrackAudio("ritual",false);chant.volume=.78f;
  discharge=Sample("breakwave");deflect=Sample("deflect");
  var root=Node("Световые штрихи",world.map,Vector3.zero).gameObject;
  strokes=root.AddComponent<MeshRenderer>();
  strokes.shadowCastingMode=ShadowCastingMode.Off;strokes.receiveShadows=false;
  strokes.lightProbeUsage=LightProbeUsage.Off;strokes.reflectionProbeUsage=ReflectionProbeUsage.Off;
  brush=new Material(Resources.Load<Shader>("RuneInk"));
  strokes.sharedMaterial=brush;strokes.enabled=false;
  magicMesh=new Mesh{name="Этерия • Руны"};
  magicMesh.MarkDynamic();
  magicMesh.SetVertexBufferParams(RuneInk.Capacity,
   new VertexAttributeDescriptor(VertexAttribute.Position,VertexAttributeFormat.Float32,3),
   new VertexAttributeDescriptor(VertexAttribute.Color,VertexAttributeFormat.Float32,4),
   new VertexAttributeDescriptor(VertexAttribute.TexCoord0,VertexAttributeFormat.Float32,2));
  magicMesh.SetIndexBufferParams(ink.Indices.Length,IndexFormat.UInt16);
  magicMesh.SetIndexBufferData(ink.Indices,0,0,ink.Indices.Length);
  magicMesh.subMeshCount=1;
  root.AddComponent<MeshFilter>().sharedMesh=magicMesh;
 }
 void OnDestroy(){
  if(magicMesh)Destroy(magicMesh);
  if(brush)Destroy(brush);
 }
 void CancelWeave(){
  if(Weaving&&menu)leader=0;ritual=-1;if(chant)chant.Stop();
 }
 void SoftMode(){
  if(!Key(KeyCode.F6))return;
  subdued=!subdued;
  PlayerPrefs.SetInt("Eteria34.Subdued",subdued?1:0);PlayerPrefs.Save();
  gainUntil=Time.unscaledTime+2;
 }
 bool TryRitual(float dt){
  if(Weaving){
   if(ActionKey||Key(KeyCode.T)||Key(KeyCode.Escape)||Key(KeyCode.Q)||
     Held(KeyCode.W)||Held(KeyCode.A)||Held(KeyCode.S)||Held(KeyCode.D)||
     Held(KeyCode.LeftArrow)||Held(KeyCode.RightArrow)||Held(KeyCode.UpArrow)||Held(KeyCode.DownArrow)){
    CancelWeave();return true;
   }
   ritual+=Time.unscaledDeltaTime;
   if(ritual>=RuneInk.Duration)CancelWeave();
   return true;
  }
  return false;
 }
 void StartWeave(){
  if(!menu)return;chant.pitch=1;leader=2;ritual=0;stride=crouch=0;
  for(int i=0;i<3;i++)locomotion[i]=0;
  chant.Play();
 }
 void ImpactSeal(Vector3 point){
  parryPoint=point;blockAge=0;audioFx.PlayOneShot(deflect,.64f);
 }
 static Vector3 Palm(Traveller h)=>h.armL.TransformPoint(V(-.018f,-.637f,.046f));
 void CastPose(){
  if(!Weaving||leader!=2)return;
  var mage=party[2];
  float pose=Ramp(ritual,0,.65f)*(1-Ramp(ritual,7.6f,8.6f));
  mage.armL.localRotation=Quaternion.Euler(-88*pose,0,-13*pose);
  mage.armR.localRotation=Quaternion.Euler(-88*pose,0,13*pose);
  mage.head.localRotation=Quaternion.Euler(11*pose,0,0);
 }
 void RitualCamera(Vector3 root,ref Vector3 eye,ref Vector3 target,ref float lens){
  RuneInk.Camera(ritual,out var a,out var b,out float fov);
  root=party[2].root.position;
  var rot=party[2].root.rotation;
  var aim=root+V(0,1.27f,.35f);var offset=rot*Vec(b)-rot*Vec(a);
  // Return along an arc so the camera cannot pass through the party.
  float weight=1-Ramp(ritual,7.58f,RuneInk.Duration);
  offset=Vector3.Slerp(eye-target,offset,weight);
  target=Vector3.Lerp(target,aim,weight);
  var pivot=root+Vector3.up*1.29f;
  var ray=target-pivot;
  if(ray.sqrMagnitude>.001f&&Physics.SphereCast(pivot,.14f,ray.normalized,out var wall,ray.magnitude,(1<<8)|(1<<9),QueryTriggerInteraction.Ignore))
   target=pivot+ray.normalized*Mathf.Max(0,wall.distance-.12f);
  if(Physics.SphereCast(target,.14f,offset.normalized,out var hit,offset.magnitude,(1<<8)|(1<<9),QueryTriggerInteraction.Ignore)){
   float distance=Mathf.Max(.38f,hit.distance-.19f);
   offset=offset.normalized*distance;
   fov=Mathf.Min(78,fov+15);
  }
  eye=target+offset;
  lens=Mathf.Lerp(lens,fov,weight);
 }
 void DrawInk(bool walking,Vector3 hero){
  var tr=cam.transform;
  ink.Begin(Num(tr.position),Num(tr.right),Num(tr.up),subdued);
  if(Weaving){
   handLight.enabled=false;pebble.gameObject.SetActive(false);lensGrip.gameObject.SetActive(false);
   var hands=Hands(party[2]);
   ink.Globe(Num(hands),ritual,1);
   if(ritual>4&&ritual<4.74f)ink.LightWave(Num(hands),Num(hands+Vector3.forward*10),ritual-4);
  }else RoleEffects(walking);
  if(!inAges){if(hike!=null)NorthInk();else if(four!=null)ChapterInk();WarningInk();DrawArts();}
  EpochInk();
  if(eleven!=null&&!XIRead&&Vector2.Distance(Here,destination)<75)ink.Marker(Num(World.Ground(destination.x,destination.y)),Time.time);
  if(ink.Dim>0){
   float w=ink.Dim*(subdued?.47f:1);
   sun.intensity*=1-w;fill.intensity*=1-w*.62f;
   RenderSettings.ambientSkyColor*=1-w;
   RenderSettings.ambientEquatorColor*=1-w;
   RenderSettings.ambientGroundColor*=1-w;
   RenderSettings.fogColor=Color.Lerp(RenderSettings.fogColor,new Color(.016f,.04f,.105f),w);
  }
  strokes.enabled=ink.Count>0;
  if(strokes.enabled){
   const MeshUpdateFlags flags=MeshUpdateFlags.DontRecalculateBounds|MeshUpdateFlags.DontValidateIndices;
   magicMesh.SetVertexBufferData(ink.Vertices,0,0,ink.Count,0,flags);
   var bounds=new Bounds(inAges?cam.transform.position:hero,Vector3.one*(inAges?450:hike!=null?5300:175));
   magicMesh.SetSubMesh(0,new SubMeshDescriptor(0,ink.Elements,MeshTopology.Triangles){bounds=bounds,vertexCount=ink.Count},flags);
   magicMesh.bounds=bounds;
   brush.SetFloat("_Gain",subdued?.44f:1);
  }
  glint.enabled=(ink.Strength>.01f||Breaking)&&!direct;
  if(Breaking){
   glint.transform.position=party[0].root.position+V(0,1.27f,.58f);
   glint.color=new Color(.25f,.75f,1);glint.range=3.7f;
   glint.intensity=1.3f*Mathf.Clamp01(1-Mathf.Abs(breakTime-1.27f)*1.55f);
  }else if(ink.Strength>0){
   glint.transform.position=Vec(ink.LightAt);glint.range=ink.Range;
   var c=ink.LightColor;glint.color=new Color(c.X,c.Y,c.Z);
   glint.intensity=ink.Strength*(subdued?.34f:1);
  }
 }
}
}
