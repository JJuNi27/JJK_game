Shader "Hidden/JJK/BlackFlashClaudeV9Flow"
{
    // 풍압: 부드러운 결(0), 타격 뒤편 압력광(1), 가는 속도선(2). 합성 깊이로 무대에 부드럽게 묻힌다.
    Properties
    {
        _Visibility("공유 깊이",2D)="black"{}
        [HDR] _FlowColor("풍압 색",Color)=(1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off ZWrite Off ZTest Always
            Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Visibility); SAMPLER(sampler_Visibility);
            CBUFFER_START(UnityPerMaterial)
            float4 _FlowColor;
            CBUFFER_END
            struct A { float4 p:POSITION; float4 c:COLOR; float2 uv:TEXCOORD0; float2 uv2:TEXCOORD1; };
            struct V { float4 p:SV_POSITION; float4 c:COLOR; float2 uv:TEXCOORD0; float2 uv2:TEXCOORD1; float depth:TEXCOORD2; };
            V Vert(A i)
            {
                V o;
                float3 world = TransformObjectToWorld(i.p.xyz);
                o.p = TransformWorldToHClip(world);
                o.depth = -TransformWorldToView(world).z / 20;
                o.c = i.c; o.uv = i.uv; o.uv2 = i.uv2;
                return o;
            }
            // 무대만 가린다: 검은 본체는 합성에서 항상 풍압 위에 그려진다.
            float SceneDepth(float4 v) { return v.r > .001 ? (v.g / v.r * 8 > 2.5 ? 1000 : v.b / v.r) : (v.g < -.001 ? v.a / -v.g : 1000); }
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
                float soft = saturate((SceneDepth(v) - i.depth) * 20 / .6);
                float phase = i.c.r, seed = i.uv2.x, mode = i.uv2.y, a;
                float2 q = i.uv * 2 - 1;
                if (mode > 1.5)
                    a = pow(saturate(1 - abs(q.x)), 1.5) * smoothstep(0, .7, i.uv.y) * (1 - smoothstep(.86, 1, i.uv.y));
                else if (mode > .5)
                {
                    // 각도마다 다른 길이로 찢긴 빛. 늙을수록 성글어진다.
                    float r = length(q);
                    float2 dir = q / max(r, 1e-4);
                    float ray = lerp(.6, Fbm(dir * 2.3 + seed) * .6 + Noise(dir * 7 + seed * 1.7) * .4, smoothstep(.1, .45, r));
                    float limit = lerp(.42, 1, saturate(ray * 1.5 - .25));
                    a = pow(saturate(1 - r / limit), .8);
                    float grain = lerp(.5, Fbm(dir * 2.6 + seed * 2.1 + r * 1.2 - phase * 1.3), smoothstep(.05, .5, r));
                    a *= saturate(1.35 - phase * 1.5 + (grain - .5) * (1 + 2.2 * phase));
                }
                else
                {
                    // 결은 진행 방향으로 길고, 덩어리 외곽은 낮은 주파수로 뜯긴다.
                    float warp = Noise(float2(i.uv.y * 2 + seed, seed)) - .5;
                    float x = q.x + warp * .22;
                    float edge = saturate(1 - x * x) * saturate((1 - abs(q.x)) * 3); edge *= edge;
                    float along = smoothstep(0, .45, i.uv.y) * (1 - smoothstep(.55, 1, i.uv.y + Noise(float2(q.x * 3 + seed, 3.3)) * .15));
                    float fine = Fbm(float2(x * 3.2 + seed * 2.3, i.uv.y * 1.1 - phase * 1.2 + seed));
                    float broad = Fbm(float2(x * 1.4 + seed, i.uv.y * 1.6 - phase + seed * .7));
                    a = edge * along * saturate((fine * .4 + broad * .7) * 1.75 - .5 - phase * .35);
                }
                a = saturate(a * i.c.a * soft);
                return float4(_FlowColor.rgb * a, a * .86);
            }
            ENDHLSL
        }
    }
}
