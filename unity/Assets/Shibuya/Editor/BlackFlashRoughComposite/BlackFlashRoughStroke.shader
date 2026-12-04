Shader "Hidden/JJK/BlackFlashRoughSpatialStroke"
{
    Properties {
        _Color("공간 획 색",Color)=(3,.02,.015,1)
        _Head("뻗는 끝",Float)=1 _Tail("후퇴하는 시작",Float)=0
        _Fade("발광 밝기",Float)=1 _Break("끊김 진행",Float)=0
        _BreakStrength("구간 끊김 강도",Float)=.8 _Tip("끝 후퇴 강도",Float)=.6
        _Phase("고정 위상",Float)=1 _RadiusScale("단면 배율",Float)=1
        _Rim("외곽 발광 비중",Float)=0
        _RimFloor("중심 발광 번짐",Float)=.02
        [Enum(UnityEngine.Rendering.BlendMode)]_SrcBlend("소스 혼합",Float)=5
        [Enum(UnityEngine.Rendering.BlendMode)]_DstBlend("대상 혼합",Float)=1
    }
    SubShader {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent"}
        Pass {
            Tags {"LightMode"="SRPDefaultUnlit"}
            Blend [_SrcBlend] [_DstBlend]
            ZWrite Off ZTest LEqual Cull Back
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Color;float _Head,_Tail,_Fade,_Break,_BreakStrength,_Tip,_Phase,_RadiusScale,_Rim,_RimFloor;
            CBUFFER_END
            struct A{float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;float3 center:TEXCOORD1;};
            struct V{float4 p:SV_POSITION;float3 world:TEXCOORD0;float3 normal:TEXCOORD1;float2 uv:TEXCOORD2;};
            V Vert(A a){V o;float3 pos=a.center+(a.p.xyz-a.center)*_RadiusScale;o.p=TransformObjectToHClip(pos);o.world=TransformObjectToWorld(pos);o.normal=TransformObjectToWorldNormal(a.n);o.uv=a.uv;return o;}
            float Hash(float n){return frac(sin(n*127.1+_Phase*31.7)*43758.5453);}
            half4 Frag(V i):SV_Target{
                clip(_Head-i.uv.x+.001);clip(i.uv.x-_Tail+.001);
                clip(.99999-_Break);
                float cell=floor(i.uv.x*(7+fmod(_Phase,4)));
                float threshold=.28+.70*Hash(cell);
                clip(threshold-_Break*_BreakStrength);
                float retreat=smoothstep(.25+.25*Hash(17),1,_Break)*_Tip;
                clip(1.02-retreat-i.uv.x);
                float rim=pow(saturate(1-abs(dot(normalize(i.normal),normalize(GetWorldSpaceViewDir(i.world))))),1.6);
                float light=lerp(1,_RimFloor+rim*(1-_RimFloor),_Rim);
                float irregular=.68+.32*sin(i.uv.x*25+_Phase*3.1)*sin(i.uv.x*9+_Phase);
                return half4(_Color.rgb*_Fade*light*irregular,_Color.a*saturate(_Fade));
            }
            ENDHLSL
        }
    }
}
