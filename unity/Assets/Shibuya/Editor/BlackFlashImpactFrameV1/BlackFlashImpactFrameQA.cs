using System;
using System.Collections.Generic;
using JJKGame.Presentation;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    internal enum ImpactCandidate { A, B, C, D, E, D17, D33, D67, D2, D3 }

    // 흑섬 V12 최종 프리셋 위에 공용 임팩트 프레임을 얹는 독립 검수 설정. 실제 전투는 읽지 않는다.
    public sealed class BlackFlashImpactFrameQAProfile : ScriptableObject
    {
        internal const string Folder = "Assets/Shibuya/Editor/BlackFlashImpactFrameV1/";
        internal const string Path = Folder + "흑섬 임팩트 프레임 QA.asset";

        [SerializeField] internal ImpactFrameProfile white, silhouette, manga, accent, clean, line;
        [SerializeField, Range(0, 1)] internal float contactGlow = .35f;
        [SerializeField, Range(.3f, 1)] internal float contactGlowSize = .7f;
        [SerializeField] internal bool redAfterImpact = true;

        internal static BlackFlashImpactFrameQAProfile LoadOrCreate()
        {
            var qa = AssetDatabase.LoadAssetAtPath<BlackFlashImpactFrameQAProfile>(Path);
            if (qa == null)
            {
                qa = CreateInstance<BlackFlashImpactFrameQAProfile>();
                AssetDatabase.CreateAsset(qa, Path);
            }
            if (qa.white == null) qa.white = Preset("임팩트 프레임 B 백색 개선", p => { p.style = ImpactFrameStyle.White; p.duration = .033f; });
            if (qa.silhouette == null) qa.silhouette = Preset("임팩트 프레임 C 실루엣", p => p.style = ImpactFrameStyle.Silhouette);
            if (qa.manga == null) qa.manga = Preset("임팩트 프레임 D 만화풍", p => { });
            if (qa.accent == null) qa.accent = Preset("임팩트 프레임 E 만화풍 선택 색상", p => p.accent = .85f);
            if (qa.clean == null) qa.clean = Preset("임팩트 프레임 D2 선명암", p =>
            {
                p.style = ImpactFrameStyle.Anime;
                p.duration = .067f;
                p.contrast = 2;
                p.shadowThreshold = .53f;
                p.detailKeep = .2f;
                p.lightYaw = -62;
                p.lightHeight = 36;
                p.rimLight = .5f;
                p.innerLines = .8f;
                p.roleContrast = .04f;
                p.attackerLightYaw = -118;
                p.attackerRimWidth = 4.5f;
                p.focusLines = .1f;
            });
            if (qa.line == null) qa.line = Preset("임팩트 프레임 D3 선 중심", p =>
            {
                p.style = ImpactFrameStyle.Line;
                p.duration = .067f;
                p.detailKeep = .2f;
                p.attackerShadow = .3f;
                p.victimShadow = .9f;
                p.attackerShadeWidth = .14f;
                p.attackerOutline = 2.2f;
                p.lightYaw = -62;
                p.lightHeight = 36;
                p.innerLines = .8f;
                p.attackerLightYaw = -45;
                p.simplify = .4f;
                p.focusLines = .1f;
                p.repeatStrength = 1;
                // 컷 직후 연결 윤곽은 선택 항목이라 기본 끔. 시험한 값은 유지 시간 .12초.
                p.linkDuration = 0;
                p.linkStrength = .7f;
                p.linkWidth = 3;
                p.linkReach = .26f;
            });
            EditorUtility.SetDirty(qa);
            AssetDatabase.SaveAssetIfDirty(qa);
            return qa;
        }

        static ImpactFrameProfile Preset(string name, Action<ImpactFrameProfile> setup)
        {
            string path = Folder + name + ".asset";
            var p = AssetDatabase.LoadAssetAtPath<ImpactFrameProfile>(path);
            if (p != null) return p;
            p = CreateInstance<ImpactFrameProfile>();
            p.shader = Shader.Find("Hidden/JJK/ImpactFrame");
            setup(p);
            AssetDatabase.CreateAsset(p, path);
            return p;
        }

        internal ImpactFrameProfile For(ImpactCandidate c) => c switch
        {
            ImpactCandidate.A => null,
            ImpactCandidate.B => white,
            ImpactCandidate.C => silhouette,
            ImpactCandidate.E => accent,
            ImpactCandidate.D2 => clean,
            ImpactCandidate.D3 => line,
            _ => manga
        };

        internal static float DurationOverride(ImpactCandidate c) => c switch
        {
            ImpactCandidate.D17 => .017f,
            ImpactCandidate.D33 => .033f,
            ImpactCandidate.D67 => .067f,
            _ => -1
        };
    }

    [CustomEditor(typeof(BlackFlashImpactFrameQAProfile))]
    sealed class BlackFlashImpactFrameQAProfileInspector : Editor
    {
        static readonly (string field, string label, string tip)[] Rows =
        {
            ("white", "B 백색 개선 프리셋", null),
            ("silhouette", "C 실루엣 프리셋", null),
            ("manga", "D 만화풍 프리셋", "지속시간 비교 후보(17·33·67ms)는 이 프리셋의 시간만 바꿔 쓴다."),
            ("accent", "E 선택 색상 프리셋", null),
            ("clean", "D2 선·명암 프리셋 (67ms)", "점무늬 없는 순흑·순백 면과 윤곽선"),
            ("line", "D3 선 중심 프리셋 (67ms, 마무리 후보)", "공격자는 흰 선화, 피격자는 검은 면 + 흰 선"),
            ("contactGlow", "흑섬 접촉 광구 배율 (B~E)", "V9 접촉 흰 광구가 주먹을 가리지 않도록 줄인다. 1이면 V12 그대로"),
            ("contactGlowSize", "흑섬 접촉 광구 크기 배율 (B~E)", null),
            ("redAfterImpact", "임팩트 프레임 직후 적색 세계 바로 표시 (B~E)", "VFX 감속 중에도 흰 반전 화면을 다시 보이지 않고 적색 단계로 넘어간다. 파열·풍압 시간표는 그대로다."),
        };

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.LabelField("흑섬 V12 최종 프리셋 + 공용 임팩트 프레임 (독립 검수 전용)", EditorStyles.boldLabel);
            foreach (var (field, label, tip) in Rows)
                EditorGUILayout.PropertyField(serializedObject.FindProperty(field), new GUIContent(label, tip));
            serializedObject.ApplyModifiedProperties();
        }
    }

    // V12 최종 프리셋을 그대로 그리고, 적중 직후 실제 시간 구간에만 임팩트 프레임으로 화면을 바꾼다.
    internal sealed class BlackFlashImpactFramePreview : IDisposable
    {
        readonly BlackFlashClaudeV12Preview v12;
        readonly ImpactFrameRenderer renderer = new();
        readonly ImpactFrameProfile impact;
        readonly bool redAfter;
        readonly List<ImpactFrameActor> actors = new();

        internal readonly ImpactCandidate Candidate;
        internal BlackFlashClaudeV12Preview V12 => v12;
        internal V12Clock Clock => v12.Clock;
        internal ImpactFrameRenderer Renderer => renderer;
        internal ImpactFrameProfile Impact => impact;
        internal float LastWeight { get; private set; }
        internal float LastLink { get; private set; }

        internal BlackFlashImpactFramePreview(BlackFlashImpactFrameQAProfile qa, ImpactCandidate candidate, bool chain = false, ImpactFrameProfile overrideProfile = null, bool adjustLook = true)
        {
            Candidate = candidate;
            var source = overrideProfile != null ? overrideProfile : qa.For(candidate);
            if (source != null)
            {
                impact = Object.Instantiate(source);
                impact.hideFlags = HideFlags.HideAndDontSave;
                float d = BlackFlashImpactFrameQAProfile.DurationOverride(candidate);
                if (d > 0) impact.duration = d;
            }
            bool adjust = impact != null && adjustLook;
            redAfter = adjust && qa.redAfterImpact;
            float glow = qa.contactGlow, size = qa.contactGlowSize;
            v12 = new BlackFlashClaudeV12Preview(BlackFlashClaudeV12Profile.LoadOrCreate(), V12Candidate.Final, chain,
                adjust ? look => { look.impactContact *= glow; look.contactSize *= size; } : null);
        }

        internal (int hit, float since, float gap) Moment(float wall)
        {
            int hit = -1;
            for (int i = 0; i < Clock.wall.Length; i++) if (wall >= Clock.Contact(i)) hit = i;
            if (hit < 0) return (-1, -1, -1);
            return (hit, wall - Clock.Contact(hit), hit > 0 ? Clock.Contact(hit) - Clock.Contact(hit - 1) : -1);
        }

        internal Texture Render(Rect rect, float wall, float yaw, float pitch, float close = 1)
        {
            var (hit, since, gap) = Moment(wall);
            float weight = impact != null && hit >= 0 ? impact.Weight(since, gap) : 0;
            var view = v12.View;
            view.ScreenFloor = redAfter && hit >= 0 && since >= impact.Shape(gap).duration ? v12.Look.redPeak : float.NegativeInfinity;
            var shown = v12.Render(rect, wall, yaw, pitch, close);
            LastWeight = weight;
            float link = weight <= 0 && impact != null && hit >= 0 ? impact.Link(since, gap) : 0;
            LastLink = link;
            if (weight <= 0 && link <= 0) return shown;
            if (actors.Count == 0)
            {
                var stage = view.Performance;
                actors.Add(new ImpactFrameActor(stage.Street, ImpactActorRole.Environment));
                actors.Add(new ImpactFrameActor(stage.Fighter(false), ImpactActorRole.Attacker));
                actors.Add(new ImpactFrameActor(stage.Fighter(true), ImpactActorRole.Victim));
            }
            // 연결 윤곽은 이미 카메라 이동이 적용된 흑섬 화면 위에 얹는다.
            if (link > 0)
                return renderer.Afterimage(view.Camera, view.Stage.width, view.Stage.height, actors, Clock.motion.contacts[hit].point, impact, link, shown, view.Visible, view.LastCamera);
            var frame = renderer.Render(view.Camera, view.Stage.width, view.Stage.height, actors, Clock.motion.contacts[hit].point, impact, weight, shown);
            return view.ApplyCamera(frame);
        }

        public void Dispose()
        {
            renderer.Dispose();
            v12.Dispose();
            if (impact != null) Object.DestroyImmediate(impact);
        }
    }
}
