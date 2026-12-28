Shader "Eteria/RuneInk" {
 Properties { _Gain ("Intensity",Float)=1 }
 SubShader {
 Tags {"RenderType"="Transparent" "Queue"="Transparent+22" "IgnoreProjector"="True" "DisableBatching"="True"}
 Pass {
  Cull Off ZWrite Off ZTest LEqual Blend One OneMinusSrcAlpha ColorMask RGB
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma target 3.0
  #include "UnityCG.cginc"
  float _Gain;
  struct InputMark {float4 pos:POSITION;float4 tint:COLOR;float2 uv:TEXCOORD0;};
  struct PixelMark {float4 pos:SV_POSITION;float4 tint:TEXCOORD1;float2 uv:TEXCOORD0;};
  PixelMark vert(InputMark v){
   PixelMark o;
   o.pos=UnityObjectToClipPos(v.pos);
   o.tint=v.tint;
   o.tint.a*=_Gain*smoothstep(.16,.53,distance(v.pos.xyz,_WorldSpaceCameraPos.xyz));
   o.uv=v.uv;
   return o;
  }
  half4 frag(PixelMark i):SV_Target{
   float3 rgb=i.tint.rgb;
   if(i.uv.y>3.5){
    float d=length(float2(i.uv.x,2*(i.uv.y-4.5)));
    float a=(1-smoothstep(.42,1,d))*min(1,i.tint.a);
    return half4(a*(rgb+float3(.14,.02,.24)*smoothstep(.37,1,d)),a);
   }
   if(i.uv.y>2.5)return half4(rgb*i.tint.a,saturate(i.tint.a*2.2));
   if(i.uv.y<1.5){
    float d=dot(i.uv,i.uv);
    rgb*=exp2(-6.7*d)*saturate(2-2*d);
   }else if(i.uv.y<2.5){
    float d=abs(i.uv.x);
    float aa=min(.45,.56*fwidth(i.uv.x));
    float core=1-smoothstep(.115-aa,.245+aa,d);
    float halo=.49*exp2(-6*d*d)*saturate(2-2*d);
    rgb=lerp(rgb,float3(.94,.987,1),.41)*core+rgb*halo;
   }
   return half4(rgb*i.tint.a,0);
  }
  ENDCG
 }
 }
 FallBack Off
}
