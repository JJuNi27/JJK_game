Shader "Hidden/JJK/BlackFlashClaudeV6Mask"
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
            CBUFFER_START(UnityPerMaterial)
            float _InkEdge, _InkTip, _InkScale;
            CBUFFER_END
            struct A { float4 p:POSITION; float4 c:COLOR; float2 uv:TEXCOORD0; };
            struct V { float4 p:SV_POSITION; float4 c:COLOR; float depth:TEXCOORD0; float2 uv:TEXCOORD1; };
            float Hash(float2 q) { q = frac(q * float2(123.34, 456.21)); q += dot(q, q + 45.32); return frac(q.x * q.y); }
            float Noise(float2 q) { float2 i = floor(q), f = frac(q); f = f * f * (3 - 2 * f); return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1), f.x), f.y); }
            float Fbm(float2 q) { float s = 0, a = .55; for (int k = 0; k < 4; k++) { s += a * Noise(q); q = q * 2.03 + 7.1; a *= .5; } return s; }
            V Vert(A i)
            {
                V o;
                float3 world = TransformObjectToWorld(i.p.xyz);
                o.p = TransformWorldToHClip(world);
                o.depth = -TransformWorldToView(world).z / 20;
                o.c = i.c; o.uv = i.uv;
                return o;
            }
            float4 Frag(V i):SV_Target
            {
                // V6 먹물: 시드가 있는 파열만. 가장자리는 붓 자국처럼 거칠고, 끝은 결을 따라 갈라지며, 소멸 때는 가장자리부터 깎인다
                if (i.c.b > .001)
                {
                    float seed = i.c.b * 97;
                    float u = i.uv.x, e = saturate(i.uv.y), cut = 1 - i.c.a;
                    float n1 = Fbm(float2(u * _InkScale + seed, e * 1.3 + seed * .37));
                    clip(1 - _InkEdge * (.25 + .75 * n1) - e);
                    float tip = _InkTip > 0 ? saturate(1 - min(u, 1 - u) / _InkTip) : 0;
                    float streak = Fbm(float2(u * 2.5 + seed * 1.3, e * 7 + seed * 2.9));
                    clip(streak + .25 - tip * .95);
                    float dn = Fbm(float2(u * _InkScale * .8 + seed * 2.1, e * 3 + seed));
                    clip(dn + (1 - e) * .55 - cut * 1.35);
                }
                return float4(1, i.c.r, i.depth, i.c.g);
            }
            ENDHLSL
        }
    }
}
