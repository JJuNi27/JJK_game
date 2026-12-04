using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    public static class BlackFlashFullValidation
    {
        const string Root="Logs/ShibuyaPass4HFullCompositeV1QA/20261129/";
        const string Previous="Logs/ShibuyaPass4HClaudeV1QA/20261129/run-002/";
        const int W=640,H=360,Frames=54;
        static readonly float[] Yaws={0,45,90};
        static readonly CultureInfo Inv=CultureInfo.InvariantCulture;

        static BlackFlashCohesionProfile Baseline() =>
            AssetDatabase.LoadAssetAtPath<BlackFlashCohesionProfile>(BlackFlashCohesionPreview.ProfilePath);

        static string NewDirectory(string prefix)
        {
            for(int id=1;;id++)
            {
                string path=Root+prefix+"-"+id.ToString("D3");
                if(Directory.Exists(path)) continue;
                Directory.CreateDirectory(path);
                return path;
            }
        }

        static void Require(bool condition,string reason)
        {
            if(!condition) throw new InvalidOperationException(reason);
        }

        static Texture2D Capture(Texture source)
        {
            var temporary=RenderTexture.GetTemporary(source.width,source.height,0,RenderTextureFormat.ARGB32);
            var old=RenderTexture.active;
            try
            {
                Graphics.Blit(source,temporary);
                RenderTexture.active=temporary;
                var image=new Texture2D(temporary.width,temporary.height,TextureFormat.RGBA32,false);
                image.ReadPixels(new Rect(0,0,image.width,image.height),0,0);
                image.Apply();
                return image;
            }
            finally { RenderTexture.active=old; RenderTexture.ReleaseTemporary(temporary); }
        }

        static Color32[] Pixels(BlackFlashFullPreview view,float age,float yaw=0,int shot=0)
        {
            var texture=Capture(view.Render(new Rect(0,0,W,H),age,yaw,18.435f,shot));
            try { return texture.GetPixels32(); }
            finally { Object.DestroyImmediate(texture); }
        }

        static Color[] ReadMask(RenderTexture rt)
        {
            var old=RenderTexture.active;
            var read=new Texture2D(rt.width,rt.height,TextureFormat.RGBAFloat,false,true);
            try
            {
                RenderTexture.active=rt;
                read.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
                return read.GetPixels();
            }
            finally { RenderTexture.active=old; Object.DestroyImmediate(read); }
        }

        static int Id(Color c)=>c.r>.95f?Mathf.RoundToInt(c.g/c.r*8):0;
        static int Diff(Color32[] a,Color32[] b)=>a.Where((c,i)=>c.r!=b[i].r||c.g!=b[i].g||c.b!=b[i].b).Count();
        static bool Red(Color32 p)=>p.r>p.g+24&&p.r>p.b+24;

        public static void Run()
        {
            var p=BlackFlashFullProfile.Prepare();
            var basis=Baseline();
            var scene=SceneManager.GetActiveScene();
            string profile=EditorJsonUtility.ToJson(p), basisText=EditorJsonUtility.ToJson(basis);
            int roots=scene.rootCount;
            bool dirty=scene.isDirty;
            string path=NewDirectory("checks");
            var report=new BlackFlashCohesionValidation.Report { scope="Full Composite V1 Editor QA, explicit time and GPU verification." };

            void Metric(string name,float value)=>report.metrics.Add(new BlackFlashCohesionValidation.Metric{name=name,value=value});
            void Check(string name,Action test)
            {
                var result=new BlackFlashCohesionValidation.Check {name=name};
                try { test(); report.passed++; result.result="PASS"; }
                catch(Exception error) { report.failed++; result.result="FAIL"; result.detail=error.ToString(); }
                report.checks.Add(result);
                File.WriteAllText(path+"/results.json",JsonUtility.ToJson(report,true));
            }

            Check("Shaders",()=>{
                foreach(string name in new[]{"BlackFlashFullComposite","BlackFlashFullMask","BlackFlashFullArc"})
                {
                    var shader=Shader.Find("Hidden/JJK/"+name);
                    Require(shader!=null&&shader.isSupported&&!ShaderUtil.ShaderHasError(shader),name);
                }
            });
            Check("All eight layers contribute independently",()=>{
                using var v=new BlackFlashFullPreview(basis,p);
                var times=new[]{.018f,.013f,.071f,.080f,.093f,.21f,.232f,.11f};
                var missing=new List<string>();
                for(int i=0;i<times.Length;i++)
                {
                    v.Layers=FullFlashLayers.None;
                    var basisPixels=Pixels(v,times[i]);
                    v.Layers=(FullFlashLayers)(1<<i);
                    int delta=Diff(basisPixels,Pixels(v,times[i]));
                    Metric("L"+i+"LayerOnlyPixels",delta);
                    if(delta<10) missing.Add("solo L"+i);
                    v.Layers=FullFlashLayers.All;
                    var all=Pixels(v,times[i]);
                    v.Layers&=~(FullFlashLayers)(1<<i);
                    delta=Diff(all,Pixels(v,times[i]));
                    Metric("L"+i+"AllMinusLayerPixels",delta);
                    if(delta<10) missing.Add("composite L"+i);
                }
                Require(missing.Count==0,"Layers below visible threshold: "+string.Join(", ",missing));
            });
            Check("Connected cap meshes and major tip growth",()=>{
                using var v=new BlackFlashFullPreview(basis,p);
                int samples=0;
                float gap=0,tipMove=0;
                Vector3 early=default;
                for(int ms=0;ms<410;ms++)
                {
                    float t=ms*.001f;
                    v.Geometry.Sample(t,true,false);
                    foreach(var item in v.Geometry.Paths)
                    {
                        if(item.VisibleFraction<=0) continue;
                        samples++;
                        Require(item.Mesh.vertices.All(q=>float.IsFinite(q.sqrMagnitude)),"Nonfinite position");
                        if(item.Stroke.anchored) gap=Mathf.Max(gap,item.Root.magnitude);
                    }
                    if(ms==44) early=v.Geometry.Paths[2].Tip;
                    if(ms==103) tipMove=Vector3.Distance(early,v.Geometry.Paths[2].Tip);
                }
                foreach(var item in v.Geometry.Paths)
                {
                    var triangles=item.Mesh.triangles;
                    var counts=new Dictionary<(int,int),int>();
                    for(int i=0;i<triangles.Length;i++)
                    {
                        int a=triangles[i],b=triangles[i/3*3+(i+1)%3];
                        var edge=(Math.Min(a,b),Math.Max(a,b));
                        counts.TryGetValue(edge,out int count);
                        counts[edge]=count+1;
                    }
                    Require(counts.Count>0&&counts.Values.All(c=>c==2),"Open body");
                    var graph=counts.Keys.SelectMany(k=>new[]{k,(k.Item2,k.Item1)}).ToLookup(k=>k.Item1);
                    var found=new HashSet<int>{0};
                    var pending=new Queue<int>();
                    pending.Enqueue(0);
                    while(pending.Count!=0)
                        foreach(var edge in graph[pending.Dequeue()]) if(found.Add(edge.Item2)) pending.Enqueue(edge.Item2);
                    Require(found.Count==item.Mesh.vertexCount,"Disconnected body");
                }
                Metric("MeshTimeSamples",samples);
                Metric("AnchoredRootDriftMetres",gap);
                Metric("FirstReleaseTipTravelMetres",tipMove);
                Require(gap==0&&tipMove>1.3f,"Anchoring or growth missing");
            });
            Check("Rim protection, projected mass and foreground depth",()=>{
                using var v=new BlackFlashFullPreview(basis,p){Layers=FullFlashLayers.All&~FullFlashLayers.L0};
                int body=0,seam=0,min=int.MaxValue;
                foreach(float yaw in Yaws)
                foreach(float time in new[]{.051f,.094f,.164f,.235f,.292f})
                {
                    var colors=Pixels(v,time,yaw);
                    var ids=ReadMask(v.Visibility);
                    int current=0;
                    for(int k=0;k<ids.Length;k++)
                    {
                        if(Id(ids[k])!=3) continue;
                        current++;
                        if(Red(colors[k])) seam++;
                    }
                    min=Mathf.Min(min,current);
                    body+=current;
                }
                v.Fixture=true;
                var full=Pixels(v,.21f);
                var wall=ReadMask(v.Visibility);
                Require(wall.All(c=>Id(c)==0),"Foreground leaks opaque layers");
                v.Layers=FullFlashLayers.None;
                Require(Diff(full,Pixels(v,.21f))==0,"Foreground leaks additives or pressure");
                Metric("VisibleL7PixelsAllSamples",body);
                Metric("LowestVisibleL7Pixels",min);
                Metric("RedInsideL7",seam);
                Require(min>40&&seam==0,"Rupture disappeared or internal rim appeared");
            });
            Check("Pose hold is measured in elapsed seconds",()=>{
                var longer=Object.Instantiate(p);
                try
                {
                    longer.l7.lifetime=.82f;
                    using var v=new BlackFlashFullPreview(basis,longer);
                    var primary=v.Geometry.Paths[2];
                    float hold=longer.l7.start+(primary.Stroke.start+primary.Stroke.extension)*2;
                    v.Geometry.Sample(hold+.004f,true,false);
                    var first=primary.Mesh.vertices;
                    v.Geometry.Sample(hold+.021f,true,false);
                    Require(first.SequenceEqual(primary.Mesh.vertices),"Pose advanced inside the 25ms hold");
                    v.Geometry.Sample(hold+.032f,true,false);
                    Require(!first.SequenceEqual(primary.Mesh.vertices),"Pose did not advance after 25ms");
                }
                finally { Object.DestroyImmediate(longer); }
            });
            Check("Impact pulse, lower strength and clean restore",()=>{
                using var v=new BlackFlashFullPreview(basis,p);
                var peak=Pixels(v,.017f,0,1);
                Require(v.LastScreen.x>.5f,"No initial monochrome");
                v.ScreenGain=.35f;
                var low=Pixels(v,.017f,0,1);
                v.ScreenGain=0;
                var off=Pixels(v,.017f,0,1);
                Require(Diff(peak,low)>1000&&Diff(low,off)>1000,"Low and off screen setting are indistinguishable");
                v.ScreenGain=1;
                Pixels(v,.144f,0,1);
                Require(v.LastScreen.x==0&&v.LastScreen.y>0,"Internal reignition retriggers global inversion");
                var late=Pixels(v,.29f,0,1);
                Require(v.LastScreen==Vector4.zero,"L0 state remains after end");
                v.Layers&=~FullFlashLayers.L0;
                Require(Diff(late,Pixels(v,.29f,0,1))==0,"L0 does not restore output");

                var physical=Object.Instantiate(p);
                try
                {
                    physical.contrast=physical.colorWash=0;
                    using var masked=new BlackFlashFullPreview(basis,physical){Layers=FullFlashLayers.L0,Fixture=true};
                    var refract=Pixels(masked,.08f,45,1);
                    masked.Layers=FullFlashLayers.None;
                    Require(Diff(refract,Pixels(masked,.08f,45,1))==0,"Distortion samples through foreground wall");
                }
                finally { Object.DestroyImmediate(physical); }
            });
            Check("Seek, replay and resource cleanup",()=>{
                int Count<T>() where T:Object => Resources.FindObjectsOfTypeAll<T>().Count(o=>o.name.StartsWith("Full Flash"));
                int meshes=Count<Mesh>(), buffers=Count<RenderTexture>(), mats=Count<Material>();
                for(int run=0;run<3;run++)
                using(var v=new BlackFlashFullPreview(basis,p))
                {
                    var first=Pixels(v,.017f,0,1);
                    var mid=Pixels(v,.229f,45,1);
                    Pixels(v,.72f,90,1);
                    Require(Diff(mid,Pixels(v,.229f,45,1))==0&&Diff(first,Pixels(v,.017f,0,1))==0,"State affects reverse seek");
                }
                Metric("OwnedMeshDelta",Count<Mesh>()-meshes);
                Metric("OwnedRtDelta",Count<RenderTexture>()-buffers);
                Metric("OwnedMaterialDelta",Count<Material>()-mats);
                Require(meshes==Count<Mesh>()&&buffers==Count<RenderTexture>()&&mats==Count<Material>(),"Owned resources remain");
            });
            Check("Archived Codex F and Claude comparator parity",()=>{
                int delta=0;
                for(int mode=0;mode<2;mode++)
                using(var view=new BlackFlashClaudePreview(basis,BlackFlashMotionProfile.Load(),BlackFlashClaudeProfile.Load(),mode==1))
                {
                    view.ContactLight=view.Haze=true;
                    view.ScreenImpact=mode==1;
                    foreach(int f in new[]{2,9,15,23})
                    {
                        var fresh=view.Capture(f/60f,0,18.435f,1,W,H);
                        var old=new Texture2D(W,H,TextureFormat.RGBA32,false);
                        try
                        {
                            Require(ImageConversion.LoadImage(old,File.ReadAllBytes(Previous+"road/"+(mode==0?"F":"V1-L0-L1L5")+"/"+f.ToString("D4")+".png")),"Archive unreadable");
                            delta+=Diff(fresh.GetPixels32(),old.GetPixels32());
                        }
                        finally { Object.DestroyImmediate(fresh); Object.DestroyImmediate(old); }
                    }
                }
                Metric("OldRoadPixelDelta",delta);
                Require(delta==0,"Previous candidate no longer matches archive");
            });
            Check("Editor scene, timeline and asset isolation",()=>{
                Require(roots==scene.rootCount&&dirty==scene.isDirty&&!EditorApplication.isPlaying&&Time.timeScale==1,"Host Scene or time mutated");
                Require(EditorJsonUtility.ToJson(p)==profile&&EditorJsonUtility.ToJson(basis)==basisText,"Profiles mutated");
            });
            UnityEngine.Debug.Log($"FULL FLASH QA {report.passed} PASS / {report.failed} FAIL · {path}");
            if(report.failed!=0) throw new InvalidOperationException("Full Flash validation failed. "+path);
        }

        public static void CaptureEvidence()
        {
            string path=NewDirectory("capture");
            var p=BlackFlashFullProfile.Load();
            var baseline=Baseline();
            using var v=new BlackFlashFullPreview(baseline,p);
            var watch=Stopwatch.StartNew();
            int renders=0;
            void Record(string label,int yaw,int shot,FullFlashLayers flags,float intensity=1)
            {
                string folder=path+"/"+label+"/"+yaw;
                Directory.CreateDirectory(folder);
                v.Layers=flags;
                v.ScreenGain=intensity;
                for(int f=0;f<Frames;f++)
                {
                    var image=Capture(v.Render(new Rect(0,0,W,H),f/60f,yaw,18.435f,shot));
                    try {File.WriteAllBytes(folder+"/"+f.ToString("D4")+".png",image.EncodeToPNG());}
                    finally {Object.DestroyImmediate(image);}
                    renders++;
                }
            }

            // The body-only sequence is captured before the full composite.
            foreach(int yaw in new[]{0,45,90}) Record("l7only",yaw,0,FullFlashLayers.L7);
            foreach(int yaw in new[]{0,45,90}) Record("full",yaw,0,FullFlashLayers.All);
            Record("road",0,1,FullFlashLayers.All);
            Record("road-low",0,1,FullFlashLayers.All,.35f);
            Record("road-screen-off",0,1,FullFlashLayers.All&~FullFlashLayers.L0);
            File.WriteAllText(path+"/profile.json",EditorJsonUtility.ToJson(p,true));
            File.WriteAllText(path+"/environment.txt",$"{Application.unityVersion}\n{SystemInfo.graphicsDeviceType} · {SystemInfo.graphicsDeviceName}\n"+
                $"{renders} GPU frames · {W}x{H} · 60Hz explicit sampling · {watch.Elapsed} with PNG encoding\n"+
                $"Peak submitted opaque geometry vertices: {v.Geometry.PeakVertices}\nNo hit-stop, sound, or real-time performance measurement.\n");
            UnityEngine.Debug.Log("FULL FLASH CAPTURE "+path);
        }

        public static void RunAndCapture()
        {
            Run();
            CaptureEvidence();
        }
    }
}
