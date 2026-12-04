using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    // V10 프리뷰(지연·미세 주력·V9 외형)를 그대로 쓰고 원인별 차이만 얹는다.
    internal sealed class BlackFlashClaudeV11Preview : IDisposable
    {
        readonly BlackFlashClaudeV11Profile profile;
        readonly BlackFlashClaudeV10Profile clock;
        readonly BlackFlashClaudeV10Preview inner;
        readonly BlackFlashClaudeV11Core core;
        readonly bool hold;
        bool disposed;

        internal V10Timeline Line => inner.Line;
        internal BlackFlashV9TimingPreview View => inner.View;
        internal BlackFlashClaudeV10Profile Sound => clock;
        internal int CoreVertices => core?.Vertices ?? 0;

        internal BlackFlashClaudeV11Preview(BlackFlashClaudeV11Profile profile, V11Candidate candidate)
        {
            this.profile = profile;
            bool custom = candidate == V11Candidate.Custom, mix = candidate == V11Candidate.Mix;
            bool fill = custom ? profile.fill : mix || candidate == V11Candidate.Fill;
            bool fewer = custom ? profile.fewer : mix || candidate == V11Candidate.Fewer;
            hold = custom ? profile.hold : mix || candidate == V11Candidate.Hold;
            clock = Object.Instantiate(BlackFlashClaudeV10Profile.Load());
            clock.hideFlags = HideFlags.HideAndDontSave;
            clock.delay = profile.delay;
            clock.linkRelease = true;
            clock.releaseOffset = 0;
            clock.cameraShock = 1;
            clock.tail = false;
            clock.foreshadow = profile.foreshadow;
            clock.foreshadowStart = profile.foreshadowStart;
            clock.foreshadowQuiet = profile.foreshadowQuiet;
            clock.foreshadowSize = profile.foreshadowSize;
            clock.foreshadowGap = profile.foreshadowGap;
            try
            {
                inner = new BlackFlashClaudeV10Preview(clock, V10Candidate.Custom, false);
                if (fewer)
                {
                    var look = inner.View.Settings;   // 이 프리뷰만 쓰는 복제본
                    look.crackleCount = profile.crackleCount;
                    // 중형 파열 수는 V9 풍압의 방향 배분도 바꾸므로 여기서 건드리지 않는다.
                    look.dropCount = profile.dropCount;
                }
                if (!fill) return;
                var root = Resources.FindObjectsOfTypeAll<GameObject>().Single(g => g.name == "V9 Timing 검수").transform;
                core = new BlackFlashClaudeV11Core(root, BlackFlashClaudeV6Profile.Load().maskShader);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        // 표시 시계: 정점에서 화면만 잠시 느려진다. 소리·모의 데미지는 원래 시각을 쓴다.
        internal float Shown(float time)
        {
            float at = Line.Explosion(0) + profile.holdAt;
            if (!hold || time <= at) return time;
            float length = profile.holdLength, creep = profile.holdCreep;
            return time < at + length ? at + (time - at) * creep : time - length * (1 - creep);
        }

        internal Texture Render(Rect rect, float time, float yaw, float pitch, float close = 1)
        {
            float shown = Shown(time);
            if (core != null)
            {
                var contact = Line.motion.contacts[0];
                // 프리뷰 카메라 위치로 조금 당겨 맞은 몸이 중심 덩어리를 가리지 않게 한다. 화면 위치는 그대로다.
                Vector3 eye = contact.point + Vector3.right * .22f + Quaternion.Euler(pitch, yaw, 0) * Vector3.back * BlackFlashClaudeV10Preview.CameraDistance;
                contact.point += (eye - contact.point).normalized * profile.fillForward;
                core.Sample(contact, shown - Line.Explosion(0), profile);
            }
            return inner.Render(rect, shown, yaw, pitch, close);
        }

        internal Vector2 ScreenPoint(Vector3 point, float aspect, float yaw, float pitch, float close) => inner.ScreenPoint(point, aspect, yaw, pitch, close);

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            core?.Dispose();
            inner?.Dispose();
            if (clock != null) Object.DestroyImmediate(clock);
        }
    }

    // 타격점을 관통하는 획과 중심 덩어리. 획은 중심에서 좁고 바깥에서 넓으며 끝이 갈라진다.
    // 좁은 틈은 V9 합성의 적색 칠로 메워져 검붉은 한 덩어리가 된다. 같은 실루엣을 drawingTime 동안 붙잡는다.
    internal sealed class BlackFlashClaudeV11Core : IDisposable
    {
        // 타격 방향 x, 위 y, 옆 z. 어느 시점에서도 좌우·상하 대칭의 별이 되지 않도록 무게를 치우쳤다.
        static readonly (Vector3 to, float length, float width)[] Strokes =
        {
            (new Vector3(.48f, .83f, .3f), 2.55f, .30f), (new Vector3(-.82f, .5f, -.28f), 2.05f, .25f),
            (new Vector3(.93f, .12f, -.35f), 2.7f, .26f), (new Vector3(-.3f, -.52f, .8f), 1.7f, .24f),
            (new Vector3(.25f, .55f, -.8f), 2.2f, .27f), (new Vector3(.62f, -.42f, .66f), 1.85f, .2f),
            (new Vector3(-.25f, .95f, .1f), 1.6f, .2f), (new Vector3(-.75f, -.2f, -.62f), 1.75f, .22f),
            (new Vector3(.05f, .35f, .93f), 2.1f, .22f), (new Vector3(.7f, .55f, -.45f), 1.5f, .17f),
            (new Vector3(-.6f, .25f, .75f), 1.5f, .18f), (new Vector3(.2f, -.6f, -.75f), 1.4f, .18f)
        };
        const int Sides = 6, Points = 7;
        readonly GameObject item;
        readonly Mesh mesh;
        readonly Material ink;
        readonly List<Vector3> vertices = new();
        readonly List<Color> colors = new();
        readonly List<Vector2> uv = new();
        readonly List<int> triangles = new();
        readonly Vector3[] path = new Vector3[Points];
        readonly float[] widths = new float[Points];
        internal int Vertices => vertices.Count;

        internal BlackFlashClaudeV11Core(Transform parent, Shader shader)
        {
            item = new GameObject("CLAUDE-V11 중심 채움") { layer = BlackFlashClaudeV9Geometry.InkLayer, hideFlags = HideFlags.HideAndDontSave };
            item.transform.SetParent(parent, false);
            mesh = new Mesh { name = "CLAUDE-V11 중심 채움", hideFlags = HideFlags.HideAndDontSave };
            mesh.MarkDynamic();
            ink = new Material(shader) { name = "CLAUDE-V11 중심 채움", hideFlags = HideFlags.HideAndDontSave };
            ink.SetFloat("_InkEdge", .34f);
            ink.SetFloat("_InkTip", .34f);
            ink.SetFloat("_InkScale", 11);
            item.AddComponent<MeshFilter>().sharedMesh = mesh;
            item.AddComponent<MeshRenderer>().sharedMaterial = ink;
        }

        internal void Sample(V9TimingContact contact, float age, BlackFlashClaudeV11Profile p)
        {
            vertices.Clear(); colors.Clear(); uv.Clear(); triangles.Clear();
            mesh.Clear();
            float span = Mathf.Max(.05f, p.fillEnd - p.fillStart);
            if (age < p.fillStart || age >= p.fillStart + span) return;
            item.transform.SetPositionAndRotation(contact.point, Quaternion.FromToRotation(Vector3.right, contact.direction.normalized));
            // 그림 단위로 끊어 움직인다. 정점 프레임 사이에서 윤곽이 흐르지 않는다.
            float step = Mathf.Max(.016f, p.drawingTime);
            int drawing = Mathf.FloorToInt((age - p.fillStart) / step + 1e-3f);
            float phase = drawing * step / span;
            float burst = drawing == 0 ? .82f : 1;
            float leave = Mathf.InverseLerp(.5f, 1, phase), survive = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.4f, .98f, phase));
            for (int i = 0; i < Mathf.Min(p.strokeCount, Strokes.Length); i++)
            {
                var (to, length, width) = Strokes[i];
                int seed = 733 * i + 97;
                Vector3 along = (to + Direction(seed, drawing * 7) * .07f).normalized;
                Vector3 side = Vector3.Cross(along, Direction(seed, 3)).normalized, other = Vector3.Cross(along, side);
                float reach = 1.32f * length * p.strokeLength * burst * Mathf.Lerp(.88f, 1.1f, Hash(seed, 40 + drawing));
                // 획 하나는 나란한 붓결 세 가닥이다. 결 사이 틈이 몸통 안쪽의 붉은 결이 된다.
                for (int blade = 0; blade < 3; blade++)
                {
                    int s = seed + blade * 131;
                    float lane = (blade - 1) * .95f, cut = Mathf.Lerp(.6f, 1.04f, Hash(s, 5));
                    float bend = Signed(seed, 6) * .09f * reach, kink = Mathf.Lerp(.4f, .65f, Hash(seed, 7));
                    for (int j = 0; j < Points; j++)
                    {
                        float u = j / (Points - 1f), at = Mathf.Lerp(-.14f + leave * .62f, cut, u);
                        float open = Mathf.Lerp(.27f, 1, Mathf.SmoothStep(0, 1, Mathf.Max(0, at) / .8f));
                        Vector3 q = along * (at * reach + leave * .6f);
                        q += side * (bend * (at < kink ? at / kink : 1 - (at - kink) * .8f) + lane * width * p.strokeWidth * (.8f + .55f * Mathf.Max(0, at)) * open);
                        q += other * (Signed(s, 20 + j) * .035f * reach * at) + side * (Signed(seed, 70 + j) * .045f * reach * at);
                        q.y = Mathf.Max(q.y, -.98f);
                        path[j] = q;
                        widths[j] = width * p.strokeWidth * (blade == 1 ? .78f : .56f) * open * Mathf.Lerp(.72f, 1.2f, Hash(s, 30 + j)) * (j == Points - 1 ? .16f : j == Points - 2 ? Mathf.Lerp(.5f, 1, Hash(s, 8)) : 1) * Mathf.Lerp(.4f, 1, survive);
                    }
                    Tube(Points, s, 3, Mathf.Lerp(.35f, 1, survive));
                }
            }
            for (int i = 0; i < p.lumpCount; i++)
            {
                int seed = 571 * i + 41;
                Vector3 out0 = Direction(seed, 1);
                Vector3 center = out0 * (Mathf.Lerp(.08f, .42f, Hash(seed, 2)) + leave * .7f) + Vector3.right * (.08f + leave * .35f);
                Vector3 axis = (Direction(seed, 3 + drawing) + out0).normalized;
                float r = Mathf.Lerp(.22f, .42f, Hash(seed, 4)) * p.lumpSize * burst * Mathf.Lerp(.3f, 1, survive);
                for (int j = 0; j < 4; j++)
                {
                    float u = j / 3f;
                    path[j] = center + axis * ((u - .5f) * r * 3.4f) + Direction(seed, 50 + j) * r * .35f;
                    path[j].y = Mathf.Max(path[j].y, -.98f);
                    widths[j] = r * (j == 0 ? .5f : j == 3 ? .35f : Mathf.Lerp(.85f, 1.2f, Hash(seed, 60 + j)));
                }
                Tube(4, seed, 3, Mathf.Lerp(.3f, 1, survive));
            }
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(triangles, 0);
        }

        // V9 본체와 같은 정점 규칙(r=종류/8, a=남은 정도, b=결 시드)이라 같은 먹물 마스크를 지난다.
        void Tube(int count, int seed, int id, float opacity)
        {
            int first = vertices.Count;
            Vector3 across = Direction(seed, 90);
            for (int j = 0; j < count; j++)
            {
                Vector3 tangent = (path[Mathf.Min(count - 1, j + 1)] - path[Mathf.Max(0, j - 1)]).normalized;
                across = Vector3.ProjectOnPlane(across, tangent).normalized;
                if (across.sqrMagnitude < .01f) across = Vector3.Cross(tangent, Mathf.Abs(tangent.y) < .9f ? Vector3.up : Vector3.right).normalized;
                Vector3 depth = Vector3.Cross(tangent, across);
                for (int k = 0; k < Sides; k++)
                {
                    float angle = k * (Mathf.PI * 2 / Sides), x = Mathf.Cos(angle);
                    vertices.Add(path[j] + widths[j] * Mathf.Lerp(.8f, 1.22f, Hash(seed, 100 + j * 13 + k)) * (across * x + depth * (Mathf.Sin(angle) * .6f)));
                    colors.Add(new Color(id / 8f, opacity, .02f + Hash(seed, 99) * .91f, opacity));
                    uv.Add(new Vector2(j / (count - 1f), Mathf.Abs(x) * .82f));
                    if (j + 1 == count) continue;
                    int a = first + j * Sides + k, b = first + j * Sides + (k + 1) % Sides;
                    triangles.Add(a); triangles.Add(b); triangles.Add(b + Sides);
                    triangles.Add(a); triangles.Add(b + Sides); triangles.Add(a + Sides);
                }
            }
        }

        static Vector3 Direction(int seed, int channel)
        {
            float z = Signed(seed, channel), angle = Hash(seed, channel + 517) * Mathf.PI * 2, r = Mathf.Sqrt(Mathf.Max(0, 1 - z * z));
            return new Vector3(r * Mathf.Cos(angle), r * Mathf.Sin(angle), z);
        }

        static float Signed(int seed, int channel) => Hash(seed, channel) * 2 - 1;

        static float Hash(int seed, int channel)
        {
            unchecked
            {
                uint h = (uint)seed + 0x9e3779b9u * (uint)channel;
                h = (h ^ (h >> 16)) * 0x7feb352d;
                h = (h ^ (h >> 15)) * 0x846ca68b;
                return ((h ^ (h >> 16)) & 0xffffffu) / 16777216f;
            }
        }

        public void Dispose()
        {
            Object.DestroyImmediate(mesh);
            Object.DestroyImmediate(ink);
        }
    }
}
