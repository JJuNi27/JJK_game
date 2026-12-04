Shader "Hidden/JJK/BlackFlashSpatialGlow" {
 Properties {_MainTex("입력",2D)="black"{} _Visibility("가시 영역·깊이",2D)="black"{} _Glow("확산된 후광",2D)="black"{}}
 SubShader {Cull Off ZWrite Off ZTest Always
 CGINCLUDE
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Visibility,_Glow;float4 _MainTex_TexelSize,_Red;
 float _Radius,_Falloff,_Local,_Strength,_Age,_OnlyGlow,_Enabled;
 float4 Blur(v2f_img i,float2 axis,bool first) {
   float sum=0,weights=0,depth=1000;
   [unroll]for(int k=-6;k<=6;k++) {
     float u=k/6.0;float2 uv=i.uv+axis*u*_Radius*_MainTex_TexelSize.xy;
     float inside=step(0,uv.x)*step(uv.x,1)*step(0,uv.y)*step(uv.y,1);
     float4 m=tex2D(_MainTex,uv);float weight=exp(-u*u*_Falloff*_Falloff*.5);
     float energy=m.r;
     if(first){float id=m.g/max(m.r,.0001);energy*=1+_Local*(.5+.5*sin(id*13.0+_Age*35));}
     sum+=energy*weight*inside;weights+=weight;
     if(m.r>.001&&inside>.5)depth=min(depth,first?m.b/max(m.r,.0001):m.g);
   }
   return float4(sum/max(.001,weights),depth,0,1);
 }
 float4 Horizontal(v2f_img i):SV_Target{return Blur(i,float2(1,0),true);}
 float4 Vertical(v2f_img i):SV_Target{return Blur(i,float2(0,1),false);}
 float4 Composite(v2f_img i):SV_Target {
   float4 m=tex2D(_Visibility,i.uv),g=tex2D(_Glow,i.uv);float amount=g.r*_Strength*_Enabled;
   // Never paint the black union or a foreground participant. Min source depth is
   // propagated separately from blur intensity, not averaged across empty pixels.
   float occluder=max(0,-m.g),depth=m.a/max(.0001,occluder);
   if(m.r>.001||(occluder>.001&&depth<g.g-.001))amount=0;
   float glow=1-exp(-max(0,amount)*1.6);float3 base=tex2D(_MainTex,i.uv).rgb;
   if(_OnlyGlow>.5)return float4(_Red.rgb*glow,1);
   return float4(base+_Red.rgb*glow,1);
 }
 ENDCG
 Pass {CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment Horizontal
 ENDCG}
 Pass {CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment Vertical
 ENDCG}
 Pass {CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment Composite
 ENDCG}
 }
}
