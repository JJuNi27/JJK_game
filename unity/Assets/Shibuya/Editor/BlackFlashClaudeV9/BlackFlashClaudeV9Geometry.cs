using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
using BlendMode = UnityEngine.Rendering.BlendMode;

namespace JJKGame.Shibuya.EditorTools
{
    internal sealed class BlackFlashClaudeV9Geometry : IDisposable
    {
        internal const int InkLayer = 27, LightLayer = 28, WakeLayer = 29, FlowLayer = 30;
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

        readonly Surface ink, light, wake, flow;
        readonly Vector3[] path = new Vector3[24], knots = new Vector3[8];
        readonly float[] widths = new float[24];
        readonly BlackFlashClaudeV9Profile settings;
        Quaternion strikeRotation;
        Vector3 eye;
        float size;

        internal int InkVertices => ink.Vertices.Count;
        internal int LightVertices => light.Vertices.Count;
        internal int WakeVertices => wake.Vertices.Count;
        internal int FlowVertices => flow.Vertices.Count;

        internal BlackFlashClaudeV9Geometry(BlackFlashClaudeV9Profile settings, BlackFlashClaudeV6Profile source, Shader flowShader, Transform parent)
        {
            this.settings = settings;
            ink = new Surface(parent, "CLAUDE-V9 먹물 파열", InkLayer, source.maskShader);
            ink.Material.SetFloat("_InkEdge", .29f);
            ink.Material.SetFloat("_InkTip", .13f);
            ink.Material.SetFloat("_InkScale", 15);
            light = new Surface(parent, "CLAUDE-V9 방전", LightLayer, source.emitShader);
            wake = new Surface(parent, "CLAUDE-V9 먹물 잔흔", WakeLayer, source.emitShader);
            wake.Material.SetFloat("_Mode", 1);
            wake.Material.SetFloat("_Dst", (float)BlendMode.OneMinusSrcAlpha);
            wake.Material.SetColor("_SmokeGlow", Color.clear);
            flow = new Surface(parent, "CLAUDE-V9 풍압", FlowLayer, flowShader);
        }

        internal void SetVisibility(Texture visibility)
        {
            light.Material.SetTexture("_Visibility", visibility);
            wake.Material.SetTexture("_Visibility", visibility);
            flow.Material.SetTexture("_Visibility", visibility);
            flow.Material.SetColor("_FlowColor", settings.flowColor);
        }

        internal void Sample(float time, Vector3 cameraPosition, bool white, bool residue, bool airflow)
        {
            eye = cameraPosition;
            size = Mathf.Clamp(settings.scale, .25f, 3) * settings.bodyScale;
            Vector3 strike = settings.strike.sqrMagnitude > 1e-6f ? settings.strike.normalized : Vector3.right;
            strikeRotation = Quaternion.FromToRotation(Vector3.right, strike);
            ink.Clear(); light.Clear(); wake.Clear(); flow.Clear();
            for (int i = 0; i < Sweeps.Length; i++) Sweep(i, time, residue);
            if (settings.featDensity)
                for (int i = 0; i < Mathf.Clamp(settings.mediumCount, 0, 28); i++) Medium(i, time);
            int locals = settings.featDensity ? settings.crackleCount : settings.localCount;
            for (int i = 0; i < Mathf.Clamp(locals, 0, 32); i++) Local(i, time, white);
            if (residue) { Residue(time); Drops(time); Mass(time); }
            if (airflow) { if (settings.featAir) Flow(time); else Arcs(time); }
            ink.Upload(); light.Upload(); wake.Upload(); flow.Upload();
        }

