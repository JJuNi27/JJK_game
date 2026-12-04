Shader "Hidden/JJK/BlackFlashMotionAccent"
{
    Properties
    {
        _Visibility("가시영역과 깊이", 2D) = "black" {}
        _Tint("접촉광 색상", Color) = (1,1,1,1)
        _Contact("접촉광 모드", Float) = 0
        _Power("접촉광 세기", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off ZWrite Off ZTest Always
            Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_Visibility);
            SAMPLER(sampler_Visibility);
            CBUFFER_START(UnityPerMaterial)
            float4 _Tint;
            float _Contact, _Power;
            CBUFFER_END

            struct Attributes { float3 position : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; float depth : TEXCOORD1; };
            Varyings Vert(Attributes i)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(i.position);
                o.position = TransformWorldToHClip(world);
                o.uv = i.uv;
                o.color = i.color;
                o.depth = -TransformWorldToView(world).z / 20;
                return o;
            }

            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }

            float Noise(float2 p)
            {
                float2 cell = floor(p), t = frac(p);
                t = t * t * (3 - 2 * t);
                return lerp(lerp(Hash(cell), Hash(cell + float2(1,0)), t.x),
                    lerp(Hash(cell + float2(0,1)), Hash(cell + 1), t.x), t.y);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 screen = GetNormalizedScreenSpaceUV(i.position);
                float4 visibility = SAMPLE_TEXTURE2D(_Visibility, sampler_Visibility, screen);
                // Preserve the opaque G/L7 silhouette even when a billboard is closer to the camera.
                clip(.001 - visibility.r);
                float depth = visibility.g < -.001 ? visibility.a / max(.001, -visibility.g) : 1000;
                float occlusion = smoothstep(.003, .015, depth - i.depth);
                float2 p = i.uv * 2 - 1;
                float radius = length(p);
                if (_Contact > .5)
                {
                    float2 axis = float2(dot(p, float2(.92, .39)), dot(p, float2(-.39, .92)));
                    float2 flareAxis = float2(dot(p, float2(.56, -.83)), dot(p, float2(.83, .56)));
                    float inner = exp(-dot(p, p) * 30);
                    float slash = exp(-abs(axis.y) * 16 - abs(axis.x) * 3);
                    float spur = exp(-abs(flareAxis.y) * 23 - abs(flareAxis.x) * 5);
                    float light = (inner * .68 + slash * .58 + spur * .21) *
                        (1 - smoothstep(.50, .94, radius)) * _Power * occlusion;
                    return half4(_Tint.rgb * light, 0);
                }

                float noise = .68 * Noise(i.uv * 4 + 3.2) + .32 * Noise(i.uv * 11);
                float plume = 1 - smoothstep(.13, .96, length(p * float2(.95, 1.15)) + (noise - .5) * .40);
                float alpha = i.color.a * (.34 + .66 * noise) * plume * occlusion;
                return half4(i.color.rgb * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
