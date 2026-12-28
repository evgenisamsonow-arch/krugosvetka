Shader "Eteria/BlackWater"{
 Properties{_Color("Tint",Color)=(1,1,1,1) _MainTex("Water",2D)="white"{}}
 SubShader{
 Tags{"Queue"="Transparent" "RenderType"="Transparent"}
 Pass{
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct Pixel{float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;float3 pos:TEXCOORD1;};
 Pixel vert(float4 p:POSITION,float2 uv:TEXCOORD0){
  Pixel o;o.vertex=UnityObjectToClipPos(p);o.pos=mul(unity_ObjectToWorld,p).xyz;o.uv=uv;return o;
 }
 sampler2D _MainTex;
 half4 frag(Pixel i):SV_Target{
  float2 q=i.uv;
  float t=_Time.y;
  float a=tex2D(_MainTex,q*float2(1.92,.36)+float2(.024*t,t*1.24)).g;
  float b=tex2D(_MainTex,q*float2(4.26,.62)+float2(.123*a,t*2.71)).r;
  float c=tex2D(_MainTex,q*float2(9.7,.18)+float2(.04*b,t*1.5)).g;
  float rim=smoothstep(.28,.82,2*a*b+c*.72);
  float d=distance(_WorldSpaceCameraPos,i.pos);
  float mist=1-smoothstep(58,69,i.pos.y+2*b);
  float3 rgb=float3(.021,.035,.059)+float3(.45,.53,.64)*rim+float3(.085,.06,.114)*b+.38*mist;
  return half4(rgb,(.54+.38*a)*smoothstep(.35,1.26,d));
 }
 ENDCG
 }
 }
}
