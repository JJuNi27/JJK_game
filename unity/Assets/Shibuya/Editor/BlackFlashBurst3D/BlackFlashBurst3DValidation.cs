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
    // Focused Editor GPU/morph checks; not a gameplay test-suite replacement.
    public static class BlackFlashBurst3DValidation
    {
        [Serializable] public sealed class Check { public string name,result,detail; }
        [Serializable] public sealed class MetricData { public string name;public float value; }
        [Serializable] public sealed class Report {
            public int passed,failed,skipped,renderers,vertices,triangles;
            public string scope="Blender morph targets + Unity Edit Mode Preview Scene; no gameplay Play Mode";
            public List<Check> checks=new List<Check>();public List<MetricData> metrics=new List<MetricData>();
        }
        static string root;
        static Report report;
        static BlackFlashBurst3DProfile profile;
        static int sceneRoots;
        static bool sceneDirty;
        public static void Run()
        {
            string parent="Logs/ShibuyaPass4HBurst3DQA/20261102";int i=1;
            while(Directory.Exists(Path.Combine(parent,"run-"+i.ToString("D3"))))i++;
            root=Path.Combine(parent,"run-"+i.ToString("D3"));Directory.CreateDirectory(root);
            report=new Report();var scene=SceneManager.GetActiveScene();sceneRoots=scene.rootCount;sceneDirty=scene.isDirty;
            RunCheck("FbxMorphImportAndOwnership",Import);
            if(report.failed==0){RunCheck("ActualVertexMorphNotRootScale",Morph);RunCheck("GpuRenderedBirthPeakChange",GpuMorph);RunCheck("PhysicalSeparationAndReset",Separate);RunCheck("LocalErosionAndAttachedTestEdge",Erosion);RunCheck("FixedViewsAnimationAndComparisonEvidence",Evidence);RunCheck("RepeatedCleanupAndOriginalSceneIsolation",Cleanup);}
            Save();Debug.Log("BURST3D_QA "+JsonUtility.ToJson(report));
        }
        static void Save()=>File.WriteAllText(Path.Combine(root,"results.json"),JsonUtility.ToJson(report,true));
        static void RunCheck(string name,Action action){
            try{action();report.passed++;report.checks.Add(new Check{name=name,result="PASS",detail="All assertions reached"});}
            catch(Exception e){report.failed++;report.checks.Add(new Check{name=name,result="FAIL",detail=e.ToString()});Debug.LogException(e);}Save();
        }
        static void Require(bool c,string message){if(!c)throw new InvalidOperationException(message);}
        static void Metric(string name,float value)=>report.metrics.Add(new MetricData{name=name,value=value});
        static void Import()
        {
            string folder=BlackFlashBurst3DPreview.Folder;
            AssetDatabase.ImportAsset(folder+"BlackFlashBurst3D.fbx",ImportAssetOptions.ForceSynchronousImport);
            var importer=(ModelImporter)AssetImporter.GetAtPath(folder+"BlackFlashBurst3D.fbx");
            Require(importer!=null,"FBX importer missing");
            importer.importBlendShapes=true;importer.importAnimation=false;importer.addCollider=false;importer.isReadable=true;
            importer.materialImportMode=ModelImporterMaterialImportMode.None;importer.weldVertices=false;importer.SaveAndReimport();
            var model=AssetDatabase.LoadAssetAtPath<GameObject>(folder+"BlackFlashBurst3D.fbx");
            var shader=AssetDatabase.LoadAssetAtPath<Shader>(folder+"BlackFlashBurst3D.shader");
            Require(model!=null&&shader!=null&&!ShaderUtil.ShaderHasError(shader),"FBX or shader import failure");
            profile=AssetDatabase.LoadAssetAtPath<BlackFlashBurst3DProfile>(BlackFlashBurst3DPreview.ProfilePath);
            if(profile==null){profile=ScriptableObject.CreateInstance<BlackFlashBurst3DProfile>();profile.model=model;profile.shader=shader;AssetDatabase.CreateAsset(profile,BlackFlashBurst3DPreview.ProfilePath);AssetDatabase.SaveAssetIfDirty(profile);}
            Require(profile.model==model&&profile.shader==shader,"Existing user QA references differ; do not overwrite");
            var parts=model.GetComponentsInChildren<SkinnedMeshRenderer>(true);report.renderers=parts.Length;
            Require(parts.Length==8,"Eight independently deforming parts expected");
            Require(!model.GetComponentsInChildren<Collider>(true).Any(),"No gameplay colliders allowed");
            foreach(var part in parts){
                var m=part.sharedMesh;report.vertices+=m.vertexCount;report.triangles+=m.triangles.Length/3;
                int p=BlackFlashBurst3DPreview.ShapeIndex(m,"Peak"),t=BlackFlashBurst3DPreview.ShapeIndex(m,"Tear");
                Require(p>=0&&t>=0,"Missing Blender Shape Keys on "+part.name);
                var d=new Vector3[m.vertexCount];m.GetBlendShapeFrameVertices(p,0,d,new Vector3[d.Length],new Vector3[d.Length]);
                float max=d.Max(v=>v.magnitude);Require(max>.2f,"Imported shape has no substantial vertex deformation");Metric("importPeakDelta/"+part.name,max);
            }
        }
        static Vector3[] Bake(BlackFlashBurst3DPreview preview)
        {
            var points=new List<Vector3>();
            foreach(var part in preview.Parts){var m=new Mesh{name="Burst3D QA bake"};try{part.BakeMesh(m);points.AddRange(m.vertices.Select(p=>part.transform.TransformPoint(p)));}finally{Object.DestroyImmediate(m);}}
            return points.ToArray();
        }
        static float Difference(Vector3[] a,Vector3[] b)=>Mathf.Sqrt(a.Zip(b,(x,y)=>(x-y).sqrMagnitude).Average());
        static void Morph()
        {
            using(var preview=new BlackFlashBurst3DPreview(profile)){
                var ids=preview.Parts.Select(p=>p.sharedMesh.GetInstanceID()).ToArray();
                preview.Sample(.006f,false);var birth=Bake(preview);
                preview.Sample(profile.peakTime,false);var peak=Bake(preview);
                preview.Sample(.13f,false);var torn=Bake(preview);
                float a=Difference(birth,peak),b=Difference(peak,torn);Metric("birthToPeakVertexRmsM",a);Metric("peakToTearVertexRmsM",b);
                Require(a>.1f&&b>.015f,"Actual skinned vertices must deform at both transitions");
                var ca=birth.Aggregate(Vector3.zero,(v,p)=>v+p)/birth.Length;var cb=peak.Aggregate(Vector3.zero,(v,p)=>v+p)/peak.Length;
                float dot=0,len=0;for(int i=0;i<birth.Length;i++){dot+=Vector3.Dot(birth[i]-ca,peak[i]-cb);len+=(birth[i]-ca).sqrMagnitude;}
                float scale=dot/Mathf.Max(.0001f,len);float residual=0;
                for(int i=0;i<birth.Length;i++)residual+=((birth[i]-ca)*scale-(peak[i]-cb)).sqrMagnitude;
                residual=Mathf.Sqrt(residual/birth.Length);Metric("bestUniformScaleResidualRmsM",residual);
                Require(residual>.02f,"Birth/Peak must not be equivalent to one uniform scale");
                Require(preview.Root.transform.localScale==Vector3.one,"Root scale must remain one");
                Require(ids.SequenceEqual(preview.Parts.Select(p=>p.sharedMesh.GetInstanceID())),"No static mesh swapping allowed");
                foreach(var p in preview.Parts){var mesh=new Mesh();try{p.BakeMesh(mesh);Require(mesh.vertices.All(v=>float.IsFinite(v.x)&&float.IsFinite(v.y)&&float.IsFinite(v.z)&&p.localBounds.Contains(v)),"Morphed vertex outside conservative bounds");}finally{Object.DestroyImmediate(mesh);}}
            }
        }
        static void Separate()
        {
            using(var preview=new BlackFlashBurst3DPreview(profile)){
                preview.Sample(profile.peakTime,false);var positions=preview.Pivots.Select(t=>t.position).ToArray();var peak=Bake(preview);
                preview.Sample(.26f,false);float max=preview.Pivots.Select((t,i)=>Vector3.Distance(t.position,positions[i])).Max();Metric("breakupPivotMovementMaxM",max);
                Require(max>.15f,"Pieces must separate through actual Transform movement");
                preview.Sample(profile.endTime+.01f,false);Require(!preview.Root.activeSelf,"End must disable and reset the preview");
                Require(preview.Parts.All(p=>Enumerable.Range(0,p.sharedMesh.blendShapeCount).All(i=>Mathf.Abs(p.GetBlendShapeWeight(i))<.001f)),"Morph weights must reset");
                preview.Sample(profile.peakTime,false);float repeat=Difference(peak,Bake(preview));Metric("repeatPeakVertexRmsM",repeat);Require(repeat<.00001f,"Replay must not accumulate deformation");
            }
        }
        static void GpuMorph()
        {
            using(var preview=new BlackFlashBurst3DPreview(profile)){
                var first=preview.Capture(0,.006f,0,18.435f,false,480,false);
                var peak=preview.Capture(0,profile.peakTime,0,18.435f,false,480,false);
                var torn=preview.Capture(0,.13f,0,18.435f,false,480,false);
                try{
                    int a=Dark(first),b=Dark(peak);int changed=peak.GetPixels32().Zip(torn.GetPixels32(),(x,y)=>x.r!=y.r||x.g!=y.g||x.b!=y.b).Count(v=>v);
                    Metric("gpuBirthDarkPixels",a);Metric("gpuPeakDarkPixels",b);Metric("gpuPeakToTearChangedPixels",changed);
                    Require(a>100&&b>a*1.25f,"GPU output must show actual Birth expansion, not stale same-frame skinning");
                    Require(changed>500,"GPU output must show nonidentical Peak/Tear without erosion");
                    Write("gpu-birth-no-erosion.png",first);Write("gpu-peak-no-erosion.png",peak);Write("gpu-tear-no-erosion.png",torn);
                }finally{Object.DestroyImmediate(first);Object.DestroyImmediate(peak);Object.DestroyImmediate(torn);}
            }
        }
        static int Dark(Texture2D t)=>t.GetPixels32().Count(c=>c.r<35&&c.g<35&&c.b<35);
        static void Erosion()
        {
            using(var preview=new BlackFlashBurst3DPreview(profile)){
                var clean=preview.Capture(0,.24f,0,18.435f,false,480,false);var eroded=preview.Capture(0,.24f,0,18.435f);
                var red=preview.Capture(0,.12f,45,18.435f,true);
                try{
                    int before=Dark(clean),after=Dark(eroded),colored=red.GetPixels32().Count(c=>c.r>80&&c.r>c.g*2&&c.r>c.b*2);
                    Metric("unErodedDarkPixelsAt240ms",before);Metric("erodedDarkPixelsAt240ms",after);Metric("testRedPixels",colored);
                    Require(before>500&&after<before*.85f,"Local clip must remove surface independently of movement, not full-alpha fade");Require(colored>50,"Diagnostic edge must render on deformed surfaces");
                    Write("erosion-off.png",clean);Write("erosion-on.png",eroded);Write("technical-edge.png",red);
                }finally{Object.DestroyImmediate(clean);Object.DestroyImmediate(eroded);Object.DestroyImmediate(red);}
            }
        }
        static void Write(string name,Texture2D image){string path=Path.Combine(root,name);Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllBytes(path,image.EncodeToPNG());}
        static void Capture(BlackFlashBurst3DPreview p,string name,int mode,float time,float yaw,float pitch,bool edge=false){var t=p.Capture(mode,time,yaw,pitch,edge);try{Write(name,t);}finally{Object.DestroyImmediate(t);}}
        static void Evidence()
        {
            using(var p=new BlackFlashBurst3DPreview(profile)){
                string[] names={"front","diagonal","side","rear","top"};float[] yaws={0,45,90,180,0};
                for(int i=0;i<5;i++){
                    float pitch=i==4?89.9f:18.435f;
                    var image=p.Capture(0,profile.peakTime,yaws[i],pitch);
                    try{int dark=Dark(image);Metric("peakDark/"+names[i],dark);Require(dark>800,"Peak disappeared at "+names[i]);Write("peak/new-"+names[i]+".png",image);}finally{Object.DestroyImmediate(image);}
                    Capture(p,"peak/2D-"+names[i]+".png",1,.06f,yaws[i],pitch);
                    Capture(p,"peak/static-"+names[i]+".png",2,profile.peakTime,yaws[i],pitch);
                    Capture(p,"peak/REV1-"+names[i]+".png",3,.15f,yaws[i],pitch);
                }
                foreach(float time in new[]{0f,.012f,.025f,.055f,.09f,.13f,.18f,.24f,.30f,.35f})Capture(p,"phases/"+time.ToString("F3",System.Globalization.CultureInfo.InvariantCulture)+".png",0,time,0,18.435f);
                foreach(string view in new[]{"front","side","top"})for(int frame=0;frame<60;frame++)
                    Capture(p,"motion-"+view+"/"+frame.ToString("D4")+".png",0,frame/60f-.12f,view=="side"?90:0,view=="top"?89.9f:18.435f);
                for(int frame=0;frame<120;frame++)Capture(p,"peak-orbit/"+frame.ToString("D4")+".png",0,profile.peakTime,frame*3,25);
            }
        }
        static void Cleanup()
        {
            int scenes=EditorSceneManager.previewSceneCount,meshes=Resources.FindObjectsOfTypeAll<Mesh>().Length;
            for(int i=0;i<5;i++)using(var preview=new BlackFlashBurst3DPreview(profile)){
                for(int j=0;j<40;j++)preview.Sample(j*.01f,false);
                var image=preview.Capture(i%4,.12f,45,25);Object.DestroyImmediate(image);
            }
            Require(EditorSceneManager.previewSceneCount==scenes,"Preview scene leak");
            Require(Resources.FindObjectsOfTypeAll<Mesh>().Length<=meshes,"Native mesh leak");
            Require(!Resources.FindObjectsOfTypeAll<Material>().Any(m=>m.name=="Burst3D owned material"),"Owned material leak");
            Require(!Resources.FindObjectsOfTypeAll<Mesh>().Any(m=>m.name=="Burst3D owned sampled mesh"),"Owned sampled-mesh leak");
            Require(!Resources.FindObjectsOfTypeAll<GameObject>().Any(g=>g.name=="Burst3D owned root"),"Owned root leak");
            var s=SceneManager.GetActiveScene();Require(s.rootCount==sceneRoots&&s.isDirty==sceneDirty,"Original scene modified");
            Require(!EditorApplication.isPlaying&&Mathf.Approximately(Time.timeScale,1),"Gameplay clock/state changed");
        }
    }
}
