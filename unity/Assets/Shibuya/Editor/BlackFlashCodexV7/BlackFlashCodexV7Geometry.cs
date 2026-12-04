using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
using BlendMode = UnityEngine.Rendering.BlendMode;

namespace JJKGame.Shibuya.EditorTools
{
    internal sealed class BlackFlashCodexV7Geometry : IDisposable
    {
        internal const int InkLayer = 27, LightLayer = 28, WakeLayer = 29;
        const int Sides = 6;

        // Authored turns in strike space. Each stroke changes direction before leaving the impact.
        static readonly Vector3[][] Sweeps =
        {
            new[] { new Vector3(-.78f,-.4f,.14f), new Vector3(-.19f,.13f,0), new Vector3(.72f,-.13f,-.42f),
                new Vector3(1.39f,.04f,-.72f), new Vector3(2.27f,.53f,-1.02f), new Vector3(2.7f,1.40f,-1.09f),
                new Vector3(3.34f,1.23f,-1.52f), new Vector3(4.07f,1.48f,-1.83f) },
            new[] { new Vector3(.43f,-.53f,-.29f), new Vector3(.03f,-.19f,.27f), new Vector3(-.61f,-.02f,.73f),
                new Vector3(-1.17f,.73f,1.09f), new Vector3(-1.68f,1.32f,1.41f), new Vector3(-2.27f,1.25f,1.28f),
                new Vector3(-2.76f,1.84f,1.14f) },
            new[] { new Vector3(-.27f,.36f,-.31f), new Vector3(.48f,.36f,-.04f), new Vector3(1.08f,.02f,.82f),
                new Vector3(.78f,-.35f,1.6f), new Vector3(1.47f,-.39f,2.12f), new Vector3(1.35f,-.77f,2.92f),
                new Vector3(2.07f,-.91f,3.68f) },
            new[] { new Vector3(-.2f,.3f,.16f), new Vector3(.38f,.18f,-.63f), new Vector3(.04f,.78f,-1.12f),
                new Vector3(.42f,1.52f,-1.46f), new Vector3(.03f,1.79f,-2.03f), new Vector3(.45f,2.47f,-2.54f) }
        };
        static readonly Vector2[] SweepTimes =
        {
            new Vector2(.008f,.123f), new Vector2(.038f,.168f),
            new Vector2(.104f,.228f), new Vector2(.149f,.251f)
        };
        static readonly float[] Widths = { .33f, .81f, .42f, 1.02f, .26f, .55f, .09f, .035f };
        static readonly Color LiveRed = new Color(1.33f, .009f, .029f);
        static readonly Color WakeInk = new Color(.069f, .009f, .021f);

        sealed class Surface : IDisposable
        {
            internal readonly Mesh Mesh;
            internal readonly Material Material;
            internal readonly List<Vector3> Vertices = new();
            internal readonly List<Color> Colors = new();
            internal readonly List<Vector2> Uv = new(), Uv2 = new();
            internal readonly List<int> Indices = new();

            internal Surface(Transform parent, string name, int layer, Shader shader)
            {
                var item = new GameObject(name) { layer = layer, hideFlags = HideFlags.HideAndDontSave };
                item.transform.SetParent(parent, false);
                Material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
                Mesh = new Mesh { name = name, hideFlags = HideFlags.HideAndDontSave };
                Mesh.MarkDynamic();
                item.AddComponent<MeshFilter>().sharedMesh = Mesh;
                item.AddComponent<MeshRenderer>().sharedMaterial = Material;
            }

            internal void Clear()
            {
                Vertices.Clear(); Colors.Clear(); Uv.Clear(); Uv2.Clear(); Indices.Clear();
            }

            internal void Upload()
            {
                Mesh.Clear();
                Mesh.SetVertices(Vertices);
                Mesh.SetColors(Colors);
                Mesh.SetUVs(0, Uv);
                Mesh.SetUVs(1, Uv2);
                Mesh.SetTriangles(Indices, 0);
            }

            public void Dispose()
            {
                Object.DestroyImmediate(Mesh);
                Object.DestroyImmediate(Material);
            }
        }

        readonly Surface ink, light, wake;
        readonly Vector3[] path = new Vector3[24], knots = new Vector3[8];
        readonly float[] widths = new float[24];
        readonly BlackFlashCodexV7Profile settings;
        Quaternion strikeRotation;
        Vector3 eye;
        float size;

