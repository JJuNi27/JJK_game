using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;
using ShadowCastingMode = UnityEngine.Rendering.ShadowCastingMode;

namespace JJKGame.Shibuya.EditorTools
{
    internal sealed class BlackFlashCodexV7Road : IDisposable
    {
        const string ScenePath = "Assets/Shibuya/Scenes/ShibuyaCombatMVP.unity";
        readonly GameObject root;
        readonly Material matte, attacker, defender;
        readonly List<(MeshRenderer Renderer, Material[] Color, Material[] Depth)> renderers = new();
        internal int MeshCount => renderers.Count;

        internal BlackFlashCodexV7Road(Transform parent, Shader depthShader)
        {
            root = new GameObject("CODEX-V7 시부야 무대") { hideFlags = HideFlags.HideAndDontSave, layer = 26 };
            root.transform.SetParent(parent, false);
            matte = new Material(depthShader) { hideFlags = HideFlags.HideAndDontSave };
            matte.SetFloat("_Mask", 2);
            matte.SetFloat("_Fixture", 1);
            var lit = Shader.Find("Universal Render Pipeline/Lit");
            attacker = new Material(lit) { hideFlags = HideFlags.HideAndDontSave, color = new Color(.09f, .11f, .19f) };
            defender = new Material(lit) { hideFlags = HideFlags.HideAndDontSave, color = new Color(.25f, .19f, .15f) };
            try
            {
                var scene = EditorSceneManager.OpenPreviewScene(ScenePath);
                try
                {
                    var street = scene.GetRootGameObjects().Single(item => item.name == "ShibuyaBlockout");
                    foreach (var filter in street.GetComponentsInChildren<MeshFilter>())
                    {
                        if (!filter.TryGetComponent<MeshRenderer>(out var renderer) || !renderer.enabled || filter.sharedMesh == null) continue;
                        Transform source = filter.transform;
                        Add(filter.name, filter.sharedMesh, renderer.sharedMaterials, source.position - Vector3.up * 1.14f,
                            source.rotation, source.lossyScale);
                    }
                }
                finally { EditorSceneManager.ClosePreviewScene(scene); }

                // The silhouettes are inert props at the project character scale.
                GameObject primitive = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                try
                {
                    var mesh = primitive.GetComponent<MeshFilter>().sharedMesh;
                    Fighter(mesh, attacker, new Vector3(-.86f, -.27f, .18f), 1);
                    Fighter(mesh, defender, new Vector3(.87f, -.24f, -.08f), -1);
                }
                finally { Object.DestroyImmediate(primitive); }
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        void Fighter(Mesh mesh, Material material, Vector3 position, int side)
        {
            var materials = new[] { material };
            Add("몸통", mesh, materials, position + Vector3.up * .14f, Quaternion.Euler(0, 0, -side * 13), new Vector3(.54f, .35f, .33f));
            Add("머리", mesh, materials, position + new Vector3(side * .115f, .63f, 0), Quaternion.identity, new Vector3(.32f, .17f, .32f));
            Add("앞다리", mesh, materials, position + new Vector3(side * .14f, -.46f, -.08f), Quaternion.Euler(0, 0, side * 18), new Vector3(.23f, .40f, .23f));
            Add("뒷다리", mesh, materials, position + new Vector3(-side * .23f, -.44f, .12f), Quaternion.Euler(0, 0, -side * 26), new Vector3(.22f, .40f, .22f));
            Add("앞팔", mesh, materials, position + new Vector3(side * .42f, .28f, -.15f), Quaternion.Euler(0, 0, side * 72), new Vector3(.20f, .33f, .20f));
            Add("뒷팔", mesh, materials, position + new Vector3(-side * .23f, .17f, .18f), Quaternion.Euler(21, 0, -side * 11), new Vector3(.18f, .32f, .18f));
        }

        void Add(string name, Mesh mesh, Material[] materials, Vector3 position, Quaternion rotation, Vector3 scale)
        {
            var item = new GameObject(name) { layer = 26, hideFlags = HideFlags.HideAndDontSave };
            item.transform.SetParent(root.transform, false);
            item.transform.SetPositionAndRotation(position, rotation);
            item.transform.localScale = scale;
            item.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = item.AddComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.sharedMaterials = materials;
            renderers.Add((renderer, materials, Enumerable.Repeat(matte, materials.Length).ToArray()));
        }

        internal void UseDepth(bool depth)
        {
            foreach (var item in renderers) item.Renderer.sharedMaterials = depth ? item.Depth : item.Color;
        }

        public void Dispose()
        {
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(matte);
            Object.DestroyImmediate(attacker);
            Object.DestroyImmediate(defender);
        }
    }
}
