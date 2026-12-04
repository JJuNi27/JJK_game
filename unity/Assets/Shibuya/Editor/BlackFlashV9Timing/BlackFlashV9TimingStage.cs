using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    internal sealed class BlackFlashV9TimingStage : IDisposable
    {
        const string Prefabs = "Assets/Shibuya/Prefabs/";
        internal const int Layer = 26;
        readonly GameObject root;
        readonly Material matte;
        readonly List<(MeshRenderer Renderer, Material[] Color, Material[] Depth)> surfaces = new();
        readonly Transform[] player, dummy;
        readonly V9TimingMotion motion;
        internal int SurfaceCount => surfaces.Count;
        internal Renderer[] Fighter(bool victim) => Array.ConvertAll(victim ? dummy : player, t => (Renderer)t.GetComponent<MeshRenderer>());
        internal Renderer[] Street => surfaces.Select(s => (Renderer)s.Renderer).Where(r => !player.Contains(r.transform) && !dummy.Contains(r.transform)).ToArray();

        internal static V9TimingMotion Load(bool chain)
        {
            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(V9TimingMotion.Folder + (chain ? "chain-motion.json" : "solo-motion.json"));
            var take = asset == null ? null : JsonUtility.FromJson<V9TimingMotion>(asset.text);
            if (take?.poses == null || take.poses.Length < 2 || take.contacts == null || take.contacts.Length == 0)
                throw new InvalidOperationException("시부야 공격·피격 자세 검수 데이터를 불러올 수 없습니다.");
            return take;
        }

        internal BlackFlashV9TimingStage(Transform parent, Shader shader, V9TimingMotion motion)
        {
            this.motion = motion;
            root = new GameObject("V9 Timing 시부야 무대") { hideFlags = HideFlags.HideAndDontSave };
            root.transform.SetParent(parent, false);
            matte = new Material(shader) { hideFlags = HideFlags.HideAndDontSave, name = "V9 Timing stage matte" };
            matte.SetFloat("_Mask", 2);
            matte.SetFloat("_Fixture", 1);
            try
            {
                var scene = EditorSceneManager.OpenPreviewScene(ShibuyaSceneBuilder.ScenePath);
                try
                {
                    var street = scene.GetRootGameObjects().Single(item => item.name == "ShibuyaBlockout");
                    foreach (var renderer in street.GetComponentsInChildren<MeshRenderer>())
                    {
                        var t = renderer.transform;
                        if (!renderer.enabled || !renderer.TryGetComponent<MeshFilter>(out var f) || f.sharedMesh == null) continue;
                        Add(renderer, new V9TimingTransform { position = t.position - motion.origin, rotation = t.rotation, scale = t.lossyScale });
                    }
                }
                finally { EditorSceneManager.ClosePreviewScene(scene); }

                player = Fighter("ShibuyaPlayer", motion.playerParts, motion.poses[0].player);
                dummy = Fighter("ShibuyaDummy", motion.dummyParts, motion.poses[0].dummy);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        Transform[] Fighter(string name, string[] paths, V9TimingTransform[] first)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + name + ".prefab");
            if (prefab == null || paths.Length != first.Length) throw new InvalidOperationException($"검수 캐릭터 경로가 유효하지 않습니다. {name}");
            var parts = new Transform[paths.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                var source = prefab.transform.Find(paths[i]);
                if (source == null || !source.TryGetComponent<MeshRenderer>(out var renderer))
                    throw new InvalidOperationException($"캐릭터 렌더러를 찾을 수 없습니다. {name}/{paths[i]}");
                parts[i] = Add(renderer, first[i]);
            }
            return parts;
        }

        Transform Add(MeshRenderer source, V9TimingTransform pose)
        {
            var item = new GameObject(source.name) { layer = Layer, hideFlags = HideFlags.HideAndDontSave };
            item.transform.SetParent(root.transform, false);
            item.AddComponent<MeshFilter>().sharedMesh = source.GetComponent<MeshFilter>().sharedMesh;
            var renderer = item.AddComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            var colors = source.sharedMaterials;
            renderer.sharedMaterials = colors;
            surfaces.Add((renderer, colors, Enumerable.Repeat(matte, colors.Length).ToArray()));
            Apply(item.transform, pose);
            return item.transform;
        }

        internal void Pose(float time)
        {
            var frames = motion.poses;
            int lo = 0, hi = frames.Length - 1;
            while (hi - lo > 1)
            {
                int mid = (lo + hi) / 2;
                if (frames[mid].time <= time) lo = mid;
                else hi = mid;
            }
            float mix = Mathf.InverseLerp(frames[lo].time, frames[hi].time, time);
            Blend(player, frames[lo].player, frames[hi].player, mix);
            Blend(dummy, frames[lo].dummy, frames[hi].dummy, mix);
        }

        internal Vector3 Marker(bool victim)
        {
            var paths = victim ? motion.dummyParts : motion.playerParts;
            var target = victim ? dummy : player;
            int at = Array.FindIndex(paths, p => p.EndsWith("/Head", StringComparison.Ordinal));
            return target[Mathf.Max(0, at)].position;
        }

        static void Blend(Transform[] transforms, V9TimingTransform[] a, V9TimingTransform[] b, float mix)
        {
            for (int i = 0; i < transforms.Length; i++)
                Apply(transforms[i], new V9TimingTransform
                {
                    position = Vector3.Lerp(a[i].position, b[i].position, mix),
                    rotation = Quaternion.Slerp(a[i].rotation, b[i].rotation, mix),
                    scale = Vector3.Lerp(a[i].scale, b[i].scale, mix)
                });
        }

        static void Apply(Transform transform, V9TimingTransform pose)
        {
            transform.SetPositionAndRotation(pose.position, pose.rotation);
            transform.localScale = pose.scale;
        }

        internal void UseDepth(bool enabled)
        {
            foreach (var item in surfaces)
                item.Renderer.sharedMaterials = enabled ? item.Depth : item.Color;
        }

        public void Dispose()
        {
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(matte);
        }
    }
}
