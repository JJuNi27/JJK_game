using System;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    // V9 외형은 기존 Timing 프리뷰가 그대로 그린다. 여기서는 시간을 다시 배치한 자세 기록과
    // 정적 중 미세 주력만 더한다.
    internal sealed class BlackFlashClaudeV10Preview : IDisposable
    {
        internal const float Fov = 43, CameraDistance = 10.3f;
        readonly BlackFlashClaudeV10Profile profile;
        readonly BlackFlashClaudeV9Profile look;
        readonly BlackFlashV9TimingProfile tail, spark;
        readonly BlackFlashV9TimingPreview view;
        readonly Transform sparkRoot;
        readonly BlackFlashV9TimingResidue sparks;
        readonly V9TimingMotion sparkMotion;
        bool disposed;

        internal readonly V10Timeline Line;
        internal BlackFlashV9TimingPreview View => view;
        internal int SparkPulses => sparks?.Pulses ?? 0;

        internal BlackFlashClaudeV10Preview(BlackFlashClaudeV10Profile profile, V10Candidate candidate, bool chain)
        {
            this.profile = profile;
            Line = new V10Timeline(BlackFlashV9TimingStage.Load(chain), profile, candidate);
            var legacy = BlackFlashClaudeV6Profile.Load();
            look = Copy(BlackFlashClaudeV9Profile.Load());
            tail = Copy(BlackFlashV9TimingProfile.Load());
            try
            {
                if (candidate == V10Candidate.Custom)
                {
                    look.cameraPunch *= Mathf.Clamp(profile.cameraShock, 0, 3);
                    tail.residueEnd = profile.tailEnd;
                    tail.pulseGap = profile.tailGap;
                }
                view = new BlackFlashV9TimingPreview(look, legacy, tail, Line.motion) { Options = Line.options };
                if (!Line.foreshadow) return;
                // 기존 잔류 획 생성기를 축소해 접촉점에 둔다. 폭발 셰이더 합성을 그대로 지나므로 V9와 같은 검붉은 질감이다.
                var root = Resources.FindObjectsOfTypeAll<GameObject>().Single(g => g.name == "V9 Timing 검수").transform;
                sparkRoot = new GameObject("CLAUDE-V10 미세 주력") { hideFlags = HideFlags.HideAndDontSave }.transform;
                sparkRoot.SetParent(root, false);
                sparks = new BlackFlashV9TimingResidue(sparkRoot, legacy.maskShader);
                spark = Copy(tail);
                spark.residueEnd = 1.3f;
                spark.pulseGap = profile.foreshadowGap;
                spark.pulseScale = 1.7f;
                sparkMotion = new V9TimingMotion { contacts = new V9TimingContact[1] };
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        static T Copy<T>(T asset) where T : ScriptableObject
        {
            var copy = Object.Instantiate(asset);
            copy.hideFlags = HideFlags.HideAndDontSave;
            return copy;
        }

        internal Texture Render(Rect rect, float time, float yaw, float pitch, float close = 1)
        {
            if (sparks != null)
            {
                int hit = -1;
                for (int i = 0; i < Line.touch.Length; i++)
                    if (time >= Line.touch[i] + Line.delay * profile.foreshadowStart && time < Line.Explosion(i) - profile.foreshadowQuiet) hit = i;
                if (hit >= 0)
                {
                    var contact = Line.source.contacts[hit];
                    float size = Mathf.Clamp(profile.foreshadowSize, .1f, 1);
                    contact.point = Line.fist[hit];
                    sparkRoot.position = contact.point * (1 - size);
                    sparkRoot.localScale = Vector3.one * size;
                    contact.time = Line.touch[hit] + Line.delay * profile.foreshadowStart - BlackFlashV9TimingResidue.Start;
                    // 몸속으로 파고들지 않도록 주먹과 팔 쪽에 흐르게 한다.
                    contact.direction = -contact.direction;
                    sparkMotion.contacts[0] = contact;
                }
                sparks.Sample(sparkMotion, time, spark, hit >= 0);
            }
            return view.Render(rect, time, yaw, pitch, 2, close);
        }

        // 프리뷰 카메라와 같은 위치식으로 세계 지점을 화면 비율 좌표(왼쪽 위 원점)로 바꾼다.
        internal Vector2 ScreenPoint(Vector3 point, float aspect, float yaw, float pitch, float close)
        {
            var contacts = Line.motion.contacts;
            Vector3 focus = contacts[0].point + Vector3.right * (contacts.Length == 2 ? .48f : .22f);
            var rotation = Quaternion.Euler(pitch, yaw, 0);
            Vector3 local = Quaternion.Inverse(rotation) * (point - focus) + Vector3.forward * CameraDistance;
            float tan = Mathf.Tan(Fov * close * .5f * Mathf.Deg2Rad);
            return new Vector2(.5f + local.x / (local.z * tan * aspect) * .5f, .5f - local.y / (local.z * tan) * .5f);
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            sparks?.Dispose();
            view?.Dispose();
            foreach (var copy in new Object[] { look, tail, spark }) if (copy != null) Object.DestroyImmediate(copy);
        }
    }
}
