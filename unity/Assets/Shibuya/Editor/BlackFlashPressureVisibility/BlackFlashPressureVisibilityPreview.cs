using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools {
    public sealed class BlackFlashPressureVisibilityPreview : IDisposable {
        public const string Folder="Assets/Shibuya/Editor/BlackFlashPressureVisibility/",ProfilePath=Folder+"BlackFlash Pressure Visibility QA.asset";
        public static readonly string[] Names={"P-BASE · 원본 그대로","P-C · 내부 대비만","P-T · Peak 곡선만","P-CT · 대비+Peak","DP-Lite-CT · 약한 보조선+CT"};
        public readonly BlackFlashPressureVisibilityProfile Tuning;
        public int Background;
        public bool TransparentProbe;
        public bool Contrast=>Candidate==1||Candidate==3||Candidate==4;
        public bool Timing=>Candidate>=2;
        public readonly BlackFlashImpactPressureProfile Settings;
        public readonly BlackFlashPressurePreview RaySampler;
        public readonly AirPressureFront Front;
        public readonly MeshRenderer FrontRenderer;
        public readonly MeshRenderer[] RayRenderers;
        public readonly int Candidate;
        public bool PressureEnabled=true,RaysEnabled=true;
        public int OcclusionFixture;
        public Vector3 ImpactPoint;public Quaternion ImpactRotation=Quaternion.identity;
        public bool HasPressure=>true;
        public bool HasRays=>Candidate==4;
        public Camera Camera=>utility.camera;
        public BlackFlashSpatialGlowPreview Reference=>reference;
        readonly PreviewRenderUtility utility;
        readonly Material air,matte,composite;
        readonly GameObject root,wall;
        readonly MaterialPropertyBlock block=new MaterialPropertyBlock();
        BlackFlashRoughCompositePreview context;
        BlackFlashSpatialGlowPreview reference;
        RenderTexture coreRT,maskRT,airRT,raysRT,outputRT;
        bool disposed;
        public BlackFlashPressureVisibilityPreview(BlackFlashPressureVisibilityProfile preset,int candidate){
            if(preset==null||preset.source==null||preset.contrastShader==null)throw new InvalidOperationException("원본과 대비 설정이 필요합니다.");Tuning=Object.Instantiate(preset);Tuning.hideFlags=HideFlags.HideAndDontSave;Tuning.ValidateValues();var p=preset.source;
            if(p==null||p.raysPreset==null||p.raysPreset.referenceCandidate!=2||p.surfaceShader==null||p.compositeShader==null||p.patches==null||p.patches.Length!=3||p.patches.Any(x=>x==null))throw new InvalidOperationException("기존 D·지정 G·새 셰이더·부분 전면3개가 필요합니다.");
            Candidate=candidate;Settings=Object.Instantiate(p);Settings.hideFlags=HideFlags.HideAndDontSave;Settings.ValidateValues();if(Timing)Settings.opacityCurve=new AnimationCurve(Tuning.peakCurve.keys);
            try{
                RaySampler=new BlackFlashPressurePreview(p.raysPreset,1);
                if(HasRays){RaySampler.Config.pressureCount=Mathf.Min(RaySampler.Config.pressureCount,Settings.liteCount);RaySampler.Config.pressureBrightness*=Settings.liteBrightness;RaySampler.Config.pressureWidth*=Settings.liteWidth;}
                utility=new PreviewRenderUtility();utility.camera.cullingMask=1<<31;utility.camera.nearClipPlane=.05f;utility.camera.farClipPlane=100;utility.camera.clearFlags=CameraClearFlags.SolidColor;utility.camera.allowHDR=true;
                root=new GameObject("AirVisibility owned root"){hideFlags=HideFlags.HideAndDontSave,layer=31};utility.AddSingleGO(root);
                air=new Material(Contrast?Tuning.contrastShader:p.surfaceShader){name="AirVisibility owned pressure material",hideFlags=HideFlags.HideAndDontSave,renderQueue=2980};Front=new AirPressureFront(Settings);FrontRenderer=BlackFlashStrokePreview.Renderer(root.transform,Front.Mesh,air,"AirVisibility owned pressure front");FrontRenderer.gameObject.layer=31;
                RayRenderers=new MeshRenderer[5];for(int i=0;i<5;i++){var source=RaySampler.Rays[i].Glow;RayRenderers[i]=BlackFlashStrokePreview.Renderer(root.transform,RaySampler.Rays[i].Mesh,source.sharedMaterial,"AirVisibility owned borrowed ray "+i);RayRenderers[i].gameObject.layer=31;}
                // Unlike the old stage shader, this existing fixture surface preserves alpha=0.
                // Matte fragments write depth without creating opaque black holes in premultiplied air.
                matte=new Material(p.raysPreset.reference.baseline.surfaceShader){name="AirVisibility owned matte",hideFlags=HideFlags.HideAndDontSave};matte.SetFloat("_Fixture",1);matte.SetFloat("_Mask",0);matte.SetColor("_Color",Color.clear);
                composite=new Material(p.compositeShader){name="AirVisibility owned comparison compositor",hideFlags=HideFlags.HideAndDontSave};
                wall=new GameObject("AirVisibility owned occlusion fixture"){hideFlags=HideFlags.HideAndDontSave,layer=31};utility.AddSingleGO(wall);wall.AddComponent<MeshFilter>().sharedMesh=Resources.GetBuiltinResource<Mesh>("Cube.fbx");wall.AddComponent<MeshRenderer>().sharedMaterial=matte;wall.transform.localScale=new Vector3(20,20,.1f);wall.SetActive(false);Sample(0);
            }catch{Dispose();throw;}
        }
        public void SetImpactFrame(Vector3 point,Vector3 direction,Vector3 up){if(!float.IsFinite(point.sqrMagnitude)||!float.IsFinite(direction.sqrMagnitude)||direction.sqrMagnitude<.001f||Vector3.Cross(direction,up).sqrMagnitude<.001f)throw new ArgumentException("유효한 타격 좌표계가 필요합니다.");ImpactPoint=point;ImpactRotation=Quaternion.LookRotation(Vector3.Cross(direction.normalized,up.normalized),up.normalized);}
        public void Sample(float age){RaySampler.SetImpactFrame(ImpactPoint,ImpactRotation*Vector3.right,ImpactRotation*Vector3.up);RaySampler.Enabled=HasRays&&RaysEnabled;RaySampler.Sample(age);
            for(int i=0;i<5;i++){var src=RaySampler.Rays[i].Glow;var dst=RayRenderers[i];dst.gameObject.SetActive(HasRays&&RaysEnabled&&RaySampler.Rays[i].Root.activeSelf);dst.transform.SetPositionAndRotation(src.transform.position,src.transform.rotation);dst.transform.localScale=src.transform.lossyScale;src.GetPropertyBlock(block);dst.SetPropertyBlock(block);}
            bool alive=HasPressure&&PressureEnabled&&float.IsFinite(age)&&age>=Settings.start&&age<Settings.End;FrontRenderer.gameObject.SetActive(alive);
            if(alive){Front.Sample(age);var d=Settings.direction.normalized;var up=Mathf.Abs(Vector3.Dot(d,Vector3.up))>.98f?Vector3.forward:Vector3.up;var local=Quaternion.LookRotation(Vector3.Cross(d,up),up);FrontRenderer.transform.SetPositionAndRotation(ImpactPoint,ImpactRotation*local);
                float life=Mathf.Clamp01((age-Settings.start)/(Settings.End-Settings.start)),fade=Mathf.Clamp01((age-Settings.start-Settings.expansion-Settings.hold)/Settings.fade);float gain=Settings.opacityCurve.Evaluate(life);gain=float.IsFinite(gain)?Mathf.Clamp01(gain):0;
                block.Clear();block.SetColor("_Color",Settings.color);block.SetFloat("_Opacity",Settings.opacity*gain);block.SetFloat("_Age",age);block.SetFloat("_Dissolve",fade);block.SetFloat("_Irregularity",Settings.irregularity);block.SetFloat("_Flow",Settings.flowSpeed);block.SetFloat("_InnerGain",Tuning.innerOpacityGain);block.SetFloat("_Brightness",Tuning.innerBrightness);block.SetFloat("_Shade",Tuning.compressionShade);block.SetFloat("_Contrast",Tuning.contrast);block.SetFloat("_EdgeOpacity",Tuning.edgeOpacity);block.SetFloat("_EdgePower",Tuning.edgePower);FrontRenderer.SetPropertyBlock(block);
            }wall.SetActive(OcclusionFixture!=0);wall.transform.position=new Vector3(0,0,OcclusionFixture==1?-4:5);
        }
        void Context(bool enabled){if(enabled&&context==null){context=new BlackFlashRoughCompositePreview(Settings.raysPreset.legacy,0);utility.AddSingleGO(context.StageRoot);}if(context!=null){context.Sample(0,2,enabled?1:0);context.StageRoot.SetActive(enabled);}}
        void Visible(bool pressure,bool rays){FrontRenderer.enabled=pressure;foreach(var r in RayRenderers)r.enabled=rays;}
        Texture Raw(Rect rect){utility.BeginPreview(rect,GUIStyle.none);try{utility.Render(true);}catch{utility.EndPreview();throw;}return utility.EndPreview();}
        void CameraFor(float yaw,float pitch,int stage,bool withG){var old=Settings.raysPreset.legacy;var source=old.em.control.source;Vector3 focus=ImpactPoint+(stage==0?Vector3.zero:Vector3.up*old.stageFocusHeight);var cam=utility.camera;cam.fieldOfView=stage==0?source.fieldOfView:old.stageFieldOfView;cam.backgroundColor=TransparentProbe?Color.clear:Background==1?Tuning.darkBackground:Background==2?Tuning.brightBackground:stage==0?source.background:new Color(.24f,.30f,.37f);cam.transform.position=focus+Quaternion.Euler(pitch,yaw,0)*Vector3.back*(stage==0?(withG?Settings.raysPreset.reference.baseline.cameraDistance:source.cameraDistance*Tuning.soloCameraMargin):old.stageDistance);cam.transform.LookAt(focus);}
        RenderTexture Buffer(int w,int h,string name){var t=new RenderTexture(w,h,0,RenderTextureFormat.ARGBHalf){name="AirVisibility owned "+name,hideFlags=HideFlags.HideAndDontSave,wrapMode=TextureWrapMode.Clamp};t.Create();return t;}
        void Buffers(Rect rect){int w=Mathf.Clamp((int)rect.width,32,2048),h=Mathf.Clamp((int)rect.height,32,2048);if(outputRT!=null&&outputRT.width==w&&outputRT.height==h)return;Release();coreRT=Buffer(w,h,"G");maskRT=Buffer(w,h,"union");airRT=Buffer(w,h,"air premultiplied");raysRT=Buffer(w,h,"rays");outputRT=Buffer(w,h,"output");}
        static void Clear(RenderTexture rt){var old=RenderTexture.active;try{RenderTexture.active=rt;GL.Clear(false,true,Color.clear);}finally{RenderTexture.active=old;}}
        public Texture Render(Rect rect,float age,float yaw,float pitch,int stage=0,bool withG=false){Sample(age);CameraFor(yaw,pitch,stage,withG);Context(stage!=0);Visible(true,true);if(!withG)return Raw(rect);
            if(reference==null)reference=new BlackFlashSpatialGlowPreview(Settings.raysPreset.reference,2);reference.Background=Background;reference.Settings.darkBackground=Tuning.darkBackground;reference.Settings.brightBackground=Tuning.brightBackground;reference.SetImpactFrame(ImpactPoint,ImpactRotation*Vector3.right,ImpactRotation*Vector3.up);var prior=RenderTexture.active;
            try{Buffers(rect);var r=new Rect(0,0,outputRT.width,outputRT.height);Graphics.Blit(reference.Render(r,age,yaw,pitch,0,stage),coreRT);bool wantsAir=HasPressure&&PressureEnabled,wantsRays=HasRays&&RaysEnabled;if(!wantsAir&&!wantsRays)return coreRT;
                Graphics.Blit(reference.Render(r,age,yaw,pitch,4,stage),maskRT);var cam=utility.camera;cam.transform.SetPositionAndRotation(reference.Camera.transform.position,reference.Camera.transform.rotation);cam.fieldOfView=reference.Camera.fieldOfView;var bg=cam.backgroundColor;
                var renderers=context!=null?context.StageRoot.GetComponentsInChildren<Renderer>():Array.Empty<Renderer>();var materials=renderers.Select(x=>x.sharedMaterials).ToArray();
                try{cam.backgroundColor=Color.clear;foreach(var renderer in renderers)renderer.sharedMaterials=Enumerable.Repeat(matte,renderer.sharedMaterials.Length).ToArray();if(wantsAir){Visible(true,false);Graphics.Blit(Raw(r),airRT);}else Clear(airRT);if(wantsRays){Visible(false,true);Graphics.Blit(Raw(r),raysRT);}else Clear(raysRT);}
                finally{Visible(true,true);cam.backgroundColor=bg;for(int i=0;i<renderers.Length;i++)renderers[i].sharedMaterials=materials[i];}
                composite.SetTexture("_Pressure",airRT);composite.SetTexture("_Rays",raysRT);composite.SetTexture("_Mask",maskRT);composite.SetFloat("_Priority",Settings.raysPreset.referencePriority);Graphics.Blit(coreRT,outputRT,composite);return outputRT;
            }finally{RenderTexture.active=prior;}
        }
        public Texture2D Capture(float age,float yaw=0,float pitch=18.435f,int stage=0,bool withG=false,int size=480){var src=Render(new Rect(0,0,size,size),age,yaw,pitch,stage,withG);var rt=RenderTexture.GetTemporary(size,size,0,RenderTextureFormat.ARGB32);var old=RenderTexture.active;try{Graphics.Blit(src,rt);RenderTexture.active=rt;var t=new Texture2D(size,size,TextureFormat.RGBA32,false);t.ReadPixels(new Rect(0,0,size,size),0,0);t.Apply();return t;}finally{RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);}}
        void Release(){foreach(var rt in new[]{coreRT,maskRT,airRT,raysRT,outputRT})if(rt!=null){if(RenderTexture.active==rt)RenderTexture.active=null;rt.Release();Object.DestroyImmediate(rt);}coreRT=maskRT=airRT=raysRT=outputRT=null;}
        public void Dispose(){if(disposed)return;disposed=true;Release();reference?.Dispose();context?.Dispose();if(root!=null)Object.DestroyImmediate(root);if(wall!=null)Object.DestroyImmediate(wall);Front?.Dispose();RaySampler?.Dispose();foreach(var m in new[]{air,matte,composite})if(m!=null)Object.DestroyImmediate(m);utility?.Cleanup();if(Settings!=null)Object.DestroyImmediate(Settings);if(Tuning!=null)Object.DestroyImmediate(Tuning);}
    }
}
