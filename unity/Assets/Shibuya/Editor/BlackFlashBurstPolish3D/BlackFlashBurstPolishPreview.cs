using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    // Edit-mode only. Never subscribes to combat events or changes the source asset.
    public sealed class BlackFlashBurstPolishPreview:IDisposable
    {
        public const string Folder="Assets/Shibuya/Editor/BlackFlashBurstPolish3D/";
        public const string ProfilePath=Folder+"BlackFlashBurstPolish QA.asset";
        public static readonly string[] Variants={"BASE · 원본","T · 시간만","F · 보조 획만","TF · 결합"};
        public static readonly string[] Layers={"전체 L2 합성","검은 본체만","보조 파열 획만"};
        public readonly BlackFlashBurst3DPreview Body;
        public readonly Vector3[] Anchors;
        public readonly int[] AnchorIndices;
        public readonly Transform[] Fragments;
        public readonly SkinnedMeshRenderer[] FragmentSources;
        public readonly Mesh[] FragmentOutputs;
        public readonly int Variant;
        readonly BlackFlashBurstPolishProfile settings;
        readonly BlackFlashBurst3DProfile source;
        readonly PreviewRenderUtility utility;
        readonly GameObject fragmentRoot;
        readonly Material material;
        readonly MeshRenderer[] renderers;
        readonly Mesh[] bodyOutputs;
        readonly MaterialPropertyBlock block=new MaterialPropertyBlock();
        bool disposed;
        public bool HasTempo=>Variant==1||Variant==3;
        public bool HasFragments=>Variant>=2;

        public BlackFlashBurstPolishPreview(BlackFlashBurstPolishProfile profile,int variant)
        {
            settings=profile;Variant=variant;
            if(profile==null||profile.source==null||profile.fragmentModel==null)throw new InvalidOperationException("QA 원본과 보조 획 모델을 연결해 주세요.");
            source=Object.Instantiate(profile.source);source.hideFlags=HideFlags.HideAndDontSave;
            utility=new PreviewRenderUtility();
            try{
                if(HasTempo){source.peakTime=profile.tempoPeak;source.tearStart=profile.tempoTear;source.breakupStart=profile.tempoBreakup;source.birth=profile.tempoBirth;source.breakup=profile.tempoDissolve;}
                Body=new BlackFlashBurst3DPreview(source);utility.AddSingleGO(Body.Root);
                bodyOutputs=Body.Parts.Select(p=>p.GetComponentInChildren<MeshFilter>(true).sharedMesh).ToArray();
                fragmentRoot=Object.Instantiate(profile.fragmentModel);fragmentRoot.name="Polish owned fragment root";fragmentRoot.hideFlags=HideFlags.HideAndDontSave;
                fragmentRoot.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);fragmentRoot.transform.localScale=Vector3.one;utility.AddSingleGO(fragmentRoot);
                FragmentSources=fragmentRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderBy(p=>p.name,StringComparer.Ordinal).ToArray();
                if(FragmentSources.Length!=profile.strokes.Length)throw new InvalidOperationException("FBX 획 개수와 설정 개수가 다릅니다.");
                Fragments=new Transform[FragmentSources.Length];FragmentOutputs=new Mesh[Fragments.Length];renderers=new MeshRenderer[Fragments.Length];
                Anchors=new Vector3[Fragments.Length];AnchorIndices=new int[Fragments.Length];
                material=new Material(source.shader){name="Polish owned fragment material",hideFlags=HideFlags.HideAndDontSave};
                for(int i=0;i<Fragments.Length;i++){
                    var r=FragmentSources[i];r.enabled=false;
                    var pivot=new GameObject("Polish fragment pivot "+i){hideFlags=HideFlags.HideAndDontSave};pivot.transform.SetParent(fragmentRoot.transform,false);
                    r.transform.SetParent(pivot.transform,false);r.transform.localPosition=Vector3.zero;r.transform.localRotation=Quaternion.identity;r.transform.localScale=Vector3.one;
                    Fragments[i]=pivot.transform;
                    var output=new GameObject("Polish sampled fragment "+i){hideFlags=HideFlags.HideAndDontSave};output.transform.SetParent(r.transform,false);
                    FragmentOutputs[i]=new Mesh{name="Polish owned sampled mesh",hideFlags=HideFlags.HideAndDontSave};FragmentOutputs[i].MarkDynamic();
                    output.AddComponent<MeshFilter>().sharedMesh=FragmentOutputs[i];renderers[i]=output.AddComponent<MeshRenderer>();renderers[i].sharedMaterial=material;
                    renderers[i].shadowCastingMode=ShadowCastingMode.Off;renderers[i].receiveShadows=false;
                }
                foreach(var t in fragmentRoot.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;
                CacheAnchors();
                utility.camera.cullingMask=1<<31;utility.camera.nearClipPlane=.05f;utility.camera.farClipPlane=100;
                utility.camera.clearFlags=CameraClearFlags.SolidColor;utility.camera.allowHDR=true;
                Sample(0,0);
            }catch{Dispose();throw;}
        }
        static float Evaluate(AnimationCurve curve,float age,float start,float end)=>Mathf.Clamp01(curve.Evaluate(Mathf.Clamp01((age-start)/Mathf.Max(.0001f,end-start))));
        void ApplyBody(float age)
        {
            Body.Sample(age,false);
            if(!HasTempo||!Body.Root.activeSelf)return;
            for(int i=0;i<Body.Parts.Length;i++){
                float delay=i<settings.startDelays.Length?settings.startDelays[i]:0;
                float duration=(source.peakTime-source.startTime)*(i<settings.durationScales.Length?Mathf.Max(.01f,settings.durationScales[i]):1);
                float birth=Evaluate(source.birth,age,source.startTime+delay,source.startTime+delay+duration);
                var r=Body.Parts[i];r.SetBlendShapeWeight(BlackFlashBurst3DPreview.ShapeIndex(r.sharedMesh,"Peak"),100*birth*(1-Body.TearValue));
                r.SetBlendShapeWeight(BlackFlashBurst3DPreview.ShapeIndex(r.sharedMesh,"Tear"),100*birth*Body.TearValue);
                r.BakeMesh(bodyOutputs[i]);bodyOutputs[i].RecalculateBounds();
            }
        }
        void CacheAnchors()
        {
            for(int i=0;i<Fragments.Length;i++){
                var s=settings.strokes[i];int part=Mathf.Clamp(s.bodyPart,0,Body.Parts.Length-1);var r=Body.Parts[part];var mesh=r.sharedMesh;
                var points=mesh.vertices;var d=new Vector3[points.Length];mesh.GetBlendShapeFrameVertices(BlackFlashBurst3DPreview.ShapeIndex(mesh,"Peak"),0,d,null,null);
                int nearest=0;float best=float.PositiveInfinity;
                for(int j=0;j<points.Length;j++){float sq=(r.transform.TransformPoint(points[j]+d[j])-s.peakTarget).sqrMagnitude;if(sq<best){best=sq;nearest=j;}}
                AnchorIndices[i]=nearest;ApplyBody(s.start);Anchors[i]=r.transform.TransformPoint(bodyOutputs[part].vertices[nearest]);
                ApplyBody(0);
            }
        }
        public void Sample(float age,int layer)
        {
            if(disposed)throw new ObjectDisposedException(nameof(BlackFlashBurstPolishPreview));
            ApplyBody(age);if(layer==2)Body.Root.SetActive(false);
            for(int i=0;i<Fragments.Length;i++){
                var s=settings.strokes[i];float u=(age-s.start)/Mathf.Max(.0001f,s.life);
                bool alive=HasFragments&&layer!=1&&i<settings.fragmentCount&&float.IsFinite(age)&&u>=0&&u<1;
                Fragments[i].gameObject.SetActive(alive);
                Fragments[i].position=Anchors[i];Fragments[i].rotation=Quaternion.identity;Fragments[i].localScale=Vector3.one;
                int whip=BlackFlashBurst3DPreview.ShapeIndex(FragmentSources[i].sharedMesh,"Whip");
                if(whip<0)throw new InvalidOperationException("보조 획 Whip 변형이 없습니다.");
                FragmentSources[i].SetBlendShapeWeight(whip,0);if(!alive)continue;
                float travel=Mathf.Clamp01(settings.travel.Evaluate(u));Vector3 direction=s.direction.sqrMagnitude>.0001f?s.direction.normalized:Vector3.forward;
                Fragments[i].position=Anchors[i]+direction*s.distance*travel;
                Fragments[i].rotation=Quaternion.LookRotation(direction)*Quaternion.Euler(s.rotation*travel);
                float scale=Mathf.Max(.001f,s.size*settings.fragmentSize);
                Fragments[i].localScale=new Vector3(scale*settings.fragmentWidth,scale*settings.fragmentWidth,scale*Mathf.Max(.01f,settings.stretch.Evaluate(u)));
                FragmentSources[i].SetBlendShapeWeight(whip,100*Mathf.Sin(u*Mathf.PI));
                FragmentSources[i].BakeMesh(FragmentOutputs[i]);FragmentOutputs[i].RecalculateBounds();
                block.Clear();block.SetColor("_Color",source.blackColor);block.SetFloat("_Erode",Mathf.Clamp01((u-settings.erosionStart)/Mathf.Max(.0001f,1-settings.erosionStart)));
                block.SetFloat("_Fracture",0);block.SetFloat("_Frequency",source.erosionFrequency);block.SetFloat("_CrackWidth",0);block.SetFloat("_Seed",i*.731f+.31f);block.SetFloat("_EdgeTest",0);
                renderers[i].SetPropertyBlock(block);
            }
        }
        public Texture Render(Rect rect,float age,float yaw,float pitch,int layer=0)
        {
            Sample(age,layer);utility.camera.backgroundColor=source.background;utility.camera.fieldOfView=source.fieldOfView;
            utility.camera.transform.position=Quaternion.Euler(pitch,yaw,0)*(Vector3.back*source.cameraDistance);utility.camera.transform.LookAt(Vector3.zero);
            utility.BeginPreview(rect,GUIStyle.none);try{utility.Render(true);}catch{utility.EndPreview();throw;}return utility.EndPreview();
        }
        public Texture2D Capture(float age,float yaw=0,float pitch=18.435f,int layer=0,int size=480)
        {
            var image=Render(new Rect(0,0,size,size),age,yaw,pitch,layer);var rt=RenderTexture.GetTemporary(size,size,0,RenderTextureFormat.ARGB32);var previous=RenderTexture.active;
            try{Graphics.Blit(image,rt);RenderTexture.active=rt;var t=new Texture2D(size,size,TextureFormat.RGBA32,false);t.ReadPixels(new Rect(0,0,size,size),0,0);t.Apply();return t;}
            finally{RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);}
        }
        public void Dispose()
        {
            if(disposed)return;disposed=true;
            Body?.Dispose();if(fragmentRoot!=null)Object.DestroyImmediate(fragmentRoot);
            if(FragmentOutputs!=null)foreach(var m in FragmentOutputs)if(m!=null)Object.DestroyImmediate(m);
            if(material!=null)Object.DestroyImmediate(material);if(source!=null)Object.DestroyImmediate(source);utility?.Cleanup();
        }
    }
    public sealed class BlackFlashBurstPolishWindow:EditorWindow
    {
        BlackFlashBurstPolishProfile profile;BlackFlashBurstPolishPreview preview;
        int variant,layer;float age,yaw,pitch=18.435f,speed=1;bool playing,loop=true,orbit;double last;
        [MenuItem("JJK Game/시부야 PASS4H/흑섬 3D Burst Polish 2차")]
        static void Open()=>GetWindow<BlackFlashBurstPolishWindow>("흑섬 파열 Polish");
        void OnEnable(){profile=AssetDatabase.LoadAssetAtPath<BlackFlashBurstPolishProfile>(BlackFlashBurstPolishPreview.ProfilePath);last=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;}
        void OnDisable(){EditorApplication.update-=Tick;Cleanup();}
        void Cleanup(){preview?.Dispose();preview=null;}
        void Tick(){double now=EditorApplication.timeSinceStartup;float dt=(float)(now-last);last=now;if(profile==null||profile.source==null)return;
            if(playing){age+=dt*speed;if(age>profile.source.endTime+profile.source.loopGap){if(loop)age=0;else playing=false;}}
            if(orbit)yaw=Mathf.Repeat(yaw+dt*90,360);if(playing||orbit)Repaint();}
        void OnGUI(){
            EditorGUILayout.HelpBox("독립 Edit Mode QA · L2 단독. 실제 전투 REV1과 기존 원본은 유지됩니다. 미술적 승인 대기입니다.",MessageType.Info);
            EditorGUI.BeginChangeCheck();profile=(BlackFlashBurstPolishProfile)EditorGUILayout.ObjectField("파열 실험 설정",profile,typeof(BlackFlashBurstPolishProfile),false);
            variant=EditorGUILayout.Popup("비교 후보",variant,BlackFlashBurstPolishPreview.Variants);if(EditorGUI.EndChangeCheck())Cleanup();
            if(profile==null||profile.source==null)return;
            layer=EditorGUILayout.Popup("표시 레이어",layer,BlackFlashBurstPolishPreview.Layers);
            using(new EditorGUILayout.HorizontalScope()){
                if(GUILayout.Button("처음부터 재생")){age=0;playing=true;last=EditorApplication.timeSinceStartup;}
                if(GUILayout.Button("정지 / 시각 고정"))playing=false;
                if(GUILayout.Button("임시 자원 정리")){playing=orbit=false;Cleanup();return;}
            }
            loop=EditorGUILayout.Toggle("반복 재생",loop);speed=EditorGUILayout.Slider("재생 속도",speed,.1f,2);
            if(GUILayout.Button("0.5배속"))speed=.5f;if(GUILayout.Button("원속도"))speed=1;
            EditorGUI.BeginChangeCheck();age=EditorGUILayout.Slider("고정 시각 (초)",age,0,profile.source.endTime+profile.source.loopGap);if(EditorGUI.EndChangeCheck())playing=false;
            using(new EditorGUILayout.HorizontalScope()){
                string[] labels={"정면","45도","측면","후면","상단"};float[] angles={0,45,90,180,0};
                for(int i=0;i<labels.Length;i++)if(GUILayout.Button(labels[i])){yaw=angles[i];pitch=i==4?89.9f:18.435f;orbit=false;}
            }
            yaw=EditorGUILayout.Slider("수평 회전",yaw,0,360);pitch=EditorGUILayout.Slider("높이 각도",pitch,-60,89.9f);orbit=EditorGUILayout.Toggle("회전 검수",orbit);
            if(GUILayout.Button("후보별 기준 Peak 고정")){age=variant==1||variant==3?profile.tempoPeak:profile.source.peakTime;playing=false;}
            if(GUILayout.Button("Inspector 설정 선택"))Selection.activeObject=profile;
            if(GUILayout.Button("변경한 설정 다시 읽기"))Cleanup();
            var rect=GUILayoutUtility.GetRect(180,180,GUILayout.ExpandWidth(true),GUILayout.ExpandHeight(true));
            if(Event.current.type==EventType.MouseDrag&&rect.Contains(Event.current.mousePosition)){yaw=Mathf.Repeat(yaw+Event.current.delta.x*.4f,360);pitch=Mathf.Clamp(pitch+Event.current.delta.y*.4f,-60,89.9f);orbit=false;Event.current.Use();Repaint();}
            if(Event.current.type!=EventType.Repaint)return;
            try{if(preview==null)preview=new BlackFlashBurstPolishPreview(profile,variant);GUI.DrawTexture(rect,preview.Render(rect,age,yaw,pitch,layer),ScaleMode.ScaleToFit,false);}
            catch(Exception e){Cleanup();GUI.Label(rect,e.ToString());}
        }
    }
}
