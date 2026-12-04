using System;
using System.Collections.Generic;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools {
    // Authored polylines, not sampled from G. Each closed fragment has a real end cap.
    public sealed class CrackleFragment:IDisposable {
        public readonly Mesh Mesh;
        public readonly int track,fragment;
        public Vector3 Root,Tip;
        public bool Alive;
        readonly CrackleTrack data;readonly int from,to;
        readonly Vector3[] vertices;readonly Vector2[] uv;readonly int[] triangles;
        const int Sides=6,Steps=3;
        public CrackleFragment(CrackleTrack t,int index,int part){data=t;track=index;fragment=part;from=part==0?0:t.cutIndex;to=part==0?t.cutIndex:t.knots.Length-1;int rings=(to-from)*Steps+1;vertices=new Vector3[rings*Sides+2];uv=new Vector2[vertices.Length];var indices=new List<int>();
            for(int r=0;r<rings-1;r++)for(int s=0;s<Sides;s++){int a=r*Sides+s,b=r*Sides+(s+1)%Sides,c=(r+1)*Sides+s,d=(r+1)*Sides+(s+1)%Sides;indices.AddRange(new[]{a,b,c,b,d,c});}
            for(int s=0;s<Sides;s++){indices.AddRange(new[]{rings*Sides,(s+1)%Sides,s});int end=(rings-1)*Sides;indices.AddRange(new[]{rings*Sides+1,end+s,end+(s+1)%Sides});}triangles=indices.ToArray();
            Mesh=new Mesh{name="Crackle owned authored closed fragment",hideFlags=HideFlags.HideAndDontSave};Mesh.MarkDynamic();
        }
        static float S(float a,float b,float x)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,x));
        public void Sample(float age,BlackFlashCrackleProfile profile,bool depth){Alive=data.enabled&&float.IsFinite(age)&&age>=data.start&&age<data.end;if(!Alive)return;
            float morph=S(data.holdUntil,data.reformUntil,age),split=S(data.cutAt,data.cutAt+profile.breakDuration,age),birth=S(data.start,data.start+data.rise,age);
            float progress=Mathf.InverseLerp(data.start,data.end,age),z=depth?(data.depthLane+data.depthTravel*profile.depthMotion.Evaluate(progress))*profile.depthStrength:0;
            int rings=(vertices.Length-2)/Sides;float whole=data.knots.Length-1;
            for(int r=0;r<rings;r++){float coordinate=from+(to-from)*r/(float)(rings-1);int k=Mathf.Min(data.knots.Length-2,Mathf.FloorToInt(coordinate));float t=coordinate-k;var a=data.knots[k];var b=data.knots[k+1];Vector3 c=Vector3.Lerp(Vector3.Lerp(a.initial,a.reformed,morph),Vector3.Lerp(b.initial,b.reformed,morph),t);
                // A fast authored opening changes width, not root-to-tip branch growth.
                float width=Mathf.Lerp(a.width,b.width,t)*Mathf.Lerp(.16f,1,birth),u=coordinate/whole;float tooth=1+.12f*Mathf.Sin(r*2.31f+profile.seed*.01f+track);width*=tooth;
                Vector3 tangent=(Vector3.Lerp(b.initial,b.reformed,morph)-Vector3.Lerp(a.initial,a.reformed,morph)).normalized;Vector3 normal=Vector3.Cross(tangent,Mathf.Abs(Vector3.Dot(tangent,Vector3.forward))>.95f?Vector3.up:Vector3.forward).normalized;Vector3 binormal=Vector3.Cross(tangent,normal).normalized;var roll=Quaternion.AngleAxis(Mathf.Lerp(a.roll,b.roll,t),tangent);normal=roll*normal;binormal=roll*binormal;
                c.z+=z;if(depth)c.z+=profile.depthStrength*Mathf.Sin(u*Mathf.PI)*(fragment==0?.22f:-.25f);
                if(fragment==1)c+=data.breakTravel*split;
                for(int s=0;s<Sides;s++){float angle=s*Mathf.PI*2/Sides;vertices[r*Sides+s]=c+normal*(Mathf.Cos(angle)*width)+binormal*(Mathf.Sin(angle)*data.thickness*Mathf.Lerp(.16f,1,birth));uv[r*Sides+s]=new Vector2(u,s/(float)Sides);}
                if(r==0){Root=c;vertices[vertices.Length-2]=c;uv[vertices.Length-2]=new Vector2(u,.5f);}if(r==rings-1){Tip=c;vertices[vertices.Length-1]=c;uv[vertices.Length-1]=new Vector2(u,.5f);}
            }
            Mesh.Clear();Mesh.vertices=vertices;Mesh.uv=uv;Mesh.triangles=triangles;Mesh.RecalculateNormals();Mesh.RecalculateBounds();
        }
        public void Dispose(){if(Mesh!=null)UnityEngine.Object.DestroyImmediate(Mesh);}
    }
}
