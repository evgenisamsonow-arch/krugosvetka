Shader "Eteria/HuraRiftVolume" {
 Properties { _Age("Age",Float)=0 _Power("Energy",Range(0,2))=1 _Rift("Rift",Range(0,1))=1 }
 SubShader {
 Tags {"Queue"="Transparent+12" "RenderType"="Transparent" "IgnoreProjector"="True"}
 Cull Front ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma target 4.0
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float _Age,_Power,_Rift;
 struct v2f { float4 pos:SV_POSITION; float3 local:TEXCOORD0; };
 v2f vert(appdata_base a){v2f o;o.pos=UnityObjectToClipPos(a.vertex);o.local=a.vertex.xyz;return o;}
 float hash(float3 p){p=frac(p*.3183099+float3(.1,.2,.3));p*=17.;return frac(p.x*p.y*p.z*(p.x+p.y+p.z));}
 float noise3(float3 x){float3 i=floor(x),f=frac(x);f=f*f*(3.-2.*f);
 return lerp(lerp(lerp(hash(i),hash(i+float3(1,0,0)),f.x),lerp(hash(i+float3(0,1,0)),hash(i+float3(1,1,0)),f.x),f.y),lerp(lerp(hash(i+float3(0,0,1)),hash(i+float3(1,0,1)),f.x),lerp(hash(i+float3(0,1,1)),hash(i+1),f.x),f.y),f.z);}
 float fbm(float3 x){return noise3(x)*.56+noise3(x*2.03+13.7)*.29+noise3(x*4.17-8.3)*.15;}
 fixed4 frag(v2f i):SV_Target{
  float3 eye=mul(unity_WorldToObject,float4(_WorldSpaceCameraPos,1)).xyz;
  float3 dir=normalize(i.local-eye+1e-7);
  float3 inv=sign(dir)/max(abs(dir),1e-5);
  float3 t0=(-.5-eye)*inv,t1=(.5-eye)*inv;
  float3 mn=min(t0,t1),mx=max(t0,t1);
  float lo=max(0,max(mn.x,max(mn.y,mn.z))),hi=min(mx.x,min(mx.y,mx.z));
  clip(hi-lo-.00001);
  float step=(hi-lo)/28.;float4 acc=0;
  [loop] for(int k=0;k<28;k++){
   float3 q=(eye+dir*(lo+(k+.5)*step))*2.;
   float ang=atan2(q.y,q.x+.00001);
   float radius=length(q.xy+float2(.035*sin(q.y*6.+_Age*1.2),.018*sin(q.x*12.)));
   float jag=.78+.065*sin(ang*7.+_Age*2.7)+.045*sin(ang*17.-_Age*1.1)+.07*(noise3(float3(q.xy*6.,_Age*.7))-.5);
   float shape=length(float3(q.xy,q.z*lerp(1.,2.3,_Rift)));
   float ring=exp(-pow((radius-jag)*10.,2.))*saturate(1.-abs(q.z)*1.65);
   float mask=saturate((1.02-shape)*7.);
   float3 curl=float3(q.x*cos(q.z*3.+_Age*.5)-q.y*sin(q.z*3.+_Age*.5),q.x*sin(q.z*3.+_Age*.5)+q.y*cos(q.z*3.+_Age*.5),q.z+_Age*.24);
   float cloud=fbm(curl*4.6+float3(_Age*.17,-_Age*.11,_Age*.12));
   float wisps=smoothstep(.39,.72,cloud);
   float abyss=smoothstep(jag+.02,jag-.18,radius)*mask;
   float streak=pow(saturate(noise3(float3(ang*6.,q.z*11.,_Age*3.2))),9.);
   float core=lerp(mask*.7,abyss*.9,_Rift);
   float density=(core*1.55+ring*.65+wisps*mask*.72)*_Power;
   float alpha=saturate(density*step*4.6);
   float3 col=float3(.007,.001,.014)+float3(.06,.004,.22)*wisps*mask*(.9+_Power*.5);
   col+=ring*(float3(.48,.025,1.28)*(.35+wisps*1.1)+float3(2.8,2.7,3.4)*(.14+streak*3.));
   col+=float3(.055,.004,.16)*cloud*core;
   acc.rgb+=(1.-acc.a)*col*alpha;acc.a+=(1.-acc.a)*alpha;
   if(acc.a>.985)break;
  }
  clip(acc.a-.008);return float4(acc.rgb/max(acc.a,.001),acc.a);
 }
 ENDCG
 }
 }
 Fallback Off
}