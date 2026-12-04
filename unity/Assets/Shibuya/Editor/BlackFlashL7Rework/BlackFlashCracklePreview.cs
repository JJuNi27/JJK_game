using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using Object=UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools {
    public sealed class BlackFlashCracklePreview:IDisposable {
        public const string Folder="Assets/Shibuya/Editor/BlackFlashL7Rework/",ProfilePath=Folder+"BlackFlash Crackle QA.asset";
        public static readonly string[] Names={"BASE · 보존 G + P-CT","OLD L7 · 보존 B3","NEW-B · 새 포즈·절단·재점화","NEW-B-DEPTH · 동일 시간표 + 깊이 경로"};
        public readonly BlackFlashCrackleProfile Settings;
        public readonly int Candidate;
        public bool Main=true,Pressure=true,L7=true;
        public int Fixture;
        public Vector3 ImpactPoint;public Quaternion ImpactRotation=Quaternion.identity;
        public readonly CrackleFragment[] Fragments;
        public readonly MeshRenderer[] NewRenderers;
        public Camera Camera=>utility.camera;
        public BlackFlashSpatialGlowPreview G=>baseline.Reference;
        public RenderTexture Mask=>maskRT;
        readonly BlackFlashPressureVisibilityPreview baseline;
        BlackFlashL7Preview old;
        readonly PreviewRenderUtility utility;
        readonly GameObject root;
        readonly MeshRenderer[] main=new MeshRenderer[5],fixtures=new MeshRenderer[3];
        readonly Material mask,occluder,composite;
        readonly MaterialPropertyBlock properties=new MaterialPropertyBlock();
        BlackFlashRoughCompositePreview context;
        BlackFlashRoughCompositeProfile ownedContext;
        RenderTexture maskRT,outputRT;
        bool prepared,disposed;float distance,stageDistance;
        public BlackFlashCracklePreview(BlackFlashCrackleProfile p,int candidate){
            if(p==null||p.baseline==null||p.oldL7==null||p.maskShader==null||p.compositeShader==null||p.tracks==null||p.tracks.Any(t=>t==null||t.knots==null||t.knots.Length<3))throw new ArgumentException("새 QA 참조와 설계한 파열 마디가 필요합니다.");
            Settings=Object.Instantiate(p);Settings.hideFlags=HideFlags.HideAndDontSave;Settings.ValidateValues();Candidate=Mathf.Clamp(candidate,0,3);
            try{
                baseline=new BlackFlashPressureVisibilityPreview(p.baseline,3);
                utility=new PreviewRenderUtility();utility.camera.cullingMask=1<<31;utility.camera.allowHDR=true;utility.camera.clearFlags=CameraClearFlags.SolidColor;utility.camera.backgroundColor=Color.clear;utility.camera.nearClipPlane=.05f;utility.camera.farClipPlane=100;
                root=new GameObject("Crackle owned preview"){hideFlags=HideFlags.HideAndDontSave,layer=31};utility.AddSingleGO(root);
                mask=Mat(p.maskShader,"shared ID depth");mask.SetFloat("_Mask",1);occluder=Mat(p.maskShader,"foreground depth");occluder.SetFloat("_Mask",2);occluder.SetFloat("_Fixture",1);composite=Mat(p.compositeShader,"one shared rim glow");
                var fs=new List<CrackleFragment>();var rs=new List<MeshRenderer>();for(int i=0;i<Settings.tracks.Length;i++)for(int part=0;part<2;part++){var f=new CrackleFragment(Settings.tracks[i],i,part);fs.Add(f);rs.Add(Renderer(f.Mesh,"authored track "+i+" fragment "+part));}Fragments=fs.ToArray();NewRenderers=rs.ToArray();
                for(int i=0;i<3;i++)fixtures[i]=Renderer(Resources.GetBuiltinResource<Mesh>("Cube.fbx"),"depth fixture "+i);
            }catch{Dispose();throw;}
        }
        Material Mat(Shader shader,string name)=>new Material(shader){name="Crackle owned "+name,hideFlags=HideFlags.HideAndDontSave};
        MeshRenderer Renderer(Mesh mesh,string name){var r=BlackFlashStrokePreview.Renderer(root.transform,mesh,mask,"Crackle owned "+name);r.gameObject.layer=31;return r;}
        void Prepare(){if(prepared)return;baseline.Render(new Rect(0,0,64,64),0,0,18.435f,0,true);var reference=G.Engine.Settings.control.control.reference;distance=reference.oldEM.control.source.cameraDistance;ownedContext=Object.Instantiate(reference.context);ownedContext.hideFlags=HideFlags.HideAndDontSave;stageDistance=ownedContext.stageDistance;reference.context=ownedContext;
            for(int i=0;i<5;i++)main[i]=Renderer(G.Strokes[i].GetComponent<MeshFilter>().sharedMesh,"G visibility only "+i);prepared=true;
        }
        Texture Base(Rect rect,float age,float yaw,float pitch,int stage){Prepare();var reference=G.Engine.Settings.control.control.reference;reference.oldEM.control.source.cameraDistance=distance*Settings.inspectionMargin;ownedContext.stageDistance=stageDistance*Settings.inspectionMargin;
            G.Engine.Isolate=Main?-1:99;baseline.PressureEnabled=Pressure;baseline.RaysEnabled=false;baseline.SetImpactFrame(ImpactPoint,ImpactRotation*Vector3.right,ImpactRotation*Vector3.up);return baseline.Render(rect,age,yaw,pitch,stage,true);
        }
        // Isolated adapter: mutate only OLD's disposable owned previews; never its persistent data.
        Texture Old(Rect rect,float age,float yaw,float pitch,int stage,int layer){if(old==null){old=new BlackFlashL7Preview(Settings.oldL7,3);old.Render(new Rect(0,0,64,64),0,0,18.435f);}old.Settings.inspectionMargin=Settings.inspectionMargin;old.WideFraming=true;old.Enabled=L7;old.G.Engine.Isolate=Main?-1:99;
            var field=typeof(BlackFlashL7Preview).GetField("modern",BindingFlags.NonPublic|BindingFlags.Instance);var pressure=field?.GetValue(old) as BlackFlashPressureVisibilityPreview;if(pressure!=null)pressure.PressureEnabled=Pressure;
            old.ImpactPoint=ImpactPoint;old.ImpactRotation=ImpactRotation;return old.Render(rect,age,yaw,pitch,stage,layer>=4?1:0);
        }
        public void Sample(float age){Prepare();for(int i=0;i<5;i++){var src=G.Strokes[i];var dst=main[i];dst.gameObject.SetActive(Fixture==0&&Main&&src.gameObject.activeSelf);dst.transform.SetPositionAndRotation(src.transform.position,src.transform.rotation);dst.transform.localScale=src.transform.lossyScale;src.GetPropertyBlock(properties);properties.SetFloat("_SetId",1f/8);properties.SetFloat("_New",0);properties.SetFloat("_Mask",1);dst.SetPropertyBlock(properties);}
            for(int i=0;i<Fragments.Length;i++){var f=Fragments[i];f.Sample(age,Settings,Candidate==3);var r=NewRenderers[i];r.gameObject.SetActive(Fixture==0&&L7&&Candidate>=2&&f.Alive);r.transform.SetPositionAndRotation(ImpactPoint,ImpactRotation);var t=Settings.tracks[f.track];properties.Clear();properties.SetFloat("_SetId",2f/8);properties.SetFloat("_Mask",1);properties.SetFloat("_New",1);properties.SetFloat("_Track",f.track+1);properties.SetFloat("_Seed",Settings.seed+f.track*13);properties.SetFloat("_Fade",Mathf.InverseLerp(t.end-Settings.fadeDuration,t.end,age));r.SetPropertyBlock(properties);}
            Fixtures();
        }
        void Fixtures(){for(int i=0;i<3;i++)fixtures[i].gameObject.SetActive(Fixture>0&&(Fixture==5?true:i<2));if(Fixture==0)return;
            for(int i=0;i<3;i++){var r=fixtures[i];r.sharedMaterial=mask;r.transform.rotation=Quaternion.identity;r.transform.position=new Vector3(i==0?-.35f:.35f,0,0);r.transform.localScale=new Vector3(1,1.5f,.25f);int id=2;
                if(Fixture==2||Fixture==3){bool front=i==0;r.transform.position=new Vector3(front?-.17f:0,0,front?-1:1);r.transform.localScale=front?new Vector3(.8f,1.4f,.25f):new Vector3(2.2f,2.2f,.25f);id=(Fixture==2?front:!front)?1:2;}
                if(Fixture==4){r.transform.position=new Vector3(i==0?-.1f:.1f,0,i==0?-.025f:.025f);r.transform.rotation=Quaternion.Euler(0,0,i==0?35:-35);r.transform.localScale=new Vector3(.5f,2,.18f);id=i==0?1:2;}
                if(Fixture==5){r.transform.position=new Vector3((i-1)*.22f,0,(i-1)*.05f);r.transform.rotation=Quaternion.Euler(0,0,i*53);r.transform.localScale=new Vector3(.45f,2,.15f);id=i==0?1:2;}
                properties.Clear();properties.SetFloat("_Fixture",1);properties.SetFloat("_Mask",1);properties.SetFloat("_SetId",id/8f);r.SetPropertyBlock(properties);
            }
            if(Fixture==6){fixtures[0].gameObject.SetActive(false);fixtures[1].gameObject.SetActive(false);fixtures[2].gameObject.SetActive(true);fixtures[2].sharedMaterial=occluder;fixtures[2].transform.position=new Vector3(0,0,-5);fixtures[2].transform.rotation=Quaternion.identity;fixtures[2].transform.localScale=new Vector3(30,30,.1f);fixtures[2].SetPropertyBlock(null);for(int i=0;i<NewRenderers.Length;i++)NewRenderers[i].gameObject.SetActive(L7&&Fragments[i].Alive);}
        }
        void Context(int stage){if(stage!=0&&context==null){context=new BlackFlashRoughCompositePreview(Settings.baseline.source.raysPreset.legacy,0);utility.AddSingleGO(context.StageRoot);foreach(var r in context.StageRoot.GetComponentsInChildren<Renderer>(true)){r.sharedMaterials=Enumerable.Repeat(occluder,r.sharedMaterials.Length).ToArray();r.SetPropertyBlock(null);}}
            if(context!=null){context.Sample(0,2,stage!=0&&Fixture==0?1:0);context.StageRoot.SetActive(stage!=0&&Fixture==0);}
        }
        RenderTexture Buffer(int w,int h,string name,RenderTextureFormat format){var rt=new RenderTexture(w,h,0,format){name="Crackle owned "+name,hideFlags=HideFlags.HideAndDontSave,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};rt.Create();return rt;}
        void Buffers(Rect r){int w=Mathf.Clamp((int)r.width,32,1600),h=Mathf.Clamp((int)r.height,32,1600);if(outputRT!=null&&outputRT.width==w&&outputRT.height==h)return;Release();maskRT=Buffer(w,h,"shared mask",RenderTextureFormat.ARGBFloat);outputRT=Buffer(w,h,"single composite",RenderTextureFormat.ARGBHalf);}
        Texture Raw(Rect r){utility.BeginPreview(r,GUIStyle.none);try{utility.Render(true);}catch{utility.EndPreview();throw;}return utility.EndPreview();}
        public Texture Render(Rect rect,float age,float yaw,float pitch,int stage=0,int layer=0){Prepare();if(Candidate==1&&Fixture==0)return Old(rect,age,yaw,pitch,stage,layer);var source=Base(rect,age,yaw,pitch,stage);Sample(age);if((Candidate==0||!L7||!Fragments.Any(f=>f.Alive))&&Fixture==0&&layer==0)return source;
            utility.camera.transform.SetPositionAndRotation(G.Camera.transform.position,G.Camera.transform.rotation);utility.camera.fieldOfView=G.Camera.fieldOfView;Context(stage);var previous=RenderTexture.active;
            try{Buffers(rect);var r=new Rect(0,0,outputRT.width,outputRT.height);Graphics.Blit(Raw(r),maskRT);composite.SetTexture("_Visibility",maskRT);composite.SetColor("_Black",G.Engine.Settings.blackColor);composite.SetColor("_Red",G.Engine.Settings.redColor);composite.SetColor("_Background",Settings.baseline.source.raysPreset.legacy.em.control.source.background);composite.SetFloat("_Width",G.Engine.Tuning.rimWidth*Settings.rimWidthScale*outputRT.height/480f);composite.SetFloat("_Brightness",G.Engine.Tuning.rimBrightness*Settings.rimBrightnessScale);composite.SetFloat("_MainWidth",G.Engine.Tuning.rimWidth*outputRT.height/480f);composite.SetFloat("_MainBrightness",G.Engine.Tuning.rimBrightness);composite.SetFloat("_Radius",G.Settings.glowRadius*Settings.glowRadiusScale*outputRT.height/480f);composite.SetFloat("_Strength",G.Settings.glowStrength*Settings.glowStrengthScale);composite.SetFloat("_Separation",Settings.separatedRimDistance/20);composite.SetFloat("_Layer",layer);composite.SetFloat("_Fixture",Fixture>0?1:0);Graphics.Blit(source,outputRT,composite);return outputRT;}finally{RenderTexture.active=previous;}
        }
        public Texture2D Capture(float age,float yaw=0,float pitch=18.435f,int stage=0,int layer=0,int size=480){var src=Render(new Rect(0,0,size,size),age,yaw,pitch,stage,layer);var rt=RenderTexture.GetTemporary(size,size,0,RenderTextureFormat.ARGB32);var previous=RenderTexture.active;try{Graphics.Blit(src,rt);RenderTexture.active=rt;var t=new Texture2D(size,size,TextureFormat.RGBA32,false);t.ReadPixels(new Rect(0,0,size,size),0,0);t.Apply();return t;}finally{RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);}}
        public Texture2D CaptureMask(float age,float yaw=0,float pitch=18.435f,int stage=0,int size=480){Render(new Rect(0,0,size,size),age,yaw,pitch,stage,4);var previous=RenderTexture.active;try{RenderTexture.active=maskRT;var t=new Texture2D(size,size,TextureFormat.RGBAFloat,false,true);t.ReadPixels(new Rect(0,0,size,size),0,0);t.Apply();return t;}finally{RenderTexture.active=previous;}}
        public string EventText(float age)=>string.Join("\n",Settings.tracks.Select((t,i)=>i+" · "+t.role+": "+(age<t.start?"점화 대기":age>=t.end?"소거":age>=t.cutAt?"절단·분리":age>t.holdUntil?"재구성":"점화·유지")));
        void Release(){foreach(var r in new[]{maskRT,outputRT})if(r!=null){if(RenderTexture.active==r)RenderTexture.active=null;r.Release();Object.DestroyImmediate(r);}maskRT=outputRT=null;}
        public void Dispose(){if(disposed)return;disposed=true;Release();old?.Dispose();context?.Dispose();if(root!=null)Object.DestroyImmediate(root);if(Fragments!=null)foreach(var f in Fragments)f?.Dispose();foreach(var m in new[]{mask,occluder,composite})if(m!=null)Object.DestroyImmediate(m);baseline?.Dispose();if(ownedContext!=null)Object.DestroyImmediate(ownedContext);utility?.Cleanup();if(Settings!=null)Object.DestroyImmediate(Settings);}
    }
}
