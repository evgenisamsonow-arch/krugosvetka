using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 AudioSource drizzle,boughs,gale,thunder,sole;
 AudioClip swing,impact,cloth,dashSound,beastCall,coin;
 readonly AudioClip[] steps=new AudioClip[4];
 int stepNumber;
 float walkDistance,lastLift;
 static AudioClip Sample(string id)=>Resources.Load<AudioClip>("Audio/"+id);
 AudioSource TrackAudio(string id,bool loop){
  var src=cam.gameObject.AddComponent<AudioSource>();
  src.playOnAwake=false;src.loop=loop;src.spatialBlend=0;src.volume=0;
  if(id!=null)src.clip=Sample(id);
  if(loop)src.Play();return src;
 }
 bool SilentGameRun{
  get{
#if ETERIA_INPUT_TEST
   return true;
#else
   return System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-silent119")>=0||System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-silent1110")>=0;
#endif
  }
 }
 int volumeStep;
 float volumeUntil;
 string VolumeText()=>"F7    Звук    "+volumeStep*25+"%";
 void CycleAudio(){if(SilentGameRun){AudioListener.volume=0;return;}
  volumeStep=(volumeStep+4)%5;
  AudioListener.volume=SilentGameRun?0:volumeStep*.25f;
  PlayerPrefs.SetInt("Eteria33.Volume",volumeStep);PlayerPrefs.Save();
  volumeUntil=Time.unscaledTime+2.4f;
 }
 void SetUpSound(){
  volumeStep=SilentGameRun?0:Mathf.Clamp(PlayerPrefs.GetInt("Eteria33.Volume",4),0,4);
  AudioListener.volume=SilentGameRun?0:volumeStep*.25f;
  if(SilentGameRun)Debug.Log("SILENT PLAYER confirmed Unity AudioListener.volume="+AudioListener.volume);
  drizzle=TrackAudio("storm",true);boughs=TrackAudio("woodland",true);gale=TrackAudio("gust",true);
  thunder=TrackAudio("rumble",false);thunder.volume=.38f;
  sole=TrackAudio(null,false);sole.volume=.68f;
  crack=Sample("snap");caw=Sample("raven");dashSound=Sample("dash");coin=Sample("pay");
  swing=Sample("swing");impact=Sample("impact");cloth=Sample("cloth");beastCall=Sample("growl");
  for(int i=0;i<4;i++)steps[i]=Sample("step"+i);
  tones[0]=Sample("arc");tones[1]=Sample("ring");tones[2]=Sample("aura");
  glass=Sample("shards");
 }
 void Ambience(bool inside,float dusk){
  float volume=paused?.16f:story.Reading||speaker>=0?.54f:menu?.46f:1;
  float mix=1-Mathf.Exp(-Time.unscaledDeltaTime*2.3f);
  drizzle.volume=Mathf.Lerp(drizzle.volume,volume*(inside?.065f:rain*.43f),mix);
  boughs.volume=Mathf.Lerp(boughs.volume,volume*night*.32f,mix);
  gale.volume=Mathf.Lerp(gale.volume,volume*(inside?.022f:.1f+.16f*night+.075f*dusk),mix);
  boughs.pitch=.9f-.23f*night;
 }
 void Footfall(float meters){
  walkDistance+=meters;
  bool landing=lastLift>0&&altitude<=0;
  lastLift=altitude;
  if(altitude>0||(!landing&&walkDistance<(crouch>.4f?.66f:stride>24?1.68f:1.31f)))return;
  walkDistance=0;
  bool grass=z>45&&z<295||z>458&&z<648||z>=Profile.Origin&&z<Profile.Origin+1140;
  stepNumber=(stepNumber+1)%4;
  sole.pitch=(grass?.89f:1.12f)+.05f*Mathf.Sin(Time.time*17);
  sole.PlayOneShot(steps[stepNumber],landing?1:crouch>.35f?.32f:.72f);
  if(grass||landing)sole.PlayOneShot(cloth,landing?.38f:.19f);
 }
}
}
