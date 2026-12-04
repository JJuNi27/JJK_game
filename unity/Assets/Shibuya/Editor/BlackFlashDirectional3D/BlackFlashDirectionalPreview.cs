using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    public sealed class BlackFlashDirectionalPreview:IDisposable
    {
        public const string Folder="Assets/Shibuya/Editor/BlackFlashDirectional3D/",ProfilePath=Folder+"BlackFlashDirectional QA.asset";
        public static readonly string[] Candidates={"CONTROL · 기존 TF","E · 소거만","M · 다층 파열만","EM · 결합"};
        public static readonly string[] Layers={"전체 L2 합성","주요 파열만","보조 파열만","파열 획만"};
        public readonly BlackFlashBurstPolishPreview Primary;
        public readonly SkinnedMeshRenderer[] Secondary;
        public readonly Mesh[] SecondaryOutputs;
        public readonly Transform[] SecondaryPivots;
        public readonly int Candidate;
        public bool Directional=>Candidate==1||Candidate==3;
        public bool Multi=>Candidate>=2;
        readonly BlackFlashDirectionalProfile p;
        readonly BlackFlashBurstPolishProfile polish;
        readonly BlackFlashBurst3DProfile source;
        readonly PreviewRenderUtility utility;
        readonly GameObject secondaryRoot,sparkRoot;
        readonly Material material;
        readonly MeshRenderer[] primaryRenderers,sparkRenderers,secondaryRenderers;
        readonly Color[][] sparkWidth;
        readonly Vector3[] initialPositions;
        readonly Quaternion[] initialRotations;
        readonly MaterialPropertyBlock block=new MaterialPropertyBlock();
        bool disposed;
        public BlackFlashDirectionalPreview(BlackFlashDirectionalProfile settings,int candidate)
        {
            p=settings;Candidate=candidate;
            if(p==null||p.control==null||p.maskedPrimary==null||p.secondaryModel==null||p.directionalShader==null)throw new InvalidOperationException("실험 프로필의 모델·셰이더 참조가 없습니다.");
            utility=new PreviewRenderUtility();source=Object.Instantiate(p.control.source);source.hideFlags=HideFlags.HideAndDontSave;
            polish=Object.Instantiate(p.control);polish.hideFlags=HideFlags.HideAndDontSave;polish.source=source;
            if(Directional){source.model=p.maskedPrimary;source.shader=p.directionalShader;foreach(var s in polish.strokes){s.life*=Mathf.Max(.1f,p.sparkLife);s.distance*=Mathf.Max(.1f,p.sparkTravel);}}
            try{
                Primary=new BlackFlashBurstPolishPreview(polish,3);utility.AddSingleGO(Primary.Body.Root);
                sparkRoot=Primary.Fragments[0].parent.gameObject;utility.AddSingleGO(sparkRoot);
                primaryRenderers=Primary.Body.Parts.Select(r=>r.GetComponentInChildren<MeshRenderer>(true)).ToArray();
                sparkRenderers=Primary.Fragments.Select(t=>t.GetComponentInChildren<MeshRenderer>(true)).ToArray();
                initialPositions=Primary.Body.Pivots.Select(t=>t.localPosition).ToArray();initialRotations=Primary.Body.Pivots.Select(t=>t.localRotation).ToArray();
                sparkWidth=Primary.FragmentSources.Select(s=>s.sharedMesh.uv.Select(uv=>new Color(0,Mathf.Abs(Mathf.Cos(uv.y*Mathf.PI*2)),0,1)).ToArray()).ToArray();
                secondaryRoot=Object.Instantiate(p.secondaryModel);secondaryRoot.name="Directional owned secondary root";secondaryRoot.hideFlags=HideFlags.HideAndDontSave;
                secondaryRoot.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);secondaryRoot.transform.localScale=Vector3.one;utility.AddSingleGO(secondaryRoot);
                Secondary=secondaryRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderBy(s=>s.name,StringComparer.Ordinal).ToArray();
                if(Secondary.Length!=p.secondary.Length)throw new InvalidOperationException("보조 파열 모델 수와 설정 수가 다릅니다.");
                material=new Material(Directional?p.directionalShader:p.control.source.shader){name="Directional owned secondary material",hideFlags=HideFlags.HideAndDontSave};
                SecondaryOutputs=new Mesh[Secondary.Length];SecondaryPivots=new Transform[Secondary.Length];secondaryRenderers=new MeshRenderer[Secondary.Length];
                for(int i=0;i<Secondary.Length;i++){
                    var s=Secondary[i];s.enabled=false;var pivot=new GameObject("Directional secondary pivot "+i){hideFlags=HideFlags.HideAndDontSave};pivot.transform.SetParent(secondaryRoot.transform,false);s.transform.SetParent(pivot.transform,true);SecondaryPivots[i]=pivot.transform;
                    var output=new GameObject("Directional sampled secondary "+i){hideFlags=HideFlags.HideAndDontSave};output.transform.SetParent(s.transform,false);
                    SecondaryOutputs[i]=new Mesh{name="Directional owned sampled mesh",hideFlags=HideFlags.HideAndDontSave};SecondaryOutputs[i].MarkDynamic();output.AddComponent<MeshFilter>().sharedMesh=SecondaryOutputs[i];
                    secondaryRenderers[i]=output.AddComponent<MeshRenderer>();secondaryRenderers[i].sharedMaterial=material;secondaryRenderers[i].shadowCastingMode=ShadowCastingMode.Off;secondaryRenderers[i].receiveShadows=false;
                }
                foreach(var t in secondaryRoot.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;
                utility.camera.cullingMask=1<<31;utility.camera.nearClipPlane=.05f;utility.camera.farClipPlane=100;utility.camera.clearFlags=CameraClearFlags.SolidColor;utility.camera.allowHDR=true;
                Sample(0);
            }catch{Dispose();throw;}
        }
        static float Progress(float age,float start,float end)=>Mathf.Clamp01((age-start)/Mathf.Max(.0001f,end-start));
        public void Sample(float age,int layer=0,bool mask=false,int diagnostic=0)
        {
            if(disposed)throw new ObjectDisposedException(nameof(BlackFlashDirectionalPreview));
            Primary.Sample(age,layer==1?1:layer==3?2:0);
            if(layer==2){Primary.Body.Root.SetActive(false);sparkRoot.SetActive(false);}else sparkRoot.SetActive(layer!=1);
            if(Candidate!=0&&age>=p.end){Primary.Body.Root.SetActive(false);sparkRoot.SetActive(false);}
            if(Directional){
                float outer=p.outerCurve.Evaluate(Progress(age,p.outerStart,p.outerStart+p.outerDuration));
                float coreStart=p.outerStart+p.coreDelay;float core=p.coreCurve.Evaluate(Progress(age,coreStart,coreStart+p.coreDuration));
                for(int i=0;i<primaryRenderers.Length;i++){
                    bool stroke=p.longStrokeParts!=null&&Array.IndexOf(p.longStrokeParts,i)>=0;
                    float line=Progress(age,p.longStrokeStart,p.longStrokeStart+p.longStrokeDuration);
                    primaryRenderers[i].GetPropertyBlock(block);SetDirectional(outer,core,line,stroke?2:0,mask,i*.731f);primaryRenderers[i].SetPropertyBlock(block);
                }
                for(int i=0;i<sparkRenderers.Length;i++){
                    // Before the first emission BakeMesh has not filled this
                    // reusable output yet. Unity logs (rather than throws) on
                    // assigning nonempty colors to that zero-vertex mesh.
                    if(Primary.FragmentOutputs[i].vertexCount==sparkWidth[i].Length)Primary.FragmentOutputs[i].colors=sparkWidth[i];
                    sparkRenderers[i].GetPropertyBlock(block);
                    float u=Progress(age,polish.strokes[i].start,polish.strokes[i].start+polish.strokes[i].life);
                    SetDirectional(0,0,u,1,mask,i*.731f+.31f);sparkRenderers[i].SetPropertyBlock(block);
                }
            }
            secondaryRoot.SetActive(Multi&&(layer==0||layer==2)&&age<p.end);
            for(int i=0;i<Secondary.Length;i++){
                var timing=p.secondary[i];var r=Secondary[i];float birth=Mathf.Clamp01(p.secondaryBirth.Evaluate(Progress(age,timing.start,timing.peak)));
                float tear=Progress(age,timing.tear,timing.core),move=Progress(age,timing.peak,timing.end);
                SecondaryPivots[i].gameObject.SetActive(age>=timing.start&&age<timing.end);
                SecondaryPivots[i].localPosition=timing.offset+timing.travel*move;SecondaryPivots[i].localRotation=Quaternion.Euler(timing.rotation*move);SecondaryPivots[i].localScale=Vector3.one*Mathf.Max(.01f,timing.size);
                r.SetBlendShapeWeight(BlackFlashBurst3DPreview.ShapeIndex(r.sharedMesh,"Peak"),100*birth*(1-tear));r.SetBlendShapeWeight(BlackFlashBurst3DPreview.ShapeIndex(r.sharedMesh,"Tear"),100*birth*tear);
                r.BakeMesh(SecondaryOutputs[i]);SecondaryOutputs[i].RecalculateBounds();
                block.Clear();block.SetColor("_Color",p.control.source.blackColor);
                if(Directional)SetDirectional(Progress(age,timing.outer,timing.end),Progress(age,timing.core,timing.end),0,0,mask,i+7);
                else{block.SetFloat("_Erode",Progress(age,timing.outer,timing.end));block.SetFloat("_Fracture",tear);block.SetFloat("_Frequency",p.control.source.erosionFrequency);block.SetFloat("_CrackWidth",p.control.source.crackWidth);block.SetFloat("_Seed",i*.731f+2);}
                secondaryRenderers[i].SetPropertyBlock(block);
            }
            // Isolated ablations on CONTROL's primary, used only to diagnose its holes.
            if(diagnostic==1)foreach(var r in primaryRenderers){r.GetPropertyBlock(block);block.SetFloat("_Erode",0);block.SetFloat("_Fracture",0);r.SetPropertyBlock(block);}
            if(diagnostic==2)for(int i=0;i<Primary.Body.Parts.Length;i++){
                var r=Primary.Body.Parts[i];int a=BlackFlashBurst3DPreview.ShapeIndex(r.sharedMesh,"Peak"),b=BlackFlashBurst3DPreview.ShapeIndex(r.sharedMesh,"Tear");
                r.SetBlendShapeWeight(a,r.GetBlendShapeWeight(a)+r.GetBlendShapeWeight(b));r.SetBlendShapeWeight(b,0);var m=r.GetComponentInChildren<MeshFilter>(true).sharedMesh;r.BakeMesh(m);m.RecalculateBounds();
            }
            if(diagnostic==3)for(int i=0;i<Primary.Body.Pivots.Length;i++){Primary.Body.Pivots[i].localPosition=initialPositions[i];Primary.Body.Pivots[i].localRotation=initialRotations[i];}
        }
        void SetDirectional(float outer,float core,float progress,int mode,bool debug,float seed)
        {
            block.SetFloat("_Outer",Mathf.Clamp01(outer));block.SetFloat("_Core",Mathf.Clamp01(core));block.SetFloat("_Progress",progress);block.SetFloat("_Mode",mode);
            block.SetFloat("_NoiseStrength",p.noise);block.SetFloat("_Tip",p.tip);block.SetFloat("_Width",p.width);block.SetFloat("_Segments",p.segments);block.SetFloat("_DebugMask",debug?1:0);block.SetFloat("_Seed",seed);
        }
        public Texture Render(Rect rect,float age,float yaw,float pitch,int layer=0,bool mask=false,int diagnostic=0)
        {
            Sample(age,layer,mask,diagnostic);var c=p.control.source;utility.camera.backgroundColor=c.background;utility.camera.fieldOfView=c.fieldOfView;utility.camera.transform.position=Quaternion.Euler(pitch,yaw,0)*(Vector3.back*c.cameraDistance);utility.camera.transform.LookAt(Vector3.zero);
            utility.BeginPreview(rect,GUIStyle.none);try{utility.Render(true);}catch{utility.EndPreview();throw;}return utility.EndPreview();
        }
        public Texture2D Capture(float age,float yaw=0,float pitch=18.435f,int layer=0,bool mask=false,int diagnostic=0,int size=480)
        {
            var image=Render(new Rect(0,0,size,size),age,yaw,pitch,layer,mask,diagnostic);var rt=RenderTexture.GetTemporary(size,size,0,RenderTextureFormat.ARGB32);var previous=RenderTexture.active;
            try{Graphics.Blit(image,rt);RenderTexture.active=rt;var t=new Texture2D(size,size,TextureFormat.RGBA32,false);t.ReadPixels(new Rect(0,0,size,size),0,0);t.Apply();return t;}finally{RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);}
        }
        public void Dispose(){if(disposed)return;disposed=true;Primary?.Dispose();if(secondaryRoot!=null)Object.DestroyImmediate(secondaryRoot);if(SecondaryOutputs!=null)foreach(var m in SecondaryOutputs)if(m!=null)Object.DestroyImmediate(m);if(material!=null)Object.DestroyImmediate(material);if(polish!=null)Object.DestroyImmediate(polish);if(source!=null)Object.DestroyImmediate(source);utility?.Cleanup();}
    }
    public sealed class BlackFlashDirectionalWindow:EditorWindow
    {
        BlackFlashDirectionalProfile profile;BlackFlashDirectionalPreview preview;int candidate,layer;bool playing,loop=true,orbit,mask;float age,yaw,pitch=18.435f,speed=1;double last;
        [MenuItem("JJK Game/시부야 PASS4H/흑섬 Directional Multi-Burst R&D")]
        static void Open()=>GetWindow<BlackFlashDirectionalWindow>("흑섬 다층 파열 R&D");
        void OnEnable(){profile=AssetDatabase.LoadAssetAtPath<BlackFlashDirectionalProfile>(BlackFlashDirectionalPreview.ProfilePath);last=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;}
        void OnDisable(){EditorApplication.update-=Tick;Stop();}
        void Stop(){preview?.Dispose();preview=null;}
        void Tick(){double now=EditorApplication.timeSinceStartup;float dt=(float)(now-last);last=now;if(profile==null)return;if(playing){age+=dt*speed;if(age>Mathf.Max(profile.end,profile.control.source.endTime)+.28f){if(loop)age=0;else playing=false;}}if(orbit)yaw=Mathf.Repeat(yaw+dt*90,360);if(orbit||playing)Repaint();}
        void OnGUI(){
            EditorGUILayout.HelpBox("독립 Edit Mode QA. 실제 전투·TF 원본 불변. E/EM 마스크: 빨강=외곽 / 초록=늦게 남는 내부. 마스크는 소거 전 표면을 보여줍니다.",MessageType.Info);
            EditorGUI.BeginChangeCheck();profile=(BlackFlashDirectionalProfile)EditorGUILayout.ObjectField("실험 설정",profile,typeof(BlackFlashDirectionalProfile),false);candidate=EditorGUILayout.Popup("비교 후보",candidate,BlackFlashDirectionalPreview.Candidates);if(EditorGUI.EndChangeCheck())Stop();if(profile==null)return;
            layer=EditorGUILayout.Popup("표시 레이어",layer,BlackFlashDirectionalPreview.Layers);mask=EditorGUILayout.Toggle("소거 마스크 보기 (E/EM)",mask);
            using(new EditorGUILayout.HorizontalScope()){if(GUILayout.Button("처음부터 재생")){age=0;playing=true;last=EditorApplication.timeSinceStartup;}if(GUILayout.Button("정지 / 고정"))playing=false;if(GUILayout.Button("임시 자원 정리")){Stop();playing=orbit=false;return;}}
            loop=EditorGUILayout.Toggle("반복 재생",loop);speed=EditorGUILayout.Slider("재생 속도",speed,.1f,2);
            using(new EditorGUILayout.HorizontalScope()){if(GUILayout.Button("원속도"))speed=1;if(GUILayout.Button("0.5배속"))speed=.5f;}
            EditorGUI.BeginChangeCheck();age=EditorGUILayout.Slider("시각 (초)",age,0,.65f);if(EditorGUI.EndChangeCheck())playing=false;
            using(new EditorGUILayout.HorizontalScope()){string[] labels={"정면","45도","측면","후면","상단"};float[] angles={0,45,90,180,0};for(int i=0;i<5;i++)if(GUILayout.Button(labels[i])){yaw=angles[i];pitch=i==4?89.9f:18.435f;orbit=false;}}
            yaw=EditorGUILayout.Slider("수평 각도",yaw,0,360);pitch=EditorGUILayout.Slider("높이 각도",pitch,-60,89.9f);orbit=EditorGUILayout.Toggle("카메라 회전",orbit);
            if(GUILayout.Button("기준 Peak 고정 (38ms)")){age=.038f;playing=false;}if(GUILayout.Button("설정 선택"))Selection.activeObject=profile;if(GUILayout.Button("설정 다시 읽기"))Stop();
            var rect=GUILayoutUtility.GetRect(180,180,GUILayout.ExpandWidth(true),GUILayout.ExpandHeight(true));if(Event.current.type==EventType.MouseDrag&&rect.Contains(Event.current.mousePosition)){yaw=Mathf.Repeat(yaw+Event.current.delta.x*.4f,360);pitch=Mathf.Clamp(pitch+Event.current.delta.y*.4f,-60,89.9f);orbit=false;Event.current.Use();Repaint();}
            if(Event.current.type!=EventType.Repaint)return;try{if(preview==null)preview=new BlackFlashDirectionalPreview(profile,candidate);GUI.DrawTexture(rect,preview.Render(rect,age,yaw,pitch,layer,mask),ScaleMode.ScaleToFit,false);}catch(Exception e){Stop();GUI.Label(rect,e.ToString());}
        }
    }
}
