using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace JJKGame.Shibuya.EditorTools
{
    internal sealed class BlackFlashMotionMesh : IDisposable
    {
        const int Sides = 6;
        const int Rings = 37;

        public readonly BlackFlashMotionStroke Stroke;
        public readonly Mesh Mesh;
        public readonly int Index;
        public Vector3 Root { get; private set; }
        public Vector3 Midpoint { get; private set; }
        public Vector3 Tip { get; private set; }
        public float VisibleFraction { get; private set; }
        public float Fade { get; private set; }

        readonly Vector3[] centers;
        readonly float[] distances;
        readonly Vector3[] vertices = new Vector3[Rings * Sides + 2];
        readonly Vector2[] uv = new Vector2[Rings * Sides + 2];
        readonly int[] triangles = new int[(Rings - 1) * Sides * 6 + Sides * 6];

        public BlackFlashMotionMesh(BlackFlashMotionStroke stroke, int index)
        {
            Stroke = stroke;
            Index = index;
            centers = new Vector3[stroke.knots.Length];
            distances = new float[stroke.knots.Length];
            Mesh = new Mesh { name = $"Cohesion motion mesh {index}", hideFlags = HideFlags.HideAndDontSave };
            Mesh.MarkDynamic();
            Mesh.SetVertices(vertices);
            Mesh.SetUVs(0, uv);
            int triangle = 0;
            for (int ring = 0; ring < Rings - 1; ring++)
                for (int side = 0; side < Sides; side++)
                {
                    int a = ring * Sides + side;
                    int b = ring * Sides + (side + 1) % Sides;
                    triangles[triangle++] = a;
                    triangles[triangle++] = b;
                    triangles[triangle++] = a + Sides;
                    triangles[triangle++] = b;
                    triangles[triangle++] = b + Sides;
                    triangles[triangle++] = a + Sides;
                }
            for (int side = 0; side < Sides; side++)
            {
                int next = (side + 1) % Sides;
                triangles[triangle++] = Rings * Sides;
                triangles[triangle++] = next;
                triangles[triangle++] = side;
                triangles[triangle++] = Rings * Sides + 1;
                triangles[triangle++] = (Rings - 1) * Sides + side;
                triangles[triangle++] = (Rings - 1) * Sides + next;
            }
            Mesh.SetIndices(triangles, MeshTopology.Triangles, 0, false);
        }

        public bool Sample(float age, BlackFlashMotionProfile profile, int seed)
        {
            var stroke = Stroke;
            VisibleFraction = Fade = 0;
            if (!stroke.enabled || age < stroke.start || age >= stroke.end)
                return false;

            float phase = Mathf.InverseLerp(stroke.start, stroke.end, age);
            float growth = Value(profile.growth, (age - stroke.start) / Mathf.Max(.002f, stroke.extension));
            float deformation = Value(profile.deformation, phase);
            float retreat = Value(profile.recession, 1 - (stroke.end - age) / Mathf.Max(.002f, stroke.retract));
            float extension = Mathf.Lerp(Mathf.Clamp(stroke.initialLength, .04f, 1), 1, growth);
            // The growth and recession envelopes can overlap with short, edited lifetimes.
            VisibleFraction = extension * (1 - retreat);
            Fade = 1 - VisibleFraction;
            var drift = stroke.anchored ? Vector3.zero : stroke.drift * deformation;
            var knots = stroke.knots;
            for (int i = 0; i < knots.Length; i++)
            {
                centers[i] = Vector3.Lerp(knots[i].initial, knots[i].reformed, deformation) + drift;
                if (i == 0 && stroke.anchored)
                    centers[i] = Vector3.zero;
                if (i > 0)
                    distances[i] = distances[i - 1] + Vector3.Distance(centers[i - 1], centers[i]);
            }

            float pathLength = distances[distances.Length - 1];
            if (pathLength * VisibleFraction < .001f)
                return false;

            Root = centers[0];
            Midpoint = Point(pathLength * VisibleFraction * .5f, out _, out _);
            Tip = Point(pathLength * VisibleFraction, out _, out _);
            // The visible interval is closed by a real cap. Its UV still uses the full path's coordinates.
            float openingWidth = Mathf.Lerp(.72f, 1, growth);
            Vector3 normal = Vector3.zero;
            for (int ring = 0; ring < Rings; ring++)
            {
                float u = ring / (Rings - 1f) * VisibleFraction;
                float d = u * pathLength;
                Vector3 center = Point(d, out int knot, out float t);
                float step = pathLength / (Rings - 1);
                Vector3 tangent = (Point(d + step * .5f, out _, out _) - Point(d - step * .5f, out _, out _)).normalized;
                if (tangent.sqrMagnitude < .1f)
                    tangent = Vector3.right;
                normal = Vector3.ProjectOnPlane(normal, tangent).normalized;
                if (normal.sqrMagnitude < .1f)
                    normal = Vector3.Cross(tangent, Mathf.Abs(tangent.z) < .95f ? Vector3.forward : Vector3.up).normalized;
                var roll = Quaternion.AngleAxis(Mathf.Lerp(knots[knot].roll, knots[knot + 1].roll, t), tangent);
                Vector3 widthAxis = roll * normal;
                Vector3 depthAxis = Vector3.Cross(tangent, widthAxis);
                float width = Mathf.Max(.001f, Mathf.Lerp(knots[knot].width, knots[knot + 1].width, t)) * openingWidth;
                float thickness = Mathf.Max(.004f, stroke.thickness) * openingWidth;
                float edge = 1 + .08f * Mathf.Sin(u * 26 + (seed % 127) + Index * 2.7f);
                float taper = Mathf.Lerp(.16f, 1, Mathf.Clamp01((VisibleFraction - u) * 10));
                for (int side = 0; side < Sides; side++)
                {
                    float angle = Mathf.PI * 2 * side / Sides;
                    int index = ring * Sides + side;
                    vertices[index] = center + taper * edge *
                        (widthAxis * (Mathf.Cos(angle) * width) + depthAxis * (Mathf.Sin(angle) * thickness));
                    uv[index] = new Vector2(u, side / (float)Sides);
                }
            }
            vertices[vertices.Length - 2] = Root;
            vertices[vertices.Length - 1] = Tip;
            uv[uv.Length - 2] = new Vector2(0, .5f);
            uv[uv.Length - 1] = new Vector2(VisibleFraction, .5f);
            Mesh.SetVertices(vertices, 0, vertices.Length, MeshUpdateFlags.DontRecalculateBounds);
            Mesh.SetUVs(0, uv);
            Mesh.RecalculateBounds();
            return true;
        }

        Vector3 Point(float distance, out int segment, out float t)
        {
            segment = 0;
            while (segment < centers.Length - 2 && distance > distances[segment + 1])
                segment++;
            t = Mathf.InverseLerp(distances[segment], distances[segment + 1], distance);
            return Vector3.Lerp(centers[segment], centers[segment + 1], t);
        }

        internal static float Value(AnimationCurve curve, float time)
        {
            float t = Mathf.Clamp01(time);
            return Mathf.Clamp01(curve != null && curve.length > 0 ? curve.Evaluate(t) : t);
        }

        public void Dispose() => UnityEngine.Object.DestroyImmediate(Mesh);
    }
}
