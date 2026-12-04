using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    public static partial class BlackFlashV9TimingBatch
    {
        internal static readonly V9TimingOptions Base = new V9TimingOptions(false, false, false);
        internal static readonly V9TimingOptions Tail = new V9TimingOptions(true, false, false);
        internal static readonly V9TimingOptions Hold = new V9TimingOptions(true, true, false);
        internal static readonly V9TimingOptions Slow = new V9TimingOptions(true, true, true);
        internal static readonly V9TimingOptions Camera = new V9TimingOptions(true, true, false, true);
        const float Pitch = 15;
        const float Front = -12;
        static readonly Rect Shot = new Rect(0, 0, 720, 404);

        internal static BlackFlashV9TimingProfile LoadProfile()
        {
            var profile = BlackFlashV9TimingProfile.Load();
            if (profile != null) return profile;
            profile = ScriptableObject.CreateInstance<BlackFlashV9TimingProfile>();
            AssetDatabase.CreateAsset(profile, BlackFlashV9TimingProfile.Path);
            AssetDatabase.SaveAssetIfDirty(profile);
            return profile;
        }

        public static void Quick()
        {
            string path = Output();
            var profile = LoadProfile();
            var motion = BlackFlashV9TimingStage.Load(false);
            using var view = new BlackFlashV9TimingPreview(BlackFlashClaudeV9Profile.Load(), BlackFlashClaudeV6Profile.Load(), profile, motion);
            foreach (float age in new[] { -.06f, .035f, .10f, .24f, .42f, .59f, .73f, .87f, .96f, 1.1f })
            {
                view.Options = Base;
                Save(view.Render(Shot, motion.contacts[0].time + age, Front, Pitch, 2), Path.Combine(path, "A", $"{age:F3}.png"));
                view.Options = Hold;
                Save(view.Render(Shot, motion.contacts[0].time + age, Front, Pitch, 2), Path.Combine(path, "C", $"{age:F3}.png"));
            }
        }

        public static void Capture()
        {
            string path = Output();
            var profile = LoadProfile();
            var original = BlackFlashClaudeV9Profile.Load();
            var legacy = BlackFlashClaudeV6Profile.Load();
            var solo = BlackFlashV9TimingStage.Load(false);
            var chain = BlackFlashV9TimingStage.Load(true);
            var reports = new List<string>();
            int errors = 0;
            void Check(string key, bool ok, string value)
            {
                reports.Add($"{(ok ? "PASS" : "FAIL")} {key} {value}");
                if (!ok) errors++;
            }
            float initialScale = Time.timeScale;
            int meshes = Owned();
            var scene = EditorSceneManager.GetActiveScene();
            var tmp = Object.Instantiate(profile);
            tmp.hideFlags = HideFlags.HideAndDontSave;
            try
            {
                Check("GPU", SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null,
                    $"{Application.unityVersion} {SystemInfo.graphicsDeviceType} {SystemInfo.graphicsDeviceName}");
                Check("shader", new[] { legacy.maskShader, legacy.emitShader, Shader.Find(BlackFlashClaudeV9Preview.CompositeShader), Shader.Find(BlackFlashClaudeV9Preview.FlowShader) }
                    .All(shader => shader != null && shader.isSupported && !ShaderUtil.ShaderHasError(shader)), "");
                var ages = new[] { .017f, .10f, .20f, .32f, .62f, .95f };
                var expected = new List<Color32[]>();
                using (var old = new BlackFlashClaudeV9Preview(original, legacy))
                    foreach (int shot in new[] { 0, 2 })
                        foreach (float age in ages)
                            expected.Add(BlackFlashCodexV7Validation.Read(old.Render(Shot, age, Front, Pitch, shot)));
                using (var bridge = new BlackFlashV9TimingPreview(original, legacy, profile, null))
                {
                    int index = 0, diff = 0;
                    foreach (int shot in new[] { 0, 2 })
                        foreach (float age in ages)
                            diff += Difference(expected[index++], BlackFlashCodexV7Validation.Read(bridge.Render(Shot, age, Front, Pitch, shot)), 0);
                    Check("V9-OFF-pixel-parity", diff == 0, $"samples={index}, different pixels={diff}");
                }
                using (var view = new BlackFlashV9TimingPreview(original, legacy, tmp, solo))
                {
                    float contact = solo.contacts[0].time;
                    Color32[] Read(float a) => BlackFlashCodexV7Validation.Read(view.Render(Shot, contact + a, Front, Pitch, 2));
                    view.Options = Base;
                    var initial = Read(.11f);
                    view.Options = Tail;
                    Check("unchanged-early-GPU", Difference(initial, Read(.11f), 0) == 0, $"phase=.11, meshes={view.StageMeshes}");
                    Check("animated-prefab-stage", view.StageMeshes > 60 && solo.poses.Length > 40 && solo.contacts[0].loss > 0,
                        $"surfaces={view.StageMeshes}, poses={solo.poses.Length}, contact={contact:F3}");

                    int changed = 0, active = 0;
                    for (int frame = 33; frame < 60; frame += 2)
                    {
                        float age = frame / 60f;
                        view.Options = Base;
                        var old = Read(age);
                        view.Options = Tail;
                        var tail = Read(age);
                        changed = Mathf.Max(changed, Difference(old, tail, 4));
                        if (view.ActivePulses > 0) active++;
                    }
                    Check("late-visible-crackle", active >= 4 && changed > 8, $"active samples={active}, largest changed area={changed}px");
                    var late = Read(1.12f);
                    Check("finite-tail", view.ActivePulses == 0, "");
                    view.Options = Base;
                    Check("settled-GPU", Difference(late, Read(1.12f), 0) == 0, "");
                    view.Options = Hold;
                    var held = Read(.018f);
                    var a = view.Marker(false);
                    var b = view.Marker(true);
                    float poseTime = view.PoseTime;
                    var fx = Read(.056f);
                    Check("separate-pose-and-effect-time", a == view.Marker(false) && b == view.Marker(true)
                        && view.PoseTime == poseTime && Difference(held, fx, 3) > 100,
                        $"fixed pose={poseTime:F4}, effect={view.EffectAge:F4}");
                    var reverse = Read(.094f);
                    Read(.95f);
                    Check("seek-and-repeat-GPU", Difference(reverse, Read(.094f), 0) == 0, "");
                    view.Options = Slow;
                    Read(.132f);
                    float slow = view.PoseTime;
                    view.Options = Hold;
                    Read(.132f);
                    Check("slow-isolated-and-returns", view.PoseTime > slow + .008f
                        && Mathf.Abs(V9TimingClock.Pose(solo, contact + .60f, Slow, tmp) - contact - .60f) < 1e-5f,
                        $"slow/hold samples={slow:F4}/{view.PoseTime:F4}");
                    view.Options = Camera;
                    Read(.025f);
                    float zoom = view.LastCamera.z;
                    Read(.24f);
                    Check("preview-camera-restores", zoom > 1 && view.LastCamera == new Vector4(0, 0, 1, 0), $"zoom={zoom:F3}");

                    Sequence(view, solo, "solo", "A", Base);
                    Sequence(view, solo, "solo", "B", Tail);
                    Sequence(view, solo, "solo", "C", Hold);
                    Sequence(view, solo, "solo", "D", Slow);
                    Sequence(view, solo, "solo", "E", Camera);
                    Sequence(view, solo, "shibuya-angle", "A", Base, 36, 24);
                    Sequence(view, solo, "shibuya-angle", "C", Hold, 36, 24);
                    view.ActorsOnly = true;
                    Sequence(view, solo, "poses", "B", Tail);
                    Sequence(view, solo, "poses", "C", Hold);
                    Sequence(view, solo, "poses", "D", Slow);
                    view.ActorsOnly = false;
                    float finalEnd = tmp.residueEnd;
                    foreach (float duration in new[] { .8f, 1f, 1.2f })
                    {
                        tmp.residueEnd = duration;
                        Sequence(view, solo, "lifetime", duration.ToString("0.0", CultureInfo.InvariantCulture), Tail);
                    }
                    tmp.residueEnd = finalEnd;
                }
                using (var view = new BlackFlashV9TimingPreview(original, legacy, tmp, chain))
                {
                    var events = chain.contacts;
                    float interval = events[1].time - events[0].time;
                    bool noOverlap = true;
                    float prev = -1;
                    for (int f = 0; f < 1200; f++)
                    {
                        float t = f / 600f;
                        float pose = V9TimingClock.Pose(chain, t, Slow, tmp);
                        noOverlap &= pose + 1e-5f >= prev && pose <= t + 1e-5f;
                        prev = pose;
                    }
                    Check("chain-receipts-and-clock", events.Length == 2 && events[0].sequence != events[1].sequence
                        && noOverlap && Mathf.Abs(V9TimingClock.Pose(chain, events[1].time - .0001f, Slow, tmp) - events[1].time) < .001f,
                        $"gap={interval:F4}, independent receipt keys, no cumulative delay");
                    view.Options = Hold;
                    var agesInChain = Enumerable.Range(0, 46).Select(i => events[1].time + i / 60f);
                    bool overlaps = false;
                    foreach (float t in agesInChain)
                    {
                        view.Render(Shot, t, Front, Pitch, 2);
                        overlaps |= view.ResidueContacts > 1;
                    }
                    Check("overlapping-residue", overlaps, "two world anchors in the same frame");
                    Sequence(view, chain, "chain", "A", Base);
                    Sequence(view, chain, "chain", "C", Hold);
                }
                Check("isolated-scene-and-timing", Time.timeScale == initialScale && EditorSceneManager.GetActiveScene() == scene,
                    $"timeScale={Time.timeScale}, scene={scene.path}");
                Check("resource-cleanup", Owned() == meshes, $"before={meshes}, after={Owned()}");
                File.WriteAllText(Path.Combine(path, "profile.json"), EditorJsonUtility.ToJson(profile, true));
                File.WriteAllLines(Path.Combine(path, "results.txt"), reports.Prepend($"{reports.Count - errors} PASS / {errors} FAIL"));
                foreach (var line in reports) Debug.Log("[V9 Timing] " + line);
                if (errors > 0) throw new InvalidOperationException($"검수 실패 {errors}개");
            }
            finally { Object.DestroyImmediate(tmp); }

            void Sequence(BlackFlashV9TimingPreview view, V9TimingMotion motion, string set, string key, V9TimingOptions options, float angle = Front, float pitch = Pitch)
            {
                view.Options = options;
                int count = motion.contacts.Length == 2 ? 118 : 100;
                var rows = new List<string> { "frame,wall,pose,last_effect_age,pulses,actor_x,actor_y,actor_z,victim_x,victim_y,victim_z" };
                for (int i = 0; i < count; i++)
                {
                    float t = i / 60f + motion.contacts[0].time - .24f;
                    var rendered = view.Render(Shot, t, angle, pitch, 2);
                    Save(rendered, Path.Combine(path, "frames", set, key, $"{i:D4}.png"));
                    var a = view.Marker(false);
                    var b = view.Marker(true);
                    rows.Add(FormattableString.Invariant($"{i},{t:F6},{view.PoseTime:F6},{view.EffectAge:F6},{view.ActivePulses},{a.x:F5},{a.y:F5},{a.z:F5},{b.x:F5},{b.y:F5},{b.z:F5}"));
                }
                File.WriteAllLines(Path.Combine(path, "frames", set, key, "clocks.csv"), rows);
            }
        }

        static int Difference(Color32[] a, Color32[] b, int threshold)
        {
            int n = 0;
            for (int i = 0; i < a.Length; i++)
                if (Mathf.Abs(a[i].r - b[i].r) > threshold || Mathf.Abs(a[i].g - b[i].g) > threshold || Mathf.Abs(a[i].b - b[i].b) > threshold) n++;
            return n;
        }

        static int Owned() => Resources.FindObjectsOfTypeAll<Mesh>().Count(m => InScope(m.name))
            + Resources.FindObjectsOfTypeAll<RenderTexture>().Count(t => InScope(t.name));

        static bool InScope(string name) => name.StartsWith("V9 Timing ", StringComparison.Ordinal) || name.StartsWith("CLAUDE-V9 ", StringComparison.Ordinal);

        static void Save(Texture frame, string path) => BlackFlashCodexV7Validation.Read(frame, path);
    }
}
