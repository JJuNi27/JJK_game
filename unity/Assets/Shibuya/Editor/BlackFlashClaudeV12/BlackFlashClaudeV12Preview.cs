using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    // V9 외형·합성은 기존 Timing 프리뷰가 그린다. 여기서는 세 시계(실제·자세·VFX), 중심 교차 파열,
    // 후행 균열망, 타격점 미세 주력만 더한다. 모든 시각은 실제 시간으로 받는다.
    internal sealed class BlackFlashClaudeV12Preview : IDisposable
    {
        internal const float Fov = 43, CameraDistance = 10.3f;
        readonly BlackFlashClaudeV12Profile profile;
        readonly BlackFlashClaudeV9Profile look;
        readonly BlackFlashV9TimingProfile tail, spark;
        readonly BlackFlashV9TimingPreview view;
        readonly BlackFlashClaudeV12Burst[] bursts;
        readonly Transform sparkRoot;
        readonly BlackFlashV9TimingResidue sparks;
        readonly V9TimingMotion sparkMotion;
        readonly float[] front;
        bool disposed;

        internal readonly V12Clock Clock;
        internal readonly bool Slow, Core, Network;
        internal readonly V12Hold Hold;
        internal BlackFlashV9TimingPreview View => view;
        internal BlackFlashClaudeV12Profile Profile => profile;
        internal BlackFlashClaudeV9Profile Look => look;
        internal BlackFlashClaudeV12Burst Burst => bursts[0];
        internal int SparkPulses => sparks?.Pulses ?? 0;

        internal BlackFlashClaudeV12Preview(BlackFlashClaudeV12Profile profile, V12Candidate candidate, bool chain = false, Action<BlackFlashClaudeV9Profile> adjust = null)
        {
            // 최종 프리셋은 별도 에셋의 값을 그대로 읽는다.
            if (candidate == V12Candidate.Final) profile = BlackFlashClaudeV12Profile.LoadFinalOrCreate();
            this.profile = profile;
            bool custom = candidate is V12Candidate.Custom or V12Candidate.Final;
            Slow = custom ? profile.slow : candidate is V12Candidate.B or V12Candidate.E or V12Candidate.Slow150 or V12Candidate.Slow250 or V12Candidate.SlowHalf or V12Candidate.SlowSame;
            Core = custom ? profile.core : candidate is V12Candidate.C or V12Candidate.D or V12Candidate.E or V12Candidate.HoldSync or V12Candidate.HoldFree;
            Network = custom ? profile.network : candidate is V12Candidate.D or V12Candidate.E;
            Hold = candidate == V12Candidate.HoldSync ? V12Hold.Sync : candidate == V12Candidate.HoldFree ? V12Hold.Continuous : custom ? profile.holdMode : V12Hold.Stagger;
            float length = candidate == V12Candidate.Slow150 ? .15f : candidate == V12Candidate.Slow250 ? .25f : profile.slowLength;
            float follow = candidate == V12Candidate.SlowHalf ? .5f : candidate == V12Candidate.SlowSame ? 1 : custom ? profile.effectFollow : 0;
            Clock = new V12Clock(BlackFlashV9TimingStage.Load(chain), new V12Time(Slow ? length : 0, profile.slowFloor, profile.slowAttack, profile.slowRecover, follow));
            var legacy = BlackFlashClaudeV6Profile.Load();
            look = Copy(BlackFlashClaudeV9Profile.Load());
            tail = Copy(BlackFlashV9TimingProfile.Load());
            if (Core) look.glareStrength *= Mathf.Clamp01(profile.glare);
            // 독립 후보가 V9 외형 사본의 일부 값만 바꿀 때 쓴다. 원본 에셋은 바뀌지 않는다.
            adjust?.Invoke(look);
            var known = new HashSet<GameObject>(Roots());
            try
            {
                // 잔류 방전·자세 유지·느린 복귀·방향 카메라 모두 끔: V9 Timing 고유 연출을 섞지 않는다.
                view = new BlackFlashV9TimingPreview(look, legacy, tail, Clock.motion) { Options = new V9TimingOptions(false, false, false) };
                var root = Roots().Single(g => !known.Contains(g)).transform;
                var contacts = Clock.motion.contacts;
                front = new float[contacts.Length];
                bursts = new BlackFlashClaudeV12Burst[contacts.Length];
                for (int i = 0; i < contacts.Length; i++)
                {
                    // 적중 순간 피격자 몸통의 앞면까지 거리. 원본 기록의 접촉 프레임은 주먹 끝과 앞면이 맞닿아 있다.
                    var torso = V12Clock.Sample(Clock.source, Clock.source.contacts[i].time).dummy[0];
                    front[i] = Vector3.Dot(contacts[i].point - torso.position, contacts[i].direction.normalized) + torso.scale.z * .5f;
                    bursts[i] = new BlackFlashClaudeV12Burst(root, legacy.maskShader, i);
                }
                if (!Network || !profile.anchorSpark) return;
                sparkRoot = new GameObject("CLAUDE-V12 타격점 미세 주력") { hideFlags = HideFlags.HideAndDontSave }.transform;
                sparkRoot.SetParent(root, false);
                sparks = new BlackFlashV9TimingResidue(sparkRoot, legacy.maskShader);
                spark = Copy(tail);
                spark.residueEnd = profile.sparkEnd;
                spark.pulseGap = profile.sparkGap;
                spark.pulseScale = 1.7f;
                sparkMotion = new V9TimingMotion { contacts = new V9TimingContact[1] };
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        static IEnumerable<GameObject> Roots() => Resources.FindObjectsOfTypeAll<GameObject>().Where(g => g.name == "V9 Timing 검수");

        static T Copy<T>(T asset) where T : ScriptableObject
        {
            var copy = Object.Instantiate(asset);
            copy.hideFlags = HideFlags.HideAndDontSave;
            return copy;
        }

        // 타격 지점: 피격자 앞면 바로 바깥. 피격자가 밀려나도 이 자리에 남는다.
        internal Vector3 Anchor(int hit)
        {
            var c = Clock.motion.contacts[hit];
            return c.point - c.direction.normalized * (front[hit] + profile.coreFront);
        }

        internal Texture Render(Rect rect, float wall, float yaw, float pitch, float close = 1)
        {
            float shown = Clock.Effect(wall);
            var contacts = Clock.motion.contacts;
            var torso = V12Clock.Sample(Clock.motion, shown).dummy[0];
            int latest = -1;
            for (int i = 0; i < contacts.Length; i++)
            {
                if (shown >= contacts[i].time) latest = i;
                bursts[i].Sample(Anchor(i), contacts[i].direction.normalized, shown - contacts[i].time, torso, profile, Core, Network, Hold);
            }
            if (sparks != null)
            {
                bool on = latest >= 0;
                if (on)
                {
                    var contact = contacts[latest];
                    float size = Mathf.Clamp(profile.sparkSize, .1f, .8f);
                    contact.point = Anchor(latest);
                    sparkRoot.position = contact.point * (1 - size);
                    sparkRoot.localScale = Vector3.one * size;
                    // 잔류 생성기의 시작 시각을 균열망 등장 시각에 맞춘다.
                    contact.time += profile.networkStart - BlackFlashV9TimingResidue.Start;
                    // V10과 같이 주먹·팔 쪽으로 흐르게 해 밀려나는 몸과 분리한다.
                    contact.direction = -contact.direction;
                    sparkMotion.contacts[0] = contact;
                }
                sparks.Sample(sparkMotion, shown, spark, on);
            }
            return view.Render(rect, shown, yaw, pitch, 2, close);
        }

        // 프리뷰 카메라와 같은 위치식으로 세계 지점을 화면 비율 좌표(왼쪽 위 원점)로 바꾼다.
        internal Vector2 ScreenPoint(Vector3 point, float aspect, float yaw, float pitch, float close)
        {
            var contacts = Clock.motion.contacts;
            Vector3 focus = contacts[0].point + Vector3.right * (contacts.Length == 2 ? .48f : .22f);
            var rotation = Quaternion.Euler(pitch, yaw, 0);
            Vector3 local = Quaternion.Inverse(rotation) * (point - focus) + Vector3.forward * CameraDistance;
            float tan = Mathf.Tan(Fov * close * .5f * Mathf.Deg2Rad);
            return new Vector2(.5f + local.x / (local.z * tan * aspect) * .5f, .5f - local.y / (local.z * tan) * .5f);
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            sparks?.Dispose();
            if (bursts != null) foreach (var b in bursts) b?.Dispose();
            view?.Dispose();
            foreach (var copy in new Object[] { look, tail, spark }) if (copy != null) Object.DestroyImmediate(copy);
        }
    }

    // 한 번의 적중에서 V12가 더하는 먹물 층. V9 본체와 같은 정점 규칙으로 같은 마스크·적색 테 합성을 지난다.
    //  - 중심 교차 파열: 타격점을 스치거나 가로지르는 깊이가 다른 중형 붓 조각. 굵은 부분은 정중앙을 비켜
    //    붉은 틈이 남는다. 실루엣은 그림 단위로 붙잡고, 위치(방출)·굵기·끝 윤곽은 계속 움직인다.
    //  - 외곽 재점화: 바깥에서 따로 켜졌다 꺼지는 짧은 획.
    //  - 후행 균열망: 큰 획이 제자리에서 가늘어질 때 피격자 몸 둘레 공간에 새로 나타나는 가는 선. 피격자를 따라간다.
    internal sealed class BlackFlashClaudeV12Burst : IDisposable
    {
        // 타격 공간(x 타격 방향, y 위, z 옆). 교차점 오프셋, 바깥 방향, 바깥 길이, 뒤쪽 길이, 굵기.
        static readonly (Vector3 cross, Vector3 axis, float reach, float back, float width)[] Fragments =
        {
            (new Vector3(-.05f, .10f, -.12f), new Vector3(.35f, .85f, -.40f), 1.96f, 0.41f, 0.31f),
            (new Vector3(.02f, -.08f, .10f), new Vector3(-.55f, -.35f, .76f), 1.55f, 0.36f, 0.28f),
            (new Vector3(-.10f, .02f, .02f), new Vector3(.62f, -.12f, -.78f), 2.09f, 0.31f, 0.30f),
            (new Vector3(.00f, .14f, .14f), new Vector3(-.62f, .66f, .42f), 1.69f, 0.38f, 0.26f),
            (new Vector3(-.06f, -.12f, -.06f), new Vector3(.30f, -.80f, .52f), 1.28f, 0.34f, 0.24f),
            (new Vector3(.04f, .04f, -.16f), new Vector3(-.45f, .25f, -.86f), 1.76f, 0.36f, 0.28f),
            (new Vector3(-.02f, -.02f, .00f), new Vector3(.15f, .98f, .12f), 1.42f, 0.26f, 0.22f),
            (new Vector3(.05f, -.05f, .18f), new Vector3(.70f, .45f, .55f), 1.49f, 0.30f, 0.22f),
        };
        const int Sides = 6, Points = 7;
        readonly GameObject coreItem, lineItem;
        readonly Mesh coreMesh, lineMesh;
        readonly Material coreInk, lineInk;
        readonly List<Vector3> vertices = new();
        readonly List<Color> colors = new();
        readonly List<Vector2> uv = new();
        readonly List<int> triangles = new();
        readonly Vector3[] path = new Vector3[Points];
        readonly float[] widths = new float[Points];
        readonly int salt;
        readonly int[] drawings = new int[Fragments.Length];
        readonly Vector3[] heads = new Vector3[Fragments.Length];
        readonly float[] keys = new float[Fragments.Length];

        internal int CoreVertices { get; private set; }
        internal int LineVertices { get; private set; }
        internal int Lines { get; private set; }
        internal int Reignites { get; private set; }
        internal IReadOnlyList<int> Drawings => drawings;
        // 조각마다 현재 실루엣을 정하는 값(꺾임). 붙잡는 동안은 그대로이고 교체될 때만 바뀐다.
        internal IReadOnlyList<float> Keys => keys;

        internal BlackFlashClaudeV12Burst(Transform parent, Shader shader, int hit)
        {
            salt = 7919 * hit;
            (coreItem, coreMesh, coreInk) = Make(parent, shader, "CLAUDE-V12 중심 교차 파열", .3f, .22f, 13);
            (lineItem, lineMesh, lineInk) = Make(parent, shader, "CLAUDE-V12 후행 균열망", .32f, .15f, 12);
        }

        static (GameObject, Mesh, Material) Make(Transform parent, Shader shader, string name, float edge, float tip, float scale)
        {
            var item = new GameObject(name) { layer = BlackFlashClaudeV9Geometry.InkLayer, hideFlags = HideFlags.HideAndDontSave };
            item.transform.SetParent(parent, false);
            var mesh = new Mesh { name = name, hideFlags = HideFlags.HideAndDontSave };
            mesh.MarkDynamic();
            var ink = new Material(shader) { name = name, hideFlags = HideFlags.HideAndDontSave };
            ink.SetFloat("_InkEdge", edge);
            ink.SetFloat("_InkTip", tip);
            ink.SetFloat("_InkScale", scale);
            item.AddComponent<MeshFilter>().sharedMesh = mesh;
            item.AddComponent<MeshRenderer>().sharedMaterial = ink;
            return (item, mesh, ink);
        }

        internal void Sample(Vector3 anchor, Vector3 strike, float age, V9TimingTransform torso, BlackFlashClaudeV12Profile p, bool core, bool network, V12Hold hold)
        {
            var rotation = Quaternion.FromToRotation(Vector3.right, strike);
            Begin();
            Reignites = 0;
            for (int i = 0; i < drawings.Length; i++) { drawings[i] = -1; keys[i] = float.NaN; }
            if (core && age >= 0)
            {
                for (int i = 0; i < Mathf.Min(p.fragmentCount, Fragments.Length); i++) Fragment(i, anchor, rotation, age, p, hold);
                Bridges(anchor, rotation, age, p);
                for (int i = 0; i < p.reigniteCount; i++) Reignite(i, anchor, rotation, age, p);
            }
            CoreVertices = Finish(coreMesh);
            Begin();
            Lines = 0;
            if (network && age >= 0) for (int i = 0; i < p.lineCount; i++) Line(i, anchor, rotation, age, torso, p, core);
            LineVertices = Finish(lineMesh);
        }

        void Begin() { vertices.Clear(); colors.Clear(); uv.Clear(); triangles.Clear(); }

        int Finish(Mesh mesh)
        {
            mesh.Clear();
            if (vertices.Count == 0) return 0;
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(triangles, 0);
            return vertices.Count;
        }

        // 그림 번호와 그 그림 안의 진행. 연속 방식은 그림 사이를 보간한다.
        static (int drawing, float blend) Drawing(float age, float step, float offset, V12Hold hold)
        {
            float at = (age + offset) / Mathf.Max(.016f, step);
            int n = Mathf.FloorToInt(at + 1e-4f);
            return hold == V12Hold.Continuous ? (n, at - n) : (n, 0);
        }

        void Fragment(int i, Vector3 anchor, Quaternion rotation, float age, BlackFlashClaudeV12Profile p, V12Hold hold)
        {
            var (cross, axis0, reach0, back0, width0) = Fragments[i];
            int seed = salt + 733 * i + 97;
            float birth = i * .004f;
            float life = p.coreLife * Mathf.Lerp(.85f, 1.12f, Hash(seed, 1));
            float local = age - birth;
            if (local < 0 || local >= life) return;
            float phase = local / life;
            float offset = hold == V12Hold.Stagger ? Hash(seed, 2) * p.drawingTime : 0;
            var (drawing, blend) = Drawing(age, p.drawingTime, offset, hold);
            drawings[i] = drawing;
            float pop = Mathf.Lerp(.86f, 1, Mathf.SmoothStep(0, 1, local / .016f));
            // 제자리에서 가늘어지고 옅어진다. 끝이 안쪽으로 끌려오지 않는다.
            float survive = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.32f, 1, phase));
            Vector3 axis = axis0.normalized;
            // 방출: 자기 방향과 타격 방향으로 계속 밀려 나간다. 그림을 붙잡는 동안에도 멈추지 않는다.
            Vector3 drift = (axis * .55f + Vector3.right * .45f) * (p.emission * (1 - Mathf.Exp(-local / .07f)));
            float reach = reach0 * p.fragmentLength * pop * Shape(seed, 3, drawing, blend, .9f, 1.08f);
            float back = back0 * p.fragmentLength * pop;
            Vector3 side = Vector3.Cross(axis, Mathf.Abs(axis.y) < .9f ? Vector3.up : Vector3.forward).normalized, other = Vector3.Cross(axis, side);
            // 그림마다 바뀌는 꺾임. 같은 그림 안에서는 고정이다.
            float bend = (Shape(seed, 4, drawing, blend, -1, 1)) * .14f * reach, kink = Shape(seed, 5, drawing, blend, .3f, .55f);
            float tilt = Shape(seed, 6, drawing, blend, -1, 1) * .08f * reach;
            keys[i] = bend / Mathf.Max(.01f, reach) + kink;
            for (int j = 0; j < Points; j++)
            {
                float u = j / (Points - 1f), s = Mathf.Lerp(-back, reach, u), w = Mathf.Max(0, s) / Mathf.Max(.01f, reach);
                Vector3 q = cross + axis * s;
                q += side * (bend * (w < kink ? w / kink : 1 - (w - kink) * .9f)) + other * (tilt * w);
                q += (side * Shape(seed, 20 + j, drawing, blend, -1, 1) + other * Shape(seed, 40 + j, drawing, blend, -1, 1)) * (.035f * reach * Mathf.Max(.25f, w));
                // 윤곽 일부(끝)는 그림 안에서도 조금씩 떨린다.
                if (j >= Points - 2) q += other * (Mathf.Sin(local * 61 + seed) * .018f * reach) + side * (Mathf.Sin(local * 47 + seed * .3f) * .014f * reach);
                q += drift;
                q.y = Mathf.Max(q.y, -.95f);
                path[j] = anchor + rotation * q;
                // 교차점 부근은 중간 굵기, 굵은 부분은 정중앙을 비켜 바깥 30~60%에 둔다. 톱니처럼 굵기가 엇갈린다.
                float profile = s < 0 ? Mathf.Lerp(.12f, .5f, 1 + s / Mathf.Max(.01f, back)) : Mathf.Lerp(.55f, 1, Mathf.SmoothStep(0, 1, w / .45f));
                float tooth = j % 2 == 0 ? 1.08f : .8f;
                float end = j == Points - 1 ? Mathf.Lerp(.08f, .2f, Hash(seed, 9)) : j == Points - 2 ? Shape(seed, 10, drawing, blend, .45f, .9f) : 1;
                widths[j] = width0 * p.fragmentWidth * profile * tooth * end * Mathf.Lerp(.18f, 1, survive);
            }
            heads[i] = path[Points - 3];
            Tube(Points, seed, 3, Mathf.Lerp(.35f, 1, survive), .58f);
            // 일부 조각은 끝이 두 갈래로 찢긴다(그림마다 다름).
            if (Shape(seed, 11, drawing, 0, 0, 1) < .45f)
            {
                Vector3 split = rotation * (other * .16f * reach + side * .05f * reach);
                path[0] = path[Points - 3]; widths[0] = widths[Points - 3] * .6f;
                path[1] = Vector3.Lerp(path[Points - 3], path[Points - 1], .55f) + split; widths[1] = widths[Points - 2] * .55f;
                path[2] = path[Points - 1] + split * 1.6f; widths[2] = widths[0] * .12f;
                Tube(3, seed + 5, 3, Mathf.Lerp(.35f, 1, survive), .58f);
            }
        }

        // 굵은 조각 사이를 잇는 가는 균열. 덩어리로 메우지 않고 사이에 붉은 칸을 만든다.
        void Bridges(Vector3 anchor, Quaternion rotation, float age, BlackFlashClaudeV12Profile p)
        {
            int n = Mathf.Min(p.fragmentCount, Fragments.Length);
            if (n < 2 || age > p.coreLife * .8f) return;
            float survive = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.2f, .8f, age / p.coreLife));
            for (int k = 0; k < 3; k++)
            {
                int a = (k * 2) % n, b = (k * 2 + 1) % n;
                if (drawings[a] < 0 || drawings[b] < 0) continue;
                int seed = salt + 4111 + 97 * k + 13 * drawings[a];
                Vector3 from = Vector3.Lerp(anchor, heads[a], Mathf.Lerp(.35f, .6f, Hash(seed, 1)));
                Vector3 to = Vector3.Lerp(anchor, heads[b], Mathf.Lerp(.35f, .6f, Hash(seed, 2)));
                for (int j = 0; j < 5; j++)
                {
                    float u = j / 4f, bow = Mathf.Sin(u * Mathf.PI);
                    path[j] = Vector3.Lerp(from, to, u) + rotation * (Direction(seed, 10 + j) * (.06f * bow) + Vector3.right * (-.05f * bow));
                    widths[j] = .028f * p.fragmentWidth * Mathf.Lerp(.25f, 1, bow) * Mathf.Lerp(.4f, 1, survive);
                }
                Tube(5, seed, 4, Mathf.Lerp(.4f, 1, survive), .6f);
            }
        }

        // 바깥 링에서 따로 켜졌다 꺼지는 짧은 획. 한 그림만 머문 뒤 사라진다.
        void Reignite(int i, Vector3 anchor, Quaternion rotation, float age, BlackFlashClaudeV12Profile p)
        {
            int seed = salt + 9001 + 389 * i;
            float birth = .09f + i * .036f + Hash(seed, 1) * .02f, life = p.drawingTime + .025f;
            float local = age - birth;
            if (local < 0 || local >= life) return;
            float survive = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.55f, 1, local / life));
            Vector3 out0 = Direction(seed, 2);
            out0.x = Mathf.Abs(out0.x) * .6f + .2f;
            out0.y = Mathf.Abs(out0.y) * .8f - .1f;
            out0.Normalize();
            Vector3 center = out0 * Mathf.Lerp(1.45f, 2.3f, Hash(seed, 3));
            Vector3 along = (out0 + Direction(seed, 4) * .8f).normalized;
            float length = Mathf.Lerp(.32f, .58f, Hash(seed, 5));
            for (int j = 0; j < 4; j++)
            {
                float u = j / 3f;
                Vector3 q = center + along * ((u - .35f) * length) + Direction(seed, 10 + j) * (.05f * length) + out0 * (local * .6f);
                q.y = Mathf.Max(q.y, -.95f);
                path[j] = anchor + rotation * q;
                widths[j] = Mathf.Lerp(.05f, .085f, Hash(seed, 6)) * (j == 3 ? .15f : j == 0 ? .45f : 1) * Mathf.Lerp(.3f, 1, survive);
            }
            Tube(4, seed, 3, Mathf.Lerp(.3f, 1, survive), .58f);
            Reignites++;
        }

        // 후행 균열망. 피격자 몸통 둘레의 띄운 껍질 위를 따라 꺾이며 달리고, 끝은 몸 바깥 공간으로 빠진다.
        void Line(int i, Vector3 anchor, Quaternion rotation, float age, V9TimingTransform torso, BlackFlashClaudeV12Profile p, bool core)
        {
            int seed = salt + 6007 + 211 * i;
            float birth = p.networkStart + (i % 3) * .008f, life = p.networkLife * Mathf.Lerp(.8f, 1.1f, Hash(seed, 1));
            float local = age - birth;
            if (local < 0 || local >= life) return;
            float survive = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.45f, 1, local / life));
            float appear = Mathf.SmoothStep(0, 1, local / .02f);
            int drawing = Mathf.FloorToInt((local + (i % 2) * p.drawingTime * .5f) / Mathf.Max(.016f, p.drawingTime) + 1e-4f);
            int d = seed + 577 * drawing;
            // 몸통 중심에 머리 쪽을 조금 더한 껍질. 몸에서 lineMargin만큼 띄운다.
            Vector3 center = torso.position + torso.rotation * (Vector3.up * torso.scale.y * .12f);
            Vector3 radii = new Vector3(torso.scale.x * .5f, torso.scale.y * .62f, torso.scale.z * .5f) + Vector3.one * p.lineMargin;
            Vector3 Shell(Vector3 point, float lift)
            {
                Vector3 l = Quaternion.Inverse(torso.rotation) * (point - center);
                Vector3 n = new Vector3(l.x / radii.x, l.y / radii.y, l.z / radii.z);
                float m = n.magnitude;
                if (m < 1e-4f) n = Vector3.right; else n /= m;
                return center + torso.rotation * Vector3.Scale(n, radii) * lift;
            }
            Vector3 start, run;
            if (p.inherit && core && drawing == 0 && i < 3 && i < Mathf.Min(p.fragmentCount, Fragments.Length))
            {
                // 첫 그림의 일부 선은 직전 중심 파열의 방향을 이어받는다.
                Vector3 axis = rotation * Fragments[i].axis.normalized;
                start = Shell(anchor + axis * .2f, 1);
                run = axis;
            }
            else
            {
                start = Shell(center + torso.rotation * Vector3.Scale(Direction(d, 2), radii), 1);
                run = rotation * Direction(d, 3);
            }
            float segment = Mathf.Lerp(.14f, .2f, Hash(d, 4));
            path[0] = start;
            for (int j = 1; j < 6; j++)
            {
                Vector3 normal = (path[j - 1] - center).normalized;
                Vector3 tangent = Vector3.ProjectOnPlane(run, normal);
                if (tangent.sqrMagnitude < 1e-4f) tangent = Vector3.Cross(normal, Vector3.up);
                // 각지게 꺾이는 균열. 진행 방향을 매 마디 비튼다.
                run = Quaternion.AngleAxis(Signed(d, 10 + j) * 48, normal) * tangent.normalized;
                bool tip = j == 5;
                path[j] = Shell(path[j - 1] + run * segment, tip ? Mathf.Lerp(1.5f, 2.1f, Hash(d, 20)) : Mathf.Lerp(.97f, 1.1f, Hash(d, 30 + j)));
            }
            for (int j = 0; j < 6; j++)
                widths[j] = Mathf.Lerp(.05f, .085f, Hash(d, 40 + j)) * p.lineWidth * (j == 0 ? .3f : j == 5 ? .12f : 1) * Mathf.Lerp(.35f, 1, survive) * appear;
            Tube(6, d, 4, Mathf.Lerp(.35f, 1, survive), .7f);
            // 한 마디에서 짧은 가지가 몸 바깥으로 튄다.
            int at = 2 + (int)(Hash(d, 50) * 2);
            Vector3 outward = (path[at] - center).normalized;
            path[0] = path[at];
            path[1] = path[at] + (outward * .12f + run * .06f);
            path[2] = path[1] + (outward * .1f - run * .05f);
            widths[0] = widths[at] * .7f; widths[1] = widths[at] * .5f; widths[2] = widths[at] * .1f;
            Tube(3, d + 3, 4, Mathf.Lerp(.35f, 1, survive), .7f);
            Lines++;
        }

        // 그림 번호로 고르는 값. 연속 방식에서는 이웃한 그림 사이를 매끈하게 보간한다.
        static float Shape(int seed, int channel, int drawing, float blend, float min, float max)
        {
            float a = Hash(seed + 577 * drawing, channel), b = Hash(seed + 577 * (drawing + 1), channel);
            return Mathf.Lerp(min, max, Mathf.Lerp(a, b, Mathf.SmoothStep(0, 1, blend)));
        }

        // V9 본체와 같은 정점 규칙(r=종류/8, a=남은 정도, b=결 시드).
        void Tube(int count, int seed, int id, float opacity, float flat)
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
                    vertices.Add(path[j] + widths[j] * Mathf.Lerp(.8f, 1.25f, Hash(seed, 100 + j * 13 + k)) * (across * x + depth * (Mathf.Sin(angle) * flat)));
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
            foreach (var o in new Object[] { coreMesh, lineMesh, coreInk, lineInk, coreItem, lineItem }) if (o != null) Object.DestroyImmediate(o);
        }
    }
}
