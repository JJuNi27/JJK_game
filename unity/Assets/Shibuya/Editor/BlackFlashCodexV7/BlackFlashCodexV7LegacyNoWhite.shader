Shader "Hidden/JJK/BlackFlashCodexV7LegacyNoWhite"
{
    // 발광선(L6 방출 번개·잔류 방전, L7 발광 파지직)과 연무(L5). 공유 깊이(_Visibility)로 무대·검은 본체 뒤를 가린다.
    Properties
    {
        _Visibility("공유 깊이",2D)="black"{}
        _Mode("0 발광 1 연무",Float)=0
        [Enum(UnityEngine.Rendering.BlendMode)] _Src("Src",Float)=1
        [Enum(UnityEngine.Rendering.BlendMode)] _Dst("Dst",Float)=1
        _SmokeGlow("연무 붉은 반사광",Color)=(.5,.03,.03,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off ZWrite Off ZTest Always
            Blend [_Src] [_Dst]
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Visibility); SAMPLER(sampler_Visibility);
            CBUFFER_START(UnityPerMaterial)
            float _Mode, _Src, _Dst;
            float4 _SmokeGlow;
            CBUFFER_END
            struct A { float4 p:POSITION; float4 c:COLOR; float2 uv:TEXCOORD0; float2 uv2:TEXCOORD1; };
            struct V { float4 p:SV_POSITION; float4 c:COLOR; float2 uv:TEXCOORD0; float2 uv2:TEXCOORD1; float depth:TEXCOORD2; float3 world:TEXCOORD3; };
            V Vert(A i)
            {
                V o;
                float3 world = TransformObjectToWorld(i.p.xyz);
                o.p = TransformWorldToHClip(world);
                o.depth = -TransformWorldToView(world).z / 20;
                o.c = i.c; o.uv = i.uv; o.uv2 = i.uv2; o.world = world;
                return o;
            }
            float SceneDepth(float4 v) { return v.r > .001 ? v.b / v.r : (v.g < -.001 ? v.a / -v.g : 1000); }
            float Hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1), f.x), f.y);
            }
            float Fbm(float2 p) { float s = 0, a = .55; for (int k = 0; k < 4; k++) { s += a * Noise(p); p = p * 2.03 + 7.1; a *= .5; } return s; }
            float4 Frag(V i):SV_Target
            {
                float4 v = SAMPLE_TEXTURE2D(_Visibility, sampler_Visibility, GetNormalizedScreenSpaceUV(i.p));
                float gap = SceneDepth(v) - i.depth;
                if (_Mode < .5)
                {
                    clip(gap + .002);
                    float prof = saturate(1 - abs(i.uv.x));
                    float body = smoothstep(0, .45, prof);
                    float3 c = i.c.rgb * body;
                    float core = i.uv.y;
                    // Controlled V6 comparison: preserve the red ribbon and skip its pale core only.
                    if (core <= 0) c *= lerp(1, .12, -core * smoothstep(.55, .95, prof));
                    return float4(c, 0);
                }
                // 연무: 소프트 파티클. 단단한 물체 앞에서는 부드럽게 사라진다.
                float soft = saturate(gap * 20 / .35);
                if (i.uv2.y > 1.5)
                {
                    // 흰 압력층: 부드러운 외곽 + 진행 방향 결. 단단한 면이 되지 않도록 덮는 정도를 낮게 둔다
                    float seed = i.uv2.y - 2;
                    float x = i.uv.x, y = i.uv.y - .5, across = abs(y) * 2;
                    float along = i.uv2.x > .5 ? pow(saturate(sin(3.14159 * x)), .6) : smoothstep(0, .1, x) * pow(saturate(1 - x), 1.7);
                    float n = Fbm(float2(x * 2.6 + seed * 3.1, y * (i.uv2.x > .5 ? 3 : 15) + seed * 7.7));
                    float rim = Fbm(float2(x * 5 + seed * 1.7, seed * 4.3));
                    float edge = 1 - smoothstep(i.uv2.x > .5 ? .15 : .15 + .35 * rim, 1, across);
                    float pa = saturate(i.c.a * edge * edge * along * lerp(.35, 1.3, n) * soft);
                    return float4(i.c.rgb * pa, pa * .38);
                }
                float2 q = i.uv * 2 - 1;
                float r = length(q);
                float n = Fbm(i.uv * 3.1 + i.uv2.x * 17.3);
                float shape = saturate((1 - r) * 1.6 + (n - .5) * 1.3);
                shape *= shape;
                float a = saturate(i.c.a * shape * soft);
                float near = exp(-length(i.world) / 1.6);
                float3 col = i.c.rgb * (.65 + .7 * n) + _SmokeGlow.rgb * near * i.uv2.y;
                return float4(col * a, a);
            }
            ENDHLSL
        }
    }
}
