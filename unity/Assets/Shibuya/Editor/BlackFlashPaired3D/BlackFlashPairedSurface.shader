Shader "Hidden/JJK/BlackFlashPairedSurface" {
 Properties { _Color("표면 색",Color)=(.002,.001,.003,1) _Mask("가시 식별 마스크",Float)=0 }
 SubShader { Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest"}
 Pass { Tags {"LightMode"="SRPDefaultUnlit"} Cull Off ZWrite On ZTest LEqual
 HLSLPROGRAM
 #pragma vertex Vert
 #pragma fragment Frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _Color; float _Erode,_Tear,_Seed,_Mask,_PairId;
 CBUFFER_END
 struct A {float4 p:POSITION;float2 uv:TEXCOORD0;float4 c:COLOR;};
 struct V {float4 p:SV_POSITION;float2 uv:TEXCOORD0;float4 c:TEXCOORD1;float depth:TEXCOORD2;};
 V Vert(A a){V o;o.p=TransformObjectToHClip(a.p.xyz);o.uv=a.uv;o.c=a.c;o.depth=-TransformWorldToView(TransformObjectToWorld(a.p.xyz)).z/20;return o;}
 float Hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
 half4 Frag(V i):SV_Target {
  float u=i.uv.x;
  // Large discontinuous cuts, not a red line authored through the core.
  float seam=min(abs(i.uv.y-(.25+.04*sin(u*21+_Seed))),abs(i.uv.y-(.75+.04*cos(u*17+_Seed))));
  float slit=seam-.055*_Tear*smoothstep(.32,.45,u)*(1-smoothstep(.82,.94,u));
  float fork=abs(i.c.b*2-1)-(.27+.12*_Tear)*smoothstep(.58,.82,u);
  float gap=abs(u-(.58+.025*sin(_Seed)))-.032*_Tear;
  float edge=saturate(i.c.r);
  float remain=edge+.10-_Erode*(.7+.6*u);
  float broken=.45+.5*Hash(float2(floor(u*8),_Seed))-_Erode*.98;
  clip(min(fork,min(gap,min(slit,min(remain,broken)))));return _Mask>.5?float4(1,_PairId,i.depth,1):_Color;
 }
 ENDHLSL
 }}}
