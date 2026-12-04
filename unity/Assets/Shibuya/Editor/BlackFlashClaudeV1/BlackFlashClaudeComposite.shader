Shader "Hidden/JJK/BlackFlashClaudeComposite" {
 Properties {_MainTex("기준 합성",2D)="black"{} _Mine("CLAUDE 가시·깊이",2D)="black"{} _Shared("기존 공유 가시·깊이",2D)="black"{} _Vis("합성 가시영역",2D)="black"{} _Glow("발광",2D)="black"{}}
 CGINCLUDE
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Mine,_Shared,_Vis,_Glow;
 float4 _MainTex_TexelSize,_Vis_TexelSize,_Glow_TexelSize,_BlurDir;
 float4 _Black,_Rim,_GlowColor,_Impact;
 float _RimWidth,_GlowStrength,_BlurRadius,_Layer,_Negative,_Grade,_Radial,_UseShared;
 float Id(float4 m){return m.r>.001?floor(m.g/max(m.r,.0001)*8+.5):0;}
 float Depth(float4 m){return m.r>.001?m.b/max(m.r,.0001):m.g<-.001?m.a/max(.0001,-m.g):1000;}
 ENDCG
 SubShader {Cull Off ZWrite Off ZTest Always
 // 0: 공유 깊이와 비교한 CLAUDE-V1 가시영역. r=CLAUDE 검정, g=기존 검정(G 등), b=전체 검정
 Pass { CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 float4 frag(v2f_img i):SV_Target{
  float4 m=tex2D(_Mine,i.uv),s=tex2D(_Shared,i.uv);
  float useShared=_UseShared>.5?1:0;
  float sd=useShared>0?Depth(s):1000,md=m.r>.5?m.b/m.r:1000;
  float sid=useShared>0?Id(s):0;
  float mine=(m.r>.5&&md<=sd+.0005)?1:0;
  float other=(sid>=1&&sid<=2&&!(mine>0))?1:0;
  return float4(mine,other,max(mine,other),0);
 }
 ENDCG }
 // 1: 분리형 가우시안 발광 (가로/세로 공용)
 Pass { CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 float4 frag(v2f_img i):SV_Target{
  float sum=0,wsum=0;
  [unroll]for(int k=-12;k<=12;k++){
   float x=k/12.0;float w=exp(-x*x*3.2);
   float2 o=_BlurDir.xy*_BlurRadius*x;
   sum+=tex2D(_Vis,i.uv+o).r*w;wsum+=w;
  }
  return float4(sum/wsum,0,0,0);
 }
 ENDCG }
 // 2: 최종 합성 + 선택적 L0 화면 임팩트
 Pass { CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 float4 frag(v2f_img i):SV_Target{
  float4 v=tex2D(_Vis,i.uv);
  float3 base=0;
  if(_Radial>.0001){
   [unroll]for(int k=0;k<12;k++){float t=k/11.0;base+=tex2D(_MainTex,lerp(i.uv,_Impact.xy,t*_Radial)).rgb;}
   base/=12;
  } else base=tex2D(_MainTex,i.uv).rgb;
  float lum=dot(base,float3(.299,.587,.114));
  // L0 적색 화면: 배경 명도를 유지하며 붉게 물들인다. 검은 파열은 이후 그대로 덮는다.
  base=lerp(base,lum*float3(1.1,.08,.11)+float3(.04,0,.01),_Grade*(1-v.g));
  if(_Layer>.5&&_Layer<1.5)return float4(v.r>.5?_Black.rgb:float3(.62,.63,.66),1);
  float rim=0;
  if(v.b<.5){
   [unroll]for(int k=0;k<16;k++){
    float a=k*6.2831853/16;float2 d=float2(cos(a),sin(a))*_Vis_TexelSize.xy*_RimWidth;
    rim=max(rim,tex2D(_Vis,i.uv+d).r);
   }
  }
  float glow=tex2D(_Glow,i.uv).r;
  float3 halo=_GlowColor.rgb*(1-exp(-glow*_GlowStrength*3));
  if(_Layer>1.5&&_Layer<2.5)return float4(v.r>.5?_Black.rgb:float3(.62,.63,.66)+halo*(1-v.b),1);
  float3 c=base+halo*(1-v.b);
  c=lerp(c,_Rim.rgb,saturate(rim)*(1-v.b));
  c=lerp(c,_Black.rgb,v.r);
  // L0 네거티브: 흰 화면 위의 검은 잉크처럼 반전한다. 검은 파열(기존·신규)은 검정 유지.
  float3 neg=(1-lum)*.85+.15;
  neg=lerp(neg,0,v.b);
  c=lerp(c,neg,_Negative);
  return float4(c,1);
 }
 ENDCG }
 }}
