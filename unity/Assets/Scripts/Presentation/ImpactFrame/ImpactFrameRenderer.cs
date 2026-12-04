using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace JJKGame.Presentation
{
    public enum ImpactActorRole { Attacker = 1, Victim = 2, Other = 3, Environment = 4 }

    // 임팩트 프레임에 들어갈 렌더러 묶음. 캐릭터 이름이 아니라 역할로만 구분한다.
    public readonly struct ImpactFrameActor
    {
        public readonly IReadOnlyList<Renderer> Renderers;
        public readonly ImpactActorRole Role;
        public ImpactFrameActor(IReadOnlyList<Renderer> renderers, ImpactActorRole role)
        {
            Renderers = renderers;
            Role = role;
        }
    }

    // 지정한 카메라 시점에서 캐릭터 렌더러만 별도 버퍼(시점 법선·깊이·역할·텍스처 명암)에 그리고,
    // 전체 화면 합성으로 흑백 임팩트 컷을 만든다. 원본 머티리얼·조명·URP 렌더러 설정은 바꾸지 않는다.
    // 세기가 0이면 아무것도 그리지 않고 자원도 만들지 않는다.
    public sealed class ImpactFrameRenderer : IDisposable
    {
        const string ShaderName = "Hidden/JJK/ImpactFrame";
        static readonly int ActorId = Shader.PropertyToID("_ImpactActorId");
        readonly Dictionary<Material, Material> overrides = new();
        readonly List<Mesh> baked = new();
        readonly Dictionary<ImpactActorRole, MaterialPropertyBlock> roles = new();
        Material composite, fallback;
        RenderTexture buffer, depth, output, large;
        CommandBuffer commands;

        public bool Allocated => buffer != null;
        public RenderTexture Buffer => buffer;
        public RenderTexture Output => output;
        public int OverrideCount => overrides.Count;

        // baseTexture: 같은 카메라의 원래 화면. 세기가 1보다 작으면 이 화면과 섞는다.
        public Texture Render(Camera camera, int width, int height, IReadOnlyList<ImpactFrameActor> actors, Vector3 contact, ImpactFrameProfile profile, float weight, Texture baseTexture)
        {
            if (profile == null || weight <= 0 || camera == null) return baseTexture;
            int factor = Factor(profile);
            Prepare(profile, width, height, factor);
            DrawActors(camera, actors);

            var view = camera.WorldToViewportPoint(contact);
            var up = camera.WorldToViewportPoint(contact + camera.transform.up * profile.contactSize);
            float yaw = profile.lightYaw * Mathf.Deg2Rad, pitch = profile.lightHeight * Mathf.Deg2Rad;
            var light = new Vector3(Mathf.Sin(yaw) * Mathf.Cos(pitch), Mathf.Sin(pitch), Mathf.Cos(yaw) * Mathf.Cos(pitch));
            composite.SetTexture("_ActorTex", buffer);
            composite.SetTexture("_BaseTex", baseTexture != null ? baseTexture : Texture2D.blackTexture);
            composite.SetVector("_Impact", new Vector4(view.x, view.y, view.z > 0 ? Mathf.Abs(up.y - view.y) : 0, width / (float)height));
            composite.SetVector("_Style", new Vector4((int)profile.style, Mathf.Clamp01(weight), profile.paper, profile.toneLevels));
            composite.SetVector("_Tone", new Vector4(profile.contrast, profile.shadowThreshold, profile.detailKeep, profile.rimLight));
            composite.SetVector("_Light", new Vector4(light.x, light.y, light.z, height * factor / 540f));
            composite.SetVector("_Line", new Vector4(profile.outlineStrength, profile.outlineWidth, profile.innerLines, profile.simplify));
            composite.SetVector("_Extra", new Vector4(profile.focusLines, view.z > 0 ? profile.contactStrength : 0, profile.accent, profile.roleContrast));
            composite.SetColor("_Accent", profile.accentColor);
            float attacker = profile.attackerLightYaw * Mathf.Deg2Rad;
            composite.SetVector("_AttackerLight", new Vector4(Mathf.Sin(attacker) * Mathf.Cos(pitch), Mathf.Sin(pitch), Mathf.Cos(attacker) * Mathf.Cos(pitch), profile.attackerRimWidth));
            // 월드 폭(m) × 이 값 / 시점 깊이 = 버퍼 화소 폭.
            float shade = profile.attackerShadeWidth * camera.projectionMatrix.m11 * .5f * height * factor;
            composite.SetVector("_Polar", new Vector4(profile.attackerShadow, profile.victimShadow, shade, profile.attackerOutline));
            Graphics.Blit(null, large != null ? large : output, composite, 1);
            if (large != null) Graphics.Blit(large, output);
            return output;
        }

        // 무늬 없는 두 톤은 계단이 드러나므로 2배 해상도로 그리고 줄인다.
        static int Factor(ImpactFrameProfile profile) => profile.style >= ImpactFrameStyle.Anime ? 2 : 1;

        void DrawActors(Camera camera, IReadOnlyList<ImpactFrameActor> actors)
        {
            commands.Clear();
            commands.SetRenderTarget(buffer, depth);
            commands.ClearRenderTarget(true, true, Color.clear);
            // SetViewProjectionMatrices가 플랫폼별 투영 보정(뒤집힌 깊이·Y)을 직접 한다. 보정 전 행렬을 넘긴다.
            commands.SetViewProjectionMatrices(camera.worldToCameraMatrix, camera.projectionMatrix);
            int bake = 0;
            foreach (var actor in actors)
            {
                if (actor.Renderers == null) continue;
                if (!roles.TryGetValue(actor.Role, out var block))
                {
                    block = new MaterialPropertyBlock();
                    block.SetFloat(ActorId, (float)actor.Role);
                    roles.Add(actor.Role, block);
                }
                foreach (var renderer in actor.Renderers)
                {
                    if (renderer == null || !renderer.enabled || !renderer.gameObject.activeInHierarchy) continue;
                    Mesh mesh;
                    Matrix4x4 matrix;
                    if (renderer is SkinnedMeshRenderer skinned)
                    {
                        // 현재 포즈를 그대로 굽는다. 캐릭터의 애니메이션·본은 건드리지 않는다.
                        if (skinned.sharedMesh == null) continue;
                        if (bake == baked.Count) baked.Add(new Mesh { name = "임팩트 프레임 포즈", hideFlags = HideFlags.HideAndDontSave });
                        mesh = baked[bake++];
                        // Unity 6000.3 실측: useScale=true 결과는 렌더러 축척을 뺀 로컬 공간이다(축척 26배 모델에서 1/26 크기).
                        // 그래서 렌더러의 로컬→월드 행렬로 그린다.
                        skinned.BakeMesh(mesh, true);
                        matrix = skinned.transform.localToWorldMatrix;
                    }
                    else if (renderer.TryGetComponent<MeshFilter>(out var filter) && filter.sharedMesh != null)
                    {
                        mesh = filter.sharedMesh;
                        matrix = renderer.localToWorldMatrix;
                    }
                    else continue;
                    var materials = renderer.sharedMaterials;
                    for (int i = 0; i < mesh.subMeshCount; i++)
                        commands.DrawMesh(mesh, matrix, Override(i < materials.Length ? materials[i] : null), i, 0, block);
                }
            }
            Graphics.ExecuteCommandBuffer(commands);
        }

        // 컷이 끝난 직후 image 위에 접촉점을 향한 캐릭터 윤곽만 더한다. 윤곽 밖 화소는 image 그대로다.
        // occlusion: 앞을 가리는 술식 본체 버퍼(없으면 null). cameraShift: image에 이미 적용된 카메라 이동·줌·회전.
        public Texture Afterimage(Camera camera, int width, int height, IReadOnlyList<ImpactFrameActor> actors, Vector3 contact, ImpactFrameProfile profile, float strength, Texture image, Texture occlusion, Vector4 cameraShift)
        {
            if (profile == null || strength <= 0 || camera == null || image == null) return image;
            int factor = Factor(profile);
            Prepare(profile, width, height, factor);
            DrawActors(camera, actors);
            var view = camera.WorldToViewportPoint(contact);
            composite.SetTexture("_ActorTex", buffer);
            composite.SetTexture("_BaseTex", image);
            composite.SetTexture("_Occlude", occlusion != null ? occlusion : Texture2D.blackTexture);
            composite.SetVector("_Impact", new Vector4(view.x, view.y, 0, width / (float)height));
            composite.SetVector("_Link", new Vector4(profile.linkWidth * height * factor / 540f, strength, profile.linkReach, occlusion != null ? 1 : 0));
            composite.SetColor("_LinkColor", profile.linkColor);
            composite.SetVector("_Cam", cameraShift);
            Graphics.Blit(null, output, composite, 2);
            return output;
        }

        void Prepare(ImpactFrameProfile profile, int width, int height, int factor)
        {
            var shader = profile.shader != null ? profile.shader : Shader.Find(ShaderName);
            if (shader == null) throw new InvalidOperationException("임팩트 프레임 셰이더를 찾을 수 없습니다.");
            if (composite == null || composite.shader != shader)
            {
                Release(false);
                composite = new Material(shader) { name = "임팩트 프레임 합성", hideFlags = HideFlags.HideAndDontSave };
                fallback = new Material(shader) { name = "임팩트 프레임 기본 재질", hideFlags = HideFlags.HideAndDontSave };
            }
            commands ??= new CommandBuffer { name = "임팩트 프레임 캐릭터 버퍼" };
            if (buffer != null && output.width == width && output.height == height && buffer.width == width * factor) return;
            Release(true);
            buffer = Target("임팩트 프레임 캐릭터", width * factor, height * factor, RenderTextureFormat.ARGBFloat, 0);
            depth = Target("임팩트 프레임 깊이", width * factor, height * factor, RenderTextureFormat.Depth, 24);
            output = Target("임팩트 프레임 결과", width, height, RenderTextureFormat.ARGBHalf, 0);
            if (factor > 1) large = Target("임팩트 프레임 확대 결과", width * factor, height * factor, RenderTextureFormat.ARGBHalf, 0);
            buffer.filterMode = FilterMode.Point;
        }

        static RenderTexture Target(string name, int width, int height, RenderTextureFormat format, int bits)
        {
            var target = new RenderTexture(width, height, bits, format) { name = name, hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
            target.Create();
            return target;
        }

        // 원본 재질의 기본 색·텍스처·알파 클립만 복사한 대리 재질. 원본은 수정하지 않는다.
        Material Override(Material source)
        {
            if (source == null) return fallback;
            if (overrides.TryGetValue(source, out var made)) return made;
            made = new Material(composite.shader) { name = "임팩트 프레임 " + source.name, hideFlags = HideFlags.HideAndDontSave };
            string map = source.HasProperty("_BaseMap") ? "_BaseMap" : source.HasProperty("_MainTex") ? "_MainTex" : null;
            if (map != null && source.GetTexture(map) != null)
            {
                made.SetTexture("_BaseMap", source.GetTexture(map));
                made.SetTextureScale("_BaseMap", source.GetTextureScale(map));
                made.SetTextureOffset("_BaseMap", source.GetTextureOffset(map));
            }
            if (source.HasProperty("_BaseColor")) made.SetColor("_BaseColor", source.GetColor("_BaseColor"));
            else if (source.HasProperty("_Color")) made.SetColor("_BaseColor", source.GetColor("_Color"));
            bool clip = source.HasProperty("_AlphaClip") && source.GetFloat("_AlphaClip") > .5f || source.IsKeywordEnabled("_ALPHATEST_ON");
            made.SetFloat("_AlphaClip", clip ? 1 : 0);
            if (source.HasProperty("_Cutoff")) made.SetFloat("_Cutoff", source.GetFloat("_Cutoff"));
            overrides.Add(source, made);
            return made;
        }

        void Release(bool targetsOnly)
        {
            foreach (var target in new[] { buffer, depth, output, large })
                if (target != null) { target.Release(); Object.DestroyImmediate(target); }
            buffer = depth = output = large = null;
            if (targetsOnly) return;
            foreach (var made in overrides.Values) Object.DestroyImmediate(made);
            overrides.Clear();
            foreach (var mesh in baked) Object.DestroyImmediate(mesh);
            baked.Clear();
            if (composite != null) Object.DestroyImmediate(composite);
            if (fallback != null) Object.DestroyImmediate(fallback);
            composite = fallback = null;
        }

        // 캐릭터 교체 시 이전 캐릭터의 대리 재질과 구운 포즈를 지운다.
        public void ForgetActors()
        {
            foreach (var made in overrides.Values) Object.DestroyImmediate(made);
            overrides.Clear();
            foreach (var mesh in baked) Object.DestroyImmediate(mesh);
            baked.Clear();
        }

        public void Dispose()
        {
            Release(false);
            commands?.Release();
            commands = null;
        }
    }
}
