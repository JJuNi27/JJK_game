Shader "Hidden/JJK/BlackFlashDirectionalStudy"
{
    Properties {
        _Color("검은 파열",Color)=(.002,.001,.003,1)
        _Outer("외곽 소거 진행",Float)=0 _Core("중심 소거 진행",Float)=0
        _Progress("긴 획 소멸 진행",Float)=0 _Mode("소거 역할",Float)=0
        _NoiseStrength("노이즈 강도",Float)=.08 _Seed("부분 위상",Float)=0
        _Tip("획 끝 후퇴",Float)=.65 _Width("획 폭 감소",Float)=.9 _Segments("구간 끊김",Float)=.9
        _DebugMask("마스크 보기",Float)=0
    }
    SubShader {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest"}
        Pass {
            Tags {"LightMode"="SRPDefaultUnlit"}
            Cull Back ZWrite On ZTest LEqual
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Color;
            float _Outer,_Core,_Progress,_Mode,_NoiseStrength,_Seed,_Tip,_Width,_Segments,_DebugMask;
            CBUFFER_END
            struct A{float4 p:POSITION;float2 uv:TEXCOORD0;float4 mask:COLOR;};
            struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float4 mask:COLOR;};
            V Vert(A a){V o;o.p=TransformObjectToHClip(a.p.xyz);o.uv=a.uv;o.mask=a.mask;return o;}
            float Hash(float2 v){return frac(sin(dot(v,float2(127.1,311.7)))*43758.5453);}
            float Noise(float2 v){float2 i=floor(v),f=frac(v);f=f*f*(3-2*f);return lerp(lerp(Hash(i),Hash(i+float2(1,0)),f.x),lerp(Hash(i+float2(0,1)),Hash(i+1),f.x),f.y);}
            half4 Frag(V i):SV_Target{
                float path=_Mode>1.5?i.mask.b:i.uv.x;
                if(_DebugMask>.5)return _Mode<.5?half4(1-i.mask.r,i.mask.r,.08,1):half4(path,.15,1,1);
                if(_Mode<.5){
                    // Authored patch-border distance follows deformation; core and
                    // border have separate clocks. Noise only roughens the front.
                    float rank=saturate(i.mask.r);
                    float progress=lerp(_Outer,_Core,smoothstep(.2,.7,rank));
                    float rough=(Noise(i.uv*19+_Seed)-.5)*_NoiseStrength;
                    clip(rank+.055-progress*1.15+rough);
                }else{
                    float p=saturate(_Progress);
                    // Curves may leave a few surviving cells; the authored end
                    // must still clear every segment, not wait for the root lifetime.
                    clip(.99999-p);
                    // Circumferential width rank is stored on vertices to avoid UV seam errors.
                    clip(1.025-_Width*pow(p,.7)-i.mask.g);
                    float tipDelay=.25+.25*Hash(float2(_Seed,8));
                    clip(1.02-_Tip*smoothstep(tipDelay,1,p)-path);
                    float cell=floor(path*9);
                    float gate=.30+.65*Hash(float2(cell,_Seed*3.17));
                    clip(gate-p*_Segments);
                }
                return half4(_Color.rgb,1);
            }
            ENDHLSL
        }
    }
}
