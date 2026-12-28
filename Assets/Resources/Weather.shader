Shader "Eteria/Weather" {
 Properties { _Kind("Type",Float)=0 _Weight("Strength",Float)=0 }
 SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
 Pass {
 ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float _Kind,_Weight;
 struct v2f{ float4 pos:SV_POSITION; float2 uv:TEXCOORD0;float4 col:COLOR0; };
 v2f vert(float4 vertex:POSITION, float2 uv:TEXCOORD0,float4 rnd:COLOR){
  v2f o;
  float t=_Time.y;
  float3 p=vertex.xyz;
  float3 basePos=mul(unity_ObjectToWorld,float4(0,0,0,1)).xyz;
  float3 right=UNITY_MATRIX_V[0].xyz,up=UNITY_MATRIX_V[1].xyz;
  float2 q=2*uv-1;
  float k=rnd.r;
  if(_Kind<.5){
   p.x+=t*1.2;
   p.xz=frac((p.xz-basePos.xz)/24+.5)*24-12+basePos.xz;
   p.y=frac(rnd.g-t*(.79+.28*k))*14+basePos.y;
   p+=float3(-.016,.18+.11*k,0)*q.y+right*q.x*(.006+.006*k);
   o.col=float4(.77,.88,.98,.34*_Weight);
  }else if(_Kind<1.5){
   p.xz=frac((p.xz-basePos.xz)/15+.5)*15-7.5+basePos.xz;
   p.y=basePos.y+.022;
   float age=frac(t*1.5+rnd.b);
   p.xz+=q*(.03+age*.12);
   o.col=float4(.67,.83,1,.32*(1-age)*_Weight);
  }else{
   p.xz=frac((p.xz-basePos.xz)/36+.5)*36-18+basePos.xz;
   p.y=basePos.y+.45+3.5*rnd.g;
   p+=.47*float3(sin(t*.5+42*k),cos(.66*t+62*k),cos(t*.44+14*k));
   p+=(right*q.x+up*q.y)*(.055+.041*rnd.g);
   o.col=float4(lerp(float3(.29,.96,1),float3(1,.83,.38),step(.55,k)),_Weight*(.6+.39*sin(t*1.15+37*k)));
  }
  float d=distance(p,_WorldSpaceCameraPos);
  o.col.a*=smoothstep(.9,2.8,d)*(1-smoothstep(8,18,d))*step(rnd.a,_Weight);
  o.pos=UnityWorldToClipPos(p);o.uv=q;return o;
 }
 half4 frag(v2f i):SV_Target{
  float d=length(i.uv);
  half a=saturate(1-d);
  if(_Kind>.5)a=(_Kind<1.5)?saturate(1-abs(d-.84)*13):saturate(pow(a,4)*1.8+smoothstep(.87,.99,a));
  return half4(i.col.rgb,i.col.a*a);
 }
 ENDCG
 }
 }
}
