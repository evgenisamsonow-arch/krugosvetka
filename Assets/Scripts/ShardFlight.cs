using System;
namespace Eteria {
public static class ShardFlight {
 public static readonly float[] SplitAt={1.05f,1.65f,1.48f};
 public const float Duration=3.45f;
 public static float Speed(int piece)=>.82f+.18f*piece;
 public static float Impact(float height,int piece){
  float v=Speed(piece);
  return (v+(float)Math.Sqrt(v*v+19.62f*Math.Max(0,height)))/9.81f;
 }
 public static float Height(float t,float height,int piece){
  var hit=Impact(height,piece);
  if(t<hit)return Math.Max(0,height+Speed(piece)*t-4.905f*t*t);
  float after=t-hit;
  return Math.Max(0,after*(.96f-4.905f*after));
 }
}
}