        internal int InkVertices => ink.Vertices.Count;
        internal int LightVertices => light.Vertices.Count;
        internal int WakeVertices => wake.Vertices.Count;

        internal BlackFlashCodexV7Geometry(BlackFlashCodexV7Profile settings, BlackFlashClaudeV6Profile source, Transform parent)
        {
            this.settings = settings;
            ink = new Surface(parent, "CODEX-V7 먹물 파열", InkLayer, source.maskShader);
            ink.Material.SetFloat("_InkEdge", .29f);
            ink.Material.SetFloat("_InkTip", .13f);
            ink.Material.SetFloat("_InkScale", 15);
            light = new Surface(parent, "CODEX-V7 방전", LightLayer, source.emitShader);
            wake = new Surface(parent, "CODEX-V7 먹물 잔흔", WakeLayer, source.emitShader);
            wake.Material.SetFloat("_Mode", 1);
            wake.Material.SetFloat("_Dst", (float)BlendMode.OneMinusSrcAlpha);
            wake.Material.SetColor("_SmokeGlow", Color.clear);
        }

        internal void SetVisibility(Texture visibility)
        {
            light.Material.SetTexture("_Visibility", visibility);
            wake.Material.SetTexture("_Visibility", visibility);
        }

        internal void Sample(float time, Vector3 cameraPosition, bool white, bool residue, bool airflow)
        {
            eye = cameraPosition;
            size = Mathf.Clamp(settings.scale, .25f, 3);
            Vector3 strike = settings.strike.sqrMagnitude > 1e-6f ? settings.strike.normalized : Vector3.right;
            strikeRotation = Quaternion.FromToRotation(Vector3.right, strike);
            ink.Clear(); light.Clear(); wake.Clear();
            for (int i = 0; i < Sweeps.Length; i++) Sweep(i, time, residue);
            for (int i = 0; i < Mathf.Clamp(settings.localCount, 0, 32); i++) Local(i, time, white);
            if (residue) Residue(time);
            if (airflow) Pressure(time);
            ink.Upload(); light.Upload(); wake.Upload();
        }

