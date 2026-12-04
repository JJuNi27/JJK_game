Shader "Hidden/JJK/BlackFlashClaudeV4Mask"
{
    // 검은 본체(L2 주획, L7 심선·응집체, L5 파편·잔류 점)의 가시영역과 깊이. 정점 색 r=종류/8, g=강조.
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
            struct A { float4 p:POSITION; float4 c:COLOR; };
            struct V { float4 p:SV_POSITION; float4 c:COLOR; float depth:TEXCOORD0; };
            V Vert(A i)
            {
                V o;
                float3 world = TransformObjectToWorld(i.p.xyz);
                o.p = TransformWorldToHClip(world);
                o.depth = -TransformWorldToView(world).z / 20;
                o.c = i.c;
                return o;
            }
            float4 Frag(V i):SV_Target { return float4(1, i.c.r, i.depth, i.c.g); }
            ENDHLSL
        }
    }
}
