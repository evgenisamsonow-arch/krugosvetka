Shader "Eteria/HuraRiftBolt" { SubShader { Tags{"Queue"="Transparent+40" "RenderType"="Transparent"} Cull Off ZWrite Off Blend SrcAlpha One Pass { CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct a{float4 vertex:POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;};struct v{float4 p:SV_POSITION;float4 c:COLOR;float2 uv:TEXCOORD0;};
v vert(a i){v o;o.p=UnityObjectToClipPos(i.vertex);o.c=i.color;o.uv=i.uv;return o;}
fixed4 frag(v i):SV_Target {float edge=saturate(1-abs(i.uv.y*2-1));return float4(i.c.rgb*(.5+edge*1.8),i.c.a*edge);}
ENDCG } } Fallback Off }