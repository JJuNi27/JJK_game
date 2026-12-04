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
    // 배치 실행: -executeMethod JJKGame.Shibuya.EditorTools.BlackFlashClaudeValidation.RunAndCapture -claudeOut <절대 경로>
    public static class BlackFlashClaudeValidation
    {
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        public static readonly string[] Keys = { "C", "F", "V1", "V1-L1L5", "C-L0", "V1-L0", "V1-L0-L1L5" };
        const int W = 640, H = 360, Frames = 54;

        static string Out()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-claudeOut");
            string path = i >= 0 && i + 1 < args.Length ? args[i + 1] : "Logs/ShibuyaPass4HClaudeV1QA/20261129";
            Directory.CreateDirectory(path);
            return path;
        }

        static BlackFlashClaudePreview View(int candidate)
        {
            var baseline = AssetDatabase.LoadAssetAtPath<BlackFlashCohesionProfile>(BlackFlashCohesionPreview.ProfilePath);
            var motion = BlackFlashMotionProfile.Load();
            var profile = BlackFlashClaudeProfile.Prepare();
            var v = new BlackFlashClaudePreview(baseline, motion, profile, BlackFlashClaudeWindow.IsClaude(candidate));
            BlackFlashClaudeWindow.Apply(v, candidate);
            return v;
        }

        static Color32[] Pixels(BlackFlashClaudePreview v, float age, float yaw = 0, int stage = 0, int w = W, int h = H)
        {
            var t = v.Capture(age, yaw, 18.435f, stage, w, h);
            try { return t.GetPixels32(); } finally { Object.DestroyImmediate(t); }
        }

        static void Save(BlackFlashClaudePreview v, string path, float age, float yaw, int stage)
        {
            var t = v.Capture(age, yaw, 18.435f, stage, W, H);
            try { Directory.CreateDirectory(Path.GetDirectoryName(path)); File.WriteAllBytes(path, t.EncodeToPNG()); }
            finally { Object.DestroyImmediate(t); }
        }

        static bool Red(Color32 c) => c.r > c.g + 40 && c.r > c.b + 40;
        static bool Dark(Color32 c) => c.r < 40 && c.g < 40 && c.b < 40;

        sealed class Results
        {
            readonly List<string> lines = new List<string>();
            public int Pass, Fail;
            public void Check(string name, bool ok, string detail)
            {
                if (ok) Pass++; else Fail++;
                lines.Add($"    {{\"check\":\"{name}\",\"pass\":{(ok ? "true" : "false")},\"detail\":\"{detail.Replace("\\", "/").Replace("\"", "'")}\"}}");
                UnityEngine.Debug.Log($"[CLAUDE-V1] {(ok ? "PASS" : "FAIL")} {name}: {detail}");
            }
            public string Json(string extra) => "{\n  \"unity\":\"" + Application.unityVersion + "\",\n  \"device\":\"" + SystemInfo.graphicsDeviceType + " " + SystemInfo.graphicsDeviceName + "\",\n  \"pass\":" + Pass + ",\n  \"fail\":" + Fail + ",\n  \"checks\":[\n" + string.Join(",\n", lines) + "\n  ],\n" + extra + "\n}\n";
        }

        static void Guard(Results r, string name, Action body)
        {
            try { body(); }
            catch (Exception e) { r.Check(name, false, "exception " + e.GetType().Name + ": " + e.Message); }
        }

        public static void Run()
        {
            string root = Out();
            var r = new Results();
            var metrics = new List<string>();
            var profile = BlackFlashClaudeProfile.Prepare();
            r.Check("profile-and-shaders", profile != null && profile.maskShader != null && profile.compositeShader != null && profile.maskShader.isSupported && profile.compositeShader.isSupported, "asset " + BlackFlashClaudeProfile.AssetPath);

            Guard(r, "geometry-1ms-sweep", () =>
            {
                using var g = new BlackFlashClaudeGeometry();
                var p = Object.Instantiate(profile);
                int samples = 0, nan = 0, maxThorns = 0, maxChips = 0, maxOrbs = 0;
                float maxExtent = 0, lastVisible = 0;
                for (int ms = 0; ms <= Mathf.CeilToInt(p.Duration * 1000); ms++)
                {
                    g.Build(p, ms / 1000f);
                    samples++;
                    if (g.HasNaN) nan++;
                    maxThorns = Mathf.Max(maxThorns, g.ThornCount); maxChips = Mathf.Max(maxChips, g.ChipCount); maxOrbs = Mathf.Max(maxOrbs, g.OrbCount);
                    if (g.Mesh.vertexCount > 0) { maxExtent = Mathf.Max(maxExtent, g.VisibleBounds.extents.magnitude); lastVisible = ms / 1000f; }
                }
                Object.DestroyImmediate(p);
                r.Check("geometry-1ms-sweep", nan == 0 && maxExtent < 20 && maxThorns > 0, $"{samples} samples, NaN {nan}, max thorns {maxThorns}, chips {maxChips}, orbs {maxOrbs}, max bounds extent {maxExtent:0.00}m, last visible {lastVisible:0.000}s");
            });

            Guard(r, "pose-step-hold", () =>
            {
                using var g = new BlackFlashClaudeGeometry();
                var p = Object.Instantiate(profile);
                float step = p.poseStep;
                int held = 0, changed = 0, pairs = 0;
                for (int k = 1; k < 12; k++)
                {
                    float a = k * step + .002f, b = (k + 1) * step - .002f, c = (k + 1) * step + .002f;
                    g.Build(p, a); var va = g.Mesh.vertices;
                    g.Build(p, b); var vb = g.Mesh.vertices;
                    g.Build(p, c); var vc = g.Mesh.vertices;
                    pairs++;
                    if (va.SequenceEqual(vb)) held++;
                    if (!vb.SequenceEqual(vc)) changed++;
                }
                Object.DestroyImmediate(p);
                r.Check("pose-step-hold", held == pairs && changed >= pairs - 1, $"step {step:0.0000}s: identical within step {held}/{pairs}, changed across boundary {changed}/{pairs}");
            });

            Guard(r, "determinism-scrub-order", () =>
            {
                using var v = View(2);
                float[] ages = { .02f, .1f, .2f, .35f, .6f };
                var first = ages.Select(a => Pixels(v, a)).ToArray();
                var second = ages.Reverse().Select(a => Pixels(v, a)).Reverse().ToArray();
                int diff = 0;
                for (int i = 0; i < ages.Length; i++) for (int k = 0; k < first[i].Length; k++) if (!first[i][k].Equals(second[i][k])) diff++;
                r.Check("determinism-scrub-order", diff == 0, $"{ages.Length} ages rendered forward then reverse, differing pixels {diff}");
            });

            Guard(r, "existing-C-unchanged-through-wrapper", () =>
            {
                var baseline = AssetDatabase.LoadAssetAtPath<BlackFlashCohesionProfile>(BlackFlashCohesionPreview.ProfilePath);
                var motion = BlackFlashMotionProfile.Load();
                int diff = 0, frames = 0;
                using (var direct = new BlackFlashCohesionPreview(baseline, BlackFlashCohesionPreview.MotionCandidate, motion))
                using (var wrapped = View(0))
                {
                    foreach (int f in new[] { 2, 5, 10, 16, 24 })
                    {
                        var t = direct.Capture(f / 60f, 0, 18.435f, 0, 0, 480);
                        var a = t.GetPixels32(); Object.DestroyImmediate(t);
                        var b = Pixels(wrapped, f / 60f, 0, 0, 480, 480);
                        frames++;
                        for (int k = 0; k < a.Length; k++) if (!a[k].Equals(b[k])) diff++;
                    }
                }
                r.Check("existing-C-unchanged-through-wrapper", diff == 0, $"{frames} frames 480x480 BlackFlashCohesionPreview(C) vs CLAUDE window C mode, differing pixels {diff}");
            });

            Guard(r, "existing-C-matches-archived-capture", () =>
            {
                var logs = new DirectoryInfo(Path.GetFullPath(root));
                while (logs != null && logs.Name != "Logs") logs = logs.Parent;
                string archive = logs == null ? "" : Path.Combine(logs.FullName, "ShibuyaPass4HMotionRefinedQA/20261128/capture-001/frames/C/0");
                var baseline = AssetDatabase.LoadAssetAtPath<BlackFlashCohesionProfile>(BlackFlashCohesionPreview.ProfilePath);
                var motion = BlackFlashMotionProfile.Load();
                int diff = 0, frames = 0, total = 0;
                using var direct = new BlackFlashCohesionPreview(baseline, BlackFlashCohesionPreview.MotionCandidate, motion);
                foreach (int f in new[] { 2, 5, 10, 16, 24 })
                {
                    string file = Path.Combine(archive, f.ToString("D4") + ".png");
                    if (!File.Exists(file)) continue;
                    var old = new Texture2D(2, 2); old.LoadImage(File.ReadAllBytes(file));
                    var t = direct.Capture(f / 60f, 0, 18.435f, 0, 0, 480);
                    var a = t.GetPixels32(); var b = old.GetPixels32();
                    Object.DestroyImmediate(t); Object.DestroyImmediate(old);
                    frames++; total += a.Length;
                    for (int k = 0; k < Mathf.Min(a.Length, b.Length); k++) if (!a[k].Equals(b[k])) diff++;
                }
                r.Check("existing-C-matches-archived-capture", frames > 0 && diff == 0, $"archive {archive}: {frames} frames, differing pixels {diff}/{total}");
            });

            Guard(r, "foreground-occlusion-road", () =>
            {
                using var v = View(2);
                int leaked = 0, hidden = 0, drawn = 0;
                foreach (float a in new[] { .05f, .1f, .2f, .3f })
                {
                    Pixels(v, a, 0, 1);
                    var vis = v.ReadVisibility(); var shared = v.ReadShared(); var mine = v.ReadMine();
                    for (int k = 0; k < vis.Length; k++)
                    {
                        if (mine[k].r < .5f) continue;
                        float md = mine[k].b / mine[k].r;
                        var s = shared[k];
                        float sd = s.r > .001f ? s.b / s.r : s.g < -.001f ? s.a / -s.g : 1000;
                        bool occluded = sd < md - .0005f;
                        if (vis[k].r > .5f) { drawn++; if (occluded) leaked++; } else if (occluded) hidden++;
                    }
                }
                r.Check("foreground-occlusion-road", leaked == 0 && hidden > 0 && drawn > 0, $"road stage 4 ages: drawn {drawn}, correctly hidden behind stage/G {hidden}, drawn although occluded {leaked}");
            });

            Guard(r, "no-red-inside-black", () =>
            {
                using var v = View(2);
                v.Main = v.Pressure = false;
                int inside = 0, red = 0;
                foreach (float a in new[] { .03f, .08f, .16f, .22f, .3f, .4f })
                {
                    var px = Pixels(v, a);
                    var vis = v.ReadVisibility();
                    for (int k = 0; k < px.Length; k++)
                        if (vis[k].b > .5f) { inside++; if (Red(px[k])) red++; }
                }
                r.Check("no-red-inside-black", inside > 0 && red == 0, $"L7-only black pixels {inside}, red among them {red}");
            });

            Guard(r, "loop-repeat-identical", () =>
            {
                using var v = View(6);
                var a = Pixels(v, .12f); Pixels(v, .9f); Pixels(v, .0f); var b = Pixels(v, .12f);
                int diff = 0; for (int k = 0; k < a.Length; k++) if (!a[k].Equals(b[k])) diff++;
                r.Check("loop-repeat-identical", diff == 0, $"full composite at 120ms before/after a loop: differing pixels {diff}");
            });

            Guard(r, "dispose-no-leak", () =>
            {
                int meshes = Resources.FindObjectsOfTypeAll<Mesh>().Length, rts = Resources.FindObjectsOfTypeAll<RenderTexture>().Length, mats = Resources.FindObjectsOfTypeAll<Material>().Length;
                for (int i = 0; i < 3; i++) { using var v = View(6); Pixels(v, .1f); Pixels(v, .1f, 0, 1); }
                int dm = Resources.FindObjectsOfTypeAll<Mesh>().Length - meshes, dr = Resources.FindObjectsOfTypeAll<RenderTexture>().Length - rts, dmat = Resources.FindObjectsOfTypeAll<Material>().Length - mats;
                r.Check("dispose-no-leak", dm <= 0 && dr <= 0 && dmat <= 0, $"after 3 create/render/dispose cycles: mesh delta {dm}, RenderTexture delta {dr}, Material delta {dmat}");
            });

            // 화면 점유율·검정 면적 (L7 단독, 정면, 효과만). 미술 평가가 아닌 측정값.
            Guard(r, "occupancy-metrics", () =>
            {
                foreach (int c in new[] { 0, 2 })
                {
                    using var v = View(c);
                    v.Main = v.Pressure = false;
                    var bg = Pixels(v, 5f);
                    var rows = new List<string>();
                    float peakBox = 0, peakBlack = 0, peakRed = 0;
                    for (int f = 0; f < Frames; f++)
                    {
                        var px = Pixels(v, f / 60f);
                        int minX = W, minY = H, maxX = -1, maxY = -1, black = 0, red = 0;
                        for (int k = 0; k < px.Length; k++)
                        {
                            if (px[k].Equals(bg[k])) continue;
                            int x = k % W, y = k / W;
                            minX = Mathf.Min(minX, x); maxX = Mathf.Max(maxX, x); minY = Mathf.Min(minY, y); maxY = Mathf.Max(maxY, y);
                            if (Dark(px[k])) black++; else if (Red(px[k])) red++;
                        }
                        float box = maxX < 0 ? 0 : (maxX - minX + 1) * (maxY - minY + 1) / (float)(W * H);
                        float bf = black / (float)(W * H), rf = red / (float)(W * H);
                        peakBox = Mathf.Max(peakBox, box); peakBlack = Mathf.Max(peakBlack, bf); peakRed = Mathf.Max(peakRed, rf);
                        rows.Add($"{{\"frame\":{f},\"box\":{box.ToString("0.0000", Inv)},\"black\":{bf.ToString("0.0000", Inv)},\"red\":{rf.ToString("0.0000", Inv)}}}");
                    }
                    metrics.Add($"  \"{Keys[c]}_L7_only_front\":{{\"peakBoundingBoxFraction\":{peakBox.ToString("0.0000", Inv)},\"peakBlackFraction\":{peakBlack.ToString("0.0000", Inv)},\"peakRedFraction\":{peakRed.ToString("0.0000", Inv)},\"frames\":[{string.Join(",", rows)}]}}");
                }
                r.Check("occupancy-metrics", true, "written to results.json metrics (measurement only)");
            });

            File.WriteAllText(Path.Combine(root, "results.json"), r.Json("  \"metrics\":{\n" + string.Join(",\n", metrics) + "\n  }"));
            UnityEngine.Debug.Log($"[CLAUDE-V1] validation {r.Pass} PASS / {r.Fail} FAIL → {root}");
        }

        public static void Capture()
        {
            string root = Out();
            var sw = Stopwatch.StartNew();
            float[] yaws = { 0, 45, 90 };
            for (int c = 0; c < Keys.Length; c++)
            {
                using var v = View(c);
                for (int a = 0; a < yaws.Length; a++)
                    for (int f = 0; f < Frames; f++)
                        Save(v, Path.Combine(root, "frames", Keys[c], yaws[a].ToString("0"), f.ToString("D4") + ".png"), f / 60f, yaws[a], 0);
                if (c == 0 || c == 2)
                {
                    v.Main = v.Pressure = false;
                    for (int a = 0; a < yaws.Length; a++)
                        for (int f = 0; f < Frames; f++)
                            Save(v, Path.Combine(root, "l7only", Keys[c], yaws[a].ToString("0"), f.ToString("D4") + ".png"), f / 60f, yaws[a], 0);
                    v.Main = v.Pressure = true;
                }
                if (c == 0 || c == 1 || c == 2 || c == 6)
                    for (int f = 0; f < Frames; f++)
                        Save(v, Path.Combine(root, "road", Keys[c], f.ToString("D4") + ".png"), f / 60f, 0, 1);
            }
            var profile = BlackFlashClaudeProfile.Load();
            File.WriteAllText(Path.Combine(root, "profile.json"), EditorJsonUtility.ToJson(profile, true));
            File.WriteAllText(Path.Combine(root, "environment.txt"), $"Unity {Application.unityVersion}\n{SystemInfo.graphicsDeviceType} {SystemInfo.graphicsDeviceName}\n60 fps explicit age step, {Frames} frames (0–0.883s), {W}x{H}, Editor preview render, same camera/FOV/impact/G/P-CT for all candidates, no hit-stop, no audio.\nCapture incl. PNG IO: {sw.Elapsed}\n");
            UnityEngine.Debug.Log("[CLAUDE-V1] capture → " + root);
        }

        public static void Quick()
        {
            string root = Out();
            float[] ages = { 0, .033f, .067f, .1f, .133f, .167f, .2f, .25f, .3f, .35f, .45f, .6f };
            foreach (int c in new[] { 0, 2, 6 })
            {
                using var v = View(c);
                foreach (float yaw in new[] { 0f, 45f, 90f })
                    for (int i = 0; i < ages.Length; i++)
                        Save(v, Path.Combine(root, "quick", Keys[c], yaw.ToString("0"), i.ToString("D2") + ".png"), ages[i], yaw, 0);
                for (int i = 0; i < ages.Length; i++)
                    Save(v, Path.Combine(root, "quick", Keys[c], "road", i.ToString("D2") + ".png"), ages[i], 0, 1);
            }
            UnityEngine.Debug.Log("[CLAUDE-V1] quick → " + root);
        }

        public static void RunAndCapture()
        {
            Run();
            Capture();
        }
    }
}
