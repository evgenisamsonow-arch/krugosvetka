using System;
using System.Collections.Generic;
namespace Eteria {
 // Shared, world-space support surface. Every XI coordinate is a real location; no area-local teleport.
 public static class ElevenLand {
  public static bool Active,BridgeReady,BridgeCut,WorldReady;
  public static int Zone;
  public const float NorthMinX=-250,NorthMaxX=950,NorthMinZ=11900,NorthMaxZ=12780,Grid=2;
  public const float ValleyOrigin=2400,ValleyStart=ValleyOrigin+192,ValleyEnd=3000;
  public const float CoastJoin=2920,OuterStart=ValleyStart,OuterEnd=11484;
  // Read pre-shortening saves once. New saves carry the layout version in their slot.
  public static void UpgradeValley(ref float x,ref float z){
   if(!(z>=900&&z<ValleyEnd))return;
   if(z<=1192){z+=ValleyOrigin-1000;return;}
   if(x>=-90){
    z=L(ValleyStart,ValleyEnd,(z-1192)/(ValleyEnd-1192));
    if(z>ValleyEnd-5)x=Math.Clamp(x,-62,62);
   }else if(z<=1900){
    z=L(ValleyStart,CoastJoin,(z-1192)/708);
   }else{
    float u=x-OuterCenterLegacy(z);
    z=L(CoastJoin,ValleyEnd,(z-1900)/(ValleyEnd-1900));
    x=OuterCenter(z)+u;
   }
  }
  static float OuterCenterLegacy(float z)=>-670+18*(float)Math.Sin((z-1900)*.0011);
  public const float OuterHalf=100;
  public static float ValleyEndHeight=6;
  static readonly float[] ox={0,100,230,350,530,685,0};
  static readonly float[] oz={11500,11965,12098,12245,12388,12550,0};
  static readonly float[] oy={0,49,47,43,38,67,0};
  public static float OriginX(int r)=>ox[Math.Clamp(r,0,6)];
  public static float OriginZ(int r)=>oz[Math.Clamp(r,0,6)];
  public static float SiteY(int r)=>oy[Math.Clamp(r,0,6)];
  static float Smooth(float x){x=Math.Clamp(x,0,1);return x*x*(3-2*x);}
  static float L(float a,float b,float t)=>a+(b-a)*t;
  public static float RidgeRaw(float x,float z){
   float d=z-3000;
   float raw=Math.Min(0,(d-8512)*.22f)-2+.137f*(d-8512)+2.1f*(float)Math.Sin(d*.044+x*.029)+1.16f*(float)Math.Sin(d*.07+x*.093);float apron=(1-Smooth((Math.Abs(x-44)-14)/13))*(1-Smooth((Math.Abs(z-11515)-17)/15));return L(raw,-2.6f,apron);
  }
  // Original ridge mesh has a 6 by 4 metre lattice. Match its triangles rather than a second higher collider.
  public static float Ridge(float x,float z){
   if(z>=11495&&z<=11505&&x>=8.8f&&x<=28)return L(0,RidgeBase(28,z),(x-8.8f)/19.2f);
   return RidgeBase(x,z);
  }
  public static float RidgeBase(float x,float z){
   if(z>=11455&&z<=11547&&x>=-16.05f&&x<=3.4f)return 0;
   // Visible station landing between the magnetic track and platform is a real deck constructed once.
   if(z>=11484&&z<=11518&&x>=3.2f&&x<=8.8f)return 0;
   float xx=(float)Math.Floor((x+480)/6)*6-480,zz=(float)Math.Floor((z-11484)/4)*4+11484;
   float a=(x-xx)/6,b=(z-zz)/4;
   float h00=RidgeRaw(xx,zz),h10=RidgeRaw(xx+6,zz),h01=RidgeRaw(xx,zz+4),h11=RidgeRaw(xx+6,zz+4);
   return a+b<=1?(1-a-b)*h00+a*h10+b*h01:(a+b-1)*h11+(1-b)*h10+(1-a)*h01;
  }
  public static bool IsRidge(float x,float z)=>x>=-480&&x<=480&&z>=11484&&z<=11900;
  public static bool IsNorth(float x,float z)=>x>=NorthMinX&&x<=NorthMaxX&&z>=NorthMinZ&&z<=NorthMaxZ;
  public static float SiteLocal(int region,float x,float d){
   switch(region){
    case 1:return .12f;
    case 2:return .08f;
    case 3:
     // The gorge is solid visible terrain BELOW the bridges. It is not a NaN corridor.
     float outer=Smooth((Math.Abs(x)-14)/16);float gorgeWidth=13+outer*(3.2f*(float)Math.Sin(x*.23f)+1.3f*(float)Math.Cos(x*.67f));float g=Smooth((gorgeWidth-Math.Abs(d))/2.5f)*Smooth((43-Math.Abs(x))/8);
     // Recess the rock lip below the supported deck. A 2 cm protrusion could
     // win the downward raycast with the cliff's steep normal for a single stride.
     float seat=(1-Smooth((Math.Abs(x)-3)/2))*(1-Smooth((Math.Abs(d)-13)/2));
     return .02f-.16f*seat-15.6f*g;
    case 4:
     float side=Smooth((Math.Abs(x)-6.8f)/5.2f);
     float basin=Smooth((d+28)/6)*Smooth((44-d)/8);
     float channel=Smooth((d-4)/2)*Smooth((24-d)/2);
     float depth=Math.Max(side*basin,channel);
     float shallows=(1-Smooth((Math.Abs(x)-2.6f)/2))*channel;
     return .28f-4.65f*depth+3.57f*shallows;
    case 5:return 6+4*Smooth((d+25)/19);
    default:return 0;
   }
  }
  public static float NorthRaw(float x,float z){
   float h=51+.012f*(z-11900)+2.3f*(float)Math.Sin(x*.019)+1.1f*(float)Math.Cos(z*.027-x*.013);
   h=L(Ridge(x,11900),h,Smooth((z-11900)/42));
   for(int r=1;r<=5;r++){
    float a=x-OriginX(r),b=z-OriginZ(r);
    float w=(1-Smooth((Math.Abs(a)-40)/48))*(1-Smooth((Math.Abs(b)-46)/45));
    h=L(h,SiteY(r)+SiteLocal(r,a,b),w);
   }
   // Salt pits are actual depressions surrounded by dry crust, not hidden no-go cells.
   float sx=x-OriginX(1),sz=z-OriginZ(1);
   if(Math.Abs(sx)>4&&Math.Abs(sx)<31&&sz>=-20&&sz<=20)for(int i=0;i<8;i++){
    float px=(i%2==0?1:-1)*(10+(i%4)*4),pz=-16+i*4.6f;
    float q=((sx-px)*(sx-px))/13f+((sz-pz)*(sz-pz))/4.8f;
    if(q<1)h-=1.65f*Smooth(1-q);
   }
   return L(Ridge(x,11900),h,Smooth((z-11900)/16));
  }
  static float GridHeight(float x,float z,float x0,float z0,float step,Func<float,float,float> f){
   float a=(float)Math.Floor((x-x0)/step)*step+x0,b=(float)Math.Floor((z-z0)/step)*step+z0;
   float u=(x-a)/step,v=(z-b)/step;
   return u+v<=1?(1-u-v)*f(a,b)+u*f(a+step,b)+v*f(a,b+step):(u+v-1)*f(a+step,b+step)+(1-v)*f(a+step,b)+(1-u)*f(a,b+step);
  }
  public static float NorthTerrain(float x,float z)=>GridHeight(x,z,NorthMinX,NorthMinZ,Grid,NorthRaw);
  public static bool IsBridge(float x,float z,int r){
   float u=x-OriginX(r),d=z-OriginZ(r);
   return Math.Abs(u)<=2.18f&&(r==3?d>=-15f&&d<=15f:r==4&&d>=4&&d<=24);
  }
  public static float LakeDeck(float d,bool ready,bool raised){
   float weight=Math.Clamp((10-Math.Abs(d-14))*.5f,0,1);
   return L(.28f,ready?.28f:raised?-.17f:-.8f,weight);
  }
  public static float NorthGround(float x,float z){
   if(IsBridge(x,z,3))return SiteY(3);
   if(IsBridge(x,z,4))return SiteY(4)+LakeDeck(z-OriginZ(4),BridgeReady,BridgeCut);
   return NorthTerrain(x,z);
  }
  public static bool DeepWater(float x,float z){
   float u=x-OriginX(4),d=z-OriginZ(4);
   if(Math.Abs(u)>34||d< -27||d>43||IsBridge(x,z,4))return false;
   return NorthTerrain(x,z)<SiteY(4)-1.05f;
  }
  public static float Ground(int r,float x,float z,bool bridgeReady,bool bridgeCut){
   if(float.IsNaN(x)||float.IsNaN(z))return float.NaN;
   float gx=OriginX(r)+x,gz=OriginZ(r)+z;
   if(r==0)return IsRidge(gx,gz)?Ridge(gx,gz):float.NaN;
   if(r==6)return float.NaN;
   if(!IsNorth(gx,gz))return float.NaN;
   if(IsBridge(gx,gz,3))return 0;
   if(IsBridge(gx,gz,4))return LakeDeck(z,bridgeReady,bridgeCut);
   return NorthTerrain(gx,gz)-SiteY(r);
  }
  // Broad coastal road / hills, physically joined to the valley and old station ridge.
  public static float OuterCenter(float z){
   if(z<CoastJoin)return L(-42,OuterCenterLegacy(z),Smooth((z-ValleyStart)/(CoastJoin-ValleyStart)));
   if(z>11000)return L(-670,-455,Smooth((z-11000)/484));
   return OuterCenterLegacy(z);
  }
  public static float OuterWidth(float z)=>L(39,OuterHalf,Smooth((z-OuterStart)/180))*L(1,.62f,Smooth((z-11300)/184));
  public static bool IsOuter(float x,float z)=>z>=OuterStart&&z<=OuterEnd&&Math.Abs(x-OuterCenter(z))<=OuterWidth(z);
  public static float ValleyOld(float x,float z){
   float v=z-ValleyOrigin;return .03f+3.1f*Smooth((v-116)/22)+Math.Max(0,Math.Abs(x)-19)*(.18f+.12f*(float)Math.Sin(v*.13f+x*.14f))+Math.Max(0,v-183)*.13f+Math.Max(0,-v-8)*.42f;
  }
  public static float OuterRaw(float x,float z){
   float center=OuterCenter(z),u=x-center;
   float h=9+3.6f*(float)Math.Sin(z*.0034)+2.1f*(float)Math.Cos(z*.0076)+1.5f*(float)Math.Sin(u*.042+z*.003);
   h+=4.6f*Smooth((Math.Abs(u)-22)/68);
   h=L(ValleyOld(Math.Clamp(x,-66,66),ValleyStart),h,Smooth((z-ValleyStart)/100));
   h=L(h,Ridge(x,11484),Smooth((z-11384)/100));
   return h;
  }
  public static float OuterHeight(float x,float z)=>OuterRaw(x,z);
  public static bool IsValleyLink(float x,float z)=>z>=ValleyStart&&z<=ValleyEnd&&Math.Abs(x)<=90;
  public static float ValleyLink(float x,float z){
   float t=Smooth((z-ValleyStart)/(ValleyEnd-ValleyStart));
   // The last row shares its heights with the first strip of the waterfall mesh.
   float u=z-ValleyStart;
   float h=L(ValleyOld(x,ValleyStart),ValleyEndHeight,t);
   float ripple=(float)Math.Sin(Math.PI*t);
   h+=ripple*(3.4f*(float)Math.Sin(u*.028)+.8f*(float)Math.Sin(x*.086+u*.033));
   h+=ripple*Smooth((Math.Abs(x)-25)/55)*(5+2*(float)Math.Cos(x*.08+u*.02));
   if(z<ValleyEnd-58||!Profile.Ready)return h;
   float seam=Profile.Height(Math.Clamp(x,-63.85f,63.85f),0);
   if(float.IsNaN(seam))return h;
   return L(h,seam+Math.Max(0,Math.Abs(x)-64)*.19f,Smooth((z-ValleyEnd+58)/58));
  }
  public static bool IsSouth(float x,float z)=>z>=ValleyStart&&z<=CoastJoin&&x>=-820&&x<=90;
  public static float SouthRaw(float x,float z){
   if(x>=-90)return ValleyLink(x,z);
   float left=OuterRaw(x,z),right=ValleyLink(-90,z);
   return L(left,right,Smooth((x+450)/360));
  }
  public static float SouthTerrain(float x,float z)=>GridHeight(x,z,-820,ValleyStart,2,SouthRaw);
  public static bool Applies(float x,float z)=>WorldReady&&(IsNorth(x,z)||IsRidge(x,z)||IsSouth(x,z)||IsOuter(x,z)||IsValleyLink(x,z));
  public static float Height(float x,float z){
   if(IsNorth(x,z))return NorthGround(x,z);
   if(IsRidge(x,z))return Ridge(x,z);
   if(IsSouth(x,z))return SouthTerrain(x,z);
   if(IsValleyLink(x,z))return GridHeight(x,z,-90,CoastJoin,2,ValleyLink);
   if(IsOuter(x,z))return OuterHeight(x,z);
   return float.NaN;
  }
  public static int Area(float x,float z){
   if(z<900)return 6;
   int best=0;float dist=float.MaxValue;
   for(int i=0;i<6;i++){
    float a=x-OriginX(i),b=z-OriginZ(i),r=a*a+b*b;
    if(r<dist){dist=r;best=i;}
   }
   return best;
  }
  // Route assistance only. All remaining terrain is free to explore; no mandatory checkpoint collisions.
  public struct Waypoint {
   public float x,z;public Waypoint(float x,float z){this.x=x;this.z=z;}
  }
  public static readonly Waypoint[] NorthRoad={
   new Waypoint(2,11490),new Waypoint(2,11500),new Waypoint(6,11500),new Waypoint(32,11500),new Waypoint(22,11526),new Waypoint(36,11620),new Waypoint(68,11750),new Waypoint(100,11865),
   new Waypoint(100,11934),new Waypoint(100,11960),new Waypoint(96,11982),new Waypoint(96,12000),new Waypoint(110,12010),
   new Waypoint(165,12040),new Waypoint(230,12060),new Waypoint(230,12101),new Waypoint(230,12130),
   new Waypoint(290,12165),new Waypoint(350,12208),new Waypoint(350,12230),new Waypoint(350,12245),new Waypoint(350,12261),new Waypoint(350,12279),
   new Waypoint(425,12314),new Waypoint(530,12350),new Waypoint(530,12370),new Waypoint(530,12384),
   new Waypoint(530,12353),new Waypoint(578,12353),new Waypoint(620,12430),new Waypoint(685,12513),new Waypoint(685,12550)
  };
  static float Dist(Waypoint p,float x,float z)=>(p.x-x)*(p.x-x)+(p.z-z)*(p.z-z);
  public static Waypoint NorthGuide(float x,float z,float gx,float gz){
   float dx=gx-x,dz=gz-z;if(dx*dx+dz*dz<32*32)return new Waypoint(gx,gz);
   int a=0,b=0;float aa=float.MaxValue,bb=float.MaxValue;
   for(int i=0;i<NorthRoad.Length;i++){
    float p=Dist(NorthRoad[i],x,z),q=Dist(NorthRoad[i],gx,gz);
    if(p<aa){aa=p;a=i;}if(q<bb){bb=q;b=i;}
   }
   if(a==b)return new Waypoint(gx,gz);
   if(aa>27*27)return NorthRoad[a];
   return NorthRoad[a+Math.Sign(b-a)];
  }
 }
}

