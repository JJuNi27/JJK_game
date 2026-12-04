using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Object=UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools {
    public sealed class BlackFlashL7Preview:IDisposable {
        public const string Folder="Assets/Shibuya/Editor/BlackFlashL7/",ProfilePath=Folder+"BlackFlash L7 QA.asset";
        public static readonly string[] Names={"BASE · 기존 G+L4","B1 · BASE+A","B2 · BASE+A+B","B3 · BASE+A+B+C"};
        public readonly BlackFlashL7Profile Settings;
        public readonly int Candidate;
        public bool Enabled=true;
        public bool WideFraming;
        public bool CameraOverridesAreOwned=>prepared&&!EditorUtility.IsPersistent(G.Engine.Settings.control.control.reference.oldEM.control.source)&&!EditorUtility.IsPersistent(cameraContext);
        public int Fixture;
        public Vector3 ImpactPoint;public Quaternion ImpactRotation=Quaternion.identity;
        public readonly bool[] Alive=new bool[3];public readonly int[] Phases=new int[3];public readonly float[] Cut1=new float[3],Cut2=new float[3];
        public Camera Camera=>utility.camera;
        public Mesh[] ExtraMeshes=>parts.Select(x=>x.mesh).ToArray();
        public Vector3[][] WorldVertices=>parts.Select(x=>x.mesh.vertices.Select(v=>x.renderer.transform.TransformPoint(v)).ToArray()).ToArray();
        public RenderTexture Visibility=>maskRT;
        public BlackFlashSpatialGlowPreview G=>modern!=null?modern.Reference:legacy.Reference;
        public int ActiveSetCount=>Alive.Count(x=>x);
        readonly PreviewRenderUtility utility;
        readonly BlackFlashPressureVisibilityPreview modern;
        readonly BlackFlashImpactPressurePreview legacy;
        readonly GameObject root;
        readonly Material mask,occluder,compose;
        readonly MeshRenderer[] main=new MeshRenderer[5],fixtures=new MeshRenderer[3];
        readonly MaterialPropertyBlock block=new MaterialPropertyBlock();
        sealed class Part {public int set,index;public Vector3[] source,vertices;public Vector2[] uv;public Mesh mesh;public MeshRenderer renderer;}
        readonly List<Part> parts=new List<Part>();
        BlackFlashRoughCompositePreview context;
        RenderTexture maskRT,outputRT;
        bool prepared,disposed;
        BlackFlashRoughCompositeProfile cameraContext;
        float originalDistance,originalStageDistance;
        Color black,red;
        public BlackFlashL7Preview(BlackFlashL7Profile p,int candidate){
            if(p==null||p.baseline==null||p.maskShader==null||p.compositeShader==null||p.sets==null||p.sets.Length!=3||p.sets.Any(x=>x==null))throw new InvalidOperationException("기준 설정·셰이더·A/B/C 세트가 필요합니다.");
            Settings=Object.Instantiate(p);Settings.hideFlags=HideFlags.HideAndDontSave;Settings.ValidateValues();Candidate=Mathf.Clamp(candidate,0,3);
            try{
                if(p.baselineL4==L7BaselineL4.OriginalLite)legacy=new BlackFlashImpactPressurePreview(p.baseline.source,3);else modern=new BlackFlashPressureVisibilityPreview(p.baseline,p.baselineL4==L7BaselineL4.LiteCT?4:3);
                utility=new PreviewRenderUtility();utility.camera.cullingMask=1<<31;utility.camera.allowHDR=true;utility.camera.clearFlags=CameraClearFlags.SolidColor;utility.camera.backgroundColor=Color.clear;utility.camera.nearClipPlane=.05f;utility.camera.farClipPlane=100;
                mask=Mat(p.maskShader,"set mask");mask.SetFloat("_Mask",1);occluder=Mat(p.maskShader,"stage depth");occluder.SetFloat("_Fixture",1);occluder.SetFloat("_Mask",2);compose=Mat(p.compositeShader,"set union + depth composition");
                root=new GameObject("L7 owned root"){hideFlags=HideFlags.HideAndDontSave,layer=31};utility.AddSingleGO(root);
                for(int i=0;i<3;i++)fixtures[i]=Renderer(Resources.GetBuiltinResource<Mesh>("Cube.fbx"),mask,"depth/union fixture "+i);
            }catch{Dispose();throw;}
        }
        Material Mat(Shader s,string name)=>new Material(s){name="L7 owned "+name,hideFlags=HideFlags.HideAndDontSave};
        MeshRenderer Renderer(Mesh m,Material mat,string name){var r=BlackFlashStrokePreview.Renderer(root.transform,m,mat,"L7 owned "+name);r.gameObject.layer=31;return r;}
        Texture Base(Rect rect,float age,float yaw,float pitch,int stage){if(prepared){float margin=WideFraming?Settings.inspectionMargin:1;G.Engine.Settings.control.control.reference.oldEM.control.source.cameraDistance=originalDistance*margin;cameraContext.stageDistance=originalStageDistance*margin;}if(modern!=null){modern.SetImpactFrame(ImpactPoint,ImpactRotation*Vector3.right,ImpactRotation*Vector3.up);return modern.Render(rect,age,yaw,pitch,stage,true);}legacy.SetImpactFrame(ImpactPoint,ImpactRotation*Vector3.right,ImpactRotation*Vector3.up);return legacy.Render(rect,age,yaw,pitch,stage,true);}
        void Prepare(){if(prepared)return;var oldPoint=ImpactPoint;var oldRotation=ImpactRotation;ImpactPoint=Vector3.zero;ImpactRotation=Quaternion.identity;try{Base(new Rect(0,0,64,64),Settings.templateAge,0,18.435f,0);
            black=G.Engine.Settings.blackColor;red=G.Engine.Settings.redColor;
            // This parent reference and its camera source were already cloned by G.Engine.
            // Clone the remaining context before changing QA camera distance, never a shared asset.
            var reference=G.Engine.Settings.control.control.reference;originalDistance=reference.oldEM.control.source.cameraDistance;cameraContext=Object.Instantiate(reference.context);cameraContext.hideFlags=HideFlags.HideAndDontSave;originalStageDistance=cameraContext.stageDistance;reference.context=cameraContext;
            for(int i=0;i<5;i++)main[i]=Renderer(G.Strokes[i].GetComponent<MeshFilter>().sharedMesh,mask,"main G depth only "+i);
            for(int set=0;set<3;set++){var def=Settings.sets[set];foreach(int index in new[]{def.firstStroke,def.secondStroke}.Where(x=>x>=0).Distinct()){
                var src=G.Strokes[index];var original=src.GetComponent<MeshFilter>().sharedMesh;var m=Object.Instantiate(original);m.name="L7 owned sampled authored stroke";m.hideFlags=HideFlags.HideAndDontSave;m.MarkDynamic();var points=original.vertices.Select(x=>src.transform.TransformPoint(x)).ToArray();
                parts.Add(new Part{set=set,index=index,source=points,vertices=new Vector3[points.Length],uv=original.uv,mesh=m,renderer=Renderer(m,mask,"set "+set+" stroke "+index)});
            }}prepared=true;
        }finally{ImpactPoint=oldPoint;ImpactRotation=oldRotation;}}
        public void SetImpactFrame(Vector3 point,Vector3 direction,Vector3 up){if(!float.IsFinite(point.sqrMagnitude)||direction.sqrMagnitude<.001f||Vector3.Cross(direction,up).sqrMagnitude<.001f)throw new ArgumentException("유효한 타격 좌표계가 필요합니다.");ImpactPoint=point;ImpactRotation=Quaternion.LookRotation(Vector3.Cross(direction.normalized,up.normalized),up.normalized);}
        static float Hash(float x)=>Mathf.Sin(x*12.9898f)*.5f+.5f;
        public void Sample(float age){Prepare();for(int i=0;i<5;i++){var src=G.Strokes[i];var dst=main[i];dst.gameObject.SetActive(Fixture==0&&src.gameObject.activeSelf);dst.transform.SetPositionAndRotation(src.transform.position,src.transform.rotation);dst.transform.localScale=src.transform.lossyScale;src.GetPropertyBlock(block);block.SetFloat("_SetId",1f/8);block.SetFloat("_L7",0);dst.SetPropertyBlock(block);}
            for(int set=0;set<3;set++){var d=Settings.sets[set];float local=age-d.start,progress=Mathf.Clamp01(local/d.duration);int phase=Mathf.Max(0,Mathf.FloorToInt(local/d.tick))+d.phaseOffset;Phases[set]=phase;
                Alive[set]=Enabled&&set<Candidate&&local>=0&&local<d.duration&&(d.blinkEvery==0||phase%d.blinkEvery!=d.blinkEvery-1);
                Cut1[set]=.31f+d.gapTravel*(Hash(phase+set*11)-.5f);Cut2[set]=.68f+d.gapTravel*(Hash(phase*3+set*7)-.5f);
                foreach(var part in parts.Where(x=>x.set==set)){
                    part.renderer.gameObject.SetActive(Fixture==0&&Alive[set]);if(!Alive[set])continue;
                    float pivotU=Cut1[set];Vector3 pivot=Vector3.zero;int count=0;for(int k=0;k<part.source.Length;k++)if(Mathf.Abs(part.uv[k].x-pivotU)<.05f){pivot+=Vector3.Scale(part.source[k],d.scale);count++;}if(count>0)pivot/=count;
                    var bend=Quaternion.Euler(d.bendDegrees*(Hash(phase+part.index)-.5f),d.bendDegrees*(Hash(phase*2+5)-.5f),d.bendDegrees*(Hash(phase+set*5)-.5f));
                    for(int k=0;k<part.source.Length;k++){float u=part.uv[k].x;int section=u<Cut1[set]?0:u<Cut2[set]?1:2;Vector3 v=Vector3.Scale(part.source[k],d.scale);if(section>0)v=pivot+bend*(v-pivot);float h=phase*13+section*17+set*7+Settings.seed*.001f;var shift=new Vector3(Hash(h)-.5f,Hash(h+2)-.5f,Hash(h+5)-.5f)*d.sectionShift;part.vertices[k]=v+(section==0?shift*.12f:shift);}
                    part.mesh.vertices=part.vertices;part.mesh.RecalculateBounds();part.mesh.RecalculateNormals();part.renderer.transform.SetPositionAndRotation(ImpactPoint+ImpactRotation*d.offset,ImpactRotation*Quaternion.Euler(d.rotation));
                    block.Clear();block.SetFloat("_Mask",1);block.SetFloat("_SetId",(set+2)/8f);block.SetFloat("_L7",1);block.SetFloat("_Cut1",Cut1[set]);block.SetFloat("_Cut2",Cut2[set]);block.SetFloat("_Gap",d.gapWidth);block.SetFloat("_Seed",Settings.seed+part.index*7);block.SetFloat("_TipSplit",1);block.SetFloat("_Erode",Mathf.Clamp01((progress-.64f)/.36f)*.8f);block.SetFloat("_Tear",progress*.25f);part.renderer.SetPropertyBlock(block);
                }
            }
            for(int i=0;i<3;i++)fixtures[i].gameObject.SetActive(Fixture>0&&(Fixture<4?i<2:i==2));
            if(Fixture>0){for(int i=0;i<2;i++){var r=fixtures[i];r.transform.position=new Vector3(i==0?-.4f:.4f,0,0);r.transform.rotation=Quaternion.identity;r.transform.localScale=new Vector3(.8f,1,.3f);int id=2;
                    if(Fixture==2||Fixture==3){bool front=i==0;r.transform.position=new Vector3(front?-.12f:0,0,front?-.6f:.6f);r.transform.localScale=front?new Vector3(.65f,1,.3f):new Vector3(1.6f,1.6f,.3f);id=(Fixture==2?front:!front)?3:2;}
                    block.Clear();block.SetFloat("_Fixture",1);block.SetFloat("_SetId",id/8f);r.SetPropertyBlock(block);
                }
                if(Fixture==4){foreach(var part in parts)part.renderer.gameObject.SetActive(Alive[part.set]);fixtures[2].sharedMaterial=occluder;fixtures[2].transform.position=new Vector3(0,0,-4);fixtures[2].transform.localScale=new Vector3(20,20,.1f);}
            }
        }
        void Context(int stage){if(stage!=0&&Fixture==0&&context==null){context=new BlackFlashRoughCompositePreview(Settings.baseline.source.raysPreset.legacy,0);utility.AddSingleGO(context.StageRoot);foreach(var r in context.StageRoot.GetComponentsInChildren<Renderer>(true))r.sharedMaterial=occluder;}if(context!=null){context.Sample(0,2,stage!=0&&Fixture==0?1:0);context.StageRoot.SetActive(stage!=0&&Fixture==0);}}
        void Buffers(Rect r){int w=Mathf.Clamp((int)r.width,32,2048),h=Mathf.Clamp((int)r.height,32,2048);if(outputRT!=null&&outputRT.width==w&&outputRT.height==h)return;Release();maskRT=Buffer(w,h,"nearest set + depth",RenderTextureFormat.ARGBFloat);outputRT=Buffer(w,h,"output",RenderTextureFormat.ARGBHalf);}
        RenderTexture Buffer(int w,int h,string name,RenderTextureFormat format){var t=new RenderTexture(w,h,0,format){name="L7 owned "+name,hideFlags=HideFlags.HideAndDontSave,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};t.Create();return t;}
        Texture Raw(Rect r){utility.BeginPreview(r,GUIStyle.none);try{utility.Render(true);}catch{utility.EndPreview();throw;}return utility.EndPreview();}
        public Texture Render(Rect rect,float age,float yaw,float pitch,int stage=0,int debug=0){Prepare();var baseline=Base(rect,age,yaw,pitch,stage);Sample(age);if((Candidate==0||!Enabled)&&Fixture==0&&debug==0)return baseline;
            utility.camera.transform.SetPositionAndRotation(G.Camera.transform.position,G.Camera.transform.rotation);utility.camera.fieldOfView=G.Camera.fieldOfView;utility.camera.backgroundColor=Color.clear;Context(stage);var prior=RenderTexture.active;
            try{Buffers(rect);var r=new Rect(0,0,outputRT.width,outputRT.height);Graphics.Blit(Raw(r),maskRT);var g=G;Vector4 widths=Vector4.zero,brightness=Vector4.zero,radii=Vector4.zero,strengths=Vector4.zero;for(int i=0;i<3;i++){var d=Settings.sets[i];widths[i]=g.Engine.Tuning.rimWidth*d.rimScale*outputRT.height/480f;brightness[i]=g.Engine.Tuning.rimBrightness*d.rimBrightness;radii[i]=g.Settings.glowRadius*d.glowScale*outputRT.height/480f;strengths[i]=g.Settings.glowStrength*d.glowStrength;}
                compose.SetTexture("_Visibility",maskRT);compose.SetColor("_Red",red);compose.SetColor("_Black",black);compose.SetColor("_Background",Settings.baseline.source.raysPreset.legacy.em.control.source.background);compose.SetVector("_Widths",widths);compose.SetVector("_Bright",brightness);compose.SetVector("_Radii",radii);compose.SetVector("_Glow",strengths);compose.SetFloat("_Age",age);compose.SetFloat("_Tolerance",Settings.depthTolerance);compose.SetFloat("_Debug",debug);compose.SetFloat("_Fixture",Fixture>0?1:0);Graphics.Blit(baseline,outputRT,compose);return outputRT;
            }finally{RenderTexture.active=prior;}
        }
        public Texture2D Capture(float age,float yaw=0,float pitch=18.435f,int stage=0,int debug=0,int size=480){var src=Render(new Rect(0,0,size,size),age,yaw,pitch,stage,debug);var rt=RenderTexture.GetTemporary(size,size,0,RenderTextureFormat.ARGB32);var prior=RenderTexture.active;try{Graphics.Blit(src,rt);RenderTexture.active=rt;var t=new Texture2D(size,size,TextureFormat.RGBA32,false);t.ReadPixels(new Rect(0,0,size,size),0,0);t.Apply();return t;}finally{RenderTexture.active=prior;RenderTexture.ReleaseTemporary(rt);}}
        public Texture2D CaptureMask(float age,float yaw=0,float pitch=18.435f,int stage=0,int size=480){Render(new Rect(0,0,size,size),age,yaw,pitch,stage,1);var prior=RenderTexture.active;try{RenderTexture.active=maskRT;var t=new Texture2D(size,size,TextureFormat.RGBAFloat,false,true);t.ReadPixels(new Rect(0,0,size,size),0,0);t.Apply();return t;}finally{RenderTexture.active=prior;}}
        void Release(){foreach(var r in new[]{maskRT,outputRT})if(r!=null){if(RenderTexture.active==r)RenderTexture.active=null;r.Release();Object.DestroyImmediate(r);}maskRT=outputRT=null;}
        public void Dispose(){if(disposed)return;disposed=true;Release();context?.Dispose();if(root!=null)Object.DestroyImmediate(root);foreach(var part in parts)if(part.mesh!=null)Object.DestroyImmediate(part.mesh);foreach(var m in new[]{mask,occluder,compose})if(m!=null)Object.DestroyImmediate(m);modern?.Dispose();legacy?.Dispose();if(cameraContext!=null)Object.DestroyImmediate(cameraContext);utility?.Cleanup();if(Settings!=null)Object.DestroyImmediate(Settings);}
    }
}
