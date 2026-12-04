using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    // 배치 실행: -executeMethod JJKGame.Shibuya.EditorTools.BlackFlashClaudeV3Validation.{Quick|Run|Capture|RunAndCapture} -claudeOut <폴더>
    public static class BlackFlashClaudeV3Validation
    {
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        const int W = 640, H = 360, Frames = 60;

        static string Out()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-claudeOut");
            string path = i >= 0 && i + 1 < args.Length ? args[i + 1] : "Logs/ShibuyaPass4HClaudeV3QA/20261129/manual";
            Directory.CreateDirectory(path);
            return path;
        }

        static BlackFlashClaudeV3Profile PrepareProfile()
        {
            // 반복 제작 중 새 기본값을 적용할 때만 쓴다: 이 후보가 만든 자체 설정 자산만 다시 만든다.
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-claudeResetProfile") >= 0 && BlackFlashClaudeV3Profile.Load() != null)
                AssetDatabase.DeleteAsset(BlackFlashClaudeV3Profile.AssetPath);
            return BlackFlashClaudeV3Profile.Prepare();
        }

        static Texture2D Grab(BlackFlashClaudeV3Window.Viewer v, float age, float yaw, int shot)
        {
            var src = v.Render(new Rect(0, 0, W, H), age, yaw, 18.435f, shot);
            var rt = RenderTexture.GetTemporary(W, H, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var prior = RenderTexture.active;
            try
            {
                Graphics.Blit(src, rt);
                RenderTexture.active = rt;
                var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(0, 0, W, H), 0, 0);
                tex.Apply();
                return tex;
            }
            finally { RenderTexture.active = prior; RenderTexture.ReleaseTemporary(rt); }
        }

        static Color32[] Pixels(BlackFlashClaudeV3Window.Viewer v, float age, float yaw = 0, int shot = 1)
        {
            var t = Grab(v, age, yaw, shot);
            try { return t.GetPixels32(); } finally { Object.DestroyImmediate(t); }
        }

        static void Save(BlackFlashClaudeV3Window.Viewer v, string path, float age, float yaw, int shot)
        {
            var t = Grab(v, age, yaw, shot);
            try { Directory.CreateDirectory(Path.GetDirectoryName(path)); File.WriteAllBytes(path, t.EncodeToPNG()); }
            finally { Object.DestroyImmediate(t); }
        }

        static void Sequence(BlackFlashClaudeV3Window.Viewer v, string root, string set, string key, float yaw, int shot, int frames = Frames, float fps = 60)
        {
            for (int f = 0; f < frames; f++) Save(v, Path.Combine(root, "frames", set, key, f.ToString("D4") + ".png"), f / fps, yaw, shot);
        }

        public static void Quick()
        {
            string root = Out();
            var profile = PrepareProfile();
            float[] ages = { 0, .033f, .067f, .1f, .133f, .167f, .2f, .233f, .267f, .3f, .35f, .43f, .5f, .6f, .75f, .9f };
            using (var v = new BlackFlashClaudeV3Window.Viewer(3, profile))
            {
                v.Configure(false, ClaudeV3Layers.All, 0, false);
                for (int i = 0; i < ages.Length; i++) Save(v, Path.Combine(root, "road", i.ToString("D2") + ".png"), ages[i], 0, 1);
                foreach (float yaw in new[] { 0f, 45f, 90f })
                    foreach (float a in new[] { .1f, .167f, .233f, .45f })
                        Save(v, Path.Combine(root, "angles", yaw.ToString("0") + "-" + (a * 1000).ToString("000") + ".png"), a, yaw, 0);
                v.Configure(true, ClaudeV3Layers.All, 0, false);
                foreach (float a in new[] { .05f, .12f, .19f, .25f })
                    Save(v, Path.Combine(root, "rupture", (a * 1000).ToString("000") + ".png"), a, 0, 1);
            }
            UnityEngine.Debug.Log("[CLAUDE-V3] quick → " + root);
        }

        sealed class Results
        {
            readonly List<string> lines = new List<string>();
            public int Pass, Fail;
            public void Check(string name, bool ok, string detail)
            {
                if (ok) Pass++; else Fail++;
                lines.Add($"    {{\"check\":\"{name}\",\"pass\":{(ok ? "true" : "false")},\"detail\":\"{detail.Replace("\\", "/").Replace("\"", "'")}\"}}");
                UnityEngine.Debug.Log($"[CLAUDE-V3] {(ok ? "PASS" : "FAIL")} {name}: {detail}");
            }
            public string Json(string extra) => "{\n  \"unity\":\"" + Application.unityVersion + "\",\n  \"device\":\"" + SystemInfo.graphicsDeviceType + " " + SystemInfo.graphicsDeviceName + "\",\n  \"pass\":" + Pass + ",\n  \"fail\":" + Fail + ",\n  \"checks\":[\n" + string.Join(",\n", lines) + "\n  ],\n" + extra + "\n}\n";
        }

        static void Guard(Results r, string name, Action body)
        {
            try { body(); }
            catch (Exception e) { r.Check(name, false, "exception " + e.GetType().Name + ": " + e.Message); }
        }

        static int Diff(Color32[] a, Color32[] b, int tol = 2)
        {
            int n = 0;
            for (int i = 0; i < a.Length; i++)
                if (Mathf.Abs(a[i].r - b[i].r) > tol || Mathf.Abs(a[i].g - b[i].g) > tol || Mathf.Abs(a[i].b - b[i].b) > tol) n++;
            return n;
        }

        static float MatteDepth(Color m) => m.r > .001f ? m.b / m.r : (m.g < -.001f ? m.a / -m.g : 1000);

        // 주획 실루엣 교체 수: 레퍼런스의 2프레임(약 67ms) 간격으로, 현재 L2 실루엣의 50% 이상이 67ms 전에 없던 영역이면 교체로 센다.
        // 같은 세트의 성장(72%→100%)과 바깥 우선 소거는 새 영역 비율이 낮아 세지 않으며, 한 교체를 67ms 안에서 두 번 세지 않는다.
        static int SwapCount(Func<float, Color[]> mask, float from, float to, out string trace)
        {
            const float Gap = 4f / 60;
            var masks = new List<bool[]>(); var times = new List<float>();
            for (float a = from; a <= to + 1e-4f; a += 1f / 60) { masks.Add(mask(a).Select(c => c.r > .5f).ToArray()); times.Add(a); }
            int swaps = 0; float lastCount = -1; var tl = new List<string>();
            for (int k = 4; k < masks.Count; k++)
            {
                var cur = masks[k]; var prev = masks[k - 4];
                int fresh = 0, size = 0, before = 0;
                for (int i = 0; i < cur.Length; i++) { if (cur[i]) { size++; if (!prev[i]) fresh++; } if (prev[i]) before++; }
                float novelty = size == 0 ? 0 : fresh / (float)size;
                if (before > 200 && size > 200 && novelty > .5f && times[k] - lastCount >= Gap - 1e-4f) { swaps++; lastCount = times[k]; tl.Add((times[k] * 1000).ToString("0") + "ms"); }
            }
            trace = string.Join(",", tl);
            return swaps;
        }

        public static void Run()
        {
            string root = Out();
            var r = new Results();
            var metrics = new List<string>();
            var profile = PrepareProfile();
            string F(float x) => x.ToString("0.####", Inv);

            Guard(r, "shaders", () =>
            {
                bool ok = new[] { profile.maskShader, profile.emitShader, profile.compositeShader }.All(s => s != null && s.isSupported);
                int errors = 0; var notes = new List<string>();
                foreach (var s in new[] { profile.maskShader, profile.emitShader, profile.compositeShader })
                    if (s != null) foreach (var m in ShaderUtil.GetShaderMessages(s))
                        { if (m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error) errors++; notes.Add(s.name + " " + m.severity + " line " + m.line + ": " + m.message); }
                r.Check("shaders", ok && errors == 0, $"supported={ok} errors={errors} messages=[{string.Join(" | ", notes)}]");
            });

            using var v = new BlackFlashClaudeV3Window.Viewer(3, profile);
            v.Configure(false, ClaudeV3Layers.All, 0, true);
            var p3 = v.V3;

            Guard(r, "geometry-finite", () =>
            {
                int samples = 0, bad = 0, maxBlack = 0, maxEmit = 0;
                float maxExtent = 0;
                var cam = new Vector3(0, 3, -12);
                for (float a = 0; a <= profile.Duration; a += .001f)
                {
                    p3.Geometry.Sample(a, cam, ClaudeV3Layers.All);
                    samples++;
                    foreach (var x in p3.Geometry.BlackMesh.vertices) { if (!(float.IsFinite(x.x) && float.IsFinite(x.y) && float.IsFinite(x.z))) bad++; else maxExtent = Mathf.Max(maxExtent, x.magnitude); }
                    maxBlack = Mathf.Max(maxBlack, p3.Geometry.BlackVertices);
                    maxEmit = Mathf.Max(maxEmit, p3.Geometry.EmitVertices);
                }
                metrics.Add($"    \"maxVertices\":{{\"black\":{maxBlack},\"emit\":{maxEmit}}}");
                r.Check("geometry-finite", bad == 0 && maxExtent < 30, $"samples={samples} nonFinite={bad} maxExtent={F(maxExtent)}m maxVerts black={maxBlack} emit={maxEmit}");
            });

            Guard(r, "pose-hold", () =>
            {
                float step = profile.Step;
                var cam = new Vector3(0, 3, -12);
                int same = 0, changed = 0, tests = 0;
                for (int k = 2; k < 9; k++)
                {
                    float a0 = k * step + step * .1f, a1 = k * step + step * .8f, a2 = (k + 1) * step + step * .1f;
                    p3.Geometry.Sample(a0, cam, ClaudeV3Layers.L7); var m0 = p3.Geometry.BlackMesh.vertices;
                    p3.Geometry.Sample(a1, cam, ClaudeV3Layers.L7); var m1 = p3.Geometry.BlackMesh.vertices;
                    p3.Geometry.Sample(a2, cam, ClaudeV3Layers.L7); var m2 = p3.Geometry.BlackMesh.vertices;
                    tests++;
                    if (m0.Length == m1.Length && m0.Zip(m1, (x, y) => (x - y).sqrMagnitude).All(d => d < 1e-10f)) same++;
                    if (m0.Length != m2.Length || m0.Zip(m2, (x, y) => (x - y).sqrMagnitude).Any(d => d > 1e-6f)) changed++;
                }
                r.Check("pose-hold", same == tests && changed == tests, $"step={F(step)}s heldWithinStep={same}/{tests} changedAtBoundary={changed}/{tests}");
            });

            Guard(r, "layer-isolation", () =>
            {
                float[] probe = { .05f, .05f, .15f, .15f, .15f, .15f, .15f, .15f };
                var lines = new List<string>(); bool ok = true;
                p3.CameraFeedback = false;
                for (int i = 0; i < 8; i++)
                {
                    var flag = (ClaudeV3Layers)(1 << i);
                    p3.Layers = ClaudeV3Layers.None; var none = Pixels(v, probe[i]);
                    p3.Layers = flag; var solo = Pixels(v, probe[i]);
                    p3.Layers = ClaudeV3Layers.All; var all = Pixels(v, probe[i]);
                    p3.Layers = ClaudeV3Layers.All & ~flag; var without = Pixels(v, probe[i]);
                    int ds = Diff(none, solo), dw = Diff(all, without);
                    lines.Add($"L{i}@{probe[i] * 1000:0}ms solo={ds} contribution={dw}");
                    if (ds < 50 || dw < 50) ok = false;
                }
                p3.Layers = ClaudeV3Layers.All; p3.CameraFeedback = true;
                r.Check("layer-isolation", ok, string.Join("; ", lines));
            });

            // 정점 동시 합성: 150ms 한 프레임에 L2 주획, L5 파편·점, L6 번개망, L7 파지직, L4 풍압이 모두 기여
            Guard(r, "peak-simultaneity", () =>
            {
                p3.CameraFeedback = false;
                var cam = p3.Camera;
                p3.Geometry.Sample(.15f, new Vector3(0, 3, -12), ClaudeV3Layers.L6);
                int web = p3.Geometry.EmitVertices;
                p3.Geometry.Sample(.15f, new Vector3(0, 3, -12), ClaudeV3Layers.L5);
                int l5 = p3.Geometry.BlackVertices;
                p3.CameraFeedback = true;
                r.Check("peak-simultaneity", web > 100 && l5 > 500, $"at 150ms: L6 web+bolt emit vertices={web}, L5 chip+speck vertices={l5} (layer pixel contributions in layer-isolation at 150ms)");
            });

            Guard(r, "reverse-repeat", () =>
            {
                float[] ages = { .03f, .1f, .2f, .31f, .45f, .62f };
                var fwd = ages.Select(a => Pixels(v, a)).ToList();
                var rev = ages.Reverse().Select(a => Pixels(v, a)).Reverse().ToList();
                var again = ages.Select(a => Pixels(v, a)).ToList();
                int d1 = 0, d2 = 0;
                for (int i = 0; i < ages.Length; i++) { d1 += Diff(fwd[i], rev[i], 0); d2 += Diff(fwd[i], again[i], 0); }
                r.Check("reverse-repeat", d1 == 0 && d2 == 0, $"reverseDiff={d1} repeatDiff={d2} px over {ages.Length} ages (camera feedback on)");
            });

            Guard(r, "depth-occlusion", () =>
            {
                int wrong = 0, occluded = 0;
                p3.CameraFeedback = false;
                foreach (float a in new[] { .1f, .2f, .3f })
                    foreach (float yaw in new[] { 0f, 45f, 90f })
                    {
                        p3.Render(new Rect(0, 0, W, H), a, yaw, 18.435f, 1);
                        var vis = p3.Read(p3.Visibility); var own = p3.Read(p3.Own); var mat = p3.Read(p3.StageMatte);
                        for (int i = 0; i < vis.Length; i++)
                        {
                            if (own[i].r < .5f) continue;
                            bool body = vis[i].r > .5f && Mathf.Round(vis[i].g / vis[i].r * 8) >= 3;
                            if (MatteDepth(mat[i]) < own[i].b - 1e-4f) { occluded++; if (body) wrong++; }
                        }
                    }
                p3.CameraFeedback = true;
                r.Check("depth-occlusion", wrong == 0 && occluded > 0, $"stageNearer={occluded} bodyWrongWinner={wrong}");
            });

            // 전경 보호: L4 굴절, 그리고 강화된 L0 방사 블러가 타격점보다 가까운 무대 픽셀을 바꾸지 않는다
            Guard(r, "foreground-protection", () =>
            {
                int fg = 0, changedL4 = 0, changedBlur = 0;
                p3.CameraFeedback = false;
                var noBlur = Object.Instantiate(profile); noBlur.hideFlags = HideFlags.HideAndDontSave; noBlur.radialBlur = 0;
                var baseline = AssetDatabase.LoadAssetAtPath<BlackFlashCohesionProfile>(BlackFlashCohesionPreview.ProfilePath);
                using (var nb = new BlackFlashClaudeV3Preview(baseline, noBlur))
                    foreach (float yaw in new[] { 0f, 45f, 90f })
                    {
                        p3.Layers = ClaudeV3Layers.None; var none = Pixels(v, .15f, yaw);
                        p3.Layers = ClaudeV3Layers.L4; p3.ScreenGain = 0; var dist = Pixels(v, .15f, yaw); p3.ScreenGain = 1;
                        p3.Layers = ClaudeV3Layers.L0; var blur = Pixels(v, .15f, yaw);
                        nb.Layers = ClaudeV3Layers.L0; nb.CameraFeedback = false;
                        var src = nb.Capture(.15f, yaw, 18.435f, 1, W, H); var plain = src.GetPixels32(); Object.DestroyImmediate(src);
                        var mat = p3.Read(p3.StageMatte);
                        float imp = p3.Camera.WorldToViewportPoint(Vector3.zero).z / 20;
                        for (int i = 0; i < mat.Length; i++)
                        {
                            if (MatteDepth(mat[i]) >= imp - .03f) continue;
                            fg++;
                            if (Mathf.Abs(none[i].r - dist[i].r) > 2 || Mathf.Abs(none[i].g - dist[i].g) > 2 || Mathf.Abs(none[i].b - dist[i].b) > 2) changedL4++;
                            if (Mathf.Abs(plain[i].r - blur[i].r) > 2 || Mathf.Abs(plain[i].g - blur[i].g) > 2 || Mathf.Abs(plain[i].b - blur[i].b) > 2) changedBlur++;
                        }
                    }
                Object.DestroyImmediate(noBlur);
                p3.Layers = ClaudeV3Layers.All; p3.CameraFeedback = true;
                r.Check("foreground-protection", fg > 0 && changedL4 <= fg / 200 && changedBlur <= fg / 200, $"foregroundPixels={fg} changedByL4Distortion={changedL4} changedByRadialBlur={changedBlur}");
            });

            // L0: 첫 적중만 임팩트 프레임, 재점화 반전 없음, 저강도/끔, 적색 정점 유지 곡선, 세 방식 구분, 종료 후 복원
            Guard(r, "screen-impact", () =>
            {
                Vector4 At(float a) { p3.Render(new Rect(0, 0, W, H), a, 0, 18.435f, 1); return p3.LastScreen; }
                var first = At(.02f); var re = At(profile.reigniteAt + .02f);
                var g1 = At(.1f).y; var g2 = At(.2f).y; var g3 = At(.3f).y; var g4 = At(profile.gradeEnd + .01f).y;
                p3.ScreenGain = profile.lowIntensity; var low = At(.02f);
                p3.ScreenGain = 0; var off = At(.02f);
                p3.ScreenGain = 1; var after = At(profile.l0.End + .01f);
                p3.Layers = ClaudeV3Layers.None; var none = Pixels(v, profile.l0.End + .05f);
                p3.Layers = ClaudeV3Layers.L0; var l0 = Pixels(v, profile.l0.End + .05f);
                p3.Layers = ClaudeV3Layers.All;
                int restore = Diff(none, l0, 0);
                bool hold = g1 > .85f * profile.gradeStrength && g2 > .85f * profile.gradeStrength && g3 < g2 && g3 > 0 && g4 == 0;
                bool ok = first.x > .5f && re.x == 0 && Mathf.Abs(low.x - first.x * profile.lowIntensity) < 1e-4f && off == Vector4.zero && after == Vector4.zero && restore == 0 && hold;
                metrics.Add($"    \"redGradeCurve\":{{\"100ms\":{F(g1)},\"200ms\":{F(g2)},\"300ms\":{F(g3)},\"{(profile.gradeEnd + .01f) * 1000:0}ms\":{F(g4)}}}");
                r.Check("screen-impact", ok, $"first={first} reignite={re} grade 100/200/300ms={F(g1)}/{F(g2)}/{F(g3)} end={F(g4)} low={low} off={off} after={after} restoreDiff={restore}");
            });

            Guard(r, "impact-frame-modes", () =>
            {
                var shots = new List<Color32[]>();
                for (int m = 1; m <= 3; m++)
                    using (var mv = new BlackFlashClaudeV3Window.Viewer(3, profile, 0, m)) { mv.Configure(false, ClaudeV3Layers.All, 0, false); shots.Add(Pixels(mv, .03f)); }
                int d01 = Diff(shots[0], shots[1]), d02 = Diff(shots[0], shots[2]), d12 = Diff(shots[1], shots[2]);
                r.Check("impact-frame-modes", d01 > 1000 && d02 > 1000 && d12 > 1000, $"ink/white={d01} ink/mono={d02} white/mono={d12} px at 30ms");
            });

            // 실루엣 교체 수: 정점 0–300ms의 L2 가시영역
            Guard(r, "silhouette-swaps", () =>
            {
                p3.CameraFeedback = false;
                p3.Layers = ClaudeV3Layers.L2;
                int s3 = SwapCount(a => { p3.Render(new Rect(0, 0, 320, 180), a, 0, 18.435f, 0); return p3.Read(p3.Own); }, 0, .3f, out string t3);
                p3.Layers = ClaudeV3Layers.All; p3.CameraFeedback = true;
                int s2;
                string t2;
                using (var v2 = new BlackFlashClaudeV2Preview(AssetDatabase.LoadAssetAtPath<BlackFlashCohesionProfile>(BlackFlashCohesionPreview.ProfilePath), BlackFlashClaudeV2Profile.Load()))
                {
                    v2.Layers = ClaudeV2Layers.L2;
                    s2 = SwapCount(a => { v2.Render(new Rect(0, 0, 320, 180), a, 0, 18.435f, 0); return v2.Read(v2.Own); }, 0, .3f, out t2);
                }
                metrics.Add($"    \"silhouetteSwaps0to300ms\":{{\"V2\":{s2},\"V3\":{s3}}}");
                r.Check("silhouette-swaps", s3 >= 3 && s3 > s2, $"V3 swaps={s3} at [{t3}] / V2 swaps={s2} at [{t2}] (>50% of L2 silhouette new vs 67ms earlier, 1/60s sampling, front, effect-only)");
            });

            // 카메라 피드백: 켜면 초반 화면이 달라지고, 종료 후에는 끈 상태와 픽셀 동일
            Guard(r, "camera-feedback", () =>
            {
                p3.CameraFeedback = true; var onEarly = Pixels(v, .05f); var camEarly = p3.LastCamera; var onLate = Pixels(v, Mathf.Max(profile.shakeEnd, profile.zoomEnd) + .02f);
                p3.CameraFeedback = false; var offEarly = Pixels(v, .05f); var offLate = Pixels(v, Mathf.Max(profile.shakeEnd, profile.zoomEnd) + .02f);
                p3.CameraFeedback = true;
                int dEarly = Diff(onEarly, offEarly), dLate = Diff(onLate, offLate, 0);
                r.Check("camera-feedback", dEarly > 5000 && dLate == 0 && camEarly.z >= 1, $"camera@50ms={camEarly} diffEarly={dEarly} diffAfterEnd={dLate}");
            });

            Guard(r, "resource-cleanup", () =>
            {
                using (var warm = new BlackFlashClaudeV3Window.Viewer(3, profile, 1)) { warm.Configure(false, ClaudeV3Layers.All, 0, true); warm.Render(new Rect(0, 0, 320, 180), .15f, 0, 18.435f, 1); }
                int m0 = Resources.FindObjectsOfTypeAll<Mesh>().Length, t0 = Resources.FindObjectsOfTypeAll<RenderTexture>().Length, a0 = Resources.FindObjectsOfTypeAll<Material>().Length, p0 = Resources.FindObjectsOfTypeAll<BlackFlashClaudeV3Profile>().Length;
                for (int k = 0; k < 3; k++)
                    using (var extra = new BlackFlashClaudeV3Window.Viewer(3, profile, 1)) { extra.Configure(false, ClaudeV3Layers.All, 0, true); extra.Render(new Rect(0, 0, 320, 180), .15f, 0, 18.435f, 1); }
                int m1 = Resources.FindObjectsOfTypeAll<Mesh>().Length, t1 = Resources.FindObjectsOfTypeAll<RenderTexture>().Length, a1 = Resources.FindObjectsOfTypeAll<Material>().Length, p1 = Resources.FindObjectsOfTypeAll<BlackFlashClaudeV3Profile>().Length;
                r.Check("resource-cleanup", m1 <= m0 && t1 <= t0 && a1 <= a0 && p1 <= p0, $"mesh {m0}->{m1} rt {t0}->{t1} material {a0}->{a1} stageProfileClone {p0}->{p1}");
            });

            // 기존 후보 보존: V3 창의 C(V2)와 V2 원본 프리뷰 픽셀 동일
            Guard(r, "v2-untouched", () =>
            {
                int d = 0;
                var baseline = AssetDatabase.LoadAssetAtPath<BlackFlashCohesionProfile>(BlackFlashCohesionPreview.ProfilePath);
                using (var c = new BlackFlashClaudeV3Window.Viewer(2, profile))
                using (var orig = new BlackFlashClaudeV2Preview(baseline, BlackFlashClaudeV2Profile.Load()))
                {
                    c.Configure(false, ClaudeV3Layers.All, 0, true);
                    foreach (float t in new[] { .05f, .15f, .3f, .5f })
                    {
                        var x = Pixels(c, t);
                        var tex = orig.Capture(t, 0, 18.435f, 1, W, H); d += Diff(x, tex.GetPixels32(), 0); Object.DestroyImmediate(tex);
                    }
                }
                r.Check("v2-untouched", d == 0, $"C(V2) via V3 window vs V2 preview diff={d} px over 4 ages");
            });

            Guard(r, "multi-angle-silhouette", () =>
            {
                p3.Layers = ClaudeV3Layers.L2; p3.CameraFeedback = false;
                var parts = new List<string>(); bool ok = true;
                foreach (float yaw in new[] { 0f, 45f, 90f })
                    foreach (float a in new[] { .06f, .1f, .167f, .233f })
                    {
                        p3.Render(new Rect(0, 0, W, H), a, yaw, 18.435f, 0);
                        var own = p3.Read(p3.Own);
                        double sx = 0, sy = 0, sxx = 0, syy = 0, sxy = 0; int n = 0;
                        for (int i = 0; i < own.Length; i++) if (own[i].r > .5f) { int x = i % W, y = i / W; sx += x; sy += y; sxx += x * x; syy += y * y; sxy += x * y; n++; }
                        if (n == 0) { ok = false; parts.Add($"yaw{yaw}@{a * 1000:0}: empty"); continue; }
                        double mx = sx / n, my = sy / n, cxx = sxx / n - mx * mx, cyy = syy / n - my * my, cxy = sxy / n - mx * my;
                        double tr = cxx + cyy, det = cxx * cyy - cxy * cxy, disc = Math.Sqrt(Math.Max(0, tr * tr / 4 - det));
                        double ratio = Math.Sqrt(Math.Max(1e-9, tr / 2 - disc) / Math.Max(1e-9, tr / 2 + disc));
                        parts.Add($"yaw{yaw}@{a * 1000:0}={ratio:0.00}");
                        if (ratio < .2) ok = false;
                    }
                p3.Layers = ClaudeV3Layers.All; p3.CameraFeedback = true;
                r.Check("multi-angle-silhouette", ok, "minor/major axis ratio per swap set: " + string.Join(" ", parts));
            });

            Guard(r, "render-timing", () =>
            {
                var sw = Stopwatch.StartNew(); int n = 0;
                for (float a = 0; a < .9f; a += 1f / 60) { v.Render(new Rect(0, 0, W, H), a, 0, 18.435f, 1); n++; }
                GL.Flush();
                double ms = sw.Elapsed.TotalMilliseconds / n;
                metrics.Add($"    \"editorPreviewMsPerFrame\":{ms.ToString("0.##", Inv)}");
                r.Check("render-timing", ms < 200, $"{n} frames, {ms:0.0} ms/frame incl. baseline stage re-render (Editor preview, not runtime cost)");
            });

            File.WriteAllText(Path.Combine(root, "results.json"), r.Json("  \"metrics\":{\n" + string.Join(",\n", metrics) + "\n  }"));
            File.WriteAllText(Path.Combine(root, "profile.json"), EditorJsonUtility.ToJson(profile, true));
            UnityEngine.Debug.Log($"[CLAUDE-V3] validation {r.Pass} PASS / {r.Fail} FAIL → {root}");
        }

        public static void Capture()
        {
            string root = Out();
            var profile = PrepareProfile();
            var sw = Stopwatch.StartNew();
            string[] keys = { "A-V1", "B-FullV1", "C-V2", "D-V3" };
            for (int c = 0; c < 4; c++)
            {
                using var v = new BlackFlashClaudeV3Window.Viewer(c, profile);
                v.Configure(false, ClaudeV3Layers.All, 0, true);
                Sequence(v, root, "road", keys[c], 0, 1);
                if (c < 2) continue;
                foreach (float yaw in new[] { 0f, 45f, 90f }) Sequence(v, root, "full-" + yaw, keys[c], yaw, 0);
                v.Configure(false, ClaudeV3Layers.All, 1, true); Sequence(v, root, "road-low", keys[c], 0, 1);
                v.Configure(false, ClaudeV3Layers.All, 2, true); Sequence(v, root, "road-off", keys[c], 0, 1);
                v.Configure(true, ClaudeV3Layers.All, 0, false);
                foreach (float yaw in new[] { 0f, 45f, 90f }) Sequence(v, root, "rupture-" + yaw, keys[c], yaw, 0);
                if (c == 3)
                {
                    v.Configure(false, ClaudeV3Layers.All, 0, false); Sequence(v, root, "road", "D-V3-vfxOnly", 0, 1);
                    foreach (float yaw in new[] { 0f, 45f, 90f }) Sequence(v, root, "full-" + yaw, "D-V3-vfxOnly", yaw, 0);
                    v.Configure(false, ClaudeV3Layers.All, 0, true);
                    Sequence(v, root, "road-quarter", keys[c], 0, 1, Frames * 4, 240);
                    for (int f = 0; f < 120; f++) Save(v, Path.Combine(root, "frames", "orbit", keys[c], f.ToString("D4") + ".png"), Mathf.Repeat(f / 60f, 1f), f * 3f, 1);
                    for (int i = 0; i < 8; i++) { v.V3.Layers = (ClaudeV3Layers)(1 << i); v.V3.CameraFeedback = false; Sequence(v, root, "layer-L" + i, keys[c], 0, 1); }
                }
            }
            // 개선 단계 (같은 후보의 설정 복제본): 2단계, 3단계(=VFX만), 4단계(=기본 전체)
            for (int s = 1; s <= 2; s++)
                using (var v = new BlackFlashClaudeV3Window.Viewer(3, profile, s)) { v.Configure(false, ClaudeV3Layers.All, 0, true); Sequence(v, root, "road", "D-S" + (s + 1), 0, 1); }
            // 임팩트 프레임 방식
            for (int m = 1; m <= 3; m++)
                using (var v = new BlackFlashClaudeV3Window.Viewer(3, profile, 0, m)) { v.Configure(false, ClaudeV3Layers.All, 0, true); Sequence(v, root, "impact", "D-mode" + m, 0, 1, 12); }
            File.WriteAllText(Path.Combine(root, "environment.txt"), $"Unity {Application.unityVersion}\n{SystemInfo.graphicsDeviceType} {SystemInfo.graphicsDeviceName}\n60 fps explicit age step, {Frames} frames (0–{(Frames - 1) / 60f:0.000}s), {W}x{H}, Editor preview render, same camera/FOV/impact/stage for all candidates, no hit-stop, no audio. D-V3 default includes QA camera feedback; D-V3-vfxOnly has it off.\nCapture incl. PNG IO: {sw.Elapsed}\n");
            UnityEngine.Debug.Log("[CLAUDE-V3] capture → " + root);
        }

        public static void RunAndCapture() { Run(); Capture(); }
    }
}
