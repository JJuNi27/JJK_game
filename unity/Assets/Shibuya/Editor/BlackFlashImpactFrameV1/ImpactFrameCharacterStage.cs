using System;
using System.Collections.Generic;
using System.Linq;
using JJKGame.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    internal enum StrikeKind { Punch, Kick }

    // 공용화 검증 무대: 다른 캐릭터 모델(SkinnedMeshRenderer·여러 재질)이 시부야 블록 피격자를 친다.
    // 공격 애니메이션 자료가 없으므로 본 조준으로 만든 검수용 펀치·킥 자세를 쓴다(실제 애니메이션 아님).
    // 피격자는 V9 Timing 기록의 적중 순간 자세다. 원본 모델·재질·씬은 수정하지 않는다.
    internal sealed class ImpactFrameCharacterStage : IDisposable
    {
        internal const string Gojo = "Assets/LocalModels/Gojo/Gojo_Blindfold_Rigged.fbx";
        internal const float Hit = .3f;
        const int Layer = 26;
        readonly PreviewRenderUtility utility;
        readonly GameObject root, model;
        readonly Transform[] victimParts;
        readonly Vector3[] victimPositions;
        readonly Quaternion[] victimRotations;
        readonly Dictionary<HumanBodyBones, Transform> bones = new();
        readonly Dictionary<Transform, Quaternion> rest = new();
        readonly ImpactFrameRenderer renderer = new();
        readonly List<ImpactFrameActor> actors = new();
        readonly StrikeKind kind;
        readonly Vector3 target, victimPivot;
        RenderTexture stage;

        internal Vector3 Contact => target;
        internal Renderer[] AttackerRenderers { get; }
        internal Renderer[] VictimRenderers { get; }
        internal ImpactFrameRenderer Renderer => renderer;
        internal Camera Camera => utility.camera;
        internal float LastWeight { get; private set; }

        internal ImpactFrameCharacterStage(StrikeKind kind, string modelPath = Gojo)
        {
            this.kind = kind;
            var motion = BlackFlashV9TimingStage.Load(false);
            utility = new PreviewRenderUtility();
            try
            {
                var camera = utility.camera;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(.17f, .22f, .28f);
                camera.nearClipPlane = .05f;
                camera.farClipPlane = 100;
                utility.lights[0].intensity = 1.15f;
                utility.lights[0].transform.rotation = Quaternion.Euler(42, -35, 0);
                utility.lights[1].intensity = .45f;
                utility.ambientColor = new Color(.32f, .34f, .38f);
                root = new GameObject("임팩트 프레임 캐릭터 무대") { hideFlags = HideFlags.HideAndDontSave };
                utility.AddSingleGO(root);

                // 거리: V9 무대와 같은 시부야 블록아웃.
                var street = new List<Renderer>();
                var scene = EditorSceneManager.OpenPreviewScene(ShibuyaSceneBuilder.ScenePath);
                try
                {
                    foreach (var r in scene.GetRootGameObjects().Single(g => g.name == "ShibuyaBlockout").GetComponentsInChildren<MeshRenderer>())
                        if (r.enabled && r.TryGetComponent<MeshFilter>(out var f) && f.sharedMesh != null)
                            street.Add(Copy(r, r.transform.position - motion.origin, r.transform.rotation, r.transform.lossyScale));
                }
                finally { EditorSceneManager.ClosePreviewScene(scene); }

                // 피격자: 기록된 적중 순간 블록 자세.
                var contact = motion.contacts[0];
                var pose = V12Clock.Sample(motion, contact.time);
                var dummy = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Shibuya/Prefabs/ShibuyaDummy.prefab");
                victimParts = new Transform[motion.dummyParts.Length];
                var victim = new List<Renderer>();
                for (int i = 0; i < victimParts.Length; i++)
                {
                    var source = dummy.transform.Find(motion.dummyParts[i]).GetComponent<MeshRenderer>();
                    var made = Copy(source, pose.dummy[i].position, pose.dummy[i].rotation, pose.dummy[i].scale);
                    victimParts[i] = made.transform;
                    victim.Add(made);
                }
                victimPositions = victimParts.Select(t => t.position).ToArray();
                victimRotations = victimParts.Select(t => t.rotation).ToArray();
                victimPivot = victimParts[0].position;
                VictimRenderers = victim.ToArray();

                // 공격자: 다른 캐릭터 모델. 발 높이·키를 기록된 블록 공격자에 맞춘다.
                float ground = pose.player.Min(p => p.position.y - p.scale.y * .5f);
                float top = pose.player.Max(p => p.position.y + p.scale.y * .5f);
                model = utility.InstantiatePrefabInScene(AssetDatabase.LoadAssetAtPath<GameObject>(modelPath));
                model.hideFlags = HideFlags.HideAndDontSave;
                model.transform.SetParent(root.transform, false);
                foreach (var t in model.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Layer;
                AttackerRenderers = model.GetComponentsInChildren<Renderer>();
                foreach (var r in AttackerRenderers) { r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; }
                var avatar = model.GetComponent<Animator>()?.avatar;
                if (avatar == null || !avatar.isHuman) throw new InvalidOperationException("휴머노이드 아바타가 없는 모델입니다.");
                var all = model.GetComponentsInChildren<Transform>(true);
                foreach (var human in avatar.humanDescription.human)
                    if (Enum.TryParse<HumanBodyBones>(human.humanName.Replace(" ", ""), out var b) && all.FirstOrDefault(t => t.name == human.boneName) is Transform found)
                        bones[b] = found;
                foreach (var t in all) rest[t] = t.localRotation;
                model.transform.rotation = Quaternion.LookRotation(Vector3.right);
                var bounds = Bounds();
                model.transform.localScale = Vector3.one * ((top - ground) / Mathf.Max(.1f, bounds.size.y));
                bounds = Bounds();
                model.transform.position += new Vector3(pose.player[0].position.x - bounds.center.x, ground - bounds.min.y, pose.player[0].position.z - bounds.center.z);

                // 목표: 펀치는 기록된 접촉점, 킥은 같은 몸 앞면의 허리 높이.
                var torso = pose.dummy[0];
                target = kind == StrikeKind.Punch ? contact.point : new Vector3(contact.point.x, torso.position.y - torso.scale.y * .3f, contact.point.z);
                // 완전히 뻗은 끝점이 목표에 닿도록 공격자 위치를 맞춘다.
                for (int k = 0; k < 3; k++)
                {
                    Pose(1);
                    model.transform.position += Vector3.right * (target.x - Tip().x);
                }
                actors.Add(new ImpactFrameActor(street, ImpactActorRole.Environment));
                actors.Add(new ImpactFrameActor(AttackerRenderers, ImpactActorRole.Attacker));
                actors.Add(new ImpactFrameActor(VictimRenderers, ImpactActorRole.Victim));
            }
            catch
            {
                Dispose();
                throw;
            }

            Renderer Copy(MeshRenderer source, Vector3 position, Quaternion rotation, Vector3 scale)
            {
                var item = new GameObject(source.name) { layer = Layer, hideFlags = HideFlags.HideAndDontSave };
                item.transform.SetParent(root.transform, false);
                item.transform.SetPositionAndRotation(position, rotation);
                item.transform.localScale = scale;
                item.AddComponent<MeshFilter>().sharedMesh = source.GetComponent<MeshFilter>().sharedMesh;
                var r = item.AddComponent<MeshRenderer>();
                r.sharedMaterials = source.sharedMaterials;
                r.shadowCastingMode = ShadowCastingMode.Off;
                r.receiveShadows = false;
                return r;
            }
        }

        Bounds Bounds()
        {
            var b = AttackerRenderers[0].bounds;
            foreach (var r in AttackerRenderers) b.Encapsulate(r.bounds);
            return b;
        }

        Vector3 Tip()
        {
            var (end, before) = kind == StrikeKind.Punch ? (HumanBodyBones.RightHand, HumanBodyBones.RightLowerArm) : (HumanBodyBones.RightFoot, HumanBodyBones.RightLowerLeg);
            var a = bones[end].position;
            if (kind == StrikeKind.Kick && bones.TryGetValue(HumanBodyBones.RightToes, out var toes)) return toes.position + (toes.position - a).normalized * .06f * model.transform.localScale.x;
            return a + (a - bones[before].position).normalized * .09f * model.transform.localScale.x;
        }

        // k: 0 자세 준비 → 1 완전히 뻗음.
        void Pose(float k)
        {
            foreach (var pair in rest) pair.Key.localRotation = pair.Value;
            Vector3 f = Vector3.right, up = Vector3.up, side = Vector3.Cross(up, f);
            void Aim(HumanBodyBones bone, HumanBodyBones child, Vector3 dir)
            {
                if (!bones.TryGetValue(bone, out var b) || !bones.TryGetValue(child, out var c)) return;
                b.rotation = Quaternion.FromToRotation(c.position - b.position, dir.normalized) * b.rotation;
            }
            if (bones.TryGetValue(HumanBodyBones.Spine, out var spine))
                spine.rotation = (kind == StrikeKind.Punch ? Quaternion.AngleAxis(-18 * k, up) : Quaternion.AngleAxis(16 * k, side)) * spine.rotation;
            // 다리: 왼발 앞, 오른발 뒤의 자세. 킥은 오른다리를 목표로 뻗는다.
            Aim(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, f * .3f - up);
            Aim(HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, f * .05f - up);
            var hip = bones[HumanBodyBones.RightUpperLeg].position;
            Vector3 legRest = -f * .25f - up;
            Aim(HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, kind == StrikeKind.Kick ? Vector3.Slerp(legRest, target - hip, k) : legRest);
            Aim(HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, kind == StrikeKind.Kick ? Vector3.Slerp(f * -.2f - up, target - hip, k) : f * -.1f - up);
            // 팔: 양손 가드. 펀치는 오른팔을 목표로 뻗는다.
            Vector3 guardUpper(float s) => f * .55f - up * .75f + side * s * .25f;
            Vector3 guardLower = f * .45f + up * .85f;
            Aim(HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, guardUpper(1));
            Aim(HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, guardLower);
            var shoulder = bones[HumanBodyBones.RightUpperArm].position;
            bool punch = kind == StrikeKind.Punch;
            Aim(HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, punch ? Vector3.Slerp(guardUpper(-1), target - shoulder, k) : guardUpper(-1));
            Aim(HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, punch ? Vector3.Slerp(guardLower, target - shoulder, k) : guardLower);
        }

        // 실제 시간 t(초). 적중은 Hit 초. 적중 뒤 피격자는 조금 밀리고 공격자는 천천히 거둔다.
        void Animate(float t)
        {
            float reach = t < Hit ? Mathf.SmoothStep(0, 1, Mathf.InverseLerp(Hit - .14f, Hit, t)) : Mathf.Lerp(1, .72f, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(Hit + .12f, Hit + .5f, t)));
            Pose(reach);
            float push = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(Hit, Hit + .3f, t));
            var tilt = Quaternion.AngleAxis(-10 * push, Vector3.forward);
            for (int i = 0; i < victimParts.Length; i++)
                victimParts[i].SetPositionAndRotation(victimPivot + tilt * (victimPositions[i] - victimPivot) + Vector3.right * (.28f * push), tilt * victimRotations[i]);
        }

        void Aim(float yaw, float pitch, float distance, float close)
        {
            var camera = utility.camera;
            Vector3 focus = target + Vector3.right * .22f;
            camera.transform.position = focus + Quaternion.Euler(pitch, yaw, 0) * new Vector3(0, 0, -distance);
            camera.transform.LookAt(focus);
            camera.fieldOfView = 43 * close;
        }

        internal Texture Render(Rect rect, float t, float yaw, float pitch, float distance, float close, ImpactFrameProfile profile)
        {
            int w = (int)rect.width, h = (int)rect.height;
            if (stage == null || stage.width != w || stage.height != h)
            {
                if (stage != null) { stage.Release(); Object.DestroyImmediate(stage); }
                stage = new RenderTexture(w, h, 0, RenderTextureFormat.ARGBHalf) { name = "임팩트 프레임 캐릭터 무대 화면", hideFlags = HideFlags.HideAndDontSave };
                stage.Create();
            }
            Animate(t);
            utility.camera.aspect = rect.width / rect.height;
            Aim(yaw, pitch, distance, close);
            var previous = RenderTexture.active;
            try
            {
                utility.camera.cullingMask = 1 << Layer;
                utility.BeginPreview(rect, GUIStyle.none);
                try { utility.Render(true); }
                catch { utility.EndPreview(); throw; }
                Graphics.Blit(utility.EndPreview(), stage);
                LastWeight = profile != null ? profile.Weight(t - Hit) : 0;
                if (LastWeight <= 0) return stage;
                return renderer.Render(utility.camera, w, h, actors, target, profile, LastWeight, stage);
            }
            finally { RenderTexture.active = previous; }
        }

        public void Dispose()
        {
            renderer.Dispose();
            if (stage != null) { stage.Release(); Object.DestroyImmediate(stage); }
            if (model != null) Object.DestroyImmediate(model);
            if (root != null) Object.DestroyImmediate(root);
            utility?.Cleanup();
        }
    }
}
