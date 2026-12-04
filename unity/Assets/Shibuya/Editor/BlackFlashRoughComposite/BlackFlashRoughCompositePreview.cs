using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    // All geometry, cameras and state belong to isolated Editor preview scenes.
    // No combat observer, gameplay input, Health, camera controller or scene save.
    public sealed class BlackFlashRoughCompositePreview:IDisposable
    {
        public const string Folder="Assets/Shibuya/Editor/BlackFlashRoughComposite/",ProfilePath=Folder+"BlackFlashRoughComposite QA.asset";
        public static readonly string[] Candidates={"A · L2만","B · L2 + L4","C · L2 + L6","D · L2 + L4 + L6"};
        public static readonly string[] Layers={"전체 합성","L2만","L4만","L6만"};
        public readonly BlackFlashDirectionalPreview L2;
        public readonly SpatialStroke[] Pressure,Discharges;
        public readonly GameObject StageRoot;
        public readonly BlackFlashRoughCompositeProfile Settings;
        readonly PreviewRenderUtility utility;
        readonly Material pressureMaterial,redMaterial,darkMaterial;
        readonly List<Material> stageMaterials=new List<Material>();
        readonly Mesh cube;
        readonly GameObject[] l2Roots;
        readonly int candidate;
        bool disposed;
        public int ExtraMeshCount=>Pressure.Length+Discharges.Length;
        public int ExtraRendererCount=>Pressure.Length+Discharges.Length*2;
        public BlackFlashRoughCompositePreview(BlackFlashRoughCompositeProfile settings,int mode)
        {
            if(settings==null||settings.em==null||settings.strokeShader==null||settings.stageShader==null)throw new InvalidOperationException("EM 및 QA 셰이더 참조를 확인해 주세요.");
            candidate=mode;Settings=Object.Instantiate(settings);Settings.hideFlags=HideFlags.HideAndDontSave;Settings.ValidateValues();utility=new PreviewRenderUtility();
            try{
                L2=new BlackFlashDirectionalPreview(Settings.em,3);
                l2Roots=new[]{L2.Primary.Body.Root,L2.Primary.Fragments[0].parent.gameObject,L2.Secondary[0].transform.root.gameObject};
                foreach(var root in l2Roots)utility.AddSingleGO(root);
                pressureMaterial=MaterialFor("Rough owned pressure material",Settings.strokeShader,true,0,1);
                redMaterial=MaterialFor("Rough owned discharge glow material",Settings.strokeShader,true,1,1.65f);
                redMaterial.SetFloat("_RimFloor",Settings.dischargeCoreGlow);
                darkMaterial=MaterialFor("Rough owned discharge core material",Settings.strokeShader,false,0,.78f);
                Pressure=Settings.pressure.Select((s,i)=>new SpatialStroke(s,false,i,Settings,pressureMaterial,null)).ToArray();
                Discharges=Settings.discharges.Select((s,i)=>new SpatialStroke(s,true,i,Settings,redMaterial,darkMaterial)).ToArray();
                foreach(var line in Pressure.Concat(Discharges))utility.AddSingleGO(line.Root);
                cube=CubeMesh();StageRoot=new GameObject("Rough owned context stage"){hideFlags=HideFlags.HideAndDontSave};utility.AddSingleGO(StageRoot);BuildStage();
                utility.camera.cullingMask=1<<31;utility.camera.nearClipPlane=.05f;utility.camera.farClipPlane=100;utility.camera.clearFlags=CameraClearFlags.SolidColor;utility.camera.allowHDR=true;Sample(0);
            }catch{Dispose();throw;}
        }
        static Material MaterialFor(string name,Shader shader,bool additive,float rim,float radius){var m=new Material(shader){name=name,hideFlags=HideFlags.HideAndDontSave};m.SetInt("_SrcBlend",(int)BlendMode.SrcAlpha);m.SetInt("_DstBlend",(int)(additive?BlendMode.One:BlendMode.OneMinusSrcAlpha));m.SetFloat("_Rim",rim);m.SetFloat("_RadiusScale",radius);m.renderQueue=additive?3000:2990;return m;}
        public void Sample(float age,int layer=0,int context=0)
        {
            if(disposed)throw new ObjectDisposedException(nameof(BlackFlashRoughCompositePreview));
            L2.Sample(age);if(layer==2||layer==3)foreach(var root in l2Roots)root.SetActive(false);
            bool pressure=candidate==1||candidate==3,after=candidate==2||candidate==3;
            for(int i=0;i<Pressure.Length;i++)Pressure[i].Sample(age,pressure&&i<Settings.pressureCount&&(layer==0||layer==2));
            for(int i=0;i<Discharges.Length;i++)Discharges[i].Sample(age,after&&i<Settings.dischargeCount&&(layer==0||layer==3));
            StageRoot.SetActive(context!=0);
        }
        public Texture Render(Rect rect,float age,float yaw,float pitch,int layer=0,int context=0)
        {
            Sample(age,layer,context);var old=Settings.em.control.source;Vector3 focus=context==0?Vector3.zero:Vector3.up*Settings.stageFocusHeight;
            utility.camera.backgroundColor=context==0?old.background:new Color(.24f,.30f,.37f,1);utility.camera.fieldOfView=context==0?old.fieldOfView:Settings.stageFieldOfView;
            float distance=context==0?old.cameraDistance:Settings.stageDistance;utility.camera.transform.position=focus+Quaternion.Euler(pitch,yaw,0)*(Vector3.back*distance);utility.camera.transform.LookAt(focus);
            utility.BeginPreview(rect,GUIStyle.none);try{utility.Render(true);}catch{utility.EndPreview();throw;}return utility.EndPreview();
        }
        public Texture2D Capture(float age,float yaw=0,float pitch=18.435f,int layer=0,int context=0,int size=480)
        {
            var source=Render(new Rect(0,0,size,size),age,yaw,pitch,layer,context);var rt=RenderTexture.GetTemporary(size,size,0,RenderTextureFormat.ARGB32);var previous=RenderTexture.active;
            try{Graphics.Blit(source,rt);RenderTexture.active=rt;var image=new Texture2D(size,size,TextureFormat.RGBA32,false);image.ReadPixels(new Rect(0,0,size,size),0,0);image.Apply();return image;}finally{RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);}
        }
        Material StageMaterial(Color color){var m=new Material(Settings.stageShader){name="Rough owned context material",hideFlags=HideFlags.HideAndDontSave};m.SetColor("_Color",color);stageMaterials.Add(m);return m;}
        void Box(string name,Vector3 position,Vector3 scale,Material material,Transform parent=null){var go=new GameObject(name){hideFlags=HideFlags.HideAndDontSave,layer=31};go.transform.SetParent(parent??StageRoot.transform,false);go.transform.localPosition=position;go.transform.localScale=scale;go.AddComponent<MeshFilter>().sharedMesh=cube;var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=material;r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;}
        void BuildStage(){
            var road=StageMaterial(new Color(.12f,.13f,.15f));var pavement=StageMaterial(new Color(.35f,.36f,.39f));var paint=StageMaterial(new Color(.72f,.72f,.68f));var building=StageMaterial(new Color(.21f,.24f,.28f));var glass=StageMaterial(new Color(.13f,.24f,.30f));
            Box("QA 도로",new Vector3(0,-1.08f,0),new Vector3(24,.12f,24),road);Box("QA 인도",new Vector3(0,-.98f,5),new Vector3(24,.16f,3),pavement);
            for(int i=-4;i<=4;i++)Box("QA 횡단보도",new Vector3(i*.8f,-1.012f,2.2f),new Vector3(.38f,.012f,2),paint);
            for(int i=-2;i<=2;i++){Box("QA 건물 외관",new Vector3(i*4.8f,2.7f,8.0f),new Vector3(4.1f,7.5f,3),building);Box("QA 창문",new Vector3(i*4.8f,2.0f,6.47f),new Vector3(3.3f,2.4f,.035f),glass);}
            var blue=StageMaterial(new Color(.12f,.35f,.72f));var orange=StageMaterial(new Color(.78f,.32f,.12f));var skin=StageMaterial(new Color(.70f,.60f,.48f));
            Actor("QA 공격자 (전투 로직 없음)",new Vector3(-.68f,-1.0f,-.18f),blue,skin,true);
            Actor("QA 피격자 (전투 로직 없음)",new Vector3(.45f,-1.0f,.18f),orange,skin,false);
        }
        void Actor(string name,Vector3 position,Material body,Material skin,bool attacking){
            var go=new GameObject(name){hideFlags=HideFlags.HideAndDontSave,layer=31};go.transform.SetParent(StageRoot.transform,false);go.transform.localPosition=position;
            Box("몸통",new Vector3(0,1.05f,0),new Vector3(.43f,.62f,.30f),body,go.transform);Box("머리",new Vector3(0,1.57f,0),new Vector3(.34f,.35f,.33f),skin,go.transform);
            Box("왼 다리",new Vector3(-.13f,.37f,0),new Vector3(.18f,.74f,.23f),body,go.transform);Box("오른 다리",new Vector3(.13f,.37f,.03f),new Vector3(.18f,.74f,.23f),body,go.transform);
            Box("방어 팔",new Vector3(-.31f,1.00f,0),new Vector3(.16f,.55f,.19f),body,go.transform);
            Box("타격 팔",new Vector3(attacking?.45f:.28f,attacking?1.10f:1.03f,attacking?.12f:0),attacking?new Vector3(.66f,.17f,.19f):new Vector3(.16f,.55f,.19f),skin,go.transform);
        }
        static Mesh CubeMesh(){
            var vertices=new List<Vector3>();var normals=new List<Vector3>();var triangles=new List<int>();
            foreach(var n in new[]{Vector3.forward,Vector3.back,Vector3.up,Vector3.down,Vector3.right,Vector3.left}){
                Vector3 u=Vector3.Cross(Mathf.Abs(n.y)>.9f?Vector3.forward:Vector3.up,n).normalized,v=Vector3.Cross(n,u);int k=vertices.Count;
                vertices.Add((n-u-v)*.5f);vertices.Add((n+u-v)*.5f);vertices.Add((n+u+v)*.5f);vertices.Add((n-u+v)*.5f);for(int i=0;i<4;i++)normals.Add(n);triangles.AddRange(new[]{k,k+1,k+2,k,k+2,k+3});
            }
            var mesh=new Mesh{name="Rough owned context cube",hideFlags=HideFlags.HideAndDontSave};mesh.SetVertices(vertices);mesh.SetNormals(normals);mesh.SetTriangles(triangles,0);mesh.RecalculateBounds();return mesh;
        }
        public void Dispose(){if(disposed)return;disposed=true;L2?.Dispose();if(Pressure!=null)foreach(var line in Pressure)line?.Dispose();if(Discharges!=null)foreach(var line in Discharges)line?.Dispose();if(StageRoot!=null)Object.DestroyImmediate(StageRoot);foreach(var m in stageMaterials)if(m!=null)Object.DestroyImmediate(m);if(cube!=null)Object.DestroyImmediate(cube);foreach(var m in new[]{pressureMaterial,redMaterial,darkMaterial})if(m!=null)Object.DestroyImmediate(m);if(Settings!=null)Object.DestroyImmediate(Settings);utility?.Cleanup();}
    }
    public sealed class SpatialStroke:IDisposable
    {
        // Mesh topology is internal mechanics; presentation comes from the profile.
        const int Rings=33,Sides=6;
        public readonly GameObject Root;
        public readonly Mesh Mesh;
        public readonly MeshRenderer Glow,Core;
        public readonly Vector3[] Centers=new Vector3[Rings];
        readonly RoughEnergyStroke stroke;readonly BlackFlashRoughCompositeProfile p;readonly bool after;
        readonly Vector3[] vertices=new Vector3[Rings*Sides+2],normals=new Vector3[Rings*Sides+2];
        readonly Vector2[] uvs=new Vector2[Rings*Sides+2];readonly List<Vector3> meshCenters=new List<Vector3>(Rings*Sides+2);
        readonly float[] distances;readonly float arc;
        readonly MaterialPropertyBlock block=new MaterialPropertyBlock();bool disposed;
        public SpatialStroke(RoughEnergyStroke data,bool isAfter,int index,BlackFlashRoughCompositeProfile profile,Material glow,Material core){
            stroke=data;p=profile;after=isAfter;distances=new float[data.points.Length];for(int i=1;i<distances.Length;i++)distances[i]=distances[i-1]+Vector3.Distance(data.points[i-1],data.points[i]);arc=Mathf.Max(.001f,distances[distances.Length-1]);
            Root=new GameObject("Rough owned "+(after?"L6 ":"L4 ")+index){hideFlags=HideFlags.HideAndDontSave,layer=31};Mesh=new Mesh{name="Rough owned stroke mesh",hideFlags=HideFlags.HideAndDontSave};Mesh.MarkDynamic();
            Glow=Renderer("발광 획",glow);if(core!=null)Core=Renderer("어두운 중심",core);
            var tri=new List<int>();for(int i=0;i<Rings-1;i++)for(int j=0;j<Sides;j++){int a=i*Sides+j,b=i*Sides+(j+1)%Sides,c=(i+1)*Sides+(j+1)%Sides,d=(i+1)*Sides+j;tri.AddRange(new[]{a,b,c,a,c,d});}
            int first=Rings*Sides,last=first+1;for(int j=0;j<Sides;j++){tri.AddRange(new[]{first,(j+1)%Sides,j,last,(Rings-1)*Sides+j,(Rings-1)*Sides+(j+1)%Sides});}
            UpdateMesh(0,1);Mesh.triangles=tri.ToArray();Sample(0,false);
        }
        MeshRenderer Renderer(string name,Material material){var go=new GameObject(name){hideFlags=HideFlags.HideAndDontSave,layer=31};go.transform.SetParent(Root.transform,false);go.AddComponent<MeshFilter>().sharedMesh=Mesh;var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=material;r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;return r;}
        static float Evaluate(AnimationCurve curve,float t,float fallback){float value=curve.Evaluate(Mathf.Clamp01(t));return float.IsFinite(value)?Mathf.Clamp(value,0,2):fallback;}
        Vector3 Point(float u){float at=u*arc;int i=1;while(i<distances.Length-1&&distances[i]<at)i++;float f=(at-distances[i-1])/Mathf.Max(.0001f,distances[i]-distances[i-1]);return (Vector3.Lerp(stroke.points[i-1],stroke.points[i],f)-stroke.points[0])*(stroke.length/arc)*(after?p.dischargeLength:p.pressureLength);}
        void UpdateMesh(float age,float width){
            float life=Mathf.Clamp01((age-stroke.start)/Mathf.Max(.001f,stroke.end-stroke.start));Vector3 direction=(stroke.points[stroke.points.Length-1]-stroke.points[0]).normalized;
            for(int i=0;i<Rings;i++){
                float u=i/(float)(Rings-1);Vector3 point=Point(u);
                if(after){float wave=Mathf.Sin(age*p.dischargeMotion+u*17+stroke.phase)*Mathf.Sin(u*Mathf.PI);point+=new Vector3(wave,Mathf.Cos(age*p.dischargeMotion*.7f+u*23+stroke.phase)*Mathf.Sin(u*Mathf.PI),wave*.55f)*p.dischargeBend;}
                Centers[i]=stroke.anchor+point+direction*stroke.travel*life;
            }
            meshCenters.Clear();for(int i=0;i<Rings;i++){
                float u=i/(float)(Rings-1);Vector3 tangent=(Centers[Mathf.Min(Rings-1,i+1)]-Centers[Mathf.Max(0,i-1)]).normalized;if(tangent.sqrMagnitude<.01f)tangent=Vector3.right;
                Vector3 side=Vector3.Cross(tangent,Mathf.Abs(tangent.y)>.92f?Vector3.forward:Vector3.up).normalized,up=Vector3.Cross(tangent,side).normalized;
                float taper=Mathf.Pow(Mathf.Max(.015f,Mathf.Sin(u*Mathf.PI)),after?.20f:.65f);float irregular=after?.72f+.28f*Mathf.Sin(u*27+stroke.phase)*Mathf.Sin(u*13+stroke.phase):1;
                float radius=stroke.width*(after?p.dischargeWidth:p.pressureWidth)*width*taper*irregular;
                for(int j=0;j<Sides;j++){int k=i*Sides+j;Vector3 normal=side*Mathf.Cos(j*Mathf.PI*2/Sides)+up*Mathf.Sin(j*Mathf.PI*2/Sides);vertices[k]=Centers[i]+normal*radius;normals[k]=normal;uvs[k]=new Vector2(u,j/(float)Sides);meshCenters.Add(Centers[i]);}
            }
            int a=Rings*Sides;vertices[a]=Centers[0];vertices[a+1]=Centers[Rings-1];normals[a]=(Centers[0]-Centers[1]).normalized;normals[a+1]=(Centers[Rings-1]-Centers[Rings-2]).normalized;uvs[a]=Vector2.zero;uvs[a+1]=Vector2.right;meshCenters.Add(vertices[a]);meshCenters.Add(vertices[a+1]);
            Mesh.vertices=vertices;Mesh.normals=normals;Mesh.uv=uvs;Mesh.SetUVs(1,meshCenters);Mesh.RecalculateBounds();
        }
        public void Sample(float age,bool enabled){
            bool alive=enabled&&float.IsFinite(age)&&age>=stroke.start&&age<stroke.end;Root.SetActive(alive);if(!alive)return;
            float life=Mathf.Clamp01((age-stroke.start)/(stroke.end-stroke.start)),fade=after?Mathf.Clamp01((age-stroke.start-stroke.hold)/Mathf.Max(.001f,stroke.end-stroke.start-stroke.hold)):life;
            float width=Evaluate(after?p.dischargeNarrow:p.pressureNarrow,fade,0);UpdateMesh(age,width);
            float light=Evaluate(after?p.dischargeFade:p.pressureFade,fade,0)*stroke.brightness*(after?p.dischargeBrightness:p.pressureBrightness);
            float flicker=after?.82f+.18f*Mathf.Sin(age*93+stroke.phase)*Mathf.Sin(age*47+stroke.phase):1;
            block.Clear();block.SetFloat("_Head",Mathf.Clamp01((age-stroke.start)/stroke.grow));block.SetFloat("_Tail",after?0:Mathf.SmoothStep(0,.92f,Mathf.Clamp01((life-.38f)/.62f)));
            block.SetFloat("_Fade",light*flicker);block.SetFloat("_Break",after?fade:Mathf.Clamp01((life-.55f)/.45f));block.SetFloat("_Tip",stroke.tip);block.SetFloat("_BreakStrength",stroke.breaks);block.SetFloat("_Phase",stroke.phase);block.SetColor("_Color",after?p.dischargeColor:p.pressureColor);Glow.SetPropertyBlock(block);
            if(Core!=null){block.SetColor("_Color",p.darkColor);block.SetFloat("_Fade",Evaluate(p.dischargeFade,fade,0));Core.SetPropertyBlock(block);}
        }
        public void Dispose(){if(disposed)return;disposed=true;if(Root!=null)Object.DestroyImmediate(Root);if(Mesh!=null)Object.DestroyImmediate(Mesh);}
    }
    public sealed class BlackFlashRoughCompositeWindow:EditorWindow
    {
        BlackFlashRoughCompositeProfile profile;BlackFlashRoughCompositePreview preview;int candidate,layer,context;float age,yaw,pitch=18.435f,speed=1;bool playing,loop=true,orbit;double last;
        [MenuItem("JJK Game/시부야 PASS4H/흑섬 L4-L6 러프 합성 QA")]
        static void Open()=>GetWindow<BlackFlashRoughCompositeWindow>("흑섬 L4-L6 합성 QA");
        void OnEnable(){profile=AssetDatabase.LoadAssetAtPath<BlackFlashRoughCompositeProfile>(BlackFlashRoughCompositePreview.ProfilePath);last=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;}
        void OnDisable(){EditorApplication.update-=Tick;Stop();}void Stop(){preview?.Dispose();preview=null;}
        void Tick(){double now=EditorApplication.timeSinceStartup;float dt=(float)(now-last);last=now;if(playing){age+=dt*speed;if(age>1){if(loop)age=0;else playing=false;}}if(orbit)yaw=Mathf.Repeat(yaw+dt*90,360);if(playing||orbit)Repaint();}
        void OnGUI(){
            EditorGUILayout.HelpBox("독립 Edit Mode QA · 모든 후보의 L2는 기존 EM 그대로입니다. 도로·두 블록 캐릭터는 피해/입력/AI 없는 구도 검수용입니다. 최종 L3/전체 완성형이 아닙니다.",MessageType.Info);
            EditorGUI.BeginChangeCheck();profile=(BlackFlashRoughCompositeProfile)EditorGUILayout.ObjectField("러프 합성 설정",profile,typeof(BlackFlashRoughCompositeProfile),false);candidate=EditorGUILayout.Popup("비교 후보",candidate,BlackFlashRoughCompositePreview.Candidates);if(EditorGUI.EndChangeCheck())Stop();if(profile==null)return;
            layer=EditorGUILayout.Popup("표시 레이어",layer,BlackFlashRoughCompositePreview.Layers);context=EditorGUILayout.Popup("검수 배경",context,new[]{"효과 단독 (기존 동일 카메라)","도로·블록 캐릭터 구도 (근사)"});
            using(new EditorGUILayout.HorizontalScope()){if(GUILayout.Button("처음부터 재생")){age=0;playing=true;last=EditorApplication.timeSinceStartup;}if(GUILayout.Button("정지 / 시각 고정"))playing=false;if(GUILayout.Button("임시 자원 정리")){Stop();playing=orbit=false;return;}}
            loop=EditorGUILayout.Toggle("반복 재생",loop);speed=EditorGUILayout.Slider("재생 속도",speed,.1f,2);using(new EditorGUILayout.HorizontalScope()){if(GUILayout.Button("원속도"))speed=1;if(GUILayout.Button("0.5배속"))speed=.5f;}
            EditorGUI.BeginChangeCheck();age=EditorGUILayout.Slider("시각 (초)",age,0,1);if(EditorGUI.EndChangeCheck())playing=false;
            using(new EditorGUILayout.HorizontalScope()){string[] labels={"정면","45도","측면","후면","상단"};float[] angles={0,45,90,180,0};for(int i=0;i<5;i++)if(GUILayout.Button(labels[i])){yaw=angles[i];pitch=i==4?89.9f:18.435f;orbit=false;}}
            yaw=EditorGUILayout.Slider("수평 회전",yaw,0,360);pitch=EditorGUILayout.Slider("높이 각도",pitch,-60,89.9f);orbit=EditorGUILayout.Toggle("카메라 회전",orbit);if(GUILayout.Button("55ms Peak 고정")){age=.055f;playing=false;}if(GUILayout.Button("설정 선택"))Selection.activeObject=profile;if(GUILayout.Button("설정 다시 읽기"))Stop();
            var rect=GUILayoutUtility.GetRect(180,180,GUILayout.ExpandWidth(true),GUILayout.ExpandHeight(true));if(Event.current.type==EventType.MouseDrag&&rect.Contains(Event.current.mousePosition)){yaw=Mathf.Repeat(yaw+Event.current.delta.x*.4f,360);pitch=Mathf.Clamp(pitch+Event.current.delta.y*.4f,-60,89.9f);orbit=false;Event.current.Use();Repaint();}
            if(Event.current.type!=EventType.Repaint)return;try{if(preview==null)preview=new BlackFlashRoughCompositePreview(profile,candidate);GUI.DrawTexture(rect,preview.Render(rect,age,yaw,pitch,layer,context),ScaleMode.ScaleToFit,false);}catch(Exception e){Stop();GUI.Label(rect,e.ToString());}
        }
    }
}
