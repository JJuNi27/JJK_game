using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    // A narrow batch validation entry point, not a gameplay regression suite.
    public static class BlackFlashPeakMass3DValidation
    {
        [Serializable] public sealed class Check { public string name; public string result; public string detail; }
        [Serializable] public sealed class View { public string name; public int mode; public int darkPixels; public float yaw, pitch; }
        [Serializable] public sealed class Report
        {
            public string scope = "Static Blender FBX / isolated Unity Preview Scene; no gameplay Play Mode";
            public int passed, failed, skipped, vertices, triangles;
            public Vector3 modelBounds;
            public List<Check> checks = new List<Check>();
            public List<View> views = new List<View>();
        }
        static string Root;
        static Report report;
        static BlackFlashPeakMass3DProfile profile;

        public static void Run()
        {
            report = new Report();
            string parent = "Logs/ShibuyaPass4HPeakMass3DQA/20261102";
            int run = 1;
            while (Directory.Exists(Path.Combine(parent, "run-" + run.ToString("D3")))) run++;
            Root = Path.Combine(parent, "run-" + run.ToString("D3"));
            Directory.CreateDirectory(Path.Combine(Root, "evidence"));
            RunCheck("BlenderFbxImportAndClosedStaticGeometry", ImportAndGeometry);
            if (profile != null && report.failed == 0)
            {
                RunCheck("UnityFiveViewsAndStaticTurntable", Views);
                RunCheck("RepeatedCleanupAndSceneIsolation", Cleanup);
            }
            File.WriteAllText(Path.Combine(Root, "unity-validation.json"), JsonUtility.ToJson(report, true));
            Debug.Log("PEAK_MASS_3D_VALIDATION " + JsonUtility.ToJson(report));
            if (Application.isBatchMode) EditorApplication.Exit(report.failed == 0 && report.passed == 3 ? 0 : 1);
        }

        static void RunCheck(string name, Action action)
        {
            try { action(); report.passed++; report.checks.Add(new Check { name = name, result = "PASS", detail = "All assertions reached" }); }
            catch (Exception e)
            {
                report.failed++; report.checks.Add(new Check { name = name, result = "FAIL", detail = e.ToString() });
                Debug.LogException(e);
            }
        }
        static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }

        static void ImportAndGeometry()
        {
            string folder = BlackFlashPeakMass3DPreview.Folder;
            AssetDatabase.ImportAsset(folder + "BlackFlashPeakMass3D.fbx", ImportAssetOptions.ForceSynchronousImport);
            var importer = (ModelImporter)AssetImporter.GetAtPath(folder + "BlackFlashPeakMass3D.fbx");
            Require(importer != null, "FBX ModelImporter missing; stop rather than replacing with generated Unity geometry");
            importer.importAnimation = false;
            importer.addCollider = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.isReadable = true;
            importer.SaveAndReimport();
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(folder + "BlackFlashPeakMass3D.fbx");
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(folder + "BlackFlashPeakMass3D.shader");
            Require(model != null && shader != null && !ShaderUtil.ShaderHasError(shader), "FBX or shader import failed");
            profile = AssetDatabase.LoadAssetAtPath<BlackFlashPeakMass3DProfile>(BlackFlashPeakMass3DPreview.ProfilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<BlackFlashPeakMass3DProfile>();
                profile.model = model; profile.blackShader = shader;
                AssetDatabase.CreateAsset(profile, BlackFlashPeakMass3DPreview.ProfilePath);
                AssetDatabase.SaveAssetIfDirty(profile);
            }
            Require(profile.model == model && profile.blackShader == shader, "Existing QA references differ; do not overwrite user profile");
            var filters = model.GetComponentsInChildren<MeshFilter>(true);
            Require(filters.Length == 4, "One connected main rupture plus three detached ink pieces expected");
            Bounds bounds = new Bounds(); bool first = true;
            foreach (var f in filters)
            {
                var mesh = f.sharedMesh;
                Require(mesh != null && mesh.blendShapeCount == 0, "Static imported mesh expected");
                var vertices = mesh.vertices; var indices = mesh.triangles;
                report.vertices += vertices.Length; report.triangles += indices.Length / 3;
                foreach (var v in vertices)
                {
                    Vector3 point = model.transform.InverseTransformPoint(f.transform.TransformPoint(v));
                    Require(float.IsFinite(point.x) && float.IsFinite(point.y) && float.IsFinite(point.z), "Nonfinite FBX vertex");
                    if (first) { bounds = new Bounds(point, Vector3.zero); first = false; } else bounds.Encapsulate(point);
                }
                for (int i = 0; i < indices.Length; i += 3)
                    Require(Vector3.Cross(vertices[indices[i + 1]] - vertices[indices[i]], vertices[indices[i + 2]] - vertices[indices[i]]).sqrMagnitude > 1e-16f, "Degenerate triangle");
            }
            report.modelBounds = bounds.size;
            Require(bounds.size.x > 3 && bounds.size.y > 3 && bounds.size.z > 2, "Real XYZ extent required; check FBX axis/unit conversion");
            Require(bounds.size.magnitude < 10, "Unexpected FBX unit inflation");
            Require(!model.GetComponentsInChildren<Collider>(true).Any(), "QA model must not introduce combat collisions");
        }

        static void Views()
        {
            string[] names = { "front", "diagonal", "side", "rear", "top" };
            float[] yaws = { 0, 45, 90, 180, 0 };
            using (var preview = new BlackFlashPeakMass3DPreview(profile))
            {
                for (int i = 0; i < names.Length; i++)
                {
                    float pitch = i == 4 ? 89.9f : 18.435f;
                    for (int mode = 0; mode < 3; mode++)
                    {
                        var image = preview.Capture(mode, yaws[i], pitch);
                        try
                        {
                            int dark = image.GetPixels32().Count(c => c.r < 35 && c.g < 35 && c.b < 35);
                            report.views.Add(new View { name = names[i], mode = mode, darkPixels = dark, yaw = yaws[i], pitch = pitch });
                            // Record the known 2D top-view weakness without changing its pass criteria.
                            if (mode == 0) Require(dark > 800, "New 3D body disappeared at " + names[i]);
                            File.WriteAllBytes(Path.Combine(Root, "evidence", mode + "-" + names[i] + ".png"), image.EncodeToPNG());
                        }
                        finally { Object.DestroyImmediate(image); }
                    }
                    var context = preview.Capture(0, yaws[i], pitch, 640, 640, true);
                    try { File.WriteAllBytes(Path.Combine(Root, "evidence", "context-" + names[i] + ".png"), context.EncodeToPNG()); }
                    finally { Object.DestroyImmediate(context); }
                }
                Directory.CreateDirectory(Path.Combine(Root, "turntable"));
                for (int frame = 0; frame < 120; frame++)
                {
                    var image = preview.Capture(0, frame * 3, 25, 640, 640);
                    try { File.WriteAllBytes(Path.Combine(Root, "turntable", frame.ToString("D4") + ".png"), image.EncodeToPNG()); }
                    finally { Object.DestroyImmediate(image); }
                }
            }
        }

        static void Cleanup()
        {
            int sceneCount = EditorSceneManager.previewSceneCount;
            int importedMeshes = Resources.FindObjectsOfTypeAll<Mesh>().Length;
            for (int i = 0; i < 6; i++)
            {
                using (var preview = new BlackFlashPeakMass3DPreview(profile))
                {
                    var t = preview.Capture(i % 3, 45, 25, 128, 128);
                    Object.DestroyImmediate(t);
                }
            }
            Require(EditorSceneManager.previewSceneCount == sceneCount, "Preview Scene leak");
            Require(Resources.FindObjectsOfTypeAll<Material>().Count(m => m.name == "PeakMass3D owned material") == 0, "Owned material leak");
            Require(Resources.FindObjectsOfTypeAll<GameObject>().Count(g => g.name == "PeakMass3D owned model" || g.name == "PeakMass3D owned context") == 0, "Owned object leak");
            Require(Resources.FindObjectsOfTypeAll<Mesh>().Length <= importedMeshes, "Unexpected retained preview meshes");
            Require(!EditorApplication.isPlaying && !EditorApplication.isCompiling, "No Play Mode or compile may remain running");
        }
    }
}
