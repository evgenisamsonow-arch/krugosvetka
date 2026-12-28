Shader "Eteria/NorthernWater" {
 Properties{_Color("Water",Color)=(.24,.48,.57,.52)}
 SubShader{Tags{"Queue"="Transparent+5" "RenderType"="Transparent"} Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass{CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float4 _Color;
 struct v {float4 p:SV_POSITION;float3 w:TEXCOORD0; UNITY_FOG_COORDS(1)};
 v vert(appdata_base a){v o;o.p=UnityObjectToClipPos(a.vertex);o.w=mul(unity_ObjectToWorld,a.vertex).xyz;UNITY_TRANSFER_FOG(o,o.p);return o;}
 fixed4 frag(v i):SV_Target{
 float3 dir=normalize(_WorldSpaceCameraPos-i.w);
 float a=sin(i.w.x*2.15+i.w.z*.81+_Time.y*1.31);
 float b=sin(i.w.z*2.7-i.w.x*.68-_Time.y*1.64);
 float3 n=normalize(float3(a*.035,1.,b*.048));float fres=pow(1-saturate(abs(dot(dir,n))),4.0);
 float3 ref=reflect(-dir,n);float3 sky=lerp(float3(.36,.48,.58),float3(.83,.91,.96),saturate(ref.y+.45));
 float caustic=pow(saturate(.5+.5*sin(i.w.x*3.17+i.w.z*4.31+a*2.2+b*1.7)*sin(i.w.x*1.49-i.w.z*2.11+b)),9.)*.035;
 float spec=pow(saturate(dot(ref,normalize(float3(.4,.8,-.35)))),110.)*.46;
 float3 col=lerp(_Color.rgb*.67,sky,fres*.78)+caustic+spec;
 float4 c=float4(col,saturate(_Color.a+.23*fres));UNITY_APPLY_FOG(i.fogCoord,c);return c;
 }
 ENDCG}
 }Fallback Off
}