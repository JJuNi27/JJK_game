using System;
using System.Collections.Generic;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    // CLAUDE-V1 L7 형상. 타격점 좌표계(원점=타격점, XY=정면 화면, +Z=카메라 반대)에서
    // 시드와 "포즈 단위로 양자화한 시각"만으로 형상을 결정한다. 프레임별 난수 샘플은 쓰지 않는다.
    internal sealed class BlackFlashClaudeGeometry : IDisposable
    {
        public readonly Mesh Mesh;
        public int ThornCount { get; private set; }
        public int ChipCount { get; private set; }
        public int OrbCount { get; private set; }
        public Bounds VisibleBounds { get; private set; }
        public bool HasNaN { get; private set; }

        readonly List<Vector3> vertices = new List<Vector3>(4096);
        readonly List<Color> colors = new List<Color>(4096);
        readonly List<int> triangles = new List<int>(8192);
        float part;

        public BlackFlashClaudeGeometry()
        {
            Mesh = new Mesh { name = "CLAUDE-V1 owned L7 mesh", hideFlags = HideFlags.HideAndDontSave, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            Mesh.MarkDynamic();
        }

        public static float Hash(int a, int b = 0, int c = 0, int d = 0)
        {
            unchecked
            {
                uint h = (uint)a * 0x9E3779B1u ^ (uint)b * 0x85EBCA77u ^ (uint)c * 0xC2B2AE3Du ^ (uint)d * 0x27D4EB2Fu;
                h ^= h >> 15; h *= 0x2C1B3C6Du; h ^= h >> 12; h *= 0x297A2D39u; h ^= h >> 15;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        static float Range(float lo, float hi, int a, int b = 0, int c = 0, int d = 0) => Mathf.Lerp(lo, hi, Hash(a, b, c, d));

        // 포즈 유지 간격 단위의 계단 시간. step=0이면 연속.
        public static float Quantize(float t, float step) => step <= 0 ? t : Mathf.Floor(t / step + 1e-4f) * step;
        public static int PoseIndex(float t, float step) => step <= 0 ? Mathf.FloorToInt(t * 1000) : Mathf.FloorToInt(t / step + 1e-4f);

        public void Build(BlackFlashClaudeProfile p, float age)
        {
            vertices.Clear(); colors.Clear(); triangles.Clear();
            ThornCount = ChipCount = OrbCount = 0;
            part = 0;
            float q = Quantize(age, p.poseStep);
            int pose = PoseIndex(age, p.poseStep);
            float scale = p.overallScale;

            if (p.thornSets != null)
                for (int s = 0; s < p.thornSets.Length; s++)
                {
                    var set = p.thornSets[s];
                    if (set == null || !set.enabled || set.count <= 0) continue;
                    BuildSet(p, set, s, q, pose, scale);
                }
            if (p.chipsEnabled) BuildChips(p, q, pose, scale);
            if (p.orbsEnabled) BuildOrbs(p, q, pose, scale);

            Mesh.Clear();
            Mesh.SetVertices(vertices);
            Mesh.SetColors(colors);
            Mesh.SetTriangles(triangles, 0, false);
            Mesh.RecalculateBounds();
            HasNaN = false;
            foreach (var v in vertices)
                if (float.IsNaN(v.x) || float.IsNaN(v.y) || float.IsNaN(v.z) || float.IsInfinity(v.x) || float.IsInfinity(v.y) || float.IsInfinity(v.z)) { HasNaN = true; break; }
            VisibleBounds = Mesh.bounds;
        }

        // ---------- 관통 가시 ----------
        void BuildSet(BlackFlashClaudeProfile p, ClaudeThornSet set, int s, float q, int pose, float scale)
        {
            float local = q - set.ignite;
            if (local < 0 || q >= set.retractEnd) return;
            // 점화: 짧은 첫 포즈에서 계단으로 최대 길이까지 튀어나간다.
            float grow = Mathf.Lerp(set.initialLength, 1, Mathf.Clamp01(local / set.growTime));
            // 소거: 팁부터 가장 두꺼운 지점 쪽으로 물러난다. 폭도 함께 줄어든다.
            float retract = 1 - Mathf.Clamp01((q - set.holdUntil) / Mathf.Max(.001f, set.retractEnd - set.holdUntil));
            retract = retract * retract * (3 - 2 * retract);
            float extent = grow * Mathf.Lerp(.08f, 1, retract);
            float widthScale = Mathf.Lerp(.35f, 1, retract);
            int setPose = pose - Mathf.FloorToInt(set.ignite / Mathf.Max(1e-4f, p.poseStep <= 0 ? 1 : p.poseStep));
            Vector3 center = new Vector3(set.center.x, set.center.y, 0) * scale;

            for (int i = 0; i < set.count; i++)
            {
                int sd = set.seed * 977 + i * 31;
                // 주획(X를 이루는 긴 대각선)과 보조 가시의 위계. 균일한 방사 별 모양을 피한다.
                bool major = i < set.dominant;
                float angle = major ? set.baseAngle + i * set.dominantSpread + Range(-set.angleJitter, set.angleJitter, sd, 1) * .4f
                    : set.baseAngle + Range(0, 180, sd, 12) + Range(-set.angleJitter, set.angleJitter, sd, 1);
                float rank = major || set.dominant == 0 ? 1 : set.secondaryScale * Range(.8f, 1.2f, sd, 13);
                angle += Range(-p.crackleRotation, p.crackleRotation, sd, 2, setPose);
                float rad = angle * Mathf.Deg2Rad;
                Vector3 inPlane = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0);
                Vector3 side = new Vector3(-inPlane.y, inPlane.x, 0);
                float tilt = Range(-set.tilt, set.tilt, sd, 3) * Mathf.Deg2Rad;
                Vector3 dir = (inPlane * Mathf.Cos(tilt) + Vector3.forward * Mathf.Sin(tilt)).normalized;
                Vector3 depthAxis = Vector3.Cross(dir, side).normalized;
                float longLen = (major ? set.lengthMax * Range(.9f, 1f, sd, 4) : Range(set.lengthMin, set.lengthMax, sd, 4)) * scale * rank;
                float shortLen = longLen * Range(set.shortSideRatio, 1, sd, 5);
                bool flip = Hash(sd, 6) > .5f;
                float offset = Range(-set.passOffset, set.passOffset, sd, 7) * scale * (major ? .4f : 1);
                float zLane = Range(-.5f, .5f, sd, 8) * set.depthSpread * scale;
                Vector3 pass = center + side * offset + Vector3.forward * zLane;
                float width = set.widthMax * scale * (major ? Range(.9f, 1, sd, 9) : Range(.55f, .85f, sd, 9) * rank) * widthScale;
                float a = (flip ? shortLen : longLen) * extent, b = (flip ? longLen : shortLen) * extent;
                Vector3 from = pass - dir * a, to = pass + dir * b;
                // 몸통(가장 두꺼운 지점)은 가시마다 다른 위치에 둔다. 모든 몸통이 타격점에 모이면 중심이 검은 덩어리가 된다.
                float cross = a / Mathf.Max(1e-4f, a + b);
                float peak = Mathf.Clamp(Mathf.Lerp(cross, set.bodyPosition, .5f) + Range(.12f, .26f, sd, 10) * (Hash(sd, 11) > .5f ? 1 : -1), .12f, .88f);
                AddThorn(from, to, side, depthAxis, width, peak, sd, setPose, p, 9);
                ThornCount++;

                for (int k = 0; k < set.barbs; k++)
                {
                    // 곁가시는 포즈마다 켜지고 꺼지는 파지직 요소다.
                    if (Hash(sd, 20 + k, setPose) < .35f) continue;
                    float u = Range(.2f, .8f, sd, 21 + k);
                    Vector3 at = Vector3.Lerp(from, to, u);
                    float sign = Hash(sd, 22 + k) > .5f ? 1 : -1;
                    float barbAngle = Range(25, 55, sd, 23 + k, setPose) * Mathf.Deg2Rad;
                    Vector3 barbDir = (dir * Mathf.Cos(barbAngle) * (u < peak ? -1 : 1) + side * sign * Mathf.Sin(barbAngle)).normalized;
                    float barbLen = (a + b) * Range(.1f, .22f, sd, 24 + k, setPose);
                    Vector3 barbSide = Vector3.Cross(barbDir, depthAxis).normalized;
                    AddThorn(at - barbDir * barbLen * .15f, at + barbDir * barbLen, barbSide, depthAxis, width * .45f, .15f, sd + 7000 + k, setPose, p, 4);
                }
            }
        }

        void AddThorn(Vector3 from, Vector3 to, Vector3 side, Vector3 depthAxis, float width, float peak, int sd, int pose, BlackFlashClaudeProfile p, int segments)
        {
            part += 1;
            Vector3 axis = to - from;
            float length = axis.magnitude;
            if (length < 1e-4f || width <= 0) return;
            int baseIndex = vertices.Count;
            int rings = segments + 1;
            Color id = new Color(part, 0, 0, 1);
            for (int r = 0; r < rings; r++)
            {
                float u = r / (float)segments;
                Vector3 c = from + axis * u;
                // 큰 꺾임은 시드로 고정, 작은 꺾임과 이빨 모양은 포즈마다 다시 정한다(파지직).
                // 곧은 칼날에 한 번의 큰 꺾임(시드 고정) + 포즈마다 바뀌는 작은 꺾임(파지직).
                float kink = Range(.25f, .75f, sd, 40);
                float tent = u < kink ? u / kink : (1 - u) / (1 - kink);
                float kink2 = Range(.15f, .85f, sd, 42, pose);
                float tent2 = u < kink2 ? u / kink2 : (1 - u) / (1 - kink2);
                c += side * length * (tent * Range(-.045f, .045f, sd, 41) + tent2 * Range(-1, 1, sd, 43, pose) * p.crackleJitter * .12f);
                float span = u < peak ? u / Mathf.Max(1e-4f, peak) : (1 - u) / Mathf.Max(1e-4f, 1 - peak);
                float w = width * Mathf.Pow(Mathf.Clamp01(span), 1.15f);
                float notch = Hash(sd, 60 + r, pose) < .3f ? Range(.35f, .7f, sd, 61 + r, pose) : 1;
                if (r > 0 && r < rings - 1) w *= notch;
                if (r == 0 || r == rings - 1) w = 0;
                float t = w * p.thicknessRatio;
                vertices.Add(c + side * w); vertices.Add(c + depthAxis * t); vertices.Add(c - side * w); vertices.Add(c - depthAxis * t);
                for (int k = 0; k < 4; k++) colors.Add(id);
            }
            for (int r = 0; r < segments; r++)
                for (int k = 0; k < 4; k++)
                {
                    int i0 = baseIndex + r * 4 + k, i1 = baseIndex + r * 4 + (k + 1) % 4;
                    triangles.Add(i0); triangles.Add(i1); triangles.Add(i0 + 4);
                    triangles.Add(i1); triangles.Add(i1 + 4); triangles.Add(i0 + 4);
                }
        }

        // ---------- 타격점에 붙어 있는 파편 ----------
        void BuildChips(BlackFlashClaudeProfile p, float q, int pose, float scale)
        {
            if (q >= p.chipEjectEnd) return;
            for (int i = 0; i < p.chipCount; i++)
            {
                int sd = 5000 + i * 17;
                float appear = Range(0, .05f, sd, 1);
                if (q < appear) continue;
                float life = Range(.65f, 1, sd, 2) * p.chipEjectEnd;
                if (q >= life) continue;
                Vector3 home = Direction(sd) * Mathf.Pow(Hash(sd, 3), .6f) * p.chipRadius * scale;
                home.z *= .7f;
                float eject = Mathf.Clamp01((q - p.chipHoldUntil) / Mathf.Max(.01f, life - p.chipHoldUntil));
                float ease = 1 - (1 - eject) * (1 - eject);
                Vector3 outward = (home.sqrMagnitude > 1e-6f ? home.normalized : Direction(sd + 1)) * Range(.5f, 1.25f, sd, 4) * p.chipEjectDistance * scale;
                // 부착 구간: 같은 자리에서 포즈마다 방향이 튄다. 방출 구간: 바깥으로 밀려나며 작아진다.
                Vector3 jitter = eject <= 0 ? Direction(sd + pose * 101) * .05f * scale : Vector3.zero;
                Vector3 pos = home + outward * ease + jitter;
                float size = Range(p.chipSizeMin, p.chipSizeMax, sd, 5) * scale * (1 - Mathf.Pow(eject, 1.6f)) * (eject <= 0 ? Range(.75f, 1.15f, sd, 6, pose) : 1);
                if (size <= 1e-4f) continue;
                var rot = Quaternion.LookRotation(Direction(sd + 7 + (eject <= 0 ? pose * 13 : 0)), Direction(sd + 8));
                AddShard(pos, rot, size, Range(1.6f, 3.2f, sd, 9));
                ChipCount++;
            }
        }

        void AddShard(Vector3 pos, Quaternion rot, float size, float stretch)
        {
            part += 1;
            int b = vertices.Count;
            Color id = new Color(part, 0, 0, 1);
            vertices.Add(pos + rot * new Vector3(0, 0, size * stretch));
            vertices.Add(pos + rot * new Vector3(size * .55f, 0, -size * .4f));
            vertices.Add(pos + rot * new Vector3(-size * .35f, size * .45f, -size * .3f));
            vertices.Add(pos + rot * new Vector3(-size * .3f, -size * .5f, -size * .45f));
            vertices.Add(pos + rot * new Vector3(0, 0, -size * stretch * .45f));
            for (int k = 0; k < 5; k++) colors.Add(id);
            int[] t = { 0, 1, 2, 0, 2, 3, 0, 3, 1, 4, 2, 1, 4, 3, 2, 4, 1, 3 };
            foreach (int k in t) triangles.Add(b + k);
        }

        // ---------- 오래 남는 검은 구체 ----------
        void BuildOrbs(BlackFlashClaudeProfile p, float q, int pose, float scale)
        {
            for (int i = 0; i < p.orbCount; i++)
            {
                int sd = 9000 + i * 23;
                float appear = Range(.02f, p.orbAppearEnd, sd, 1);
                float life = p.orbLife * Range(.6f, 1, sd, 2);
                float t = q - appear;
                if (t < 0 || t >= life) continue;
                float phase = t / life;
                Vector3 home = Direction(sd) * Range(.15f, 1, sd, 3) * p.orbSpawnRadius * scale;
                Vector3 drift = (home.sqrMagnitude > 1e-6f ? home.normalized : Direction(sd + 4)) * p.orbDrift * scale * (1 - Mathf.Pow(1 - phase, 2));
                // 등장 직후 크게 튀고, 이후 포즈마다 작게 맥동하며 사라진다.
                float pulse = phase < .12f ? 1.35f : Range(.88f, 1.1f, sd, 5, pose);
                float radius = Range(p.orbRadiusMin, p.orbRadiusMax, sd, 6) * scale * pulse * (1 - Mathf.Pow(phase, 2.2f));
                if (radius <= 1e-4f) continue;
                AddSphere(home + drift, radius);
                OrbCount++;
            }
        }

        void AddSphere(Vector3 c, float r)
        {
            part += 1;
            const int lat = 6, lon = 10;
            int b = vertices.Count;
            Color id = new Color(part, 0, 0, 1);
            for (int y = 0; y <= lat; y++)
            {
                float v = y / (float)lat * Mathf.PI;
                for (int x = 0; x < lon; x++)
                {
                    float u = x / (float)lon * Mathf.PI * 2;
                    vertices.Add(c + new Vector3(Mathf.Sin(v) * Mathf.Cos(u), Mathf.Cos(v), Mathf.Sin(v) * Mathf.Sin(u)) * r);
                    colors.Add(id);
                }
            }
            for (int y = 0; y < lat; y++)
                for (int x = 0; x < lon; x++)
                {
                    int i0 = b + y * lon + x, i1 = b + y * lon + (x + 1) % lon;
                    triangles.Add(i0); triangles.Add(i1); triangles.Add(i0 + lon);
                    triangles.Add(i1); triangles.Add(i1 + lon); triangles.Add(i0 + lon);
                }
        }

        static Vector3 Direction(int sd)
        {
            float z = Range(-1, 1, sd, 90);
            float a = Range(0, Mathf.PI * 2, sd, 91);
            float r = Mathf.Sqrt(1 - z * z);
            return new Vector3(r * Mathf.Cos(a), r * Mathf.Sin(a), z);
        }

        public void Dispose()
        {
            if (Mesh != null) UnityEngine.Object.DestroyImmediate(Mesh);
        }
    }
}
