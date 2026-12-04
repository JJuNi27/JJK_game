Shader "Hidden/JJK/BlackFlashBurst3DStudy"
{
    Properties {
        _Color("검은 파열",Color)=(.002,.001,.003,1)
        _TestRed("기술용 붉은 경계",Color)=(3,.01,.005,1)
        _Erode("침식 진행",Float)=0 _Fracture("균열 진행",Float)=0
        _Frequency("침식 빈도",Float)=15 _CrackWidth("균열 폭",Float)=.075
        _Seed("조각 위상",Float)=0 _EdgeTest("기술용 경계 사용",Float)=0
    }
    SubShader {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        Pass {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Back ZWrite On ZTest LEqual
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Color,_TestRed;
            float _Erode,_Fracture,_Frequency,_CrackWidth,_Seed,_EdgeTest;
            CBUFFER_END
            struct A { float4 p:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; };
            struct V { float4 p:SV_POSITION; float3 world:TEXCOORD0; float3 n:TEXCOORD1; float2 uv:TEXCOORD2; };
            V Vert(A a) { V o;o.p=TransformObjectToHClip(a.p.xyz);o.world=TransformObjectToWorld(a.p.xyz);o.n=TransformObjectToWorldNormal(a.n);o.uv=a.uv;return o; }
            float Hash(float3 p) { return frac(sin(dot(p,float3(127.1,311.7,74.7)))*43758.5453); }
            float Noise(float3 p) {
                float3 i=floor(p),f=frac(p);f=f*f*(3-2*f);
                return lerp(lerp(lerp(Hash(i),Hash(i+float3(1,0,0)),f.x),lerp(Hash(i+float3(0,1,0)),Hash(i+float3(1,1,0)),f.x),f.y),
                    lerp(lerp(Hash(i+float3(0,0,1)),Hash(i+float3(1,0,1)),f.x),lerp(Hash(i+float3(0,1,1)),Hash(i+float3(1,1,1)),f.x),f.y),f.z);
            }
            half4 Frag(V i):SV_Target {
                // Rest UVs are carried by the morphed vertices, so erosion and
                // diagnostic edge color remain attached to the same surface.
                float3 coord=float3(i.uv*_Frequency,_Seed*3.17);
                float noise=Noise(coord)*.65+Noise(coord*2.3)*.35;
                float remaining=noise+.08-_Erode*1.18;
                clip(remaining);
                float seam=abs(i.uv.x-(.43+.065*sin(i.uv.y*24+_Seed)));
                float band=smoothstep(.22,.36,i.uv.y)*(1-smoothstep(.68,.82,i.uv.y));
                float crack=seam-_CrackWidth*_Fracture*band;
                clip(crack);
                float rim=pow(saturate(1-abs(dot(normalize(i.n),normalize(GetWorldSpaceViewDir(i.world))))),4);
                float erosionEdge=(1-smoothstep(0,.055,remaining))*step(.005,_Erode);
                float crackEdge=(1-smoothstep(0,.008,crack))*step(.01,_Fracture)*band;
                float test=_EdgeTest*max(rim*.55,max(erosionEdge,crackEdge));
                return half4(_Color.rgb+_TestRed.rgb*test,1);
            }
            ENDHLSL
        }
    }
}
