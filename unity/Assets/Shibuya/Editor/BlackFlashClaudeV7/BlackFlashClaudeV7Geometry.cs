using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    // 결정론적 형상: 시드 + 타격 후 시각(포즈 양자화)만으로 만든다. 프레임 난수·누적 상태가 없어 역순·반복 재생이 같다.
    internal sealed class BlackFlashClaudeV7Geometry : IDisposable
    {
        public const int BlackLayer = 31, EmitLayer = 30, SmokeLayer = 29;
        public const float KindMain = 3, KindNest = 4, KindChip = 5, KindSpeck = 6;

        readonly BlackFlashClaudeV7Profile p;
        readonly Mesh black, emit, smoke;
        readonly GameObject[] hosts;
        readonly Material maskMat, emitMat, smokeMat;
        readonly List<Vector3> bv = new List<Vector3>(), ev = new List<Vector3>(), sv = new List<Vector3>();
        readonly List<Vector2> bu = new List<Vector2>();   // V6: 검은 몸체 길이·폭 좌표 (먹물 질감용)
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

        public BlackFlashClaudeV7Geometry(BlackFlashClaudeV7Profile profile, Transform root)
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
            if (s == null || !s.isSupported) throw new InvalidOperationException("CLAUDE-V7 셰이더를 불러올 수 없습니다: " + n);
            return new Material(s) { name = "CLAUDE-V7 " + n, hideFlags = HideFlags.HideAndDontSave };
        }

        static Mesh NewMesh(string n)
        {
            var m = new Mesh { name = "CLAUDE-V7 " + n, hideFlags = HideFlags.HideAndDontSave };
            m.MarkDynamic();
            return m;
        }

        static GameObject Host(Transform root, Mesh mesh, Material mat, int layer)
        {
            var go = new GameObject("CLAUDE-V7 " + mesh.name) { hideFlags = HideFlags.HideAndDontSave, layer = layer };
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
        public void Sample(float age, Vector3 cameraPosition, ClaudeV7Layers layers)
        {
            float scale = Mathf.Max(.1f, p.timeScale);
            step = p.Step;
            poseIndex = step > 0 ? Mathf.FloorToInt(age / step + 1e-4f) : 0;
            pose = step > 0 ? poseIndex * step / scale : age / scale;
            t = age / scale;
            cam = cameraPosition;
            Clear();

            if (p.featSphere) { ActiveIdents.Clear(); if ((layers & ClaudeV7Layers.L2) != 0 && p.l2.Active(t)) LongBolts(); }
            else if (p.featRedraw) { if ((layers & ClaudeV7Layers.L2) != 0 && p.l2.Active(t)) Strokes(); else ActiveIdents.Clear(); }
            else if ((layers & ClaudeV7Layers.L2) != 0 && p.waves != null && p.l2.Active(t))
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
            if ((layers & ClaudeV7Layers.L4) != 0 && p.l4.Active(t)) PressureLayer();
            if ((layers & ClaudeV7Layers.L7) != 0 && p.l7.Active(t)) { if (p.featSphere) Sphere(); else { Nest(); Orbs(); } }
            if ((layers & ClaudeV7Layers.L5) != 0 && p.l5.Active(t)) { Chips(); Specks(); PeakSpecks(); Smoke(); }
            if ((layers & ClaudeV7Layers.L6) != 0 && p.l6.Active(t)) { Web(); Bolts(); Crawls(); }

            while (bu.Count < bv.Count) bu.Add(Vector2.zero);
            Apply(black, bv, bc, bu, null, bt);
            maskMat.SetFloat("_InkEdge", p.featInk ? p.inkEdge : 0);
            maskMat.SetFloat("_InkTip", p.featInk ? p.inkTip : 0);
            maskMat.SetFloat("_InkScale", p.inkScale);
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
            bv.Clear(); bc.Clear(); bt.Clear(); bu.Clear();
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
        public bool WaveTiming(ClaudeV7StrokeWave w, int peakIndex, out float ign, out float hold, out float erase)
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
        void Wave(ClaudeV7StrokeWave w, int wi, float wIgnite, float wHold, float wErase, bool instant = false)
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

        // ================= V5: 방향 다발 + 같은 파열의 불규칙한 다시 그리기 =================
        // 관찰(레퍼런스): 큰 획은 처음부터 다 그려진 상태로 나타나고, 같은 자리·방향을 약 66–133ms 유지하며 1–2프레임마다 윤곽이 다시 그려진다.
        // 구현 가설: 다발마다 슬롯을 두고, 슬롯마다 개체가 이어진다. 개체는 기준점·방향·대략 길이를 유지하고, 다시 그릴 때마다 폭·길이·윤곽·끝·가시·굴곡이 바뀐다.
        // 슬롯마다 수명이 달라 한 프레임에 일부는 유지, 일부는 교체된다. 성장·분기 생애 주기는 없다.
        public struct V5Ident { public int family, slot, id, s0, s1, step; public bool death; }
        public readonly List<V5Ident> ActiveIdents = new List<V5Ident>();
        public int IsolateFamily = -1, IsolateSlot = -1;
        public float WidthSum; public int WidthCount;   // 검증용: 그려진 획 폭 합계

        float RS => Mathf.Max(1f / 120, p.redrawStep);

        void Strokes()
        {
            ActiveIdents.Clear();
            if (p.families == null) return;
            int k = Mathf.FloorToInt(t / RS + 1e-4f);
            int sEnd = Mathf.Max(1, Mathf.RoundToInt(p.strokeEnd / RS));
            int lifeMin = Mathf.Max(1, Mathf.RoundToInt(p.lifeMin / RS)), lifeMax = Mathf.Max(lifeMin, Mathf.RoundToInt(p.lifeMax / RS));
            int resSteps = p.featInk ? Mathf.CeilToInt(p.inkResidue / RS) : 0;
            if (k < sEnd + resSteps)
                for (int f = 0; f < p.families.Length; f++)
                {
                    var F = p.families[f];
                    if (F == null || !F.enabled || (IsolateFamily >= 0 && IsolateFamily != f)) continue;
                    for (int j = 0; j < F.slots; j++)
                    {
                        if (IsolateSlot >= 0 && IsolateSlot != j) continue;
                        int fs = p.seed * 97 + f * 7001 + j * 131;
                        int s = Mathf.RoundToInt(F.startDelay / RS) + (H(fs, 1) < .5f ? 0 : 1);
                        for (int seq = 0; seq < 64 && s < sEnd; seq++)
                        {
                            int id = fs * 17 + seq * 389;
                            int life = lifeMin + Mathf.FloorToInt(H(id, 2) * (lifeMax - lifeMin + 1));
                            int s1 = Mathf.Min(sEnd, s + life);
                            if (resSteps > 0 && k >= s1 && t - s1 * RS < p.inkResidue)
                                InkResidue(F, id, (t - s1 * RS) / p.inkResidue);
                            if (k >= s && k < s1)
                            {
                                bool lastStep = k == s1 - 1;
                                bool death = lastStep && (s1 == sEnd || H(id, 3) < p.thinDeathChance);
                                int cadence = H(id, 4) < p.holdChance ? 2 : 1;
                                ActiveIdents.Add(new V5Ident { family = f, slot = j, id = id, s0 = s, s1 = s1, step = (k - s) / cadence, death = death });
                                DrawStroke(F, id, (k - s) / cadence, 1, death);
                            }
                            s = s1 + (H(id, 5) < p.gapChance ? 1 : 0);
                            if (s > k) break;
                        }
                    }
                }
            // 재점화: 큰 다발 두 개에 작은 개체가 잠깐 다시 그려진다 (새 화면 반전 없음)
            if (p.reigniteScale > 0 && t >= p.reigniteAt && IsolateSlot < 0)
            {
                int kr = Mathf.FloorToInt((t - p.reigniteAt) / RS + 1e-4f);
                if (kr < 3)
                    for (int f = 0; f < Mathf.Min(2, p.families.Length); f++)
                        if (p.families[f] != null && p.families[f].enabled && (IsolateFamily < 0 || IsolateFamily == f))
                            DrawStroke(p.families[f], p.seed * 53 + f * 977 + 424242, kr, p.reigniteScale, kr == 2);
            }
        }

        // V6 먹물 잔흔: 사라진 파열 자리에 흐린 검붉은 번짐과 작은 먹물 방울이 잠깐 남는다 (관찰: 애니메이션 14.9–15.1초)
        void InkResidue(ClaudeV7Family F, int id, float ph)
        {
            if (ph < 0 || ph >= 1) return;
            float sz = p.size * p.l2.size;
            var dir0 = Sph(F.azimuth + S(id, 10) * F.parallelSpread, F.elevation + S(id, 11) * F.parallelSpread);
            var n1 = Perp(dir0, id, 12);
            var n2 = Vector3.Cross(dir0, n1);
            float r = H(id, 13);
            int kind = r < F.curveChance ? 1 : r < F.curveChance + F.broadChance ? 2 : r < F.curveChance + F.broadChance + F.chipChance ? 3 : 0;
            if (kind == 3) return;
            float L0 = Mathf.Lerp(F.lengthMin, F.lengthMax, H(id, 14)) * sz * p.strokeLengthScale * (kind == 2 ? .32f : 1);
            float W0 = Mathf.Lerp(F.widthMin, F.widthMax, H(id, 15)) * sz * p.strokeWidthScale * (p.featThin ? F.thinScale : 1) * (kind == 2 ? 2.3f : 1);
            var anchor = F.offset * sz + n1 * (S(id, 16) * F.lateralSpread * sz) + n2 * (S(id, 17) * F.depthSpread * sz);
            float u0 = Mathf.Lerp(.22f, .78f, H(id, 18));
            var mid = anchor + dir0 * ((.5f - u0) * L0) + n1 * (ph * .25f * sz);
            // 흐린 번짐 (연무 경로, 붉은 반사광 없음)
            var view = (cam - mid).normalized;
            var ax = (dir0 - view * Vector3.Dot(dir0, view));
            if (ax.sqrMagnitude < 1e-4f) ax = n1;
            ax.Normalize();
            var ay = Vector3.Cross(view, ax).normalized;
            float hl = L0 * .42f * (1 + ph * .15f), hw = W0 * p.inkSmudgeWidth * (.6f + ph * .8f);
            float a = p.inkSmudgeOpacity * Mathf.Pow(1 - ph, 1.4f);
            int i0 = sv.Count;
            var col = new Color(p.inkSmudgeColor.r, p.inkSmudgeColor.g, p.inkSmudgeColor.b, a);
            sv.Add(mid - ax * hl - ay * hw); sv.Add(mid + ax * hl - ay * hw); sv.Add(mid + ax * hl + ay * hw); sv.Add(mid - ax * hl + ay * hw);
            su.Add(new Vector2(0, 0)); su.Add(new Vector2(1, 0)); su.Add(new Vector2(1, 1)); su.Add(new Vector2(0, 1));
            for (int k = 0; k < 4; k++) { sc.Add(col); su2.Add(new Vector2(H(id, 300), 0)); }
            st.Add(i0); st.Add(i0 + 1); st.Add(i0 + 2); st.Add(i0); st.Add(i0 + 2); st.Add(i0 + 3);
            // 작은 먹물 방울: 몸체 자리에서 옆으로 흩어지며 줄어든다
            for (int b = 0; b < p.inkDropCount; b++)
            {
                float u = Mathf.Lerp(.15f, .85f, H(id, 310 + b));
                var c = anchor + dir0 * ((u - u0) * L0) + (n1 * S(id, 320 + b) + n2 * S(id, 330 + b) * .5f).normalized * (W0 * .6f + ph * .6f * sz);
                float rad = W0 * Mathf.Lerp(.22f, .42f, H(id, 340 + b)) * (1 - ph);
                if (rad > .004f) Blob(c, rad, id * 7 + b, KindSpeck, .5f, .35f, 1.9f);
            }
        }

        static Vector3 Sph(float azDeg, float elDeg)
        {
            float az = azDeg * Mathf.Deg2Rad, el = elDeg * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(el) * Mathf.Cos(az), Mathf.Sin(el), Mathf.Cos(el) * Mathf.Sin(az));
        }

        // V6: 정점 색 b = 먹물 시드(0이면 질감 없음), a = 1 - 먹물 깎임. uv = (길이 위치, 중심 0 → 가장자리 1)
        void Strip2(List<Vector3> a, List<Vector3> b, float kind, float accent, List<float> us = null, float seed = 0, float dissolve = 0)
        {
            if (a.Count < 2) return;
            var col = new Color(kind / 8f, accent, seed, 1 - dissolve);
            while (bu.Count < bv.Count) bu.Add(Vector2.zero);
            int b0 = bv.Count;
            for (int i = 0; i < a.Count; i++)
            {
                bv.Add(a[i]); bv.Add(b[i]); bc.Add(col); bc.Add(col);
                float u = us != null && i < us.Count ? us[i] : 0;
                bu.Add(new Vector2(u, 0)); bu.Add(new Vector2(u, 1));
            }
            for (int i = 0; i < a.Count - 1; i++)
            {
                int q = b0 + i * 2;
                bt.Add(q); bt.Add(q + 1); bt.Add(q + 2);
                bt.Add(q + 1); bt.Add(q + 3); bt.Add(q + 2);
            }
        }

        readonly List<Vector3> cL = new List<Vector3>(), eL = new List<Vector3>(), cR = new List<Vector3>(), eR = new List<Vector3>();
        readonly List<float> uL = new List<float>();

        void DrawStroke(ClaudeV7Family F, int id, int redraw, float scale, bool death)
        {
            float sz = p.size * p.l2.size * scale;
            // ---- 개체 고정값 (수명 동안 유지) ----
            var dir0 = Sph(F.azimuth + S(id, 10) * F.parallelSpread, F.elevation + S(id, 11) * F.parallelSpread);
            var n1 = Perp(dir0, id, 12);
            var n2 = Vector3.Cross(dir0, n1);
            float r = H(id, 13);
            int kind = r < F.curveChance ? 1 : r < F.curveChance + F.broadChance ? 2 : r < F.curveChance + F.broadChance + F.chipChance ? 3 : 0;
            float L0 = Mathf.Lerp(F.lengthMin, F.lengthMax, H(id, 14)) * sz * p.strokeLengthScale;
            float W0 = Mathf.Lerp(F.widthMin, F.widthMax, H(id, 15)) * sz * p.strokeWidthScale;
            if (p.featThin) W0 *= F.thinScale * Mathf.Lerp(1 - p.thinJitter, 1 + p.thinJitter * .6f, H(id, 22));
            if (kind == 2) { L0 *= .32f; W0 *= 2.3f; }
            if (kind == 3) { L0 *= .24f; W0 *= .55f; }
            var anchor = F.offset * sz + n1 * (S(id, 16) * F.lateralSpread * sz) + n2 * (S(id, 17) * F.depthSpread * sz);
            float u0 = Mathf.Lerp(.22f, .78f, H(id, 18));
            float body = Mathf.Lerp(.28f, .72f, H(id, 19));
            float curveSign = H(id, 20) < .5f ? 1 : -1;
            float bend0 = Mathf.Lerp(.035f, .095f, H(id, 21));

            // ---- 다시 그릴 때마다 바뀌는 값 ----
            int ps = id * 31 + redraw * 7919 + 17;
            float aj = p.angleJitter;
            var d = Quaternion.AngleAxis(S(ps, 1) * aj, n1) * (Quaternion.AngleAxis(S(ps, 2) * aj, n2) * dir0);
            float L = L0 * (1 + S(ps, 3) * p.lengthJitter);
            float W = W0 * (1 + S(ps, 4) * p.widthJitter) * (death ? .42f : 1);
            if (!death && scale >= 1) { WidthSum += W; WidthCount++; }
            var basePos = anchor + n1 * (S(ps, 5) * .12f * sz) - d * (u0 * L);
            float asym = p.asymmetry;
            const int N = 22, Segs = 7;

            // 국소 굴곡: 위치는 개체 고정, 크기·방향은 다시 그릴 때마다 바뀐다
            var kinkU = new float[3]; var kinkO = new Vector3[3];
            for (int q = 0; q < 3; q++)
            {
                kinkU[q] = (q + .5f + S(id, 30 + q) * .3f) / 3;
                float kinkAmt = p.kinkAmount * (p.featThin ? p.thinKinkBoost : 1);
                kinkO[q] = (n1 * S(id, 33 + q) + n2 * S(id, 36 + q) * .5f) * (kinkAmt * L) * (1 + p.contourJitter * S(ps, 40 + q))
                         + (n1 * S(ps, 43 + q) + n2 * S(ps, 46 + q) * .5f) * (kinkAmt * L * p.contourJitter * .6f);
            }
            Vector3 P(float u)
            {
                var pos = basePos + d * (u * L);
                for (int q = 0; q < 3; q++)
                {
                    float prev = q == 0 ? 0 : kinkU[q - 1], next = q == 2 ? 1 : kinkU[q + 1];
                    float w = u < kinkU[q] ? Mathf.InverseLerp(prev, kinkU[q], u) : 1 - Mathf.InverseLerp(kinkU[q], next, u);
                    pos += kinkO[q] * Mathf.Clamp01(w);
                }
                if (kind == 1) pos += n1 * (curveSign * Mathf.Sin(Mathf.PI * u) * bend0 * (1 + .35f * S(ps, 6)) * L);
                return pos;
            }

            // 마디별 좌우 폭: 다시 그릴 때마다 새로 뽑아 비대칭 윤곽과 톱니가 바뀐다
            var left = new float[Segs]; var right = new float[Segs]; var keep = new bool[Segs];
            for (int g = 0; g < Segs; g++)
            {
                left[g] = Mathf.Lerp(1 - asym, 1 + asym * .6f, H(ps, 60 + g));
                right[g] = Mathf.Lerp(1 - asym, 1 + asym * .6f, H(ps, 70 + g));
                keep[g] = !death || H(ps, 80 + g) > .32f;
            }
            float tipA = Mathf.Lerp(.5f, .85f, H(ps, 7)), tipB = Mathf.Lerp(.65f, 1.1f, H(ps, 8));
            float expo = kind == 2 ? .3f : 1;
            float inkSeed = p.featInk ? .01f + .98f * H(ps, 200) : 0;
            float inkCut = p.featInk ? (death ? p.inkDeathDissolve : p.inkDissolveBase * H(ps, 201)) : 0;
            cL.Clear(); eL.Clear(); cR.Clear(); eR.Clear(); uL.Clear();
            for (int i = 0; i <= N; i++)
            {
                float u = i / (float)N;
                int g = Mathf.Min(Segs - 1, Mathf.FloorToInt(u * Segs));
                if (!keep[g])
                {
                    Strip2(cL, eL, KindMain, F.accent, uL, inkSeed, inkCut); Strip2(cR, eR, KindMain, F.accent, uL, inkSeed, inkCut);
                    cL.Clear(); eL.Clear(); cR.Clear(); eR.Clear(); uL.Clear();
                    continue;
                }
                var pos = P(u);
                var tan = (P(Mathf.Min(1, u + .03f)) - P(Mathf.Max(0, u - .03f))).normalized;
                var side = Side(pos, tan);
                float prof = u < body ? Mathf.Pow(Mathf.Clamp01(u / body), tipA * expo) : Mathf.Pow(Mathf.Clamp01((1 - u) / (1 - body)), tipB * expo);
                float hw = W * .5f * prof;
                cL.Add(pos); eL.Add(pos + side * hw * left[g]);
                cR.Add(pos); eR.Add(pos - side * hw * right[g]); uL.Add(u);
            }
            Strip2(cL, eL, KindMain, F.accent, uL, inkSeed, inkCut); Strip2(cR, eR, KindMain, F.accent, uL, inkSeed, inkCut);
            { float walked = 0; var prevP = P(0); for (int i = 1; i <= N; i++) { var q = P(i / (float)N); walked += (q - prevP).magnitude; prevP = q; } float ch = (P(1) - P(0)).magnitude; if (ch > .01f) { TortuositySum += walked / ch; TortuosityCount++; } }

            if (death || kind == 3) return;
            // 가시: 위치·크기·방향을 다시 그릴 때마다 새로 정한다
            for (int b = 0; b < 2; b++)
            {
                if (H(ps, 90 + b) > p.barbChance) continue;
                float u = Mathf.Lerp(.18f, .82f, H(ps, 92 + b));
                var root = P(u);
                var tan = (P(Mathf.Min(1, u + .03f)) - P(Mathf.Max(0, u - .03f))).normalized;
                var side = Side(root, tan) * (H(ps, 94 + b) < .5f ? 1 : -1);
                float prof = u < body ? Mathf.Pow(u / body, tipA) : Mathf.Pow((1 - u) / (1 - body), tipB);
                root += side * (W * .45f * prof);
                var bd = (tan * (H(ps, 96 + b) < .5f ? .6f : -.6f) + side).normalized;
                Spike(root, root + bd * L * Mathf.Lerp(.05f, .12f, H(ps, 98 + b)), W * .38f * prof, KindMain, .4f);
            }
            // 옆 평행 획: 다시 그릴 때마다 붙었다 떨어진다
            if (H(ps, 99) < p.companionChance && kind != 2)
            {
                float off = Mathf.Lerp(.28f, .62f, H(ps, 100)) * sz * (H(ps, 101) < .5f ? 1 : -1);
                float cu0 = Mathf.Lerp(.1f, .45f, H(ps, 102)), cl = Mathf.Lerp(.32f, .62f, H(ps, 103));
                pts.Clear(); wid.Clear();
                for (int i = 0; i <= 6; i++)
                {
                    float u = cu0 + cl * i / 6f;
                    pts.Add(P(u) + n1 * off + n2 * (off * .3f));
                    float pr = Mathf.Max(0, Mathf.Sin(Mathf.PI * i / 6f));
                    wid.Add(W * .34f * Mathf.Pow(pr, .7f) * Mathf.Lerp(.7f, 1.2f, H(ps, 104 + i)));
                }
                RibbonBlack(KindMain, .5f);
            }
        }

        // ================= V5: 넓은 흰 압력층 =================
        // 관찰: 타격 방향 쪽으로 부드러운 흰 구름형 원뿔이 생기고 안쪽에 방사 결이 있으며, 뒤이어 가는 흰 초승달 호가 지나간다.
        // 구현 가설: 타격 방향 축 둘레의 원뿔 꽃잎(3D) + 화면을 향한 원뿔 덩어리 + 축 둘레의 휘어진 띠. 연무 경로(사전 곱 알파)로 합성해 붉은 발광과 섞이지 않는다.
        void PressureLayer()
        {
            if (!p.featPressure) return;
            float sz = p.size * p.l4.size;
            var s = p.strikeDirection.normalized;
            var up = Mathf.Abs(s.y) > .9f ? Vector3.forward : Vector3.up;
            var right = Vector3.Cross(up, s).normalized; up = Vector3.Cross(s, right);
            float ph = (t - p.pressureStart) / Mathf.Max(.01f, p.pressureLife);
            if (ph >= 0 && ph < 1)
            {
                float env = ph < .14f ? ph / .14f : Mathf.Pow(1 - (ph - .14f) / .86f, 1.35f);
                float reach = 1 - Mathf.Pow(1 - ph, 2.4f);
                float len = Mathf.Lerp(.35f, 1, reach) * p.pressureLength * sz;
                float half = p.pressureAngle * Mathf.Deg2Rad;
                var apex = s * (p.pressureOffset * sz);
                var col = p.pressureColor;
                for (int i = 0; i < p.pressurePetals; i++)
                {
                    int cs = p.seed * 59 + i * 211;
                    float a = (i + H(cs, 1) * .6f) / p.pressurePetals * Mathf.PI * 2;
                    var radial = right * Mathf.Cos(a) + up * Mathf.Sin(a);
                    var tangent = -right * Mathf.Sin(a) + up * Mathf.Cos(a);
                    float hh = half * Mathf.Lerp(.55f, 1.1f, H(cs, 2));
                    var dir = (s * Mathf.Cos(hh) + radial * Mathf.Sin(hh)).normalized;
                    float l = len * Mathf.Lerp(.7f, 1.1f, H(cs, 3));
                    float w0 = l * .06f, w1 = l * Mathf.Tan(half) * Mathf.PI * 2 / p.pressurePetals * 1.25f;
                    var far = apex + dir * l;
                    Quad(apex - tangent * w0, apex + tangent * w0, far + tangent * w1, far - tangent * w1,
                         new Color(col.r, col.g, col.b, (p.featDarkRed ? p.darkPressureOpacity : p.pressureOpacity) * env * Mathf.Lerp(.7f, 1, H(cs, 4))), 0, H(cs, 5));
                }
                // 화면을 향한 원뿔 덩어리: 어느 각도에서도 압력 덩어리가 읽히게 한다
                var view = (cam - s * len * .4f).normalized;
                var axis = s - view * Vector3.Dot(s, view);
                if (axis.sqrMagnitude < 1e-3f) axis = right;
                axis.Normalize();
                var across = Vector3.Cross(view, axis).normalized;
                float axisLen = Mathf.Max(.35f, Vector3.Cross(s, view).magnitude);
                for (int c = 0; c < 2; c++)
                {
                    float l = len * (c == 0 ? .75f : 1.05f) * axisLen;
                    float wfar = len * Mathf.Tan(half) * (c == 0 ? 1.5f : 2.1f);
                    var a0 = apex + axis * (c * .2f * len * axisLen);
                    Quad(a0 - across * wfar * .12f, a0 + across * wfar * .12f, a0 + axis * l + across * wfar, a0 + axis * l - across * wfar,
                         new Color(col.r, col.g, col.b, (p.featDarkRed ? p.darkPressureOpacity : p.pressureOpacity) * env * (c == 0 ? .8f : .55f)), 0, .37f + c * .21f);
                }
            }
            // 초승달 충격 호: 타격 방향 앞쪽에서 축을 감싸며 퍼진다
            float ap = (t - p.arcStart) / Mathf.Max(.01f, p.arcLife);
            float arcK = p.featDarkRed ? p.darkArcStrength : p.arcStrength;
            if (ap >= 0 && ap < 1 && arcK > 0)
                for (int i = 0; i < 2; i++)
                {
                    int cs = p.seed * 61 + i * 307;
                    float radius = Mathf.Lerp(.6f, p.arcRadius * (i == 0 ? 1 : .7f), 1 - (1 - ap) * (1 - ap)) * sz;
                    var c = s * ((i == 0 ? .9f : .4f) + ap * 1.4f) * sz;
                    float a0 = H(cs, 1) * 6.283f, span = Mathf.Lerp(2.0f, 2.9f, H(cs, 2));
                    float wd = p.arcWidth * sz * (1 - ap * .5f);
                    var aCol = new Color(p.pressureColor.r, p.pressureColor.g, p.pressureColor.b, arcK * (1 - ap) * (i == 0 ? 1 : .6f));
                    const int M = 16;
                    int b0 = sv.Count;
                    for (int k = 0; k <= M; k++)
                    {
                        float u = k / (float)M, a = a0 + span * u;
                        var radial = right * Mathf.Cos(a) + up * Mathf.Sin(a);
                        var pos = c + radial * radius - s * (Mathf.Sin(Mathf.PI * u) * .35f * radius);
                        var off = (radial * .6f + s * .4f).normalized * wd;
                        sv.Add(pos - off); sv.Add(pos + off);
                        sc.Add(aCol); sc.Add(aCol);
                        su.Add(new Vector2(u, 0)); su.Add(new Vector2(u, 1));
                        su2.Add(new Vector2(1, 2 + H(cs, 3))); su2.Add(new Vector2(1, 2 + H(cs, 3)));
                    }
                    for (int k = 0; k < M; k++)
                    {
                        int q = b0 + k * 2;
                        st.Add(q); st.Add(q + 1); st.Add(q + 2);
                        st.Add(q + 1); st.Add(q + 3); st.Add(q + 2);
                    }
                }
        }

        // 압력 사각형: uv.x = 꼭짓점(타격 쪽)→먼 쪽, uv.y = 가로질러. uv2 = (형태 0 원뿔 / 1 띠, 2 + 시드)
        void Quad(Vector3 a0, Vector3 a1, Vector3 b1, Vector3 b0, Color col, float type, float seed)
        {
            int i0 = sv.Count;
            sv.Add(a0); sv.Add(a1); sv.Add(b1); sv.Add(b0);
            for (int k = 0; k < 4; k++) { sc.Add(col); su2.Add(new Vector2(type, 2 + seed)); }
            su.Add(new Vector2(0, 0)); su.Add(new Vector2(0, 1)); su.Add(new Vector2(1, 1)); su.Add(new Vector2(1, 0));
            st.Add(i0); st.Add(i0 + 1); st.Add(i0 + 2); st.Add(i0); st.Add(i0 + 2); st.Add(i0 + 3);
        }

        // ================= V7: 구형 응축 파지직 + 어두운 먹물 덩어리 + 짧은 굽은 번개 =================
        // 관찰(로블록스 Manji Kick F49–54): 타격점에 어두운 연기 덩어리가 생기고, 그 주변으로 가는 검은 덩굴이 사방으로 휘어 나가며,
        // 덩어리 안에서 작고 강한 붉은 불꽃이 튄다. 직선 막대가 화면을 지배하지 않는다.
        // 구현 가설: 3D 구 안의 짧은 지그재그 덩굴(검은 심 + 선명한 붉은 띠) + 카메라를 향한 어두운 덩어리 + 굽은 번개 2–3개.
        public float TortuositySum; public int TortuosityCount;   // 검증용: 경로 길이 / 직선 거리

        float SphereEnv(float t0, float hold, float end) => SphereEnvAt(Tq, t0, hold, end);
        float SphereEnvAt(float t, float t0, float hold, float end)
        {
            if (t < t0 || t > end) return 0;
            float rise = Mathf.Clamp01((t - t0) / .02f);
            return t <= hold ? rise : rise * Mathf.Pow(1 - (t - hold) / Mathf.Max(.001f, end - hold), 1.2f);
        }

        // 지그재그 덩굴 한 가닥: 매 마디 방향이 크게 꺾이지만, 바깥쪽으로 나아가려는 성향과 일정한 감김을 가진다
        void Tendril(Vector3 start, Vector3 dir0, float length, float width, int segs, float turnMin, float turnMax, float curl, int seed, int ps, bool halo, float haloStrength, float kind = KindNest)
        {
            var axis = Perp(dir0, seed, 1);
            var dir = dir0;
            var pos = start;
            pts.Clear(); wid.Clear();
            pts.Add(pos); wid.Add(width * .55f);
            float seg = length / segs, walked = 0;
            for (int i = 0; i < segs; i++)
            {
                float turn = Mathf.Lerp(turnMin, turnMax, H(seed, ps, 10 + i)) * (H(seed, ps, 30 + i) < .5f ? 1 : -1);
                var twist = Perp(dir, seed * 3 + i, ps);
                dir = (Quaternion.AngleAxis(turn, twist) * Quaternion.AngleAxis(curl * 22, axis) * dir + dir0 * .45f).normalized;
                float l = seg * Mathf.Lerp(.6f, 1.35f, H(seed, ps, 50 + i));
                pos += dir * l; walked += l;
                pts.Add(pos);
                float u = (i + 1f) / segs;
                wid.Add(width * Mathf.Lerp(1, .15f, u) * Mathf.Lerp(.7f, 1.25f, H(seed, ps, 70 + i)));
            }
            wid[wid.Count - 1] = 0;
            float chord = (pos - start).magnitude;
            if (chord > .01f) { TortuositySum += walked / chord; TortuosityCount++; }
            if (halo)
            {
                // 선명한 붉은 띠: 검은 심보다 넓은 가산 띠. 흰 심 없음 (g·b를 낮게 유지)
                var keepP = new List<Vector3>(pts); var keepW = new List<float>(wid);
                for (int i = 0; i < wid.Count; i++) { wid[i] *= p.haloWidth; pts[i] += (pts[i] - cam).normalized * .06f; }   // 검은 심 뒤에 놓아 심을 물들이지 않는다
                RibbonEmit(p.haloColor * haloStrength, 0);
                pts.Clear(); pts.AddRange(keepP); wid.Clear(); wid.AddRange(keepW);
            }
            RibbonBlack(kind, .9f);
            // 짧은 곁가지
            if (H(seed, ps, 90) < p.tendrilForkChance && pts.Count > 4)
            {
                int at = 2 + Mathf.FloorToInt(H(seed, ps, 91) * (pts.Count - 4));
                var from = pts[at];
                var bd = (Dir(seed, ps, 92) + dir0 * .5f).normalized;
                var m = from + bd * seg * .9f;
                var e = m + (bd + Dir(seed, ps, 93) * .7f).normalized * seg * .8f;
                pts.Clear(); wid.Clear();
                pts.Add(from); wid.Add(width * .5f); pts.Add(m); wid.Add(width * .35f); pts.Add(e); wid.Add(0);
                RibbonBlack(kind, .8f);
            }
        }

        void Sphere()
        {
            if (!p.featSphere) return;
            float t = Tq;   // 덩굴은 포즈 간격 안에서 완전히 같은 형태 (파지직)
            float sz = p.size * p.l7.size;
            int k = step > 0 ? poseIndex : Mathf.FloorToInt(t * 30);
            // 정점 구: 반경이 빠르게 커지며 덩굴이 점점 길어지고 가늘어진다
            void Burst(int phaseSeed, float t0, float hold, float end, int count, float r0, float r1, float scale)
            {
                float env = SphereEnv(t0, hold, end);
                if (env <= 0) return;
                float grow = 1 - Mathf.Pow(1 - Mathf.Clamp01((t - t0) / Mathf.Max(.01f, end - t0)), 2.2f);
                float R = Mathf.Lerp(r0, r1, grow) * sz * scale;
                int n = Mathf.CeilToInt(count * env);
                for (int i = 0; i < n; i++)
                {
                    int ts = p.seed * 113 + phaseSeed + i * 409;
                    // 개체 수명 1–3간격: 같은 슬롯도 간격마다 새 덩굴로 바뀌어 파지직거린다
                    int life = p.tendrilLifeMin + Mathf.FloorToInt(H(ts, 1) * (p.tendrilLifeMax - p.tendrilLifeMin + 1));
                    int gen = (k + Mathf.FloorToInt(H(ts, 2) * life)) / Mathf.Max(1, life);
                    int id = ts * 7 + gen * 131;
                    var d = Dir(id, 3);
                    var start = d * (R * Mathf.Lerp(.04f, .3f, H(id, 4)));
                    bool reach = H(id, 5) < p.tendrilReachChance;
                    float len = (reach ? Mathf.Lerp(p.reachLengthMin, p.reachLengthMax, H(id, 6)) : Mathf.Lerp(p.tendrilLengthMin, p.tendrilLengthMax, H(id, 6))) * sz * scale * Mathf.Lerp(.55f, 1, grow);
                    float w = Mathf.Lerp(p.tendrilWidthMin, p.tendrilWidthMax, Mathf.Pow(H(id, 7), 1.6f)) * sz * scale * Mathf.Lerp(1, .6f, grow) * (reach ? 1.25f : 1);
                    int segs = p.tendrilSegMin + Mathf.FloorToInt(H(id, 8) * (p.tendrilSegMax - p.tendrilSegMin + 1));
                    Tendril(start, d, len, w, segs, p.tendrilTurnMin, p.tendrilTurnMax, S(id, 9) * p.tendrilCurl, id, k, true, env);
                }
            }
            Burst(0, p.sphereStart, p.sphereHold, p.sphereEnd, p.tendrilCount, p.sphereRadius0, p.sphereRadius1, 1);
            Burst(7777, p.reigniteAt, p.reigniteAt + .04f, p.reigniteEnd, p.reigniteTendrils, p.sphereRadius0 * .6f, p.sphereRadius1 * .45f, .6f);

            // 덩어리 안 작은 붉은 불꽃 (흰 심 없음)
            float emberEnv = SphereEnv(p.sphereStart + .03f, p.emberEnd * .6f, p.emberEnd);
            for (int i = 0; i < Mathf.CeilToInt(p.emberCount * emberEnv); i++)
            {
                int es = p.seed * 131 + i * 577 + k * 31;
                var c = Dir(es, 1) * (p.emberRadius * sz * Mathf.Sqrt(H(es, 2)));
                var d = Dir(es, 3);
                pts.Clear(); wid.Clear();
                var pos = c; pts.Add(pos); wid.Add(p.emberWidth * sz);
                for (int s = 0; s < 4; s++) { d = (Quaternion.AngleAxis(Mathf.Lerp(50, 110, H(es, 10 + s)) * (H(es, 20 + s) < .5f ? 1 : -1), Perp(d, es, s)) * d).normalized; pos += d * p.emberSegment * sz * Mathf.Lerp(.6f, 1.3f, H(es, 30 + s)); pts.Add(pos); wid.Add(p.emberWidth * sz * (s == 3 ? .2f : .8f)); }
                RibbonEmit(p.emberColor * Mathf.Lerp(.6f, 1.1f, H(es, 4)) * emberEnv, -.2f);
            }

            // 어두운 먹물 덩어리: 타격점에서 부풀며 감기고, 정점 뒤에 엷어진다 (연무 경로, 붉은 반사광 약간)
            for (int i = 0; i < p.cloudCount; i++)
            {
                int ms = p.seed * 151 + i * 263;
                float t0 = p.cloudStart + H(ms, 1) * .04f, life = p.cloudLife * Mathf.Lerp(.8f, 1.2f, H(ms, 2));
                if (t < t0 || t > t0 + life) continue;
                float ph = (t - t0) / life;
                var off = Dir(ms, 3) * (p.cloudSpread * sz * (.3f + ph));
                float s = Mathf.Lerp(p.cloudSize0, p.cloudSize1, 1 - Mathf.Pow(1 - ph, 2.4f)) * sz * Mathf.Lerp(.8f, 1.2f, H(ms, 4));
                float a = p.cloudOpacity * Mathf.Clamp01(ph / .08f) * Mathf.Pow(1 - ph, 1.6f);
                var view = (cam - off).normalized;
                var right = Vector3.Cross(Vector3.up, view); if (right.sqrMagnitude < 1e-6f) right = Vector3.right; right.Normalize();
                var upv = Vector3.Cross(view, right);
                float ang = H(ms, 5) * 6.283f + ph * 2.2f * S(ms, 6);
                var rx = (right * Mathf.Cos(ang) + upv * Mathf.Sin(ang)) * s;
                var ry = (-right * Mathf.Sin(ang) + upv * Mathf.Cos(ang)) * s;
                int b0 = sv.Count;
                var col = new Color(p.cloudColor.r, p.cloudColor.g, p.cloudColor.b, a);
                sv.Add(off - rx - ry); sv.Add(off + rx - ry); sv.Add(off + rx + ry); sv.Add(off - rx + ry);
                su.Add(new Vector2(0, 0)); su.Add(new Vector2(1, 0)); su.Add(new Vector2(1, 1)); su.Add(new Vector2(0, 1));
                for (int q = 0; q < 4; q++) { sc.Add(col); su2.Add(new Vector2(H(ms, 7), p.cloudRedLight)); }
                st.Add(b0); st.Add(b0 + 1); st.Add(b0 + 2); st.Add(b0); st.Add(b0 + 2); st.Add(b0 + 3);
            }
        }

        // 굽은 번개 2–3개: 다발 방향을 빌려 짧게(2간격) 다시 그려지는 공간 절개. 직선 막대가 되지 않게 크게 꺾인다
        void LongBolts()
        {
            if (!p.featSphere || p.families == null) return;
            float t = Tq;
            float sz = p.size * p.l2.size;
            int k = step > 0 ? poseIndex : Mathf.FloorToInt(t * 30);
            if (t < p.longStart || t > p.longEnd) return;
            for (int f = 0; f < Mathf.Min(p.longCount, p.families.Length); f++)
            {
                var F = p.families[f];
                if (F == null || !F.enabled || (IsolateFamily >= 0 && IsolateFamily != f)) continue;
                int gen = (k + f) / 2;
                int id = p.seed * 977 + f * 6007 + gen * 313;
                if (H(id, 1) < p.longSkipChance && gen > 0) continue;   // 가끔 비어서 박자가 불규칙해진다
                var d = Sph(F.azimuth + S(id, 2) * 18, F.elevation + S(id, 3) * 14);
                var n1 = Perp(d, id, 4);
                float L = Mathf.Lerp(p.longLengthMin, p.longLengthMax, H(id, 5)) * sz;
                float W = Mathf.Lerp(p.longWidthMin, p.longWidthMax, H(id, 6)) * sz;
                var start = -d * (L * Mathf.Lerp(.15f, .35f, H(id, 7))) + n1 * (S(id, 8) * .4f * sz);
                float env = 1 - Mathf.Clamp01((t - p.longEnd + .06f) / .06f) * .6f;
                Tendril(start, d, L, W * env, p.longSegments, p.longTurnMin, p.longTurnMax, S(id, 9) * .6f, id, k, true, 1, KindMain);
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
                bool blackCore = p.featNoWhite || H(cs, ps, 6) < p.nestBlackRatio;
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
                float size = Mathf.Lerp(p.chipSizeMin, p.chipSizeMax, Mathf.Pow(H(cs, 5), 2.2f)) * sz * (p.featThin ? .7f : 1);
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
                var sm = p.featDarkRed ? p.darkSmokeColor : p.smokeColor;
                var col = new Color(sm.r, sm.g, sm.b, a);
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
                RibbonEmit(p.boltColor * Mathf.Lerp(.5f, 1, env) * Mathf.Lerp(.6f, 1.1f, H(cs, PoseSeed, 50)), p.featNoWhite ? -.3f : .25f);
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
