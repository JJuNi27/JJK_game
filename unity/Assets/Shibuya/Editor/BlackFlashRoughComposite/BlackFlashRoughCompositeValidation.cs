using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Debug=UnityEngine.Debug;
using Object=UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    public static class BlackFlashRoughCompositeValidation
    {
        [Serializable]public sealed class Check{public string name,result,detail;}
        [Serializable]public sealed class Metric{public string name;public float value;}
        [Serializable]public sealed class Report{public int passed,failed,skipped;public string scope="Independent Editor GPU preview; designed-time offline captures, not gameplay FPS or USER VERIFIED";public List<Check> checks=new List<Check>();public List<Metric> metrics=new List<Metric>();public List<string> consoleErrors=new List<string>();}
        static string root,originalJson;static BlackFlashRoughCompositeProfile p;static Report report;static int sceneRoots;static bool sceneDirty;
        static string NewRoot(string prefix){string parent="Logs/ShibuyaPass4HL4L6QA/20261102";int i=1;while(Directory.Exists(Path.Combine(parent,prefix+i.ToString("D3"))))i++;string path=Path.Combine(parent,prefix+i.ToString("D3"));Directory.CreateDirectory(path);return path;}
        static void Require(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
        static void Value(string name,float value)=>report.metrics.Add(new Metric{name=name,value=value});
        static void Save()=>File.WriteAllText(Path.Combine(root,"results.json"),JsonUtility.ToJson(report,true));
        static void OnLog(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)report.consoleErrors.Add(message+"\n"+stack);}
        static void Test(string name,Action action){try{int before=report.consoleErrors.Count;action();Require(before==report.consoleErrors.Count,"Nonthrowing Unity errors, see consoleErrors");report.passed++;report.checks.Add(new Check{name=name,result="PASS",detail="Assertions reached; no new Unity error logs"});}catch(Exception e){report.failed++;report.checks.Add(new Check{name=name,result="FAIL",detail=e.ToString()});Debug.LogException(e);}Save();}
        public static void Run(){
            root=NewRoot("run-");report=new Report();var scene=SceneManager.GetActiveScene();sceneRoots=scene.rootCount;sceneDirty=scene.isDirty;Application.logMessageReceived+=OnLog;
            try{Test("ProfileShaderReferencesAndSerialization",Import);if(report.failed==0){Test("TuningBoundsAndFiniteValues",Bounds);Test("ExactEMIdentityAndAllCandidateL2Isolation",Identity);Test("L4FastMotionStartEndAndRender",Pressure);Test("L6ShapeWidthSegmentsAndAftermath",Discharge);Test("IndependentLayersAndFiveViews",Layers);Test("ContextProxiesAndOpaqueOcclusion",Context);Test("RepeatResetAndOwnedCleanup",Cleanup);Test("PreviewCostAndResourceInventory",Cost);}Save();Debug.Log("ROUGH_COMPOSITE_QA "+root+" "+JsonUtility.ToJson(report));}finally{Application.logMessageReceived-=OnLog;}
        }
        static void Import(){
            var em=AssetDatabase.LoadAssetAtPath<BlackFlashDirectionalProfile>(BlackFlashDirectionalPreview.ProfilePath);var shader=AssetDatabase.LoadAssetAtPath<Shader>(BlackFlashRoughCompositePreview.Folder+"BlackFlashRoughStroke.shader");var stage=AssetDatabase.LoadAssetAtPath<Shader>(BlackFlashRoughCompositePreview.Folder+"BlackFlashRoughStage.shader");
            Require(em!=null&&shader!=null&&stage!=null&&!ShaderUtil.ShaderHasError(shader)&&!ShaderUtil.ShaderHasError(stage),"Missing reference or shader error");originalJson=EditorJsonUtility.ToJson(em,true);
            p=AssetDatabase.LoadAssetAtPath<BlackFlashRoughCompositeProfile>(BlackFlashRoughCompositePreview.ProfilePath);if(p==null){p=ScriptableObject.CreateInstance<BlackFlashRoughCompositeProfile>();p.em=em;p.strokeShader=shader;p.stageShader=stage;p.ValidateValues();AssetDatabase.CreateAsset(p,BlackFlashRoughCompositePreview.ProfilePath);AssetDatabase.SaveAssetIfDirty(p);}
            Require(p.em==em&&p.strokeShader==shader&&p.stageShader==stage,"Existing QA references differ; do not overwrite");
            var so=new SerializedObject(p);foreach(string field in new[]{"pressure","discharges","pressureNarrow","pressureFade","dischargeNarrow","dischargeFade","pressureCount","dischargeCount"})Require(so.FindProperty(field)!=null,"Missing editable field "+field);
            Require(so.FindProperty("pressure").FindPropertyRelative("Array.size")!=null,"Array-size property missing");
        }
        static void Bounds(){
            var copy=Object.Instantiate(p);try{copy.pressureCount=999;copy.dischargeCount=-20;copy.pressureLength=float.NaN;copy.dischargeWidth=-1;copy.stageDistance=float.PositiveInfinity;copy.discharges[0].end=-3;copy.discharges[0].width=float.NaN;copy.discharges[0].points=new[]{Vector3.zero,Vector3.zero};copy.pressureColor=new Color(float.NaN,-2,float.PositiveInfinity,2);copy.ValidateValues();
                Require(copy.pressureCount==5&&copy.dischargeCount==0,"Invalid counts not clamped");Require(float.IsFinite(copy.pressureLength)&&copy.dischargeWidth>0&&float.IsFinite(copy.stageDistance),"Invalid group scalar");Require(copy.discharges[0].end>copy.discharges[0].start&&copy.discharges[0].width>0,"Invalid stroke duration/width");Require(Vector3.Distance(copy.discharges[0].points[0],copy.discharges[0].points[1])>.001f,"Degenerate path not repaired");Require(float.IsFinite(copy.pressureColor.r)&&copy.pressureColor.g>=0&&copy.pressureColor.a<=1,"Invalid color");
            }finally{Object.DestroyImmediate(copy);}
        }
        static int Diff(Texture2D a,Texture2D b)=>a.GetPixels32().Zip(b.GetPixels32(),(x,y)=>!x.Equals(y)).Count(v=>v);
        static bool IsRed(Color32 c)=>c.r>100&&c.r>c.g+35&&c.r>c.b+30;
        static int Red(Texture2D t)=>t.GetPixels32().Count(IsRed);
        static void Write(string name,Texture2D image){string path=Path.Combine(root,name);Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllBytes(path,image.EncodeToPNG());}
        static void Capture(BlackFlashRoughCompositePreview preview,string path,float age,float yaw=0,float pitch=18.435f,int layer=0,int context=0){var t=preview.Capture(age,yaw,pitch,layer,context);try{Write(path,t);}finally{Object.DestroyImmediate(t);}}
        static void Identity(){
            using(var old=new BlackFlashDirectionalPreview(p.em,3))using(var a=new BlackFlashRoughCompositePreview(p,0)){
                foreach(float age in new[]{.012f,.025f,.055f,.09f,.13f,.18f,.24f,.30f}){var x=old.Capture(age);var y=a.Capture(age);try{int changed=Diff(x,y);Value("AOriginalEMChangedPixels/"+age,changed);Require(changed==0,"A differs from protected EM");}finally{Object.DestroyImmediate(x);Object.DestroyImmediate(y);}}
                for(int mode=1;mode<4;mode++)using(var composite=new BlackFlashRoughCompositePreview(p,mode))foreach(float age in new[]{.055f,.13f,.24f,.30f}){
                    var x=a.Capture(age,0,18.435f,1);var y=composite.Capture(age,0,18.435f,1);try{Require(Diff(x,y)==0,"Candidate altered L2 output");}finally{Object.DestroyImmediate(x);Object.DestroyImmediate(y);}
                }
            }
            Require(EditorJsonUtility.ToJson(p.em,true)==originalJson,"Source EM mutated");
        }
        static void Pressure(){
            using(var preview=new BlackFlashRoughCompositePreview(p,1)){
                for(int i=0;i<p.pressureCount;i++){var s=p.pressure[i];preview.Sample(s.start-.001f,2);Require(!preview.Pressure[i].Root.activeSelf,"L4 started early");preview.Sample(s.start+.002f,2);var point=preview.Pressure[i].Centers[0];preview.Sample(s.end-.003f,2);float moved=Vector3.Distance(point,preview.Pressure[i].Centers[0]);Value("pressureActualEjectionM/"+i,moved);Require(moved>.15f,"No fast physical ejection");Require(preview.Pressure[i].Mesh.vertices.All(v=>float.IsFinite(v.x)&&float.IsFinite(v.y)&&float.IsFinite(v.z)),"Nonfinite stroke vertex");preview.Sample(s.end,2);Require(!preview.Pressure[i].Root.activeSelf,"L4 survives own end");}
                var early=preview.Capture(.055f,0,18.435f,2);var ended=preview.Capture(.12f,0,18.435f,2);try{Value("L4RedPixels55ms",Red(early));Require(Red(early)>20&&Red(ended)==0,"L4 GPU visibility or end failed");Write("layers/L4-055.png",early);}finally{Object.DestroyImmediate(early);Object.DestroyImmediate(ended);}
            }
        }
        static float Radius(SpatialStroke line){var v=line.Mesh.vertices;float sum=0;for(int i=0;i<33;i++)sum+=Vector3.Distance(v[i*6],line.Centers[i]);return sum/33;}
        static void Discharge(){
            var single=Object.Instantiate(p);single.dischargeCount=1;
            try{using(var preview=new BlackFlashRoughCompositePreview(single,2)){
                var s=single.discharges[0];preview.Sample(s.start-.001f,3);Require(!preview.Discharges[0].Root.activeSelf,"L6 starts early");preview.Sample(.18f,3);var first=preview.Discharges[0].Centers.ToArray();float thick=Radius(preview.Discharges[0]);preview.Sample(.38f,3);float thin=Radius(preview.Discharges[0]);float rms=Mathf.Sqrt(first.Zip(preview.Discharges[0].Centers,(x,y)=>(x-y).sqrMagnitude).Average());Value("L6PathMotionRms180to380ms",rms);Value("L6RadiusEarly",thick);Value("L6RadiusLate",thin);Require(rms>.01f&&thin<thick*.65f,"L6 actual shape/width does not evolve");
                var early=preview.Capture(.20f,0,18.435f,3);var late=preview.Capture(.38f,0,18.435f,3);var ended=preview.Capture(.5f,0,18.435f,3);try{Value("L6SingleRed200ms",Red(early));Value("L6SingleRed380ms",Red(late));Require(Red(early)>20&&Red(late)>0&&Red(ended)==0,"L6 render or lifetime failed");Write("layers/L6-200.png",early);Write("layers/L6-380.png",late);}finally{Object.DestroyImmediate(early);Object.DestroyImmediate(late);Object.DestroyImmediate(ended);}
                var clone=Object.Instantiate(single);try{clone.discharges[0].breaks=0;clone.discharges[0].tip=0;clone.dischargeNarrow=AnimationCurve.Constant(0,1,1);using(var unbroken=new BlackFlashRoughCompositePreview(clone,2)){
                    var a=preview.Capture(.36f,0,18.435f,3);var b=unbroken.Capture(.36f,0,18.435f,3);try{int changed=Diff(a,b);Value("L6WidthTipBreakChangedPixels360ms",changed);Require(changed>20,"Width/tip/segments have no rendered effect");}finally{Object.DestroyImmediate(a);Object.DestroyImmediate(b);}
                }}finally{Object.DestroyImmediate(clone);}
            }}finally{Object.DestroyImmediate(single);}
            using(var preview=new BlackFlashRoughCompositePreview(p,3)){var a=preview.Capture(.4f,0,18.435f,1);var b=preview.Capture(.4f,0,18.435f,3);try{Value("L6AfterL2Red400ms",Red(b));Require(a.GetPixels32().All(c=>!IsRed(c))&&Red(b)>5,"No aftermath after L2 ends");}finally{Object.DestroyImmediate(a);Object.DestroyImmediate(b);}}
        }
        static void Layers(){
            for(int mode=0;mode<4;mode++)using(var preview=new BlackFlashRoughCompositePreview(p,mode)){
                var l4=preview.Capture(.055f,0,18.435f,2);var l6=preview.Capture(.25f,0,18.435f,3);try{Require((Red(l4)>0)==(mode==1||mode==3),"L4 candidate isolation failed");Require((Red(l6)>0)==(mode==2||mode==3),"L6 candidate isolation failed");}finally{Object.DestroyImmediate(l4);Object.DestroyImmediate(l6);}
                string[] names={"front","diagonal","side","rear","top"};float[] yaws={0,45,90,180,0};for(int i=0;i<5;i++){float pitch=i==4?89.9f:18.435f;Capture(preview,"views/"+mode+"-"+names[i]+".png",.055f,yaws[i],pitch);if(mode==3){var a=preview.Capture(.055f,yaws[i],pitch,2);var b=preview.Capture(.25f,yaws[i],pitch,3);try{Value("L4Red/"+names[i],Red(a));Value("L6Red/"+names[i],Red(b));Require(Red(a)>3&&Red(b)>3,"Spatial stroke disappears at view");}finally{Object.DestroyImmediate(a);Object.DestroyImmediate(b);}}}
            }
        }
        static void Context(){
            using(var a=new BlackFlashRoughCompositePreview(p,0))using(var d=new BlackFlashRoughCompositePreview(p,3)){
                Require(!d.StageRoot.GetComponentsInChildren<Collider>(true).Any()&&!d.StageRoot.GetComponentsInChildren<MonoBehaviour>(true).Any(),"QA context contains gameplay/collision behaviour");
                var original=a.Capture(.055f,0,16,0,1);var composite=d.Capture(.055f,0,16,0,1);try{int n=Diff(original,composite);Value("contextCompositeChangedPixels55ms",n);Require(n>10,"No visible context contribution");Write("context/A-055.png",original);Write("context/D-055.png",composite);}finally{Object.DestroyImmediate(original);Object.DestroyImmediate(composite);}
                // A large opaque QA-only wall must occlude all effects; no ZTest Always cheat.
                var wall=new GameObject("QA temporary opaque occluder"){hideFlags=HideFlags.HideAndDontSave,layer=31};wall.transform.SetParent(d.StageRoot.transform,false);wall.transform.localPosition=new Vector3(0,0,-2.5f);wall.transform.localScale=new Vector3(10,10,.15f);wall.AddComponent<MeshFilter>().sharedMesh=d.StageRoot.GetComponentInChildren<MeshFilter>().sharedMesh;wall.AddComponent<MeshRenderer>().sharedMaterial=d.StageRoot.GetComponentInChildren<MeshRenderer>().sharedMaterial;
                try{var image=d.Capture(.25f,0,16,0,1);try{Require(Red(image)==0,"Rough discharge renders through opaque geometry");Write("context/opaque-occlusion.png",image);}finally{Object.DestroyImmediate(image);}}finally{Object.DestroyImmediate(wall);}
            }
        }
        static void Cleanup(){
            int scenes=EditorSceneManager.previewSceneCount;for(int mode=0;mode<4;mode++)using(var preview=new BlackFlashRoughCompositePreview(p,mode)){
                preview.Sample(.30f);var points=preview.Discharges[0].Centers.ToArray();var meshIds=preview.Pressure.Concat(preview.Discharges).Select(s=>s.Mesh.GetInstanceID()).ToArray();for(int f=0;f<60;f++)preview.Sample(f/60f);preview.Sample(.30f);if(mode>=2)Require(points.Zip(preview.Discharges[0].Centers,(x,y)=>(x-y).sqrMagnitude).Sum()<.00001f,"Repeated L6 pose accumulated");Require(meshIds.SequenceEqual(preview.Pressure.Concat(preview.Discharges).Select(s=>s.Mesh.GetInstanceID())),"Per-frame mesh replacement");var image=preview.Capture(.25f,45,25,0,1);Object.DestroyImmediate(image);
            }
            Require(EditorSceneManager.previewSceneCount==scenes,"Preview scene leak");Require(!Resources.FindObjectsOfTypeAll<Mesh>().Any(m=>m.name=="Rough owned stroke mesh"||m.name=="Rough owned context cube"),"Owned mesh leak");Require(!Resources.FindObjectsOfTypeAll<Material>().Any(m=>m.name.StartsWith("Rough owned ",StringComparison.Ordinal)),"Owned material leak");Require(!Resources.FindObjectsOfTypeAll<GameObject>().Any(g=>g.name.StartsWith("Rough owned ",StringComparison.Ordinal)),"Owned object leak");var scene=SceneManager.GetActiveScene();Require(scene.rootCount==sceneRoots&&scene.isDirty==sceneDirty&&!EditorApplication.isPlaying&&Time.timeScale==1,"Gameplay scene/time changed");Require(EditorJsonUtility.ToJson(p.em,true)==originalJson,"Protected EM changed");
        }
        static void Cost(){
            using(var preview=new BlackFlashRoughCompositePreview(p,3)){
                Value("pooledAdditionalMeshes",preview.ExtraMeshCount);Value("pooledAdditionalRenderers",preview.ExtraRendererCount);Value("pooledAdditionalVertices",preview.Pressure.Concat(preview.Discharges).Sum(s=>s.Mesh.vertexCount));Value("pooledAdditionalUniqueTriangles",preview.Pressure.Concat(preview.Discharges).Sum(s=>s.Mesh.triangles.Length/3));
                foreach(float age in new[]{.055f,.25f,.40f,.50f}){preview.Sample(age);int renderers=preview.Pressure.Concat(preview.Discharges).Where(s=>s.Root.activeSelf).Sum(s=>s.Core==null?1:2);Value("activeAdditionalRendererCount/"+age,renderers);}
                var timer=Stopwatch.StartNew();for(int i=0;i<8;i++){var image=preview.Capture(.03f+i*.045f);Object.DestroyImmediate(image);}timer.Stop();Value("offlineCaptureMeanWallMsIncludesReadback",(float)timer.Elapsed.TotalMilliseconds/8);
            }
        }
        public static void CaptureEvidence(){
            p=AssetDatabase.LoadAssetAtPath<BlackFlashRoughCompositeProfile>(BlackFlashRoughCompositePreview.ProfilePath);Require(p!=null,"Run targeted QA first");root=NewRoot("capture-");report=new Report();Application.logMessageReceived+=OnLog;
            try{string[] names={"A","B","C","D"};for(int mode=0;mode<4;mode++)using(var preview=new BlackFlashRoughCompositePreview(p,mode)){
                foreach(float age in new[]{.012f,.025f,.055f,.09f,.13f,.18f,.24f,.30f,.36f,.42f,.48f,.51f})Capture(preview,"phases/"+names[mode]+"-"+age.ToString("F3",System.Globalization.CultureInfo.InvariantCulture)+".png",age);
                for(int f=0;f<60;f++){Capture(preview,names[mode]+"-front/"+f.ToString("D4")+".png",f/60f-.12f);Capture(preview,names[mode]+"-context/"+f.ToString("D4")+".png",f/60f-.12f,0,16,0,1);}
                string[] views={"front","diagonal","side","rear","top"};float[] angles={0,45,90,180,0};for(int i=0;i<5;i++){Capture(preview,"late-views/"+mode+"-"+views[i]+".png",.30f,angles[i],i==4?89.9f:18.435f);Capture(preview,"context-views/"+mode+"-"+views[i]+".png",.25f,angles[i],i==4?89.9f:16,0,1);}
                if(mode==3){for(int layer=2;layer<=3;layer++)for(int f=0;f<60;f++)Capture(preview,"D-layer-"+layer+"/"+f.ToString("D4")+".png",f/60f-.12f,0,18.435f,layer);for(int f=0;f<120;f++)Capture(preview,"D-55ms-orbit/"+f.ToString("D4")+".png",.055f,f*3,25);}
            }
                File.WriteAllText(Path.Combine(root,"profile.json"),EditorJsonUtility.ToJson(p,true));File.WriteAllText(Path.Combine(root,"capture-info.json"),"{\"samplingHz\":60,\"ageOffset\":-0.12,\"orbitHz\":30,\"orbitAge\":0.055,\"gameplayPlayMode\":false,\"scope\":\"Offline Editor preview; proxy context, no gameplay FPS claim\"}");Require(report.consoleErrors.Count==0,"Unity errors during capture");Debug.Log("ROUGH_COMPOSITE_EVIDENCE "+root);
            }finally{Application.logMessageReceived-=OnLog;File.WriteAllText(Path.Combine(root,"capture-console.json"),JsonUtility.ToJson(report,true));}
        }
    }
}
