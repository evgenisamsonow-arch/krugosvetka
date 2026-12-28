Shader "Eteria/Pigment" {
 Properties {
 _MainTex("Surface",2D)="white"{}
 _Surface("Normal RGB",2D)="bump"{}
 _Color("Tint",Color)=(1,1,1,1)
 _Glow("Glow",Float)=0
 _Smoothness("Smoothness",Range(0,1))=.2
 _Metal("Metal",Range(0,1))=0
 _Relief("Depth",Float)=0
 _Water("Current",Float)=0
 _Strata("Terrain",Float)=0
 _Grass("Steppe",Float)=0
 _Meadow("Meadow",Float)=0
 _Foliage("Cutout",Float)=0
 _Cloth("Cape",Float)=0
 _Trim("Craft",Float)=0
 _Paving("Wet surface",Float)=0
 _Patina("Weathering",Float)=0
 }
 SubShader {
 Tags { "RenderType"="Opaque" "Queue"="Geometry" }
 Cull Off ZWrite On
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows addshadow vertex:wind
 #pragma target 3.5
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Surface;
 float4 _Color, _Day, _FeetA, _FeetB, _FeetC;
 half _Strata,_Grass,_Meadow,_Still,_Flatten;
 half _Cloth,_Trim,_Paving,_Rain,_Night,_Glow,_Metal,_Smoothness,_Water,_Relief,_Foliage,_Patina,_Dusk;
 struct Input {float2 uv_MainTex; float4 color:COLOR; float3 worldPos; float3 viewDir;};
 void wind(inout appdata_full v){
  if(_Cloth>.5 && v.vertex.z<-.16 && v.vertex.y<.98){
   float weight=saturate((.98-v.vertex.y)*2.8);
   v.vertex.z+=weight*.036*sin(3.1*_Time.y+6*v.vertex.x);
   v.vertex.x+=weight*.016*cos(4*_Time.y+4*v.vertex.y);
  }
  if(_Grass>.5){
   float3 wp=mul(unity_ObjectToWorld,v.vertex).xyz;
   v.vertex.x+=.22*max(0,v.vertex.y)*sin(wp.x*.46+wp.z*.68+_Time.y*2.47);
  }
  if(_Meadow>.5){
   float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
   float ground=3.1*smoothstep(1116,1138,p.z);
   float h=max(0,p.y-ground);
   float2 radial=p.xz-float2(0,1144);
   float press=(1-smoothstep(5,10,length(radial)))*_Flatten;
   float wave=sin(p.x*.51+p.z*.78+_Time.y*2.32)+.24*sin(p.z*2.42+_Time.y*3.94);
   v.vertex.x+=.18*h*(1-_Still)*wave;
   v.vertex.xz+=press*h*radial/max(.1,length(radial));
   v.vertex.y-=.89*press*h;
  }
  if(_Foliage>.5){
   float3 q=mul(unity_ObjectToWorld,v.vertex).xyz;
   v.vertex.x+=.042*sin(dot(q.xz,float2(.48,.29))+_Time.y*1.72)*saturate(v.vertex.y*1.6);
  }
 }
 half contact(float3 p,float3 foot){
  float3 d=(p-foot)*float3(1.7,3.7,1.45);
  return saturate(1-dot(d,d));
 }
 void surf(Input IN,inout SurfaceOutputStandard o){
  float2 uv=IN.uv_MainTex;
  half4 baseTex=tex2D(_MainTex,uv);
  if(_Foliage>.5)clip(baseTex.a-.39);
  half3 pigment=sqrt(saturate(IN.color.rgb))*_Color.rgb;
  half3 rgb=pigment*lerp(1,baseTex.rgb,.67);
  o.Normal=half3(0,0,1);
  half wear=1;
  if(_Relief>0){
   half3 normalMap=tex2D(_Surface,uv).rgb;
   // Packed OpenGL normals are imported as linear RGB.
   o.Normal=normalize(lerp(half3(0,0,1),normalMap*2-1,_Relief));
   half3 farTex=tex2D(_MainTex,uv*.247+float2(.3,.12)).rgb;
   rgb=lerp(pigment,baseTex.rgb,.79)*(.84+.45*farTex);
   half shadow=max(contact(IN.worldPos,_FeetA.xyz),max(contact(IN.worldPos,_FeetB.xyz),contact(IN.worldPos,_FeetC.xyz)));
   rgb*=1-.56*shadow*shadow;
  }
  if(_Patina>.5){
   float2 st=(IN.worldPos.xz+IN.worldPos.y*float2(.41,1.2))*.9;
   half3 grain=tex2D(_MainTex,st).rgb;
   wear=saturate(.54+grain.g);
   rgb=pigment*(.62+.81*grain);
   if(_Patina>1.5){
    half pits=tex2D(_MainTex,st*3.31).r;
    half rust=smoothstep(.32,.48,grain.r*.68+pits*.57);
    rgb=lerp(rgb,half3(.32,.129,.066)*(.63+pits),rust*.68);
    wear*=1-.63*rust;
   }
  }
  if(_Trim>0){
   float2 weave=uv*float2(2.2,1.35);
   half3 nm=tex2D(_Surface,weave).rgb*2-1;
   o.Normal=normalize(half3(nm.xy*_Trim,1));
   rgb=pigment*(.96+.13*nm.g);
   wear=.89+.10*nm.z;
   if(_Strata>.5){
    float3 wp=IN.worldPos;
    float2 distant=wp.xz*.039+wp.y*float2(.071,.048);
    half3 grain=tex2D(_MainTex,distant).rgb;
    half shade=max(contact(wp,_FeetA.xyz),max(contact(wp,_FeetB.xyz),contact(wp,_FeetC.xyz)));
    rgb=pigment*(.56+.68*baseTex.rgb+.34*grain)*(.94+.14*nm.g)*(1-.54*shade);
    half shelf=(1-smoothstep(9,36,abs(wp.z-5204)));
    rgb*=1-.31*shelf;
    half burn=smoothstep(7105,7160,wp.z)*(1-smoothstep(7930,7990,wp.z));
    half soot=saturate(.7+grain.r-.42*baseTex.r);
    rgb=lerp(rgb,rgb*half3(.49,.45,.44)+.013*grain.b,burn*soot);
    wear+=shelf*1.86;
   }
  }
  half wet=0;
  if(_Paving>.5 && _Rain>.01){
   wet=_Rain*smoothstep(.22,.67,tex2D(_MainTex,uv*.16).r+.19);
   float2 ripple=IN.worldPos.xz*2.5;
   float2 cell=frac(ripple)-.5;
   half age=frac(_Time.y*1.8+dot(floor(ripple),float2(.759,.36)));
   half ring=saturate(1-abs(length(cell)-age*.45)*35)*(1-age);
   o.Normal=normalize(o.Normal+half3(cell*ring*.32*wet,0));
   rgb*=1-.24*wet;
  }
  o.Albedo=rgb*_Day.rgb;
  o.Smoothness=lerp(_Smoothness*wear,.83,wet);
  o.Metallic=_Metal;
  o.Emission=pigment*_Glow;
  if(wet>0){
   half edge=pow(1-saturate(dot(o.Normal,normalize(IN.viewDir))),3);
   o.Emission+=half3(.16,.25,.34)*wet*edge;
  }
  if(_Water>.5){
   float2 st=IN.worldPos.xz;
   float u=sin(st.x*1.43+st.y*3.2+_Time.y)+.51*sin(st.y*8.6+st.x*3-_Time.y*1.89);
   float v=cos(st.y*1.98-st.x*2+_Time.y*.91)+.26*sin(st.x*12.3+_Time.y);
   o.Normal=normalize(half3(u*.096,v*.16,1));
   half rim=pow(1-saturate(dot(o.Normal,normalize(IN.viewDir))),4);
   o.Albedo=half3(.056,.19,.21);
   o.Emission=lerp(half3(.25,.42,.55),half3(.9,.51,.29),_Dusk)*rim*.61;
  }
  o.Occlusion=.76+.24*baseTex.g;
  o.Alpha=1;
 }
 ENDCG
 }
 FallBack "Diffuse"
}
