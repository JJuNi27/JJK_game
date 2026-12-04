using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools {
    public sealed class BlackFlashPressurePreview : IDisposable {
        public const string Folder="Assets/Shibuya/Editor/BlackFlashPressureRays/",ProfilePath=Folder+"BlackFlash Pressure Rays QA.asset";
        public static readonly string[] Names={"BASE · 러프 L4 원본","D · 방향성 압력","T · 시간만 단축","DT · 방향+시간"};
        public readonly BlackFlashPressureProfile Settings;
        public readonly BlackFlashRoughCompositeProfile Config;
        public readonly SpatialStroke[] Rays;
        public readonly int Candidate;
        public bool Enabled=true,MatchPalette;
        public int OcclusionFixture;
        public BlackFlashSpatialGlowPreview Reference=>reference;
        public Camera Camera=>utility.camera;
        public bool Directional=>Candidate==1||Candidate==3;
        public bool Timed=>Candidate==2||Candidate==3;
        public Vector3 ImpactPoint;public Quaternion ImpactRotation=Quaternion.identity;
        readonly PreviewRenderUtility utility;
        readonly GameObject root,wall;
        readonly Material material,matte,composite;
        BlackFlashRoughCompositePreview context;
        BlackFlashSpatialGlowPreview reference;
        RenderTexture coreRT,maskRT,raysRT,outputRT;bool disposed;
        public BlackFlashPressurePreview(BlackFlashPressureProfile p,int candidate){
            if(p==null||p.legacy==null||p.legacy.pressure==null||p.legacy.pressure.Length<5||p.reference==null||p.compositeShader==null||p.rays==null||p.rays.Length!=5||p.rays.Any(x=>x==null))throw new InvalidOperationException("러프 L4·G 참고·합성 셰이더·역할 5개가 필요합니다.");
            Candidate=candidate;Settings=Object.Instantiate(p);Settings.hideFlags=HideFlags.HideAndDontSave;Settings.ValidateValues();Config=Object.Instantiate(p.legacy);Config.hideFlags=HideFlags.HideAndDontSave;
            try{
                if(Directional){Config.pressure=BuildDirectional();Config.pressureCount=Settings.rayCount;Config.pressureColor=Settings.pressureColor;Config.pressureLength=Config.pressureWidth=Config.pressureBrightness=1;}
                if(Timed)foreach(var s in Config.pressure){float duration=s.end-s.start;s.start*=Settings.startMultiplier;s.end=s.start+duration*Settings.durationMultiplier;s.grow*=Settings.growMultiplier;}
                Config.ValidateValues();utility=new PreviewRenderUtility();utility.camera.cullingMask=1<<31;utility.camera.nearClipPlane=.05f;utility.camera.farClipPlane=100;utility.camera.clearFlags=CameraClearFlags.SolidColor;utility.camera.allowHDR=true;
                root=new GameObject("Pressure owned frame"){hideFlags=HideFlags.HideAndDontSave,layer=31};utility.AddSingleGO(root);
                material=new Material(Config.strokeShader){name="Pressure owned reused spatial material",hideFlags=HideFlags.HideAndDontSave,renderQueue=3000};material.SetInt("_SrcBlend",(int)BlendMode.SrcAlpha);material.SetInt("_DstBlend",(int)BlendMode.One);material.SetFloat("_Rim",0);material.SetFloat("_RadiusScale",1);
                Rays=Config.pressure.Select((s,i)=>new SpatialStroke(s,false,i,Config,material,null)).ToArray();foreach(var ray in Rays){utility.AddSingleGO(ray.Root);ray.Root.transform.SetParent(root.transform,false);}
                matte=new Material(Config.stageShader){name="Pressure owned matte occluder",hideFlags=HideFlags.HideAndDontSave};matte.SetColor("_Color",Color.black);
                composite=new Material(p.compositeShader){name="Pressure owned reference compositor",hideFlags=HideFlags.HideAndDontSave};
                wall=new GameObject("Pressure owned verification wall"){hideFlags=HideFlags.HideAndDontSave,layer=31};utility.AddSingleGO(wall);wall.AddComponent<MeshFilter>().sharedMesh=Resources.GetBuiltinResource<Mesh>("Cube.fbx");wall.AddComponent<MeshRenderer>().sharedMaterial=matte;wall.transform.localScale=new Vector3(20,20,.1f);wall.SetActive(false);
                Sample(0);
            }catch{Dispose();throw;}
        }
        RoughEnergyStroke[] BuildDirectional(){var result=new RoughEnergyStroke[5];var random=new System.Random(Settings.seed);for(int i=0;i<5;i++){var s=Settings.rays[i];var old=Config.pressure[i];float Signed()=> (float)(random.NextDouble()*2-1);var q=Quaternion.Euler(Signed()*Settings.angleVariation,Signed()*Settings.angleVariation,Signed()*Settings.angleVariation);var direction=(q*s.direction.normalized).normalized;var side=Vector3.Cross(direction,Mathf.Abs(direction.y)>.9f?Vector3.forward:Vector3.up).normalized;
                Vector3[] points;if(Settings.shape==0)points=new[]{Vector3.zero,direction*.5f,direction};else if(Settings.shape==1)points=new[]{Vector3.zero,direction*.26f+side*s.bend*.45f,direction*.55f+side*s.bend,direction*.78f+side*s.bend*.55f,direction};else points=new[]{Vector3.zero,direction*.23f+side*s.bend,direction*.46f-side*s.bend*.55f,direction*.64f+side*s.bend*.45f,direction*.81f-side*s.bend*.3f,direction};
                result[i]=new RoughEnergyStroke{anchor=s.anchor,points=points,start=old.start,end=old.end,grow=old.grow,hold=0,length=s.length*(1+Signed()*Settings.lengthVariation),width=s.width*(1+Signed()*Settings.widthVariation),brightness=s.brightness,travel=s.travel,tip=old.tip,breaks=old.breaks,phase=old.phase};
            }return result;}
        public void SetImpactFrame(Vector3 point,Vector3 direction,Vector3 up){if(direction.sqrMagnitude<.001f||Vector3.Cross(direction,up).sqrMagnitude<.001f)throw new ArgumentException("타격 좌표계 방향 오류");ImpactPoint=point;ImpactRotation=Quaternion.LookRotation(Vector3.Cross(direction.normalized,up.normalized),up.normalized);}
        public void Sample(float age){root.transform.SetPositionAndRotation(ImpactPoint,ImpactRotation);Config.pressureColor=MatchPalette?Settings.pressureColor:Directional?Settings.pressureColor:Settings.legacy.pressureColor;for(int i=0;i<Rays.Length;i++)Rays[i].Sample(age,Enabled&&i<Config.pressureCount);wall.SetActive(OcclusionFixture!=0);wall.transform.position=new Vector3(0,0,OcclusionFixture==1?-4:5);}
        void Context(bool active){if(active&&context==null){context=new BlackFlashRoughCompositePreview(Settings.legacy,0);utility.AddSingleGO(context.StageRoot);}if(context!=null){context.Sample(0,2,active?1:0);context.StageRoot.SetActive(active);}}
        Texture Raw(Rect rect){utility.BeginPreview(rect,GUIStyle.none);try{utility.Render(true);}catch{utility.EndPreview();throw;}return utility.EndPreview();}
        void CameraFor(float yaw,float pitch,int stage,bool withReference){var old=Config.em.control.source;Vector3 focus=ImpactPoint+(stage==0?Vector3.zero:Vector3.up*Config.stageFocusHeight);float distance=stage==0?(withReference?Settings.reference.baseline.cameraDistance:old.cameraDistance):Config.stageDistance;var cam=utility.camera;cam.backgroundColor=stage==0?old.background:new Color(.24f,.30f,.37f);cam.fieldOfView=stage==0?old.fieldOfView:Config.stageFieldOfView;cam.transform.position=focus+Quaternion.Euler(pitch,yaw,0)*Vector3.back*distance;cam.transform.LookAt(focus);}
        RenderTexture Buffer(int w,int h,string n){var t=new RenderTexture(w,h,0,RenderTextureFormat.ARGBHalf){name="Pressure owned "+n,hideFlags=HideFlags.HideAndDontSave,wrapMode=TextureWrapMode.Clamp};t.Create();return t;}
        void Buffers(Rect rect){int w=Mathf.Clamp((int)rect.width,32,2048),h=Mathf.Clamp((int)rect.height,32,2048);if(outputRT!=null&&outputRT.width==w&&outputRT.height==h)return;Release();coreRT=Buffer(w,h,"reference");maskRT=Buffer(w,h,"black union");raysRT=Buffer(w,h,"rays");outputRT=Buffer(w,h,"output");}
        public Texture Render(Rect rect,float age,float yaw,float pitch,int stage=0,bool withReference=false){
            Sample(age);CameraFor(yaw,pitch,stage,withReference);Context(stage!=0);
            if(!withReference)return Raw(rect);
            if(reference==null)reference=new BlackFlashSpatialGlowPreview(Settings.reference,Settings.referenceCandidate);
            reference.SetImpactFrame(ImpactPoint,ImpactRotation*Vector3.right,ImpactRotation*Vector3.up);var prior=RenderTexture.active;
            try{Buffers(rect);var r=new Rect(0,0,outputRT.width,outputRT.height);Graphics.Blit(reference.Render(r,age,yaw,pitch,0,stage),coreRT);if(!Enabled)return coreRT;Graphics.Blit(reference.Render(r,age,yaw,pitch,4,stage),maskRT);
                var cam=utility.camera;cam.transform.SetPositionAndRotation(reference.Camera.transform.position,reference.Camera.transform.rotation);cam.fieldOfView=reference.Camera.fieldOfView;var bg=cam.backgroundColor;Renderer[] renderers=context!=null?context.StageRoot.GetComponentsInChildren<Renderer>():Array.Empty<Renderer>();var materials=renderers.Select(x=>x.sharedMaterials).ToArray();
                try{cam.backgroundColor=Color.black;foreach(var renderer in renderers)renderer.sharedMaterials=Enumerable.Repeat(matte,renderer.sharedMaterials.Length).ToArray();Graphics.Blit(Raw(r),raysRT);}finally{cam.backgroundColor=bg;for(int i=0;i<renderers.Length;i++)renderers[i].sharedMaterials=materials[i];}
                composite.SetTexture("_Rays",raysRT);composite.SetTexture("_Mask",maskRT);composite.SetFloat("_Priority",Settings.referencePriority);Graphics.Blit(coreRT,outputRT,composite);return outputRT;
            }finally{RenderTexture.active=prior;}
        }
        public Texture2D Capture(float age,float yaw=0,float pitch=18.435f,int stage=0,bool withReference=false,int size=480){var src=Render(new Rect(0,0,size,size),age,yaw,pitch,stage,withReference);var rt=RenderTexture.GetTemporary(size,size,0,RenderTextureFormat.ARGB32);var old=RenderTexture.active;try{Graphics.Blit(src,rt);RenderTexture.active=rt;var t=new Texture2D(size,size,TextureFormat.RGBA32,false);t.ReadPixels(new Rect(0,0,size,size),0,0);t.Apply();return t;}finally{RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);}}
        void Release(){foreach(var t in new[]{coreRT,maskRT,raysRT,outputRT})if(t!=null){if(RenderTexture.active==t)RenderTexture.active=null;t.Release();Object.DestroyImmediate(t);}coreRT=maskRT=raysRT=outputRT=null;}
        public void Dispose(){if(disposed)return;disposed=true;Release();reference?.Dispose();context?.Dispose();if(Rays!=null)foreach(var r in Rays)r?.Dispose();foreach(var m in new[]{material,matte,composite})if(m!=null)Object.DestroyImmediate(m);if(root!=null)Object.DestroyImmediate(root);if(wall!=null)Object.DestroyImmediate(wall);utility?.Cleanup();if(Config!=null)Object.DestroyImmediate(Config);if(Settings!=null)Object.DestroyImmediate(Settings);}
    }
}
