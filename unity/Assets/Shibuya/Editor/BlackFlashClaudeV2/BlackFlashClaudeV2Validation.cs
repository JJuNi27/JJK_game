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
    // 배치 실행: -executeMethod JJKGame.Shibuya.EditorTools.BlackFlashClaudeV2Validation.{Quick|Run|Capture|RunAndCapture} -claudeOut <폴더>
    public static class BlackFlashClaudeV2Validation
    {
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        public static readonly string[] Keys = { "A-V1", "B-FullV1", "C-V2" };
        const int W = 640, H = 360, Frames = 60;

        static BlackFlashClaudeV2Profile PrepareProfile()
        {
            // 반복 제작 중 새 기본값을 적용할 때만 쓴다: 이 후보가 만든 자체 설정 자산만 다시 만든다.
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-claudeResetProfile") >= 0 && BlackFlashClaudeV2Profile.Load() != null)
                AssetDatabase.DeleteAsset(BlackFlashClaudeV2Profile.AssetPath);
            return BlackFlashClaudeV2Profile.Prepare();
        }

        static string Out()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-claudeOut");
            string path = i >= 0 && i + 1 < args.Length ? args[i + 1] : "Logs/ShibuyaPass4HClaudeV2QA/20261129/manual";
            Directory.CreateDirectory(path);
            return path;
        }

        static void Save(Func<float, float, int, int, int, Texture2D> cap, string path, float age, float yaw, int shot)
        {
            var t = cap(age, yaw, shot, W, H);
            try { Directory.CreateDirectory(Path.GetDirectoryName(path)); File.WriteAllBytes(path, t.EncodeToPNG()); }
            finally { Object.DestroyImmediate(t); }
        }

        static Texture2D Grab(BlackFlashClaudeV2Window.Viewer v, float age, float yaw, int shot, int w, int h)
        {
            var src = v.Render(new Rect(0, 0, w, h), age, yaw, 18.435f, shot);
            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var prior = RenderTexture.active;
            try
            {
                Graphics.Blit(src, rt);
                RenderTexture.active = rt;
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                tex.Apply();
                return tex;
            }
            finally { RenderTexture.active = prior; RenderTexture.ReleaseTemporary(rt); }
        }

        static Color32[] Pixels(BlackFlashClaudeV2Window.Viewer v, float age, float yaw = 0, int shot = 1)
        {
            var t = Grab(v, age, yaw, shot, W, H);
            try { return t.GetPixels32(); } finally { Object.DestroyImmediate(t); }
        }

        public static void Quick()
        {
            string root = Out();
            var profile = PrepareProfile();
            float[] ages = { 0, .017f, .05f, .083f, .1f, .133f, .167f, .2f, .25f, .3f, .35f, .43f, .5f, .6f, .75f, .9f };
            using (var v = new BlackFlashClaudeV2Window.Viewer(2, profile))
            {
                v.Configure(false, ClaudeV2Layers.All, 0);
                for (int i = 0; i < ages.Length; i++) Save((a, y, s, w, h) => Grab(v, a, y, s, w, h), Path.Combine(root, "road", i.ToString("D2") + ".png"), ages[i], 0, 1);
                foreach (float yaw in new[] { 0f, 45f, 90f })
                    foreach (float a in new[] { .1f, .2f, .3f, .45f })
                        Save((x, y, s, w, h) => Grab(v, x, y, s, w, h), Path.Combine(root, "angles", yaw.ToString("0") + "-" + (a * 1000).ToString("000") + ".png"), a, yaw, 0);
                v.Configure(true, ClaudeV2Layers.All, 0);
                foreach (float a in new[] { .05f, .1f, .2f, .3f })
                    Save((x, y, s, w, h) => Grab(v, x, y, s, w, h), Path.Combine(root, "rupture", (a * 1000).ToString("000") + ".png"), a, 0, 1);
            }
            UnityEngine.Debug.Log("[CLAUDE-V2] quick → " + root);
        }

        // ---------- 검증 ----------
        sealed class Results
        {
            readonly List<string> lines = new List<string>();
            public int Pass, Fail;
            public void Check(string name, bool ok, string detail)
            {
                if (ok) Pass++; else Fail++;
                lines.Add($"    {{\"check\":\"{name}\",\"pass\":{(ok ? "true" : "false")},\"detail\":\"{detail.Replace("\\", "/").Replace("\"", "'")}\"}}");
                UnityEngine.Debug.Log($"[CLAUDE-V2] {(ok ? "PASS" : "FAIL")} {name}: {detail}");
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

        static bool Finite(Vector3 v) => float.IsFinite(v.x) && float.IsFinite(v.y) && float.IsFinite(v.z);

        public static void Run()
        {
            string root = Out();
            var r = new Results();
            var metrics = new List<string>();
            var profile = PrepareProfile();
            string F(float x) => x.ToString("0.####", Inv);

            // 1. 셰이더 지원
            Guard(r, "shaders", () =>
            {
                bool ok = profile.maskShader != null && profile.maskShader.isSupported && profile.emitShader != null && profile.emitShader.isSupported && profile.compositeShader != null && profile.compositeShader.isSupported;
                int errors = 0; var notes = new List<string>();
                foreach (var s in new[] { profile.maskShader, profile.emitShader, profile.compositeShader })
                    if (s != null) foreach (var m in ShaderUtil.GetShaderMessages(s))
                        { if (m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error) errors++; notes.Add(s.name + " " + m.severity + " line " + m.line + ": " + m.message); }
                r.Check("shaders", ok && errors == 0, $"supported={ok} errors={errors} messages=[{string.Join(" | ", notes)}]");
            });

            using var v = new BlackFlashClaudeV2Window.Viewer(2, profile);
            v.Configure(false, ClaudeV2Layers.All, 0);
            var p2 = v.V2;

            // 2. 형상 유한성·규모 (1ms 간격)
            Guard(r, "geometry-finite", () =>
            {
                int samples = 0, bad = 0, maxBlack = 0, maxEmit = 0, maxSmoke = 0;
                float maxExtent = 0;
                var cam = new Vector3(0, 3, -12);
                for (float a = 0; a <= profile.Duration; a += .001f)
                {
                    p2.Geometry.Sample(a, cam, ClaudeV2Layers.All);
                    samples++;
                    var mesh = p2.Geometry.BlackMesh;
                    var verts = mesh.vertices;
                    foreach (var x in verts) { if (!Finite(x)) bad++; else maxExtent = Mathf.Max(maxExtent, x.magnitude); }
                    maxBlack = Mathf.Max(maxBlack, p2.Geometry.BlackVertices);
                    maxEmit = Mathf.Max(maxEmit, p2.Geometry.EmitVertices);
                    maxSmoke = Mathf.Max(maxSmoke, p2.Geometry.SmokeVertices);
                }
                metrics.Add($"    \"maxVertices\":{{\"black\":{maxBlack},\"emit\":{maxEmit},\"smoke\":{maxSmoke}}}");
                r.Check("geometry-finite", bad == 0 && maxExtent < 30, $"samples={samples} nonFinite={bad} maxExtent={F(maxExtent)}m maxVerts black={maxBlack} emit={maxEmit} smoke={maxSmoke}");
            });

            // 3. 포즈 유지: 간격 안에서 중심 파지직 형상이 같고, 경계에서 바뀐다
            Guard(r, "pose-hold", () =>
            {
                float step = profile.Step;
                var cam = new Vector3(0, 3, -12);
                int same = 0, changed = 0, tests = 0;
                for (int k = 2; k < 9; k++)
                {
                    float a0 = k * step + step * .1f, a1 = k * step + step * .8f, a2 = (k + 1) * step + step * .1f;
                    p2.Geometry.Sample(a0, cam, ClaudeV2Layers.L7); var m0 = p2.Geometry.BlackMesh.vertices;
                    p2.Geometry.Sample(a1, cam, ClaudeV2Layers.L7); var m1 = p2.Geometry.BlackMesh.vertices;
                    p2.Geometry.Sample(a2, cam, ClaudeV2Layers.L7); var m2 = p2.Geometry.BlackMesh.vertices;
                    tests++;
                    if (m0.Length == m1.Length && m0.Zip(m1, (x, y) => (x - y).sqrMagnitude).All(d => d < 1e-10f)) same++;
                    if (m0.Length != m2.Length || m0.Zip(m2, (x, y) => (x - y).sqrMagnitude).Any(d => d > 1e-6f)) changed++;
                }
                r.Check("pose-hold", same == tests && changed == tests, $"step={F(step)}s heldWithinStep={same}/{tests} changedAtBoundary={changed}/{tests}");
            });

            // 4. 레이어 독립: 각 레이어 단독이 무대만 렌더와 달라지고, 전체에서 하나를 끄면 결과가 달라진다
            Guard(r, "layer-isolation", () =>
            {
                float[] probe = { .05f, .05f, .1f, .1f, .12f, .3f, .3f, .1f };
                v.V2.Layers = ClaudeV2Layers.None;
                var lines = new List<string>();
                bool ok = true;
                for (int i = 0; i < 8; i++)
                {
                    var flag = (ClaudeV2Layers)(1 << i);
                    v.V2.Layers = ClaudeV2Layers.None; var none = Pixels(v, probe[i]);
                    v.V2.Layers = flag; var solo = Pixels(v, probe[i]);
                    v.V2.Layers = ClaudeV2Layers.All; var all = Pixels(v, probe[i]);
                    v.V2.Layers = ClaudeV2Layers.All & ~flag; var without = Pixels(v, probe[i]);
                    int ds = Diff(none, solo), dw = Diff(all, without);
                    lines.Add($"L{i}@{(probe[i] * 1000):0}ms solo={ds} contribution={dw}");
                    if (ds < 50 || dw < 50) ok = false;
                }
                v.V2.Layers = ClaudeV2Layers.All;
                r.Check("layer-isolation", ok, string.Join("; ", lines));
            });

            // 5. 역순 스크럽·반복 재생 픽셀 일치
            Guard(r, "reverse-repeat", () =>
            {
                float[] ages = { .03f, .1f, .2f, .31f, .45f, .62f };
                var fwd = ages.Select(a => Pixels(v, a)).ToList();
                var rev = ages.Reverse().Select(a => Pixels(v, a)).Reverse().ToList();
                var again = ages.Select(a => Pixels(v, a)).ToList();
                int d1 = 0, d2 = 0;
                for (int i = 0; i < ages.Length; i++) { d1 += Diff(fwd[i], rev[i], 0); d2 += Diff(fwd[i], again[i], 0); }
                r.Check("reverse-repeat", d1 == 0 && d2 == 0, $"reverseDiff={d1} repeatDiff={d2} px over {ages.Length} ages");
            });

            // 6. 깊이 가림: 무대가 더 가까운 픽셀에 검은 본체가 이기지 않는다 (도로 구도)
            Guard(r, "depth-occlusion", () =>
            {
                int wrong = 0, occluded = 0;
                foreach (float a in new[] { .1f, .2f, .3f })
                    foreach (float yaw in new[] { 0f, 45f, 90f })
                    {
                        v.Render(new Rect(0, 0, W, H), a, yaw, 18.435f, 1);
                        var vis = p2.Read(p2.Visibility); var own = p2.Read(p2.Own); var mat = p2.Read(p2.StageMatte);
                        for (int i = 0; i < vis.Length; i++)
                        {
                            if (own[i].r < .5f) continue;
                            float od = own[i].b, md = mat[i].r > .001f ? mat[i].b / mat[i].r : (mat[i].g < -.001f ? mat[i].a / -mat[i].g : 1000);
                            bool body = vis[i].r > .5f && Mathf.Round(vis[i].g / vis[i].r * 8) >= 3;
                            if (md < od - 1e-4f) { occluded++; if (body) wrong++; }
                        }
                    }
                r.Check("depth-occlusion", wrong == 0 && occluded > 0, $"stageNearer={occluded} bodyWrongWinner={wrong}");
            });

            // 7. 전경 보호: L0/L4 왜곡·블러가 타격점보다 가까운 무대 픽셀을 바꾸지 않는다
            Guard(r, "foreground-distortion", () =>
            {
                int fg = 0, changed = 0;
                foreach (float yaw in new[] { 0f, 45f, 90f })
                {
                    v.V2.Layers = ClaudeV2Layers.None; var none = Pixels(v, .12f, yaw);
                    v.V2.Layers = ClaudeV2Layers.L4; v.V2.ScreenGain = 0; var dist = Pixels(v, .12f, yaw);
                    var mat = p2.Read(p2.StageMatte);
                    var cam = p2.Camera;
                    float imp = cam.WorldToViewportPoint(Vector3.zero).z / 20;
                    for (int i = 0; i < mat.Length; i++)
                    {
                        float md = mat[i].r > .001f ? mat[i].b / mat[i].r : (mat[i].g < -.001f ? mat[i].a / -mat[i].g : 1000);
                        if (md >= imp - .03f) continue;
                        fg++;
                        if (Mathf.Abs(none[i].r - dist[i].r) > 2 || Mathf.Abs(none[i].g - dist[i].g) > 2 || Mathf.Abs(none[i].b - dist[i].b) > 2) changed++;
                    }
                    v.V2.ScreenGain = 1;
                }
                v.V2.Layers = ClaudeV2Layers.All;
                // P-CT 색 변화는 기존 승인 레이어의 깊이 검사를 따르므로 왜곡만 분리해 본다
                r.Check("foreground-distortion", fg > 0 && changed <= fg / 200, $"foregroundPixels={fg} changedByL4Distortion={changed}");
            });

            // 8. L0: 첫 적중만 반전, 재점화 반전 없음, 저강도/끔, 종료 후 복원
            Guard(r, "screen-impact", () =>
            {
                p2.Render(new Rect(0, 0, W, H), .02f, 0, 18.435f, 1); var first = p2.LastScreen;
                p2.Render(new Rect(0, 0, W, H), profile.reigniteAt + .02f, 0, 18.435f, 1); var re = p2.LastScreen;
                p2.ScreenGain = profile.lowIntensity; p2.Render(new Rect(0, 0, W, H), .02f, 0, 18.435f, 1); var low = p2.LastScreen;
                p2.ScreenGain = 0; p2.Render(new Rect(0, 0, W, H), .02f, 0, 18.435f, 1); var off = p2.LastScreen;
                p2.ScreenGain = 1; p2.Render(new Rect(0, 0, W, H), profile.l0.End + .01f, 0, 18.435f, 1); var after = p2.LastScreen;
                // 종료 후 화면 복원: L0만 켠 렌더가 무대만 렌더와 같아야 한다
                v.V2.Layers = ClaudeV2Layers.None; var none = Pixels(v, profile.l0.End + .01f);
                v.V2.Layers = ClaudeV2Layers.L0; var l0 = Pixels(v, profile.l0.End + .01f);
                v.V2.Layers = ClaudeV2Layers.All;
                int restore = Diff(none, l0, 0);
                bool ok = first.x > .5f && re.x == 0 && Mathf.Abs(low.x - first.x * profile.lowIntensity) < 1e-4f && off == Vector4.zero && after == Vector4.zero && restore == 0;
                r.Check("screen-impact", ok, $"first={first} reignite={re} low={low} off={off} after={after} restoreDiff={restore}");
            });

            // 9. 리소스 정리
            Guard(r, "resource-cleanup", () =>
            {
                // 예열 1회 뒤 기준을 잡는다 (RenderTexture 임시 풀·셰이더 변형 캐시 제외). 3회 생성·렌더·정리 후 순증가가 없어야 한다.
                using (var warm = new BlackFlashClaudeV2Window.Viewer(2, profile)) { warm.Configure(false, ClaudeV2Layers.All, 0); warm.Render(new Rect(0, 0, 320, 180), .15f, 0, 18.435f, 1); }
                int m0 = Resources.FindObjectsOfTypeAll<Mesh>().Length, t0 = Resources.FindObjectsOfTypeAll<RenderTexture>().Length, a0 = Resources.FindObjectsOfTypeAll<Material>().Length;
                for (int k = 0; k < 3; k++)
                    using (var extra = new BlackFlashClaudeV2Window.Viewer(2, profile)) { extra.Configure(false, ClaudeV2Layers.All, 0); extra.Render(new Rect(0, 0, 320, 180), .15f, 0, 18.435f, 1); }
                int m1 = Resources.FindObjectsOfTypeAll<Mesh>().Length, t1 = Resources.FindObjectsOfTypeAll<RenderTexture>().Length, a1 = Resources.FindObjectsOfTypeAll<Material>().Length;
                r.Check("resource-cleanup", m1 <= m0 && t1 <= t0 && a1 <= a0, $"mesh {m0}->{m1} rt {t0}->{t1} material {a0}->{a1}");
            });

            // 10. 기존 후보 보존: 비교 창의 A·B 렌더가 원본 프리뷰와 픽셀 동일
            Guard(r, "older-candidates-untouched", () =>
            {
                var baseline = AssetDatabase.LoadAssetAtPath<BlackFlashCohesionProfile>(BlackFlashCohesionPreview.ProfilePath);
                int dA = 0, dB = 0;
                using (var a = new BlackFlashClaudeV2Window.Viewer(0, profile))
                using (var orig = new BlackFlashClaudePreview(baseline, BlackFlashMotionProfile.Load(), BlackFlashClaudeProfile.Load(), true))
                {
                    a.Configure(false, ClaudeV2Layers.All, 0);
                    BlackFlashClaudeWindow.Apply(orig, 6);
                    foreach (float t in new[] { .05f, .15f, .3f })
                    {
                        var x = Pixels(a, t);
                        var tex = orig.Capture(t, 0, 18.435f, 1, W, H); var y = tex.GetPixels32(); Object.DestroyImmediate(tex);
                        dA += Diff(x, y, 0);
                    }
                }
                using (var b = new BlackFlashClaudeV2Window.Viewer(1, profile))
                using (var orig = new BlackFlashFullPreview(baseline, BlackFlashFullProfile.Load()))
                {
                    b.Configure(false, ClaudeV2Layers.All, 0);
                    foreach (float t in new[] { .05f, .15f, .3f })
                    {
                        var x = Pixels(b, t);
                        var src = orig.Render(new Rect(0, 0, W, H), t, 0, 18.435f, 1);
                        var rt = RenderTexture.GetTemporary(W, H, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
                        Graphics.Blit(src, rt); var prior = RenderTexture.active; RenderTexture.active = rt;
                        var tex = new Texture2D(W, H, TextureFormat.RGBA32, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
                        RenderTexture.active = prior; RenderTexture.ReleaseTemporary(rt);
                        dB += Diff(x, tex.GetPixels32(), 0); Object.DestroyImmediate(tex);
                    }
                }
                r.Check("older-candidates-untouched", dA == 0 && dB == 0, $"A(V1 full) diff={dA} B(Full V1) diff={dB} px over 3 ages each");
            });

            // 11. 다각도 실루엣: 측면에서도 검은 주획이 한 축으로 몰리지 않는다 (검정 픽셀의 주성분 비율)
            Guard(r, "multi-angle-silhouette", () =>
            {
                v.V2.Layers = ClaudeV2Layers.L2;
                var parts = new List<string>();
                bool ok = true;
                foreach (float yaw in new[] { 0f, 45f, 90f })
                {
                    p2.Render(new Rect(0, 0, W, H), .1f, yaw, 18.435f, 0);
                    var own = p2.Read(p2.Own);
                    double sx = 0, sy = 0, sxx = 0, syy = 0, sxy = 0; int n = 0;
                    for (int i = 0; i < own.Length; i++) if (own[i].r > .5f) { int x = i % W, y = i / W; sx += x; sy += y; sxx += x * x; syy += y * y; sxy += x * y; n++; }
                    if (n == 0) { ok = false; continue; }
                    double mx = sx / n, my = sy / n, cxx = sxx / n - mx * mx, cyy = syy / n - my * my, cxy = sxy / n - mx * my;
                    double tr = cxx + cyy, det = cxx * cyy - cxy * cxy, disc = Math.Sqrt(Math.Max(0, tr * tr / 4 - det));
                    double l1 = tr / 2 + disc, l2 = tr / 2 - disc, ratio = Math.Sqrt(Math.Max(1e-9, l2) / Math.Max(1e-9, l1));
                    parts.Add($"yaw{yaw}: px={n} minor/major={ratio:0.00}");
                    metrics.Add($"    \"silhouette_{yaw}\":{{\"pixels\":{n},\"axisRatio\":{ratio.ToString("0.###", Inv)}}}");
                    if (ratio < .3) ok = false;
                }
                v.V2.Layers = ClaudeV2Layers.All;
                r.Check("multi-angle-silhouette", ok, string.Join("; ", parts));
            });

            // 12. 처리 시간 (Editor 프리뷰 렌더, 참고값)
            Guard(r, "render-timing", () =>
            {
                var sw = Stopwatch.StartNew();
                int n = 0;
                for (float a = 0; a < .9f; a += 1f / 60) { v.Render(new Rect(0, 0, W, H), a, 0, 18.435f, 1); n++; }
                GL.Flush();
                double ms = sw.Elapsed.TotalMilliseconds / n;
                metrics.Add($"    \"editorPreviewMsPerFrame\":{ms.ToString("0.##", Inv)}");
                r.Check("render-timing", ms < 200, $"{n} frames, {ms:0.0} ms/frame incl. baseline stage re-render (Editor preview, not runtime cost)");
            });

            File.WriteAllText(Path.Combine(root, "results.json"), r.Json("  \"metrics\":{\n" + string.Join(",\n", metrics) + "\n  }"));
            File.WriteAllText(Path.Combine(root, "profile.json"), EditorJsonUtility.ToJson(profile, true));
            UnityEngine.Debug.Log($"[CLAUDE-V2] validation {r.Pass} PASS / {r.Fail} FAIL → {root}");
        }

        // ---------- 비교 캡처 ----------
        public static void Capture()
        {
            string root = Out();
            var profile = PrepareProfile();
            var sw = Stopwatch.StartNew();
            float[] yaws = { 0, 45, 90 };
            for (int c = 0; c < Keys.Length; c++)
            {
                using var v = new BlackFlashClaudeV2Window.Viewer(c, profile);
                Func<float, float, int, int, int, Texture2D> cap = (a, y, s, w, h) => Grab(v, a, y, s, w, h);
                v.Configure(false, ClaudeV2Layers.All, 0);
                for (int f = 0; f < Frames; f++) Save(cap, Path.Combine(root, "frames", "road", Keys[c], f.ToString("D4") + ".png"), f / 60f, 0, 1);
                for (int a = 0; a < yaws.Length; a++)
                    for (int f = 0; f < Frames; f++) Save(cap, Path.Combine(root, "frames", "full-" + yaws[a].ToString("0"), Keys[c], f.ToString("D4") + ".png"), f / 60f, yaws[a], 0);
                v.Configure(false, ClaudeV2Layers.All, 1);
                for (int f = 0; f < Frames; f++) Save(cap, Path.Combine(root, "frames", "road-low", Keys[c], f.ToString("D4") + ".png"), f / 60f, 0, 1);
                v.Configure(false, ClaudeV2Layers.All, 2);
                for (int f = 0; f < Frames; f++) Save(cap, Path.Combine(root, "frames", "road-off", Keys[c], f.ToString("D4") + ".png"), f / 60f, 0, 1);
                v.Configure(true, ClaudeV2Layers.All, 0);
                for (int a = 0; a < yaws.Length; a++)
                    for (int f = 0; f < Frames; f++) Save(cap, Path.Combine(root, "frames", "rupture-" + yaws[a].ToString("0"), Keys[c], f.ToString("D4") + ".png"), f / 60f, yaws[a], 0);
                if (c == 2)
                {
                    v.Configure(false, ClaudeV2Layers.All, 0);
                    for (int f = 0; f < Frames * 4; f++) Save(cap, Path.Combine(root, "frames", "road-quarter", Keys[c], f.ToString("D4") + ".png"), f / 240f, 0, 1);
                    for (int f = 0; f < 120; f++) Save(cap, Path.Combine(root, "frames", "orbit", Keys[c], f.ToString("D4") + ".png"), Mathf.Repeat(f / 60f, 1f), f * 3f, 1);
                    for (int i = 0; i < 8; i++)
                    {
                        v.V2.Layers = (ClaudeV2Layers)(1 << i);
                        for (int f = 0; f < Frames; f++) Save(cap, Path.Combine(root, "frames", "layer-L" + i, Keys[c], f.ToString("D4") + ".png"), f / 60f, 0, 1);
                    }
                }
            }
            File.WriteAllText(Path.Combine(root, "environment.txt"), $"Unity {Application.unityVersion}\n{SystemInfo.graphicsDeviceType} {SystemInfo.graphicsDeviceName}\n60 fps explicit age step, {Frames} frames (0–{(Frames - 1) / 60f:0.000}s), {W}x{H}, Editor preview render, same camera/FOV/impact/stage for all candidates, no hit-stop, no audio.\nCapture incl. PNG IO: {sw.Elapsed}\n");
            UnityEngine.Debug.Log("[CLAUDE-V2] capture → " + root);
        }

        public static void RunAndCapture()
        {
            Run();
            Capture();
        }
    }
}
