Shader "Hidden/JJK/PeakMass3DStudy"
{
    Properties { _Color("검은 본체 색상", Color)=(.002,.001,.003,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Back ZWrite On ZTest LEqual
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Color;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; };
            float4 Vert(Attributes input):SV_POSITION { return TransformObjectToHClip(input.positionOS.xyz); }
            half4 Frag():SV_Target { return _Color; }
            ENDHLSL
        }
    }
}
