Shader "Hidden/JJK/BlackFlashFullArc"
{
    Properties { _Visibility("깊이",2D)="black"{} _ArcColor("방전색",Color)=(1,0,0,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off ZWrite Off ZTest Always
            Blend One One
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Visibility);
            SAMPLER(sampler_Visibility);
            CBUFFER_START(UnityPerMaterial)
            float4 _ArcColor;
            float _Intensity;
            CBUFFER_END
            struct A { float4 p:POSITION; float2 uv:TEXCOORD0; };
            struct V { float4 p:SV_POSITION; float2 uv:TEXCOORD0; float depth:TEXCOORD1; };
            V Vert(A i)
            {
                V o;
                float3 world = TransformObjectToWorld(i.p.xyz);
                o.p = TransformWorldToHClip(world);
                o.depth = -TransformWorldToView(world).z / 20;
                o.uv = i.uv;
                return o;
            }
            half4 Frag(V i):SV_Target
            {
                float4 v = SAMPLE_TEXTURE2D(_Visibility, sampler_Visibility, GetNormalizedScreenSpaceUV(i.p));
                clip(.001 - v.r);
                float depth = v.g < -.001 ? v.a / -v.g : 1000;
                float edge = smoothstep(.002,.013,depth-i.depth);
                float axis = 1-abs(i.uv.y*2-1);
                return half4(_ArcColor.rgb * lerp(.25,1.2,axis*axis) * _Intensity * edge,0);
            }
            ENDHLSL
        }
    }
}
