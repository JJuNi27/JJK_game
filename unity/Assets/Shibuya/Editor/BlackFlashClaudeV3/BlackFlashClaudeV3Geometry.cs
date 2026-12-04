using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    // 결정론적 형상: 시드 + 타격 후 시각(포즈 양자화)만으로 만든다. 프레임 난수·누적 상태가 없어 역순·반복 재생이 같다.
    internal sealed class BlackFlashClaudeV3Geometry : IDisposable
    {
        public const int BlackLayer = 31, EmitLayer = 30, SmokeLayer = 29;
        public const float KindMain = 3, KindNest = 4, KindChip = 5, KindSpeck = 6;

        readonly BlackFlashClaudeV3Profile p;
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

        public int BlackVertices => bv.Count;
        public int EmitVertices => ev.Count;
        public int SmokeVertices => sv.Count;
        public Bounds BlackBounds => black.bounds;
        public Mesh BlackMesh => black;
        public Material EmitMaterial => emitMat;
        public Material SmokeMaterial => smokeMat;

        public BlackFlashClaudeV3Geometry(BlackFlashClaudeV3Profile profile, Transform root)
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
            if (s == null || !s.isSupported) throw new InvalidOperationException("CLAUDE-V3 셰이더를 불러올 수 없습니다: " + n);
            return new Material(s) { name = "CLAUDE-V3 " + n, hideFlags = HideFlags.HideAndDontSave };
        }

        static Mesh NewMesh(string n)
        {
            var m = new Mesh { name = "CLAUDE-V3 " + n, hideFlags = HideFlags.HideAndDontSave };
            m.MarkDynamic();
            return m;
        }

        static GameObject Host(Transform root, Mesh mesh, Material mat, int layer)
        {
            var go = new GameObject("CLAUDE-V3 " + mesh.name) { hideFlags = HideFlags.HideAndDontSave, layer = layer };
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
        public void Sample(float age, Vector3 cameraPosition, ClaudeV3Layers layers)
        {
            float scale = Mathf.Max(.1f, p.timeScale);
            step = p.Step;
            poseIndex = step > 0 ? Mathf.FloorToInt(age / step + 1e-4f) : 0;
            pose = step > 0 ? poseIndex * step / scale : age / scale;
            t = age / scale;
            cam = cameraPosition;
            Clear();

            if ((layers & ClaudeV3Layers.L2) != 0 && p.waves != null && p.l2.Active(t))
            {
                int peakIndex = 0;
                for (int w = 0; w < p.waves.Length; w++)
                {
                    var wave = p.waves[w];
                    if (wave == null || !wave.enabled) continue;
                    if (!WaveTiming(wave, wave.peak ? peakIndex++ : -1, out float ign, out float hold, out float erase)) continue;
                    Wave(wave, w, ign, hold, erase, wave.peak && peakIndex > 1 && p.featSwaps);
                }
            }
            if ((layers & ClaudeV3Layers.L7) != 0 && p.l7.Active(t)) { Nest(); Orbs(); }
            if ((layers & ClaudeV3Layers.L5) != 0 && p.l5.Active(t)) { Chips(); Specks(); PeakSpecks(); Smoke(); }
            if ((layers & ClaudeV3Layers.L6) != 0 && p.l6.Active(t)) { Web(); Bolts(); Crawls(); }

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
        // 정점 세트 시간: 자동 교체면 간격마다 다음 세트가 점화되고, 이전 세트는 짧게 겹친 뒤 바깥부터 소거된다.
        // [개선] 연속 교체를 끄면 앞 두 세트만 V2 시간표로 동작한다.
        public bool WaveTiming(ClaudeV3StrokeWave w, int peakIndex, out float ign, out float hold, out float erase)
        {
            ign = w.ignite; hold = w.holdUntil; erase = w.eraseEnd;
            if (peakIndex < 0) return true;
            if (!p.featSwaps)
            {
                if (peakIndex == 0) { ign = 0; hold = .085f; erase = .13f; return true; }
                if (peakIndex == 1) { ign = .095f; hold = .2f; erase = .27f; return true; }
                return false;
            }
            if (!p.autoSwap) return true;
            int peaks = 0;
            foreach (var x in p.waves) if (x != null && x.enabled && x.peak) peaks++;
            float iv = p.swapInterval;
            ign = peakIndex * iv;
            bool last = peakIndex == peaks - 1;
            hold = last ? Mathf.Max(ign + iv, p.gradeHoldEnd) : ign + iv + p.swapOverlap * .3f;
            erase = hold + (last ? Mathf.Max(p.swapOverlap, .06f) : p.swapOverlap);
            return true;
        }

        // instant: 정점 교체 세트는 첫 포즈부터 전체 크기로 통째 등장한다 (성장 없이 교체)
        void Wave(ClaudeV3StrokeWave w, int wi, float wIgnite, float wHold, float wErase, bool instant = false)
        {
            if (t < wIgnite || t > wErase) return;
            float sz = p.size * p.l2.size;
            int seed = p.seed * 31 + w.seed * 7919 + wi;
            int total = Mathf.Max(0, w.dominant) + Mathf.Max(0, w.secondary);
            var dirs = new List<Vector3>();
            float az0 = H(seed, 1) * 360;
            for (int k = 0; k < total; k++)
            {
                Vector3 d;
                if (k < w.dominant)
                {
                    // 주획은 위아래 성분을 갖게 한다: 수평 자유 카메라 어느 방향에서도 짧게 눌리지 않는다.
                    float el = (k % 2 == 0 ? 1 : -1) * Mathf.Lerp(38, 62, H(seed, k, 3)) * Mathf.Deg2Rad;
                    float az = (az0 + k * w.dominantSeparation * Mathf.Lerp(.85f, 1.15f, H(seed, k, 4))) * Mathf.Deg2Rad;
                    d = new Vector3(Mathf.Cos(el) * Mathf.Cos(az), Mathf.Sin(el), Mathf.Cos(el) * Mathf.Sin(az));
                }
                else
                {
                    d = Dir(seed, k, 5);
                    for (int tries = 0; tries < 12; tries++)
                    {
                        bool close = false;
                        foreach (var e in dirs) if (Mathf.Abs(Vector3.Dot(e, d)) > .9f) close = true;
                        if (!close) break;
                        d = Dir(seed, k, 6 + tries);
                    }
                }
                dirs.Add(d.normalized);
            }

            for (int k = 0; k < total; k++)
            {
                bool dom = k < w.dominant;
                int ks = seed * 13 + k;
                float L = Mathf.Lerp(w.lengthMin, w.lengthMax, H(ks, 1)) * (dom ? 1 : w.secondaryScale * Mathf.Lerp(.75f, 1.2f, H(ks, 2))) * sz * p.strokeLengthScale;
                float W = w.widthMax * (dom ? 1 : Mathf.Lerp(.5f, .78f, H(ks, 3))) * sz * p.strokeWidthScale;
                bool through = dom || H(ks, 4) < .4f;
                float shortRatio = through ? w.shortSideRatio * Mathf.Lerp(.7f, 1.3f, H(ks, 5)) : Mathf.Lerp(.02f, .12f, H(ks, 5));
                float a = L * shortRatio / (1 + shortRatio), b = L - a;
                var d = dirs[k];
                var lat = Perp(d, ks, 7);
                var center = w.center * sz + lat * (w.passOffset * sz * S(ks, 8)) + Perp(d, ks, 9) * (w.passOffset * .5f * sz * S(ks, 10));

                // 시간: 보조 주획은 0–2 포즈 늦게, 1포즈에 72% → 다음 포즈 100% (빠른 시작)
                float stepEff = step > 0 ? step / Mathf.Max(.1f, p.timeScale) : 1f / 60;
                float ign = wIgnite + (instant ? (dom ? 0 : Mathf.Floor(H(ks, 11) * 2) * stepEff * .5f) : (dom ? (k == 0 ? 0 : stepEff) : Mathf.Floor(H(ks, 11) * 3) * stepEff));
                if (t < ign) continue;
                float tt = step > 0 ? Mathf.Max(ign, pose) : t;
                float grow = instant ? 1 : step > 0 ? (tt < ign + stepEff - 1e-4f ? .72f : 1) : 1 - Mathf.Exp(-(t - ign) / .012f) * .28f;
                float hold = wHold + (dom ? 0 : S(ks, 12) * stepEff * .5f);
                float e = Mathf.Clamp01((t - hold) / Mathf.Max(.001f, wErase - hold));
                if (e >= 1) continue;
                float ee = e * e * (3 - 2 * e);

                // 몸통 위치와 바깥 우선 소거 범위
                float up = Mathf.Lerp(a / L, 1, Mathf.Clamp01(w.bodyPosition));
                float uA = Mathf.Lerp(0, up, Mathf.Pow(ee, 1.4f) * .92f);
                float uB = Mathf.Lerp(1, up, Mathf.Pow(ee, 1.15f) * .92f);
                float widthEnv = Mathf.Pow(1 - ee, .55f);
                float lenA = a * grow, lenB = b * grow;

                // 꺾임: 고정 기본값 + 포즈 지터
                int nk = Mathf.Clamp(w.kinks, 0, 8);
                var ku = new float[nk];
                var ko = new Vector3[nk];
                for (int i = 0; i < nk; i++)
                {
                    ku[i] = (i + .5f + S(ks, 20 + i) * .3f) / nk;
                    var baseOff = Perp(d, ks, 30 + i) * (w.kinkAmount * L * S(ks, 40 + i));
                    var jit = Perp(d, ks * 3 + i, poseIndex) * (w.kinkAmount * L * w.jitter * J(ks, 50 + i));
                    ko[i] = baseOff * (1 + w.jitter * .5f * J(ks, 60 + i)) + jit;
                }

                // 척추 샘플 (u = 0 끝 A, 1 끝 B)
                const int Seg = 22;
                bool split = ee > .45f && nk > 0;
                int splitKink = nk > 0 ? Mathf.FloorToInt(H(ks, 70) * nk) : 0;
                float gapHalf = .035f + .05f * ee;
                for (int piece = 0; piece < (split ? 2 : 1); piece++)
                {
                    pts.Clear(); wid.Clear();
                    float u0 = uA, u1 = uB;
                    if (split)
                    {
                        float cut = ku[splitKink];
                        if (piece == 0) u1 = Mathf.Min(u1, cut - gapHalf); else u0 = Mathf.Max(u0, cut + gapHalf);
                        if (u1 - u0 < .02f) continue;
                    }
                    for (int i = 0; i <= Seg; i++)
                    {
                        float u = Mathf.Lerp(u0, u1, i / (float)Seg);
                        float s = Mathf.Lerp(-lenA, lenB, u);
                        var pos = center + d * s;
                        // 꺾임 오프셋: 부드러운 텐트 보간이 아니라 마디 사이 직선 (각진 번개 칼날)
                        Vector3 off = Vector3.zero;
                        for (int q = 0; q < nk; q++)
                        {
                            float prev = q == 0 ? 0 : ku[q - 1], next = q == nk - 1 ? 1 : ku[q + 1];
                            float wgt = u < ku[q] ? Mathf.InverseLerp(prev, ku[q], u) : 1 - Mathf.InverseLerp(ku[q], next, u);
                            off += ko[q] * Mathf.Clamp01(wgt);
                        }
                        pos += off * grow;
                        float prof = u < up ? Mathf.Pow(Mathf.Clamp01(u / up), .55f) : Mathf.Pow(Mathf.Clamp01((1 - u) / (1 - up)), .8f);
                        int seg = 0; for (int q = 0; q < nk; q++) if (u > ku[q]) seg++;
                        float notch = Mathf.Lerp(.74f, 1.12f, H(ks, 80 + seg)) * (1 + .12f * J(ks, 90 + seg));
                        pts.Add(pos); wid.Add(W * prof * notch * widthEnv);
                    }
                    RibbonBlack(KindMain, dom ? 1 : .6f);
                }

                // 곁가시: 꺾임 지점에서 바깥쪽으로. 포즈마다 일부가 깜박이며 길이가 바뀐다.
                if (ee < .6f)
                    for (int bI = 0; bI < Mathf.Min(w.barbs, nk); bI++)
                    {
                        if (J(ks, 100 + bI) < -.4f) continue;
                        float u = ku[bI];
                        if (u < uA || u > uB) continue;
                        float s = Mathf.Lerp(-lenA, lenB, u);
                        var rootP = center + d * s + ko[bI] * grow;
                        var side = (ko[bI].sqrMagnitude > 1e-6f ? ko[bI].normalized : lat);
                        var bd = (d * (u > a / L ? 1 : -1) * .7f + side * .8f).normalized;
                        float bl = L * Mathf.Lerp(.07f, .15f, H(ks, 110 + bI)) * (1 + .35f * J(ks, 120 + bI)) * (1 - ee);
                        Spike(rootP, rootP + bd * bl, W * .55f * widthEnv, KindMain, .4f);
                    }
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
