using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    public static class BlackFlashMotionValidation
    {
        const string Root = "Logs/ShibuyaPass4HMotionRefinedQA/20261128/";
        static readonly float[] Yaws = { 0, 45, 90 };
        static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        static BlackFlashCohesionProfile Baseline() =>
            AssetDatabase.LoadAssetAtPath<BlackFlashCohesionProfile>(BlackFlashCohesionPreview.ProfilePath);

        static void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }

        static int Id(Color m) => m.r > .99f ? Mathf.RoundToInt(m.g / m.r * 8) : 0;
        static bool Red(Color32 c) => c.r > c.g + 20 && c.r > c.b + 20;
        static int Difference(Color32[] a, Color32[] b, Func<int, bool> include = null)
        {
            int changed = 0;
            for (int i = 0; i < a.Length; i++)
                if (!a[i].Equals(b[i]) && (include == null || include(i)))
                    changed++;
            return changed;
        }

        static Color32[] Pixels(BlackFlashCohesionPreview view, float age, float yaw = 0, int stage = 0)
        {
            var image = view.Capture(age, yaw, 18.435f, stage);
            try { return image.GetPixels32(); }
            finally { Object.DestroyImmediate(image); }
        }

        static Color[] Mask(BlackFlashCohesionPreview view, float age, float yaw = 0, int stage = 0)
        {
            var image = view.CaptureMask(age, yaw, 18.435f, stage);
            try { return image.GetPixels(); }
            finally { Object.DestroyImmediate(image); }
        }

        static void Preset(BlackFlashCohesionPreview view, int index)
        {
            view.ContactLight = index == 3 || index == 5;
            view.Haze = index == 4 || index == 5;
        }

        static int Candidate(int index) => index < 2 ? index + 4 : BlackFlashCohesionPreview.MotionCandidate;

        static string NewDirectory(string label)
        {
            for (int n = 1; ; n++)
            {
                string path = Root + label + "-" + n.ToString("D3");
                if (Directory.Exists(path))
                    continue;
                Directory.CreateDirectory(path);
                return path;
            }
        }

        public static void Run() => Run(includeMotion: true);

        static void Run(bool includeMotion)
        {
            var profile = BlackFlashMotionProfile.Prepare();
            var baseline = Baseline();
            string path = NewDirectory(includeMotion ? "checks" : "accent-checks");
            var report = new BlackFlashCohesionValidation.Report {
                scope = includeMotion
                    ? "Independent Editor GPU and mesh assertions. Final visual review is pending."
                    : "Independent Editor GPU assertions for L1/L5 tuning, replay and Editor state. Motion geometry is unchanged."
            };
            var metrics = report.metrics;
            void Metric(string name, float value) => metrics.Add(new BlackFlashCohesionValidation.Metric { name = name, value = value });
            void Check(string name, Action test)
            {
                var result = new BlackFlashCohesionValidation.Check { name = name };
                try
                {
                    test();
                    result.result = "PASS";
                    report.passed++;
                }
                catch (Exception error)
                {
                    result.result = "FAIL";
                    result.detail = error.ToString();
                    report.failed++;
                }
                report.checks.Add(result);
                File.WriteAllText(path + "/results.json", JsonUtility.ToJson(report, true));
            }

            Require(baseline != null, "Existing cohesion profile missing");
            string baseBefore = EditorJsonUtility.ToJson(baseline);
            string motionBefore = EditorJsonUtility.ToJson(profile);
            var scene = SceneManager.GetActiveScene();
            bool dirty = scene.isDirty;
            int roots = scene.rootCount;

            if (includeMotion)
            {
                Check("Shader compilation and G/P-CT source", () =>
                {
                    foreach (string name in new[] { "Hidden/JJK/BlackFlashMotionAccent", "Hidden/JJK/BlackFlashMotionAccentBlend" })
                    {
                        var s = Shader.Find(name);
                        Require(s != null && s.isSupported && !ShaderUtil.ShaderHasError(s), name);
                    }
                    using var g = new BlackFlashCohesionPreview(baseline, 0);
                    using var motion = new BlackFlashCohesionPreview(baseline, Candidate(2), profile) { Core = false, Outgoing = false };
                    int difference = 0;
                    foreach (float age in new[] { .017f, .055f, .095f, .18f })
                    foreach (float yaw in Yaws)
                        difference += Difference(Pixels(g, age, yaw), Pixels(motion, age, yaw));
                    Metric("G_PCT_BaselineChangedPixels", difference);
                    Require(difference == 0, "G/P-CT differs with L7, L1 and L5 off");
                });

                Check("Closed mesh, anchored root, separated births and outer-first retreat", () =>
                {
                    using var view = new BlackFlashCohesionPreview(baseline, Candidate(2), profile);
                    float maxAnchoredDistance = 0, maximumTipStep = 0;
                    int sampled = 0;
                    foreach (var part in view.MotionMeshes)
                    {
                        var edges = new Dictionary<(int, int), int>();
                        int[] triangles = part.Mesh.triangles;
                        for (int i = 0; i < triangles.Length; i++)
                        {
                            int a = triangles[i];
                            int b = triangles[i / 3 * 3 + (i + 1) % 3];
                            var edge = (Math.Min(a, b), Math.Max(a, b));
                            edges.TryGetValue(edge, out int uses);
                            edges[edge] = uses + 1;
                        }
                        Require(edges.Values.All(uses => uses == 2), "Open seam or disconnected triangle edge");
                        var connected = new HashSet<int> { 0 };
                        var queue = new Queue<int>();
                        queue.Enqueue(0);
                        var graph = edges.Keys.SelectMany(e => new[] { (e.Item1, e.Item2), (e.Item2, e.Item1) }).ToLookup(e => e.Item1);
                        while (queue.Count > 0)
                            foreach (var e in graph[queue.Dequeue()])
                                if (connected.Add(e.Item2))
                                    queue.Enqueue(e.Item2);
                        Require(connected.Count == part.Mesh.vertexCount, "Multiple geometry islands");

                        var stroke = part.Stroke;
                        Require(!part.Sample(stroke.start - .001f, profile, view.LongSettings.seed), "Early ignition");
                        bool seen = false;
                        Vector3 previous = default;
                        float previousFraction = 1;
                        for (float age = stroke.start; age < stroke.end; age += .001f)
                        {
                            if (!part.Sample(age, profile, view.LongSettings.seed))
                                continue;
                            sampled++;
                            if (seen)
                                maximumTipStep = Mathf.Max(maximumTipStep, Vector3.Distance(previous, part.Tip));
                            previous = part.Tip;
                            seen = true;
                            if (stroke.anchored)
                                maxAnchoredDistance = Mathf.Max(maxAnchoredDistance, part.Root.magnitude);
                            Require(part.Mesh.vertices.All(v => float.IsFinite(v.sqrMagnitude)), "Non-finite mesh");
                            if (age >= Mathf.Max(stroke.end - stroke.retract, stroke.start + stroke.extension))
                                Require(part.VisibleFraction <= previousFraction + .0001f, "Visible tip regrows during retreat");
                            previousFraction = part.VisibleFraction;
                        }
                        Require(!part.Sample(stroke.end, profile, view.LongSettings.seed), "Stroke outlives its event");
                    }
                    Metric("SampledStrokeMilliseconds", sampled);
                    Metric("AnchoredRootMaxDisplacementM", maxAnchoredDistance);
                    Metric("MaxContinuousTipStepM_1ms", maximumTipStep);
                    Require(view.MotionMeshes.Count == 7 && maxAnchoredDistance == 0 && maximumTipStep < .30f, "Missing event, drifting root or discontinuous tip");
                    var primary = view.MotionMeshes[2];
                    primary.Sample(.044f, profile, view.LongSettings.seed);
                    Vector3 early = primary.Tip;
                    primary.Sample(.087f, profile, view.LongSettings.seed);
                    float displacement = Vector3.Distance(early, primary.Tip);
                    Metric("PrimaryTipTravel044To087MillisecondsM", displacement);
                    Require(displacement > 1, "First release does not extend substantially");
                    Require(view.MotionMeshes[4].Stroke.knots[0].initial.z - primary.Tip.z > 1.5f, "Second ignition is not on a distinct depth lane");
                });

                Check("Single stroke GPU silhouettes, common rim, angles and occlusion", () =>
                {
                    using var v = new BlackFlashCohesionPreview(baseline, Candidate(2), profile) { Main = false, Pressure = false };
                    int isolatedRed = 0, joinedRed = 0, joinedBody = 0, badComponents = 0;
                    foreach (float yaw in Yaws)
                    foreach (float age in new[] { .033f, .055f, .085f, .119f, .148f, .18f, .223f })
                    {
                        var masks = Mask(v, age, yaw);
                        var image = Pixels(v, age, yaw);
                        int body = masks.Count(m => Id(m) == 2);
                        Require(body > 20, $"L7 missing at {yaw} / {age}");
                        isolatedRed += masks.Where((m, i) => Id(m) == 2 && Red(image[i])).Count();
                        v.Main = true;
                        masks = Mask(v, age, yaw);
                        image = Pixels(v, age, yaw);
                        joinedBody += masks.Count(m => Id(m) == 2 && m.a < 0);
                        joinedRed += masks.Where((m, i) => Id(m) == 2 && m.a < 0 && Red(image[i])).Count();
                        v.Main = false;
                    }
                    // Isolate the first release at several phases and verify projected continuity as it retracts.
                    v.Core = v.Independent = false;
                    foreach (float yaw in Yaws)
                    foreach (float age in new[] { .055f, .081f, .108f, .129f })
                    {
                        var m = Mask(v, age, yaw).Select(c => Id(c) == 2 && c.a < -2.5f).ToArray();
                        badComponents += BlackFlashCohesionValidation.Components(m, 480, 5) == 1 ? 0 : 1;
                    }
                    v.Core = v.Independent = true;
                    v.Fixture = 6;
                    var wall = Mask(v, .09f);
                    Require(wall.All(m => Id(m) != 2), "Foreground wall does not occlude L7");
                    Metric("IsolatedRedOnBlack", isolatedRed);
                    Metric("JoinedBodySamples", joinedBody);
                    Metric("JoinedInternalRed", joinedRed);
                    Metric("DisconnectedProjectionSamples", badComponents);
                    Require(isolatedRed == 0 && joinedRed == 0 && joinedBody > 20 && badComponents == 0, "Rim seam or projected split");
                });
            }

            Check("A/B controls and same L7 across each auxiliary toggle", () =>
            {
                int controlDiff = 0;
                for (int i = 0; i < 2; i++)
                {
                    using var old = new BlackFlashCohesionPreview(baseline, Candidate(i));
                    using var viaComparison = new BlackFlashCohesionPreview(baseline, Candidate(i), profile);
                    controlDiff += Difference(Pixels(old, .085f), Pixels(viaComparison, .085f));
                    Preset(viaComparison, 3);
                    int light = Difference(Pixels(old, .008f), Pixels(viaComparison, .008f));
                    Metric($"Original{(char)('A' + i)}LightPixels", light);
                    Require(light > 50, "L1 toggle unavailable on preserved candidate");
                    Preset(viaComparison, 4);
                    int fog = Difference(Pixels(old, .20f), Pixels(viaComparison, .20f));
                    Metric($"Original{(char)('A' + i)}HazePixels", fog);
                    Require(fog > 100, "L5 toggle unavailable on preserved candidate (" + fog + " pixels)");
                }
                Metric("OriginalABChangedPixels", controlDiff);
                Require(controlDiff == 0, "A/B changed with accents off");

                using var v = new BlackFlashCohesionPreview(baseline, Candidate(2), profile);
                var clearEarly = Pixels(v, .008f);
                var clearLate = Pixels(v, .19f);
                var clearLateMask = Mask(v, .19f);
                var clearEarlyMask = Mask(v, .008f);
                int lightChanges = 0, hazeChanges = 0;
                for (int i = 3; i <= 5; i++)
                {
                    Preset(v, i);
                    var early = Pixels(v, .008f);
                    var late = Pixels(v, .19f);
                    var newEarlyMask = Mask(v, .008f);
                    var newLateMask = Mask(v, .19f);
                    Require(clearEarlyMask.SequenceEqual(newEarlyMask) && clearLateMask.SequenceEqual(newLateMask), "L7 mask or depth differs across C–F");
                    Require(Difference(clearEarly, early, p => Id(clearEarlyMask[p]) != 0) == 0 &&
                            Difference(clearLate, late, p => Id(clearLateMask[p]) != 0) == 0, "Accent paints opaque black");
                    int dEarly = Difference(clearEarly, early);
                    int dLate = Difference(clearLate, late);
                    Require((i == 4 ? dEarly == 0 : dEarly > 50) && (i == 3 ? dLate == 0 : dLate > 100), "Wrong accent or wrong time");
                    lightChanges = Mathf.Max(lightChanges, dEarly);
                    hazeChanges = Mathf.Max(hazeChanges, dLate);
                }
                Metric("L1PixelsChangedAt8Milliseconds", lightChanges);
                Metric("L5PixelsChangedAt190Milliseconds", hazeChanges);
                v.Fixture = 6;
                Preset(v, 2);
                var behind = Pixels(v, .19f);
                Preset(v, 4);
                Require(Difference(behind, Pixels(v, .19f)) == 0, "L5 bleeds through foreground");
                Preset(v, 2);
                behind = Pixels(v, .008f);
                Preset(v, 3);
                Require(Difference(behind, Pixels(v, .008f)) == 0, "L1 bleeds through foreground");
            });

            Check("Seek/replay, camera invariance and cleanup", () =>
            {
                using (var warm = new BlackFlashCohesionPreview(baseline, Candidate(2), profile))
                    Pixels(warm, .15f, 0, 1);
                int Owned() => Resources.FindObjectsOfTypeAll<Mesh>().Count(o => o.name.StartsWith("Cohesion motion mesh"));
                int before = Owned();
                using (var v = new BlackFlashCohesionPreview(baseline, Candidate(5), profile))
                {
                    Preset(v, 5);
                    var light = Pixels(v, .008f);
                    var haze = Pixels(v, .148f, 0, 1);
                    var vertices = v.MotionMeshes.Where(p => v.MotionRenderers[p.Index].gameObject.activeSelf)
                        .SelectMany(p => p.Mesh.vertices).ToArray();
                    Pixels(v, .148f, 90, 1);
                    Require(v.MotionMeshes.Where(p => v.MotionRenderers[p.Index].gameObject.activeSelf)
                        .SelectMany(p => p.Mesh.vertices).SequenceEqual(vertices), "Camera changed world motion");
                    Pixels(v, profile.Duration);
                    Require(Difference(light, Pixels(v, .008f)) == 0, "L1 differs after time reset");
                    Require(Difference(haze, Pixels(v, .148f, 0, 1)) == 0, "L5 or L7 differs after time reset");
                }
                Metric("OwnedMotionMeshDelta", Owned() - before);
                Require(Owned() == before, "Native motion meshes linger after cleanup");
            });

            Check("Editor state and profile protection", () =>
            {
                Require(baseBefore == EditorJsonUtility.ToJson(baseline) && motionBefore == EditorJsonUtility.ToJson(profile) &&
                    scene.rootCount == roots && scene.isDirty == dirty && !EditorApplication.isPlaying,
                    "Preview mutates project or scene state");
            });
            UnityEngine.Debug.Log($"Motion QA {report.passed} PASS / {report.failed} FAIL · {path}");
            if (report.failed != 0)
                throw new InvalidOperationException("Motion QA failed. " + path);
        }

        public static void Capture() => Capture(includeMotion: true);

        static void Capture(bool includeMotion)
        {
            var baseline = Baseline();
            var profile = BlackFlashMotionProfile.Load();
            string path = NewDirectory(includeMotion ? "capture" : "accent-capture");
            var trace = new List<string> { "frame,age,id,core,anchored,fraction,rootX,rootY,rootZ,midX,midY,midZ,tipX,tipY,tipZ" };
            var stopwatch = Stopwatch.StartNew();
            for (int i = includeMotion ? 0 : 3; i < 6; i++)
            {
                using var view = new BlackFlashCohesionPreview(baseline, Candidate(i), profile);
                Preset(view, i);
                for (int angle = 0; angle < Yaws.Length; angle++)
                for (int frame = 0; frame < 42; frame++)
                {
                    float age = frame / 60f;
                    string name = path + $"/frames/{(char)('A' + i)}/{Yaws[angle]:0}/{frame:D4}.png";
                    BlackFlashCohesionValidation.Capture(view, name, age, Yaws[angle]);
                    if (i == 2 && angle == 0)
                        foreach (var part in view.MotionMeshes.Where(p => view.MotionRenderers[p.Index].gameObject.activeSelf))
                            trace.Add(string.Join(",", frame, age.ToString("R", Invariant), part.Index, part.Stroke.core,
                                part.Stroke.anchored, part.VisibleFraction.ToString("R", Invariant), Csv(part.Root), Csv(part.Midpoint), Csv(part.Tip)));
                }
            }
            foreach (int i in includeMotion ? new[] { 1, 2, 5 } : new[] { 5 })
            {
                using var view = new BlackFlashCohesionPreview(baseline, Candidate(i), profile);
                Preset(view, i);
                for (int frame = 0; frame < 42; frame++)
                    BlackFlashCohesionValidation.Capture(view, path + $"/road/{(char)('A' + i)}/{frame:D4}.png", frame / 60f, 0, 18.435f, 1);
            }
            if (includeMotion)
                File.WriteAllLines(path + "/motion-trace.csv", trace);
            File.WriteAllText(path + "/profile.json", EditorJsonUtility.ToJson(profile, true));
            File.WriteAllText(path + "/environment.txt", $"Unity {Application.unityVersion}\n{SystemInfo.graphicsDeviceType} {SystemInfo.graphicsDeviceName}\n" +
                $"60 fps explicit age step, 42 frames per clip, 480x480, Editor render, no hit-stop or audio.\nCapture incl. PNG IO: {stopwatch.Elapsed}\n");
            UnityEngine.Debug.Log("Motion capture " + path);
        }

        public static void RunAndCapture()
        {
            Run();
            Capture();
        }

        public static void ReviewAccents()
        {
            Run(includeMotion: false);
            Capture(includeMotion: false);
        }

        static string Csv(Vector3 v) => string.Join(",", v.x.ToString("R", Invariant), v.y.ToString("R", Invariant), v.z.ToString("R", Invariant));
    }
}
