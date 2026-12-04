using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using JJKGame.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    public static partial class BlackFlashImpactFrameValidation
    {
        static (string key, float yaw, float pitch, float distance, float close) Player => Views[0];
        static readonly (string key, float yaw, float pitch, float distance, float close) Mid = ("mid", 55, 10, 5.5f, .8f);

        // 캐릭터 무대용 임시 적중음(V10과 같은 원본). 흑섬음은 넣지 않는다.
        internal static float[] HitMix(float hit, float from, float to)
        {
            var mix = new float[Mathf.CeilToInt((to - from) * V10Sound.Rate)];
            var data = V10Sound.HitSource();
            float step = 22050f / V10Sound.Rate * 1.05f;
            int start = Mathf.RoundToInt((hit - from) * V10Sound.Rate);
            for (int i = 0; start + i < mix.Length && i * step < data.Length - 1; i++)
            {
                if (start + i < 0) continue;
                float at = i * step;
                int n = (int)at;
                mix[start + i] = Mathf.Clamp(Mathf.Lerp(data[n], data[n + 1], at - n) * .5f, -1, 1);
            }
            return mix;
        }

        public static void Capture()
        {
            string root = Arg("-claudeOut");
            string frames = Arg("-claudeFrames", Path.Combine(root, "frames"));
            bool record = !Environment.GetCommandLineArgs().Contains("-claudeChecksOnly");
            var report = new List<string>();
            int errors = 0;
            void Check(string key, bool ok, string value)
            {
                report.Add($"{(ok ? "PASS" : "FAIL")} {key} {value}");
                if (!ok) errors++;
            }
            void Info(string key, string value) => report.Add($"INFO {key} {value}");

            var protectedFiles = new[]
            {
                "Assets/Shibuya/Editor/BlackFlashClaudeV9", "Assets/Shibuya/Editor/BlackFlashV9Timing/흑섬 V9 타이밍 QA.asset",
                "Assets/Shibuya/Editor/BlackFlashClaudeV10", "Assets/Shibuya/Editor/BlackFlashClaudeV11",
                BlackFlashClaudeV12Profile.Path, BlackFlashClaudeV12Profile.FinalPath, "Assets/LocalModels/Gojo", ShibuyaSceneBuilder.ScenePath,
                "Assets/Shibuya/Prefabs"
            };
            string hashes = Hash(protectedFiles);
            var scene = EditorSceneManager.GetActiveScene();
            float scale = Time.timeScale;
            int owned = Owned();
            var qa = BlackFlashImpactFrameQAProfile.LoadOrCreate();
            Check("GPU", SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null, $"{Application.unityVersion} {SystemInfo.graphicsDeviceType} {SystemInfo.graphicsDeviceName}");
            Color32[] At(BlackFlashImpactFramePreview v, float wall, (string key, float yaw, float pitch, float distance, float close) view) => BlackFlashCodexV7Validation.Read(v.Render(Wide, wall, view.yaw, view.pitch, view.close));

            // 1. 기능을 끄면 V12 최종 프리셋 화면을 그대로 재현한다(이전 검수 프레임과 화소 비교).
            var off = Object.Instantiate(qa.manga);
            off.enabled = false;
            off.hideFlags = HideFlags.HideAndDontSave;
            string old = Path.GetFullPath(Path.Combine(Application.dataPath, "../../_local_refs/claude/captures/v12-final-01/frames/player/Final"));
            using (var v = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D, false, off, false))
            {
                float start = v.Clock.Contact(0) - 20 / 60f;
                int worst = -1, compared = 0;
                for (int i = 0; i < 96 && Directory.Exists(old); i += 3)
                {
                    string png = Path.Combine(old, $"{i:D4}.png");
                    if (!File.Exists(png)) continue;
                    var image = new Texture2D(2, 2);
                    image.LoadImage(File.ReadAllBytes(png));
                    worst = Mathf.Max(worst, Difference(image.GetPixels32(), At(v, start + i / 60f + .0005f, Player), 0));
                    Object.DestroyImmediate(image);
                    compared++;
                }
                Check("off-reproduces-v12-final", compared >= 20 && worst == 0 && !v.Renderer.Allocated, $"V12 최종 프리셋 검수 프레임 {compared}장과 최대 {worst}px 차이, 임팩트 자원 생성 {v.Renderer.Allocated}");
            }

            // 2. 적중·흑섬·소리 시각은 그대로이고, 임팩트 프레임은 적중 프레임부터 실제 시간으로 정해진 프레임 수만 보인다.
            using (var a = new BlackFlashImpactFramePreview(qa, ImpactCandidate.A))
            using (var d = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D))
            {
                float hit = a.Clock.Contact(0);
                a.Render(Wide, hit + .0005f, Player.yaw, Player.pitch, Player.close);
                d.Render(Wide, hit + .0005f, Player.yaw, Player.pitch, Player.close);
                bool same = Mathf.Abs(d.Clock.Contact(0) - hit) < 1e-5f && Mathf.Abs(a.V12.View.EffectAge - d.V12.View.EffectAge) < 1e-6f
                    && a.Clock.Mix(BlackFlashClaudeV10Profile.Load(), 0, 1.5f).SequenceEqual(d.Clock.Mix(BlackFlashClaudeV10Profile.Load(), 0, 1.5f));
                Check("hit-events-unchanged", same && d.LastWeight > 0, $"적중 {hit:0.000}s, 흑섬 VFX 경과 {d.V12.View.EffectAge * 1000:0.0}ms, 소리 파형 동일, 적중 프레임 임팩트 세기 {d.LastWeight:0.00}");
                d.Render(Wide, hit - .0005f, Player.yaw, Player.pitch, Player.close);
                Check("no-impact-before-hit", d.LastWeight == 0, "적중 0.5ms 전 세기 0");
            }
            foreach (var (c, expect) in new[] { (ImpactCandidate.D17, 1), (ImpactCandidate.D33, 2), (ImpactCandidate.D, 3), (ImpactCandidate.D67, 4) })
            {
                using var v = new BlackFlashImpactFramePreview(qa, c);
                float hit = v.Clock.Contact(0);
                int count = 0, first = -1;
                for (int i = -3; i < 12; i++)
                {
                    v.Render(new Rect(0, 0, 192, 108), hit + i / 60f + .0005f, Player.yaw, Player.pitch, Player.close);
                    if (v.LastWeight > 0) { count++; if (first < 0) first = i; }
                }
                Check($"duration-{c}", count == expect && first == 0, $"60fps 기록에서 {count}프레임 (기대 {expect}), 첫 프레임 적중 +{first}");
            }
            // 렌더 FPS가 달라도 보이는 시간은 지정값에 맞고, 짧아도 첫 프레임은 보인다.
            var rows = new List<string>();
            bool fpsOk = true;
            foreach (float length in new[] { .017f, .033f, .05f, .067f })
                foreach (int fps in new[] { 30, 60, 144 })
                {
                    var p = Object.Instantiate(qa.manga);
                    p.duration = length;
                    float worstGap = 0;
                    int minFrames = int.MaxValue;
                    for (int phase = 0; phase < 16; phase++)
                    {
                        var clock = new ImpactFrameClock();
                        double t0 = 10 + phase / (16.0 * fps);
                        clock.Trigger(p, t0 - (phase % 4) * .001);
                        int shown = 0;
                        for (int k = 0; k < fps; k++) if (clock.Sample(t0 + k / (double)fps) > 0) shown++;
                        minFrames = Mathf.Min(minFrames, shown);
                        worstGap = Mathf.Max(worstGap, Mathf.Abs(shown / (float)fps - length));
                    }
                    Object.DestroyImmediate(p);
                    bool ok = minFrames >= 1 && worstGap <= 1f / fps + 1e-4f;
                    fpsOk &= ok;
                    rows.Add($"{length * 1000:0}ms@{fps}fps={minFrames}+프레임(오차≤{worstGap * 1000:0}ms)");
                }
            Check("fps-independent-clock", fpsOk, string.Join(" ", rows));

            // 3. 실제 자세 반영, 공격자·피격자 분리, 접촉점 위치. 4. 종료 뒤 원래 흑섬 화면 복귀.
            using (var d = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D))
            using (var plain = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D, false, off, true))
            {
                float hit = d.Clock.Contact(0);
                d.Render(Wide, hit + .0005f, Player.yaw, Player.pitch, Player.close);
                var m0 = Roles(d.Renderer.Buffer);
                d.Render(Wide, hit + 2 / 60f + .0005f, Player.yaw, Player.pitch, Player.close);
                var m2 = Roles(d.Renderer.Buffer);
                int moved = m0.Where((r, i) => (r == 1 || r == 2 || m2[i] == 1 || m2[i] == 2) && r != m2[i]).Count();
                var camera = d.V12.View.Camera;
                var screen = camera.WorldToViewportPoint(d.Clock.motion.contacts[0].point);
                var near = Near(m0, 960, 540, screen, 14);
                Check("pose-follows-motion", moved > 0, $"적중 프레임과 +33ms 캐릭터 영역 차이 {moved}px (자세 감속 중에도 움직임)");
                Check("actors-separated", m0.Count(r => r == 1) > 50 && m0.Count(r => r == 2) > 50, $"게임 카메라 근사 공격자 {m0.Count(r => r == 1)}px · 피격자 {m0.Count(r => r == 2)}px / 960×540");
                Check("contact-on-actors", near.attacker > 0 && near.victim > 0, $"접촉점 반경 14px 안 공격자 {near.attacker}px · 피격자 {near.victim}px");
                int worst = 0;
                for (int i = 3; i < 70; i += 3) worst = Mathf.Max(worst, Difference(At(d, hit + i / 60f + .0005f, Player), At(plain, hit + i / 60f + .0005f, Player), 0));
                Check("restores-after-impact", worst == 0, $"임팩트 종료 뒤 23프레임에서 임팩트 없는 같은 흑섬 화면과 최대 {worst}px 차이");
            }
            using (var d = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D, true))
            {
                float second = d.Clock.Contact(1);
                int count = 0;
                float weight = 0;
                for (int i = 0; i < 8; i++)
                {
                    d.Render(new Rect(0, 0, 192, 108), second + i / 60f + .0005f, Player.yaw, Player.pitch, Player.close);
                    if (d.LastWeight > 0) { count++; weight = d.LastWeight; }
                }
                Check("chain-second-impact", count == 2 && Mathf.Approximately(weight, qa.manga.strength * qa.manga.repeatStrength), $"두 번째 적중(간격 {(second - d.Clock.Contact(0)) * 1000:0}ms) {count}프레임, 세기 {weight:0.00}");
            }

            // 5. 카메라별 상태 분리: 임팩트 프레임을 그린 직후 다른 프리뷰 화면이 영향받지 않는다.
            using (var a1 = new BlackFlashImpactFramePreview(qa, ImpactCandidate.A))
            {
                float hit = a1.Clock.Contact(0);
                var before = At(a1, hit + .0005f, Player);
                using var d = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D);
                d.Render(Wide, hit + .0005f, Views[2].yaw, Views[2].pitch, Views[2].close);
                Check("camera-isolated", Difference(before, At(a1, hit + .0005f, Player), 0) == 0, "다른 카메라에서 임팩트 프레임을 그린 뒤에도 A 화면 동일");
            }

            // 6. 다른 캐릭터 모델: SkinnedMeshRenderer·여러 재질, 펀치·킥 자세. 교체 뒤 상태 제거.
            RoleMap stageMask(StrikeKind kind, out ImpactFrameCharacterStage made)
            {
                made = new ImpactFrameCharacterStage(kind);
                made.Render(Wide, ImpactFrameCharacterStage.Hit + .0005f, Mid.yaw, Mid.pitch, Mid.distance, Mid.close, qa.manga);
                return new RoleMap(Roles(made.Renderer.Buffer));
            }
            var punch = stageMask(StrikeKind.Punch, out var punchStage);
            int skinned = punchStage.AttackerRenderers.Count(r => r is SkinnedMeshRenderer), materials = punchStage.AttackerRenderers.SelectMany(r => r.sharedMaterials).Distinct().Count();
            punchStage.Renderer.ForgetActors();
            bool forgot = punchStage.Renderer.OverrideCount == 0;
            punchStage.Dispose();
            var kick = stageMask(StrikeKind.Kick, out var kickStage);
            kickStage.Dispose();
            int union = punch.Values.Where((r, i) => r == 1 || kick.Values[i] == 1).Count(), overlap = punch.Values.Where((r, i) => r == 1 && kick.Values[i] == 1).Count();
            Check("other-model", skinned > 0 && materials >= 2 && punch.Values.Count(r => r == 1) > 1500 && kick.Values.Count(r => r == 1) > 1500,
                $"Gojo 스킨드 렌더러 {skinned}개, 재질 {materials}개, 공격자 화소 펀치 {punch.Values.Count(r => r == 1)} · 킥 {kick.Values.Count(r => r == 1)} (중간 거리)");
            Check("attack-poses-differ", union > 0 && overlap / (float)union < .85f, $"펀치·킥 공격자 영역 겹침 {overlap * 100f / Mathf.Max(1, union):0}%");
            Check("actor-swap-cleanup", forgot, "캐릭터 교체 시 대리 재질·구운 포즈 제거");
            Info("alpha-clip", "프로젝트의 사용 가능한 모델에 알파 클립 재질이 없어 실제 확인하지 못했다(코드 경로만 있음).");

            // 7. 기록
            if (record)
            {
                foreach (var c in new[] { ImpactCandidate.A, ImpactCandidate.B, ImpactCandidate.C, ImpactCandidate.D, ImpactCandidate.E, ImpactCandidate.D17, ImpactCandidate.D33, ImpactCandidate.D67 })
                    Record(frames, qa, c, false, Player);
                foreach (var c in new[] { ImpactCandidate.A, ImpactCandidate.D, ImpactCandidate.E }) Record(frames, qa, c, true, Player);
                foreach (var c in new[] { ImpactCandidate.A, ImpactCandidate.D }) Record(frames, qa, c, false, Views[1]);
                // 정지 시트: 적중 직전 · 임팩트 프레임 · 검붉은 작렬 · 정상 복귀 (근접은 명암 확인용)
                foreach (var c in new[] { ImpactCandidate.A, ImpactCandidate.B, ImpactCandidate.C, ImpactCandidate.D, ImpactCandidate.E })
                {
                    using var v = new BlackFlashImpactFramePreview(qa, c);
                    float hit = v.Clock.Contact(0);
                    foreach (var view in new[] { Player, Views[2] })
                        foreach (var (name, at) in new[] { ("1-before", -1 / 60f), ("2-impact", 1 / 60f), ("3-burst", 8 / 60f), ("4-recovered", 1.05f) })
                            Save(v.Render(Wide, hit + at + .0005f, view.yaw, view.pitch, view.close), Path.Combine(frames, "stills", view.key, $"{c}-{name}.png"));
                }
                foreach (var kind in new[] { StrikeKind.Punch, StrikeKind.Kick })
                {
                    using var s = new ImpactFrameCharacterStage(kind);
                    foreach (var view in new[] { Mid, Player })
                    {
                        string folder = Path.Combine(frames, view.key, "Gojo-" + kind);
                        for (int i = 0; i < 66; i++)
                            Save(s.Render(Wide, i / 60f + .0005f, view.yaw, view.pitch, view.distance, view.close, qa.manga), Path.Combine(folder, $"{i:D4}.png"));
                        File.WriteAllBytes(Path.Combine(folder, "mix.wav"), V10Sound.Wav(HitMix(ImpactFrameCharacterStage.Hit, 0, 66 / 60f)));
                        File.WriteAllText(Path.Combine(folder, "hit.txt"), (ImpactFrameCharacterStage.Hit * 1000).ToString("F1", CultureInfo.InvariantCulture));
                        foreach (var (name, at) in new[] { ("1-before", -2 / 60f), ("2-impact", 1 / 60f), ("4-recovered", .5f) })
                            Save(s.Render(Wide, ImpactFrameCharacterStage.Hit + at + .0005f, view.yaw, view.pitch, view.distance, view.close, qa.manga), Path.Combine(frames, "stills", view.key, $"Gojo-{kind}-{name}.png"));
                    }
                }
            }

            Check("window", BlackFlashImpactFrameWindow.Smoke() == "11/11", BlackFlashImpactFrameWindow.Smoke());
            Object.DestroyImmediate(off);
            Check("isolated", Time.timeScale == scale && EditorSceneManager.GetActiveScene() == scene, $"timeScale={Time.timeScale}");
            Check("protected-assets-untouched", hashes == Hash(protectedFiles), "V9·V9 Timing·V10·V11·V12 QA·V12 최종 프리셋·Gojo 모델/재질·시부야 씬·캐릭터 프리팹 파일 해시");
            Check("resource-cleanup", Owned() == owned, $"before={owned}, after={Owned()}");
            File.WriteAllLines(Path.Combine(root, "results.txt"), report.Prepend($"{report.Count(l => l.StartsWith("PASS"))} PASS / {errors} FAIL"));
            foreach (string line in report) Debug.Log("[IMPACT] " + line);
            if (errors > 0) throw new InvalidOperationException($"검수 실패 {errors}개");
        }

        sealed class RoleMap
        {
            internal readonly int[] Values;
            internal RoleMap(int[] values) => Values = values;
        }

        static void Record(string frames, BlackFlashImpactFrameQAProfile qa, ImpactCandidate c, bool chain, (string key, float yaw, float pitch, float distance, float close) view)
        {
            using var v = new BlackFlashImpactFramePreview(qa, c, chain);
            float hit = v.Clock.Contact(0), start = hit - 20 / 60f, end = v.Clock.Contact(v.Clock.wall.Length - 1) + 1f;
            int count = Mathf.CeilToInt((end - start) * 60);
            string folder = Path.Combine(frames, view.key, chain ? c + "-chain" : c.ToString());
            for (int i = 0; i < count; i++)
                Save(v.Render(Wide, start + i / 60f + .0005f, view.yaw, view.pitch, view.close), Path.Combine(folder, $"{i:D4}.png"));
            File.WriteAllBytes(Path.Combine(folder, "mix.wav"), V10Sound.Wav(v.Clock.Mix(BlackFlashClaudeV10Profile.Load(), start, start + count / 60f)));
            File.WriteAllText(Path.Combine(folder, "hit.txt"), string.Join(" ", v.Clock.wall.Select(w => ((w - start) * 1000).ToString("F1", CultureInfo.InvariantCulture))));
        }

        // 캐릭터 버퍼의 화소별 역할(0 없음, 1 공격자, 2 피격자, 4 배경).
        static int[] Roles(RenderTexture buffer)
        {
            var copy = new Texture2D(buffer.width, buffer.height, TextureFormat.RGBAFloat, false);
            var previous = RenderTexture.active;
            try
            {
                RenderTexture.active = buffer;
                copy.ReadPixels(new Rect(0, 0, buffer.width, buffer.height), 0, 0);
                return copy.GetPixels().Select(p => p.a > 0 ? Mathf.FloorToInt(p.b + 1e-4f) : 0).ToArray();
            }
            finally { RenderTexture.active = previous; Object.DestroyImmediate(copy); }
        }

        static (int attacker, int victim) Near(int[] roles, int width, int height, Vector3 viewport, int radius)
        {
            int cx = Mathf.RoundToInt(viewport.x * width), cy = Mathf.RoundToInt(viewport.y * height), a = 0, v = 0;
            for (int y = cy - radius; y <= cy + radius; y++)
                for (int x = cx - radius; x <= cx + radius; x++)
                {
                    if (x < 0 || y < 0 || x >= width || y >= height || (x - cx) * (x - cx) + (y - cy) * (y - cy) > radius * radius) continue;
                    int r = roles[y * width + x];
                    if (r == 1) a++;
                    if (r == 2) v++;
                }
            return (a, v);
        }

        static int Difference(Color32[] a, Color32[] b, int threshold)
        {
            if (a.Length != b.Length) return int.MaxValue;
            int n = 0;
            for (int i = 0; i < a.Length; i++)
                if (Mathf.Abs(a[i].r - b[i].r) > threshold || Mathf.Abs(a[i].g - b[i].g) > threshold || Mathf.Abs(a[i].b - b[i].b) > threshold) n++;
            return n;
        }

        static string Hash(IEnumerable<string> paths)
        {
            using var sha = SHA256.Create();
            var files = paths.SelectMany(p => Directory.Exists(p) ? Directory.GetFiles(p, "*", SearchOption.AllDirectories) : File.Exists(p) ? new[] { p } : Array.Empty<string>()).OrderBy(p => p, StringComparer.Ordinal);
            var all = files.SelectMany(f => sha.ComputeHash(File.ReadAllBytes(f))).ToArray();
            return Convert.ToBase64String(sha.ComputeHash(all)) + $" ({files.Count()}개)";
        }

        static int Owned() => Resources.FindObjectsOfTypeAll<Mesh>().Count(m => Ours(m.name)) + Resources.FindObjectsOfTypeAll<RenderTexture>().Count(t => Ours(t.name))
            + Resources.FindObjectsOfTypeAll<GameObject>().Count(g => Ours(g.name)) + Resources.FindObjectsOfTypeAll<Material>().Count(m => Ours(m.name));

        static bool Ours(string name) => name.StartsWith("V9 Timing ", StringComparison.Ordinal) || name.StartsWith("CLAUDE-V", StringComparison.Ordinal) || name.StartsWith("임팩트 프레임", StringComparison.Ordinal);
    }
}
