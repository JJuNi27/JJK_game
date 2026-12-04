using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using JJKGame.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace JJKGame.Shibuya.EditorTools
{
    [Serializable]
    internal sealed class V9TimingMotion
    {
        internal const string Folder = "Assets/Shibuya/Editor/BlackFlashV9Timing/";
        public string[] playerParts, dummyParts;
        public V9TimingPose[] poses;
        public V9TimingContact[] contacts;
        public Vector3 origin;
        public float Duration => poses[poses.Length - 1].time;
    }

    [Serializable]
    internal struct V9TimingTransform
    {
        public Vector3 position, scale;
        public Quaternion rotation;
    }

    [Serializable]
    internal sealed class V9TimingPose
    {
        public float time;
        public V9TimingTransform[] player, dummy;
    }

    [Serializable]
    internal struct V9TimingContact
    {
        public float time, loss, pitch, volume;
        public Vector3 point, direction;
        public int sequence, hit;
    }

    // Samples the real block visual and damage receipt from the existing Play Mode fixture.
    public sealed class ShibuyaPass4HV9TimingMotionTests : ShibuyaPass4CFixture
    {
        const string CaptureRoot = "Logs/ShibuyaPass4HV9TimingQA/motion";

        [UnityTest]
        public IEnumerator Solo() => RecordMotion(false);

        [UnityTest]
        public IEnumerator Chain() => RecordMotion(true);

        IEnumerator RecordMotion(bool chain)
        {
            int fps = Application.targetFrameRate;
            Application.targetFrameRate = 120;
            var grade = Clone(combat.attackGrades);
            combat.attackGrades = grade;
            grade.blackFlashCapable = true;
            player.SetCombatRandom(new ShibuyaGradeTestRandom(0, 0, 0, 0));
            Place(player, new Vector3(-1.15f, .03f, 0));
            Place(dummy, new Vector3(.25f, .03f, 0));
            player.transform.rotation = Quaternion.Euler(0, 90, 0);
            dummy.transform.rotation = Quaternion.Euler(0, -90, 0);
            yield return Wait(.1f);

            var origin = Vector3.up * 1.14f;
            var attacker = Parts(player);
            var defender = Parts(dummy);
            var poses = new List<V9TimingPose>();
            var contacts = new List<V9TimingContact>();
            var keys = new HashSet<ShibuyaDamageResultKey>();
            double started = Time.unscaledTimeAsDouble;
            void Hit(ShibuyaCombatDamageResult result)
            {
                if (result.Attacker != player || result.Victim != dummy || result.Resolution != DamageResolution.Applied
                    || result.Grade != ShibuyaAttackGrade.BlackFlash || !keys.Add(result.Key)) return;
                contacts.Add(new V9TimingContact
                {
                    time = (float)(Time.unscaledTimeAsDouble - started),
                    point = result.WorldPoint - origin,
                    direction = player.transform.forward,
                    loss = result.HealthLoss,
                    pitch = player.CurrentStrike.soundPitch,
                    volume = Mathf.Clamp01(player.Profile.hitSoundVolume * player.CurrentStrike.presentationIntensity),
                    sequence = result.Key.Sequence,
                    hit = result.Key.HitEvent
                });
            }
            V9TimingPose Sample(float time) => new V9TimingPose
            {
                time = time,
                player = attacker.Select(part => Snapshot(part, origin)).ToArray(),
                dummy = defender.Select(part => Snapshot(part, origin)).ToArray()
            };
            ShibuyaCombatDamageResults.Resolved += Hit;
            try
            {
                int baseAccepted = player.AcceptedAttackCount;
                poses.Add(Sample(0));
                bool began = false;
                while (Time.unscaledTimeAsDouble - started < 2.1)
                {
                    yield return null;
                    // The transforms are from the preceding LateUpdate. Label them with that frame's time.
                    float sample = Mathf.Max(0, (float)(Time.unscaledTimeAsDouble - started - Time.unscaledDeltaTime));
                    if (sample > poses[poses.Count - 1].time) poses.Add(Sample(sample));
                    float elapsed = (float)(Time.unscaledTimeAsDouble - started);
                    if (!began && elapsed >= .18f) { began = player.TryAttack(); Assert.That(began, Is.True); }
                    if (chain && contacts.Count == 1 && player.AcceptedAttackCount == baseAccepted + 1
                        && !player.HasBufferedAttack && (player.State != ShibuyaFighterState.Attacking || player.AttackProgress >= .88f))
                        player.TryAttack();
                }
                Assert.That(attacker.Length, Is.GreaterThan(5));
                Assert.That(defender.Length, Is.GreaterThan(5));
                Assert.That(poses.Count, Is.GreaterThan(40));
                Assert.That(contacts.Count, Is.EqualTo(chain ? 2 : 1),
                    $"started={player.AcceptedAttackCount - baseAccepted}, confirmed={player.ConfirmedHitCount}, buffered={player.HasBufferedAttack}");
                Assert.That(Time.timeScale, Is.EqualTo(1));
                Assert.That(player.IsInHitStop || dummy.IsInHitStop, Is.False);
                var path = ShibuyaPass3CTestRunner.OutputPath(CaptureRoot);
                Directory.CreateDirectory(path);
                var motion = new V9TimingMotion
                {
                    origin = origin,
                    playerParts = attacker.Select(t => UnityEditor.AnimationUtility.CalculateTransformPath(t, player.transform)).ToArray(),
                    dummyParts = defender.Select(t => UnityEditor.AnimationUtility.CalculateTransformPath(t, dummy.transform)).ToArray(),
                    poses = poses.ToArray(), contacts = contacts.ToArray()
                };
                File.WriteAllText(Path.Combine(path, chain ? "chain.json" : "solo.json"), JsonUtility.ToJson(motion));
                if (!chain)
                {
                    var clip = Resources.FindObjectsOfTypeAll<AudioClip>().FirstOrDefault(c => c.name == "Shibuya temporary impact");
                    if (clip != null)
                    {
                        var samples = new float[clip.samples * clip.channels];
                        if (clip.GetData(samples, 0))
                            File.WriteAllText(Path.Combine(path, "impact.json"), JsonUtility.ToJson(new AudioSamples { rate = clip.frequency, samples = samples }));
                    }
                }
            }
            finally
            {
                ShibuyaCombatDamageResults.Resolved -= Hit;
                Application.targetFrameRate = fps;
            }
        }

        [Serializable]
        sealed class AudioSamples
        {
            public int rate;
            public float[] samples;
        }

        static Transform[] Parts(ShibuyaFighter actor) =>
            actor.GetComponent<ShibuyaBlockVisual>().GetComponentsInChildren<MeshRenderer>().Select(r => r.transform).ToArray();

        static V9TimingTransform Snapshot(Transform part, Vector3 origin) => new V9TimingTransform
        {
            position = part.position - origin, rotation = part.rotation, scale = part.lossyScale
        };
    }
}
