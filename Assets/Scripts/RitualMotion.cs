using V=System.Numerics.Vector3;
using static System.MathF;
namespace Eteria {
public sealed partial class RuneInk {
 public static V Leg(float t,float side){
  float rise=Lift(t)/.54f;
  return new V(rise*(side*18+4*Sin(3.1f*t+side)),0,side*rise*6);
 }
 public static void Pose(float t,out V left,out V rightArm,out V head){
  float open=Opening(t),reach=Reach(t),hold=Envelope(t,.08f,.48f,1.42f,2.6f);
  float bend=Envelope(t,5.44f,6.15f,6.22f,6.71f);
  float recoil=Envelope(t,6.33f,6.65f,6.73f,7.54f);
  left=new V(-Envelope(t,.01f,.51f,6.72f,7.96f)*79+25*reach+10*bend-16*recoil,-7*hold,-open*19-reach*38-17*recoil);
  rightArm=new V(-open*34+12*reach,-4*reach,23*open+139*reach-22*bend+8*recoil);
  head=new V(12*Envelope(t,0,.21f,.24f,.66f)+16*hold-31*reach+24*bend+24*recoil,-32*hold+6*reach,0);
 }
 // Offsets in the local axes of the caster. Camera collision is resolved by the player.
 public static void Camera(float t,out V at,out V eye,out float fov){
  float pull=S(t,1.01f,3.12f),outward=S(t,3.12f,6.32f),kick=Envelope(t,6.48f,6.8f,6.81f,7.84f);
  float spin=2.17f+.19f*pull-outward*1.66f-.28f*S(t,6.12f,8.4f);
  float r=5.75f+1.63f*outward+kick*.94f;
  var orbit=Rad(spin)*r+Up*(1.97f-1.21f*outward+kick*.18f);
  var near=new V(-.49f+.19f*t,1.67f,1.76f);
  at=V.Lerp(new V(-.374f,1.467f-.24f*(1-S(t,.25f,.78f)),.55f),new V(0,1.87f+.39f*outward-.36f*kick,0),pull);
  eye=V.Lerp(near,orbit,pull);
  fov=39+pull*15+outward*4+3*kick;
 }
}
}
