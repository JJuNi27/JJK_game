using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    // 결정론적 형상: 시드 + 타격 후 시각(포즈 양자화)만으로 만든다. 프레임 난수·누적 상태가 없어 역순·반복 재생이 같다.
    internal sealed class BlackFlashClaudeV4Geometry : IDisposable
    {
        public const int BlackLayer = 31, EmitLayer = 30, SmokeLayer = 29;
        public const float KindMain = 3, KindNest = 4, KindChip = 5, KindSpeck = 6;

        readonly BlackFlashClaudeV4Profile p;
        readonly Mesh black, emit, smoke;
        readonly GameObject[] hosts;
        readonly Material maskMat, emitMat, smokeMat;
        readonly List<Vector3> bv = new List<Vector3>(), ev = new List<Vector3>(), sv = new List<Vector3>();
        readonly List<Color> bc = new List<Color>(), ec = new List<Color>(), sc = new List<Color>();
        readonly List<Vector2> eu = new List<Vector2>(), su = new List<Vector2>(), eu2 = new List<Vector2>(), su2 = new List<Vector2>();
        readonly List<int> bt = new List<int>(), et = new List<int>(), st = new List<int>();
        static Vector3[] blob;
        static int[] blobTris;

        Vector3 cam;
        float t, step, pose;
        int poseIndex;

        public int Isolate = -1;   // 검증용: 한 파열만 생성
        public int BlackVertices => bv.Count;
        public int EmitVertices => ev.Count;
        public int SmokeVertices => sv.Count;
        public Bounds BlackBounds => black.bounds;
        public Mesh BlackMesh => black;
        public Material EmitMaterial => emitMat;
        public Material SmokeMaterial => smokeMat;

        public BlackFlashClaudeV4Geometry(BlackFlashClaudeV4Profile profile, Transform root)
        {
            p = profile;
            maskMat = Make(p.maskShader, "mask");
            emitMat = Make(p.emitShader, "emit");
            smokeMat = Make(p.emitShader, "smoke");
            emitMat.SetFloat("_Mode", 0); emitMat.SetFloat("_Src", 1); emitMat.SetFloat("_Dst", 1);
            smokeMat.SetFloat("_Mode", 1); smokeMat.SetFloat("_Src", 1); smokeMat.SetFloat("_Dst", 10);
            black = NewMesh("black"); emit = NewMesh("emit"); smoke = NewMesh("smoke");
            hosts = new[] { Host(root, black, maskMat, BlackLayer), Host(root, emit, emitMat, EmitLayer), Host(root, smoke, smokeMat, SmokeLayer) };
            BuildBlob();
        }

        static Material Make(Shader s, string n)
        {
            if (s == null || !s.isSupported) throw new InvalidOperationException("CLAUDE-V4 셰이더를 불러올 수 없습니다: " + n);
            return new Material(s) { name = "CLAUDE-V4 " + n, hideFlags = HideFlags.HideAndDontSave };
        }

        static Mesh NewMesh(string n)
        {
            var m = new Mesh { name = "CLAUDE-V4 " + n, hideFlags = HideFlags.HideAndDontSave };
            m.MarkDynamic();
            return m;
        }

        static GameObject Host(Transform root, Mesh mesh, Material mat, int layer)
        {
            var go = new GameObject("CLAUDE-V4 " + mesh.name) { hideFlags = HideFlags.HideAndDontSave, layer = layer };
            go.transform.SetParent(root, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go;
        }

        // ---------- 결정론적 난수 ----------
        static uint Mix(uint h)
        {
            h ^= h >> 16; h *= 0x7feb352d; h ^= h >> 15; h *= 0x846ca68b; h ^= h >> 16;
            return h;
        }
        static float H(int a, int b = 0, int c = 0, int d = 0)
        {
            uint h = Mix((uint)a * 0x9E3779B1u ^ Mix((uint)b * 0x85EBCA77u ^ Mix((uint)c * 0xC2B2AE3Du ^ Mix((uint)d + 0x27D4EB2Fu))));
            return (h & 0xFFFFFF) / 16777216f;
        }
        static float S(int a, int b = 0, int c = 0, int d = 0) => H(a, b, c, d) * 2 - 1;
        static Vector3 Dir(int a, int b = 0, int c = 0)
        {
            float z = S(a, b, c, 1), phi = H(a, b, c, 2) * Mathf.PI * 2, r = Mathf.Sqrt(Mathf.Max(0, 1 - z * z));
            return new Vector3(r * Mathf.Cos(phi), z, r * Mathf.Sin(phi));
        }
        static Vector3 Perp(Vector3 d, int a, int b = 0)
        {
            var o = Vector3.Cross(d, Mathf.Abs(d.y) < .9f ? Vector3.up : Vector3.right).normalized;
            var q = Vector3.Cross(d, o);
            float ang = H(a, b, 77) * Mathf.PI * 2;
            return o * Mathf.Cos(ang) + q * Mathf.Sin(ang);
        }

        // 포즈 지터: 간격 안에서는 같은 값. 간격 0이면 1/30 격자 사이를 부드럽게 보간한 연속 모드.
        float J(int a, int b = 0)
        {
            if (step > 0) return S(a, b, poseIndex, 991);
            float x = t * 30, f = x - Mathf.Floor(x);
            int i = Mathf.FloorToInt(x);
            return Mathf.Lerp(S(a, b, i, 991), S(a, b, i + 1, 991), f * f * (3 - 2 * f));
        }
        int PoseSeed => step > 0 ? poseIndex : Mathf.FloorToInt(t * 30);

        // ---------- 샘플 ----------
        public void Sample(float age, Vector3 cameraPosition, ClaudeV4Layers layers)
        {
            float scale = Mathf.Max(.1f, p.timeScale);
            step = p.Step;
            poseIndex = step > 0 ? Mathf.FloorToInt(age / step + 1e-4f) : 0;
            pose = step > 0 ? poseIndex * step / scale : age / scale;
            t = age / scale;
            cam = cameraPosition;
            Clear();

            if ((layers & ClaudeV4Layers.L2) != 0 && p.tears != null && p.l2.Active(t))
                for (int w = 0; w < p.tears.Length; w++)
                    if (p.tears[w] != null && p.tears[w].enabled && (Isolate < 0 || Isolate == w)) Tear(p.tears[w]);
            if ((layers & ClaudeV4Layers.L4) != 0 && p.featPressure && p.l4.Active(t)) Pressure();
            if ((layers & ClaudeV4Layers.L7) != 0 && p.l7.Active(t)) { Nest(); Orbs(); }
            if ((layers & ClaudeV4Layers.L5) != 0 && p.l5.Active(t)) { Chips(); Specks(); PeakSpecks(); Smoke(); }
            if ((layers & ClaudeV4Layers.L6) != 0 && p.l6.Active(t)) { Web(); Bolts(); Crawls(); }

            Apply(black, bv, bc, null, null, bt);
            Apply(emit, ev, ec, eu, eu2, et);
            Apply(smoke, sv, sc, su, su2, st);
        }

        public void SetVisibility(Texture visibility)
        {
            emitMat.SetTexture("_Visibility", visibility);
            smokeMat.SetTexture("_Visibility", visibility);
            smokeMat.SetColor("_SmokeGlow", p.smokeGlow);
        }

        void Clear()
        {
            bv.Clear(); bc.Clear(); bt.Clear();
            ev.Clear(); ec.Clear(); eu.Clear(); eu2.Clear(); et.Clear();
            sv.Clear(); sc.Clear(); su.Clear(); su2.Clear(); st.Clear();
        }

        static void Apply(Mesh m, List<Vector3> v, List<Color> c, List<Vector2> uv, List<Vector2> uv2, List<int> tris)
        {
            m.Clear();
            m.indexFormat = v.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            m.SetVertices(v);
            m.SetColors(c);
            if (uv != null) m.SetUVs(0, uv);
            if (uv2 != null) m.SetUVs(1, uv2);
            m.SetTriangles(tris, 0, false);
            m.bounds = new Bounds(Vector3.zero, Vector3.one * 60);
        }

        // ---------- 리본 (카메라를 향한 폭, 3D 척추) ----------
        readonly List<Vector3> pts = new List<Vector3>();
        readonly List<float> wid = new List<float>();

        Vector3 Side(Vector3 pos, Vector3 tangent)
        {
            var view = cam - pos;
            var s = Vector3.Cross(tangent, view);
            if (s.sqrMagnitude < 1e-8f) s = Vector3.Cross(tangent, Vector3.up);
            if (s.sqrMagnitude < 1e-8f) s = Vector3.Cross(tangent, Vector3.right);
            return s.normalized;
        }

        void RibbonBlack(float kind, float accent)
        {
            int n = pts.Count;
            if (n < 2) return;
            var col = new Color(kind / 8f, accent, 0, 1);
            int b0 = bv.Count;
            for (int i = 0; i < n; i++)
            {
                var tan = (pts[Mathf.Min(n - 1, i + 1)] - pts[Mathf.Max(0, i - 1)]).normalized;
                var s = Side(pts[i], tan) * (wid[i] * .5f);
                bv.Add(pts[i] - s); bv.Add(pts[i] + s);
                bc.Add(col); bc.Add(col);
            }
            for (int i = 0; i < n - 1; i++)
            {
                int a = b0 + i * 2;
                bt.Add(a); bt.Add(a + 1); bt.Add(a + 2);
                bt.Add(a + 1); bt.Add(a + 3); bt.Add(a + 2);
            }
        }

        void RibbonEmit(Color color, float core)
        {
            int n = pts.Count;
            if (n < 2) return;
            int b0 = ev.Count;
            for (int i = 0; i < n; i++)
            {
                var tan = (pts[Mathf.Min(n - 1, i + 1)] - pts[Mathf.Max(0, i - 1)]).normalized;
                var s = Side(pts[i], tan) * (wid[i] * .5f);
                ev.Add(pts[i] - s); ev.Add(pts[i] + s);
                ec.Add(color); ec.Add(color);
                eu.Add(new Vector2(-1, core)); eu.Add(new Vector2(1, core));
                eu2.Add(Vector2.zero); eu2.Add(Vector2.zero);
            }
            for (int i = 0; i < n - 1; i++)
            {
                int a = b0 + i * 2;
                et.Add(a); et.Add(a + 1); et.Add(a + 2);
                et.Add(a + 1); et.Add(a + 3); et.Add(a + 2);
            }
        }

        void Spike(Vector3 root, Vector3 tip, float width, float kind, float accent)
        {
            pts.Clear(); wid.Clear();
            pts.Add(root); wid.Add(width);
            pts.Add(Vector3.Lerp(root, tip, .45f)); wid.Add(width * .62f);
            pts.Add(tip); wid.Add(0);
            RibbonBlack(kind, accent);
        }

        // ---------- L2 검은 주획: 위계 있는 관통 주획 + 보조 주획, 큰 실루엣 유지 → 교체 ----------
        // ---------- L2 파열 개체: 같은 파열이 자기 골격을 유지한 채 단계별로 변형된다 ----------
        // 압축(짧고 굵음) → 늘어남 → 찢김 시작(틈) → 갈라짐(두 입술) → 분기 → 붕괴(마디) → 잔류
        // 시드로 정해지는 골격(마디 위치·굴곡 방향·가시·분기 위치)은 수명 내내 고정이고, 변하는 것은 연속 매개변수뿐이다.
        static float Key(float x, float t1, float t2, float t3, float t4, float t5, float t6,
                         float v0, float v1, float v2, float v3, float v4, float v5, float v6)
        {
            if (x <= 0) return v0;
            if (x < t1) return Mathf.Lerp(v0, v1, Ease(x / t1));
            if (x < t2) return Mathf.Lerp(v1, v2, Ease((x - t1) / (t2 - t1)));
            if (x < t3) return Mathf.Lerp(v2, v3, Ease((x - t2) / (t3 - t2)));
            if (x < t4) return Mathf.Lerp(v3, v4, Ease((x - t3) / (t4 - t3)));
            if (x < t5) return Mathf.Lerp(v4, v5, Ease((x - t4) / (t5 - t4)));
            return Mathf.Lerp(v5, v6, Ease((x - t5) / Mathf.Max(.001f, t6 - t5)));
        }
        static float Ease(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); }

        float Stage(float x, float v0, float v1, float v2, float v3, float v4, float v5, float v6) =>
            Key(x, p.stageStretch, p.stageTear, p.stageSplit, p.stageBranch, p.stageCollapse, p.stageEnd, v0, v1, v2, v3, v4, v5, v6);

        const int TearNodes = 6;   // 척추 제어점 (양 끝 고정)
        const int TearSeg = 34;
        readonly List<Vector3> inA = new List<Vector3>(), outA = new List<Vector3>(), inB = new List<Vector3>(), outB = new List<Vector3>();

        void Strip(List<Vector3> a, List<Vector3> b, float kind, float accent)
        {
            if (a.Count < 2) return;
            var col = new Color(kind / 8f, accent, 0, 1);
            int b0 = bv.Count;
            for (int i = 0; i < a.Count; i++) { bv.Add(a[i]); bv.Add(b[i]); bc.Add(col); bc.Add(col); }
            for (int i = 0; i < a.Count - 1; i++)
            {
                int k = b0 + i * 2;
                bt.Add(k); bt.Add(k + 1); bt.Add(k + 2);
                bt.Add(k + 1); bt.Add(k + 3); bt.Add(k + 2);
            }
        }

        void Tear(ClaudeV4Tear w)
        {
            float tq = step > 0 ? pose : t;
            float life = Mathf.Max(.1f, w.lifeScale);
            float x = (tq - w.ignite) / life;
            if (x >= 0 && x <= p.stageEnd && tq >= w.ignite) { Body(w, x, 1); return; }
            // 재점화: 잔류한 같은 파열이 작게 다시 벌어졌다 닫힌다 (새 도형이 아니다)
            if (w.reignite && tq >= p.reigniteAt && tq <= p.reigniteEnd)
            {
                float ph = (tq - p.reigniteAt) / Mathf.Max(.001f, p.reigniteEnd - p.reigniteAt);
                Body(w, Mathf.Lerp(p.stageTear, p.stageEnd * .92f, ph), .42f);
            }
        }

        void Body(ClaudeV4Tear w, float x, float scale)
        {
            float sz = p.size * p.l2.size * scale;
            int seed = p.seed * 131 + w.seed * 7919;
            float shapeX = p.featEvolve ? x : p.stageStretch;
            float L = w.length * sz * p.strokeLengthScale * Stage(shapeX, .34f, 1, 1.05f, .99f, 1.1f, 1.06f, 1.12f);
            float W = w.width * sz * p.strokeWidthScale * Stage(shapeX, 1.8f, 1.25f, 1.2f, 1.5f, 1.2f, .9f, .12f);
            if (!p.featEvolve) W *= 1 - Ease((x - p.stageCollapse) / Mathf.Max(.001f, p.stageEnd - p.stageCollapse));
            float gap = w.width * sz * w.opening * p.tearGapScale * Stage(shapeX, 0, 0, .22f, .85f, 1.15f, 1.3f, 1.4f);
            float grow = Stage(shapeX, 0, 0, .08f, .45f, 1, 1.1f, 1.1f) * p.branchLengthScale;
            float frag = p.featEvolve ? Ease((x - p.stageCollapse) / Mathf.Max(.001f, p.stageEnd - p.stageCollapse)) : 0;

            // 척추 방향 (회전은 연속)
            float az = w.azimuth * Mathf.Deg2Rad, el = w.elevation * Mathf.Deg2Rad;
            var d = new Vector3(Mathf.Cos(el) * Mathf.Cos(az), Mathf.Sin(el), Mathf.Cos(el) * Mathf.Sin(az));
            var axis = Perp(d, seed, 1);
            d = Quaternion.AngleAxis(w.spin * (p.featEvolve ? x / p.stageEnd : 0), axis) * d;
            var n1 = Perp(d, seed, 2);
            var n2 = Vector3.Cross(d, n1);
            float back = L * w.shortSideRatio / (1 + w.shortSideRatio), fore = L - back;
            var center = w.center * sz;

            // 제어점 오프셋: 단계마다 이전 오프셋에 변화를 누적해 연속적으로 비틀린다
            var node = new Vector3[TearNodes];
            float[] keyTimes = { 0, p.stageStretch, p.stageTear, p.stageSplit, p.stageBranch, p.stageCollapse, p.stageEnd };
            for (int k = 1; k < TearNodes - 1; k++)
            {
                var acc = (n1 * S(seed, k, 10) + n2 * S(seed, k, 11) * .6f) * .6f;
                var cur = acc; var prev = acc; float ta = 0, tb = 0;
                for (int stg = 1; stg < keyTimes.Length; stg++)
                {
                    prev = cur;
                    cur = prev * .75f + (n1 * S(seed, k, 20 + stg) + n2 * S(seed, k, 40 + stg) * .6f) * (stg >= 2 ? .8f : .35f);
                    ta = keyTimes[stg - 1]; tb = keyTimes[stg];
                    if (shapeX <= tb) break;
                }
                node[k] = Vector3.Lerp(prev, cur, Ease((shapeX - ta) / Mathf.Max(.001f, tb - ta))) * (w.bend * L);
            }

            Vector3 Spine(float u)
            {
                float f = Mathf.Clamp01(u) * (TearNodes - 1);
                int i = Mathf.Min(TearNodes - 2, Mathf.FloorToInt(f));
                return center + d * Mathf.Lerp(-back, fore, u) + Vector3.Lerp(node[i], node[i + 1], f - i);
            }

            float up = Mathf.Lerp(back / L, 1, .22f);          // 가장 굵은 곳 (타격점 바로 바깥)
            float openAt = Mathf.Clamp(Mathf.Lerp(back / L, 1, w.openAt), .1f, .9f);
            const float OpenSpan = .36f;

            // 마디: 붕괴 때 이 경계에서 끊어져 각 조각이 제자리에서 오그라든다
            var cuts = new[] { 0f, .17f + .05f * S(seed, 60), .36f + .05f * S(seed, 61), .55f + .05f * S(seed, 62), .76f + .05f * S(seed, 63), 1f };
            for (int c = 0; c < cuts.Length - 1; c++)
            {
                float ua = cuts[c], ub = cuts[c + 1];
                if (frag > 0)
                {
                    float mid = (ua + ub) * .5f, half = (ub - ua) * .5f * (1 - Ease(frag * 1.25f - H(seed, c, 64) * .25f) * .92f);
                    if (half < .006f) continue;
                    ua = mid - half; ub = mid + half;
                }
                int m = Mathf.Max(3, Mathf.CeilToInt((ub - ua) * TearSeg));
                inA.Clear(); outA.Clear(); inB.Clear(); outB.Clear();
                var drift = (n1 * S(seed, c, 65) + n2 * S(seed, c, 66)) * (frag * .55f * sz);
                for (int i = 0; i <= m; i++)
                {
                    float u = Mathf.Lerp(ua, ub, i / (float)m);
                    var pos = Spine(u) + drift;
                    var tan = (Spine(Mathf.Min(1, u + .02f)) - Spine(Mathf.Max(0, u - .02f))).normalized;
                    var side = Side(pos, tan);
                    float prof = u < up ? Mathf.Pow(Mathf.Clamp01(u / up), .6f) : Mathf.Pow(Mathf.Clamp01((1 - u) / (1 - up)), .85f);
                    // 가장자리 가시: 위치별로 고정된 값이라 시간이 지나도 같은 윤곽
                    int tooth = Mathf.FloorToInt(u * 17);
                    float na = Mathf.Lerp(.62f, 1.38f, H(seed, tooth, 70)), nb = Mathf.Lerp(.62f, 1.38f, H(seed, tooth, 71));
                    if (frag > 0) { float e = Mathf.Min(1, Mathf.Min(u - ua, ub - u) / Mathf.Max(.001f, (ub - ua) * .45f)); prof *= .25f + .75f * e; }
                    float hw = W * .5f * prof;
                    float q = (u - openAt) / OpenSpan;
                    float bump = q * q < 1 ? (1 - q * q) * (1 - q * q) : 0;
                    float g = gap * .5f * bump;
                    float serr = g * .55f * (H(seed, tooth, 72) - .35f);   // 찢긴 안쪽 가장자리
                    float lipA = g > 1e-4f ? Mathf.Lerp(1, .88f, bump) : 1, lipB = g > 1e-4f ? Mathf.Lerp(1, .68f, bump) : 1;
                    float ga = Mathf.Max(0, g + serr), gb = Mathf.Max(0, g - serr * .6f);
                    inA.Add(pos + side * ga); outA.Add(pos + side * (ga + hw * na * lipA));
                    inB.Add(pos - side * gb); outB.Add(pos - side * (gb + hw * nb * lipB));
                }
                Strip(inA, outA, KindMain, w.major ? 1 : .6f);
                Strip(inB, outB, KindMain, w.major ? 1 : .6f);
            }

            // 분기: 고정된 위치에서 자라나 척추를 따라 함께 움직이고, 자란 뒤 한 번 더 갈라진다
            if (grow > .02f)
                for (int b = 0; b < w.branches; b++)
                {
                    float u = Mathf.Lerp(.3f, .86f, (b + H(seed, b, 80) * .8f) / Mathf.Max(1, w.branches));
                    float sgn = H(seed, b, 81) < .5f ? 1 : -1;
                    var root = Spine(u);
                    var tan = (Spine(Mathf.Min(1, u + .03f)) - Spine(Mathf.Max(0, u - .03f))).normalized;
                    var side = Side(root, tan) * sgn;
                    float q = (u - openAt) / OpenSpan;
                    root += side * (gap * .5f * (q * q < 1 ? (1 - q * q) * (1 - q * q) : 0));
                    var dir = (tan * Mathf.Lerp(.55f, 1, H(seed, b, 82)) + side * Mathf.Lerp(.5f, 1.05f, H(seed, b, 83))).normalized;
                    var bend = (side * .8f - tan * .2f).normalized;
                    float bl = w.length * sz * p.strokeLengthScale * Mathf.Lerp(.11f, .23f, H(seed, b, 84)) * grow * (1 - frag * .35f);
                    float bw = w.width * sz * p.strokeWidthScale * .46f * (1 - frag * .9f);
                    var k1 = root + dir * bl * .38f + bend * bl * .1f * S(seed, b, 85);
                    var k2 = k1 + (dir + bend * .75f * S(seed, b, 86)).normalized * bl * .32f;
                    var k3 = k2 + (dir - bend * .55f * S(seed, b, 87)).normalized * bl * .3f;
                    if (bw > .004f && frag < .55f)
                    {
                        pts.Clear(); wid.Clear();
                        pts.Add(root); wid.Add(bw); pts.Add(k1); wid.Add(bw * .72f); pts.Add(k2); wid.Add(bw * .42f); pts.Add(k3); wid.Add(0);
                        RibbonBlack(KindMain, .5f);
                    }
                    else if (bw > .004f)
                    {
                        Spike(k1, Vector3.Lerp(k1, k2, .55f), bw * .6f, KindMain, .4f);
                        Spike(k2, Vector3.Lerp(k2, k3, .6f), bw * .4f, KindMain, .3f);
                    }
                    float fork = Ease((grow - .6f) / .4f);
                    if (fork > .05f && frag < .6f)
                    {
                        var fd = ((k2 - k1).normalized - bend * .9f).normalized;
                        Spike(k2, k2 + fd * bl * .34f * fork, bw * .46f, KindMain, .35f);
                    }
                }
        }

        // ---------- L4 흰 압력: 중심으로 빨려드는 쐐기 → 타격 방향으로 밀려나는 부채꼴 풍압 + 전단 호 ----------
        void Pressure()
        {
            float sz = p.size * p.l4.size;
            var strike = p.strikeDirection.normalized;
            var up = Mathf.Abs(strike.y) > .9f ? Vector3.forward : Vector3.up;
            var right = Vector3.Cross(up, strike).normalized;
            up = Vector3.Cross(strike, right);
            var view = cam.normalized;

            // 1. 수축: 바깥이 넓고 중심 쪽이 뾰족한 흰 쐐기가 안으로 달려든다
            if (t < p.convergeEnd && p.convergeStrength > 0)
            {
                float ph = t / Mathf.Max(.001f, p.convergeEnd);
                var screenR = Vector3.Cross(Vector3.up, view).normalized;
                var screenU = Vector3.Cross(view, screenR);
                for (int i = 0; i < 9; i++)
                {
                    int cs = p.seed * 41 + i * 331;
                    float a = (i + H(cs, 1) * .7f) / 9 * Mathf.PI * 2;
                    var d = screenR * Mathf.Cos(a) + screenU * Mathf.Sin(a) + view * S(cs, 2) * .35f;
                    d.Normalize();
                    float head = Mathf.Lerp(Mathf.Lerp(3.2f, 4.6f, H(cs, 3)), .35f, ph * ph) * sz;
                    float len = Mathf.Lerp(2.2f, 4.2f, H(cs, 4)) * sz * (1 - .5f * ph);
                    float wd = Mathf.Lerp(.28f, .7f, H(cs, 5)) * sz;
                    pts.Clear(); wid.Clear();
                    pts.Add(d * head); wid.Add(0);
                    pts.Add(d * (head + len * .55f)); wid.Add(wd * .55f);
                    pts.Add(d * (head + len)); wid.Add(wd);
                    RibbonEmit(p.streakColor * (p.convergeStrength * p.l4.strength * (.45f + .55f * ph)), .15f);
                }
            }

            // 2. 방향 풍압: 타격 방향으로 휘며 밀려나는 부채. 한 부채는 평행한 결 3가닥
            float cp = (t - p.coneStart) / Mathf.Max(.01f, p.coneLife);
            if (cp >= 0 && cp < 1 && p.coneStrength > 0)
            {
                float env = (cp < .12f ? cp / .12f : Mathf.Pow(1 - (cp - .12f) / .88f, 1.2f)) * p.coneStrength * p.l4.strength;
                float push = 1 - Mathf.Pow(1 - cp, 2.4f);
                for (int i = 0; i < p.coneCount; i++)
                {
                    int cs = p.seed * 43 + i * 419;
                    bool rear = i >= Mathf.CeilToInt(p.coneCount * .67f);
                    float spread = Mathf.Lerp(18, 62, H(cs, 1)) * Mathf.Deg2Rad;
                    float roll = (i * 2.39996f + H(cs, 2)) ;
                    var lateral = right * Mathf.Cos(roll) + up * Mathf.Sin(roll);
                    var d = (strike * (rear ? -1 : 1) * Mathf.Cos(spread) + lateral * Mathf.Sin(spread)).normalized;
                    float len = p.coneLength * sz * Mathf.Lerp(.55f, 1.15f, H(cs, 3)) * (rear ? .6f : 1);
                    float start = (.7f + 2.6f * push * Mathf.Lerp(.6f, 1.2f, H(cs, 4))) * sz;
                    var across = Vector3.Cross(d, view).normalized;
                    // 거친 속도 다발: 길이·시작·굵기가 제각각인 결 6가닥. 바깥 끝은 날카롭고 안쪽이 뭉툭하다
                    for (int strand = 0; strand < 6; strand++)
                    {
                        int ss = cs + strand * 53;
                        float off = S(ss, 5) * p.coneWidth * sz * (.35f + push * .8f);
                        float s0 = start + len * H(ss, 6) * .28f;
                        float sl = len * Mathf.Lerp(.3f, .95f, H(ss, 7));
                        float wd = p.coneWidth * sz * (strand == 0 ? .6f : Mathf.Lerp(.07f, .24f, H(ss, 8))) * (1 - cp * .5f);
                        pts.Clear(); wid.Clear();
                        for (int k = 0; k <= 6; k++)
                        {
                            float u = k / 6f;
                            var pos = d * (s0 + sl * u) + across * (off * (.4f + .6f * u)) + lateral * (u * u * sl * .14f);
                            pts.Add(pos);
                            float taper = u < .18f ? u / .18f : Mathf.Pow(1 - (u - .18f) / .82f, .9f);
                            wid.Add(wd * taper * Mathf.Lerp(.7f, 1.3f, H(ss, 20 + k)));
                        }
                        RibbonEmit(p.streakColor * (env * Mathf.Lerp(.55f, 1, H(ss, 9))), .25f);
                    }
                }
            }

            // 3. 전단 호: 타격 방향을 축으로 벌어지는 불완전한 흰 호
            float ap = (t - p.coneStart - .02f) / Mathf.Max(.01f, p.coneLife * .75f);
            if (ap >= 0 && ap < 1 && p.shearStrength > 0)
                for (int i = 0; i < 2; i++)
                {
                    int cs = p.seed * 47 + i * 523;
                    float radius = Mathf.Lerp(1, i == 0 ? 3.6f : 2.5f, 1 - (1 - ap) * (1 - ap)) * sz;
                    var c = strike * (i == 0 ? .35f : -.55f) * sz;
                    float a0 = H(cs, 1) * 6.283f, span = Mathf.Lerp(2.2f, 3.4f, H(cs, 2));
                    pts.Clear(); wid.Clear();
                    for (int k = 0; k <= 18; k++)
                    {
                        float u = k / 18f, a = a0 + span * u;
                        pts.Add(c + (right * Mathf.Cos(a) + up * Mathf.Sin(a)) * radius + strike * (u * .5f * sz));
                        wid.Add(.34f * sz * Mathf.Sin(Mathf.PI * u) * (1 - ap * .6f));
                    }
                    RibbonEmit(p.streakColor * (p.shearStrength * p.l4.strength * (1 - ap)), .4f);
                }
        }

        // ---------- L7 중심 파지직: 타격점에 들러붙은 여러 겹의 짧은 검붉은 방전. 포즈마다 새로 생성 ----------
        // 중심 파지직·응집체는 포즈 간격 안에서 완전히 같은 형상을 유지한다 (개수·폭·크기도 양자화 시각 사용).
        float Tq => step > 0 ? pose : t;

        void Nest()
        {
            float t = Tq;
            float sz = p.size * p.l7.size;
            float env = 0;
            int count = 0, phase = 0;
            float start = p.l7.start;
            if (t >= start && t <= p.nestEnd + p.nestFade)
            {
                env = t <= p.nestEnd ? 1 : 1 - (t - p.nestEnd) / Mathf.Max(.001f, p.nestFade);
                float rise = Mathf.Clamp01((t - start) / .02f);
                env *= Mathf.Lerp(.55f, 1, rise);
                count = Mathf.CeilToInt(p.nestCount * env);
                phase = 1;
            }
            if (p.featPeakDensity && t >= p.peakSpeckStart && t <= p.gradeHoldEnd) count += p.peakNestBonus;
            if (t >= p.reigniteAt && t <= p.reigniteEnd)
            {
                float ph = (t - p.reigniteAt) / Mathf.Max(.001f, p.reigniteEnd - p.reigniteAt);
                env = Mathf.Max(env, ph < .2f ? .85f + ph : Mathf.Pow(1 - ph, .7f));
                count = Mathf.Max(count, Mathf.CeilToInt(p.reigniteCount * env));
                phase = 2;
            }
            if (count <= 0) return;
            int ps = PoseSeed;
            float R = p.nestRadius * sz * (phase == 2 ? .8f : 1);
            for (int i = 0; i < count; i++)
            {
                int cs = p.seed * 7 + i * 131 + phase * 7001;
                var radial = Dir(cs, ps, 1);
                float rr = R * (.12f + .88f * Mathf.Pow(H(cs, ps, 2), .75f));
                var pos = radial * rr;
                var dir = Vector3.Cross(radial, Dir(cs, ps, 3)).normalized;
                int segs = 4 + Mathf.FloorToInt(H(cs, ps, 4) * 4);
                float wBase = p.nestWidth * sz * Mathf.Lerp(.7f, 1.35f, H(cs, ps, 5)) * Mathf.Lerp(.55f, 1, env);
                pts.Clear(); wid.Clear();
                pts.Add(pos); wid.Add(wBase * .3f);
                for (int s = 0; s < segs; s++)
                {
                    float turn = Mathf.Lerp(50, 115, H(cs, ps, 10 + s)) * (H(cs, ps, 20 + s) < .5f ? 1 : -1);
                    var axis = pos.sqrMagnitude > 1e-6f ? pos.normalized : radial;
                    dir = (Quaternion.AngleAxis(turn, axis) * dir + axis * S(cs, ps, 30 + s) * .35f).normalized;
                    pos += dir * p.nestSegment * sz * Mathf.Lerp(.55f, 1.4f, H(cs, ps, 40 + s));
                    // 반경 밖으로 크게 새지 않도록 안쪽으로 당긴다
                    if (pos.magnitude > R * 1.25f) pos = pos.normalized * R * 1.25f;
                    pts.Add(pos);
                    float taper = s == segs - 1 ? .25f : Mathf.Lerp(.75f, 1.15f, H(cs, ps, 50 + s));
                    wid.Add(wBase * taper);
                }
                bool blackCore = H(cs, ps, 6) < p.nestBlackRatio;
                if (blackCore) RibbonBlack(KindNest, 1);
                else RibbonEmit(p.nestHotColor * Mathf.Lerp(.7f, 1.25f, H(cs, ps, 7)) * Mathf.Lerp(.6f, 1, env), .6f);

                // 곁가지
                if (H(cs, ps, 8) < .45f && pts.Count > 3)
                {
                    var from = pts[2];
                    var bd = (Dir(cs, ps, 9) + from.normalized * .3f).normalized;
                    var mid = from + bd * p.nestSegment * sz * .7f;
                    var end = mid + (Dir(cs, ps, 11) * .5f + bd).normalized * p.nestSegment * sz * .6f;
                    pts.Clear(); wid.Clear();
                    pts.Add(from); wid.Add(wBase * .7f);
                    pts.Add(mid); wid.Add(wBase * .55f);
                    pts.Add(end); wid.Add(wBase * .15f);
                    if (blackCore) RibbonBlack(KindNest, .7f); else RibbonEmit(p.nestHotColor * .8f, .45f);
                }
            }
        }

        // ---------- L7 중심 응집체: 구체가 아니라 포즈마다 외곽이 일그러지는 검은 덩어리 ----------
        void Orbs()
        {
            float t = Tq;
            float sz = p.size * p.l7.size;
            for (int i = 0; i < p.orbCount; i++)
            {
                int os = p.seed * 17 + i * 977;
                float t0 = p.l7.start + .02f + H(os, 1) * .06f, t1 = p.orbEnd - H(os, 2) * .08f;
                if (t < t0 || t > t1) continue;
                float ph = (t - t0) / Mathf.Max(.001f, t1 - t0);
                float pop = ph < .12f ? Mathf.Lerp(.6f, 1.2f, ph / .12f) : ph > .8f ? Mathf.Lerp(1, 0, (ph - .8f) / .2f) : 1 + .1f * J(os, 3);
                float r = Mathf.Lerp(p.orbRadiusMin, p.orbRadiusMax, H(os, 4)) * sz * pop;
                var c = Dir(os, 5) * Mathf.Lerp(.15f, .6f, H(os, 6)) * sz + Dir(os, PoseSeed, 7) * .03f * sz;
                Blob(c, r, os, KindSpeck, .9f, .32f, 1.25f + .2f * J(os, 8));
            }
        }

        // ---------- L5 파편: 타격점에 붙어 튀다가 바깥으로 방출 ----------
        void Chips()
        {
            float sz = p.size * p.l5.size;
            int chipTotal = p.featPeakDensity ? p.chipCount : Mathf.Min(p.chipCount, 42);
            for (int i = 0; i < chipTotal; i++)
            {
                int cs = p.seed * 5 + i * 613;
                float appear = p.l5.start + H(cs, 1) * .06f;
                if (t < appear) continue;
                var cling = Dir(cs, 2) * p.chipClingRadius * sz * Mathf.Lerp(.2f, 1, Mathf.Sqrt(H(cs, 3)));
                float te = p.ejectStart + H(cs, 4) * p.ejectSpread;
                float size = Mathf.Lerp(p.chipSizeMin, p.chipSizeMax, Mathf.Pow(H(cs, 5), 2.2f)) * sz;
                Vector3 pos, vel = Vector3.zero;
                if (t < te)
                {
                    pos = cling + Dir(cs, PoseSeed, 6) * (.07f * sz);
                    size *= Mathf.Clamp01((t - appear) / .02f + .4f) * (1 + .15f * J(cs, 7));
                }
                else
                {
                    float dt = t - te;
                    if (dt > p.chipLife * Mathf.Lerp(.7f, 1.3f, H(cs, 8))) continue;
                    var dir = (cling.normalized + Dir(cs, 9) * .45f).normalized;
                    float v0 = Mathf.Lerp(p.ejectSpeedMin, p.ejectSpeedMax, H(cs, 10)) * sz;
                    float k = Mathf.Max(.01f, p.ejectDrag);
                    pos = cling + dir * v0 * (1 - Mathf.Exp(-k * dt)) / k + Vector3.down * (.5f * p.chipGravity * dt * dt);
                    vel = dir * v0 * Mathf.Exp(-k * dt) + Vector3.down * p.chipGravity * dt;
                    float life = p.chipLife * Mathf.Lerp(.7f, 1.3f, H(cs, 8));
                    size *= 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(life * .5f, life, dt));
                }
                if (size <= .002f) continue;
                Shard(pos, size, vel, cs, t);
            }
        }

        void Shard(Vector3 c, float size, Vector3 vel, int cs, float time)
        {
            // 늘어난 사면체. 속도 방향으로 잡아 늘려 움직임 번짐을 만든다.
            var rot = Quaternion.AngleAxis(time * Mathf.Lerp(300, 900, H(cs, 11)) * (H(cs, 12) < .5f ? 1 : -1), Dir(cs, 13)) * Quaternion.LookRotation(Dir(cs, 14), Dir(cs, 15));
            var v = new[] { new Vector3(0, 0, 1.6f), new Vector3(.9f, -.4f, -.6f), new Vector3(-.8f, -.5f, -.5f), new Vector3(.05f, .95f, -.4f) };
            float speed = vel.magnitude;
            var vd = speed > .01f ? vel / speed : Vector3.zero;
            float stretch = Mathf.Min(3.2f, speed * .045f);
            int b0 = bv.Count;
            var col = new Color(KindChip / 8f, .5f, 0, 1);
            for (int i = 0; i < 4; i++)
            {
                var q = rot * Vector3.Scale(v[i], new Vector3(1, Mathf.Lerp(.5f, 1, H(cs, 16)), Mathf.Lerp(1, 2.2f, H(cs, 17)))) * size;
                if (stretch > 0) q -= vd * Mathf.Max(0, Vector3.Dot(q, -vd)) * stretch;
                bv.Add(c + q); bc.Add(col);
            }
            int[] f = { 0, 1, 2, 0, 2, 3, 0, 3, 1, 1, 3, 2 };
            foreach (var i in f) bt.Add(b0 + i);
        }

        // ---------- L5 검붉은 잔류 점: 넓게 흩어져 맥동하다 터지듯 사라짐 ----------
        void Specks()
        {
            float sz = p.size * p.l5.size;
            for (int i = 0; i < p.speckCount; i++)
            {
                int ss = p.seed * 3 + i * 389;
                float t0 = Mathf.Lerp(p.speckSpawnStart, p.speckSpawnEnd, H(ss, 1));
                float life = p.speckLife * Mathf.Lerp(.6f, 1.4f, H(ss, 2));
                if (t < t0 || t > t0 + life) continue;
                float ph = (t - t0) / life;
                var d = Dir(ss, 3);
                float r0 = Mathf.Lerp(p.speckRadiusMin, p.speckRadiusMax, Mathf.Sqrt(H(ss, 4))) * sz;
                var c = d * (r0 + p.speckDrift * sz * Mathf.Sqrt(ph)) + Vector3.up * (.25f * sz * ph);
                float pop = ph < .08f ? Mathf.Lerp(.3f, 1.3f, ph / .08f) : ph > .85f ? (1 - ph) / .15f : 1 + .18f * J(ss, 5);
                float r = Mathf.Lerp(p.speckSizeMin, p.speckSizeMax, Mathf.Pow(H(ss, 6), 1.6f)) * sz * pop;
                if (r > .003f) Blob(c, r, ss, KindSpeck, .7f, .22f, 1);
            }
        }

        // 정점 잔류 점: 붉은 세계가 유지되는 동안 화면 넓게 동시에 터지는 검붉은 점
        void PeakSpecks()
        {
            if (!p.featPeakDensity) return;
            float sz = p.size * p.l5.size;
            for (int i = 0; i < p.peakSpeckCount; i++)
            {
                int ss = p.seed * 29 + i * 523;
                float t0 = Mathf.Lerp(p.peakSpeckStart, p.peakSpeckEnd, H(ss, 1));
                float life = p.peakSpeckLife * Mathf.Lerp(.6f, 1.4f, H(ss, 2));
                if (t < t0 || t > t0 + life) continue;
                float ph = (t - t0) / life;
                var d = Dir(ss, 3);
                float r0 = Mathf.Lerp(p.peakSpeckRadiusMin, p.peakSpeckRadiusMax, Mathf.Sqrt(H(ss, 4))) * sz;
                var c = d * (r0 + 1.2f * sz * ph);
                float pop = ph < .1f ? Mathf.Lerp(.4f, 1.35f, ph / .1f) : ph > .8f ? (1 - ph) / .2f : 1 + .2f * J(ss, 5);
                float r = Mathf.Lerp(p.speckSizeMin, p.speckSizeMax * 1.3f, Mathf.Pow(H(ss, 6), 1.5f)) * sz * pop;
                if (r > .003f) Blob(c, r, ss, KindSpeck, .7f, .3f, 1 + .25f * J(ss, 7));
            }
        }

        // 붉은 번개망: 정점 동안 중심 부근에서 바깥으로 뻗는 가는 방전. 포즈마다 새 경로.
        void Web()
        {
            if (!p.featWeb || t < p.webStart || t > p.webEnd) return;
            float sz = p.size * p.l6.size;
            float ph = (t - p.webStart) / Mathf.Max(.001f, p.webEnd - p.webStart);
            float env = ph < .1f ? .7f + 3 * ph : ph > .7f ? (1 - ph) / .3f : 1;
            int count = Mathf.CeilToInt(p.webCount * Mathf.Clamp01(env + .2f));
            int ps = PoseSeed;
            for (int i = 0; i < count; i++)
            {
                int ws = p.seed * 37 + i * 1201;
                var d0 = Dir(ws, ps, 1);
                var start = d0 * Mathf.Lerp(.2f, 1.2f, H(ws, ps, 2)) * sz;
                var dir = (d0 + Dir(ws, ps, 3) * .55f).normalized;
                float L = Mathf.Lerp(p.webLengthMin, p.webLengthMax, H(ws, ps, 4)) * sz;
                pts.Clear(); wid.Clear();
                var pos = start;
                pts.Add(pos); wid.Add(p.webWidth * sz * .8f);
                float done = 0;
                int k = 0;
                while (done < L && k < 24)
                {
                    float seg = Mathf.Lerp(.35f, .75f, H(ws, ps, 10 + k)) * sz;
                    var lateral = Perp(dir, ws * 3 + k, ps) * (.22f * sz * S(ws, ps, 40 + k));
                    pos += dir * seg + lateral;
                    done += seg; k++;
                    pts.Add(pos);
                    wid.Add(p.webWidth * sz * Mathf.Lerp(1, .3f, done / L) * Mathf.Lerp(.8f, 1.2f, H(ws, ps, 70 + k)));
                }
                wid[wid.Count - 1] = 0;
                var col = p.webColor * Mathf.Lerp(.55f, 1.15f, H(ws, ps, 5)) * Mathf.Clamp01(env);
                RibbonEmit(col, -.6f);
                if (H(ws, ps, 6) < .35f && pts.Count > 4)
                {
                    var from = pts[2];
                    var bd = (dir + Dir(ws, ps, 7)).normalized;
                    var mid = from + bd * .6f * sz;
                    var end = mid + (bd + Dir(ws, ps, 8) * .6f).normalized * .55f * sz;
                    pts.Clear(); wid.Clear();
                    pts.Add(from); wid.Add(p.webWidth * sz * .6f);
                    pts.Add(mid); wid.Add(p.webWidth * sz * .4f);
                    pts.Add(end); wid.Add(0);
                    RibbonEmit(col * .8f, -.4f);
                }
            }
        }

        static void BuildBlob()
        {
            if (blob != null) return;
            var v = new List<Vector3> { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            var f = new List<int> { 0, 2, 4, 2, 1, 4, 1, 3, 4, 3, 0, 4, 2, 0, 5, 1, 2, 5, 3, 1, 5, 0, 3, 5 };
            var cache = new Dictionary<long, int>();
            int Mid(int a, int b)
            {
                long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
                if (cache.TryGetValue(key, out int m)) return m;
                v.Add((v[a] + v[b]).normalized);
                cache[key] = v.Count - 1;
                return v.Count - 1;
            }
            var nf = new List<int>();
            for (int i = 0; i < f.Count; i += 3)
            {
                int a = f[i], b = f[i + 1], c = f[i + 2], ab = Mid(a, b), bc = Mid(b, c), ca = Mid(c, a);
                nf.AddRange(new[] { a, ab, ca, b, bc, ab, c, ca, bc, ab, bc, ca });
            }
            blob = v.ToArray();
            blobTris = nf.ToArray();
        }

        void Blob(Vector3 c, float r, int seed, float kind, float accent, float rough, float squash)
        {
            int b0 = bv.Count;
            var col = new Color(kind / 8f, accent, 0, 1);
            var rot = Quaternion.LookRotation(Dir(seed, 21), Dir(seed, 22));
            int ps = PoseSeed;
            for (int i = 0; i < blob.Length; i++)
            {
                float n = 1 + rough * S(seed, i, ps, 23);
                var q = blob[i] * n;
                q.y /= squash; q.x *= squash;
                bv.Add(c + rot * q * r); bc.Add(col);
            }
            foreach (var i in blobTris) bt.Add(b0 + i);
        }

        // ---------- L5 연무 ----------
        void Smoke()
        {
            float sz = p.size * p.l5.size;
            for (int i = 0; i < p.smokeCount; i++)
            {
                int ms = p.seed * 11 + i * 271;
                float t0 = p.smokeStart + H(ms, 1) * .08f;
                float life = p.smokeLife * Mathf.Lerp(.75f, 1.2f, H(ms, 2));
                if (t < t0 || t > t0 + life) continue;
                float ph = (t - t0) / life;
                var d = Dir(ms, 3); d.y = Mathf.Abs(d.y) * .5f + .1f; d.Normalize();
                var c = d * (.35f * sz + p.smokeTravel * sz * (1 - Mathf.Exp(-3 * ph))) + Vector3.up * (.4f * sz * ph);
                float s = Mathf.Lerp(p.smokeSizeStart, p.smokeSizeEnd, 1 - (1 - ph) * (1 - ph)) * sz * Mathf.Lerp(.8f, 1.2f, H(ms, 4));
                float a = p.smokeOpacity * Mathf.Clamp01(ph / .1f) * Mathf.Pow(1 - ph, 1.3f);
                var view = (cam - c).normalized;
                var right = Vector3.Cross(Vector3.up, view);
                if (right.sqrMagnitude < 1e-6f) right = Vector3.right;
                right.Normalize();
                var upv = Vector3.Cross(view, right);
                float ang = H(ms, 5) * 6.283f + ph * S(ms, 6);
                var rx = (right * Mathf.Cos(ang) + upv * Mathf.Sin(ang)) * s;
                var ry = (-right * Mathf.Sin(ang) + upv * Mathf.Cos(ang)) * s;
                int b0 = sv.Count;
                var col = new Color(p.smokeColor.r, p.smokeColor.g, p.smokeColor.b, a);
                var corners = new[] { -rx - ry, rx - ry, rx + ry, -rx + ry };
                var uvs = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) };
                for (int k = 0; k < 4; k++) { sv.Add(c + corners[k]); sc.Add(col); su.Add(uvs[k]); su2.Add(new Vector2(H(ms, 7), 1 - ph)); }
                st.Add(b0); st.Add(b0 + 1); st.Add(b0 + 2); st.Add(b0); st.Add(b0 + 2); st.Add(b0 + 3);
            }
        }

        // ---------- L6 방출 번개: 중심에서 바깥으로 선단이 뻗고, 깜박이며 뿌리부터 끊긴다 ----------
        Vector3 BoltPoint(int bs, float u, float L, Vector3 d, bool jitter)
        {
            int segs = Mathf.Max(3, Mathf.CeilToInt(L / .6f));
            float x = u * segs;
            int i = Mathf.FloorToInt(x);
            float f = x - i;
            Vector3 Off(int k)
            {
                if (k <= 0) return Vector3.zero;
                var o = Perp(d, bs, 200 + k) * (.24f * p.size * p.l6.size * S(bs, 300 + k));
                if (jitter) o += Perp(d, bs * 7 + k, PoseSeed) * (.12f * p.size * p.l6.size * J(bs, 400 + k));
                return o * Mathf.Min(1, k / 1.5f);
            }
            return d * (u * L) + Vector3.Lerp(Off(i), Off(i + 1), f);
        }

        void Bolts()
        {
            float sz = p.size * p.l6.size;
            for (int i = 0; i < p.boltCount; i++)
            {
                int bs = p.seed * 19 + i * 1543;
                float tl = (p.featPeakDensity ? p.boltStart : .15f) + H(bs, 1) * p.boltSpread;
                float life = p.boltTravel + p.boltLife * Mathf.Lerp(.75f, 1.25f, H(bs, 2));
                if (t < tl || t > tl + life) continue;
                float L = Mathf.Lerp(p.boltLengthMin, p.boltLengthMax, H(bs, 3)) * sz;
                var d = Dir(bs, 4);
                float head = 1 - Mathf.Pow(1 - Mathf.Clamp01((t - tl) / Mathf.Max(.001f, p.boltTravel)), 3);
                float tailStart = tl + p.boltTravel + (life - p.boltTravel) * .35f;
                float tail = Mathf.Clamp01((t - tailStart) / Mathf.Max(.001f, tl + life - tailStart));
                tail = tail * tail * (3 - 2 * tail);
                float u0 = .06f + tail * .9f, u1 = Mathf.Max(u0, head);
                if (u1 - u0 < .01f) continue;
                float flick = Mathf.Lerp(.55f, 1.2f, H(bs, PoseSeed, 5));
                if (H(bs, PoseSeed, 6) < .12f) flick *= .25f;
                pts.Clear(); wid.Clear();
                int n = Mathf.Max(6, Mathf.CeilToInt(L / .3f));
                for (int k = 0; k <= n; k++)
                {
                    float u = Mathf.Lerp(u0, u1, k / (float)n);
                    pts.Add(BoltPoint(bs, u, L, d, true));
                    float taper = Mathf.Lerp(1, .35f, u) * (k == n ? .2f : 1);
                    wid.Add(p.boltWidth * sz * taper * Mathf.Lerp(.85f, 1.15f, H(bs, k, PoseSeed)));
                }
                RibbonEmit(p.boltColor * flick, -.75f);
                // 곁가지 2개
                for (int b = 0; b < 2; b++)
                {
                    float ub = Mathf.Lerp(.25f, .8f, H(bs, 10 + b));
                    if (ub > u1 || ub < u0 || J(bs, 20 + b) < -.5f) continue;
                    var from = BoltPoint(bs, ub, L, d, true);
                    var bd = (d * .6f + Perp(d, bs, 30 + b) * .8f).normalized;
                    float bl = Mathf.Lerp(.6f, 1.4f, H(bs, 40 + b)) * sz;
                    pts.Clear(); wid.Clear();
                    pts.Add(from); wid.Add(p.boltWidth * sz * .6f);
                    pts.Add(from + bd * bl * .5f + Perp(bd, bs, PoseSeed + b) * .12f * sz); wid.Add(p.boltWidth * sz * .45f);
                    pts.Add(from + bd * bl); wid.Add(0);
                    RibbonEmit(p.boltColor * flick * .85f, -.5f);
                }
            }
        }

        // ---------- L6 잔류 방전: 방출 경로 위를 짧게 기어가며 재점화 ----------
        void Crawls()
        {
            if (p.boltCount <= 0) return;
            float sz = p.size * p.l6.size;
            for (int i = 0; i < p.crawlCount; i++)
            {
                int cs = p.seed * 23 + i * 811;
                float t0 = Mathf.Lerp(p.crawlStart, p.crawlEnd, H(cs, 1));
                float life = p.crawlLife * Mathf.Lerp(.8f, 1.5f, H(cs, 2));
                if (t < t0 || t > t0 + life) continue;
                float ph = (t - t0) / life;
                int bi = Mathf.FloorToInt(H(cs, 3) * p.boltCount);
                int bs = p.seed * 19 + bi * 1543;
                float L = Mathf.Lerp(p.boltLengthMin, p.boltLengthMax, H(bs, 3)) * sz;
                var d = Dir(bs, 4);
                float ua = Mathf.Lerp(.15f, .85f, H(cs, 4));
                var pos = BoltPoint(bs, ua, L, d, false);
                var dir = (d * S(cs, 5) + Perp(d, cs, 6)).normalized;
                pts.Clear(); wid.Clear();
                int segs = 3 + Mathf.FloorToInt(H(cs, 7) * 3);
                float segLen = p.crawlLength * sz / segs;
                pts.Add(pos); wid.Add(p.boltWidth * sz * .5f);
                for (int s = 0; s < segs; s++)
                {
                    dir = (Quaternion.AngleAxis(Mathf.Lerp(40, 100, H(cs, PoseSeed, 10 + s)) * (H(cs, PoseSeed, 20 + s) < .5f ? 1 : -1), Perp(dir, cs, 30 + s)) * dir).normalized;
                    pos += dir * segLen * Mathf.Lerp(.6f, 1.3f, H(cs, PoseSeed, 40 + s));
                    pts.Add(pos); wid.Add(p.boltWidth * sz * (s == segs - 1 ? .1f : .7f));
                }
                float env = Mathf.Sin(Mathf.Clamp01(ph) * Mathf.PI);
                RibbonEmit(p.boltColor * Mathf.Lerp(.5f, 1, env) * Mathf.Lerp(.6f, 1.1f, H(cs, PoseSeed, 50)), .25f);
            }
        }

        public void Dispose()
        {
            foreach (var h in hosts) if (h != null) Object.DestroyImmediate(h);
            foreach (var m in new[] { black, emit, smoke }) if (m != null) Object.DestroyImmediate(m);
            foreach (var m in new[] { maskMat, emitMat, smokeMat }) if (m != null) Object.DestroyImmediate(m);
        }
    }
}
