using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    internal readonly struct V12Time
    {
        internal readonly float Length, Floor, Attack, Recover, Follow;
        internal V12Time(float length, float floor, float attack, float recover, float follow)
        {
            Length = Mathf.Clamp(length, 0, .35f);
            Floor = Mathf.Clamp(floor, .05f, 1);
            Attack = Mathf.Clamp(attack, 0, .05f);
            Recover = Mathf.Clamp(recover, .1f, .9f);
            Follow = Mathf.Clamp01(follow);
        }
    }

    // 세 개의 시계. 실제 시간(소리·모의 피해), 자세 시간(캐릭터), VFX 시간(파열·풍압·화면).
    // 적중 순간부터 자세 속도만 잠시 낮춘다. 모든 시계는 실제 시간과 같은 순간에 적중을 맞는다.
    // 프리뷰는 VFX 시간으로 그리므로, 자세 기록을 VFX 시간 축에 다시 배치해 둔다.
    internal sealed class V12Clock
    {
        internal const float MockMaxHealth = 1000;
        const float Step = .0005f, Knot = 1 / 240f;
        internal readonly V9TimingMotion source, motion;
        internal readonly float[] wall;
        internal readonly V12Time time;
        readonly float[] pose, effect;

        internal float End => wall[^1] + 1.2f;
        internal float Contact(int hit) => wall[hit];

        internal V12Clock(V9TimingMotion source, V12Time time)
        {
            this.source = source;
            this.time = time;
            var poseList = new List<float>();
            var effectList = new List<float>();
            var hits = new List<float>();
            float s = 0, v = 0, last = -1, limit = source.Duration + .02f;
            for (int k = 0; s <= limit || k * Step < 3; k++)
            {
                float t = k * Step;
                poseList.Add(s);
                effectList.Add(v);
                // 자세 기록의 적중 시각을 지나는 순간을 실제 시간에서 찾는다.
                if (hits.Count < source.contacts.Length && s >= source.contacts[hits.Count].time)
                {
                    float speedBefore = hits.Count == 0 || last < 0 ? 1 : Mathf.Max(.05f, Speed(t - last));
                    last = t - (s - source.contacts[hits.Count].time) / speedBefore;
                    hits.Add(last);
                }
                float speed = last < 0 ? 1 : Speed(t - last);
                s += speed * Step;
                v += (1 - time.Follow * (1 - speed)) * Step;
            }
            pose = poseList.ToArray();
            effect = effectList.ToArray();
            wall = hits.ToArray();
            var contacts = (V9TimingContact[])source.contacts.Clone();
            for (int i = 0; i < contacts.Length; i++) contacts[i].time = Effect(wall[i]);
            var poses = new List<V9TimingPose>();
            for (float at = 0; at <= Effect(End); at += Knot)
            {
                var sample = Sample(source, Pose(Wall(at)));
                sample.time = at;
                poses.Add(sample);
            }
            motion = new V9TimingMotion { playerParts = source.playerParts, dummyParts = source.dummyParts, origin = source.origin, contacts = contacts, poses = poses.ToArray() };
        }

        // 적중 뒤 경과 시간에 따른 자세 속도. 빠르게 내려가고, 바닥에서 머문 뒤 부드럽게 돌아온다. 0이 되지 않는다.
        internal float Speed(float since)
        {
            float length = time.Length;
            if (length <= 0 || since < 0 || since >= length) return 1;
            float attack = Mathf.Min(time.Attack, length * .3f), settle = length * (1 - time.Recover);
            if (since < attack) return Mathf.Lerp(1, time.Floor, Mathf.SmoothStep(0, 1, since / Mathf.Max(1e-4f, attack)));
            if (since < settle) return time.Floor;
            return Mathf.Lerp(time.Floor, 1, Mathf.SmoothStep(0, 1, (since - settle) / Mathf.Max(1e-4f, length - settle)));
        }

        internal float PoseSpeed(float t)
        {
            int hit = Latest(t);
            return hit < 0 ? 1 : Speed(t - wall[hit]);
        }

        int Latest(float t)
        {
            for (int i = wall.Length - 1; i >= 0; i--) if (t >= wall[i]) return i;
            return -1;
        }

        internal float Pose(float t) => Lookup(pose, t);
        internal float Effect(float t) => Lookup(effect, t);

        static float Lookup(float[] table, float t)
        {
            float at = Mathf.Max(0, t) / Step;
            int k = (int)at;
            if (k >= table.Length - 1) return table[^1] + (t - (table.Length - 1) * Step);
            return Mathf.Lerp(table[k], table[k + 1], at - k);
        }

        // VFX 시간 → 실제 시간 (단조 증가표의 역함수).
        internal float Wall(float effectTime)
        {
            if (effectTime >= effect[^1]) return (effect.Length - 1) * Step + (effectTime - effect[^1]);
            int lo = 0, hi = effect.Length - 1;
            while (hi - lo > 1)
            {
                int mid = (lo + hi) / 2;
                if (effect[mid] <= effectTime) lo = mid; else hi = mid;
            }
            return (lo + Mathf.InverseLerp(effect[lo], effect[hi], effectTime)) * Step;
        }

        internal static V9TimingPose Sample(V9TimingMotion take, float time)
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

        // 모의 표시. 실제 Health와 데미지 숫자 시스템은 호출하지 않는다. 흑섬 VFX·소리와 같은 실제 시각에 줄어든다.
        internal float MockHealth(float t)
        {
            float health = MockMaxHealth;
            for (int i = 0; i < wall.Length; i++) if (t >= wall[i]) health -= source.contacts[i].loss;
            return health;
        }

        internal float[] Mix(BlackFlashClaudeV10Profile p, float from, float to)
        {
            var mix = new float[Mathf.CeilToInt((to - from) * V10Sound.Rate)];
            var flash = p.flashSound ? V10Sound.TemporaryFlash() : null;
            for (int i = 0; i < wall.Length; i++)
            {
                if (p.hitSound) Add(Hit(source.contacts[i].pitch), wall[i], p.hitVolume);
                Add(flash, wall[i], p.flashVolume);
            }
            for (int i = 0; i < mix.Length; i++) mix[i] = Mathf.Clamp(mix[i], -1, 1);
            return mix;

            void Add(float[] clip, float at, float gain)
            {
                if (clip == null) return;
                int start = Mathf.RoundToInt((at - from) * V10Sound.Rate);
                for (int i = Mathf.Max(0, -start); i < clip.Length && start + i < mix.Length; i++) mix[start + i] += clip[i] * gain;
            }
        }

        // V10과 같은 임시 적중음. 재생 피치는 채집된 타격의 값을 쓴다.
        static float[] Hit(float pitch)
        {
            var data = V10Sound.HitSource();
            float step = 22050f / V10Sound.Rate * Mathf.Max(.5f, pitch);
            return Enumerable.Range(0, Mathf.FloorToInt((data.Length - 1) / step)).Select(i =>
            {
                float at = i * step;
                int n = (int)at;
                return Mathf.Lerp(data[n], data[n + 1], at - n);
            }).ToArray();
        }

        internal IEnumerable<(float time, string name)> Events()
        {
            for (int i = 0; i < wall.Length; i++)
            {
                string key = $"#{i + 1} ";
                yield return (wall[i], key + "적중 = 흑섬 VFX 0ms = 모의 피해 표시 = 적중음·흑섬음");
                if (time.Length > 0)
                {
                    yield return (wall[i], key + $"자세 감속 시작 (최저 {time.Floor:0.00}배)");
                    yield return (wall[i] + time.Length, key + "자세 정상 속도 복귀");
                }
            }
        }
    }
}
