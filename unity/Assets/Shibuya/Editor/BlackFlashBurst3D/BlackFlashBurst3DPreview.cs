using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    public sealed class BlackFlashBurst3DPreview : IDisposable
    {
        public const string Folder="Assets/Shibuya/Editor/BlackFlashBurst3D/";
        public const string ProfilePath=Folder+"BlackFlashBurst3D QA.asset";
        public static readonly string[] Modes={"새 3D 파열 애니메이션","기존 2D L2","이전 정적 3D","기존 REV1"};
        public readonly GameObject Root;
        public readonly SkinnedMeshRenderer[] Parts;
        public readonly Transform[] Pivots;
        public float Age {get;private set;}
        public float BirthValue {get;private set;}
        public float TearValue {get;private set;}
        public float BreakupValue {get;private set;}
        readonly BlackFlashBurst3DProfile profile;
        readonly PreviewRenderUtility utility;
        readonly Material material;
        readonly MaterialPropertyBlock block=new MaterialPropertyBlock();
        readonly Vector3[] positions;
        readonly Quaternion[] rotations;
        readonly int[] peaks,tears;
        readonly Mesh[] displayMeshes;
        readonly MeshRenderer[] displayRenderers;
        BlackFlashPeakMass3DPreview comparison;
        BlackFlashPeakMass3DProfile comparisonProfile;
        bool disposed;

        public BlackFlashBurst3DPreview(BlackFlashBurst3DProfile settings)
        {
            profile=settings;
            if(profile==null||profile.model==null||profile.shader==null)throw new InvalidOperationException("파열 모델·셰이더 참조가 없습니다.");
            utility=new PreviewRenderUtility();
            try {
                material=new Material(profile.shader){name="Burst3D owned material",hideFlags=HideFlags.HideAndDontSave};
                Root=Object.Instantiate(profile.model);Root.name="Burst3D owned root";Root.hideFlags=HideFlags.HideAndDontSave;
                Root.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);Root.transform.localScale=Vector3.one;
                Parts=Root.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderBy(r=>r.name,StringComparer.Ordinal).ToArray();
                if(Parts.Length!=profile.pieces.Length)throw new InvalidOperationException("FBX 조각 수와 QA 설정 수가 다릅니다.");
                peaks=new int[Parts.Length];tears=new int[Parts.Length];Pivots=new Transform[Parts.Length];positions=new Vector3[Parts.Length];rotations=new Quaternion[Parts.Length];
                displayMeshes=new Mesh[Parts.Length];displayRenderers=new MeshRenderer[Parts.Length];
                for(int i=0;i<Parts.Length;i++) {
                    var r=Parts[i];var mesh=r.sharedMesh;
                    peaks[i]=ShapeIndex(mesh,"Peak");tears[i]=ShapeIndex(mesh,"Tear");
                    if(peaks[i]<0||tears[i]<0)throw new InvalidOperationException("Blender 변형 키가 누락됐습니다: "+r.name);
                    var bound=AllPoseBounds(mesh,peaks[i],tears[i]);
                    var pivot=new GameObject("Burst3D piece pivot "+i){hideFlags=HideFlags.HideAndDontSave};pivot.transform.SetParent(Root.transform,false);
                    pivot.transform.position=r.transform.TransformPoint(bound.center);r.transform.SetParent(pivot.transform,true);
                    Pivots[i]=pivot.transform;positions[i]=pivot.transform.localPosition;rotations[i]=pivot.transform.localRotation;
                    r.sharedMaterial=material;r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
                    r.localBounds=bound;r.updateWhenOffscreen=true;
                    // Edit Mode can render many samples inside one editor frame;
                    // GPU skinning may otherwise reuse an earlier deformation.
                    // Bake the actual imported morph into ONE reusable output
                    // mesh per part. No per-sample Mesh allocation or pose swap.
                    r.enabled=false;
                    var output=new GameObject("Burst3D sampled surface "+i){hideFlags=HideFlags.HideAndDontSave};output.transform.SetParent(r.transform,false);
                    displayMeshes[i]=new Mesh{name="Burst3D owned sampled mesh",hideFlags=HideFlags.HideAndDontSave};displayMeshes[i].MarkDynamic();
                    output.AddComponent<MeshFilter>().sharedMesh=displayMeshes[i];
                    displayRenderers[i]=output.AddComponent<MeshRenderer>();displayRenderers[i].sharedMaterial=material;
                    displayRenderers[i].shadowCastingMode=ShadowCastingMode.Off;displayRenderers[i].receiveShadows=false;
                }
                foreach(var t in Root.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;
                utility.AddSingleGO(Root);
                utility.camera.cullingMask=1<<31;utility.camera.nearClipPlane=.05f;utility.camera.farClipPlane=100;
                utility.camera.clearFlags=CameraClearFlags.SolidColor;utility.camera.allowHDR=true;
                Sample(0,false);
            }catch{Dispose();throw;}
        }

        public static int ShapeIndex(Mesh mesh,string suffix)
        {
            for(int i=0;i<mesh.blendShapeCount;i++){string n=mesh.GetBlendShapeName(i);if(n==suffix||n.EndsWith("."+suffix,StringComparison.Ordinal))return i;}
            return -1;
        }
        public static Bounds AllPoseBounds(Mesh mesh,int peak,int tear)
        {
            var v=mesh.vertices;var delta=new Vector3[v.Length];var normal=new Vector3[v.Length];var tangent=new Vector3[v.Length];
            var b=new Bounds(v[0],Vector3.zero);foreach(var p in v)b.Encapsulate(p);
            foreach(int shape in new[]{peak,tear}) {
                mesh.GetBlendShapeFrameVertices(shape,mesh.GetBlendShapeFrameCount(shape)-1,delta,normal,tangent);
                for(int i=0;i<v.Length;i++)b.Encapsulate(v[i]+delta[i]);
            }
            b.Expand(.2f);return b;
        }
        static float Curve(AnimationCurve c,float t,float start,float end)=>Mathf.Clamp01(c.Evaluate(Mathf.Clamp01((t-start)/Mathf.Max(.0001f,end-start))));
        public void Sample(float age,bool edgeTest,bool erosion=true)
        {
            Age=age;bool alive=float.IsFinite(age)&&age>=profile.startTime&&age<profile.endTime;
            Root.SetActive(alive);
            BirthValue=alive?Curve(profile.birth,age,profile.startTime,profile.peakTime):0;
            TearValue=alive?Curve(profile.tear,age,profile.tearStart,profile.breakupStart):0;
            BreakupValue=alive?Curve(profile.breakup,age,profile.breakupStart,profile.endTime):0;
            for(int i=0;i<Parts.Length;i++) {
                var p=profile.pieces[i];float birth=alive?Curve(profile.birth,age,profile.startTime+p.birthDelay,profile.peakTime+p.birthDelay):0;
                Parts[i].SetBlendShapeWeight(peaks[i],100*birth*(1-TearValue));Parts[i].SetBlendShapeWeight(tears[i],100*birth*TearValue);
                Pivots[i].localPosition=positions[i]+p.separation*BreakupValue;Pivots[i].localRotation=rotations[i]*Quaternion.Euler(p.rotation*BreakupValue);
                block.Clear();block.SetColor("_Color",profile.blackColor);block.SetColor("_TestRed",profile.testRed);
                block.SetFloat("_Erode",erosion?BreakupValue:0);block.SetFloat("_Fracture",erosion?TearValue:0);
                block.SetFloat("_Frequency",profile.erosionFrequency);block.SetFloat("_CrackWidth",profile.crackWidth);
                block.SetFloat("_Seed",i*.731f);block.SetFloat("_EdgeTest",edgeTest?1:0);
                if(alive){Parts[i].BakeMesh(displayMeshes[i]);displayMeshes[i].RecalculateBounds();}
                displayRenderers[i].SetPropertyBlock(block);
            }
        }
        public Texture Render(Rect rect,int mode,float age,float yaw,float pitch,bool edgeTest,bool erosion=true)
        {
            if(disposed)throw new ObjectDisposedException(nameof(BlackFlashBurst3DPreview));
            if(mode!=0) {
                if(comparison==null) {
                    var source=AssetDatabase.LoadAssetAtPath<BlackFlashPeakMass3DProfile>(BlackFlashPeakMass3DPreview.ProfilePath);
                    comparisonProfile=Object.Instantiate(source);comparisonProfile.hideFlags=HideFlags.HideAndDontSave;
                    comparisonProfile.cameraDistance=profile.cameraDistance;comparisonProfile.fieldOfView=profile.fieldOfView;comparisonProfile.background=profile.background;
                    comparison=new BlackFlashPeakMass3DPreview(comparisonProfile);
                }
                comparisonProfile.artAge=age;comparisonProfile.legacyAge=age;
                return comparison.Render(rect,mode==1?1:mode==2?0:2,yaw,pitch,false);
            }
            Sample(age,edgeTest,erosion);
            utility.camera.backgroundColor=profile.background;utility.camera.fieldOfView=profile.fieldOfView;
            utility.camera.transform.position=Quaternion.Euler(pitch,yaw,0)*(Vector3.back*profile.cameraDistance);utility.camera.transform.LookAt(Vector3.zero);
            utility.BeginPreview(rect,GUIStyle.none);
            try{utility.Render(true);}catch{utility.EndPreview();throw;}
            return utility.EndPreview();
        }
        public Texture2D Capture(int mode,float age,float yaw,float pitch,bool edge=false,int size=480,bool erosion=true)
        {
            var image=Render(new Rect(0,0,size,size),mode,age,yaw,pitch,edge,erosion);
            var rt=RenderTexture.GetTemporary(size,size,0,RenderTextureFormat.ARGB32);var previous=RenderTexture.active;
            try{
                Graphics.Blit(image,rt);RenderTexture.active=rt;
                var t=new Texture2D(size,size,TextureFormat.RGBA32,false);t.ReadPixels(new Rect(0,0,size,size),0,0);t.Apply();return t;
            }finally{RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);}
        }
        public void Dispose()
        {
            if(disposed)return;disposed=true;
            comparison?.Dispose();if(comparisonProfile!=null)Object.DestroyImmediate(comparisonProfile);
            if(Root!=null)Object.DestroyImmediate(Root);if(material!=null)Object.DestroyImmediate(material);utility?.Cleanup();
            if(displayMeshes!=null)foreach(var mesh in displayMeshes)if(mesh!=null)Object.DestroyImmediate(mesh);
        }
    }

    public sealed class BlackFlashBurst3DWindow:EditorWindow
    {
        BlackFlashBurst3DProfile profile;BlackFlashBurst3DPreview preview;
        int mode;float yaw,pitch=18.435f,age,speed=1;bool playing,loop=true,rotate,edge;double last;
        [MenuItem("JJK Game/시부야 PASS4H/흑섬 3D 파열 애니메이션 R&D")]
        static void Open()=>GetWindow<BlackFlashBurst3DWindow>("흑섬 3D 파열 R&D");
        void OnEnable(){profile=AssetDatabase.LoadAssetAtPath<BlackFlashBurst3DProfile>(BlackFlashBurst3DPreview.ProfilePath);last=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;}
        void OnDisable(){EditorApplication.update-=Tick;Stop();}
        void Stop(){preview?.Dispose();preview=null;}
        void Tick(){double now=EditorApplication.timeSinceStartup;float dt=(float)(now-last);last=now;if(profile==null)return;
            if(playing){age+=dt*speed;if(age>profile.endTime+profile.loopGap){if(loop)age=0;else{age=profile.endTime;playing=false;}}}
            if(rotate)yaw=Mathf.Repeat(yaw+dt*45,360);if(playing||rotate)Repaint();}
        void OnGUI(){
            EditorGUILayout.HelpBox("독립 Edit Mode QA · 전투 REV1 불변. 새 후보는 Blender 변형·조각 이동·침식으로 재생됩니다. 붉은 경계는 기술 확인용입니다.",MessageType.Info);
            EditorGUI.BeginChangeCheck();profile=(BlackFlashBurst3DProfile)EditorGUILayout.ObjectField("파열 검수 설정",profile,typeof(BlackFlashBurst3DProfile),false);if(EditorGUI.EndChangeCheck())Stop();
            if(profile==null){EditorGUILayout.HelpBox("검수 프로필을 연결해 주세요.",MessageType.Warning);return;}
            mode=EditorGUILayout.Popup("비교 대상",mode,BlackFlashBurst3DPreview.Modes);
            using(new EditorGUILayout.HorizontalScope()){
                if(GUILayout.Button("처음부터 재생")){age=0;playing=true;last=EditorApplication.timeSinceStartup;}
                if(GUILayout.Button("시각 고정 / 정지"))playing=false;
                if(GUILayout.Button("임시 자원 정리")){Stop();playing=false;rotate=false;return;}
            }
            loop=EditorGUILayout.Toggle("반복 재생",loop);speed=EditorGUILayout.Slider("재생 속도",speed,.1f,2);
            EditorGUI.BeginChangeCheck();age=EditorGUILayout.Slider("검수 시각 (초)",age,0,profile.endTime+profile.loopGap);if(EditorGUI.EndChangeCheck())playing=false;
            edge=EditorGUILayout.Toggle("기술용 붉은 경계 (새 후보)",edge);
            using(new EditorGUILayout.HorizontalScope()){
                string[] names={"정면","45도","측면","후면","상단"};float[] angles={0,45,90,180,0};
                for(int i=0;i<names.Length;i++)if(GUILayout.Button(names[i])){yaw=angles[i];pitch=i==4?89.9f:18.435f;rotate=false;}
            }
            yaw=EditorGUILayout.Slider("수평 회전",yaw,0,360);pitch=EditorGUILayout.Slider("내려다보기 각도",pitch,-60,89.9f);
            rotate=EditorGUILayout.Toggle("카메라 자동 회전",rotate);
            if(GUILayout.Button("Peak 고정 (공간성 검수)")){age=profile.peakTime;playing=false;}
            if(GUILayout.Button("설정 다시 읽기"))Stop();
            EditorGUILayout.LabelField("드래그로 자유 회전 / 새 3D는 L2 단독, 이전 정적 후보는 항상 정적");
            var rect=GUILayoutUtility.GetRect(180,180,GUILayout.ExpandHeight(true),GUILayout.ExpandWidth(true));
            if(Event.current.type==EventType.MouseDrag&&rect.Contains(Event.current.mousePosition)){yaw=Mathf.Repeat(yaw+Event.current.delta.x*.4f,360);pitch=Mathf.Clamp(pitch+Event.current.delta.y*.4f,-60,89.9f);rotate=false;Event.current.Use();Repaint();}
            if(Event.current.type!=EventType.Repaint)return;
            try{if(preview==null)preview=new BlackFlashBurst3DPreview(profile);GUI.DrawTexture(rect,preview.Render(rect,mode,age,yaw,pitch,edge),ScaleMode.ScaleToFit,false);}
            catch(Exception e){Stop();GUI.Label(rect,e.Message);}
        }
    }
}