        // 풍압만 보기: 검은 본체와 발광을 비우고 풍압만 남긴다.
        internal void HideInk()
        {
            ink.Clear(); light.Clear();
            ink.Upload(); light.Upload();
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
            // 늦은 두 획은 풍압이 커지는 구간에 일찍 깎여 조각난다. 끝까지 온전하면 각진 틀처럼 굳어 보인다.
            if (settings.featDensity && index >= 2) survive = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.22f, .8f, phase));
            float deform = Mathf.Floor(phase * 5.1f);
            var variation = Quaternion.AngleAxis(Signed(seed, 0) * 18, Vector3.right);
            for (int j = 0; j < knotCount; j++)
            {
                Vector3 point = Sweeps[index][j];
                float u = j / (knotCount - 1f);
                // Preserve the turns. Flex the middle while the first bend is still recognizable.
                point += Direction(seed, 20 + j) * (Mathf.Sin(u * Mathf.PI) * (.16f + .08f * deform));
                point += Direction(seed, 53 + j) * (Mathf.Sin(phase * 9 + j) * .15f * u);
                // 마지막 획의 곧은 끝은 긴 막대로 읽혀 짧게 줄인다.
                if (settings.featDensity && index == 3 && j >= 4) point = Vector3.Lerp(point, Sweeps[3][3], .5f);
                point.y = Mathf.Max(-1.02f, point.y);
                // 큰 획도 풍압 앞면이 지나간 부분부터 밀려 흐트러진다.
                knots[j] = World(Push(variation * point * (settings.sweep * settings.bodyReach), time));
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
                widths[j] = Mathf.Lerp(Widths[k], Widths[k + 1], f) * tooth * (index == 0 ? .37f : .25f) * settings.width * size
                    * (settings.featDensity && index >= 2 ? .74f : 1);   // 늦은 두 획이 겹쳐 검은 덩어리가 되지 않게
            }
            if (phase < 1)
            {
                float erupt = Mathf.Lerp(.66f, 1, Mathf.SmoothStep(0, 1, phase * 5));
                for (int j = 0; j < count; j++)
                {
                    path[j] *= erupt;
                    widths[j] *= Mathf.Lerp(.32f, 1, survive);
                }
                Volume(count, seed, 3, Mathf.Lerp(settings.featDensity && index >= 2 ? .25f : .42f, 1, survive));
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
            if (settings.featDensity) period /= Mathf.Max(.25f, settings.crackleSpeed);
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
            if (settings.featDensity && settings.mediumCount > 0 && index % 5 < 3)
            {
                // 파지직 대부분은 중형 파열 둘레에서 튄다.
                center = MediumDirection(index % settings.mediumCount, Mathf.Min(generation, 1)) * Mathf.Lerp(.9f, 3f, Hash(seed, 17)) + Direction(seed, 18) * .45f;
            }
            center = Push(center, time);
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

            bool spark = settings.featDensity ? index % 9 == 1 : index % 5 == 1 || (generation > 2 && index % 3 == 0);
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

        // ── V8 풍압 (풍압 단계를 끌 때) ──
        // 풍압 호: CODEX-V7의 미완성 압력 전선 두 개를 넓히고, 적색이 빠지는 시점에 두 번째 파도를 더한다.
        void Arcs(float time)
        {
            // 카메라를 향한 면의 부분 고리. 타격 방향 평면에 두면 도로·측면 구도에서 고리가 옆면(갈고리)으로 보인다.
            int count = Mathf.Clamp(settings.arcCount, 0, 6);
            for (int arc = 0; arc < count; arc++)
            {
                bool late = arc >= 2;
                int seed = unchecked(settings.seed * 59 + arc * 401);
                float start = late ? .165f + .045f * (arc - 2) : .025f + .041f * arc;
                float duration = late ? .2f + .03f * (arc - 2) : .16f + .032f * arc;
                float phase = (time - start) / duration;
                if (phase <= 0 || phase >= 1) continue;
                float push = 1 - Mathf.Pow(1 - phase, 2.25f);
                float alpha = Mathf.Pow(Mathf.Sin(Mathf.PI * phase), .8f) * settings.arcStrength * (late ? .5f : arc == 0 ? .62f : .42f);
                float reach = (late ? 2.6f - .35f * (arc - 2) : arc == 0 ? 1.9f : 1.5f) * settings.arcReach;
                float radius = Mathf.Lerp(.45f, reach, push) * size;
                float span = Mathf.Lerp(1.6f, 2.4f, Hash(seed, 1));
                // 위쪽 반원 위주: 아래쪽은 바닥에 가려진다.
                float from = Mathf.Lerp(-.8f, 1.5f, Hash(seed, 2));
                Vector3 center = World(Vector3.right * (push * (late ? 1.5f : .6f) + Signed(seed, 4) * .35f) + Vector3.up * (.25f + Signed(seed, 5) * .2f));
                Vector3 view = (eye - center).normalized;
                Vector3 right = Vector3.Cross(view, Vector3.up);
                right = right.sqrMagnitude > 1e-4f ? right.normalized : Vector3.right;
                Vector3 upward = Vector3.Cross(right, view);
                float squash = Mathf.Lerp(.72f, .95f, Hash(seed, 3));
                // 호마다 타격 방향으로 기울여 동심원 아치가 되지 않게 한다.
                Vector3 lean = World(Vector3.right).normalized * Signed(seed, 6) * .45f;
                int first = wake.Vertices.Count;
                const int segments = 18;
                for (int j = 0; j <= segments; j++)
                {
                    float u = j / (float)segments;
                    float angle = from + u * span;
                    Vector3 side = right * Mathf.Cos(angle) + (upward + lean) * (Mathf.Sin(angle) * squash);
                    float gap = Hash(seed, 40 + j) < .2f ? .12f : 1;
                    float ragged = Mathf.Lerp(.7f, 1.15f, Hash(seed, 10 + j));
                    for (int k = 0; k < 2; k++)
                    {
                        float w = (.06f + push * (late ? .2f : .15f)) * size * Mathf.Sin(u * Mathf.PI) * ragged * (k * 2 - 1);
                        wake.Vertices.Add(center + side * (radius + w));
                        wake.Colors.Add(new Color(settings.arcColor.r, settings.arcColor.g, settings.arcColor.b, alpha * gap));
                        wake.Uv.Add(new Vector2(u, k));
                        wake.Uv2.Add(new Vector2(1, 2.28f + arc * .41f));
                    }
                    if (j == segments) continue;
                    int a = first + 2 * j;
                    Quad(wake.Indices, a, a + 1, a + 3, a + 2);
                }
            }
        }

        // 먹물 방울: 정점 동안 타격점과 큰 획 주변에서 튀어 나가 감속·낙하하며 작아진다. 시간의 해석식이라 역재생도 같다.
        void Drops(float time)
        {
            int count = Mathf.Clamp(settings.dropCount, 0, 120);
            float unit = Mathf.Max(.25f, size);
            for (int i = 0; i < count; i++)
            {
                int seed = unchecked(settings.seed * 331 + i * 977);
                float spawn = Mathf.Lerp(settings.dropSpawnStart, settings.dropSpawnEnd, Mathf.Pow(Hash(seed, 0), 1.4f));
                float life = Mathf.Lerp(settings.dropLifeMin, settings.dropLifeMax, Hash(seed, 1)) * settings.residueLife;
                if (settings.featAir) life *= Mathf.Lerp(.4f, 1, Hash(seed, 8));
                float age = time - spawn;
                if (age < 0 || age > life) continue;
                Vector3 dir = (Direction(seed, 2) + Vector3.right * .55f).normalized;
                dir.y = Mathf.Max(dir.y, -.12f);
                dir.Normalize();
                Vector3 origin = Direction(seed, 3) * (settings.radius * .3f * Hash(seed, 4));
                if (i % 3 == 0)
                {
                    // 일부는 큰 획의 꺾임에서 떨어져 나온다.
                    int stroke = i % Sweeps.Length, knot = 1 + (i / 3) % (Sweeps[stroke].Length - 1);
                    origin = Sweeps[stroke][knot] * (settings.sweep * settings.bodyReach * .8f);
                }
                float speed = Mathf.Lerp(settings.dropSpeedMin, settings.dropSpeedMax, Mathf.Pow(Hash(seed, 5), .7f)) / unit;
                float k = Mathf.Max(.01f, settings.dropDrag), g = settings.dropGravity / unit;
                float fade = Mathf.Exp(-k * age);
                Vector3 pos = origin + dir * (speed * (1 - fade) / k) + Vector3.down * (.5f * g * age * age);
                Vector3 vel = dir * (speed * fade) + Vector3.down * (g * age);
                pos.y = Mathf.Max(pos.y, -1.0f);
                if (settings.featAir)
                {
                    Vector3 moved = Push(pos, time, seed);
                    vel += (moved - Push(pos, time - .008f, seed)) / .008f;
                    pos = moved;
                }
                float q = age / life;
                float r = Mathf.Lerp(settings.dropSizeMin, settings.dropSizeMax, Mathf.Pow(Hash(seed, 6), 2.2f)) / unit
                    * Mathf.SmoothStep(0, 1, age / .025f) * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.55f, 1, q)));
                if (r <= .002f) continue;
                Vector3 along = vel.sqrMagnitude > 1e-4f ? vel.normalized : dir;
                float length = r * (1 + settings.dropStretch * Mathf.Min(vel.magnitude * unit, 12) * .35f + (settings.featAir ? 1.5f * Hash(seed, 9) : 0));
                path[0] = World(pos - along * length);
                path[1] = World(pos);
                path[2] = World(pos + along * (r * .55f));
                widths[0] = r * size * .32f;
                widths[1] = r * size;
                widths[2] = r * size * .6f;
                Volume(3, seed, 5, 1);
            }
        }

        // 중심 먹물 덩어리: 타격점의 어두운 몸체가 타격 방향으로 밀리며 퍼진다. 붉은 후광은 덩어리 뒤로 가려진다.
        void Mass(float time)
        {
            int count = Mathf.Clamp(settings.massCount, 0, 12);
            for (int i = 0; i < count; i++)
            {
                int seed = unchecked(settings.seed * 191 + i * 613);
                float start = settings.massStart + Hash(seed, 0) * .07f;
                float end = settings.massEnd * Mathf.Lerp(.72f, 1, Hash(seed, 1));
                float phase = (time - start) / Mathf.Max(.05f, end - start);
                if (phase <= 0 || phase >= 1) continue;
                float ease = 1 - Mathf.Pow(1 - phase, 2.4f);
                Vector3 offset = Direction(seed, 2) * (.25f + .45f * Hash(seed, 3));
                offset.y = Mathf.Abs(offset.y) * .6f;
                Vector3 center = offset * (.4f + .6f * ease) + Vector3.right * (.15f + .85f * ease) + Vector3.up * (.12f * ease);
                float width = Mathf.Lerp(settings.massSizeStart, settings.massSizeEnd, ease) * Mathf.Lerp(.65f, 1.1f, Hash(seed, 4));
                float alpha = settings.massOpacity * Mathf.SmoothStep(0, 1, phase / .12f) * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.45f, 1, phase)));
                center = Push(center, time, seed);
                Cloud(World(center), World(center - (Vector3.right * .7f + offset * .4f)), width * size, alpha, Hash(seed, 5));
            }
        }

        void Residue(float time)
        {
            for (int i = 0; i < 18; i++)
            {
                int seed = unchecked(settings.seed * 137 + 241 * i);
                float stretch = settings.residueLife;
                float start = .053f + Hash(seed, 0) * .24f;
                float life = (.24f + Hash(seed, 1) * .31f) * stretch;
                float phase = (time - start) / life;
                if (phase <= 0 || phase >= 1) continue;
                float ease = 1 - Mathf.Pow(1 - phase, 2.6f);
                Vector3 direction = Direction(seed, 6);
                direction.y = Mathf.Max(direction.y, -.33f);
                var center = direction * (.45f + settings.radius * Mathf.Lerp(.31f, 1.24f, Hash(seed, 5)) * ease)
                    + Vector3.right * ease * .75f + Vector3.up * phase * .36f;
                center = Push(center, time, seed);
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

        // ── CLAUDE-V9 ──
        // 한 번의 타격 데이터: 파열의 방향·시각이 풍압의 방향·시각이 되고, 풍압 앞면의 도달 시각이 파편이 밀리는 시각이 된다.
        internal float Front(float time) =>
            settings.flowReach * (1 - Mathf.Exp(-Mathf.Max(0, time - settings.flowStart) / Mathf.Max(.01f, settings.flowTau)));

        // 타격 공간의 점이 풍압에 밀린 위치. 앞면이 닿기 전에는 움직이지 않는다.
        Vector3 Push(Vector3 p, float time, int seed = 0)
        {
            if (!settings.featAir || settings.flowPush <= 0) return p;
            float reach = Mathf.Max(.5f, settings.flowReach) / Mathf.Max(.25f, size), distance = p.magnitude;
            float near = 1 - Mathf.Min(.96f, distance / reach);
            float since = time - (settings.flowStart - Mathf.Max(.01f, settings.flowTau) * Mathf.Log(near));
            if (since <= 0) return p;
            Vector3 direction = (p / Mathf.Max(.25f, distance) + Vector3.right * settings.flowForward + Vector3.up * .15f).normalized;
            float share = 1;
            if (seed != 0)
            {
                // 파편마다 무게가 달라 한 덩어리로 이동하지 않는다.
                share = Mathf.Lerp(.35f, 1.9f, Hash(seed, 61));
                direction = (direction + Direction(seed, 62) * .65f).normalized;
            }
            p += direction * (share * settings.flowPush / Mathf.Max(.25f, size) * Mathf.Sqrt(near) * (1 - Mathf.Exp(-since * 8)));
            return Ground(p);
        }

        static Vector3 Ground(Vector3 p) { p.y = Mathf.Max(p.y, -1.0f); return p; }

        int MediumStation(int index) => unchecked(settings.seed * 419 + index * 307);
        float MediumStart(int index) => .016f + .078f * Mathf.Pow(Hash(MediumStation(index), 0), 1.25f);

        // 화면에 보이는 위·옆 방향에 몰리고, 고른 방사형이 되지 않도록 세 무리로 치우친 방향.
        Vector3 MediumDirection(int index, int generation)
        {
            int station = unchecked(MediumStation(index) + generation * 877);
            float lane = index % 3 == 0 ? 38 : index % 3 == 1 ? 118 : 188;
            float angle = (lane + Signed(station, 3) * 46 + generation * Signed(station, 4) * 30) * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), Signed(station, 5) * .85f).normalized;
        }

        Vector3 SweepPoint(int index, float u)
        {
            float at = Mathf.Clamp01(u) * (Sweeps[index].Length - 1);
            int k = Mathf.Min((int)at, Sweeps[index].Length - 2);
            return Vector3.Lerp(Sweeps[index][k], Sweeps[index][k + 1], at - k) * (settings.sweep * settings.bodyReach);
        }

        // 중형 파열: 쐐기(타격점 쪽이 가늘고 바깥이 두꺼운 붓), 휜 붓, 큰 획을 잇는 균열. 세대마다 자리를 바꿔 다시 점화한다.
        void Medium(int index, float time)
        {
            int station = MediumStation(index);
            float period = Mathf.Lerp(.052f, .088f, Hash(station, 1)) * settings.mediumLife;
            float clock = (time - MediumStart(index)) / period;
            int generation = Mathf.FloorToInt(clock), limit = index % 4 == 1 ? 3 : 2;
            if (generation < 0 || generation >= limit) return;
            float phase = (clock - generation) / Mathf.Lerp(.74f, .97f, Hash(station, 2));
            if (phase >= 1) return;
            int seed = unchecked(station + generation * 877);
            float late = Mathf.Clamp01((time - .12f) / .14f);
            float pop = Mathf.Lerp(.62f, 1, Mathf.SmoothStep(0, 1, phase * 5));
            float survive = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.52f, 1, phase));
            float length = Mathf.Lerp(.9f, 2.4f, Mathf.Pow(Hash(seed, 6), 1.3f)) * settings.mediumLength * (1 - .4f * late);
            Vector3 direction = MediumDirection(index, generation);
            Vector3 side = Vector3.Cross(direction, Direction(seed, 7)).normalized, other = Vector3.Cross(direction, side);
            if (Hash(seed, 8) < settings.bridgeRatio)
            {
                // 두 큰 획 사이를 잇는 균열. 큰 파열이 따로 떨어진 선이 아니라 한 덩어리의 균열로 읽히게 한다.
                int from = time < .1f ? index % 2 : 1 + index % 3, to = (from + 1 + index % 2) % Sweeps.Length;
                Vector3 a = SweepPoint(from, Mathf.Lerp(.25f, .75f, Hash(seed, 9)));
                Vector3 b = Vector3.Lerp(SweepPoint(to, Mathf.Lerp(.3f, .8f, Hash(seed, 10))), direction * (1.2f + length * .6f), .45f);
                for (int j = 0; j < 9; j++)
                {
                    float u = j / 8f, bow = Mathf.Sin(u * Mathf.PI);
                    Vector3 p = Vector3.Lerp(a, b, u) + Direction(seed, 20 + j) * (.24f * bow) + direction * (bow * (.35f + .2f * phase));
                    path[j] = World(Push(Ground(p), time));
                    widths[j] = size * settings.width * settings.mediumWidth * Mathf.Lerp(.03f, .085f, Hash(seed, 40 + j)) * Mathf.Lerp(.25f, 1, bow) * Mathf.Lerp(.45f, 1, survive);
                }
                Volume(9, seed, 4, Mathf.Lerp(.5f, 1, survive));
                return;
            }
            bool hook = Hash(seed, 11) < .25f;
            float root = Mathf.Lerp(.4f, hook ? 2f : 1.7f, Hash(seed, 12)) + phase * .34f;
            float kink = Signed(seed, 13) * .34f, curl = Signed(seed, 14);
            float thick = Mathf.Lerp(.12f, .44f, Mathf.Pow(Hash(seed, 15), 1.8f)) * (1 - .4f * late);
            int count = hook ? 6 : 5;
            for (int j = 0; j < count; j++)
            {
                float u = j / (count - 1f);
                Vector3 p = direction * (root + length * u * pop);
                // 한 번 크게 꺾이고 좌우로 각지게 어긋나는 붓. 휜 붓은 바깥으로 갈수록 말린다.
                p += side * (length * (hook ? curl * .62f * u * u : kink * (u < .45f ? u / .45f : 1 - (u - .45f) * 1.2f)));
                p += (side * ((j % 2 == 0 ? -1 : 1) * Mathf.Lerp(.25f, 1, Hash(seed, 20 + j))) + other * Signed(seed, 30 + j)) * ((hook ? .06f : .095f) * length);
                path[j] = World(Push(Ground(p), time));
                float shape = hook ? Mathf.Sin(Mathf.Lerp(.12f, .96f, u) * Mathf.PI) : Mathf.Lerp(.1f, 1, Mathf.Pow(u, .85f)) * (u > .9f ? .62f : 1);
                widths[j] = size * settings.width * settings.mediumWidth * thick * shape * Mathf.Lerp(.5f, 1.2f, Hash(seed, 40 + j)) * Mathf.Lerp(.3f, 1, survive);
            }
            // 처음부터 조금 깎여 있어 타격점에서 자란 가지가 아니라 튀어나온 붓 조각으로 보인다.
            Volume(count, seed, 3, Mathf.Lerp(.4f, .86f, survive));
        }

        // 풍압: 각 파열이 지나간 방향으로 공기가 밀려 나간다. 넓고 부드러운 결이 주가 되고 가는 속도선은 그 안의 일부다.
        void Flow(float time)
        {
            float unit = Mathf.Max(.25f, size), tau = Mathf.Max(.01f, settings.flowTau);
            int events = Sweeps.Length + (settings.featDensity ? Mathf.Clamp(settings.mediumCount, 0, 28) : 0);
            const int plumes = 72, lines = 18;
            for (int n = 0; n < plumes + lines; n++)
            {
                bool line = n >= plumes;
                int seed = unchecked(settings.seed * 523 + n * 761), source = line ? n * 5 % events : n % events;
                float born;
                Vector3 direction;
                if (source < Sweeps.Length)
                {
                    born = SweepTimes[source].x;
                    direction = Vector3.Slerp(Sweeps[source][2].normalized, Sweeps[source][Sweeps[source].Length - 1].normalized, Hash(seed, 1));
                }
                else
                {
                    born = MediumStart(source - Sweeps.Length);
                    direction = MediumDirection(source - Sweeps.Length, 0);
                }
                born = Mathf.Max(settings.flowStart, born + .012f) + Hash(seed, 2) * (line ? .05f : .085f);
                float life = line ? Mathf.Lerp(.07f, .13f, Hash(seed, 3)) : Mathf.Lerp(.13f, .25f, Hash(seed, 3));
                float phase = (time - born) / life;
                if (phase <= 0 || phase >= 1) continue;
                direction = (direction + Vector3.right * settings.flowForward + Direction(seed, 4) * (line ? .25f : .55f)).normalized;
                direction.y = Mathf.Max(direction.y, -.2f);
                float reach = settings.flowReach / unit * Mathf.Lerp(line ? .7f : .4f, line ? 1.25f : .95f, Hash(seed, 5));
                float speed = Mathf.Exp(-(time - born) / tau), ease = 1 - speed;
                Vector3 center = World(direction * (.35f + reach * ease)), along = World(direction).normalized;
                float fade = Mathf.SmoothStep(0, 1, phase / .16f) * Mathf.Pow(1 - phase, 1.15f);
                if (line)
                    Streak(center, along, size * Mathf.Lerp(.5f, 1.5f, Hash(seed, 6)) * (.3f + speed), size * Mathf.Lerp(.018f, .05f, Hash(seed, 7)),
                        fade * settings.lineStrength, phase, seed, 2);
                else
                    Streak(center, along, size * (.8f + 1.2f * speed + .6f * ease), size * Mathf.Lerp(.42f, 1.35f, ease) * Mathf.Lerp(.6f, 1.15f, Hash(seed, 7)),
                        fade * settings.flowStrength * Mathf.Lerp(.24f, .56f, Hash(seed, 8)), phase, seed, 0);
            }

            // 타격 뒤편 압력광: 정점에는 파열 뒤의 좁은 빛이고, 파열이 빠지면서 넓어져 풍압으로 이어받는다.
            float glare = Mathf.InverseLerp(settings.flowStart - .012f, .31f, time);
            if (settings.glareStrength <= 0 || glare <= 0 || glare >= 1) return;
            float open = 1 - Mathf.Pow(1 - glare, 1.8f);
            float strength = Mathf.SmoothStep(0, 1, glare / .1f) * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.5f, 1, glare)));
            Vector3 middle = World(Vector3.right * Mathf.Lerp(.3f, 1.5f, open) + Vector3.up * Mathf.Lerp(.1f, .4f, open));
            Vector3 view = (eye - middle).normalized, flat = Vector3.ProjectOnPlane(World(Vector3.right).normalized, view);
            Vector3 axis = flat.sqrMagnitude > .01f ? Vector3.Cross(view, flat).normalized : Vector3.up;
            float tall = size * Mathf.Lerp(.9f, 2.8f, open), thin = Mathf.Lerp(tall * .85f, size * Mathf.Lerp(.5f, 1.5f, open), flat.magnitude);
            Billboard(middle, axis * tall, Vector3.Cross(axis, view).normalized * thin, strength * settings.glareStrength, glare, settings.seed, 1);
        }

        void Streak(Vector3 center, Vector3 direction, float length, float width, float alpha, float phase, int seed, int mode)
        {
            Vector3 view = (eye - center).normalized, flat = Vector3.ProjectOnPlane(direction, view);
            float facing = flat.magnitude;
            Vector3 axis = facing > .05f ? flat / facing : Vector3.ProjectOnPlane(Vector3.up, view).normalized;
            // 보는 방향으로 날아오는 결은 짧고 옅은 덩어리가 된다.
            Billboard(center, axis * Mathf.Lerp(width, length, facing), Vector3.Cross(axis, view).normalized * width, alpha * Mathf.Lerp(.45f, 1, facing), phase, seed, mode);
        }

        void Billboard(Vector3 center, Vector3 up, Vector3 right, float alpha, float phase, int seed, int mode)
        {
            if (alpha <= .003f) return;
            int start = flow.Vertices.Count;
            for (int i = 0; i < 4; i++)
            {
                int x = i & 1, y = i >> 1;
                flow.Vertices.Add(center + right * (2 * x - 1) + up * (2 * y - 1));
                flow.Colors.Add(new Color(phase, 0, 0, alpha));
                flow.Uv.Add(new Vector2(x, y));
                flow.Uv2.Add(new Vector2(Hash(seed, 10) * 37, mode));
            }
            Quad(flow.Indices, start, start + 1, start + 3, start + 2);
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
            flow.Dispose();
        }
    }
}
