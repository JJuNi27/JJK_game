using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    internal enum V10Candidate { Custom, A, B, C, D, E, F }

    // 적중 시각과 폭발 시각을 나누고, 채집된 실제 자세를 그 사이에서 멈춘다.
    // motion.contacts[i].time은 폭발 시각이다. VFX·데미지 표시·흑섬 소리·피격 반응이 모두 이 값에서 나온다.
    internal sealed class V10Timeline
    {
        internal const float MockMaxHealth = 1000;
        internal readonly V9TimingMotion source, motion;
        internal readonly float[] touch, release;
        internal readonly V9TimingOptions options;
        internal readonly bool foreshadow;
        internal readonly float delay;
        internal readonly Vector3[] fist;

        internal float Explosion(int hit) => motion.contacts[hit].time;
        internal float End => motion.contacts[^1].time + 1.2f;

        internal V10Timeline(V9TimingMotion source, BlackFlashClaudeV10Profile p, V10Candidate candidate)
        {
            this.source = source;
            bool custom = candidate == V10Candidate.Custom;
            delay = candidate switch
            {
                V10Candidate.Custom => Mathf.Clamp01(p.delay),
                V10Candidate.C => .15f,
                V10Candidate.D => .3f,
                V10Candidate.E or V10Candidate.F => .5f,
                _ => 0
            };
            float hold = custom
                ? p.linkRelease ? delay + Mathf.Clamp(p.releaseOffset, 0, .3f) : Mathf.Clamp(p.poseHold, 0, 1.2f)
                : delay;
            foreshadow = delay > 0 && (custom ? p.foreshadow : candidate == V10Candidate.F);
            // B는 사용자가 이미 검수한 Codex Timing QA의 기본 조건(C) 그대로다.
            options = candidate == V10Candidate.B ? BlackFlashV9TimingBatch.Hold
                : new V9TimingOptions(custom && p.tail, false, false);
            touch = new float[source.contacts.Length];
            fist = new Vector3[touch.Length];
            shift = new Vector3[touch.Length];
            still = new float[touch.Length];
            for (int i = 0; i < touch.Length; i++) Contact(i, p);
            release = new float[touch.Length];
            motion = delay <= 0 && hold <= 0 ? source : Retime(source, hold, p.alignContact && hold > 0);
            for (int i = 0; i < touch.Length; i++)
            {
                touch[i] = source.contacts[i].time + i * hold;
                release[i] = touch[i] + (candidate == V10Candidate.B ? BlackFlashV9TimingProfile.Load().hitStop : hold);
            }
        }

        const float Reach = .1f, Follow = .05f;
        readonly Vector3[] shift;
        readonly float[] still;

        // 맞기 직전의 피격자 시각과, 뻗은 주먹 끝이 피격자 앞면에 닿도록 공격자를 옮길 거리를 구한다.
        void Contact(int hit, BlackFlashClaudeV10Profile p)
        {
            var contact = source.contacts[hit];
            int at = Mathf.Max(1, Array.FindLastIndex(source.poses, pose => pose.time <= contact.time));
            while (at > 1 && contact.time - source.poses[at].time < .06f
                && Vector3.Distance(source.poses[at].dummy[1].position, source.poses[at - 1].dummy[1].position) > .005f) at--;
            still[hit] = source.poses[at].time;
            var direction = contact.direction.normalized;
            var tips = Sample(source, contact.time).player.Where((_, i) => source.playerParts[i].Contains("Arm"))
                .Select(arm => arm.position - arm.rotation * Vector3.up * (arm.scale.y * .5f));
            fist[hit] = tips.OrderByDescending(tip => Vector3.Dot(tip, direction)).First();
            if (!p.alignContact) return;
            var torso = source.poses[at].dummy[0];
            float front = Vector3.Dot(torso.position, direction) - torso.scale.z * .5f + p.contactPress;
            shift[hit] = direction * (front - Vector3.Dot(fist[hit], direction));
            fist[hit] += shift[hit];
        }

        // 접촉 전 100ms에 걸쳐 맞추고, 해제 뒤 50ms에 걸쳐 채집된 실제 동작으로 되돌린다.
        void Align(V9TimingMotion take, V9TimingPose pose, float sourceTime, float time, float hold)
        {
            for (int i = 0; i < shift.Length; i++)
            {
                float at = take.contacts[i].time + i * hold, off = at + hold;
                if (time < at - Reach || time > off + Follow) continue;
                float weight = time < at ? 1 - (at - time) / Reach : time <= off ? 1 : 1 - (time - off) / Follow;
                for (int k = 0; k < pose.player.Length; k++) pose.player[k].position += shift[i] * weight;
                if (sourceTime <= still[i]) continue;
                var calm = Sample(take, still[i]).dummy;
                pose.dummy = Blend(calm, pose.dummy, time <= off ? 0 : (time - off) / Follow);
            }
        }

        V9TimingMotion Retime(V9TimingMotion take, float hold, bool align)
        {
            var knots = new SortedSet<float>();
            foreach (var pose in take.poses) knots.Add(Out(pose.time));
            for (int i = 0; i < take.contacts.Length; i++)
            {
                knots.Add(take.contacts[i].time + i * hold);
                knots.Add(take.contacts[i].time + (i + 1) * hold);
                if (!align) continue;
                for (float t = take.contacts[i].time + i * hold - Reach; t < take.contacts[i].time + i * hold; t += 1 / 120f) knots.Add(t);
                for (float t = 0; t <= Follow + .01f; t += 1 / 120f) knots.Add(take.contacts[i].time + (i + 1) * hold + t);
            }
            var contacts = (V9TimingContact[])take.contacts.Clone();
            for (int i = 0; i < contacts.Length; i++) contacts[i].time += i * hold + delay;
            return new V9TimingMotion
            {
                playerParts = take.playerParts, dummyParts = take.dummyParts, origin = take.origin, contacts = contacts,
                poses = knots.Select(time =>
                {
                    var pose = Sample(take, In(time));
                    pose.time = time;
                    if (align) Align(take, pose, In(time), time, hold);
                    return pose;
                }).ToArray()
            };

            float Out(float time) => time + hold * take.contacts.Count(c => time > c.time);
            float In(float time)
            {
                for (int i = 0; i < take.contacts.Length; i++)
                {
                    float at = take.contacts[i].time + i * hold;
                    if (time <= at) return time - i * hold;
                    if (time <= at + hold) return take.contacts[i].time;
                }
                return time - take.contacts.Length * hold;
            }
        }

        static V9TimingPose Sample(V9TimingMotion take, float time)
        {
            int hi = Array.FindIndex(take.poses, p => p.time >= time);
            if (hi < 0) hi = take.poses.Length - 1;
            int lo = Mathf.Max(0, hi - 1);
            float mix = Mathf.InverseLerp(take.poses[lo].time, take.poses[hi].time, time);
            return new V9TimingPose { player = Blend(take.poses[lo].player, take.poses[hi].player, mix), dummy = Blend(take.poses[lo].dummy, take.poses[hi].dummy, mix) };
        }

        static V9TimingTransform[] Blend(V9TimingTransform[] a, V9TimingTransform[] b, float mix) => a.Select((x, i) => new V9TimingTransform
        {
            position = Vector3.Lerp(x.position, b[i].position, mix),
            rotation = Quaternion.Slerp(x.rotation, b[i].rotation, mix),
            scale = Vector3.Lerp(x.scale, b[i].scale, mix)
        }).ToArray();

        // 모의 표시. 실제 Health와 데미지 숫자 시스템은 호출하지 않는다.
        internal float MockHealth(float time)
        {
            float health = MockMaxHealth;
            for (int i = 0; i < touch.Length; i++) if (time >= Explosion(i)) health -= motion.contacts[i].loss;
            return health;
        }

        internal IEnumerable<(float time, string name, string owner)> Events(BlackFlashClaudeV10Profile p)
        {
            for (int i = 0; i < touch.Length; i++)
            {
                string key = $"#{i + 1}";
                yield return (touch[i], "적중·접촉 자세 정지 시작", key);
                if (p.hitSound) yield return (touch[i], "평타 적중음 시작", key);
                if (foreshadow) yield return (touch[i] + delay * p.foreshadowStart, "미세 주력 시작", key);
                if (foreshadow) yield return (Explosion(i) - p.foreshadowQuiet, "미세 주력 종료", key);
                yield return (Explosion(i), "폭발 이벤트", key);
                yield return (Explosion(i), "모의 데미지·체력 감소 표시", key);
                if (p.flashSound) yield return (Explosion(i), "흑섬 사운드 시작", key);
                yield return (Explosion(i), "V9 VFX 타임라인 0ms", key);
                yield return (release[i], "자세 해제·피격 반응 시작", key);
            }
        }
    }

    // 타임라인의 같은 시각으로 전체 소리를 하나로 섞는다. 영상과 검수 창이 같은 파형을 쓴다.
    internal static class V10Sound
    {
        internal const int Rate = 48000;

        internal static float[] Mix(V10Timeline line, BlackFlashClaudeV10Profile p, float from, float to)
        {
            var mix = new float[Mathf.CeilToInt((to - from) * Rate)];
            var hit = p.hitSound ? Hit(line.source.contacts[0].pitch) : null;
            var flash = p.flashSound ? FromClip(p.flashClip) ?? TemporaryFlash() : null;
            for (int i = 0; i < line.touch.Length; i++)
            {
                Add(hit, line.touch[i], p.hitVolume);
                Add(flash, line.Explosion(i), p.flashVolume);
            }
            for (int i = 0; i < mix.Length; i++) mix[i] = Mathf.Clamp(mix[i], -1, 1);
            return mix;

            void Add(float[] clip, float at, float gain)
            {
                if (clip == null) return;
                int start = Mathf.RoundToInt((at - from) * Rate);
                for (int i = Mathf.Max(0, -start); i < clip.Length && start + i < mix.Length; i++) mix[start + i] += clip[i] * gain;
            }
        }

        // ShibuyaHitFeedback의 임시 적중음과 같은 식. 재생 피치는 채집된 타격의 값을 쓴다.
        internal static float[] HitSource()
        {
            const int rate = 22050;
            var data = new float[2646];
            var random = new System.Random(17);
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)rate;
                data[i] = (Mathf.Sin(t * 160f * Mathf.PI) * .5f + (float)(random.NextDouble() * 2 - 1) * .3f) * Mathf.Exp(-t * 42f);
            }
            return data;
        }

        static float[] Hit(float pitch)
        {
            var data = HitSource();
            float step = 22050f / Rate * Mathf.Max(.5f, pitch);
            return Enumerable.Range(0, Mathf.FloorToInt((data.Length - 1) / step)).Select(i =>
            {
                float at = i * step;
                int n = (int)at;
                return Mathf.Lerp(data[n], data[n + 1], at - n);
            }).ToArray();
        }

        // 임시 합성 폭발음: 낮은 타격, 짧은 파열 잡음, 성긴 전류 잡음. 최종 흑섬 소리가 아니다.
        internal static float[] TemporaryFlash()
        {
            var data = new float[(int)(Rate * 1.05f)];
            var random = new System.Random(29);
            float phase = 0, low = 0, slow = 0, spark = 0;
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)Rate;
                float noise = (float)(random.NextDouble() * 2 - 1);
                phase += 2 * Mathf.PI * (36 + 92 * Mathf.Exp(-t * 17)) / Rate;
                low += (noise - low) * .11f;
                slow += (noise - slow) * .02f;
                if (t > .05f && t < .75f && random.NextDouble() < .0011 * (1 - t / .75f)) spark = 1;
                spark *= .9965f;
                float body = Mathf.Sin(phase) * Mathf.Exp(-t * 4.6f) * .95f;
                float crack = (noise - low) * Mathf.Exp(-t * 46) * .9f;
                float roar = (low * 1.1f + slow * 2.4f) * Mathf.Exp(-t * 6.5f) * .8f;
                data[i] = (float)Math.Tanh((body + crack + roar + (noise - low) * spark * .16f * Mathf.Exp(-t * 3.2f)) * 1.35f) * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.85f, 1.05f, t)));
            }
            return data;
        }

        static float[] FromClip(AudioClip clip)
        {
            if (clip == null) return null;
            if (clip.loadState != AudioDataLoadState.Loaded) clip.LoadAudioData();
            var raw = new float[clip.samples * clip.channels];
            if (!clip.GetData(raw, 0))
            {
                Debug.LogWarning($"{clip.name}의 파형을 읽을 수 없어 임시 합성음을 씁니다. 가져오기 설정의 Load Type을 확인하세요.");
                return null;
            }
            float step = clip.frequency / (float)Rate;
            return Enumerable.Range(0, (int)(clip.samples / step)).Select(i =>
            {
                int at = Mathf.Min(clip.samples - 1, (int)(i * step)) * clip.channels;
                float sum = 0;
                for (int c = 0; c < clip.channels; c++) sum += raw[at + c];
                return sum / clip.channels;
            }).ToArray();
        }

        internal static byte[] Wav(float[] mono)
        {
            using var stream = new System.IO.MemoryStream();
            using var w = new System.IO.BinaryWriter(stream);
            w.Write("RIFF".ToCharArray()); w.Write(36 + mono.Length * 2); w.Write("WAVEfmt ".ToCharArray());
            w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(Rate); w.Write(Rate * 2); w.Write((short)2); w.Write((short)16);
            w.Write("data".ToCharArray()); w.Write(mono.Length * 2);
            foreach (float s in mono) w.Write((short)Mathf.RoundToInt(s * 32767));
            w.Flush();
            return stream.ToArray();
        }
    }
}
