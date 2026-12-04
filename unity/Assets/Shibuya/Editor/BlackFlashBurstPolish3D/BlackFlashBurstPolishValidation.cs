using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    // Technical assertions and deterministic offline Edit Mode captures, not artistic approval.
    public static class BlackFlashBurstPolishValidation
    {
        [Serializable] public sealed class Check {public string name,result,detail;}
        [Serializable] public sealed class Metric {public string name;public float value;}
        [Serializable] public sealed class Report {
            public int passed,failed,skipped;
            public string scope="Independent Edit Mode preview, deterministic age samples; no gameplay Play Mode or real-time FPS claim";
            public List<Check> checks=new List<Check>();public List<Metric> metrics=new List<Metric>();
        }
        static string root,sourceJson;static Report report;static BlackFlashBurstPolishProfile profile;
        static int sceneRoots;static bool sceneDirty;
        public static void Run()
        {
            string parent="Logs/ShibuyaPass4HBurstPolishQA/20261102";int n=1;
            while(Directory.Exists(Path.Combine(parent,"run-"+n.ToString("D3"))))n++;
            root=Path.Combine(parent,"run-"+n.ToString("D3"));Directory.CreateDirectory(root);report=new Report();
            var scene=SceneManager.GetActiveScene();sceneRoots=scene.rootCount;sceneDirty=scene.isDirty;
            Test("NewFbxMorphAndReferences",Import);
            if(report.failed==0){
                Test("BasePixelIdentityAndFactorIsolation",Isolation);
                Test("IndependentTempoActualMorphAndEarlyBreakup",Tempo);
                Test("FragmentsSurfaceAnchorsTravelMorphAndReset",Fragments);
                Test("AllViewsAndLayerVisibility",Views);
                Test("RepeatedCleanupAndSourceSceneIsolation",Cleanup);
            }
            Save();Debug.Log("BURST_POLISH_QA "+root+" "+JsonUtility.ToJson(report));
        }
        static void Save()=>File.WriteAllText(Path.Combine(root,"results.json"),JsonUtility.ToJson(report,true));
        static void Test(string name,Action action){try{action();report.passed++;report.checks.Add(new Check{name=name,result="PASS",detail="All assertions reached"});}catch(Exception e){report.failed++;report.checks.Add(new Check{name=name,result="FAIL",detail=e.ToString()});Debug.LogException(e);}Save();}
        static void Require(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
        static void Value(string name,float value)=>report.metrics.Add(new Metric{name=name,value=value});
        static int Dark(Texture2D t)=>t.GetPixels32().Count(p=>p.r<35&&p.g<35&&p.b<35);
        static int Difference(Texture2D a,Texture2D b)=>a.GetPixels32().Zip(b.GetPixels32(),(x,y)=>!x.Equals(y)).Count(v=>v);
        static void Write(string path,Texture2D t){path=Path.Combine(root,path);Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllBytes(path,t.EncodeToPNG());}
        static void Capture(BlackFlashBurstPolishPreview p,string path,float age,float yaw=0,float pitch=18.435f,int layer=0){var t=p.Capture(age,yaw,pitch,layer);try{Write(path,t);}finally{Object.DestroyImmediate(t);}}
        static void Import()
        {
            string path=BlackFlashBurstPolishPreview.Folder+"BlackRuptureFragments.fbx";
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);var importer=(ModelImporter)AssetImporter.GetAtPath(path);
            Require(importer!=null,"New fragment importer missing");importer.importBlendShapes=true;importer.importAnimation=false;importer.isReadable=true;importer.addCollider=false;importer.weldVertices=false;importer.materialImportMode=ModelImporterMaterialImportMode.None;importer.SaveAndReimport();
            var model=AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var source=AssetDatabase.LoadAssetAtPath<BlackFlashBurst3DProfile>(BlackFlashBurst3DPreview.ProfilePath);
            Require(model!=null&&source!=null&&source.shader!=null&&!ShaderUtil.ShaderHasError(source.shader),"Reference or shader failure");
            sourceJson=EditorJsonUtility.ToJson(source,true);
            profile=AssetDatabase.LoadAssetAtPath<BlackFlashBurstPolishProfile>(BlackFlashBurstPolishPreview.ProfilePath);
            if(profile==null){profile=ScriptableObject.CreateInstance<BlackFlashBurstPolishProfile>();profile.source=source;profile.fragmentModel=model;AssetDatabase.CreateAsset(profile,BlackFlashBurstPolishPreview.ProfilePath);AssetDatabase.SaveAssetIfDirty(profile);}
            Require(profile.source==source&&profile.fragmentModel==model,"Existing QA links differ; do not overwrite");
            var parts=model.GetComponentsInChildren<SkinnedMeshRenderer>(true);Require(parts.Length==6&&!model.GetComponentsInChildren<Collider>(true).Any(),"Six visual-only authored strokes expected");
            int vertices=0,triangles=0;
            foreach(var p in parts){var m=p.sharedMesh;vertices+=m.vertexCount;triangles+=m.triangles.Length/3;
                int w=BlackFlashBurst3DPreview.ShapeIndex(m,"Whip");Require(w>=0,"Whip morph missing");var delta=new Vector3[m.vertexCount];m.GetBlendShapeFrameVertices(w,0,delta,null,null);Require(delta.Max(v=>v.magnitude)>.04f,"No substantial authored Whip morph");
                Require(m.vertices.All(v=>float.IsFinite(v.x)&&float.IsFinite(v.y)&&float.IsFinite(v.z)),"Nonfinite vertex");
            }
            Value("newFragmentVertices",vertices);Value("newFragmentTriangles",triangles);
        }
        static void Isolation()
        {
            using(var old=new BlackFlashBurst3DPreview(profile.source))using(var b=new BlackFlashBurstPolishPreview(profile,0))using(var f=new BlackFlashBurstPolishPreview(profile,2))using(var t=new BlackFlashBurstPolishPreview(profile,1))using(var tf=new BlackFlashBurstPolishPreview(profile,3)){
                foreach(float age in new[]{.012f,.055f,.13f,.24f}){
                    var a=old.Capture(0,age,0,18.435f);var bb=b.Capture(age);var ff=f.Capture(age,0,18.435f,1);var tt=t.Capture(age,0,18.435f,1);var tff=tf.Capture(age,0,18.435f,1);
                    try{int baseDiff=Difference(a,bb),fDiff=Difference(bb,ff),tfDiff=Difference(tt,tff);Value("BASEOriginalChangedPixels/"+age,baseDiff);Value("FBodyChangedPixels/"+age,fDiff);Value("TFvsTBodyChangedPixels/"+age,tfDiff);
                        Require(baseDiff==0&&fDiff==0&&tfDiff==0,"Original output or T/F factor isolation changed");
                    }finally{foreach(var img in new[]{a,bb,ff,tt,tff})Object.DestroyImmediate(img);}
                }
                Require(EditorJsonUtility.ToJson(profile.source,true)==sourceJson,"Source asset changed");
            }
        }
        static void Tempo()
        {
            using(var b=new BlackFlashBurstPolishPreview(profile,0))using(var t=new BlackFlashBurstPolishPreview(profile,1)){
                t.Sample(.012f,1);var weights=t.Body.Parts.Select(p=>p.GetBlendShapeWeight(BlackFlashBurst3DPreview.ShapeIndex(p.sharedMesh,"Peak"))).ToArray();
                Value("tempoPartBirthWeightSpreadAt12ms",weights.Max()-weights.Min());Require(weights.Max()-weights.Min()>10,"Independent part timings absent");
                var bi=b.Capture(.012f);var ti=t.Capture(.012f);var bl=b.Capture(.23f);var tl=t.Capture(.23f);
                try{Value("BASEBirthDark12ms",Dark(bi));Value("TBirthDark12ms",Dark(ti));Value("BASEBreakupDark230ms",Dark(bl));Value("TBreakupDark230ms",Dark(tl));Require(Dark(ti)>Dark(bi)*1.2f,"Initial ejection not earlier");Require(Dark(tl)<Dark(bl)*.75f,"Earlier breakup not visible");Write("technical/BASE-birth.png",bi);Write("technical/T-birth.png",ti);Write("technical/BASE-breakup.png",bl);Write("technical/T-breakup.png",tl);}
                finally{foreach(var img in new[]{bi,ti,bl,tl})Object.DestroyImmediate(img);}
                Require(t.Body.Root.transform.localScale==Vector3.one,"Body root scaling is not tempo variation");
                t.Sample(.04f,1);var mesh=t.Body.Parts[0].GetComponentInChildren<MeshFilter>(true).sharedMesh;var peak=mesh.vertices;
                t.Sample(.13f,1);Value("tempoVertexRms40to130ms",Mathf.Sqrt(peak.Zip(mesh.vertices,(x,y)=>(x-y).sqrMagnitude).Average()));
                Require(peak.Zip(mesh.vertices,(x,y)=>(x-y).sqrMagnitude).Average()>.0001f,"Morph geometry does not change");
                t.Sample(profile.source.endTime,0);Require(!t.Body.Root.activeSelf,"Original end-time contract changed");
            }
        }
        static void Fragments()
        {
            using(var p=new BlackFlashBurstPolishPreview(profile,3)){
                for(int i=0;i<p.Fragments.Length;i++){
                    var s=profile.strokes[i];p.Sample(s.start,2);Vector3 origin=p.Fragments[i].position;Value("anchorErrorM/"+i,Vector3.Distance(origin,p.Anchors[i]));Require(Vector3.Distance(origin,p.Anchors[i])<.00001f,"Emission not on cached actual body vertex");
                    int part=Mathf.Clamp(s.bodyPart,0,p.Body.Parts.Length-1);var bodyMesh=p.Body.Parts[part].GetComponentInChildren<MeshFilter>(true).sharedMesh;
                    Vector3 actual=p.Body.Parts[part].transform.TransformPoint(bodyMesh.vertices[p.AnchorIndices[i]]);Require(Vector3.Distance(actual,origin)<.00001f,"Anchor differs from sampled emission surface");
                    p.Sample(s.start+s.life*.15f,2);float distance=Vector3.Distance(origin,p.Fragments[i].position);Value("fragmentTravelAt15pctM/"+i,distance);Value("fragmentEarlyAverageSpeedMps/"+i,distance/(s.life*.15f));Require(distance>.2f,"Fast initial translation missing");
                    var first=p.FragmentOutputs[i].vertices;p.Sample(s.start+s.life*.5f,2);float delta=first.Zip(p.FragmentOutputs[i].vertices,(a,b)=>(a-b).sqrMagnitude).Sum();Require(delta>.0001f,"Authored Whip does not deform baked output");
                    Require(s.life<profile.source.endTime&&s.start+s.life<profile.source.endTime,"Fragment outlives body");
                    p.Sample(.5f,0);Require(p.Fragments.All(tr=>!tr.gameObject.activeSelf),"Fragments remain after end");
                    p.Sample(s.start,2);Require(Vector3.Distance(p.Fragments[i].position,origin)<.00001f,"Replay accumulated displacement");
                }
                var old=Object.Instantiate(profile);try{old.fragmentCount=0;using(var empty=new BlackFlashBurstPolishPreview(old,2))using(var b=new BlackFlashBurstPolishPreview(old,0)){
                    var a=empty.Capture(.07f);var c=b.Capture(.07f);try{Require(Difference(a,c)==0,"Count zero did not restore BASE");}finally{Object.DestroyImmediate(a);Object.DestroyImmediate(c);}
                }}finally{Object.DestroyImmediate(old);}
            }
        }
        static void Views()
        {
            for(int v=0;v<4;v++)using(var p=new BlackFlashBurstPolishPreview(profile,v)){
                string[] names={"front","diagonal","side","rear","top"};float[] yaw={0,45,90,180,0};
                for(int i=0;i<5;i++){var image=p.Capture(.055f,yaw[i],i==4?89.9f:18.435f);try{int n=Dark(image);Value("darkAt55ms/"+v+"/"+names[i],n);Require(n>800,"Body missing in view");Write("views/"+v+"-"+names[i]+".png",image);}finally{Object.DestroyImmediate(image);}}
                if(v>=2){var image=p.Capture(.075f,0,18.435f,2);try{int n=Dark(image);Value("fragmentsOnlyDark75ms/"+v,n);Require(n>30,"Fragment layer invisible");Write("layers/"+v+"-fragments.png",image);}finally{Object.DestroyImmediate(image);}}
            }
        }
        static void Cleanup()
        {
            int scenes=EditorSceneManager.previewSceneCount;
            for(int v=0;v<4;v++)using(var p=new BlackFlashBurstPolishPreview(profile,v)){for(int f=0;f<60;f++)p.Sample(f/100f,0);var image=p.Capture(.075f,45,25);Object.DestroyImmediate(image);}
            Require(EditorSceneManager.previewSceneCount==scenes,"Preview scene leak");
            Require(!Resources.FindObjectsOfTypeAll<Mesh>().Any(m=>m.name=="Polish owned sampled mesh"||m.name=="Burst3D owned sampled mesh"),"Owned mesh leak");
            Require(!Resources.FindObjectsOfTypeAll<Material>().Any(m=>m.name=="Polish owned fragment material"||m.name=="Burst3D owned material"),"Owned material leak");
            Require(!Resources.FindObjectsOfTypeAll<GameObject>().Any(g=>g.name=="Polish owned fragment root"||g.name=="Burst3D owned root"),"Preview root leak");
            Require(EditorJsonUtility.ToJson(profile.source,true)==sourceJson,"Original profile mutated");var scene=SceneManager.GetActiveScene();Require(scene.rootCount==sceneRoots&&scene.isDirty==sceneDirty,"Gameplay scene modified");Require(!EditorApplication.isPlaying&&Mathf.Approximately(Time.timeScale,1),"Gameplay state changed");
        }
        public static void CaptureEvidence()
        {
            profile=AssetDatabase.LoadAssetAtPath<BlackFlashBurstPolishProfile>(BlackFlashBurstPolishPreview.ProfilePath);Require(profile!=null,"Run technical QA first");
            string parent="Logs/ShibuyaPass4HBurstPolishQA/20261102";int n=1;while(Directory.Exists(Path.Combine(parent,"capture-"+n.ToString("D3"))))n++;
            root=Path.Combine(parent,"capture-"+n.ToString("D3"));Directory.CreateDirectory(root);
            string[] variants={"BASE","T","F","TF"};
            for(int v=0;v<4;v++)using(var p=new BlackFlashBurstPolishPreview(profile,v)){
                for(int f=0;f<60;f++)Capture(p,variants[v]+"-front/"+f.ToString("D4")+".png",f/60f-.12f);
                foreach(float age in new[]{.012f,.025f,.055f,.09f,.13f,.18f,.24f,.30f})Capture(p,"phases/"+variants[v]+"-"+age.ToString("F3",System.Globalization.CultureInfo.InvariantCulture)+".png",age);
                float peak=v==1||v==3?profile.tempoPeak:profile.source.peakTime;
                Capture(p,"normalized-peak/"+variants[v]+".png",peak);
                if(v==3){for(int f=0;f<120;f++)Capture(p,"TF-peak-orbit/"+f.ToString("D4")+".png",peak,f*3,25);
                    for(int f=0;f<60;f++){Capture(p,"TF-body/"+f.ToString("D4")+".png",f/60f-.12f,0,18.435f,1);Capture(p,"TF-fragments/"+f.ToString("D4")+".png",f/60f-.12f,0,18.435f,2);}
                }
            }
            File.WriteAllText(Path.Combine(root,"capture-info.json"),"{\"frameSamplingHz\":60,\"ageOffsetSeconds\":-0.12,\"orbitSamplingHz\":30,\"orbitFrames\":120,\"gameplayPlayMode\":false,\"scope\":\"Offline deterministic Editor preview, not measured real-time playback\"}");Debug.Log("BURST_POLISH_EVIDENCE "+root);
        }
    }
}
