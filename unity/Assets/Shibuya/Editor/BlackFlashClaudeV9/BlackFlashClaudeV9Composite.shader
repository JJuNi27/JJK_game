Shader "Hidden/JJK/BlackFlashClaudeV9Composite"
{
    Properties
    {
        _MainTex("무대 색",2D)="black"{}
        _Matte("무대 깊이",2D)="black"{}
        _Own("검은 본체 깊이",2D)="black"{}
        _Visibility("합성 깊이",2D)="black"{}
        _Air("P-CT 색",2D)="black"{}
        _Emit("발광선",2D)="black"{}
        _Smoke("연무",2D)="black"{}
        _Flow("풍압 결",2D)="black"{}
        _GlowA("근접 발광",2D)="black"{}
        _GlowB("넓은 발광",2D)="black"{}
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        CGINCLUDE
        #include "UnityCG.cginc"
        sampler2D _MainTex, _Matte, _Own, _Visibility, _Air, _Emit, _Smoke, _Flow, _GlowA, _GlowB;
        float4 _MainTex_TexelSize, _Visibility_TexelSize;
        float4 _Impact;      // uv.xy, 깊이/20, 타격 깊이에서 1m의 화면 높이 비율
        float4 _BlurDir;     // 블러 방향(텍셀)
        float4 _Screen;      // 네거티브, 적색 그레이드, 방사 블러, 공간 수축
        float4 _Grade;       // 집중 반경(화면 높이), 가장자리 비율
        float4 _Shock;       // 반경 m, 세기, 두께 m
        float4 _Streak;      // 세기, 안쪽 m, 바깥 m, 밀도
        float4 _StreakColor;
        float4 _Field;       // 세기, 반경 m, 줄무늬, 포즈 시드
        float4 _FieldColor, _FieldHot;
        float4 _Glow;        // 근접 세기, 넓은 세기, 본체 발광 사용, 발광선 기여
        float4 _GlowColor;
        float4 _Rim;         // 세기, 폭 px, 포즈 시드
        float4 _RimColor, _BlackColor;
        float _BodyProtect;
        float _SmokeOcclude;  // V7: 먹물 덩어리가 붉은 후광·에너지장을 가리는 정도 (V6 = 0)   // 검은 몸체 위에 더하는 발광선·접촉광 비율 (V5 = 1)
        float4 _Contact;     // 세기, 크기 m, 가시 수, 회전
        float4 _ContactColor;
        float4 _Pop;         // 펑 고리: 반경 m, 세기, 두께 m, 끊김 시드(V8, 0 = 완전한 고리)
        float4 _AirP;        // 세기, 크기
        float4 _WorldDark, _WorldLight;  // V9 적색 세계 두 색 (_Grade.w > 0)
        float4 _PaintColor;
        float4 _Paint;       // V9: 덮어 칠하는 적색 띠 농도, 폭, 더하기 후광 배율
        float4 _Clear;       // V9: 풍압 앞면 m, 적색을 걷는 정도, 경계 폭 m
        float _SoftDepth;    // V9: 타격점 앞 바닥에서 공간 효과가 직선으로 잘리지 않게 한다
        float _ContactBody;  // 검은 본체 위 접촉광 비율 (V8 = _BodyProtect)
        float4 _Mode;        // 임팩트 방식(0 잉크 1 백지 2 흑백), 적색 방식(0 V2 1 정점 유지형), 블러 표본 수
        float4 _StrikeDir;   // 화면상 타격 방향 xy, 방향 강조
        float4 _Cam;         // 카메라 피드백: 이동 xy, 줌, 회전

        float Id(float4 v) { return v.r > .001 ? floor(v.g / v.r * 8 + .5) : 0; }
        float Depth(float4 v) { return v.r > .001 ? v.b / v.r : (v.g < -.001 ? v.a / -v.g : 1000); }
        float4 Near(float4 a, float4 b) { return Depth(a) <= Depth(b) ? a : b; }
        float Hash1(float x) { return frac(sin(x * 127.1 + 311.7) * 43758.5453); }
        float Hash2(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
        float VNoise(float x) { float i = floor(x), f = frac(x); f = f * f * (3 - 2 * f); return lerp(Hash1(i), Hash1(i + 1), f); }

        float4 Merge(v2f_img i) : SV_Target { return Near(tex2D(_Matte, i.uv), tex2D(_Own, i.uv)); }

        float4 GlowSource(v2f_img i) : SV_Target
        {
            float4 v = tex2D(_Visibility, i.uv);
            float id = Id(v), w = 0;
            if (_Glow.z > .5) w = id == 3 ? 1 : id == 4 ? .9 : id == 5 ? (_Paint.x > 0 ? .22 : .45) : id == 6 ? .75 : 0;
            float3 e = tex2D(_Emit, i.uv).rgb;
            w += _Glow.w * saturate(e.r * .35);
            return float4(w, 0, 0, 1);
        }

        float4 Blur(v2f_img i) : SV_Target
        {
            static const float k[5] = { .227027, .1945946, .1216216, .054054, .016216 };
            float s = tex2D(_MainTex, i.uv).r * k[0];
            [unroll] for (int j = 1; j < 5; j++)
                s += (tex2D(_MainTex, i.uv + _BlurDir.xy * j).r + tex2D(_MainTex, i.uv - _BlurDir.xy * j).r) * k[j];
            return float4(s, 0, 0, 1);
        }

        float3 Stage(float2 uv)
        {
            float3 c = tex2D(_MainTex, uv).rgb;
            if (_AirP.x > 0)
            {
                float2 src = _Impact.xy + (uv - _Impact.xy) / max(.05, _AirP.y);
                if (all(src >= 0) && all(src <= 1) && abs(Depth(tex2D(_Matte, uv)) - Depth(tex2D(_Matte, src))) < .045 && Depth(tex2D(_Matte, uv)) > _Impact.z - .018)
                    c += _AirP.x * (tex2D(_Air, src).rgb - tex2D(_MainTex, src).rgb);
            }
            return c;
        }

        // 왜곡의 목적지와 샘플 원본 모두 타격점보다 뒤의 무대일 때만 굴절한다 (전경·검은 본체 보호).
        float3 Refract(float2 uv, float2 target)
        {
            float4 v = tex2D(_Visibility, uv), n = tex2D(_Visibility, target);
            bool keep = Id(v) > 0 || Id(n) > 0 || min(Depth(v), Depth(n)) < _Impact.z - .021 || abs(Depth(v) - Depth(n)) > .043 || any(target < 0) || any(target > 1);
            return Stage(keep ? uv : target);
        }

        float4 Main(v2f_img i) : SV_Target
        {
            float2 uv = i.uv, delta = uv - _Impact.xy;
            float aspect = _Visibility_TexelSize.z / _Visibility_TexelSize.w;
            float2 metric = delta * float2(aspect, 1);
            float rs = length(metric);                     // 화면 높이 단위
            float rm = rs / max(1e-4, _Impact.w);          // 타격 깊이의 m
            float2 dirUV = delta / max(1e-5, rs) * float2(1 / aspect, 1);
            float ang = atan2(metric.y, metric.x);
            float4 v = tex2D(_Visibility, uv);
            float id = Id(v), depth = Depth(v);
            bool body = id >= 3;
            float behind = _SoftDepth > .5 ? smoothstep(-.2, -.02, depth - _Impact.z) : (depth > _Impact.z - .02 ? 1 : 0);

            // 1. 공간 수축 → 충격파 굴절 → 방사 블러
            float2 warp = delta * _Screen.w * exp(-rm / 3.5);
            float ring = exp(-pow((rm - _Shock.x) / max(.05, _Shock.z), 2));
            warp -= dirUV * ring * _Shock.y;
            float3 color = Refract(uv, uv + warp);
            if (_Screen.z > 0)
            {
                float3 acc = color; float wsum = 1;
                float k = _Screen.z * smoothstep(.02, .35, rs);
                int taps = _Mode.z > 7 ? 10 : 6;
                [loop] for (int j = 1; j <= taps; j++)
                {
                    float2 t = uv + warp - delta * k * j / taps;
                    float wt = _Mode.z > 7 ? 1 - .35 * j / taps : 1;
                    acc += Refract(uv, t) * wt; wsum += wt;
                }
                color = acc / wsum;
            }

            // 2. L0 적색: 타격점에 집중되고 화면 끝으로 갈수록 약한 그레이드
            if (_Screen.y > 0 && !body)
            {
                float lum = dot(color, float3(.2126, .7152, .0722));
                float3 red = lum * float3(1.45, .1, .12) + float3(.2, .005, .02);
                if (_Mode.y > .5)
                {
                    // 명암을 살린 빨강·검정 두 색: 어두운 곳은 검붉게, 밝은 곳은 선홍에서 분홍빛까지
                    float tt = saturate(pow(max(lum, 0), .85) * _Grade.z);
                    red = lerp(float3(.02, 0, .004), float3(1.25, .06, .08), tt);
                    red = lerp(red, float3(1.6, .5, .48), saturate(lum * 2.2 - 1.3));
                    if (_Mode.w > .5)
                    {
                        // V7 검붉은 이중톤: 어두운 곳은 거의 검정, 중간은 진한 빨강, 밝은 곳도 분홍으로 빠지지 않는다
                        float td = saturate(pow(max(lum, 0), 1.15) * _Grade.z);
                        red = lerp(float3(.006, 0, .002), float3(1.05, .015, .025), td);
                        if (_Grade.w > .5) red = lerp(_WorldDark.rgb, _WorldLight.rgb, td);
                    }
                }
                float m = lerp(_Grade.y, 1, exp(-pow(rs / max(.01, _Grade.x), 2)));
                if (_Clear.y > 0)
                {
                    m *= 1 - _Clear.y * (1 - smoothstep(-_Clear.z, 0, rm - _Clear.x));
                }
                color = lerp(color, red, saturate(_Screen.y * m));
            }

            // 3. L5 연무
            float4 sm = tex2D(_Smoke, uv);
            color = color * (1 - sm.a) + sm.rgb;

            // V9 풍압: 적색 세계 뒤, 검은 본체와 적색 띠 앞에 칠한다 → 흰 공기는 물들지 않고 파열은 묻히지 않는다
            float4 fl = tex2D(_Flow, uv);
            color = color * (1 - fl.a) + fl.rgb;

            // 4. L3 에너지장 + 본체 발광: 공간 자체가 붉게 물든다
            if (!body)
            {
                float streak = 1;
                if (_Field.z > 0)
                {
                    float n = VNoise(ang * 9.5 + _Field.w * 3.1) * .6 + VNoise(ang * 23 + _Field.w * 7.7) * .4;
                    streak = lerp(1, smoothstep(.25, .9, n) * 1.6, _Field.z);
                }
                float occ = 1 - sm.a * _SmokeOcclude;
                float f = occ * _Field.x * exp(-2.2 * pow(rm / max(.05, _Field.y), 2)) * streak * lerp(_SoftDepth > .5 ? .12 : .3, 1, behind);
                float3 fc = lerp(_FieldColor.rgb, _FieldHot.rgb, exp(-pow(rm / max(.05, _Field.y * .28), 2)));
                color += fc * f;
                float g = _Glow.x * tex2D(_GlowA, uv).r + _Glow.y * tex2D(_GlowB, uv).r * (.55 + .45 * exp(-pow(rm / 5, 2)));
                color += _GlowColor.rgb * g * occ * _Paint.z * (1 - .8 * fl.a * step(_Paint.z, .99));
                if (_Paint.x > 0)
                {
                    float pb = saturate(tex2D(_GlowA, uv).r * _Paint.y);
                    color = lerp(color, _PaintColor.rgb, saturate(pb * pb * (3 - 2 * pb) * _Paint.x));
                }
            }

            // 5. L4 흰 속도선: 각도 칸마다 다른 길이·밝기로 바깥으로 달린다
            if (_Streak.x > 0 && behind > 0 && !body)
            {
                float bins = max(4, _Streak.w);
                float a01 = (ang / 6.2831853 + .5) * bins;
                float bin = floor(a01), fr = frac(a01);
                float h = Hash1(bin + 17.3), h2 = Hash1(bin + 91.7);
                float ln = smoothstep(.42, 1, h) * pow(saturate(1 - abs(fr - .5) * 2 / (.25 + .5 * h2)), 2);
                float align = saturate(dot(metric / max(1e-5, rs), _StrikeDir.xy));
                ln *= 1 + _StrikeDir.z * align * align;
                float head = lerp(_Streak.y, _Streak.z, saturate(h2 * .4 + .6));
                float len = (_Streak.z - _Streak.y) * lerp(.35, .8, h);
                float mask = smoothstep(head - len, head - len * .6, rm) * (1 - smoothstep(head - .4, head, rm)) * step(_Streak.y, rm);
                color += _StreakColor.rgb * _Streak.x * ln * mask;
            }

            // 6. 검은 본체 + 비균일 외곽
            if (body) color = _BlackColor.rgb;
            else if (_Rim.x > 0)
            {
                float rim = 0, drop = 1;
                float px = _Visibility_TexelSize.w / 480;
                [unroll] for (int k = 0; k < 8; k++)
                {
                    float a = k * .78539816 + .39;
                    float2 o = float2(cos(a), sin(a)) * _Visibility_TexelSize.xy * px * _Rim.y;
                    float4 n1 = tex2D(_Visibility, uv + o * .9), n2 = tex2D(_Visibility, uv + o * 1.9);
                    if (Id(n1) == 3 || Id(n1) == 4 || Id(n2) == 3 || Id(n2) == 4) drop = 0;
                    if (Id(n1) >= 3 && Depth(n1) < depth - .0005) rim = max(rim, 1);
                    if (Id(n2) >= 3 && Depth(n2) < depth - .0005) rim = max(rim, .55 * saturate(n2.a + .2));
                }
                float rv = .7 + .6 * Hash2(floor(uv * float2(aspect, 1) * 42) + _Rim.z);
                // V9: 잔류 방울은 테를 낮춰 붉은 구슬로 보이지 않게 한다
                if (_Paint.x > 0 && drop > .5) rim *= .5;
                color = lerp(color, _RimColor.rgb * rv, saturate(rim * _Rim.x));
            }

            // 7. 발광선 (L6, L7)
            color += tex2D(_Emit, uv).rgb * (body ? _BodyProtect : 1);

            // 8. L0 네거티브: 흰 종이 위 검은 잉크. 검은 본체는 끝까지 검정
            if (_Screen.x > 0)
            {
                float gray = dot(color, float3(.2126, .7152, .0722));
                float3 fx = body ? gray * .15 : saturate(.95 - gray * 1.15);
                if (_Mode.x > 1.5) fx = body ? 0 : saturate((gray - .5) * 1.8 + .55);
                else if (_Mode.x > .5) fx = body ? .72 : lerp(.93, 1, saturate(gray));
                color = lerp(color, fx, saturate(_Screen.x));
            }

            // 9. L1 접촉광: 화면 처리 뒤에 합성해 반전에 묻히지 않는다
            if (_Contact.x > 0)
            {
                float s = max(.02, _Contact.y);
                float core = exp(-3 * pow(rm / s, 2));
                float sp = 0;
                if (_Contact.z > 0) sp = pow(saturate(cos((ang - _Contact.w) * _Contact.z * .5)), 60) * exp(-rm / (s * 2.6)) * (.6 + .4 * Hash1(floor((ang - _Contact.w) * _Contact.z / 6.2831853 + .5)));
                float fg = body ? _ContactBody : (_SoftDepth > .5 ? lerp(.15, 1, behind) : (depth < _Impact.z - .03 ? .15 : 1));
                color += _ContactColor.rgb * _Contact.x * (core + sp) * fg;
            }
            if (_Pop.y > 0)
            {
                float pr = exp(-pow((rm - _Pop.x) / max(.03, _Pop.z), 2));
                float fg2 = depth < _Impact.z - .03 && !body ? .15 : (body ? _BodyProtect : 1);
                // V8: _Pop.w > 0 이면 낮은 주파수 각도 노이즈로 고리를 끊어 부분 호로 만든다 (완전한 원 = 마법진 인상 방지)
                float brk = _Pop.w > 0 ? smoothstep(.32, .62, VNoise(ang * 2.2 + _Pop.w)) : 1;
                color += _ContactColor.rgb * _Pop.y * pr * fg2 * (.75 + .25 * VNoise(ang * 14)) * brk;
            }
            return float4(color, 1);
        }
        // 카메라 피드백: 합성된 화면의 줌 펀치·흔들림·회전. 줌 여유 안에서만 이동해 가장자리가 비지 않는다.
        float4 CameraPass(v2f_img i) : SV_Target
        {
            float2 c = float2(.5, .5), d = i.uv - c;
            float aspect = _MainTex_TexelSize.z / _MainTex_TexelSize.w;
            d.x *= aspect;
            float cs = cos(_Cam.w), sn = sin(_Cam.w);
            d = float2(cs * d.x - sn * d.y, sn * d.x + cs * d.y) / max(1, _Cam.z);
            d.x /= aspect;
            return tex2D(_MainTex, c + d + _Cam.xy);
        }
        ENDCG
        Pass { CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment Merge
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment GlowSource
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment Blur
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment Main
            #pragma target 3.5
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment CameraPass
            ENDCG }
    }
}
