using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using Object=UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools {
    // QA adapter: borrow V2's sampled meshes and material properties without editing its renderer.
    public sealed class BlackFlashSpatialGlowPreview : IDisposable {
        public const string Folder="Assets/Shibuya/Editor/BlackFlashSpatialGlow/",ProfilePath=Folder+"BlackFlash Spatial Glow QA.asset";
        public static readonly string[] Names={"BASE · 원본 V2 D","M · 공간 움직임만","G · 부드러운 붉은 후광만","MG · 움직임+후광"};
        public readonly BlackFlashSpatialGlowProfile Settings;
        public readonly BlackFlashPairedPolishPreview Engine;
        public readonly MeshRenderer[] Strokes;
        public readonly Vector3[] Roots=new Vector3[5],Tips=new Vector3[5];
        public readonly float[] Progress=new float[5];
        public readonly int Candidate;
        public bool Motion=>Candidate==1||Candidate==3;
        public bool Glow=>Candidate==2||Candidate==3;
        public bool GlowEnabled=true;
        public int DebugScene,Background;
        public Vector3 ImpactPoint;
        public Quaternion ImpactRotation=Quaternion.identity;
        public Camera Camera=>utility.camera;
        public int OwnedRTCount=>new[]{sceneRT,maskRT,sharpRT,horizontalRT,glowRT,outputRT}.Count(x=>x!=null);
        readonly PreviewRenderUtility utility;
        readonly BlackFlashRoughCompositePreview context;
        readonly GameObject root;
        readonly Material black,mask,occluder,cover,contour,glow;
        readonly MaterialPropertyBlock properties=new MaterialPropertyBlock();
        readonly MeshRenderer[] boxes=new MeshRenderer[2];readonly MeshRenderer blocker;
        readonly Renderer[] stageRenderers;readonly Material[][] stageMaterials,stageMasks;
        readonly Vector3[] anchors=new Vector3[5];
        RenderTexture sceneRT,maskRT,sharpRT,horizontalRT,glowRT,outputRT;bool disposed;

        public BlackFlashSpatialGlowPreview(BlackFlashSpatialGlowProfile p,int candidate) {
            if(p==null||p.baseline==null||p.glowShader==null||p.paths==null||p.paths.Length!=5||p.paths.Any(x=>x==null)||p.motion==null)throw new InvalidOperationException("V2 설정·후광 셰이더·공간 경로 5개·이동 곡선이 필요합니다.");
            Candidate=candidate;Settings=Object.Instantiate(p);Settings.hideFlags=HideFlags.HideAndDontSave;Settings.ValidateValues();
            try {
                Engine=new BlackFlashPairedPolishPreview(p.baseline,3);
                utility=new PreviewRenderUtility();utility.camera.cullingMask=1<<31;utility.camera.clearFlags=CameraClearFlags.SolidColor;utility.camera.nearClipPlane=.05f;utility.camera.farClipPlane=100;utility.camera.allowHDR=true;
                black=Mat(p.baseline.surfaceShader,"black");mask=Mat(p.baseline.surfaceShader,"mask");mask.SetFloat("_Mask",1);
                occluder=Mat(p.baseline.surfaceShader,"occluder");occluder.SetFloat("_Mask",2);occluder.SetFloat("_Fixture",1);
                cover=Mat(p.baseline.surfaceShader,"cover");cover.SetFloat("_Fixture",1);cover.SetColor("_Color",new Color(.20f,.34f,.43f));
                contour=Mat(p.baseline.unionShader,"sharp union");glow=Mat(p.glowShader,"soft glow");
                root=new GameObject("Spatial owned root"){hideFlags=HideFlags.HideAndDontSave,layer=31};utility.AddSingleGO(root);
                Strokes=new MeshRenderer[5];
                for(int i=0;i<5;i++) {
                    Strokes[i]=BlackFlashStrokePreview.Renderer(root.transform,Engine.Meshes[i],black,"Spatial owned stroke "+i);Strokes[i].gameObject.layer=31;
                    var mesh=Engine.Sources[i].sharedMesh;float min=mesh.uv.Min(u=>u.x);var ids=Enumerable.Range(0,mesh.vertexCount).Where(k=>Mathf.Abs(mesh.uv[k].x-min)<.0001f).ToArray();
                    anchors[i]=ids.Select(k=>mesh.vertices[k]).Aggregate(Vector3.zero,(a,b)=>a+b)/ids.Length;
                }
                context=new BlackFlashRoughCompositePreview(Engine.Settings.control.control.reference.context,0);utility.AddSingleGO(context.StageRoot);
                stageRenderers=context.StageRoot.GetComponentsInChildren<Renderer>(true);stageMaterials=stageRenderers.Select(x=>x.sharedMaterials).ToArray();stageMasks=stageMaterials.Select(x=>Enumerable.Repeat(occluder,x.Length).ToArray()).ToArray();
                var cube=Resources.GetBuiltinResource<Mesh>("Cube.fbx");for(int i=0;i<2;i++)boxes[i]=BlackFlashStrokePreview.Renderer(root.transform,cube,black,"Spatial owned fixture "+i);
                blocker=BlackFlashStrokePreview.Renderer(root.transform,cube,cover,"Spatial owned blocker");
                foreach(var t in root.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;
                Sample(0);
            } catch { Dispose();throw; }
        }
        static Material Mat(Shader s,string n)=>new Material(s){name="Spatial owned "+n,hideFlags=HideFlags.HideAndDontSave};
        public void SetImpactFrame(Vector3 point,Vector3 attackDirection,Vector3 up) {
            if(attackDirection.sqrMagnitude<.0001f||Vector3.Cross(attackDirection,up).sqrMagnitude<.0001f)throw new ArgumentException("타격 방향과 위 방향이 평행하거나 비어 있습니다.");
            ImpactPoint=point;ImpactRotation=Quaternion.LookRotation(Vector3.Cross(attackDirection.normalized,up.normalized),up.normalized);
        }
        public void Sample(float age) {
            Engine.Sample(age);
            for(int i=0;i<5;i++) {
                var src=Engine.Renderers[i];var dst=Strokes[i];bool active=Engine.Pivots[i].gameObject.activeSelf&&DebugScene<2;dst.gameObject.SetActive(active);if(!active)continue;
                var t=src.transform;var anchor=t.TransformPoint(anchors[i]);var path=Settings.paths[i];float elapsed=age-Engine.Settings.pairs[i].start-path.delay;
                float amount=Motion&&elapsed>0?Mathf.Clamp01(Settings.motion.Evaluate(Mathf.Clamp01(elapsed/path.duration)))*Settings.motionStrength:0;Progress[i]=amount;
                var q=Quaternion.Euler(path.sweep*amount);Vector3 shift=Vector3.ClampMagnitude(path.rootTravel*amount,Settings.rootTravelLimit);
                Vector3 position=anchor+q*(t.position-anchor)+shift;
                dst.transform.SetPositionAndRotation(ImpactPoint+ImpactRotation*position,ImpactRotation*q*t.rotation);dst.transform.localScale=t.lossyScale;
                src.GetPropertyBlock(properties);dst.SetPropertyBlock(properties);
                Roots[i]=ImpactPoint+ImpactRotation*(anchor+shift);
                var v=Engine.Meshes[i].vertices;var uv=Engine.Meshes[i].uv;float max=uv.Max(x=>x.x);Vector3 tip=Vector3.zero;int count=0;for(int k=0;k<v.Length;k++)if(uv[k].x>max-.0001f){tip+=dst.transform.TransformPoint(v[k]);count++;}Tips[i]=tip/Mathf.Max(1,count);
            }
            for(int i=0;i<2;i++){boxes[i].gameObject.SetActive(DebugScene>=2);float x=DebugScene==2?.5f:DebugScene==5?.9f:.25f;boxes[i].transform.localPosition=new Vector3(i==0?-x:x,0,DebugScene==4?(i==0?-.8f:.8f):0);properties.Clear();properties.SetFloat("_PairId",(i+1)/6f);properties.SetFloat("_Fixture",1);boxes[i].SetPropertyBlock(properties);}
            blocker.gameObject.SetActive(DebugScene>=6);blocker.transform.localPosition=new Vector3(0,0,DebugScene==7?1.7f:-1.7f);blocker.transform.localScale=new Vector3(.65f,2,.2f);
        }
        void Materials(Material m){foreach(var r in Strokes)r.sharedMaterial=m;foreach(var r in boxes)r.sharedMaterial=m;}
        Texture Raw(Rect rect){utility.BeginPreview(rect,GUIStyle.none);try{utility.Render(true);}catch{utility.EndPreview();throw;}return utility.EndPreview();}
        RenderTexture Buffer(int w,int h,string n){var t=new RenderTexture(w,h,0,RenderTextureFormat.ARGBHalf){name="Spatial owned "+n,hideFlags=HideFlags.HideAndDontSave,filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};t.Create();return t;}
        void Buffers(int w,int h){if(outputRT!=null&&outputRT.width==w&&outputRT.height==h)return;Release();sceneRT=Buffer(w,h,"scene");maskRT=Buffer(w,h,"visibility");sharpRT=Buffer(w,h,"sharp");outputRT=Buffer(w,h,"output");if(Glow){horizontalRT=Buffer(w,h,"blur horizontal");glowRT=Buffer(w,h,"blur vertical");}}
        public Texture Render(Rect rect,float age,float yaw,float pitch,int layer=0,int stage=0) {
            var cameraReference=Engine.Settings.control.control.reference;var debugCamera=utility.camera;
            Vector3 debugFocus=ImpactPoint+(stage==0?Vector3.zero:Vector3.up*cameraReference.context.stageFocusHeight);
            debugCamera.fieldOfView=stage==0?cameraReference.oldEM.control.source.fieldOfView:cameraReference.context.stageFieldOfView;
            debugCamera.transform.position=debugFocus+Quaternion.Euler(pitch,yaw,0)*Vector3.back*(stage==0?cameraReference.oldEM.control.source.cameraDistance:cameraReference.context.stageDistance);debugCamera.transform.LookAt(debugFocus);
            // Exact old path. Layers: composite / black / sharp / glow / visible mask.
            if(Candidate==0&&DebugScene==0&&Background==0&&ImpactPoint==Vector3.zero&&ImpactRotation==Quaternion.identity&&layer!=3)return Engine.Render(rect,age,yaw,pitch,layer==4?3:layer,stage);
            var previous=RenderTexture.active;try {
                Sample(age);Buffers(Mathf.Clamp((int)rect.width,32,2048),Mathf.Clamp((int)rect.height,32,2048));rect=new Rect(0,0,outputRT.width,outputRT.height);
                var old=Engine.Settings.control.control.reference;var cam=utility.camera;Vector3 focus=ImpactPoint+(stage==0?Vector3.zero:Vector3.up*old.context.stageFocusHeight);
                cam.fieldOfView=stage==0?old.oldEM.control.source.fieldOfView:old.context.stageFieldOfView;cam.transform.position=focus+Quaternion.Euler(pitch,yaw,0)*Vector3.back*(stage==0?old.oldEM.control.source.cameraDistance:old.context.stageDistance);cam.transform.LookAt(focus);
                cam.backgroundColor=Background==1?Settings.darkBackground:Background==2?Settings.brightBackground:stage==0?old.oldEM.control.source.background:new Color(.24f,.30f,.37f);context.StageRoot.SetActive(stage!=0);
                black.SetColor("_Color",Engine.Settings.blackColor);Materials(black);blocker.sharedMaterial=cover;Graphics.Blit(Raw(rect),sceneRT);
                try{cam.backgroundColor=new Color(0,0,0,0);Materials(mask);for(int i=0;i<stageRenderers.Length;i++)stageRenderers[i].sharedMaterials=stageMasks[i];blocker.sharedMaterial=occluder;Graphics.Blit(Raw(rect),maskRT);}
                finally{Materials(black);for(int i=0;i<stageRenderers.Length;i++)stageRenderers[i].sharedMaterials=stageMaterials[i];blocker.sharedMaterial=cover;}
                if(layer==1)return sceneRT;
                contour.SetTexture("_Scene",sceneRT);contour.SetColor("_Red",Engine.Settings.redColor);contour.SetFloat("_Width",Engine.Tuning.rimWidth*outputRT.height/480f);contour.SetFloat("_Brightness",Engine.Tuning.rimBrightness);contour.SetFloat("_WidthIrregular",Engine.Tuning.widthIrregularity);contour.SetFloat("_BrightnessIrregular",Engine.Tuning.brightnessIrregularity);contour.SetFloat("_Tolerance",Engine.Tuning.unionTolerance);contour.SetFloat("_Age",age);contour.SetFloat("_Layer",layer==4?3:layer==2?2:0);Graphics.Blit(maskRT,sharpRT,contour);
                if(layer==2||layer==4)return sharpRT;
                glow.SetTexture("_Visibility",maskRT);glow.SetColor("_Red",Engine.Settings.redColor);glow.SetFloat("_Radius",Settings.glowRadius*outputRT.height/480f);glow.SetFloat("_Falloff",Settings.glowFalloff);glow.SetFloat("_Local",Settings.localGlow);glow.SetFloat("_Strength",Settings.glowStrength*(1+Settings.glowPulse*Mathf.Exp(-age/Settings.glowPulseDuration)));glow.SetFloat("_Age",age);glow.SetFloat("_OnlyGlow",layer==3?1:0);
                if(Glow&&GlowEnabled){Graphics.Blit(maskRT,horizontalRT,glow,0);Graphics.Blit(horizontalRT,glowRT,glow,1);glow.SetTexture("_Glow",glowRT);glow.SetFloat("_Enabled",1);}else{glow.SetTexture("_Glow",Texture2D.blackTexture);glow.SetFloat("_Enabled",0);}
                Graphics.Blit(sharpRT,outputRT,glow,2);return outputRT;
            } finally{RenderTexture.active=previous;}
        }
        public Texture2D Capture(float age,float yaw=0,float pitch=18.435f,int layer=0,int stage=0,int size=480) {
            var src=Render(new Rect(0,0,size,size),age,yaw,pitch,layer,stage);var rt=RenderTexture.GetTemporary(size,size,0,RenderTextureFormat.ARGB32);var prior=RenderTexture.active;
            try{Graphics.Blit(src,rt);RenderTexture.active=rt;var t=new Texture2D(size,size,TextureFormat.RGBA32,false);t.ReadPixels(new Rect(0,0,size,size),0,0);t.Apply();return t;}finally{RenderTexture.active=prior;RenderTexture.ReleaseTemporary(rt);}
        }
        void Release(){foreach(var t in new[]{sceneRT,maskRT,sharpRT,horizontalRT,glowRT,outputRT})if(t!=null){if(RenderTexture.active==t)RenderTexture.active=null;t.Release();Object.DestroyImmediate(t);}sceneRT=maskRT=sharpRT=horizontalRT=glowRT=outputRT=null;}
        public void Dispose(){if(disposed)return;disposed=true;Release();if(root!=null)Object.DestroyImmediate(root);foreach(var m in new[]{black,mask,occluder,cover,contour,glow})if(m!=null)Object.DestroyImmediate(m);context?.Dispose();utility?.Cleanup();Engine?.Dispose();if(Settings!=null)Object.DestroyImmediate(Settings);}
    }
}
