Shader "Hidden/JJK/BlackFlashPairedV3Energy" {
 Properties {_MainTex("검정 장면",2D)="black"{} _Rim("현재 통합 외곽",2D)="black"{} _Prior("이전 시각 통합 외곽",2D)="black"{}}
 SubShader {Cull Off ZWrite Off ZTest Always
 Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Rim,_Prior;float4 _Rim_TexelSize,_Red;
 float _Age,_PriorAge,_LegacyG,_LegacyIrregular,_Base,_BrightnessVariation,_WidthVariation,_PulseStrength,_PulseInterval,_PulseDuration,_Boundary,_Layer;
 float N(float2 p){return .5+.5*sin(p.x*23.1+sin(p.y*17.7)*2.1);}
 float Alpha(float green,float2 uv,float age){float n=N(uv*8+floor(age*65)*.13);float g=_LegacyG*(1-_LegacyIrregular*.85+_LegacyIrregular*.85*n);return saturate((.24-green)/max(.01,.24-g));}
 float4 frag(v2f_img i):SV_Target {
  float2 uv=i.uv;float a=Alpha(tex2D(_Rim,uv).g,uv,_Age);
  // Support never exceeds V2's already union/depth-clipped exterior.
  if(a<.0001)return float4(_Layer>1.5?float3(.22,.24,.27):tex2D(_MainTex,uv).rgb,1);
  float prior=Alpha(tex2D(_Prior,uv).g,uv,_PriorAge);
  float field=N(uv*.65+float2(.21,-.44));
  float local=N(uv*1.7+float2(1.2,3.1));
  float phase=frac(_Age/max(.02,_PulseInterval)+field*.7);
  float d=min(abs(phase-.25),1-abs(phase-.25));
  float pulse=exp(-pow(d/max(.03,_PulseDuration/max(.02,_PulseInterval)*.55),2));
  float newEdge=saturate(a-prior);
  float exponent=lerp(.60,1.55,saturate(.5+(field-.5)*_WidthVariation*2));
  float coverage=max(a*.72,pow(a,exponent));
  float energy=_Base*(1+_BrightnessVariation*(field*1.4-.7));
  energy*=1+_PulseStrength*pulse*(.2+.8*local)+_Boundary*newEdge;
  // Preserve visible highlight hierarchy instead of clipping every HDR core to display red=1.
  energy=1-exp(-energy*1.25);
  float3 scene=_Layer>1.5?float3(.22,.24,.27):tex2D(_MainTex,uv).rgb;
  return float4(lerp(scene,_Red.rgb*energy,coverage),1);
 }
 ENDCG
 }}}
