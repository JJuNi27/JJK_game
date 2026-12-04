using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    public sealed class BlackFlashV9TimingProfile : ScriptableObject
    {
        internal const string Path = V9TimingMotion.Folder + "흑섬 V9 타이밍 QA.asset";
        [SerializeField] internal bool residue = true, hold = true, slow, camera;
        [SerializeField, Range(.7f, 1.3f)] internal float residueEnd = 1.02f;
        [SerializeField, Range(.055f, .16f)] internal float pulseGap = .084f;
        [SerializeField, Range(.5f, 1.7f)] internal float pulseScale = 1f;
        [SerializeField, Range(.6f, 2.2f)] internal float fade = 1.12f;
        [SerializeField, Range(0, .11f)] internal float hitStop = .065f;
        [SerializeField, Range(.3f, 1)] internal float slowSpeed = .52f;
        [SerializeField, Range(0, .16f)] internal float slowRecovery = .1f;
        [SerializeField, Range(0, .095f)] internal float cameraImpact = .055f;

        internal static BlackFlashV9TimingProfile Load() =>
            AssetDatabase.LoadAssetAtPath<BlackFlashV9TimingProfile>(Path);
    }

    [CustomEditor(typeof(BlackFlashV9TimingProfile)), CanEditMultipleObjects]
    sealed class BlackFlashV9TimingInspector : Editor
    {
        void Draw(string field, string title, string tip = null) =>
            EditorGUILayout.PropertyField(serializedObject.FindProperty(field), new GUIContent(title, tip));

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            Draw("residue", "후속 잔류 방전");
            Draw("residueEnd", "잔류 전체 수명 (초)", "최초 적중부터의 시간");
            Draw("pulseGap", "초기 재점화 간격 (초)", "후반에는 간격이 점차 길어집니다.");
            Draw("pulseScale", "잔류 최대 크기 배율");
            Draw("fade", "잔류 감쇠 곡률");
            EditorGUILayout.Space();
            Draw("hold", "두 참가자의 접촉 자세 유지");
            Draw("hitStop", "자세 유지 (초)", "독립 프리뷰의 자세 재생에만 적용됩니다.");
            Draw("slow", "느린 복귀 시험");
            Draw("slowSpeed", "복귀 첫 배속");
            Draw("slowRecovery", "정상 배속까지 (초)");
            Draw("camera", "방향성 카메라 충격 시험");
            Draw("cameraImpact", "카메라 충격 강도");
            serializedObject.ApplyModifiedProperties();
        }
    }

    internal readonly struct V9TimingOptions
    {
        internal readonly bool Residue, Hold, Slow, Camera;
        internal V9TimingOptions(bool residue, bool hold, bool slow, bool camera = false)
        { Residue = residue; Hold = hold; Slow = slow; Camera = camera; }
    }

    internal static class V9TimingClock
    {
        internal static int Latest(V9TimingMotion motion, float time)
        {
            for (int i = motion.contacts.Length - 1; i >= 0; i--)
                if (time >= motion.contacts[i].time) return i;
            return -1;
        }

        internal static float Pose(V9TimingMotion motion, float time, V9TimingOptions options, BlackFlashV9TimingProfile profile)
        {
            if (!options.Hold && !options.Slow) return time;
            int index = Latest(motion, time);
            if (index < 0) return time;
            float contact = motion.contacts[index].time;
            float interval = index + 1 < motion.contacts.Length ? motion.contacts[index + 1].time - contact : .49f;
            float age = time - contact;
            float hold = options.Hold ? Mathf.Min(Mathf.Clamp(profile.hitStop, 0, .11f), interval * .25f) : 0;
            if (age <= hold) return contact;
            float slow = options.Slow ? Mathf.Min(Mathf.Clamp(profile.slowRecovery, 0, .16f), interval * .32f) : 0;
            float debt = 0;
            if (slow > 0)
            {
                float progress = Mathf.Clamp01((age - hold) / slow);
                // Integral of a linear speed ramp. An easing curve then removes the small delay before the next contact.
                debt = (1 - Mathf.Clamp(profile.slowSpeed, .3f, 1)) * slow * (progress - .5f * progress * progress);
            }
            float after = Mathf.InverseLerp(hold + slow, interval, age);
            float remaining = 1 - Mathf.SmoothStep(0, 1, after);
            return time - (hold + debt) * remaining;
        }

        internal static Vector4 Camera(float age, float gain, Vector2 direction)
        {
            float phase = Mathf.InverseLerp(0, .21f, age);
            float impulse = age < 0 ? 0 : Mathf.Pow(1 - phase, 2.6f) * Mathf.Clamp(gain, 0, .095f);
            Vector2 offset = direction * (impulse * -.14f);
            return new Vector4(offset.x, offset.y, 1 + impulse, offset.x * .3f);
        }
    }
}
