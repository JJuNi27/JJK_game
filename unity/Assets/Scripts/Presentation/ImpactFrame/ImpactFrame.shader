// 임팩트 프레임 공용 셰이더.
// Pass 0: 캐릭터 버퍼 (시점 법선 xy, 역할 + 텍스처 명암, 시점 깊이). 원본 재질의 기본 텍스처·알파 클립만 읽는다.
// Pass 1: 흑백 컷 합성 (백색 / 실루엣 / 만화풍 / 선·명암). 배경은 밝은 여백, 캐릭터는 명암 단계·망점·윤곽선으로 그린다.
Shader "Hidden/JJK/ImpactFrame"
{
    Properties
    {
        _MainTex ("", 2D) = "white" {}
        _BaseMap ("", 2D) = "white" {}
        _BaseColor ("", Color) = (1, 1, 1, 1)
        _Cutoff ("", Float) = .5
        _AlphaClip ("", Float) = 0
    }
    SubShader
    {
        CGINCLUDE
        #include "UnityCG.cginc"
        ENDCG

        Pass
        {
            Cull Off ZWrite On ZTest LEqual
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            sampler2D _BaseMap;
            float4 _BaseMap_ST, _BaseColor;
            float _Cutoff, _AlphaClip;
            float _ImpactActorId;
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float3 normal : TEXCOORD0; float depth : TEXCOORD1; float2 uv : TEXCOORD2; };
            v2f vert(appdata v)
            {
                v2f o;
                float3 world = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.pos = mul(UNITY_MATRIX_VP, float4(world, 1));
                o.normal = mul((float3x3)UNITY_MATRIX_V, UnityObjectToWorldNormal(v.normal));
                o.depth = -mul(UNITY_MATRIX_V, float4(world, 1)).z;
                o.uv = TRANSFORM_TEX(v.uv, _BaseMap);
                return o;
            }
            float4 frag(v2f i, bool front : SV_IsFrontFace) : SV_Target
            {
                float4 c = tex2D(_BaseMap, i.uv) * _BaseColor;
                if (_AlphaClip > .5) clip(c.a - _Cutoff);
                float3 n = normalize(i.normal) * (front ? 1 : -1);
                float luma = saturate(dot(c.rgb, float3(.2126, .7152, .0722)));
                return float4(n.x, n.y, _ImpactActorId + luma * .98, i.depth);
            }
            ENDCG
        }

        Pass
        {
            Cull Off ZWrite Off ZTest Always
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #pragma target 3.5
            sampler2D _ActorTex, _BaseTex;
            float4 _ActorTex_TexelSize;
            float4 _Impact;  // 접촉점 화면 좌표 xy, 접촉 반경(화면 높이 비율), 화면 비
            float4 _Style;   // 방식(0 백색, 1 실루엣, 2 만화풍), 세기, 종이 밝기, 명암 단계
            float4 _Tone;    // 대비, 그림자 경계, 내부 명암 보존, 림 하이라이트
            float4 _Light;   // 시점 기준 광원 방향, 해상도 배율(높이/540)
            float4 _Line;    // 윤곽 강도, 윤곽 굵기(px), 내부 선, 배경 단순화
            float4 _Extra;   // 집중선, 접촉점 강조, 선택 색상
            float4 _Accent, _AttackerLight;
            float4 _Polar;   // 선 중심: 공격자 그림자 경계, 피격자 그림자 경계, 그림자 띠(px·m), 공격자 윤곽 배율

            struct Px { float id; float depth; float3 n; float luma; bool actor; bool env; };

            Px Read(float2 uv)
            {
                float4 a = tex2Dlod(_ActorTex, float4(uv, 0, 0));
                Px p;
                p.depth = a.w;
                p.id = a.w > 0 ? floor(a.z + 1e-4) : 0;
                p.luma = saturate(frac(a.z + 1e-5) / .98);
                p.actor = p.id > .5 && p.id < 3.5;
                p.env = p.id > 3.5;
                p.n = float3(a.x, a.y, sqrt(saturate(1 - a.x * a.x - a.y * a.y)));
                return p;
            }

            float Hash(float x) { return frac(sin(x * 12.9898 + 4.1414) * 43758.5453); }

            // 바깥 경계: 캐릭터와 배경, 서로 다른 캐릭터, 같은 캐릭터 안의 큰 깊이 차(팔이 몸 앞을 지날 때).
            // 반환 x = 배경 쪽 경계, y = 캐릭터끼리의 경계
            float2 Boundary(Px c, Px o)
            {
                if (!c.actor && !o.actor) return 0;
                if (c.actor != o.actor) return float2(1, 0);
                if (abs(c.id - o.id) > .5) return float2(0, 1);
                float rel = abs(c.depth - o.depth) / max(.001, min(c.depth, o.depth));
                return rel > .05 ? float2(0, 1) : 0;
            }

            float Screentone(float2 px, float cover, float scale)
            {
                float s = 4.5 * scale;
                float2 r = float2(px.x - px.y, px.x + px.y) * .7071 / s;
                float d = length(frac(r) - .5);
                float radius = sqrt(saturate(cover) / 3.14159);
                return smoothstep(radius + .08, radius - .08, d);
            }

            float AngleGap(float a, float b)
            {
                float d = fmod(abs(a - b), 6.2831853);
                return min(d, 6.2831853 - d);
            }

            float4 frag(v2f_img i) : SV_Target
            {
                float2 uv = i.uv;
                float3 base = tex2D(_BaseTex, uv).rgb;
                float paper = _Style.z, style = _Style.x, scale = max(.5, _Light.w);
                if (style < .5) return float4(lerp(base, paper.xxx, _Style.y), 1);

                Px c = Read(uv);
                float2 texel = _ActorTex_TexelSize.xy;

                // 윤곽: 두 고리 × 8방향 표본의 비율로 계단을 줄인다.
                float2 edge = 0;
                float r = max(1, _Line.y * scale * .5);
                [unroll] for (int ring = 0; ring < 2; ring++)
                {
                    float rr = ring == 0 ? r : r * .55;
                    [unroll] for (int k = 0; k < 8; k++)
                    {
                        float a = k * .785398 + ring * .3927;
                        edge += Boundary(c, Read(uv + float2(cos(a), sin(a)) * rr * texel));
                    }
                }
                edge = saturate(edge / 4);

                // 내부 선과 배경선: 1px 고리에서 법선 꺾임·텍스처 명암 차·깊이 차.
                float inner = 0, scenery = 0;
                [unroll] for (int m = 0; m < 4; m++)
                {
                    float2 off = float2(m == 0 ? 1 : m == 1 ? -1 : 0, m == 2 ? 1 : m == 3 ? -1 : 0) * scale * texel;
                    Px o = Read(uv + off);
                    float crease = 1 - dot(c.n, o.n);
                    if (c.actor && o.actor && abs(c.id - o.id) < .5)
                        inner = max(inner, max(smoothstep(.25, .45, crease), smoothstep(.16, .3, abs(c.luma - o.luma)) * .85));
                    if (!c.actor && !o.actor && (c.env || o.env))
                    {
                        float rel = c.env && o.env ? abs(c.depth - o.depth) / max(.001, min(c.depth, o.depth)) : 1;
                        scenery = max(scenery, max(smoothstep(.04, .1, rel), smoothstep(.3, .5, crease)));
                    }
                }

                float2 d = uv - _Impact.xy;
                d.x *= _Impact.w;
                float rm = length(d), ang = atan2(d.y, d.x), R = max(_Impact.z, .008);

                float ink = 0;
                float accentMask = 0;
                if (c.actor)
                {
                    if (style < 1.5)
                    {
                        // 실루엣: 검은 형태, 겹친 경계만 흰 틈으로 나눈다.
                        ink = 1 - edge.y;
                    }
                    else if (style > 3.5)
                    {
                        // 선 중심: 공격자는 흰 선화 + 외곽을 따라가는 검은 그림자, 피격자는 검은 면 + 흰 선.
                        bool attacker = c.id < 1.5;
                        float lam = dot(c.n, normalize(attacker ? _AttackerLight.xyz : _Light.xyz)) * .5 + .5;
                        float body = lerp(1, saturate(c.luma * 1.7 + .05), _Tone.z);
                        float fill = lam * body < (attacker ? _Polar.x : _Polar.y) ? 1 : 0;
                        if (attacker && _Polar.z > 0)
                        {
                            // 폭은 월드 길이라 카메라 거리와 무관하게 몸 대비 비율이 같다.
                            // 광원 쪽으로 폭의 두 배가 안 남는 가는 부위는 폭을 절반씩 줄여, 팔다리가 통째로 검어지지 않게 한다.
                            float2 toward = normalize(_AttackerLight.xy + float2(0, 1e-4));
                            float w = clamp(_Polar.z / c.depth, 1.5 * scale, 22 * scale);
                            [unroll] for (int t = 0; t < 3; t++)
                                if (Read(uv + toward * w * 2 * texel).id != c.id) w *= .5;
                            Px away = Read(uv - toward * w * texel);
                            if (Boundary(c, away).x + Boundary(c, away).y > .5 && (!away.actor || c.depth <= away.depth)) fill = 1;
                        }
                        float seam = 0;
                        [unroll] for (int j = 0; j < 4; j++)
                        {
                            float2 off = float2(j == 0 ? 1 : j == 1 ? -1 : 0, j == 2 ? 1 : j == 3 ? -1 : 0) * scale * texel;
                            Px o = Read(uv + off);
                            if (o.actor && abs(c.id - o.id) < .5) seam = max(seam, smoothstep(.07, .13, abs(sqrt(c.luma) - sqrt(o.luma))));
                        }
                        ink = lerp(fill, 1 - fill, step(.5, max(inner, seam) * _Line.z));
                        // 바깥 윤곽(공격자는 더 굵게)과 겹친 경계: 앞쪽은 검은 선, 뒤쪽은 흰 틈.
                        float ow = r * (attacker ? _Polar.w : 1);
                        float outer = 0, front = 0, back = 0;
                        [unroll] for (int k = 0; k < 8; k++)
                        {
                            float a = k * .785398;
                            Px o = Read(uv + float2(cos(a), sin(a)) * ow * texel);
                            float2 b = Boundary(c, o);
                            outer += b.x;
                            if (b.y < .5) continue;
                            if (c.depth <= o.depth) front += 1; else back += 1;
                        }
                        if (_Line.x > 0)
                        {
                            if (back > .5) ink = 0;
                            if (outer > .5 || front > .5) ink = 1;
                        }
                    }
                    else if (style > 2.5)
                    {
                        // 선·명암: 무늬 없이 순흑·순백 두 면. 계단은 2배 해상도 합성으로 줄인다.
                        float lam = dot(c.n, normalize(c.id < 1.5 ? _AttackerLight.xyz : _Light.xyz)) * .5 + .5;
                        float body = lerp(1, saturate(c.luma * 1.7 + .05), _Tone.z);
                        float bias = c.id < 1.5 ? _Extra.w : c.id < 2.5 ? -_Extra.w : 0;
                        float tone = (lam * body - _Tone.y - bias) * _Tone.x + .5;
                        tone += pow(saturate(1 - c.n.z), 3) * _Tone.w * 1.5;
                        float fill = tone < .5 ? 1 : 0;
                        // 내부 선은 면의 반대색이라 검은 면 위에서도 보인다.
                        // 어두운 옷끼리의 재질 경계는 선형 밝기 차가 작아 지각 밝기(제곱근) 차로도 찾는다.
                        float seam = 0;
                        [unroll] for (int j = 0; j < 4; j++)
                        {
                            float2 off = float2(j == 0 ? 1 : j == 1 ? -1 : 0, j == 2 ? 1 : j == 3 ? -1 : 0) * scale * texel;
                            Px o = Read(uv + off);
                            if (o.actor && abs(c.id - o.id) < .5) seam = max(seam, smoothstep(.07, .13, abs(sqrt(c.luma) - sqrt(o.luma))));
                        }
                        ink = lerp(fill, 1 - fill, step(.5, max(inner, seam) * _Line.z));
                        if (c.id < 1.5 && _AttackerLight.w > 0)
                        {
                            float2 toward = normalize(_AttackerLight.xy + float2(0, 1e-4));
                            if (abs(Read(uv + toward * _AttackerLight.w * scale * texel).id - c.id) > .5) ink = 0;
                        }
                        ink = max(ink, step(.2, edge.x * _Line.x));
                        // 겹친 경계: 앞쪽은 흰 띠, 뒤쪽은 검은 선. 면 색이 같아도 갈라진다.
                        float front = 0, back = 0;
                        [unroll] for (int k = 0; k < 8; k++)
                        {
                            float a = k * .785398;
                            Px o = Read(uv + float2(cos(a), sin(a)) * r * texel);
                            if (Boundary(c, o).y < .5) continue;
                            if (c.depth <= o.depth) front += 1; else back += 1;
                        }
                        if (back > .5 && _Line.x > 0) ink = 1;
                        else if (front > .5 && _Line.x > 0) ink = 0;
                    }
                    else
                    {
                        float lam = dot(c.n, normalize(_Light.xyz)) * .5 + .5;
                        float body = lerp(1, saturate(c.luma * 1.7 + .05), _Tone.z);
                        float tone = saturate((lam * body - _Tone.y) * _Tone.x + .5);
                        tone = saturate(tone + pow(saturate(1 - c.n.z), 3) * _Tone.w * 1.5);
                        float levels = max(2, _Style.w);
                        float q = floor(tone * levels * .999) / (levels - 1);
                        ink = q <= .001 ? 1 : q >= .999 ? 0 : Screentone(uv * _ActorTex_TexelSize.zw, 1 - q, scale);
                        ink = max(ink, saturate(edge.x * _Line.x));
                        ink = max(ink, saturate(inner * _Line.z));
                        // 서로 겹친 캐릭터·팔은 흰 틈으로 나눠 어두운 면끼리도 자세가 구별되게 한다.
                        ink = lerp(ink, 0, saturate(edge.y * _Line.x));
                    }
                }
                else
                {
                    if (style > 1.5) ink = saturate(edge.x * _Line.x);
                    ink = max(ink, scenery * .45 * (1 - _Line.w));
                    // 집중선: 접촉점에서 떨어진 여백에서 화면 가장자리로, 가늘고 드물게.
                    if (_Extra.x > 0)
                    {
                        float bins = 140, t = ang / 6.2831853 * bins, bin = floor(t);
                        float on = step(1 - _Extra.x * .6, Hash(bin + 17.3));
                        float start = max(R * 3, .16) + Hash(bin + 3.1) * .22;
                        float width = lerp(.02, .16, saturate((rm - start) / .6));
                        ink = max(ink, on * step(start, rm) * smoothstep(width, width * .4, abs(frac(t) - .5)) * .7);
                    }
                }

                // 접촉점: 피격자와 여백에만 가는 금(바늘)과 흰 핵. 공격자의 주먹·발 위에는 그리지 않는다.
                if (_Extra.y > 0 && c.id != 1 && rm < R * 2)
                {
                    float spike = 0, px = _ActorTex_TexelSize.y;
                    [unroll] for (int s = 0; s < 9; s++)
                    {
                        float a = Hash(s * 7.1 + 1) * 6.2831853, len = R * lerp(.8, 1.8, Hash(s * 3.3 + 2));
                        float across = rm * sin(min(AngleGap(ang, a), 1.5));
                        float width = (1.2 + 2.6 * saturate(1 - rm / len)) * px * scale;
                        spike = max(spike, smoothstep(width, width * .4, across) * step(rm, len) * step(AngleGap(ang, a), 1.2));
                    }
                    float core = smoothstep(R * .3, R * .22, rm);
                    float strength = saturate(_Extra.y);
                    if (c.actor) ink = lerp(ink, 0, core * strength);
                    // 선·명암 방식은 검은 면 위의 금을 흰색으로 뒤집는다.
                    float needle = style > 2.5 && c.actor && ink > .5 ? 0 : 1;
                    ink = lerp(ink, needle, spike * strength * (1 - core));
                    accentMask = spike * (1 - core);
                }
                // 선택 색상: 접촉점 가까운 금과 윤곽선만 물들인다. 캐릭터 면은 흑백 그대로.
                accentMask = saturate(max(accentMask, saturate(edge.x) * smoothstep(R * 1.4, R * .5, rm) * (c.id == 1 ? 0 : 1)));

                float3 color = paper * (1 - ink);
                color = lerp(color, _Accent.rgb, saturate(accentMask * _Extra.z));
                return float4(lerp(base, color, _Style.y), 1);
            }
            ENDCG
        }

        // Pass 2: 컷 직후 원래 화면 위에, 접촉점을 향한 캐릭터 윤곽만 얇게 비춘다. 검은 술식 본체는 덮지 않는다.
        Pass
        {
            Cull Off ZWrite Off ZTest Always
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #pragma target 3.5
            sampler2D _ActorTex, _BaseTex, _Occlude;
            float4 _ActorTex_TexelSize;
            float4 _Impact, _LinkColor;
            float4 _Link;    // 폭(버퍼 px), 세기, 빛 도달 거리(화면 높이), 가림 사용
            float4 _Cam;     // 원래 화면에 이미 적용된 카메라 이동 xy, 줌, 회전

            float4 frag(v2f_img i) : SV_Target
            {
                float4 base = tex2D(_BaseTex, i.uv);
                float2 d = i.uv - .5;
                d.x *= _Impact.w;
                float cs = cos(_Cam.w), sn = sin(_Cam.w);
                d = float2(cs * d.x - sn * d.y, sn * d.x + cs * d.y) / max(1, _Cam.z);
                d.x /= _Impact.w;
                float2 uv = .5 + d + _Cam.xy;
                float4 a = tex2Dlod(_ActorTex, float4(uv, 0, 0));
                float id = a.w > 0 ? floor(a.z + 1e-4) : 0;
                if (id < .5 || id > 3.5) return base;
                if (_Link.w > .5)
                {
                    // 흑섬 합성의 깊이 버퍼 규칙: g/r*8이 종류 번호, 3 이상은 검은 본체.
                    float4 v = tex2D(_Occlude, uv);
                    if (v.r > .001 && floor(v.g / v.r * 8 + .5) >= 3) return base;
                }
                float2 to = _Impact.xy - uv;
                to.x *= _Impact.w;
                float dist = length(to);
                to /= max(1e-4, dist);
                float rim = 0;
                [unroll] for (int k = 0; k < 12; k++)
                {
                    float ang = k * .5235988;
                    float2 dir = float2(cos(ang), sin(ang));
                    float4 o = tex2Dlod(_ActorTex, float4(uv + dir * _Link.x * _ActorTex_TexelSize.xy, 0, 0));
                    float other = o.w > 0 ? floor(o.z + 1e-4) : 0;
                    if (abs(other - id) < .5) continue;
                    rim = max(rim, smoothstep(-.25, .65, dot(dir, to)));
                }
                float amount = rim * _Link.y * exp(-pow(dist / max(.01, _Link.z), 2));
                return float4(lerp(base.rgb, _LinkColor.rgb, saturate(amount)), 1);
            }
            ENDCG
        }
    }
}
