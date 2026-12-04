using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    internal sealed class BlackFlashFullGeometry : IDisposable
    {
        readonly BlackFlashFullProfile profile;
        readonly BlackFlashMotionProfile motion;
        readonly BlackFlashMotionMesh[] paths;
        readonly MeshRenderer[] pathRenderers;
        readonly Mesh debris;
        readonly MeshRenderer debrisRenderer;
        readonly LineRenderer[] arcs;
        readonly Debris[] fragments;
        readonly List<Vector3> vertices = new List<Vector3>(200);
        readonly List<int> triangles = new List<int>(600);
        readonly MaterialPropertyBlock properties = new MaterialPropertyBlock();

        static readonly Vector3[] Tetra = {
            new Vector3(-1,-.38f,-.43f), new Vector3(.77f,-.63f,-.41f),
            new Vector3(.10f,.71f,-.36f), new Vector3(.19f,.02f,.68f)
        };
        static readonly int[] Faces = {0,2,1,0,1,3,1,2,3,2,0,3};
        static readonly Vector3[][] ArcPoints = {
            new[] {new Vector3(.16f,-.17f,-.38f),new Vector3(.69f,-.37f,-.82f),new Vector3(1.02f,-.19f,-1.21f),
                new Vector3(1.34f,-.45f,-1.48f),new Vector3(1.98f,-.22f,-1.97f),new Vector3(2.41f,-.38f,-2.32f)},
            new[] {new Vector3(-.17f,.21f,.48f),new Vector3(-.69f,.41f,.98f),new Vector3(-.86f,.24f,1.25f),
                new Vector3(-1.39f,.65f,1.63f),new Vector3(-1.74f,.57f,2.27f),new Vector3(-2.37f,.75f,2.65f)},
            new[] {new Vector3(.07f,-.25f,.04f),new Vector3(-.21f,-.59f,-.18f),new Vector3(.08f,-.82f,-.48f),
                new Vector3(-.25f,-.92f,-.85f),new Vector3(-.15f,-1.13f,-1.14f)},
            new[] {new Vector3(-.86f,.24f,1.25f),new Vector3(-1.03f,.16f,1.54f),new Vector3(-1.27f,-.19f,1.74f),
                new Vector3(-1.88f,-.22f,2.15f)}
        };
        static readonly Vector2[] ArcWindows={new Vector2(0,.39f),new Vector2(.27f,.70f),new Vector2(.64f,1),new Vector2(.30f,.58f)};

        struct Debris
        {
            public Vector3 offset, velocity, rotation;
            public float size, ignition, lifetime;
        }

        public IReadOnlyList<BlackFlashMotionMesh> Paths => paths;
        public int PeakVertices { get; private set; }

        public BlackFlashFullGeometry(BlackFlashFullProfile profile, Transform parent, Material mask, Material electricity)
        {
            this.profile=profile;
            motion=ScriptableObject.CreateInstance<BlackFlashMotionProfile>();
            motion.hideFlags=HideFlags.HideAndDontSave;
            var valid=profile.ruptures.Where(s=>s?.knots!=null&&s.knots.Length>=2&&s.knots.All(k=>k!=null)).ToArray();
            paths=new BlackFlashMotionMesh[valid.Length];
            pathRenderers=new MeshRenderer[valid.Length];
            for(int i=0;i<valid.Length;i++)
            {
                paths[i]=new BlackFlashMotionMesh(valid[i],i);
                paths[i].Mesh.name=$"Full Flash path {i}";
                pathRenderers[i]=MeshObject(parent,paths[i].Mesh,mask,$"Full Flash rupture {i}");
            }
            debris=new Mesh { name="Full Flash debris",hideFlags=HideFlags.HideAndDontSave };
            debris.MarkDynamic();
            debrisRenderer=MeshObject(parent,debris,mask,"Full Flash debris renderer");
            Tag(debrisRenderer,4,0);
            fragments=MakeDebris(profile.seed);
            arcs=new LineRenderer[ArcPoints.Length];
            for(int i=0;i<arcs.Length;i++)
            {
                var go=Child(parent,$"Full Flash arc {i}",BlackFlashMotionAccents.Layer);
                var line=go.AddComponent<LineRenderer>();
                line.sharedMaterial=electricity;
                line.alignment=LineAlignment.View;
                line.textureMode=LineTextureMode.Stretch;
                line.widthCurve=new AnimationCurve(new Keyframe(0,.28f),new Keyframe(.19f,1),new Keyframe(.78f,.55f),new Keyframe(1,.02f));
                line.useWorldSpace=false;
                line.shadowCastingMode=ShadowCastingMode.Off;
                line.positionCount=ArcPoints[i].Length;
                arcs[i]=line;
            }
        }

        static GameObject Child(Transform parent,string name,int layer)
        {
            var go=new GameObject(name) { hideFlags=HideFlags.HideAndDontSave,layer=layer };
            go.transform.SetParent(parent,false);
            return go;
        }

        static MeshRenderer MeshObject(Transform parent,Mesh mesh,Material material,string name)
        {
            var go=Child(parent,name,31);
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=go.AddComponent<MeshRenderer>();
            r.sharedMaterial=material;
            r.shadowCastingMode=ShadowCastingMode.Off;
            r.receiveShadows=false;
            return r;
        }

        void Tag(Renderer renderer,int kind,float accent)
        {
            properties.Clear();
            properties.SetFloat("_Kind",kind);
            properties.SetFloat("_Accent",accent);
            renderer.SetPropertyBlock(properties);
        }

        static Debris[] MakeDebris(int seed)
        {
            var random=new System.Random(seed);
            float Range(float a,float b)=>Mathf.Lerp(a,b,(float)random.NextDouble());
            var data=new Debris[50];
            for(int i=0;i<data.Length;i++)
            {
                var direction=new Vector3(Range(-1,.96f),Range(-.8f,.64f),Range(-.94f,.93f)).normalized;
                var flow=(direction+new Vector3(.48f,.03f,-.33f)).normalized;
                data[i]=new Debris {
                    offset=direction*Range(.12f,.94f),velocity=flow*Range(.36f,1.20f),
                    rotation=new Vector3(Range(-250,260),Range(-205,220),Range(-250,220)),
                    size=Range(.35f,1.4f),ignition=Range(0,.09f),lifetime=Range(.23f,.61f)
                };
            }
            return data;
        }

        public void Sample(float age,bool ruptures,bool chips)
        {
            float local=profile.l7.At(age,.41f);
            float scale=profile.size*profile.l7.size;
            float step=profile.poseStep*(.41f/Mathf.Max(.01f,profile.l7.lifetime));
            int count=0;
            for(int i=0;i<paths.Length;i++)
            {
                var path=paths[i];
                var s=path.Stroke;
                float pose=local;
                // Only the sustained heavy silhouette holds a pose; roots, growth and tip recession stay chronological.
                float holdStart=s.start+s.extension, holdEnd=s.end-s.retract;
                if (!s.core&&step>0&&local>=holdStart&&local<holdEnd)
                    pose=holdStart+Mathf.Floor((local-holdStart)/step)*step;
                bool show=ruptures&&path.Sample(pose,motion,profile.seed);
                var r=pathRenderers[i];
                r.gameObject.SetActive(show);
                if (!show) continue;
                r.transform.localScale=Vector3.one*scale;
                float phase=Mathf.InverseLerp(s.start,s.end,local);
                float shine=Mathf.Lerp(1.15f,.42f,phase) * (s.core?.71f:1) *
                    (1+.13f*Mathf.Sin(pose*91+i*2.3f));
                Tag(r,3,shine*profile.l7.strength);
                count+=path.Mesh.vertexCount;
            }

            debrisRenderer.gameObject.SetActive(chips);
            if (chips)
            {
                PopulateDebris(profile.l5.At(age,.64f));
                debrisRenderer.transform.localScale=Vector3.one*(profile.size*profile.l5.size);
                count+=debris.vertexCount;
            }
            PeakVertices=Mathf.Max(PeakVertices,count);
        }

        void PopulateDebris(float age)
        {
            vertices.Clear();
            triangles.Clear();
            for(int i=0;i<Mathf.Clamp(profile.debrisCount,0,fragments.Length);i++)
            {
                Debris f=fragments[i];
                float t=age-f.ignition;
                if(t<0||t>=f.lifetime) continue;
                float air=Mathf.Max(0,t-profile.debrisHold);
                float settle=t/f.lifetime;
                Vector3 center=f.offset*(.72f+.17f*Mathf.Sin(t*35+i))+
                    f.velocity*(profile.debrisSpeed*air*(1-.45f*settle))+
                    Vector3.down*(3.1f*air*air);
                float radius=f.size*profile.debrisSize*Mathf.Lerp(1,.12f,settle*settle)*
                    Mathf.Min(1.5f,profile.l5.strength);
                Quaternion rotation=Quaternion.Euler(f.rotation*(.19f+t*1.55f));
                foreach(int face in Faces) triangles.Add(vertices.Count+face);
                foreach(var point in Tetra) vertices.Add(center+rotation*point*radius);
            }
            debris.Clear();
            debris.SetVertices(vertices);
            debris.SetTriangles(triangles,0);
        }

        public bool SampleArcs(float age,bool enabled,RenderTexture visibility)
        {
            float t=profile.l6.Phase(age);
            bool any=false;
            for(int i=0;i<arcs.Length;i++)
            {
                var line=arcs[i];
                var window=ArcWindows[i];
                bool show=enabled&&t>=window.x&&t<window.y&&(i==3?profile.arcCount>=2:i<profile.arcCount);
                line.gameObject.SetActive(show);
                if (!show) continue;
                any=true;
                float phase=Mathf.InverseLerp(window.x,window.y,t);
                float intensity=Mathf.Clamp01((1-phase)*2.3f)*Mathf.Lerp(1,.44f,phase);
                float scale=profile.size*profile.l6.size;
                var source=ArcPoints[i];
                int count=source.Length;
                for(int k=0;k<count;k++)
                {
                    float grow=Mathf.Lerp(.47f,1,Mathf.SmoothStep(0,1,Mathf.Clamp01(phase*5)));
                    float u=k/(float)(count-1);
                    Vector3 wave=Vector3.up*(Mathf.Sin(phase*5+k*3.7f)*.10f*u);
                    line.SetPosition(k,(Vector3.LerpUnclamped(source[0],source[k],grow)+wave)*scale);
                }
                line.widthMultiplier=profile.arcWidth*scale*(i==3?.63f:1)*Mathf.Lerp(1,.28f,phase);
                properties.Clear();
                properties.SetTexture("_Visibility",visibility);
                properties.SetColor("_ArcColor",profile.arcColor);
                properties.SetFloat("_Intensity",intensity*profile.l6.strength);
                line.SetPropertyBlock(properties);
            }
            return any;
        }

        public void Dispose()
        {
            foreach(var path in paths) path.Dispose();
            Object.DestroyImmediate(debris);
            Object.DestroyImmediate(motion);
        }
    }
}
