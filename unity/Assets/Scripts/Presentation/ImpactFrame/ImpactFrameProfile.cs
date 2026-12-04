using UnityEngine;

namespace JJKGame.Presentation
{
    // 임팩트 프레임 표현 방식. 백색은 기존 노출 플래시, 실루엣은 검은 형태, 만화풍은 내부 명암·윤곽을 살린 흑백 컷이다.
    public enum ImpactFrameStyle
    {
        [InspectorName("백색 플래시")] White,
        [InspectorName("검은 실루엣")] Silhouette,
        [InspectorName("만화풍 흑백")] Manga,
        [InspectorName("선·명암 흑백 (점무늬 없음)")] Anime,
        [InspectorName("선 중심 흑백 (공격자 백·피격자 흑)")] Line
    }

    // 캐릭터·술식 공용 임팩트 프레임 프리셋. 타격 판정·피해와 무관한 표시 설정만 담는다.
    // 시간은 모두 실제 시간(초)이며 VFX 감속·전역 시간 배율의 영향을 받지 않는다.
    [CreateAssetMenu(menuName = "JJK Game/Presentation/임팩트 프레임 프리셋", fileName = "임팩트 프레임 프리셋")]
    public sealed class ImpactFrameProfile : ScriptableObject
    {
        public bool enabled = true;
        public ImpactFrameStyle style = ImpactFrameStyle.Manga;
        [Range(.01f, .2f)] public float duration = .05f;
        [Range(0, 1)] public float strength = 1;
        [Range(.6f, 1)] public float paper = .95f;

        [Range(.5f, 4)] public float contrast = 1.8f;
        [Range(2, 4)] public int toneLevels = 3;
        [Range(.1f, .9f)] public float shadowThreshold = .5f;
        [Range(0, 1)] public float detailKeep = .55f;
        [Range(-180, 180)] public float lightYaw = -45;
        [Range(-30, 80)] public float lightHeight = 35;
        [Range(0, 1)] public float rimLight = .55f;

        [Range(0, 1)] public float outlineStrength = 1;
        [Range(.5f, 6)] public float outlineWidth = 2.2f;
        [Range(0, 1)] public float innerLines = .7f;

        [Range(0, 1)] public float simplify = .7f;
        [Range(0, 1)] public float focusLines = .25f;
        [Range(0, 2)] public float contactStrength = 1;
        [Range(.1f, 1.5f)] public float contactSize = .42f;
        [Range(0, 1)] public float accent;
        public Color accentColor = new Color(.62f, .02f, .05f);

        // 선·명암 흑백 전용. 공격자는 어둡게, 피격자는 밝게 그림자 경계를 민다.
        [Range(0, .3f)] public float roleContrast;
        // 공격자만 다른 방향에서 비춘다. 90을 넘기면 역광이라 카메라를 향한 면이 자세와 무관하게 어둡게 남는다.
        [Range(-180, 180)] public float attackerLightYaw = -45;
        // 공격자의 광원 쪽 외곽 안쪽에 넣는 흰 띠 폭(540p 기준 px). 법선·자세와 무관하게 형태를 드러낸다.
        [Range(0, 12)] public float attackerRimWidth;

        // 선 중심 흑백 전용. 광원 값이 이 경계보다 낮은 면만 검게 칠한다. 낮으면 흰 선화, 높으면 검은 덩어리.
        [Range(0, 1)] public float attackerShadow = .3f;
        [Range(0, 1)] public float victimShadow = .8f;
        // 공격자 외곽에서 광원 반대쪽 안으로 넣는 검은 그림자 띠 폭(m). 면 방향이 바뀌어도 모양이 유지된다.
        [Range(0, .3f)] public float attackerShadeWidth = .07f;
        // 공격자 윤곽 굵기 배율(윤곽 굵기 기준).
        [Range(1, 3)] public float attackerOutline = 1.6f;

        // 컷이 끝난 직후 원래 화면 위에 남기는 접촉광 방향의 캐릭터 윤곽. 0초면 끔. 실제 시간 기준.
        [Range(0, .3f)] public float linkDuration;
        [Range(0, 1)] public float linkStrength = .8f;
        [Range(.5f, 6)] public float linkWidth = 2;
        public Color linkColor = new Color(1, .62f, .66f);
        // 접촉점에서 윤곽이 비치는 거리(화면 높이 비율).
        [Range(.05f, 1)] public float linkReach = .32f;

        [Range(0, 2)] public float repeatWindow = .7f;
        [Range(0, 1)] public float repeatStrength = .8f;
        [Range(.2f, 1)] public float repeatDuration = .67f;

        public Shader shader;

        // 직전 임팩트 프레임과의 간격(초)에 따라 이번 지속시간과 세기를 정한다. 연속 발동은 짧고 약하게.
        public (float duration, float weight) Shape(float sincePrevious)
        {
            if (!enabled || strength <= 0) return (0, 0);
            bool repeated = sincePrevious >= 0 && sincePrevious < repeatWindow;
            return repeated ? (duration * repeatDuration, strength * repeatStrength) : (duration, strength);
        }

        // 컷 직후 연결 윤곽의 세기. 컷이 끝난 순간부터 linkDuration 동안 줄어든다.
        public float Link(float sinceHit, float sincePrevious = -1)
        {
            var (length, weight) = Shape(sincePrevious);
            float after = sinceHit - length;
            if (weight <= 0 || sinceHit < 0 || after < 0 || after >= linkDuration) return 0;
            float k = after / linkDuration;
            return linkStrength * weight * (1 - k * k);
        }

        // 결정적 재생(검수·탐색)용. 적중 후 경과 실제 시간에서의 세기.
        public float Weight(float sinceHit, float sincePrevious = -1)
        {
            var (length, weight) = Shape(sincePrevious);
            return sinceHit >= 0 && sinceHit < length ? weight : 0;
        }
    }

    // 실시간 재생용 시계. 실제 시간(Time.unscaledTimeAsDouble 등)을 받는다.
    // 지속시간이 프레임 간격보다 짧아도 발동 뒤 첫 프레임은 반드시 보여 준다.
    public sealed class ImpactFrameClock
    {
        double start = double.NegativeInfinity;
        float length, weight;
        int shown;

        public void Trigger(ImpactFrameProfile profile, double now)
        {
            float since = double.IsNegativeInfinity(start) ? -1 : (float)(now - start);
            (length, weight) = profile != null ? profile.Shape(since) : (0, 0);
            start = now;
            shown = 0;
        }

        public float Sample(double now)
        {
            if (weight <= 0 || now < start) return 0;
            if (now - start < length || shown == 0)
            {
                shown++;
                return weight;
            }
            return 0;
        }

        public void Clear()
        {
            start = double.NegativeInfinity;
            weight = 0;
        }
    }
}
