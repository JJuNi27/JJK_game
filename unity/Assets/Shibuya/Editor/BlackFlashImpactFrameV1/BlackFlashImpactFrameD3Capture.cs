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
    // D3(선 중심 흑백, 마무리 후보) 검수: 기존 A~E·D2 보존, 67ms, 역할 구분, 두 톤 순도, 연결 윤곽의 범위, 비교 영상 프레임.
    public static partial class BlackFlashImpactFrameValidation
    {
        // 임팩트 결과에서 캐릭터 화소 중 순흑도 순백도 아닌 비율. 원래 화면이 섞여 회색이 되면 커진다.
        static float Gray(ImpactFrameRenderer renderer, int[] roles, int roleWidth)
        {
            var output = renderer.Output;
            var copy = new Texture2D(output.width, output.height, TextureFormat.RGBA32, false);
            var previous = RenderTexture.active;
            try
            {
                RenderTexture.active = output;
                copy.ReadPixels(new Rect(0, 0, output.width, output.height), 0, 0);
                var px = copy.GetPixels32();
                int step = roleWidth / output.width, gray = 0, count = 0;
                for (int y = 0; y < output.height; y++)
                    for (int x = 0; x < output.width; x++)
                    {
                        int role = roles[y * step * roleWidth + x * step];
                        if (role != 1 && role != 2) continue;
                        count++;
                        byte g = px[y * output.width + x].g;
                        if (g > 40 && g < 215) gray++;
                    }
                return gray / (float)Mathf.Max(1, count);
            }
            finally { RenderTexture.active = previous; Object.DestroyImmediate(copy); }
        }

        public static void CaptureD3()
        {
            string root = Arg("-claudeOut");
            string frames = Arg("-claudeFrames", Path.Combine(root, "frames"));
            string captures = Path.GetFullPath(Path.Combine(Application.dataPath, "../../_local_refs/claude/captures"));
            string v1 = Path.Combine(captures, "impact-v1-run-01/frames/stills"), d2 = Path.Combine(captures, "impact-d2-run-06/frames");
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
                AssetDatabase.GetAssetPath(qa.white), AssetDatabase.GetAssetPath(qa.silhouette), AssetDatabase.GetAssetPath(qa.manga), AssetDatabase.GetAssetPath(qa.accent),
                AssetDatabase.GetAssetPath(qa.clean)
            };
            string hashes = Hash(protectedFiles);
            var scene = EditorSceneManager.GetActiveScene();
            float scale = Time.timeScale;
            int owned = Owned();
            var c67 = Timed(qa.silhouette, .067f);
            var off = Timed(qa.line, .067f);
            off.enabled = false;
            var withLink = Timed(qa.line, qa.line.duration);
            withLink.linkDuration = .12f;
            var small = new Rect(0, 0, 192, 108);
            int Compare(Texture t, string png)
            {
                var image = new Texture2D(2, 2);
                image.LoadImage(File.ReadAllBytes(png));
                int diff = Difference(image.GetPixels32(), BlackFlashCodexV7Validation.Read(t), 0);
                Object.DestroyImmediate(image);
                return diff;
            }

            // 1. 기존 후보 보존: A~E는 V1 검수 프레임, D2는 D2 검수 프레임(단발·연속 전체)과 같아야 한다.
            int worst = 0, compared = 0;
            foreach (var c in new[] { ImpactCandidate.A, ImpactCandidate.B, ImpactCandidate.C, ImpactCandidate.D, ImpactCandidate.E })
            {
                using var v = new BlackFlashImpactFramePreview(qa, c);
                float hit = v.Clock.Contact(0);
                foreach (var view in new[] { Player, Views[2] })
                    foreach (var (name, at) in new[] { ("1-before", -1 / 60f), ("2-impact", 1 / 60f), ("3-burst", 8 / 60f), ("4-recovered", 1.05f) })
                    {
                        var t = v.Render(Wide, hit + at + .0005f, view.yaw, view.pitch, view.close);
                        string png = Path.Combine(v1, view.key, $"{c}-{name}.png");
                        if (!File.Exists(png)) continue;
                        worst = Mathf.Max(worst, Compare(t, png));
                        compared++;
                    }
            }
            Check("A-E-preserved", compared == 40 && worst == 0, $"정지 프레임 {compared}장, V1 run-01과 최대 {worst}px 차이");
            worst = compared = 0;
            foreach (var (name, chain) in new[] { ("D2", false), ("D2-chain", true) })
            {
                using var v = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D2, chain);
                float start = v.Clock.Contact(0) - 20 / 60f;
                string folder = Path.Combine(d2, "player", name);
                for (int i = 0; File.Exists(Path.Combine(folder, $"{i:D4}.png")); i++)
                {
                    var t = v.Render(Wide, start + i / 60f + .0005f, Player.yaw, Player.pitch, Player.close);
                    worst = Mathf.Max(worst, Compare(t, Path.Combine(folder, $"{i:D4}.png")));
                    compared++;
                }
            }
            foreach (var kind in new[] { StrikeKind.Punch, StrikeKind.Kick })
            {
                using var s = new ImpactFrameCharacterStage(kind);
                foreach (var view in new[] { Mid, Player })
                {
                    var t = s.Render(Wide, ImpactFrameCharacterStage.Hit + 1 / 60f + .0005f, view.yaw, view.pitch, view.distance, view.close, qa.clean);
                    worst = Mathf.Max(worst, Compare(t, Path.Combine(d2, "stills", view.key, $"Gojo-{kind}-D2.png")));
                    compared++;
                }
            }
            Check("D2-preserved", compared > 150 && worst == 0, $"D2 단발·연속·Gojo 프레임 {compared}장, D2 run-06과 최대 {worst}px 차이");

            // 2. 67ms 실제 시간, 적중·흑섬·소리는 A와 동일.
            using (var a = new BlackFlashImpactFramePreview(qa, ImpactCandidate.A))
            using (var v = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D3, false, withLink))
            {
                float hit = v.Clock.Contact(0);
                int count = 0, first = -1, links = 0, firstLink = -1;
                for (int i = -3; i < 20; i++)
                {
                    v.Render(small, hit + i / 60f + .0005f, Player.yaw, Player.pitch, Player.close);
                    if (v.LastWeight > 0) { count++; if (first < 0) first = i; }
                    if (v.LastLink > 0) { links++; if (firstLink < 0) firstLink = i; }
                }
                Check("D3-duration-67ms", Mathf.Approximately(qa.line.duration, .067f) && count == 4 && first == 0, $"60fps에서 {count}프레임, 첫 프레임 적중 +{first}");
                Check("D3-link-default-off", qa.line.linkDuration == 0 && qa.line.Link(qa.line.duration + .01f) == 0, "마무리 후보 프리셋의 연결 윤곽은 기본 끔");
                Check("D3-link-window", firstLink == first + count && links >= 6 && links <= 8, $"연결 윤곽 {links}프레임, 적중 +{firstLink}부터(컷 직후)");
                a.Render(small, hit + .0005f, Player.yaw, Player.pitch, Player.close);
                v.Render(small, hit + .0005f, Player.yaw, Player.pitch, Player.close);
                var sounds = BlackFlashClaudeV10Profile.Load();
                Check("D3-hit-events-unchanged", Mathf.Abs(v.Clock.Contact(0) - a.Clock.Contact(0)) < 1e-5f && Mathf.Abs(a.V12.View.EffectAge - v.V12.View.EffectAge) < 1e-6f
                    && a.Clock.Mix(sounds, 0, 1.5f).SequenceEqual(v.Clock.Mix(sounds, 0, 1.5f)), "적중 시각·흑섬 VFX 경과·소리 파형이 A와 동일");
            }

            // 3. 흑섬 본체 보존: 연결 윤곽을 끄면 컷 이후 화면이 그대로이고, 켜도 검은 본체 화소와 윤곽 밖은 바뀌지 않는다.
            using (var on = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D3, true, withLink))
            using (var bare = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D3, true))
            using (var plain = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D3, true, off, true))
            {
                int offWorst = 0, offCount = 0, onMax = 0, bodyChanged = 0, after = 0, linkFrames = 0;
                float start = on.Clock.Contact(0), end = on.Clock.Contact(1) + 40 / 60f;
                for (float at = start; at < end; at += 1 / 60f)
                {
                    var linked = BlackFlashCodexV7Validation.Read(on.Render(Wide, at + .0005f, Player.yaw, Player.pitch, Player.close));
                    bool cut = on.LastWeight > 0, link = on.LastLink > 0;
                    if (cut) continue;
                    var without = BlackFlashCodexV7Validation.Read(bare.Render(Wide, at + .0005f, Player.yaw, Player.pitch, Player.close));
                    var original = BlackFlashCodexV7Validation.Read(plain.Render(Wide, at + .0005f, Player.yaw, Player.pitch, Player.close));
                    offWorst = Mathf.Max(offWorst, Difference(without, original, 0));
                    offCount++;
                    if (!link) { after = Mathf.Max(after, Difference(linked, original, 0)); continue; }
                    linkFrames++;
                    int changed = 0;
                    for (int i = 0; i < linked.Length; i++)
                    {
                        if (linked[i].Equals(original[i])) continue;
                        changed++;
                        if (original[i].r < 12 && original[i].g < 12 && original[i].b < 12) bodyChanged++;
                    }
                    onMax = Mathf.Max(onMax, changed);
                }
                Check("body-unchanged-link-off", offWorst == 0, $"기본 D3(연결 윤곽 끔)의 컷 외 {offCount}프레임, 원래 흑섬과 최대 {offWorst}px 차이");
                Check("body-restored-after-link", after == 0, $"연결 윤곽 종료 뒤 최대 {after}px 차이");
                Check("link-limited", linkFrames > 0 && onMax > 100 && onMax < 960 * 540 * .02f && bodyChanged < 60,
                    $"{linkFrames}프레임, 한 프레임 최대 {onMax}px({onMax * 100f / (960 * 540):0.00}%), 검은 본체 화소 변경 누계 {bodyChanged}px");
            }

            // 4. 컷의 모든 프레임: 역할 구분, 면 유지, 두 톤 순도. 연속 두 번째 적중 포함.
            using (var v = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D3, true))
            using (var old = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D2, true))
            {
                for (int h = 0; h < 2; h++)
                {
                    foreach (var view in new[] { Player, Views[2] })
                    {
                        var attacker = new List<float>();
                        var victim = new List<float>();
                        float gray = 0, grayOld = 0, weight = 0;
                        for (int i = 0; i < 8; i++)
                        {
                            v.Render(Wide, v.Clock.Contact(h) + i / 60f + .0005f, view.yaw, view.pitch, view.close);
                            if (v.LastWeight <= 0) continue;
                            weight = v.LastWeight;
                            var roles = Roles(v.Renderer.Buffer);
                            attacker.Add(Ink(v.Renderer, roles, v.Renderer.Buffer.width, 1).black);
                            victim.Add(Ink(v.Renderer, roles, v.Renderer.Buffer.width, 2).black);
                            gray = Mathf.Max(gray, Gray(v.Renderer, roles, v.Renderer.Buffer.width));
                            old.Render(Wide, old.Clock.Contact(h) + i / 60f + .0005f, view.yaw, view.pitch, view.close);
                            if (old.LastWeight > 0) grayOld = Mathf.Max(grayOld, Gray(old.Renderer, Roles(old.Renderer.Buffer), old.Renderer.Buffer.width));
                        }
                        string key = $"hit{h + 1}-{view.key}";
                        int expect = h == 0 ? 4 : 3;
                        bool any = attacker.Count == expect;
                        string shares = $"공격자 {string.Join("/", attacker.Select(x => (x * 100).ToString("0")))}% · 피격자 {string.Join("/", victim.Select(x => (x * 100).ToString("0")))}%";
                        Check($"D3-roles-{key}", any && victim.Min() - attacker.Max() > .25f, $"검은 면 {shares}");
                        Check($"D3-attacker-not-lump-{key}", any && attacker.Max() < .55f && attacker.Min() > .12f, $"공격자 검은 면 {attacker.DefaultIfEmpty().Min() * 100:0}~{attacker.DefaultIfEmpty().Max() * 100:0}%");
                        Check($"D3-tone-stable-{key}", any && attacker.Max() - attacker.Min() < .1f && victim.Max() - victim.Min() < .1f, $"{attacker.Count}프레임(세기 {weight:0.00})");
                        Check($"D3-two-tone-{key}", any && gray < .2f, $"캐릭터의 중간 회색 최대 {gray * 100:0.0}% (같은 조건 D2 {grayOld * 100:0.0}%)");
                    }
                }
            }

            // 5. 점무늬 부재.
            foreach (var view in new[] { Player, Views[2] })
            {
                using var d = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D);
                using var v = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D3);
                d.Render(Wide, d.Clock.Contact(0) + 1 / 60f + .0005f, view.yaw, view.pitch, view.close);
                var roles = Roles(d.Renderer.Buffer);
                v.Render(Wide, v.Clock.Contact(0) + 1 / 60f + .0005f, view.yaw, view.pitch, view.close);
                int before = 0, now = 0;
                foreach (int role in new[] { 1, 2 })
                {
                    before += Ink(d.Renderer, roles, d.Renderer.Buffer.width, role).transitions;
                    now += Ink(v.Renderer, roles, d.Renderer.Buffer.width, role).transitions;
                }
                Check($"D3-no-pattern-{view.key}", now < before * .45f, $"캐릭터 안 가로 흑백 전환 D {before} → D3 {now} ({now * 100f / Mathf.Max(1, before):0}%)");
            }

            // 6. 다른 모델(Gojo 펀치·킥): 공격자가 검은 덩어리가 아니고 피격자와 갈린다.
            foreach (var kind in new[] { StrikeKind.Punch, StrikeKind.Kick })
            {
                using var s = new ImpactFrameCharacterStage(kind);
                foreach (var view in new[] { Mid, Player })
                {
                    s.Render(Wide, ImpactFrameCharacterStage.Hit + .0005f, view.yaw, view.pitch, view.distance, view.close, qa.line);
                    var roles = Roles(s.Renderer.Buffer);
                    var attacker = Ink(s.Renderer, roles, s.Renderer.Buffer.width, 1);
                    var victim = Ink(s.Renderer, roles, s.Renderer.Buffer.width, 2);
                    s.Render(Wide, ImpactFrameCharacterStage.Hit + .0005f, view.yaw, view.pitch, view.distance, view.close, qa.clean);
                    var before = Ink(s.Renderer, Roles(s.Renderer.Buffer), s.Renderer.Buffer.width, 1);
                    Check($"D3-gojo-{kind}-{view.key}", attacker.pixels > 600 && attacker.black > .12f && attacker.black < .6f && victim.black - attacker.black > .2f,
                        $"공격자 검은 면 D2 {before.black * 100:0}% → D3 {attacker.black * 100:0}% · 피격자 {victim.black * 100:0}% ({attacker.pixels}px)");
                }
            }

            // 7. 기록.
            void Clip(string name, ImpactCandidate c, ImpactFrameProfile profile, bool chain, (string key, float yaw, float pitch, float distance, float close) view, params (string key, float yaw, float pitch, float distance, float close)[] stills)
            {
                using var v = new BlackFlashImpactFramePreview(qa, c, chain, profile);
                float hit = v.Clock.Contact(0), start = hit - 20 / 60f, end = v.Clock.Contact(v.Clock.wall.Length - 1) + 1f;
                int count = Mathf.CeilToInt((end - start) * 60);
                string folder = Path.Combine(frames, view.key, name);
                for (int i = 0; i < count; i++)
                    Save(v.Render(Wide, start + i / 60f + .0005f, view.yaw, view.pitch, view.close), Path.Combine(folder, $"{i:D4}.png"));
                File.WriteAllBytes(Path.Combine(folder, "mix.wav"), V10Sound.Wav(v.Clock.Mix(BlackFlashClaudeV10Profile.Load(), start, start + count / 60f)));
                File.WriteAllText(Path.Combine(folder, "hit.txt"), string.Join(" ", v.Clock.wall.Select(w => ((w - start) * 1000).ToString("F1", CultureInfo.InvariantCulture))));
                foreach (var still in stills)
                    Save(v.Render(Wide, hit + 1 / 60f + .0005f, still.yaw, still.pitch, still.close), Path.Combine(frames, "stills", still.key, name + ".png"));
            }
            var street = Views[1];
            Clip("C67", ImpactCandidate.C, c67, false, Player, Player, Views[2]);
            Clip("D2", ImpactCandidate.D2, null, false, Player, Player, Views[2]);
            Clip("D3", ImpactCandidate.D3, null, false, Player, Player, Views[2], street);
            Clip("D3-link", ImpactCandidate.D3, withLink, false, Player);
            Clip("D3-chain", ImpactCandidate.D3, null, true, Player);
            Clip("D3", ImpactCandidate.D3, null, false, street);
            Clip("D3-link", ImpactCandidate.D3, withLink, false, street);
            foreach (var kind in new[] { StrikeKind.Punch, StrikeKind.Kick })
            {
                using var s = new ImpactFrameCharacterStage(kind);
                foreach (var view in new[] { Mid, Player })
                    foreach (var (name, profile) in new[] { ("D2", qa.clean), ("D3", qa.line) })
                    {
                        string folder = Path.Combine(frames, view.key, $"Gojo-{kind}-{name}");
                        for (int i = 0; i < 66; i++)
                            Save(s.Render(Wide, i / 60f + .0005f, view.yaw, view.pitch, view.distance, view.close, profile), Path.Combine(folder, $"{i:D4}.png"));
                        File.WriteAllBytes(Path.Combine(folder, "mix.wav"), V10Sound.Wav(HitMix(ImpactFrameCharacterStage.Hit, 0, 66 / 60f)));
                        File.WriteAllText(Path.Combine(folder, "hit.txt"), (ImpactFrameCharacterStage.Hit * 1000).ToString("F1", CultureInfo.InvariantCulture));
                        Save(s.Render(Wide, ImpactFrameCharacterStage.Hit + 1 / 60f + .0005f, view.yaw, view.pitch, view.distance, view.close, profile),
                            Path.Combine(frames, "stills", view.key, $"Gojo-{kind}-{name}.png"));
                    }
                // 얼굴·손 내부 선 확인용 각도(게임 카메라 아님).
                Save(s.Render(Wide, ImpactFrameCharacterStage.Hit + 1 / 60f + .0005f, 120, 8, 5.5f, .55f, qa.line), Path.Combine(frames, "stills", "face", $"Gojo-{kind}-D3.png"));
            }

            Info("render-size", "D3는 D2처럼 2배 해상도로 합성한다. GPU 시간은 측정하지 않았다.");
            var window = BlackFlashImpactFrameWindow.Smoke().Split('/');
            Check("window", window[0] == window[1], string.Join("/", window));
            foreach (var made in new[] { c67, off, withLink }) Object.DestroyImmediate(made);
            Check("isolated", Time.timeScale == scale && EditorSceneManager.GetActiveScene() == scene, $"timeScale={Time.timeScale}");
            Check("protected-assets-untouched", hashes == Hash(protectedFiles), "V9·V12·Gojo 모델/재질·시부야 씬·캐릭터 프리팹·B~E와 D2 프리셋 파일 해시");
            Check("resource-cleanup", Owned() == owned, $"before={owned}, after={Owned()}");
            File.WriteAllLines(Path.Combine(root, "results.txt"), report.Prepend($"{report.Count(l => l.StartsWith("PASS"))} PASS / {errors} FAIL"));
            foreach (string line in report) Debug.Log("[IMPACT] " + line);
            if (errors > 0) throw new InvalidOperationException($"검수 실패 {errors}개");
        }
    }
}
