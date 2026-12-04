using System;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools {
    public sealed class CohesionPart:IDisposable {
        public readonly CrackleFragment fragment;
        public readonly CrackleTrack data;
        public readonly int index,part;
        public readonly bool core;
        public CohesionPart(CrackleTrack t,int index,int part,bool core){data=t;this.index=index;this.part=part;this.core=core;fragment=new CrackleFragment(t,index,part);fragment.Mesh.name="Cohesion owned "+(core?"core":"long")+" fragment";}
        public void Sample(float age,BlackFlashCrackleProfile source,BlackFlashCohesionProfile profile,bool connected,bool dynamic,CohesionRole role){
            fragment.Sample(age,source,true);if(!fragment.Alive)return;if(!connected)return;
            var mesh=fragment.Mesh;var vs=mesh.vertices;var uv=mesh.uv;int rings=(vs.Length-2)/6;
            float split=Mathf.SmoothStep(0,1,Mathf.InverseLerp(data.cutAt,data.cutAt+source.breakDuration,age));
            var undo=part==1?data.breakTravel*split:Vector3.zero;
            float morph=Mathf.SmoothStep(0,1,Mathf.InverseLerp(data.holdUntil,data.reformUntil,age));
            float progress=Mathf.InverseLerp(data.start,data.end,age);
            var root=Vector3.Lerp(data.knots[0].initial,data.knots[0].reformed,morph);root.z+=(data.depthLane+data.depthTravel*source.depthMotion.Evaluate(progress))*source.depthStrength;
            bool extend=core?profile.cores[index].parentLong<0:role==CohesionRole.Connected;
            float grow=dynamic&&extend?Mathf.Lerp(profile.outburstInitialLength,1,Mathf.SmoothStep(0,1,Mathf.InverseLerp(data.start,data.start+profile.outburstDuration,age))):1;
            var drift=dynamic&&!core&&role==CohesionRole.Independent?new Vector3(index%2==0?-.75f:.65f,.45f,0)*profile.reignitionTravel*Mathf.SmoothStep(0,1,progress):Vector3.zero;
            for(int r=0;r<rings;r++){
                float u=uv[r*6].x;Vector3 original=Vector3.zero;for(int s=0;s<6;s++)original+=vs[r*6+s];original/=6;
                Vector3 center=original-undo;
                // Same continuous depth function on both sides of a joint: no +/- fragment offset.
                center.z-=source.depthStrength*Mathf.Sin(u*Mathf.PI)*(part==0?.22f:-.25f);
                center.z+=source.depthStrength*Mathf.Sin(u*Mathf.PI)*.10f;
                center=root+(center-root)*grow+drift;
                for(int s=0;s<6;s++)vs[r*6+s]=center+(vs[r*6+s]-original);
                if(r==0){fragment.Root=center;vs[vs.Length-2]=center;}
                if(r==rings-1){fragment.Tip=center;vs[vs.Length-1]=center;}
            }
            mesh.vertices=vs;mesh.RecalculateNormals();mesh.RecalculateBounds();
        }
        public void Dispose()=>fragment.Dispose();
    }
}
