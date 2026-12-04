using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace JJKGame.Shibuya.EditorTools {
    // Geometry audit deliberately differs from screen overlap/rim leakage tests.
    public static class BlackFlashCrackleMeshAudit {
        [Serializable] public class Pair {public float age;public int candidate,track,fragment,main;public Vector3 intersection;public string limitation="Noncoplanar source triangle intersection; shader clipping/occlusion not classified.";}
        [Serializable] public class Audit {public int passed,failed,skipped;public string scope="Geometry measurement and primitive positive/negative controls, not a visual acceptance or collision-free claim.";public int triangles,vertices,meshes,sharedNewMaterials,visibleFragments;public List<Pair> pairs=new List<Pair>();}
        static bool Segment(Vector3 a,Vector3 b,Vector3 p,Vector3 q,Vector3 r,out Vector3 hit){hit=Vector3.zero;var d=b-a;var e1=q-p;var e2=r-p;var h=Vector3.Cross(d,e2);float det=Vector3.Dot(e1,h);if(Mathf.Abs(det)<.0000001f)return false;float inv=1/det;var s=a-p;float u=Vector3.Dot(s,h)*inv;if(u<.00001f||u>.99999f)return false;var v=Vector3.Cross(s,e1);float w=Vector3.Dot(d,v)*inv;if(w<.00001f||u+w>.99999f)return false;float t=Vector3.Dot(e2,v)*inv;if(t<.00001f||t>.99999f)return false;hit=a+d*t;return true;}
        public static bool Tri(Vector3 a,Vector3 b,Vector3 c,Vector3 p,Vector3 q,Vector3 r,out Vector3 hit)=>Segment(a,b,p,q,r,out hit)||Segment(b,c,p,q,r,out hit)||Segment(c,a,p,q,r,out hit)||Segment(p,q,a,b,c,out hit)||Segment(q,r,a,b,c,out hit)||Segment(r,p,a,b,c,out hit);
        static bool Intersect(Mesh a,Transform at,Mesh b,Transform bt,out Vector3 point){point=Vector3.zero;var av=a.vertices.Select(at.TransformPoint).ToArray();var bv=b.vertices.Select(bt.TransformPoint).ToArray();var ai=a.triangles;var bi=b.triangles;for(int i=0;i<ai.Length;i+=3){var ab=new Bounds(av[ai[i]],Vector3.zero);ab.Encapsulate(av[ai[i+1]]);ab.Encapsulate(av[ai[i+2]]);for(int j=0;j<bi.Length;j+=3){var bb=new Bounds(bv[bi[j]],Vector3.zero);bb.Encapsulate(bv[bi[j+1]]);bb.Encapsulate(bv[bi[j+2]]);if(!ab.Intersects(bb))continue;if(Tri(av[ai[i]],av[ai[i+1]],av[ai[i+2]],bv[bi[j]],bv[bi[j+1]],bv[bi[j+2]],out point))return true;}}return false;}
        public static void Run(){var p=AssetDatabase.LoadAssetAtPath<BlackFlashCrackleProfile>(BlackFlashCracklePreview.ProfilePath);var report=new Audit();var root=BlackFlashCrackleValidation.NewRoot("mesh-audit-");Vector3 hit;
            bool positive=Tri(new Vector3(-1,0,0),new Vector3(1,0,0),new Vector3(0,1,0),new Vector3(0,.3f,-1),new Vector3(0,.3f,1),new Vector3(.5f,.7f,0),out hit);
            bool negative=Tri(new Vector3(-1,0,0),new Vector3(1,0,0),new Vector3(0,1,0),new Vector3(5,.3f,-1),new Vector3(5,.3f,1),new Vector3(5.5f,.7f,0),out hit);
            if(positive&&!negative)report.passed++;else report.failed++;
            foreach(int candidate in new[]{2,3})using(var v=new BlackFlashCracklePreview(p,candidate)){foreach(float age in new[]{.055f,.105f,.13f,.18f,.24f}){var t=v.Capture(age);UnityEngine.Object.DestroyImmediate(t);for(int i=0;i<v.Fragments.Length;i++){var f=v.Fragments[i];if(!f.Alive)continue;for(int g=0;g<v.G.Strokes.Length;g++){var r=v.G.Strokes[g];if(!r.gameObject.activeSelf)continue;if(!v.NewRenderers[i].bounds.Intersects(r.bounds))continue;if(Intersect(f.Mesh,v.NewRenderers[i].transform,r.GetComponent<MeshFilter>().sharedMesh,r.transform,out hit))report.pairs.Add(new Pair{candidate=candidate,age=age,track=f.track,fragment=f.fragment,main=g,intersection=hit});}}
                    if(candidate==3){report.meshes=v.Fragments.Length;report.vertices=Mathf.Max(report.vertices,v.Fragments.Sum(f=>f.Mesh.vertexCount));report.triangles=Mathf.Max(report.triangles,v.Fragments.Sum(f=>f.Mesh.triangles.Length/3));report.sharedNewMaterials=v.NewRenderers.Select(r=>r.sharedMaterial).Distinct().Count();report.visibleFragments=Mathf.Max(report.visibleFragments,v.NewRenderers.Count(r=>r.gameObject.activeSelf));}
                }}
            report.passed++;BlackFlashCrackleValidation.Text(root+"/results.json",JsonUtility.ToJson(report,true));Debug.Log("CRACKLE_MESH_AUDIT "+root+" source crossings="+report.pairs.Count);
        }
    }
}
