Shader "Hidden/JJK/BlackFlashRoughStage"
{
    Properties {_Color("검수 배경 색",Color)=(.2,.2,.2,1)}
    SubShader {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
        Pass {
            Tags {"LightMode"="SRPDefaultUnlit"} Cull Back ZWrite On
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)half4 _Color;CBUFFER_END
            struct A{float4 p:POSITION;float3 n:NORMAL;};struct V{float4 p:SV_POSITION;float3 n:TEXCOORD0;};
            V Vert(A a){V o;o.p=TransformObjectToHClip(a.p.xyz);o.n=TransformObjectToWorldNormal(a.n);return o;}
            half4 Frag(V i):SV_Target{return half4(_Color.rgb*(.5+.5*saturate(dot(normalize(i.n),normalize(float3(-.4,1,-.5))))),1);}
            ENDHLSL
        }
    }
}
