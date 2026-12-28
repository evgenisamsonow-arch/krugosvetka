Shader "Hidden/Eteria/HuraBloom" {
 Properties {_MainTex("Source",2D)="white"{} _BloomTex("Bloom",2D)="black"{} _Gain("Gain",Float)=.35}
 SubShader{Cull Off ZWrite Off ZTest Always
 Pass{CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;float4 _MainTex_TexelSize;
 fixed4 frag(v2f_img i):SV_Target{float3 a=tex2D(_MainTex,i.uv).rgb;float lum=max(a.r,max(a.g,a.b));return float4(a*saturate((lum-.82)*1.6),1);}
 ENDCG}
 Pass{CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;float4 _MainTex_TexelSize;float2 _BlurDir;
 fixed4 frag(v2f_img i):SV_Target{float2 d=_BlurDir*_MainTex_TexelSize.xy;float3 c=.227*tex2D(_MainTex,i.uv).rgb;
 c+=.316*(tex2D(_MainTex,i.uv+d*1.384).rgb+tex2D(_MainTex,i.uv-d*1.384).rgb);
 c+=.070*(tex2D(_MainTex,i.uv+d*3.23).rgb+tex2D(_MainTex,i.uv-d*3.23).rgb);return float4(c,1);}
 ENDCG}
 Pass{CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex,_BloomTex;float _Gain;
 fixed4 frag(v2f_img i):SV_Target{float3 a=tex2D(_MainTex,i.uv).rgb+_Gain*tex2D(_BloomTex,i.uv).rgb;return float4(saturate(a),1);}
 ENDCG}
 }
 Fallback Off
}