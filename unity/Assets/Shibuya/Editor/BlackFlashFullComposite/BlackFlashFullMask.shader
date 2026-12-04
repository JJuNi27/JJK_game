Shader "Hidden/JJK/BlackFlashFullMask"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off ZWrite On ZTest LEqual
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Kind, _Accent;
            CBUFFER_END
            struct Varyings { float4 pos : SV_POSITION; float depth : TEXCOORD0; };
            Varyings Vert(float4 pos : POSITION)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(pos.xyz);
                o.pos = TransformWorldToHClip(world);
                o.depth = -TransformWorldToView(world).z / 20;
                return o;
            }
            float4 Frag(Varyings i) : SV_Target { return float4(1, _Kind / 8, i.depth, _Accent); }
            ENDHLSL
        }
    }
}
