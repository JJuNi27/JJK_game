using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    internal sealed class BlackFlashMotionAccents : IDisposable
    {
        internal const int Layer = 30;
        const int PuffCount = 14;

        readonly GameObject root;
        readonly GameObject flash;
        readonly Mesh quad;
        readonly ParticleSystem haze;
        readonly ParticleSystemRenderer hazeParticles;
        readonly Mesh hazeMesh;
        readonly GameObject hazeBillboards;
        readonly Material contactMaterial, hazeMaterial, blendMaterial;
        readonly ParticleSystem.Particle[] particles = new ParticleSystem.Particle[PuffCount];
        readonly Vector3[] offsets = new Vector3[PuffCount];
        readonly float[] rolls = new float[PuffCount];
        readonly float[] sizes = new float[PuffCount];
        RenderTexture output;

        public BlackFlashMotionAccents(Transform parent, int seed)
        {
            var shader = Shader.Find("Hidden/JJK/BlackFlashMotionAccent");
            var blend = Shader.Find("Hidden/JJK/BlackFlashMotionAccentBlend");
            if (shader == null || !shader.isSupported || blend == null || !blend.isSupported)
                throw new InvalidOperationException("흑섬 접촉광·연무 셰이더를 불러올 수 없습니다.");

            root = Child(parent, "Motion accents");
            contactMaterial = MakeMaterial(shader, "L1 contact light");
            contactMaterial.SetFloat("_Contact", 1);
            contactMaterial.renderQueue = 3100;
            hazeMaterial = MakeMaterial(shader, "L5 haze");
            blendMaterial = MakeMaterial(blend, "L1/L5 composite");

            quad = new Mesh { name = "Cohesion L1 quad", hideFlags = HideFlags.HideAndDontSave };
            quad.vertices = new[] { new Vector3(-.5f, -.5f, 0), new Vector3(.5f, -.5f, 0),
                new Vector3(.5f, .5f, 0), new Vector3(-.5f, .5f, 0) };
            quad.uv = new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up };
            quad.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            flash = Child(root.transform, "L1 contact");
            flash.AddComponent<MeshFilter>().sharedMesh = quad;
            flash.AddComponent<MeshRenderer>().sharedMaterial = contactMaterial;

            haze = Child(root.transform, "L5 haze").AddComponent<ParticleSystem>();
            haze.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            haze.useAutoRandomSeed = false;
            haze.randomSeed = unchecked((uint)seed);
            var main = haze.main;
            main.playOnAwake = false;
            main.loop = false;
            main.maxParticles = PuffCount;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            var emission = haze.emission;
            emission.enabled = false;
            hazeParticles = haze.GetComponent<ParticleSystemRenderer>();
            hazeParticles.renderMode = ParticleSystemRenderMode.Billboard;
            hazeParticles.sortMode = ParticleSystemSortMode.Distance;
            hazeParticles.sharedMaterial = hazeMaterial;
            hazeParticles.SetActiveVertexStreams(new List<ParticleSystemVertexStream> {
                ParticleSystemVertexStream.Position, ParticleSystemVertexStream.Color, ParticleSystemVertexStream.UV
            });
            hazeParticles.enabled = false;
            haze.Play(false);
            haze.Pause(false);
            hazeMesh = new Mesh { name = "Cohesion L5 billboards", hideFlags = HideFlags.HideAndDontSave };
            hazeMesh.MarkDynamic();
            hazeBillboards = Child(root.transform, "L5 camera billboards");
            hazeBillboards.AddComponent<MeshFilter>().sharedMesh = hazeMesh;
            hazeBillboards.AddComponent<MeshRenderer>().sharedMaterial = hazeMaterial;

            var random = new System.Random(seed);
            for (int i = 0; i < PuffCount; i++)
            {
                offsets[i] = new Vector3(Unit(random), Unit(random), Unit(random));
                rolls[i] = (float)random.NextDouble() * 360;
                sizes[i] = Mathf.Lerp(.58f, 1.14f, (float)random.NextDouble());
            }
        }

        static float Unit(System.Random random) => (float)random.NextDouble() * 2 - 1;

        static GameObject Child(Transform parent, string name)
        {
            var go = new GameObject(name) { hideFlags = HideFlags.HideAndDontSave, layer = Layer };
            go.transform.SetParent(parent, false);
            return go;
        }

        static Material MakeMaterial(Shader shader, string name) =>
            new Material(shader) { name = name, hideFlags = HideFlags.HideAndDontSave };

        public bool Sample(float age, Camera camera, Texture visibility, BlackFlashMotionProfile profile, bool showLight, bool showHaze)
        {
            var light = profile.contact;
            float lightAge = age - light.start;
            float fade = Mathf.Max(.001f, light.fade);
            bool lightAlive = showLight && lightAge >= 0 && lightAge < light.hold + fade && light.intensity > 0;
            flash.SetActive(lightAlive);
            if (lightAlive)
            {
                float size = light.size * BlackFlashMotionMesh.Value(light.sizeCurve, lightAge / (light.hold + fade));
                float fadePhase = Mathf.Clamp01((lightAge - light.hold) / fade);
                float power = light.fadeCurve != null && light.fadeCurve.length > 0
                    ? BlackFlashMotionMesh.Value(light.fadeCurve, fadePhase)
                    : 1 - fadePhase;
                flash.transform.SetPositionAndRotation(Vector3.zero, camera.transform.rotation);
                flash.transform.localScale = new Vector3(size, size, 1);
                contactMaterial.SetColor("_Tint", light.color);
                contactMaterial.SetFloat("_Power", light.intensity * power);
                contactMaterial.SetTexture("_Visibility", visibility);
            }

            var fog = profile.haze;
            float hazeAge = age - fog.start;
            int alive = 0;
            if (showHaze && hazeAge >= 0 && hazeAge < fog.lifetime + BlackFlashHaze.EmissionSpan && fog.opacity > 0)
            {
                for (int i = 0; i < PuffCount; i++)
                {
                    float t = hazeAge - i * BlackFlashHaze.EmissionSpan / (PuffCount - 1);
                    if (t < 0 || t >= fog.lifetime)
                        continue;
                    float phase = t / fog.lifetime;
                    float alpha = Mathf.SmoothStep(0, 1, Mathf.Clamp01(phase * 6)) *
                        (1 - Mathf.SmoothStep(0, 1, phase));
                    var direction = (fog.direction.normalized + offsets[i] * .45f).normalized;
                    var point = fog.offset + Vector3.Scale(fog.spread, offsets[i]) +
                        direction * (fog.speed * t * (1 - .40f * phase));
                    var color = fog.color;
                    color.a *= fog.opacity * alpha;
                    particles[alive++] = new ParticleSystem.Particle {
                        position = point, rotation = rolls[i] + phase * offsets[i].z * 40,
                        startSize = fog.size * sizes[i] * Mathf.Lerp(.52f, 1.32f, phase),
                        startColor = color, startLifetime = fog.lifetime, remainingLifetime = fog.lifetime - t,
                        randomSeed = (uint)(i + 1)
                    };
                }
            }
            // Particle state is authored at the requested instant so seek, replay and angle changes are deterministic.
            haze.SetParticles(particles, alive);
            hazeBillboards.SetActive(alive > 0);
            if (alive > 0)
            {
                // Preview camera rendering does not display the ParticleSystemRenderer in this batch setup.
                hazeParticles.BakeMesh(hazeMesh, camera, ParticleSystemBakeMeshOptions.Default);
                hazeMesh.RecalculateBounds();
                hazeMaterial.SetTexture("_Visibility", visibility);
            }
            return lightAlive || alive > 0;
        }

        public Texture Composite(RenderTexture basis, Texture accents)
        {
            if (output == null || output.width != basis.width || output.height != basis.height)
            {
                Release();
                output = new RenderTexture(basis.width, basis.height, 0, RenderTextureFormat.ARGBHalf) {
                    name = "Cohesion L1/L5 output", hideFlags = HideFlags.HideAndDontSave
                };
                output.Create();
            }
            blendMaterial.SetTexture("_Accents", accents);
            Graphics.Blit(basis, output, blendMaterial);
            return output;
        }

        void Release()
        {
            if (output == null)
                return;
            if (RenderTexture.active == output)
                RenderTexture.active = null;
            output.Release();
            Object.DestroyImmediate(output);
        }

        public void Dispose()
        {
            Release();
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(quad);
            Object.DestroyImmediate(hazeMesh);
            Object.DestroyImmediate(contactMaterial);
            Object.DestroyImmediate(hazeMaterial);
            Object.DestroyImmediate(blendMaterial);
        }
    }
}
