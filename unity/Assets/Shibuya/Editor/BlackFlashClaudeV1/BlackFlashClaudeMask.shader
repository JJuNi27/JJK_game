Shader "Hidden/JJK/BlackFlashClaudeMask" {
 // CLAUDE-V1 L7 가시영역·깊이. 기존 Cohesion 마스크와 같은 인코딩(r=가시, g=세트 ID, b=깊이/20, a=파트 ID)을 쓴다.
 SubShader {Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
 Pass {Tags {"LightMode"="SRPDefaultUnlit"} Cull Off ZWrite On ZTest LEqual
 HLSLPROGRAM
 #pragma vertex Vert
 #pragma fragment Frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct A{float4 p:POSITION;float4 c:COLOR;};
 struct V{float4 p:SV_POSITION;float4 c:TEXCOORD0;float depth:TEXCOORD1;};
 V Vert(A a){V o;o.p=TransformObjectToHClip(a.p.xyz);o.c=a.c;o.depth=-TransformWorldToView(TransformObjectToWorld(a.p.xyz)).z/20;return o;}
 float4 Frag(V i):SV_Target{return float4(1,3.0/8,i.depth,i.c.r);}
 ENDHLSL
 }}}
