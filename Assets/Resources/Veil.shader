Shader "Eteria/Veil" {
 Properties { _Break("Open",Range(0,1))=0 _Clock("Time",Float)=0 }
 SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" "DisableBatching"="True" }
 Pass {
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float _Break,_Clock;
 struct Through {float4 pos:SV_POSITION;float2 p:TEXCOORD0;};
 Through vert(float4 p:POSITION){
  Through o;o.pos=UnityObjectToClipPos(p);
  o.p=mul(unity_ObjectToWorld,p).xy-mul(unity_ObjectToWorld,float4(0,0,0,1)).xy;return o;
 }
 half4 frag(Through i):SV_Target{
  float2 p=i.p;
  float t=_Clock+.7*_Time.y;
  float w=sin(31*p.y+sin(6*p.x+2*t)+2*t)+.52*sin(15*p.x+17*p.y-3*t);
  float v=abs(p.x)+.044*w-1.57*_Break;
  float r=length(p);
  float rim=exp(-46*abs(v))*smoothstep(0,.14,_Break);
  float3 c=float3(.39,.45,.52)+.074*w+.059*sin(58*r+3*t);
  c+=float3(.23,.82,1)*(rim+pow(saturate(r*.77),12));
  return half4(c,smoothstep(-.17,.005,v));
 }
 ENDCG
 }
 }
}