        void Sweep(int index, float time, bool residue)
        {
            Vector2 beat = SweepTimes[index];
            float phase = (time - beat.x) / (beat.y - beat.x);
            if (phase < 0 || phase > 1.9f) return;
            int seed = unchecked(settings.seed * 31 + index * 213);
            int knotCount = Sweeps[index].Length;
            int count = (knotCount - 1) * 3 + 1;
            float survive = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.53f, 1, phase));
            float deform = Mathf.Floor(phase * 5.1f);
            var variation = Quaternion.AngleAxis(Signed(seed, 0) * 18, Vector3.right);
            for (int j = 0; j < knotCount; j++)
            {
                Vector3 point = Sweeps[index][j];
                float u = j / (knotCount - 1f);
                // Preserve the turns. Flex the middle while the first bend is still recognizable.
                point += Direction(seed, 20 + j) * (Mathf.Sin(u * Mathf.PI) * (.16f + .08f * deform));
                point += Direction(seed, 53 + j) * (Mathf.Sin(phase * 9 + j) * .15f * u);
                point.y = Mathf.Max(-1.02f, point.y);
                knots[j] = World(variation * point * settings.sweep);
            }
            for (int j = 0; j < count; j++)
            {
                int k = Mathf.Min(j / 3, knotCount - 2);
                float f = j / 3f - k;
                Vector3 p0 = knots[Mathf.Max(0, k - 1)], p1 = knots[k], p2 = knots[k + 1], p3 = knots[Mathf.Min(knotCount - 1, k + 2)];
                Vector3 bend = .5f * ((2 * p1) + f * ((p2 - p0) + f *
                    ((2 * p0 - 5 * p1 + 4 * p2 - p3) + f * (-p0 + 3 * p1 - 3 * p2 + p3))));
                path[j] = Vector3.Lerp(Vector3.Lerp(p1, p2, f), bend, .74f)
                    + Direction(seed, 135 + j) * (Mathf.Sin(f * Mathf.PI) * size * .097f);
                float tooth = j % 3 == 1 ? .58f : j % 3 == 2 ? 1.13f : 1;
                widths[j] = Mathf.Lerp(Widths[k], Widths[k + 1], f) * tooth * (index == 0 ? .37f : .25f) * settings.width * size;
            }
            if (phase < 1)
            {
                float erupt = Mathf.Lerp(.66f, 1, Mathf.SmoothStep(0, 1, phase * 5));
                for (int j = 0; j < count; j++)
                {
                    path[j] *= erupt;
                    widths[j] *= Mathf.Lerp(.32f, 1, survive);
                }
                Volume(count, seed, 3, Mathf.Lerp(.42f, 1, survive));
                // A thin strand pulls away at the inside of one turn as the main stroke frays.
                if (phase > .19f && phase < .86f)
                {
                    float fray = Mathf.Sin(Mathf.InverseLerp(.19f, .86f, phase) * Mathf.PI);
                    Vector3 offset = Direction(seed, 301) * (.15f + .2f * phase) * size;
                    for (int j = 0; j < 6; j++)
                    {
                        int source = 5 + j;
                        path[j] = path[source] + offset * Mathf.Sin(j * .56f) + Direction(seed, 315 + j) * .06f * size;
                        widths[j] = size * .055f * (j == 0 || j == 5 ? .18f : fray);
                    }
                    Volume(6, seed + 419, 4, .72f + fray * .22f);
                }
            }
            if (residue && phase > .73f)
            {
                float ash = Mathf.InverseLerp(.73f, 1.9f, phase);
                for (int i = 2; i < knotCount; i += 2)
                {
                    Vector3 drift = Direction(seed, 76 + i) * (ash * .54f * size);
                    Cloud(knots[i] + drift + Vector3.up * ash * .28f * size,
                        Vector3.Lerp(knots[i - 1], knots[i], .33f) + drift, .29f * size,
                        settings.wake * .68f * (1 - ash), Hash(seed, i + 80));
                }
            }
        }

        void Local(int index, float time, bool white)
        {
            int station = unchecked(settings.seed * 73 + index * 173);
            float start = .012f + Hash(station, 0) * .100f;
            float period = Mathf.Lerp(.064f, .108f, Hash(station, 1));
            float clock = (time - start) / period;
            int generation = Mathf.FloorToInt(clock);
            int limit = index % 7 == 3 ? 5 : index % 3 == 0 ? 4 : 3;
            if (generation < 0 || generation >= limit) return;
            float q = clock - generation;
            float duty = limit == 5 && generation >= 3 ? .35f : Mathf.Lerp(.46f, .81f, Hash(station, 2));
            if (q >= duty) return;
            float phase = q / duty;
            int seed = unchecked(station + 511 * generation);
            float late = Mathf.SmoothStep(0, 1, Mathf.Clamp01((time - .16f) / .26f));
            Vector3 radial = (Direction(station, 7) + Direction(seed, 14) * .45f).normalized;
            var tangent = Vector3.Cross(radial, Direction(station, 8)).normalized;
            if (tangent.sqrMagnitude < .01f) tangent = Vector3.Cross(radial, Vector3.up).normalized;
            var next = Vector3.Cross(radial, tangent);
            float range = settings.radius * Mathf.Lerp(.29f, 1, Hash(station, 9)) * (1 + .15f * late);
            Vector3 center = radial * range + Vector3.right * (.28f + .72f * late);
            float twist = Signed(seed, 10) * 200;
            tangent = Quaternion.AngleAxis(twist, radial) * tangent;
            next = Quaternion.AngleAxis(twist, radial) * next;
            float length = Mathf.Lerp(.33f, 1.36f, Hash(seed, 11)) * (1 - .47f * late);
            if (index % 6 == 2) length *= 1.47f;
            float polarity = Hash(seed, 13) < .5f ? -1 : 1;
            float taper = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.47f, 1, phase));
            int count = 5 + index % 3;
            for (int j = 0; j < count; j++)
            {
                float u = j / (count - 1f);
                float along = (u - .38f) * length;
                float curl = (Signed(seed, 25 + j) * .31f + (u - .44f) * (u - .44f) * 1.48f) * length;
                var p = center + tangent * along + next * (curl + phase * .14f * polarity)
                    + radial * ((u - .38f) * Signed(seed, 14) * .72f + (phase - .5f) * .13f);
                p.y = Mathf.Max(p.y, -.99f);
                path[j] = World(p);
                float notch = j == 0 || j == count - 1 ? .06f : Mathf.Lerp(.31f, 1, Hash(seed, 37 + j));
                widths[j] = notch * size * settings.width * Mathf.Lerp(.058f, .23f, Hash(seed, 48))
                    * Mathf.Lerp(.35f, 1, taper) * (1 - .48f * late);
            }

            bool spark = index % 5 == 1 || (generation > 2 && index % 3 == 0);
            if (!spark) Volume(count, seed, 4, .6f + .4f * taper);
            if (!spark && index % 4 != 0) return;
            if (!spark)
            {
                // At a few bends the red light leaps away from the dark stroke.
                path[0] = path[2] + World(next * .08f);
                path[1] = path[2] + World(next * .28f + tangent * .18f);
                path[2] = path[1] + World(next * .32f - tangent * .09f);
                count = 3;
            }
            float lightGain = Mathf.Lerp(.43f, .85f, taper) * (1 - .52f * late);
            float core = white && phase < .72f && time < .24f ? settings.whiteStrength : 0;
            Ribbon(count, LiveRed * lightGain, core, size * (spark ? .055f : .044f) * settings.width);
        }

        void Pressure(float time)
        {
            // A pair of incomplete pressure fronts moving across the strike plane.
            for (int arc = 0; arc < 2; arc++)
            {
                float phase = (time - .025f - .041f * arc) / (.16f + .032f * arc);
                if (phase <= 0 || phase >= 1) continue;
                float push = 1 - Mathf.Pow(1 - phase, 2.25f);
                float alpha = Mathf.Sin(Mathf.PI * phase) * settings.pressure * (arc == 0 ? .59f : .35f);
                float radius = Mathf.Lerp(.45f, arc == 0 ? 2.59f : 1.87f, push);
                int start = wake.Vertices.Count;
                const int segments = 11;
                for (int j = 0; j <= segments; j++)
                {
                    float u = j / (float)segments;
                    float angle = (arc == 0 ? -.95f : 2.15f) + u * 2.42f;
                    Vector3 side = new Vector3(-.27f * Mathf.Sin(angle), Mathf.Cos(angle), Mathf.Sin(angle) * .8f);
                    for (int k = 0; k < 2; k++)
                    {
                        float width = (.14f + push * .37f) * Mathf.Sin(u * Mathf.PI) * (k * 2 - 1);
                        wake.Vertices.Add(World(Vector3.right * (push * 2.2f - .45f * arc) + side * (radius + width)));
                        wake.Colors.Add(new Color(.71f, .55f, .59f, alpha));
                        wake.Uv.Add(new Vector2(u, k));
                        wake.Uv2.Add(new Vector2(1, 2.28f + arc * .41f));
                    }
                    if (j == segments) continue;
                    int a = start + 2 * j;
                    Quad(wake.Indices, a, a + 1, a + 3, a + 2);
                }
            }
        }

        void Residue(float time)
        {
            for (int i = 0; i < 18; i++)
            {
                int seed = unchecked(settings.seed * 137 + 241 * i);
                float start = .053f + Hash(seed, 0) * .24f;
                float life = .24f + Hash(seed, 1) * .31f;
                float phase = (time - start) / life;
                if (phase <= 0 || phase >= 1) continue;
                float ease = 1 - Mathf.Pow(1 - phase, 2.6f);
                Vector3 direction = Direction(seed, 6);
                direction.y = Mathf.Max(direction.y, -.33f);
                var center = direction * (.45f + settings.radius * Mathf.Lerp(.31f, 1.24f, Hash(seed, 5)) * ease)
                    + Vector3.right * ease * .75f + Vector3.up * phase * .36f;
                float w = Mathf.Lerp(.034f, .15f, Hash(seed, 9)) * (1 - phase);
                if (i % 3 != 0 && phase < .67f)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        path[j] = World(center + direction * (.12f * (j - 1)) + Direction(seed, 22 + j) * .05f);
                        widths[j] = w * (j == 1 ? size : size * .16f);
                    }
                    Volume(3, seed, 5, Mathf.Lerp(1, .35f, phase));
                }
                if (i % 2 == 0)
                {
                    var tail = World(center - direction * (.4f + .8f * phase));
                    Cloud(World(center), tail, size * Mathf.Lerp(.26f, .57f, phase),
                        settings.wake * Mathf.Sin(Mathf.PI * phase) * .58f, Hash(seed, 14));
                }
            }
        }

        void Volume(int count, int seed, int id, float opacity)
        {
            int start = ink.Vertices.Count;
            Vector3 across = Direction(seed, 90);
            for (int j = 0; j < count; j++)
            {
                var tangent = Tangent(j, count);
                across = Vector3.ProjectOnPlane(across, tangent).normalized;
                if (across.sqrMagnitude < .01f)
                    across = Vector3.Cross(tangent, Mathf.Abs(tangent.y) < .9f ? Vector3.up : Vector3.right).normalized;
                var depth = Vector3.Cross(tangent, across);
                for (int k = 0; k < Sides; k++)
                {
                    float angle = k * (Mathf.PI * 2 / Sides);
                    float radius = widths[j] * Mathf.Lerp(.78f, 1.28f, Hash(seed, 100 + j * 13 + k));
                    float x = Mathf.Cos(angle);
                    ink.Vertices.Add(path[j] + radius * (across * x + depth * (Mathf.Sin(angle) * .53f)));
                    ink.Colors.Add(new Color(id / 8f, opacity, .02f + Hash(seed, 99) * .91f, opacity));
                    ink.Uv.Add(new Vector2(j / (count - 1f), Mathf.Abs(x) * .82f));
                    if (j + 1 < count)
                    {
                        int a = start + j * Sides + k;
                        int b = start + j * Sides + (k + 1) % Sides;
                        Quad(ink.Indices, a, b, b + Sides, a + Sides);
                    }
                }
            }
        }

        void Ribbon(int count, Color color, float core, float halfWidth)
        {
            int start = light.Vertices.Count;
            for (int j = 0; j < count; j++)
            {
                Vector3 side = Vector3.Cross(Tangent(j, count), (eye - path[j]).normalized).normalized;
                float width = halfWidth * (j == 0 || j == count - 1 ? .27f : 1);
                for (int sign = -1; sign <= 1; sign++)
                {
                    light.Vertices.Add(path[j] + side * (width * sign));
                    light.Colors.Add(color);
                    light.Uv.Add(new Vector2(sign, core));
                }
                if (j + 1 >= count) continue;
                int a = start + j * 3;
                Quad(light.Indices, a, a + 1, a + 4, a + 3);
                Quad(light.Indices, a + 1, a + 2, a + 5, a + 4);
            }
        }

        void Cloud(Vector3 center, Vector3 tail, float width, float opacity, float seed)
        {
            if (opacity <= .002f) return;
            var view = (eye - center).normalized;
            Vector3 axis = Vector3.ProjectOnPlane(center - tail, view);
            Vector3 forward = (axis + Vector3.up * .001f).normalized;
            Vector3 right = Vector3.Cross(view, forward).normalized * width;
            var vertical = forward * (axis.magnitude * .65f + width);
            var pivot = Vector3.Lerp(tail, center, .61f);
            int start = wake.Vertices.Count;
            for (int i = 0; i < 4; i++)
            {
                int x = i & 1, y = i >> 1;
                wake.Vertices.Add(pivot + right * (2 * x - 1) + vertical * (2 * y - 1));
                wake.Colors.Add(new Color(WakeInk.r, WakeInk.g, WakeInk.b, opacity));
                wake.Uv.Add(new Vector2(x, y));
                wake.Uv2.Add(new Vector2(seed, 0));
            }
            Quad(wake.Indices, start, start + 1, start + 3, start + 2);
        }

        static void Quad(List<int> indices, int a, int b, int c, int d)
        {
            indices.Add(a); indices.Add(b); indices.Add(c);
            indices.Add(a); indices.Add(c); indices.Add(d);
        }

        Vector3 Tangent(int i, int count) =>
            (path[Mathf.Min(count - 1, i + 1)] - path[Mathf.Max(0, i - 1)]).normalized;

        Vector3 World(Vector3 p) => strikeRotation * p * size;

        static float Hash(int seed, int channel)
        {
            unchecked
            {
                uint h = (uint)seed + (uint)channel * 0x9E3779B9u;
                h = (h ^ (h >> 16)) * 0x7feb352du;
                h = (h ^ (h >> 15)) * 0x846ca68bu;
                return ((h ^ (h >> 16)) & 0xFFFFFFu) / 16777216f;
            }
        }

        static float Signed(int seed, int channel) => Hash(seed, channel) * 2 - 1;
        static Vector3 Direction(int seed, int channel)
        {
            float y = Signed(seed, channel * 2), a = Hash(seed, channel * 2 + 1) * Mathf.PI * 2;
            float r = Mathf.Sqrt(1 - y * y);
            return new Vector3(r * Mathf.Cos(a), y, r * Mathf.Sin(a));
        }

        public void Dispose()
        {
            ink.Dispose();
            light.Dispose();
            wake.Dispose();
        }
    }
}
