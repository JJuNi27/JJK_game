using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    internal sealed class BlackFlashV9TimingResidue : IDisposable
    {
        internal const float Start = .249f;
        readonly Mesh mesh;
        readonly Material ink;
        readonly List<Vector3> vertices = new();
        readonly List<Color> colors = new();
        readonly List<Vector2> uv = new();
        readonly List<int> triangles = new();
        readonly Vector3[] points = new Vector3[7];
        internal int Pulses { get; private set; }
        internal int ActiveContacts { get; private set; }

        internal BlackFlashV9TimingResidue(Transform parent, Shader shader)
        {
            var item = new GameObject("V9 Timing 잔류") { layer = BlackFlashClaudeV9Geometry.InkLayer, hideFlags = HideFlags.HideAndDontSave };
            item.transform.SetParent(parent, false);
            mesh = new Mesh { name = "V9 Timing residue", hideFlags = HideFlags.HideAndDontSave };
            mesh.MarkDynamic();
            ink = new Material(shader) { name = "V9 Timing residue mask", hideFlags = HideFlags.HideAndDontSave };
            ink.SetFloat("_InkEdge", .32f);
            ink.SetFloat("_InkTip", .15f);
            ink.SetFloat("_InkScale", 12);
            item.AddComponent<MeshFilter>().sharedMesh = mesh;
            item.AddComponent<MeshRenderer>().sharedMaterial = ink;
        }

        internal void Sample(V9TimingMotion motion, float time, BlackFlashV9TimingProfile p, bool enabled)
        {
            vertices.Clear(); colors.Clear(); uv.Clear(); triangles.Clear();
            Pulses = ActiveContacts = 0;
            if (enabled)
                for (int hit = 0; hit < motion.contacts.Length; hit++)
                {
                    int before = Pulses;
                    var contact = motion.contacts[hit];
                    Emit(contact, hit, time - contact.time, p);
                    if (Pulses > before) ActiveContacts++;
                }
            mesh.Clear();
            if (vertices.Count == 0) return;
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(triangles, 0);
        }

        void Emit(V9TimingContact contact, int hit, float age, BlackFlashV9TimingProfile p)
        {
            float end = Mathf.Clamp(p.residueEnd, .7f, 1.3f);
            if (age < Start || age >= end) return;
            float gap = Mathf.Clamp(p.pulseGap, .055f, .16f);
            var rotation = Quaternion.FromToRotation(Vector3.right, contact.direction.normalized);
            float facing = Mathf.Clamp(p.pulseScale, .5f, 1.7f);
            float birth = Start;
            for (int i = 0; birth < end && birth <= age; i++)
            {
                int seed = hit * 1021 + 137 * i + 61;
                float flow = Mathf.InverseLerp(Start, end, birth);
                float span = gap * Mathf.Lerp(.86f, 1.72f, flow) * Mathf.Lerp(.91f, 1.12f, Hash(seed, 15));
                float life = Mathf.Min(end - birth, span * Mathf.Lerp(.85f, .59f, flow));
                float next = birth + span;
                float phase = (age - birth) / Mathf.Max(.001f, life);
                if (phase < 1)
                {
                    Arc(contact.point, rotation, seed, phase, flow, facing, p.fade, false);
                    if (flow < .58f && phase >= .19f)
                        Arc(contact.point, rotation, seed + 791, Mathf.InverseLerp(.19f, 1, phase), flow, facing, p.fade, true);
                }
                birth = next;
            }
        }

        void Arc(Vector3 origin, Quaternion rotation, int seed, float phase, float flow, float scale, float fade, bool satellite)
        {
            float envelope = Mathf.Pow(1 - phase, Mathf.Clamp(fade, .6f, 2.2f));
            float kick = Mathf.Lerp(.66f, 1, Mathf.SmoothStep(0, 1, phase * 5));
            float diminish = Mathf.Lerp(1, .53f, flow) * (satellite ? .69f : 1) * scale;
            float side = Hash(seed, 2) < .5f ? -1 : 1;
            // Directional drift inherits the strike. Its anchor stays in the impact volume as fighters recover.
            Vector3 center = new Vector3(.24f + Hash(seed, 3) * (1.04f + flow * .59f), -.28f + Hash(seed, 4) * .71f,
                side * (.22f + Hash(seed, 5) * .78f));
            center += new Vector3(.31f, -.13f, side * .15f) * phase;
            var turn = Quaternion.Euler(Signed(seed, 6) * 39, Signed(seed, 7) * 69, Signed(seed, 8) * 105);
            float length = Mathf.Lerp(.72f, 1.49f, Hash(seed, 9)) * diminish * kick;
            int segments = satellite ? 5 : 7;
            for (int j = 0; j < segments; j++)
            {
                float u = j / (segments - 1f);
                float bend = Mathf.Sin(u * 3.4f) * .29f + Signed(seed, 21 + j) * .18f;
                var local = center + turn * new Vector3((u - .5f) * length,
                    length * (bend + Mathf.Sin(phase * 11 + j * 1.8f) * .072f), Signed(seed, 33 + j) * length * .27f);
                local.y = Mathf.Max(local.y, -.77f);
                points[j] = origin + rotation * local;
            }
            int first = vertices.Count;
            Vector3 across = rotation * Vector3.up;
            float gain = Mathf.Lerp(.35f, 1, envelope);
            for (int j = 0; j < segments; j++)
            {
                float u = j / (segments - 1f);
                Vector3 tangent = (points[Mathf.Min(segments - 1, j + 1)] - points[Mathf.Max(0, j - 1)]).normalized;
                across = Vector3.ProjectOnPlane(across, tangent).normalized;
                if (across.sqrMagnitude < .1f)
                    across = Vector3.Cross(tangent, Mathf.Abs(tangent.y) < .9f ? Vector3.up : Vector3.right).normalized;
                Vector3 binormal = Vector3.Cross(tangent, across);
                float taper = j == 0 || j == segments - 1 ? .14f : Mathf.Lerp(.45f, 1, Hash(seed, 60 + j));
                float width = .068f * diminish * gain * taper;
                for (int k = 0; k < 4; k++)
                {
                    Vector3 offset = (k == 0 ? across : k == 1 ? binormal * .65f : k == 2 ? -across : -binormal * .65f) * width;
                    vertices.Add(points[j] + offset);
                    colors.Add(new Color(.5f, Mathf.Lerp(.22f, .9f, envelope), .05f + Hash(seed, 12) * .9f, gain));
                    uv.Add(new Vector2(u, k % 2 == 0 ? .77f : .22f));
                    if (j == segments - 1) continue;
                    int a = first + j * 4 + k, b = first + j * 4 + (k + 1) % 4;
                    triangles.Add(a); triangles.Add(b); triangles.Add(b + 4);
                    triangles.Add(a); triangles.Add(b + 4); triangles.Add(a + 4);
                }
            }
            Pulses++;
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
