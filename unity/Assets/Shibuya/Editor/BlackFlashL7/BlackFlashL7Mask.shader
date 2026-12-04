Shader "Hidden/JJK/BlackFlashL7Mask" {
 Properties {_Color("표면 색",Color)=(.002,.001,.003,1) _Mask("마스크 모드",Float)=0}
 SubShader {Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest"}
 Pass {Tags {"LightMode"="SRPDefaultUnlit"} Cull Off ZWrite On ZTest LEqual
 HLSLPROGRAM
 #pragma vertex Vert
 #pragma fragment Frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _Color;float _Erode,_Tear,_Seed,_Mask,_PairId,_Aggressive,_Fixture,_TipSplit;float _SetId,_L7,_Cut1,_Cut2,_Gap;
 CBUFFER_END
 struct A{float4 p:POSITION;float2 uv:TEXCOORD0;float4 c:COLOR;};
 struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float4 c:TEXCOORD1;float depth:TEXCOORD2;};
 V Vert(A a){V o;o.p=TransformObjectToHClip(a.p.xyz);o.uv=a.uv;o.c=a.c;o.depth=-TransformWorldToView(TransformObjectToWorld(a.p.xyz)).z/20;return o;}
 float Hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
 half4 Frag(V i):SV_Target {
  if(_Fixture<.5){
   float u=i.uv.x;
   float seam=min(abs(i.uv.y-(.25+.04*sin(u*21+_Seed))),abs(i.uv.y-(.75+.04*cos(u*17+_Seed))));
   float slit=seam-.055*_Tear*smoothstep(.32,.45,u)*(1-smoothstep(.82,.94,u));
   float fork=abs(i.c.b*2-1)-(.27+.12*_Tear)*_TipSplit*smoothstep(.58,.82,u);
   float gap=abs(u-(.58+.025*sin(_Seed)))-.032*_Tear;
   float remain=saturate(i.c.r)+.10-_Erode*(.7+.6*u);
   float broken=.45+.5*Hash(float2(floor(u*8),_Seed))-_Erode*.98;
   if(_Aggressive>.001){
    // Two transverse seams expose the displaced sections of ViolentTear.
    float gaps=min(abs(u-.325),abs(u-.665))-.045*_Tear*_Aggressive;
    gap=min(gap,gaps);fork-=.10*_Aggressive*_Tear*smoothstep(.45,.9,u);
    remain-=_Aggressive*_Erode*.14*smoothstep(.3,.85,u);
   }
   clip(min(fork,min(gap,min(slit,min(remain,broken)))));
  }
  if(_L7>.5)clip(min(abs(i.uv.x-_Cut1),abs(i.uv.x-_Cut2))-_Gap);
  // Separate premultiplied depths survive filtering at Pair/occluder boundaries.
  // G=-1 encodes occluder coverage; A encodes its depth. Pair B is depth*coverage.
  if(_Mask>1.5)return float4(0,-1,0,i.depth);
  return _Mask>.5?float4(1,_SetId,i.depth,0):_Color;
 }
 ENDHLSL
 }}}
