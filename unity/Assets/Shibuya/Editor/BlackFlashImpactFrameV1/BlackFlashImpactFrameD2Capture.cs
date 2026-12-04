using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using JJKGame.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    // D2(선·명암 흑백) 전용 검수: V1 후보 보존, 67ms, 점무늬 부재, 면 뒤집힘, 비교 영상 프레임.
    public static partial class BlackFlashImpactFrameValidation
    {
        // 임팩트 결과 화면에서 지정 역할 화소의 검은 비율과 가로 흑백 전환 수.
        static (float black, int transitions, int pixels) Ink(ImpactFrameRenderer renderer, int[] roles, int roleWidth, int role)
        {
            var output = renderer.Output;
            var copy = new Texture2D(output.width, output.height, TextureFormat.RGBA32, false);
            var previous = RenderTexture.active;
            try
            {
                RenderTexture.active = output;
                copy.ReadPixels(new Rect(0, 0, output.width, output.height), 0, 0);
                var px = copy.GetPixels32();
                int step = roleWidth / output.width, black = 0, transitions = 0, count = 0;
                bool Inside(int x, int y) => roles[y * step * roleWidth + x * step] == role;
                for (int y = 0; y < output.height; y++)
                    for (int x = 0; x < output.width; x++)
                    {
                        if (!Inside(x, y)) continue;
                        count++;
                        int i = y * output.width + x;
                        if (px[i].g < 128) black++;
                        if (x + 1 < output.width && Inside(x + 1, y) && Mathf.Abs(px[i].g - px[i + 1].g) > 128) transitions++;
                    }
                return (black / (float)Mathf.Max(1, count), transitions, count);
            }
            finally { RenderTexture.active = previous; Object.DestroyImmediate(copy); }
        }

        static ImpactFrameProfile Timed(ImpactFrameProfile source, float duration)
        {
            var copy = Object.Instantiate(source);
            copy.hideFlags = HideFlags.HideAndDontSave;
            copy.duration = duration;
            return copy;
        }

        public static void CaptureD2()
        {
            string root = Arg("-claudeOut");
            string frames = Arg("-claudeFrames", Path.Combine(root, "frames"));
            string baseline = Arg("-claudeBaseline", Path.GetFullPath(Path.Combine(Application.dataPath, "../../_local_refs/claude/captures/impact-v1-run-01/frames/stills")));
            var report = new List<string>();
            int errors = 0;
            void Check(string key, bool ok, string value)
            {
                report.Add($"{(ok ? "PASS" : "FAIL")} {key} {value}");
                if (!ok) errors++;
            }
            void Info(string key, string value) => report.Add($"INFO {key} {value}");

            var qa = BlackFlashImpactFrameQAProfile.LoadOrCreate();
            var protectedFiles = new[]
            {
                "Assets/Shibuya/Editor/BlackFlashClaudeV9", "Assets/Shibuya/Editor/BlackFlashClaudeV12", "Assets/LocalModels/Gojo", ShibuyaSceneBuilder.ScenePath, "Assets/Shibuya/Prefabs",
                AssetDatabase.GetAssetPath(qa.white), AssetDatabase.GetAssetPath(qa.silhouette), AssetDatabase.GetAssetPath(qa.manga), AssetDatabase.GetAssetPath(qa.accent)
            };
            string hashes = Hash(protectedFiles);
            var scene = EditorSceneManager.GetActiveScene();
            float scale = Time.timeScale;
            int owned = Owned();
            var c67 = Timed(qa.silhouette, .067f);
            var d67 = Timed(qa.manga, .067f);
            var off = Timed(qa.clean, .067f);
            off.enabled = false;
            var small = new Rect(0, 0, 192, 108);
            int Compare(Texture t, string png)
            {
                var image = new Texture2D(2, 2);
                image.LoadImage(File.ReadAllBytes(png));
                int diff = Difference(image.GetPixels32(), BlackFlashCodexV7Validation.Read(t), 0);
                Object.DestroyImmediate(image);
                return diff;
            }

            // 1. 공용 셰이더·렌더러를 바꾼 뒤에도 A~E와 Gojo D 화면은 V1 검수 프레임과 같아야 한다.
            int worst = 0, compared = 0;
            foreach (var c in new[] { ImpactCandidate.A, ImpactCandidate.B, ImpactCandidate.C, ImpactCandidate.D, ImpactCandidate.E })
            {
                using var v = new BlackFlashImpactFramePreview(qa, c);
                float hit = v.Clock.Contact(0);
                foreach (var view in new[] { Player, Views[2] })
                    foreach (var (name, at) in new[] { ("1-before", -1 / 60f), ("2-impact", 1 / 60f), ("3-burst", 8 / 60f), ("4-recovered", 1.05f) })
                    {
                        var t = v.Render(Wide, hit + at + .0005f, view.yaw, view.pitch, view.close);
                        string png = Path.Combine(baseline, view.key, $"{c}-{name}.png");
                        if (!File.Exists(png)) continue;
                        worst = Mathf.Max(worst, Compare(t, png));
                        compared++;
                    }
            }
            Check("v1-candidates-preserved", compared == 40 && worst == 0, $"A~E 정지 프레임 {compared}장, V1 run-01과 최대 {worst}px 차이");
            worst = compared = 0;
            foreach (var kind in new[] { StrikeKind.Punch, StrikeKind.Kick })
            {
                using var s = new ImpactFrameCharacterStage(kind);
                foreach (var view in new[] { Mid, Player })
                {
                    var t = s.Render(Wide, ImpactFrameCharacterStage.Hit + 1 / 60f + .0005f, view.yaw, view.pitch, view.distance, view.close, qa.manga);
                    string png = Path.Combine(baseline, view.key, $"Gojo-{kind}-2-impact.png");
                    if (!File.Exists(png)) continue;
                    worst = Mathf.Max(worst, Compare(t, png));
                    compared++;
                }
            }
            Check("v1-gojo-D-preserved", compared == 4 && worst == 0, $"Gojo D 임팩트 {compared}장, 최대 {worst}px 차이");

            // 2. 67ms는 실제 시간이다. 감속 중에도 4프레임이고 적중·흑섬·소리는 A와 같다.
            using (var a = new BlackFlashImpactFramePreview(qa, ImpactCandidate.A))
            using (var v = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D2))
            {
                float hit = v.Clock.Contact(0);
                int count = 0, first = -1;
                float age = 0;
                for (int i = -3; i < 12; i++)
                {
                    v.Render(small, hit + i / 60f + .0005f, Player.yaw, Player.pitch, Player.close);
                    if (v.LastWeight <= 0) continue;
                    count++;
                    if (first < 0) first = i;
                    age = v.V12.View.EffectAge;
                }
                Check("D2-duration-67ms", Mathf.Approximately(qa.clean.duration, .067f) && count == 4 && first == 0, $"60fps에서 {count}프레임, 첫 프레임 적중 +{first}");
                Check("D2-not-stretched-by-slowdown", count == 4 && age < 3 / 60f - .005f, $"마지막 임팩트 프레임(실제 +50ms)의 VFX 경과 {age * 1000:0.0}ms(감속 중), 임팩트는 실제 시간 4프레임");
                a.Render(small, hit + .0005f, Player.yaw, Player.pitch, Player.close);
                v.Render(small, hit + .0005f, Player.yaw, Player.pitch, Player.close);
                var sounds = BlackFlashClaudeV10Profile.Load();
                Check("D2-hit-events-unchanged", Mathf.Abs(v.Clock.Contact(0) - a.Clock.Contact(0)) < 1e-5f && Mathf.Abs(a.V12.View.EffectAge - v.V12.View.EffectAge) < 1e-6f
                    && a.Clock.Mix(sounds, 0, 1.5f).SequenceEqual(v.Clock.Mix(sounds, 0, 1.5f)), "적중 시각·흑섬 VFX 경과·소리 파형이 A와 동일");
            }
            using (var v = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D2))
            using (var plain = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D2, false, off, true))
            {
                float hit = v.Clock.Contact(0);
                worst = 0;
                for (int i = 4; i < 70; i += 3)
                    worst = Mathf.Max(worst, Difference(BlackFlashCodexV7Validation.Read(v.Render(Wide, hit + i / 60f + .0005f, Player.yaw, Player.pitch, Player.close)),
                        BlackFlashCodexV7Validation.Read(plain.Render(Wide, hit + i / 60f + .0005f, Player.yaw, Player.pitch, Player.close)), 0));
                Check("D2-restores-after-impact", worst == 0, $"임팩트 종료 뒤 22프레임, 최대 {worst}px 차이");
            }

            // 3. 컷 안에서 큰 면이 흑↔백으로 뒤집히지 않는지(연속 두 번째 적중 포함).
            using (var v = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D2, true))
            {
                for (int h = 0; h < 2; h++)
                {
                    float gap = 1;
                    var attacker = new List<float>();
                    var victim = new List<float>();
                    float weight = 0;
                    for (int i = 0; i < 8; i++)
                    {
                        v.Render(Wide, v.Clock.Contact(h) + i / 60f + .0005f, Player.yaw, Player.pitch, Player.close);
                        if (v.LastWeight <= 0) continue;
                        weight = v.LastWeight;
                        var roles = Roles(v.Renderer.Buffer);
                        attacker.Add(Ink(v.Renderer, roles, v.Renderer.Buffer.width, 1).black);
                        victim.Add(Ink(v.Renderer, roles, v.Renderer.Buffer.width, 2).black);
                    }
                    int expect = h == 0 ? 4 : 3;
                    float spreadA = attacker.Count > 0 ? attacker.Max() - attacker.Min() : 1, spreadV = victim.Count > 0 ? victim.Max() - victim.Min() : 1;
                    if (attacker.Count > 0) gap = attacker.Min() - victim.Max();
                    Check($"D2-roles-separated-hit{h + 1}", gap > .15f, $"공격자 검은 면 최소 − 피격자 최대 = {gap * 100:0}%p");
                    Check($"D2-tone-stable-hit{h + 1}", attacker.Count == expect && spreadA < .1f && spreadV < .1f,
                        $"{attacker.Count}프레임(세기 {weight:0.00}), 검은 면 비율 공격자 {string.Join("/", attacker.Select(x => (x * 100).ToString("0")))}% · 피격자 {string.Join("/", victim.Select(x => (x * 100).ToString("0")))}%");
                }
            }

            // 4. 점무늬 부재: 같은 시각·같은 캐릭터 영역의 가로 흑백 전환 수를 D와 비교한다.
            foreach (var view in new[] { Player, Views[2] })
            {
                using var d = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D);
                using var v = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D2);
                d.Render(Wide, d.Clock.Contact(0) + 1 / 60f + .0005f, view.yaw, view.pitch, view.close);
                var roles = Roles(d.Renderer.Buffer);
                v.Render(Wide, v.Clock.Contact(0) + 1 / 60f + .0005f, view.yaw, view.pitch, view.close);
                int before = 0, after = 0;
                foreach (int role in new[] { 1, 2 })
                {
                    before += Ink(d.Renderer, roles, d.Renderer.Buffer.width, role).transitions;
                    after += Ink(v.Renderer, roles, d.Renderer.Buffer.width, role).transitions;
                }
                Check($"D2-no-pattern-{view.key}", after < before * .35f, $"캐릭터 안 가로 흑백 전환 D {before} → D2 {after} ({after * 100f / Mathf.Max(1, before):0}%)");
            }

            // 5. 다른 모델(Gojo 펀치·킥).
            foreach (var kind in new[] { StrikeKind.Punch, StrikeKind.Kick })
            {
                using var s = new ImpactFrameCharacterStage(kind);
                s.Render(Wide, ImpactFrameCharacterStage.Hit + .0005f, Mid.yaw, Mid.pitch, Mid.distance, Mid.close, qa.clean);
                var roles = Roles(s.Renderer.Buffer);
                var ink = Ink(s.Renderer, roles, s.Renderer.Buffer.width, 1);
                Check($"D2-gojo-{kind}", ink.pixels > 1500 && ink.black > .2f && ink.black < .95f, $"공격자 {ink.pixels}px, 검은 면 {ink.black * 100:0}% (중간 거리)");
            }

            // 6. 기록: 비교 영상은 C·D·D2 모두 67ms(프리셋 에셋은 바꾸지 않고 사본의 시간만 바꾼다).
            void Clip(string name, ImpactCandidate c, ImpactFrameProfile profile, bool chain, (string key, float yaw, float pitch, float distance, float close) view)
            {
                using var v = new BlackFlashImpactFramePreview(qa, c, chain, profile);
                float hit = v.Clock.Contact(0), start = hit - 20 / 60f, end = v.Clock.Contact(v.Clock.wall.Length - 1) + 1f;
                int count = Mathf.CeilToInt((end - start) * 60);
                string folder = Path.Combine(frames, view.key, name);
                for (int i = 0; i < count; i++)
                    Save(v.Render(Wide, start + i / 60f + .0005f, view.yaw, view.pitch, view.close), Path.Combine(folder, $"{i:D4}.png"));
                File.WriteAllBytes(Path.Combine(folder, "mix.wav"), V10Sound.Wav(v.Clock.Mix(BlackFlashClaudeV10Profile.Load(), start, start + count / 60f)));
                File.WriteAllText(Path.Combine(folder, "hit.txt"), string.Join(" ", v.Clock.wall.Select(w => ((w - start) * 1000).ToString("F1", CultureInfo.InvariantCulture))));
                if (chain) return;
                foreach (var still in new[] { view, Views[2] })
                    Save(v.Render(Wide, hit + 1 / 60f + .0005f, still.yaw, still.pitch, still.close), Path.Combine(frames, "stills", still.key, name + ".png"));
            }
            Clip("C67", ImpactCandidate.C, c67, false, Player);
            Clip("D67", ImpactCandidate.D, d67, false, Player);
            Clip("D2", ImpactCandidate.D2, null, false, Player);
            Clip("D2-chain", ImpactCandidate.D2, null, true, Player);
            foreach (var kind in new[] { StrikeKind.Punch, StrikeKind.Kick })
            {
                using var s = new ImpactFrameCharacterStage(kind);
                foreach (var view in new[] { Mid, Player })
                    foreach (var (name, profile) in new[] { ("D67", d67), ("D2", qa.clean) })
                    {
                        string folder = Path.Combine(frames, view.key, $"Gojo-{kind}-{name}");
                        for (int i = 0; i < 66; i++)
                            Save(s.Render(Wide, i / 60f + .0005f, view.yaw, view.pitch, view.distance, view.close, profile), Path.Combine(folder, $"{i:D4}.png"));
                        File.WriteAllBytes(Path.Combine(folder, "mix.wav"), V10Sound.Wav(HitMix(ImpactFrameCharacterStage.Hit, 0, 66 / 60f)));
                        File.WriteAllText(Path.Combine(folder, "hit.txt"), (ImpactFrameCharacterStage.Hit * 1000).ToString("F1", CultureInfo.InvariantCulture));
                        Save(s.Render(Wide, ImpactFrameCharacterStage.Hit + 1 / 60f + .0005f, view.yaw, view.pitch, view.distance, view.close, profile),
                            Path.Combine(frames, "stills", view.key, $"Gojo-{kind}-{name}.png"));
                    }
            }

            Info("render-size", "D2는 2배 해상도(960×540 화면이면 1920×1080 캐릭터 버퍼)로 합성한다. GPU 시간은 측정하지 않았다.");
            var window = BlackFlashImpactFrameWindow.Smoke().Split('/');
            Check("window", window[0] == window[1], string.Join("/", window));
            foreach (var made in new[] { c67, d67, off }) Object.DestroyImmediate(made);
            Check("isolated", Time.timeScale == scale && EditorSceneManager.GetActiveScene() == scene, $"timeScale={Time.timeScale}");
            Check("protected-assets-untouched", hashes == Hash(protectedFiles), "V9·V12·Gojo 모델/재질·시부야 씬·캐릭터 프리팹·V1 B~E 프리셋 파일 해시");
            Check("resource-cleanup", Owned() == owned, $"before={owned}, after={Owned()}");
            File.WriteAllLines(Path.Combine(root, "results.txt"), report.Prepend($"{report.Count(l => l.StartsWith("PASS"))} PASS / {errors} FAIL"));
            foreach (string line in report) Debug.Log("[IMPACT] " + line);
            if (errors > 0) throw new InvalidOperationException($"검수 실패 {errors}개");
        }
    }
}
