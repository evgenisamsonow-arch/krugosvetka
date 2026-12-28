Shader "Eteria/Sigil" {
 Properties {
 _Tint("Colour",Color)=(.18,.81,1,1)
 _Bubble("Dome",Float)=0
 _Power("Intensity",Float)=1
 }
 SubShader {
 Tags {"Queue"="Transparent+8" "RenderType"="Transparent" "IgnoreProjector"="True"}
 Pass {
 Cull Off ZWrite Off Blend SrcAlpha One
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 struct MeshInput { float4 pos:POSITION;float3 normal:NORMAL;float2 uv:TEXCOORD0; };
 struct Interp { float4 pos:SV_POSITION;float3 normal:TEXCOORD0;float3 eye:TEXCOORD1;float2 uv:TEXCOORD2;float3 objectPos:TEXCOORD3; };
 float4 _Tint;float _Bubble,_Power;
 Interp vert(MeshInput i){
  Interp o;
  o.pos=UnityObjectToClipPos(i.pos);o.objectPos=i.pos.xyz;
  o.normal=UnityObjectToWorldNormal(i.normal);
  o.eye=UnityWorldSpaceViewDir(i.pos);o.uv=i.uv;return o;
 }
 float band(float value,float w){
  float a=max(.0005,fwidth(value)*.8);
  return 1-smoothstep(w-a,w+a,abs(value));
 }
 half4 frag(Interp i):SV_Target{
  float t=_Time.y;
  float light=0;
  if(_Bubble>.5){
   float edge=1-abs(dot(normalize(i.eye),normalize(i.normal)));
   float3 p=normalize(i.objectPos);
   float a=atan2(p.x,p.z);
   float lat=asin(clamp(p.y,-1,1));
   float2 hex=float2(a*2.865,lat*2.865);
   float2 stepSize=float2(1,1.73205);
   float2 A=frac(hex/stepSize)*stepSize-.5*stepSize;
   float2 B=frac((hex+.5*stepSize)/stepSize)*stepSize-.5*stepSize;
   float2 rel=abs(dot(A,A)<dot(B,B)?A:B);
   float grid=band(max(rel.x,dot(rel,float2(.5,.866025)))-.5,.009);
   float sweep=pow(saturate(.5+.5*sin(6*p.y-2*t)),5);
   light=.025+.59*pow(edge,2.7)+grid*(.055+.23*sweep)+.14*band(p.y-.34*sin(a*3+t),.006);
  }else{
   float2 p=i.uv*2-1;
   float r=length(p),a=atan2(p.y,p.x);
   float spin=a+t*.11;
   float sector=frac(spin*1.90986+.5)-.5;
   float ticks=band(sin(36*spin),.14)*step(.765,r)*step(r,.839);
   float diamond=band(abs(sector)*.23+abs(r-.895)-.058,.005);
   float star=band(r*cos((frac(a*.477465+.5)-.5)*2.094395)-.363,.004);
   float reverse=band(r*cos((frac(a*.477465)-.5)*2.094395)-.363,.004);
   light=band(r-.96,.006)+.48*band(r-.941,.002)+band(r-.845,.005)+.54*ticks+.92*diamond
      +.69*band(r-.741,.003)+.8*band(r-.36,.006)+.67*max(star,reverse)+.28*band(r-.28,.006);
   light+=.15*exp(-abs(r-.85)*37)+.06*saturate(1-r);
  }
  return half4(_Tint.rgb,saturate(light*_Power));
 }
 ENDCG
 }
 }
}
