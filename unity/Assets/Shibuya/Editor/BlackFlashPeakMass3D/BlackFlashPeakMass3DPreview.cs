using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    // All objects live in PreviewRenderUtility's isolated scene. Never attaches
    // to a Match, Camera controller, combat event, or serialized gameplay scene.
    public sealed class BlackFlashPeakMass3DPreview : IDisposable
    {
        public const string Folder = "Assets/Shibuya/Editor/BlackFlashPeakMass3D/";
        public const string ProfilePath = Folder + "BlackFlashPeakMass3D QA.asset";
        public static readonly string[] Modes = { "새 3D L2 최대 파열", "기존 2D L2", "기존 REV1 전체" };
        readonly PreviewRenderUtility utility;
        readonly GameObject model, context;
        readonly Material black, blue, orange, floor;
        readonly ShibuyaBlackFlashArtPreview art;
        readonly ShibuyaBlackFlashRndPreview legacy;
        readonly Mesh[] legacyOwnedMeshes;
        readonly BlackFlashPeakMass3DProfile profile;
        bool disposed;

        public BlackFlashPeakMass3DPreview(BlackFlashPeakMass3DProfile settings)
        {
            if (settings == null || settings.model == null || settings.blackShader == null)
                throw new InvalidOperationException("3D 검수 프로필 또는 FBX 참조가 없습니다.");
            profile = settings;
            utility = new PreviewRenderUtility();
            try
            {
                black = Material(settings.blackColor);
                model = Object.Instantiate(settings.model);
                model.name = "PeakMass3D owned model";
                model.hideFlags = HideFlags.HideAndDontSave;
                model.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(settings.modelEuler));
                model.transform.localScale = Vector3.one * settings.modelScale;
                foreach (var r in model.GetComponentsInChildren<Renderer>())
                {
                    r.sharedMaterial = black;
                    r.shadowCastingMode = ShadowCastingMode.Off;
                    r.receiveShadows = false;
                }
                utility.AddSingleGO(model);
                var artProfile = AssetDatabase.LoadAssetAtPath<ShibuyaBlackFlashArtProfile>(ShibuyaBlackFlashArtPreview.ProfilePath);
                art = new ShibuyaBlackFlashArtPreview(Vector3.zero, Vector3.forward, artProfile);
                utility.AddSingleGO(art.Root);
                legacy = new ShibuyaBlackFlashRndPreview(ShibuyaBlackFlashRndKind.Legacy, Vector3.zero, Vector3.forward, 71, 4);
                var legacyFilters = legacy.Root.GetComponentsInChildren<MeshFilter>(true);
                legacyOwnedMeshes = new Mesh[legacyFilters.Length];
                for (int i = 0; i < legacyFilters.Length; i++) legacyOwnedMeshes[i] = legacyFilters[i].sharedMesh;
                utility.AddSingleGO(legacy.Root);
                blue = Material(new Color(.08f, .30f, .55f));
                orange = Material(new Color(.65f, .18f, .06f));
                floor = Material(new Color(.40f, .43f, .47f));
                context = new GameObject("PeakMass3D owned context") { hideFlags = HideFlags.HideAndDontSave };
                Cube("공격자 크기 기준", new Vector3(0, -.1f, -1), new Vector3(.5f, 1.8f, .4f), blue);
                Cube("피격자 크기 기준", new Vector3(0, -.1f, .7f), new Vector3(.5f, 1.8f, .4f), orange);
                Cube("검수 바닥", new Vector3(0, -1.3f, 0), new Vector3(9, .06f, 9), floor);
                utility.AddSingleGO(context);
                foreach (var root in new[] { model, art.Root, legacy.Root, context })
                    foreach (var t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 31;
                utility.camera.cullingMask = 1 << 31;
                utility.camera.nearClipPlane = .05f;
                utility.camera.farClipPlane = 100;
                utility.camera.clearFlags = CameraClearFlags.SolidColor;
                utility.camera.allowHDR = true;
            }
            catch { Dispose(); throw; }
        }

        Material Material(Color color)
        {
            var m = new Material(profile.blackShader) { name = "PeakMass3D owned material", hideFlags = HideFlags.HideAndDontSave };
            m.SetColor("_Color", color);
            return m;
        }

        void Cube(string name, Vector3 position, Vector3 scale, Material material)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(context.transform, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
        }

        public Texture Render(Rect rect, int mode, float yaw, float pitch, bool showContext)
        {
            if (disposed) throw new ObjectDisposedException(nameof(BlackFlashPeakMass3DPreview));
            model.SetActive(mode == 0);
            art.Root.SetActive(false);
            legacy.Root.SetActive(false);
            if (mode == 1) art.Sample(profile.artAge, ShibuyaBlackFlashArtView.BlackMass);
            if (mode == 2) legacy.Sample(profile.legacyAge, utility.camera);
            context.SetActive(showContext);
            utility.camera.fieldOfView = profile.fieldOfView;
            utility.camera.backgroundColor = profile.background;
            utility.camera.transform.position = Quaternion.Euler(pitch, yaw, 0) * (Vector3.back * profile.cameraDistance);
            utility.camera.transform.LookAt(Vector3.zero);
            utility.BeginPreview(rect, GUIStyle.none);
            try { utility.Render(true); }
            catch { utility.EndPreview(); throw; }
            return utility.EndPreview();
        }

        public Texture2D Capture(int mode, float yaw, float pitch, int width = 640, int height = 640, bool showContext = false)
        {
            var image = Render(new Rect(0, 0, width, height), mode, yaw, pitch, showContext);
            var rt = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
            var previous = RenderTexture.active;
            try
            {
                Graphics.Blit(image, rt);
                RenderTexture.active = rt;
                var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
                texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                texture.Apply();
                return texture;
            }
            finally { RenderTexture.active = previous; RenderTexture.ReleaseTemporary(rt); }
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            art?.Dispose();
            legacy?.Dispose();
            // Production Visual uses deferred Destroy in OnDestroy. In an
            // Edit-Mode preview it is not a reliable owner for native meshes.
            // These handles belong exclusively to this comparison instance.
            if (legacyOwnedMeshes != null)
                foreach (var mesh in legacyOwnedMeshes) if (mesh != null) Object.DestroyImmediate(mesh);
            if (model != null) Object.DestroyImmediate(model);
            if (context != null) Object.DestroyImmediate(context);
            foreach (var m in new[] { black, blue, orange, floor }) if (m != null) Object.DestroyImmediate(m);
            utility?.Cleanup();
        }
    }

    public sealed class BlackFlashPeakMass3DWindow : EditorWindow
    {
        BlackFlashPeakMass3DProfile profile;
        BlackFlashPeakMass3DPreview preview;
        int mode;
        float yaw, pitch = 18.435f;
        bool rotate, context;
        double last;

        [MenuItem("JJK Game/시부야 PASS4H/흑섬 3D 최대 파열 비교")]
        static void Open() => GetWindow<BlackFlashPeakMass3DWindow>("흑섬 3D 조형 비교");
        void OnEnable()
        {
            profile = AssetDatabase.LoadAssetAtPath<BlackFlashPeakMass3DProfile>(BlackFlashPeakMass3DPreview.ProfilePath);
            last = EditorApplication.timeSinceStartup;
            EditorApplication.update += Tick;
        }
        void OnDisable() { EditorApplication.update -= Tick; Stop(); }
        void Stop() { preview?.Dispose(); preview = null; }
        void Tick()
        {
            double now = EditorApplication.timeSinceStartup;
            if (rotate) { yaw = Mathf.Repeat(yaw + (float)(now - last) * 45, 360); Repaint(); }
            last = now;
        }
        void OnGUI()
        {
            EditorGUILayout.HelpBox("독립 Preview Scene · Play 불필요 · 무피해. 새 후보는 정적 L2만 표시하며 실제 전투 REV1은 유지됩니다.", MessageType.Info);
            EditorGUI.BeginChangeCheck();
            profile = (BlackFlashPeakMass3DProfile)EditorGUILayout.ObjectField("검수 설정", profile, typeof(BlackFlashPeakMass3DProfile), false);
            if (EditorGUI.EndChangeCheck()) Stop();
            mode = EditorGUILayout.Popup("비교 대상", mode, BlackFlashPeakMass3DPreview.Modes);
            using (new EditorGUILayout.HorizontalScope())
            {
                string[] names = { "정면", "45도", "측면", "후면", "상단" };
                float[] angles = { 0, 45, 90, 180, 0 };
                for (int i = 0; i < names.Length; i++) if (GUILayout.Button(names[i])) { yaw = angles[i]; pitch = i == 4 ? 89.9f : 18.435f; rotate = false; }
            }
            yaw = EditorGUILayout.Slider("수평 회전", yaw, 0, 360);
            pitch = EditorGUILayout.Slider("내려다보기 각도", pitch, -60, 89.9f);
            rotate = EditorGUILayout.Toggle("자동 회전 (8초/회)", rotate);
            context = EditorGUILayout.Toggle("캐릭터 크기·가림 기준 표시", context);
            EditorGUILayout.LabelField("고정 포즈", "3D: 정적 / 2D: 설정 시각 / REV1: 설정 시각");
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("설정 다시 읽기")) Stop();
                if (GUILayout.Button("임시 자원 정리")) { Stop(); rotate = false; return; }
            }
            if (profile == null) { EditorGUILayout.HelpBox("검수 프로필을 연결해 주세요.", MessageType.Warning); return; }
            var rect = GUILayoutUtility.GetRect(160, 160, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            if (Event.current.type != EventType.Repaint) return;
            try
            {
                if (preview == null) preview = new BlackFlashPeakMass3DPreview(profile);
                GUI.DrawTexture(rect, preview.Render(rect, mode, yaw, pitch, context), ScaleMode.ScaleToFit, false);
            }
            catch (Exception e) { Stop(); GUI.Label(rect, e.Message); }
        }
    }
}
