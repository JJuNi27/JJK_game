Shader "Hidden/JJK/BlackFlashStrokeRed"{
 Properties {_Red("붉은 주력",Color)=(3.5,.008,.016,1)}
 SubShader {Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent"}
 Pass {Tags {"LightMode"="SRPDefaultUnlit"} Cull Back ZWrite Off ZTest LEqual Blend SrcAlpha One Offset -1,-1
 HLSLPROGRAM
 #pragma vertex Vert
 #pragma fragment Frag
 #include "BlackFlashStrokeSurface.hlsl"
 half4 Frag(V i):SV_Target{float energy=Surface(i)*_Glow;clip(energy-.002);return half4(_Red.rgb,energy);}
 ENDHLSL
 }}}
