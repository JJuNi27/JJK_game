using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    public sealed class BlackFlashFracturedPreview:IDisposable
    {
        public const string Folder="Assets/Shibuya/Editor/BlackFlashFractured3D/",ProfilePath=Folder+"BlackFlashFractured QA.asset";
        public static readonly string[] Candidates={"A · 기존 EM 검정","B · 기존 EM + 결합 L3","C · 새 L2 검정","D · 새 L2 + 결합 L3"};
        public static readonly string[] Layers={"L2 + L3 합성","L2 검정만","L3 경계만","L3 독립 방전만"};
        public readonly BlackFlashFracturedProfile Settings;
        public readonly MeshRenderer[] Black,Edges;
        public readonly Mesh[] Surfaces;
        public readonly Transform[] Pivots;
        public readonly SkinnedMeshRenderer[] Sources;
        public readonly FracturedArc[] Arcs;
        public readonly int Candidate;
        readonly PreviewRenderUtility utility;
        readonly BlackFlashCoupledPreview comparison;
        readonly BlackFlashRoughCompositePreview context;
        readonly GameObject root;
        readonly Material blackMaterial,redMaterial,depthMaterial;
        readonly Material[] sourceMaterials;
        readonly MaterialPropertyBlock block=new MaterialPropertyBlock();
        readonly int[][][] rings;
        readonly Vector2[][] uvs;
        readonly int[] anchorA,anchorB;readonly int[] arcSources;
        bool disposed;
        public bool NewGeometry=>Candidate>=2;
        public bool HasRed=>Candidate==1||Candidate==3;
        public float End=>NewGeometry?Settings.life:Settings.reference.oldEM.end;
        public BlackFlashFracturedPreview(BlackFlashFracturedProfile profile,int candidate)
        {
            if(profile==null||profile.model==null||profile.reference==null||profile.reference.oldEM==null||profile.reference.context==null||profile.blackShader==null||profile.edgeShader==null)throw new InvalidOperationException("모델·기존 EM·검수 구도·셰이더 참조를 확인해 주세요.");
            Candidate=candidate;Settings=Object.Instantiate(profile);Settings.hideFlags=HideFlags.HideAndDontSave;Settings.ValidateValues();utility=new PreviewRenderUtility();
            try{
                blackMaterial=new Material(Settings.blackShader){name="Fractured owned black material",hideFlags=HideFlags.HideAndDontSave};blackMaterial.SetFloat("_ColorMask",15);
                depthMaterial=new Material(Settings.blackShader){name="Fractured owned depth material",hideFlags=HideFlags.HideAndDontSave};depthMaterial.SetFloat("_ColorMask",0);
                redMaterial=new Material(Settings.edgeShader){name="Fractured owned red material",hideFlags=HideFlags.HideAndDontSave};
                if(!NewGeometry){
                    comparison=new BlackFlashCoupledPreview(Settings.reference,candidate);Black=comparison.Black;Edges=comparison.Edges;Surfaces=comparison.Surfaces;Arcs=null;return;
                }else{
                    root=Object.Instantiate(Settings.model);root.name="Fractured owned new rupture root";root.hideFlags=HideFlags.HideAndDontSave;root.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);root.transform.localScale=Vector3.one*Settings.size;utility.AddSingleGO(root);
                    Sources=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderBy(r=>r.name,StringComparer.Ordinal).ToArray();if(Sources.Length!=Settings.parts.Length)throw new InvalidOperationException("새 모델 부분 수와 프로필 수가 다릅니다.");
                    Black=new MeshRenderer[Sources.Length];Surfaces=new Mesh[Sources.Length];Pivots=new Transform[Sources.Length];rings=new int[Sources.Length][][];uvs=new Vector2[Sources.Length][];
                    for(int i=0;i<Sources.Length;i++){
                        var r=Sources[i];r.enabled=false;var pivot=new GameObject("Fractured flow pivot "+i){hideFlags=HideFlags.HideAndDontSave};pivot.transform.SetParent(root.transform,false);r.transform.SetParent(pivot.transform,true);Pivots[i]=pivot.transform;
                        var go=new GameObject("Fractured sampled black "+i){hideFlags=HideFlags.HideAndDontSave};go.transform.SetParent(r.transform,false);Surfaces[i]=new Mesh{name="Fractured owned sampled surface",hideFlags=HideFlags.HideAndDontSave};Surfaces[i].MarkDynamic();go.AddComponent<MeshFilter>().sharedMesh=Surfaces[i];Black[i]=go.AddComponent<MeshRenderer>();Black[i].sharedMaterial=blackMaterial;Black[i].shadowCastingMode=ShadowCastingMode.Off;Black[i].receiveShadows=false;
                        uvs[i]=r.sharedMesh.uv;rings[i]=Enumerable.Range(0,uvs[i].Length).GroupBy(k=>Mathf.RoundToInt(uvs[i][k].x*10000)).OrderBy(g=>g.Key).Select(g=>g.ToArray()).ToArray();
                    }
                    foreach(var t in root.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;
                }
                sourceMaterials=Black.Select(r=>r.sharedMaterial).ToArray();Edges=new MeshRenderer[Black.Length];
                for(int i=0;i<Black.Length;i++){var go=new GameObject("Fractured attached red edge "+i){hideFlags=HideFlags.HideAndDontSave,layer=31};go.transform.SetParent(Black[i].transform,false);go.AddComponent<MeshFilter>().sharedMesh=Surfaces[i];Edges[i]=go.AddComponent<MeshRenderer>();Edges[i].sharedMaterial=redMaterial;Edges[i].shadowCastingMode=ShadowCastingMode.Off;Edges[i].receiveShadows=false;}
                // The prior context is used only for its owned proxy stage. Its
                // effects remain in its private, unrendered preview scene.
                context=new BlackFlashRoughCompositePreview(Settings.reference.context,0);utility.AddSingleGO(context.StageRoot);
                Arcs=new FracturedArc[4];anchorA=new int[4];anchorB=new int[4];arcSources=new[]{6,7,10,11};
                for(int i=0;i<4;i++){
                    var mesh=Sources[arcSources[i]].sharedMesh;anchorA[i]=Anchor(mesh,.35f,.25f);anchorB[i]=Anchor(mesh,.82f,.25f);Arcs[i]=new FracturedArc(i,redMaterial);utility.AddSingleGO(Arcs[i].Root);
                }
                utility.camera.cullingMask=1<<31;utility.camera.nearClipPlane=.05f;utility.camera.farClipPlane=100;utility.camera.clearFlags=CameraClearFlags.SolidColor;utility.camera.allowHDR=true;Sample(0);
            }catch{Dispose();throw;}
        }
        static int Anchor(Mesh mesh,float u,float v){var uv=mesh.uv;var colors=mesh.colors;float minX=uv.Min(p=>p.x),maxX=uv.Max(p=>p.x),minY=uv.Min(p=>p.y),maxY=uv.Max(p=>p.y);Vector2 target=new Vector2(Mathf.Lerp(minX,maxX,u),Mathf.Lerp(minY,maxY,v));int best=0;float distance=float.PositiveInfinity;for(int i=0;i<uv.Length;i++){float d=(uv[i]-target).sqrMagnitude+(colors.Length==uv.Length?Mathf.Max(0,.6f-colors[i].r)*.01f:0);if(d<distance){distance=d;best=i;}}return best;}
        static float Progress(float age,float start,float end)=>Mathf.Clamp01((age-start)/Mathf.Max(.0001f,end-start));
        static float Hash(float value)=>Mathf.Repeat(Mathf.Sin(value*127.1f)*43758.5453f,1);
        static float Noise(float time,float seed){float a=Mathf.Floor(time),u=time-a;u=u*u*(3-2*u);return Mathf.Lerp(Hash(a+seed),Hash(a+1+seed),u)*2-1;}
        void SampleNew(float age){
            root.SetActive(float.IsFinite(age)&&age>=0&&age<Settings.life);
            for(int i=0;i<Sources.Length;i++){
                var data=Settings.parts[i];float birth=Settings.birth.Evaluate(Progress(age,data.delay,data.delay+Settings.peak*data.duration/Settings.birthSpeed));birth=float.IsFinite(birth)?Mathf.Clamp01(birth):0;
                float tear=Progress(age,Settings.tearStart,Settings.outerStart+Settings.outerDuration*.6f);var r=Sources[i];r.SetBlendShapeWeight(BlackFlashBurst3DPreview.ShapeIndex(r.sharedMesh,"Peak"),100*birth*(1-tear));r.SetBlendShapeWeight(BlackFlashBurst3DPreview.ShapeIndex(r.sharedMesh,"Tear"),100*birth*tear);
                float separate=Progress(age,data.role==3?Settings.tearStart:Settings.outerStart,data.role==3?Settings.tearStart+.12f:Settings.life);Pivots[i].localPosition=data.direction*separate;Pivots[i].localRotation=Quaternion.Euler(data.angles+new Vector3(3,-4,2)*Noise(Mathf.Floor(age*35),data.phase)*separate);
                r.BakeMesh(Surfaces[i]);var vertices=Surfaces[i].vertices;var groups=rings[i];Vector3 first=Vector3.zero;foreach(int k in groups[0])first+=vertices[k];first/=groups[0].Length;
                for(int g=0;g<groups.Length;g++){
                    Vector3 center=Vector3.zero;foreach(int k in groups[g])center+=vertices[k];center/=groups[g].Length;
                    float u=uvs[i][groups[g][0]].x;Vector3 wave=new Vector3(Noise(Mathf.Floor(age*Settings.flutterRate)+Mathf.Floor(u*5)*7,data.phase),Noise(Mathf.Floor(age*Settings.flutterRate*.83f)+Mathf.Floor(u*5)*9,data.phase+11),Noise(Mathf.Floor(age*Settings.flutterRate*1.17f)+Mathf.Floor(u*5)*5,data.phase+23))*Settings.flutter*Mathf.Pow(u,1.1f)*birth;
                    float length=data.role>=1?Settings.strokeLength:Settings.coreScale;Vector3 target=first+(center-first)*length+wave;
                    float narrow=data.role<=1?1:Mathf.Lerp(1,.12f,Progress(age,Settings.outerStart,Settings.life));
                    foreach(int k in groups[g]){float width=data.role==0?Settings.coreScale:Settings.flowWidth;Vector3 v=target+(vertices[k]-center)*width*narrow;Vector3 world=r.transform.TransformPoint(v);world.z*=Settings.depth;vertices[k]=r.transform.InverseTransformPoint(world);}
                }
                Surfaces[i].vertices=vertices;Surfaces[i].RecalculateNormals();Surfaces[i].RecalculateBounds();
                block.Clear();block.SetColor("_Color",Settings.blackColor);block.SetFloat("_SourceMode",0);block.SetFloat("_Seed",data.phase);
                block.SetFloat("_Mode",data.role<=1?0:2);block.SetFloat("_Role",data.role);block.SetFloat("_Cavity",Settings.cavity);block.SetFloat("_EdgeTear",Settings.edgeTear);block.SetFloat("_Outer",Progress(age,Settings.outerStart,Settings.outerStart+Settings.outerDuration));block.SetFloat("_Core",Progress(age,Settings.outerStart+Settings.coreDelay,Settings.outerStart+Settings.coreDelay+Settings.coreDuration));
                float lineStart=data.role==3?Settings.tearStart:Settings.outerStart;float lineEnd=data.role==3?Settings.tearStart+.14f:Settings.life-.025f;
                block.SetFloat("_Progress",Progress(age,lineStart,lineEnd));block.SetFloat("_NoiseStrength",Settings.noise);block.SetFloat("_Crack",Settings.crack);block.SetFloat("_Tear",tear);block.SetFloat("_Tip",.65f);block.SetFloat("_Width",.90f);block.SetFloat("_Segments",.90f);Black[i].SetPropertyBlock(block);
            }
        }
        void RedSettings(){block.SetColor("_EdgeColor",Settings.redColor);block.SetFloat("_EdgeWidth",Settings.edgeWidth);block.SetFloat("_Brightness",Settings.brightness);block.SetFloat("_Irregularity",Settings.irregularity);block.SetFloat("_Coverage",Settings.coverage);block.SetFloat("_Rim",Settings.rim);block.SetFloat("_GlowNoise",Settings.glowNoise);block.SetFloat("_CrackGlow",Settings.crackGlow);block.SetFloat("_RedErosion",Settings.redErosion);}
        public void Sample(float age,int layer=0,int stage=0){
            if(disposed)throw new ObjectDisposedException(nameof(BlackFlashFracturedPreview));if(!NewGeometry){comparison.Sample(age,layer,stage);return;}SampleNew(age);
            for(int i=0;i<Black.Length;i++){
                Black[i].GetPropertyBlock(block);block.SetFloat("_SourceMode",NewGeometry?0:1);block.SetFloat("_Age",age);Black[i].SetPropertyBlock(block);
                var part=Settings.parts[i];bool selected=part.role==1?i-3<Settings.primaryCount:part.role==3?i-10<Settings.detachedCount:true;bool started=selected&&age>=part.delay;
                Black[i].enabled=started&&layer!=3;Black[i].sharedMaterial=layer==2?depthMaterial:sourceMaterials[i];
                RedSettings();Edges[i].SetPropertyBlock(block);Edges[i].enabled=started&&HasRed&&(layer==0||layer==2);
            }
            context.StageRoot.SetActive(stage!=0);
            for(int i=0;i<Arcs.Length;i++){
                int source=arcSources[i];var mesh=Surfaces[source];Vector3 a=Black[source].transform.TransformPoint(mesh.vertices[anchorA[i]]),b=Black[source].transform.TransformPoint(mesh.vertices[anchorB[i]]);if(i>=2){Vector3 drift=Settings.parts[source].direction*Progress(age,.035f,.2f)*.3f;a+=drift;b+=drift;}
                float start=Settings.arcDelay+i*.013f,end=End+Settings.arcTail;
                bool alive=HasRed&&(i<2?i<Settings.arcCount:i-2<Settings.detachedSparks)&&(layer==0||layer==3)&&age>=start&&age<end;
                Arcs[i].Sample(a,b,age,start,end,Settings,alive);
            }
        }
        public Texture Render(Rect rect,float age,float yaw,float pitch,int layer=0,int stage=0){
            if(!NewGeometry)return comparison.Render(rect,age,yaw,pitch,layer,stage);Sample(age,layer,stage);var old=Settings.reference.oldEM.control.source;Vector3 focus=stage==0?Vector3.zero:Vector3.up*Settings.reference.context.stageFocusHeight;float distance=stage==0?old.cameraDistance:Settings.reference.context.stageDistance;
            utility.camera.backgroundColor=stage==0?old.background:new Color(.24f,.30f,.37f,1);utility.camera.fieldOfView=stage==0?old.fieldOfView:Settings.reference.context.stageFieldOfView;utility.camera.transform.position=focus+Quaternion.Euler(pitch,yaw,0)*(Vector3.back*distance);utility.camera.transform.LookAt(focus);
            utility.BeginPreview(rect,GUIStyle.none);try{utility.Render(true);}catch{utility.EndPreview();throw;}return utility.EndPreview();
        }
        public Texture2D Capture(float age,float yaw=0,float pitch=18.435f,int layer=0,int stage=0,int size=480){var source=Render(new Rect(0,0,size,size),age,yaw,pitch,layer,stage);var rt=RenderTexture.GetTemporary(size,size,0,RenderTextureFormat.ARGB32);var previous=RenderTexture.active;try{Graphics.Blit(source,rt);RenderTexture.active=rt;var image=new Texture2D(size,size,TextureFormat.RGBA32,false);image.ReadPixels(new Rect(0,0,size,size),0,0);image.Apply();return image;}finally{RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);}}
        public void Dispose(){if(disposed)return;disposed=true;comparison?.Dispose();context?.Dispose();if(root!=null)Object.DestroyImmediate(root);if(NewGeometry&&Surfaces!=null)foreach(var mesh in Surfaces)if(mesh!=null)Object.DestroyImmediate(mesh);if(Arcs!=null)foreach(var arc in Arcs)arc?.Dispose();foreach(var m in new[]{blackMaterial,redMaterial,depthMaterial})if(m!=null)Object.DestroyImmediate(m);if(Settings!=null)Object.DestroyImmediate(Settings);utility?.Cleanup();}
    }
    public sealed class FracturedArc:IDisposable
    {
        const int Count=25,Sides=6;public readonly GameObject Root;public readonly Mesh Mesh;public Vector3 Anchor {get;private set;}
        readonly MeshRenderer renderer;readonly int index;readonly MaterialPropertyBlock block=new MaterialPropertyBlock();readonly Vector3[] vertices=new Vector3[Count*Sides],normals=new Vector3[Count*Sides];readonly Vector2[] uv=new Vector2[Count*Sides];
        public FracturedArc(int id,Material material){index=id;Root=new GameObject("Fractured owned discharge "+id){hideFlags=HideFlags.HideAndDontSave,layer=31};Mesh=new Mesh{name="Fractured owned discharge mesh",hideFlags=HideFlags.HideAndDontSave};Mesh.MarkDynamic();Root.AddComponent<MeshFilter>().sharedMesh=Mesh;renderer=Root.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;var tris=new List<int>();for(int i=0;i<Count-1;i++)for(int j=0;j<Sides;j++){int a=i*Sides+j,b=i*Sides+(j+1)%Sides,c=(i+1)*Sides+(j+1)%Sides,d=(i+1)*Sides+j;tris.AddRange(new[]{a,b,c,a,c,d});}Mesh.vertices=vertices;Mesh.triangles=tris.ToArray();}
        static float N(float time,float phase){float x=Mathf.Floor(time),u=time-x;u=u*u*(3-2*u);Func<float,float> hash=n=>Mathf.Repeat(Mathf.Sin(n*127.1f+phase)*43758.5453f,1)*2-1;return Mathf.Lerp(hash(x),hash(x+1),u);}
        public void Sample(Vector3 a,Vector3 b,float age,float start,float end,BlackFlashFracturedProfile p,bool alive){
            Root.SetActive(alive);Anchor=a;if(!alive)return;Vector3 direction=(b-a).normalized;if(direction.sqrMagnitude<.01f)direction=Vector3.right;Vector3 side=Vector3.Cross(direction,Mathf.Abs(direction.y)>.9f?Vector3.forward:Vector3.up).normalized,up=Vector3.Cross(direction,side);
            float progress=Mathf.Clamp01((age-start)/(end-start));for(int i=0;i<Count;i++){
                float u=i/(float)(Count-1),node=u*5;float wave=N(age*65+Mathf.Floor(node)*2,index*17+3),other=N(age*53+Mathf.Floor(node)*3,index*23+7);
                Vector3 center=a+(b-a)*u*p.arcLength+(side*wave+up*other)*p.arcFlutter*Mathf.Sin(u*Mathf.PI);
                float radius=.014f*(p.edgeWidth/.12f)*Mathf.Pow(Mathf.Max(.03f,Mathf.Sin(u*Mathf.PI)),.4f)*(1-progress*.8f);
                for(int j=0;j<Sides;j++){int k=i*Sides+j;Vector3 normal=side*Mathf.Cos(j*Mathf.PI*2/Sides)+up*Mathf.Sin(j*Mathf.PI*2/Sides);vertices[k]=center+normal*radius;normals[k]=normal;uv[k]=new Vector2(u,j/(float)Sides);}
            }
            Mesh.vertices=vertices;Mesh.normals=normals;Mesh.uv=uv;Mesh.RecalculateBounds();block.Clear();block.SetFloat("_SourceMode",2);block.SetFloat("_ArcGrow",Mathf.Clamp01((age-start)/.012f));block.SetFloat("_ArcProgress",progress);block.SetFloat("_ArcFlicker",p.arcFlicker);block.SetFloat("_Seed",index*11+3);block.SetFloat("_Age",age);block.SetColor("_EdgeColor",p.redColor);block.SetFloat("_Brightness",p.brightness*.7f);renderer.SetPropertyBlock(block);
        }
        public void Dispose(){if(Root!=null)Object.DestroyImmediate(Root);if(Mesh!=null)Object.DestroyImmediate(Mesh);}
    }
}
