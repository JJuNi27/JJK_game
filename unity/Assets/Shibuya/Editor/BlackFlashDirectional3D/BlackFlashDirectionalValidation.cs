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
    public static class BlackFlashDirectionalValidation
    {
        [Serializable]public sealed class Check{public string name,result,detail;}
        [Serializable]public sealed class Metric{public string name;public float value;}
        [Serializable]public sealed class Report{public int passed,failed,skipped;public string scope="Targeted Edit Mode GPU preview; not Play Mode gameplay or artistic approval";public List<Check> checks=new List<Check>();public List<Metric> metrics=new List<Metric>();public List<string> consoleErrors=new List<string>();}
        static string root,sourceJson;static BlackFlashDirectionalProfile p;static Report report;static int roots;static bool dirty;
        static void Require(bool ok,string text){if(!ok)throw new InvalidOperationException(text);}
        static void Value(string name,float value)=>report.metrics.Add(new Metric{name=name,value=value});
        static void Save()=>File.WriteAllText(Path.Combine(root,"results.json"),JsonUtility.ToJson(report,true));
        static void OnLog(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)report.consoleErrors.Add(message+"\n"+stack);}
        static void Test(string name,Action action){try{int errors=report.consoleErrors.Count;action();Require(report.consoleErrors.Count==errors,"Unity emitted a nonthrowing error; see consoleErrors");report.passed++;report.checks.Add(new Check{name=name,result="PASS",detail="All assertions reached; no Unity error logs"});}catch(Exception e){report.failed++;report.checks.Add(new Check{name=name,result="FAIL",detail=e.ToString()});Debug.LogException(e);}Save();}
        static string NewRoot(string prefix){string parent="Logs/ShibuyaPass4HDirectionalQA/20261102";int i=1;while(Directory.Exists(Path.Combine(parent,prefix+i.ToString("D3"))))i++;string r=Path.Combine(parent,prefix+i.ToString("D3"));Directory.CreateDirectory(r);return r;}
        public static void Run(){
            root=NewRoot("run-");report=new Report();var scene=SceneManager.GetActiveScene();roots=scene.rootCount;dirty=scene.isDirty;
            Application.logMessageReceived+=OnLog;
            try{Test("ImportsMorphsMasksAndReferences",Import);
            if(report.failed==0){Test("ControlPixelIdentityAndPrimaryGeometry",Identity);Test("OriginalHoleAblations",Diagnose);Test("DirectionalCoreRetentionAndOuterRemoval",Directional);Test("PrimaryLongStrokeRetraction",LongStroke);Test("SecondaryIndependentTimingMorphAndDepth",Secondary);Test("SparkWidthSegmentsAndReplay",Sparks);Test("CandidateIsolationAndAllViews",Views);Test("OwnedResourceCleanupAndSceneIsolation",Cleanup);}
            Save();Debug.Log("DIRECTIONAL_QA "+root+" "+JsonUtility.ToJson(report));}finally{Application.logMessageReceived-=OnLog;}
        }
        static void Import(){
            foreach(string file in new[]{"BlackFlashDirectionalPrimary.fbx","BlackFlashSecondaryRuptures.fbx"}){
                string path=BlackFlashDirectionalPreview.Folder+file;AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);var importer=(ModelImporter)AssetImporter.GetAtPath(path);Require(importer!=null,"FBX importer missing");importer.importBlendShapes=true;importer.importAnimation=false;importer.addCollider=false;importer.isReadable=true;importer.weldVertices=false;importer.materialImportMode=ModelImporterMaterialImportMode.None;importer.SaveAndReimport();
            }
            var control=AssetDatabase.LoadAssetAtPath<BlackFlashBurstPolishProfile>(BlackFlashBurstPolishPreview.ProfilePath);
            var primary=AssetDatabase.LoadAssetAtPath<GameObject>(BlackFlashDirectionalPreview.Folder+"BlackFlashDirectionalPrimary.fbx");var secondary=AssetDatabase.LoadAssetAtPath<GameObject>(BlackFlashDirectionalPreview.Folder+"BlackFlashSecondaryRuptures.fbx");var shader=AssetDatabase.LoadAssetAtPath<Shader>(BlackFlashDirectionalPreview.Folder+"BlackFlashDirectional.shader");
            Require(control!=null&&primary!=null&&secondary!=null&&shader!=null&&!ShaderUtil.ShaderHasError(shader),"Missing reference or shader error");sourceJson=EditorJsonUtility.ToJson(control,true);
            p=AssetDatabase.LoadAssetAtPath<BlackFlashDirectionalProfile>(BlackFlashDirectionalPreview.ProfilePath);
            if(p==null){p=ScriptableObject.CreateInstance<BlackFlashDirectionalProfile>();p.control=control;p.maskedPrimary=primary;p.secondaryModel=secondary;p.directionalShader=shader;AssetDatabase.CreateAsset(p,BlackFlashDirectionalPreview.ProfilePath);AssetDatabase.SaveAssetIfDirty(p);}
            Require(p.control==control&&p.maskedPrimary==primary&&p.secondaryModel==secondary&&p.directionalShader==shader,"Existing QA links differ; preserve user data");
            foreach(var model in new[]{primary,secondary}){
                Require(!model.GetComponentsInChildren<Collider>(true).Any(),"Visual-only model has collider");
                bool hasCore=false;
                foreach(var r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true)){
                    var m=r.sharedMesh;Require(BlackFlashBurst3DPreview.ShapeIndex(m,"Peak")>=0&&BlackFlashBurst3DPreview.ShapeIndex(m,"Tear")>=0,"Morph targets missing");var colors=m.colors;
                    // Thin shed pieces intentionally have no late-surviving core.
                    // Require the full model to have a core, not every small shard.
                    Require(colors.Length==m.vertexCount&&colors.All(c=>float.IsFinite(c.r)&&c.r>=0&&c.r<=1)&&colors.Any(c=>c.r<.05f)&&colors.Any(c=>c.r>.05f),"Authored border mask missing or invalid");
                    hasCore|=colors.Any(c=>c.r>.8f);Value("maskMax/"+r.name,colors.Max(c=>c.r));Value("vertices/"+r.name,m.vertexCount);Value("triangles/"+r.name,m.triangles.Length/3);
                }
                Require(hasCore,"Full rupture model has no late-surviving central region");
            }
        }
        static int Difference(Texture2D a,Texture2D b)=>a.GetPixels32().Zip(b.GetPixels32(),(x,y)=>!x.Equals(y)).Count(v=>v);
        static bool Black(Color32 c)=>c.r<35&&c.g<35&&c.b<35;
        static int Dark(Texture2D t)=>t.GetPixels32().Count(Black);
        static void Write(string path,Texture2D t){path=Path.Combine(root,path);Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllBytes(path,t.EncodeToPNG());}
        static void Capture(BlackFlashDirectionalPreview preview,string path,float age,float yaw=0,float pitch=18.435f,int layer=0,bool mask=false,int diagnostic=0){var t=preview.Capture(age,yaw,pitch,layer,mask,diagnostic);try{Write(path,t);}finally{Object.DestroyImmediate(t);}}
        static void Identity(){
            using(var control=new BlackFlashDirectionalPreview(p,0))using(var old=new BlackFlashBurstPolishPreview(p.control,3)){
                foreach(float age in new[]{.012f,.025f,.055f,.09f,.13f,.18f,.24f,.30f}){
                    var a=control.Capture(age);var b=old.Capture(age);try{int n=Difference(a,b);Value("controlChangedPixels/"+age,n);Require(n==0,"CONTROL differs from protected TF");}finally{Object.DestroyImmediate(a);Object.DestroyImmediate(b);}
                }
            }
            var clone=Object.Instantiate(p);clone.directionalShader=p.control.source.shader;
            try{using(var control=new BlackFlashDirectionalPreview(p,0))using(var maskedWithOriginalShader=new BlackFlashDirectionalPreview(clone,1)){
                foreach(float age in new[]{.025f,.09f,.13f,.18f}){var a=control.Capture(age);var b=maskedWithOriginalShader.Capture(age);try{int n=Difference(a,b);Value("primaryReexportChangedPixels/"+age,n);Require(n==0,"Mask FBX changed original visible geometry");}finally{Object.DestroyImmediate(a);Object.DestroyImmediate(b);}}
            }}finally{Object.DestroyImmediate(clone);}
        }
        static void Diagnose(){
            using(var preview=new BlackFlashDirectionalPreview(p,0))foreach(float age in new[]{.09f,.13f,.18f}){
                var all=preview.Capture(age,0,18.435f,1);
                try{Write("diagnosis/full-"+age.ToString("F3")+".png",all);for(int d=1;d<=3;d++){
                    var t=preview.Capture(age,0,18.435f,1,false,d);try{int difference=Difference(all,t);Value("diagnosisChanged/"+age+"/"+d,difference);Value("diagnosisDark/"+age+"/"+d,Dark(t));Write("diagnosis/ablation-"+d+"-"+age.ToString("F3")+".png",t);}finally{Object.DestroyImmediate(t);}
                }}finally{Object.DestroyImmediate(all);}
            }
        }
        static void Directional(){
            using(var preview=new BlackFlashDirectionalPreview(p,1))using(var control=new BlackFlashDirectionalPreview(p,0))foreach(float age in new[]{.09f,.13f,.18f}){
                var mask=preview.Capture(age,0,18.435f,1,true);var normal=preview.Capture(age,0,18.435f,1);var original=control.Capture(age,0,18.435f,1);
                try{
                    var a=mask.GetPixels32();var b=normal.GetPixels32();var c=original.GetPixels32();int core=0,kept=0,oldKept=0,edge=0,edgeKept=0;
                    for(int i=0;i<a.Length;i++){
                        if(a[i].g>200&&a[i].g>a[i].r+80){core++;if(Black(b[i]))kept++;if(Black(c[i]))oldKept++;}
                        if(a[i].r>200&&a[i].r>a[i].g+80){edge++;if(Black(b[i]))edgeKept++;}
                    }
                    Require(core>100&&edge>100,"Debug priority mask not visible");Value("coreRetainedRatio/"+age,(float)kept/core);Value("controlSameCoreRetainedRatio/"+age,(float)oldKept/core);Value("edgeRetainedRatio/"+age,(float)edgeKept/edge);
                    Require((float)kept/core>.95f,"E prematurely clips authored central mass");if(age>=.13f)Require((float)edgeKept/edge<.75f,"Outer-first removal absent");
                    Write("directional/mask-"+age.ToString("F3")+".png",mask);Write("directional/E-"+age.ToString("F3")+".png",normal);
                }finally{Object.DestroyImmediate(mask);Object.DestroyImmediate(normal);Object.DestroyImmediate(original);}
            }
        }
        static void Secondary(){
            using(var preview=new BlackFlashDirectionalPreview(p,3)){
                Require(preview.Secondary.Length==2,"Expected two authored secondary ruptures");
                for(int i=0;i<2;i++){
                    var s=p.secondary[i];preview.Sample(s.start-.001f,2);Require(!preview.SecondaryPivots[i].gameObject.activeSelf,"Secondary starts before configured delay");
                    preview.Sample(s.start+.001f,2);var birth=preview.SecondaryOutputs[i].vertices;Vector3 pos=preview.SecondaryPivots[i].position;
                    preview.Sample(s.peak,2);var peak=preview.SecondaryOutputs[i].vertices;float rms=Mathf.Sqrt(birth.Zip(peak,(x,y)=>(x-y).sqrMagnitude).Average());Value("secondaryBirthPeakRms/"+i,rms);Require(rms>.1f,"Secondary has no substantial actual morph");
                    preview.Sample(s.core,2);float moved=Vector3.Distance(pos,preview.SecondaryPivots[i].position);Value("secondaryMoveAtCore/"+i,moved);Require(moved>.05f,"Independent secondary translation absent");
                    preview.Sample(s.end,2);Require(!preview.SecondaryPivots[i].gameObject.activeSelf,"Secondary outlives own end");
                    preview.Sample(s.peak,2);Require(peak.Zip(preview.SecondaryOutputs[i].vertices,(x,y)=>(x-y).sqrMagnitude).Sum()<.00001f,"Secondary replay accumulated pose");
                }
                Value("secondaryDepthDifference",Mathf.Abs(p.secondary[0].offset.z-p.secondary[1].offset.z));Require(Mathf.Abs(p.secondary[0].offset.z-p.secondary[1].offset.z)>.5f,"No distinct depth layers");
            }
        }
        static void LongStroke(){
            using(var preview=new BlackFlashDirectionalPreview(p,1)){
                for(int i=0;i<preview.Primary.Body.Parts.Length;i++)preview.Primary.Body.Parts[i].GetComponentInChildren<MeshRenderer>(true).enabled=i==1;
                var colors=preview.Primary.Body.Parts[1].sharedMesh.colors;Require(colors.Max(c=>c.b)-colors.Min(c=>c.b)>.9f,"Authored long-stroke path missing");
                var early=preview.Capture(.09f,0,18.435f,1);var mid=preview.Capture(.18f,0,18.435f,1);var late=preview.Capture(.24f,0,18.435f,1);
                try{Value("primaryLongDark90ms",Dark(early));Value("primaryLongDark180ms",Dark(mid));Value("primaryLongDark240ms",Dark(late));Require(Dark(early)>100&&Dark(late)<Dark(early)*.5f,"Main long stroke does not narrow/retract");Write("long-stroke/090.png",early);Write("long-stroke/180.png",mid);Write("long-stroke/240.png",late);}finally{Object.DestroyImmediate(early);Object.DestroyImmediate(mid);Object.DestroyImmediate(late);}
                var ended=preview.Capture(p.longStrokeStart+p.longStrokeDuration,0,18.435f,1);try{Value("primaryLongDarkAtConfiguredEnd",Dark(ended));Require(Dark(ended)==0,"Residual stroke pixels survive configured dissolution end");}finally{Object.DestroyImmediate(ended);}
            }
        }
        static void Sparks(){
            var single=Object.Instantiate(p);var singleControl=Object.Instantiate(p.control);singleControl.fragmentCount=1;single.control=singleControl;
            try{using(var preview=new BlackFlashDirectionalPreview(single,1)){
                var s=p.control.strokes[0];var start=preview.Capture(s.start+s.life*.15f,0,18.435f,3);var late=preview.Capture(s.start+s.life*.85f,0,18.435f,3);
                try{Value("sparkDarkEarly",Dark(start));Value("sparkDarkLate",Dark(late));Require(Dark(start)>5,"Early spark absent");Require(Dark(late)<Dark(start)*.6f,"Single stroke does not narrow/break/disappear");Write("sparks/early.png",start);Write("sparks/late.png",late);}finally{Object.DestroyImmediate(start);Object.DestroyImmediate(late);}
                preview.Sample(.075f,3);Vector3[] positions=preview.Primary.Fragments.Select(t=>t.position).ToArray();preview.Sample(.5f,3);Require(preview.Primary.Fragments.All(t=>!t.gameObject.activeInHierarchy),"Sparks survive end");preview.Sample(.075f,3);Require(positions.Zip(preview.Primary.Fragments,(x,y)=>Vector3.Distance(x,y.position)).Max()<.00001f,"Spark replay accumulated movement");
                var clone=Object.Instantiate(single);clone.width=clone.tip=clone.segments=0;
                try{using(var disabled=new BlackFlashDirectionalPreview(clone,1)){var a=preview.Capture(.09f,0,18.435f,3);var b=disabled.Capture(.09f,0,18.435f,3);try{Value("sparkRemovalChangedPixels",Difference(a,b));Require(Difference(a,b)>20,"Width/tip/segment removal does not alter render");}finally{Object.DestroyImmediate(a);Object.DestroyImmediate(b);}}}finally{Object.DestroyImmediate(clone);}
            }}finally{Object.DestroyImmediate(single);Object.DestroyImmediate(singleControl);}
        }
        static void Views(){
            using(var c=new BlackFlashDirectionalPreview(p,0))using(var m=new BlackFlashDirectionalPreview(p,2))using(var e=new BlackFlashDirectionalPreview(p,1))using(var em=new BlackFlashDirectionalPreview(p,3)){
                foreach(float age in new[]{.025f,.09f,.13f,.18f}){
                    var a=c.Capture(age,0,18.435f,1);var b=m.Capture(age,0,18.435f,1);var x=e.Capture(age,0,18.435f,1);var y=em.Capture(age,0,18.435f,1);
                    try{Require(Difference(a,b)==0&&Difference(x,y)==0,"M changed primary or EM altered E primary");}finally{foreach(var t in new[]{a,b,x,y})Object.DestroyImmediate(t);}
                }
                for(int v=0;v<4;v++)using(var preview=new BlackFlashDirectionalPreview(p,v)){
                    string[] names={"front","diagonal","side","rear","top"};float[] yaws={0,45,90,180,0};
                    for(int i=0;i<5;i++){var t=preview.Capture(.055f,yaws[i],i==4?89.9f:18.435f);try{Value("darkAt55/"+v+"/"+names[i],Dark(t));Require(Dark(t)>800,"Candidate disappeared at view");Write("views/"+v+"-"+names[i]+".png",t);}finally{Object.DestroyImmediate(t);}}
                }
            }
        }
        static void Cleanup(){
            int scenes=EditorSceneManager.previewSceneCount;for(int v=0;v<4;v++)using(var preview=new BlackFlashDirectionalPreview(p,v)){for(int f=0;f<45;f++)preview.Sample(f*.01f);var t=preview.Capture(.13f,45,25);Object.DestroyImmediate(t);}
            Require(EditorSceneManager.previewSceneCount==scenes,"Preview scene leak");Require(!Resources.FindObjectsOfTypeAll<Mesh>().Any(m=>m.name=="Directional owned sampled mesh"||m.name=="Polish owned sampled mesh"||m.name=="Burst3D owned sampled mesh"),"Owned mesh leak");Require(!Resources.FindObjectsOfTypeAll<Material>().Any(m=>m.name=="Directional owned secondary material"||m.name=="Polish owned fragment material"||m.name=="Burst3D owned material"),"Owned material leak");Require(!Resources.FindObjectsOfTypeAll<GameObject>().Any(g=>g.name=="Directional owned secondary root"),"Secondary root leak");
            var scene=SceneManager.GetActiveScene();Require(scene.rootCount==roots&&scene.isDirty==dirty&&!EditorApplication.isPlaying&&Time.timeScale==1,"Scene/gameplay state changed");Require(EditorJsonUtility.ToJson(p.control,true)==sourceJson,"Protected TF source changed");
        }
        public static void CaptureEvidence(){
            p=AssetDatabase.LoadAssetAtPath<BlackFlashDirectionalProfile>(BlackFlashDirectionalPreview.ProfilePath);Require(p!=null,"Run targeted QA first");root=NewRoot("capture-");string[] names={"CONTROL","E","M","EM"};
            report=new Report();Application.logMessageReceived+=OnLog;
            try{
            for(int v=0;v<4;v++)using(var preview=new BlackFlashDirectionalPreview(p,v)){
                foreach(float age in new[]{.012f,.025f,.055f,.09f,.13f,.18f,.24f,.30f})Capture(preview,"phases/"+names[v]+"-"+age.ToString("F3",System.Globalization.CultureInfo.InvariantCulture)+".png",age);
                for(int f=0;f<60;f++)Capture(preview,names[v]+"-front/"+f.ToString("D4")+".png",f/60f-.12f);
                if(v==3){
                    for(int f=0;f<120;f++)Capture(preview,"EM-peak-orbit/"+f.ToString("D4")+".png",.055f,f*3,25);
                    for(int layer=1;layer<=3;layer++)for(int f=0;f<60;f++)Capture(preview,"EM-layer-"+layer+"/"+f.ToString("D4")+".png",f/60f-.12f,0,18.435f,layer);
                    foreach(float age in new[]{.055f,.09f,.13f,.18f,.21f,.24f,.27f}){Capture(preview,"mask/"+age.ToString("F3")+".png",age,0,18.435f,1,true);Capture(preview,"late/"+age.ToString("F3")+".png",age);}
                }
            }
            using(var preview=new BlackFlashDirectionalPreview(p,1)){
                for(int i=0;i<preview.Primary.Body.Parts.Length;i++)preview.Primary.Body.Parts[i].GetComponentInChildren<MeshRenderer>(true).enabled=i==1;
                for(int f=0;f<60;f++)Capture(preview,"E-long-only/"+f.ToString("D4")+".png",f/60f-.12f,0,18.435f,1);
            }
            File.WriteAllText(Path.Combine(root,"profile.json"),EditorJsonUtility.ToJson(p,true));
            File.WriteAllText(Path.Combine(root,"capture-info.json"),"{\"frameSamplingHz\":60,\"ageOffsetSeconds\":-0.12,\"orbitHz\":30,\"orbitAge\":0.055,\"gameplayPlayMode\":false,\"scope\":\"Offline designed-time preview, not live 60fps performance\"}");Require(report.consoleErrors.Count==0,"Unity error during capture; see capture-console.json");Debug.Log("DIRECTIONAL_EVIDENCE "+root);
            }finally{Application.logMessageReceived-=OnLog;File.WriteAllText(Path.Combine(root,"capture-console.json"),JsonUtility.ToJson(report,true));}
        }
    }
}
