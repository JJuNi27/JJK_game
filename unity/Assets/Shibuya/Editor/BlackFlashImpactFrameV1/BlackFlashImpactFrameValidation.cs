using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    public static partial class BlackFlashImpactFrameValidation
    {
        internal static readonly Rect Wide = new Rect(0, 0, 960, 540);
        // 이름, 좌우각, 높이각, 거리, 시야 배율. 근접은 내부 명암 확인용(게임 카메라 아님).
        internal static readonly (string key, float yaw, float pitch, float distance, float close)[] Views =
        {
            ("player", 71, 16, 10.3f, .93f), ("street", 36, 24, 10.3f, 1), ("close", 50, 12, 10.3f, .32f)
        };

        static string Arg(string key, string fallback = null)
        {
            var args = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(args, key);
            if (at >= 0 && at + 1 < args.Length) return args[at + 1];
            return fallback ?? throw new InvalidOperationException($"{key} 값이 필요합니다.");
        }

        // 캐릭터 버퍼 통계: 깊이가 있는 화소 수와 역할별 화소 수.
        internal static string Stats(RenderTexture buffer)
        {
            var copy = new Texture2D(buffer.width, buffer.height, TextureFormat.RGBAFloat, false);
            var previous = RenderTexture.active;
            try
            {
                RenderTexture.active = buffer;
                copy.ReadPixels(new Rect(0, 0, buffer.width, buffer.height), 0, 0);
                var px = copy.GetPixels();
                var roles = px.Where(p => p.a > 0).GroupBy(p => Mathf.FloorToInt(p.b + 1e-4f)).OrderBy(g => g.Key).Select(g => $"{g.Key}:{g.Count()}");
                return $"filled={px.Count(p => p.a > 0)} roles={string.Join(",", roles)} depth={px.Where(p => p.a > 0).Select(p => p.a).DefaultIfEmpty().Min():0.00}-{px.Select(p => p.a).Max():0.00}";
            }
            finally { RenderTexture.active = previous; UnityEngine.Object.DestroyImmediate(copy); }
        }

        static void Save(Texture t, string path) => BlackFlashCodexV7Validation.Read(t, path);

        // 조정용: D3 프리셋 사본의 값을 바꿔 가며 흑섬 두 타격과 Gojo 자세를 한 번에 렌더한다.
        // -claudeVariants "이름:필드=값,필드=값|이름2:..."
        public static void Variants()
        {
            string root = Arg("-claudeOut");
            var qa = BlackFlashImpactFrameQAProfile.LoadOrCreate();
            var stages = new[] { StrikeKind.Punch, StrikeKind.Kick }.Select(k => (k, s: new ImpactFrameCharacterStage(k))).ToArray();
            try
            {
                foreach (string entry in Arg("-claudeVariants", "base:").Split('|'))
                {
                    var parts = entry.Split(':');
                    var p = UnityEngine.Object.Instantiate(qa.line);
                    p.hideFlags = HideFlags.HideAndDontSave;
                    foreach (string pair in parts[1].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        var kv = pair.Split('=');
                        typeof(JJKGame.Presentation.ImpactFrameProfile).GetField(kv[0]).SetValue(p, float.Parse(kv[1], System.Globalization.CultureInfo.InvariantCulture));
                    }
                    string folder = Path.Combine(root, parts[0]);
                    if (p.linkDuration > 0)
                        using (var v = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D3, false, p))
                            foreach (var view in new[] { Views[0], Views[2] })
                                for (int f = 3; f < 14; f++)
                                    Save(v.Render(Wide, v.Clock.Contact(0) + f / 60f + .0005f, view.yaw, view.pitch, view.close), Path.Combine(folder, $"link-{view.key}-{f:D2}.png"));
                    using (var v = new BlackFlashImpactFramePreview(qa, ImpactCandidate.D3, true, p))
                        for (int h = 0; h < 2; h++)
                            foreach (var view in new[] { Views[0], Views[2] })
                                Save(v.Render(Wide, v.Clock.Contact(h) + 1 / 60f + .0005f, view.yaw, view.pitch, view.close), Path.Combine(folder, $"{view.key}-hit{h + 1}.png"));
                    foreach (var (k, s) in stages)
                        foreach (var (key, yaw, pitch, distance, close) in new[] { ("mid", 55f, 10f, 5.5f, .8f), ("player", 71f, 16f, 10.3f, .93f), ("face", 120f, 8f, 5.5f, .55f) })
                            Save(s.Render(Wide, ImpactFrameCharacterStage.Hit + 1 / 60f + .0005f, yaw, pitch, distance, close, p), Path.Combine(folder, $"{k}-{key}.png"));
                    UnityEngine.Object.DestroyImmediate(p);
                }
            }
            finally { foreach (var (_, s) in stages) s.Dispose(); }
        }

        // 조정용: 흑섬 후보의 적중 전후 몇 프레임과 캐릭터 무대 펀치·킥.
        public static void Quick()
        {
            string root = Arg("-claudeOut");
            var qa = BlackFlashImpactFrameQAProfile.LoadOrCreate();
            var only = Arg("-claudeOnly", "A,C,D,E").Split(',').Select(s => (ImpactCandidate)Enum.Parse(typeof(ImpactCandidate), s)).ToArray();
            foreach (var c in only)
            {
                using var v = new BlackFlashImpactFramePreview(qa, c);
                float hit = v.Clock.Contact(0);
                foreach (var view in Views)
                    foreach (int f in new[] { -2, 0, 1, 2, 4, 8 })
                    {
                        if (view.key == "street" && f != 0) continue;
                        Save(v.Render(Wide, hit + f / 60f + .0005f, view.yaw, view.pitch, view.close), Path.Combine(root, $"{view.key}-{c}", $"{f + 2:D2}.png"));
                    }
                if (v.Renderer.Allocated) Debug.Log($"[IMPACT] {c} buffer {Stats(v.Renderer.Buffer)}");
                Debug.Log($"[IMPACT] {c} allocated={v.Renderer.Allocated} overrides={v.Renderer.OverrideCount}");
            }
            if (Arg("-claudeStage", "1") == "0") return;
            foreach (var kind in new[] { StrikeKind.Punch, StrikeKind.Kick })
            {
                using var s = new ImpactFrameCharacterStage(kind);
                foreach (var (key, yaw, pitch, distance, close) in new[] { ("mid", 55f, 10f, 5.5f, .8f), ("player", 71f, 16f, 10.3f, .93f) })
                    foreach (int f in new[] { -4, 0, 6 })
                        foreach (var c in only.Where(o => o == ImpactCandidate.D || o >= ImpactCandidate.D2))
                            Save(s.Render(Wide, ImpactFrameCharacterStage.Hit + f / 60f + .0005f, yaw, pitch, distance, close, qa.For(c)), Path.Combine(root, $"stage-{kind}-{key}-{c}", $"{f + 4:D2}.png"));
                Debug.Log($"[IMPACT] stage {kind} buffer {Stats(s.Renderer.Buffer)}");
                Debug.Log($"[IMPACT] stage {kind} renderers={s.AttackerRenderers.Length} skinned={s.AttackerRenderers.Count(r => r is SkinnedMeshRenderer)} materials={s.AttackerRenderers.Sum(r => r.sharedMaterials.Length)} overrides={s.Renderer.OverrideCount}");
            }
        }
    }
}
