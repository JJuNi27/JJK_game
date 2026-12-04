Shader "Hidden/JJK/BlackFlashFracturedRed"
{
 Properties {_EdgeColor("붉은 에너지",Color)=(3.5,.006,.02,1)}
 SubShader {Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent"}
 Pass {Tags {"LightMode"="SRPDefaultUnlit"} Cull Back ZWrite Off ZTest LEqual Blend SrcAlpha One Offset -1,-1
 HLSLPROGRAM
 #pragma vertex Vert
 #pragma fragment Frag
 #include "BlackFlashFracturedSurface.hlsl"
 half4 Frag(V i):SV_Target{float energy=Surface(i);if(_SourceMode>1.5){energy=(1-_ArcProgress)*(.55+.45*Noise(float2(_Age*115,_Seed)));energy*=lerp(1,.4+Noise(float2(_Age*173,_Seed*7)),_ArcFlicker);}clip(energy-.002);return half4(_EdgeColor.rgb*_Brightness,energy);}
 ENDHLSL
 }}
}
