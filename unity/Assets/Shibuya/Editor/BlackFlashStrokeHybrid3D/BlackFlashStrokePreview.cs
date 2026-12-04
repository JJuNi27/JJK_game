using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;
namespace JJKGame.Shibuya.EditorTools
{
 public sealed class BlackFlashStrokePreview:IDisposable{
  public const string Folder="Assets/Shibuya/Editor/BlackFlashStrokeHybrid3D/",ProfilePath=Folder+"BlackFlash Stroke Hybrid QA.asset";
  public static readonly string[] Candidates={"A · 기존 Fractured D","B · 획 군집","C · 획 군집 + 짧은 중심"};
  public static readonly string[] Layers={"검붉은 전체 합성","검은 획만","붉은 부착 발광만","독립 붉은 방전만","획별 시간 디버그","C 중심 보조만 (진단)"};
  public readonly BlackFlashStrokeProfile Settings;public readonly int Candidate;
  public readonly MeshRenderer[] Black,Edges;public readonly Mesh[] Surfaces;public readonly SkinnedMeshRenderer[] Sources;public readonly Transform[] Pivots;public readonly StrokeHybridBolt[] Bolts;
  public bool CenterEnabled=true;public float End=>Candidate==0?Settings.control.life+.04f:Mathf.Max(Settings.strokes.Max(s=>s.end),Settings.bolts.Max(s=>s.end));
  readonly PreviewRenderUtility utility;readonly BlackFlashFracturedPreview comparison;readonly BlackFlashRoughCompositePreview context;readonly GameObject root;
  readonly Material black,red,depth;readonly MaterialPropertyBlock block=new MaterialPropertyBlock();readonly int[][][] rings;readonly Vector2[][] uvs;readonly BlackFlashStrokeTiming density;bool disposed;
  public BlackFlashStrokePreview(BlackFlashStrokeProfile p,int candidate){
   if(p==null||p.model==null||p.control==null||p.blackShader==null||p.redShader==null)throw new InvalidOperationException("새 모델·대조 프로필·셰이더 참조가 필요합니다.");
   Settings=Object.Instantiate(p);Settings.hideFlags=HideFlags.HideAndDontSave;Settings.ValidateValues();Candidate=candidate;float ce=Settings.centerEnd;density=new BlackFlashStrokeTiming{start=0,peak=ce*.13f,tear=ce*.25f,outer=ce*.28f,core=ce*.5f,end=ce};
   try{if(candidate==0){comparison=new BlackFlashFracturedPreview(p.control,3);return;}
    utility=new PreviewRenderUtility();black=new Material(p.blackShader){name="StrokeV2 owned black",hideFlags=HideFlags.HideAndDontSave};depth=new Material(p.blackShader){name="StrokeV2 owned depth",hideFlags=HideFlags.HideAndDontSave};depth.SetFloat("_ColorMask",0);red=new Material(p.redShader){name="StrokeV2 owned red",hideFlags=HideFlags.HideAndDontSave};
    root=Object.Instantiate(p.model);root.name="StrokeV2 owned model";root.hideFlags=HideFlags.HideAndDontSave;root.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);root.transform.localScale=Vector3.one*Settings.size;utility.AddSingleGO(root);
    Sources=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderBy(s=>s.name,StringComparer.Ordinal).ToArray();if(Sources.Length!=6||Settings.strokes.Length!=5||Settings.bolts.Length!=2)throw new InvalidOperationException("모델6개·획 설정5개·방전2개의 구성을 확인해 주세요.");
    Black=new MeshRenderer[6];Edges=new MeshRenderer[6];Surfaces=new Mesh[6];Pivots=new Transform[6];rings=new int[6][][];uvs=new Vector2[6][];
    for(int i=0;i<6;i++){var source=Sources[i];source.enabled=false;var pivot=new GameObject("StrokeV2 owned pivot "+i){hideFlags=HideFlags.HideAndDontSave};pivot.transform.SetParent(root.transform,false);source.transform.SetParent(pivot.transform,true);Pivots[i]=pivot.transform;Surfaces[i]=new Mesh{name="StrokeV2 owned sampled mesh",hideFlags=HideFlags.HideAndDontSave};Surfaces[i].MarkDynamic();Black[i]=Renderer(source.transform,Surfaces[i],black,"검은 파열 "+i);Edges[i]=Renderer(source.transform,Surfaces[i],red,"부착 붉은 발광 "+i);var uv=source.sharedMesh.uv;uvs[i]=uv;rings[i]=Enumerable.Range(0,uv.Length).GroupBy(k=>Mathf.RoundToInt(uv[k].x*10000)).OrderBy(g=>g.Key).Select(g=>g.ToArray()).ToArray();}
    foreach(var t in root.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;
    Bolts=new StrokeHybridBolt[2];for(int i=0;i<2;i++){Bolts[i]=new StrokeHybridBolt(Settings.bolts[i],i,black,red);utility.AddSingleGO(Bolts[i].Root);Bolts[i].Root.transform.localScale=Vector3.one*Settings.size;}
    context=new BlackFlashRoughCompositePreview(p.control.reference.context,0);utility.AddSingleGO(context.StageRoot);
    utility.camera.cullingMask=1<<31;utility.camera.nearClipPlane=.05f;utility.camera.farClipPlane=100;utility.camera.clearFlags=CameraClearFlags.SolidColor;utility.camera.allowHDR=true;Sample(0);
   }catch{Dispose();throw;}
  }
  internal static MeshRenderer Renderer(Transform parent,Mesh mesh,Material material,string name){var go=new GameObject(name){hideFlags=HideFlags.HideAndDontSave,layer=31};go.transform.SetParent(parent,false);go.AddComponent<MeshFilter>().sharedMesh=mesh;var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=material;r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;return r;}
  public static float P(float age,float start,float end)=>Mathf.Clamp01((age-start)/Mathf.Max(.00001f,end-start));
  static float Snap(float age,float phase)=>Mathf.Sin(Mathf.Floor(age*55+phase)*127.1f+phase)*.5f;
  public void Sample(float age,int layer=0,int stage=0){if(disposed)throw new ObjectDisposedException(nameof(BlackFlashStrokePreview));if(Candidate==0){comparison.Sample(age,Mathf.Min(layer,3),stage);return;}
   for(int i=0;i<6;i++){
    bool center=i==5;BlackFlashStrokeTiming s=center?density:Settings.strokes[i];
    bool alive=float.IsFinite(age)&&age>=s.start&&age<s.end&&(!center||Candidate==2&&CenterEnabled&&Settings.centerEnabled);
    Pivots[i].gameObject.SetActive(alive);if(!alive)continue;
    float birth=P(age,s.start,s.peak);birth=1-Mathf.Pow(1-birth,3);float tear=P(age,s.tear,s.end);var source=Sources[i];source.SetBlendShapeWeight(BlackFlashBurst3DPreview.ShapeIndex(source.sharedMesh,"Peak"),100*birth*(1-tear));source.SetBlendShapeWeight(BlackFlashBurst3DPreview.ShapeIndex(source.sharedMesh,"Tear"),100*birth*tear);
    float move=P(age,s.peak,s.end);Pivots[i].localPosition=s.travel*move*Settings.motion;Pivots[i].localRotation=Quaternion.Euler(s.turn*move);Pivots[i].localScale=Vector3.one*(center?Settings.centerSize:1);source.BakeMesh(Surfaces[i]);var v=Surfaces[i].vertices;Vector3 first=Vector3.zero;foreach(int k in rings[i][0])first+=v[k];first/=rings[i][0].Length;
    foreach(var group in rings[i]){Vector3 c=Vector3.zero;foreach(int k in group)c+=v[k];c/=group.Length;float u=uvs[i][group[0]].x;Vector3 jump=new Vector3(Snap(age,i+u*3),Snap(age,i+5+u*2),Snap(age,i+11+u*4))*.07f*move*Settings.motion;Vector3 target=first+(c-first)*(i>=2&&!center?Settings.thinLength:1)+jump;float narrow=i>=2&&!center?Mathf.Lerp(1,.12f,P(age,s.outer,s.end)):1;foreach(int k in group)v[k]=target+(v[k]-c)*(i<2?Settings.broadWidth:1)*narrow;}
    Surfaces[i].vertices=v;Surfaces[i].RecalculateNormals();Surfaces[i].RecalculateBounds();block.Clear();block.SetFloat("_SourceMode",0);block.SetFloat("_Line",i>=2&&!center?1:0);block.SetFloat("_Outer",P(age,s.outer,s.end)*Settings.dissolveSpeed);block.SetFloat("_Core",P(age,s.core,s.end)*Settings.dissolveSpeed);block.SetFloat("_Progress",P(age,s.outer,s.end)*Settings.dissolveSpeed);block.SetFloat("_Tear",tear);block.SetFloat("_Seed",i*3+1);block.SetFloat("_Age",age);block.SetFloat("_Rough",Settings.roughness);block.SetFloat("_EdgeWidth",Settings.edgeWidth);block.SetFloat("_Glow",center?0:s.attached*Settings.attachedStrength);block.SetColor("_Red",Settings.redColor);
    Color color=layer==4?Color.HSVToRGB(i*.17f,.8f,.8f):Settings.blackColor;block.SetColor("_Color",color);Black[i].SetPropertyBlock(block);Edges[i].SetPropertyBlock(block);Black[i].enabled=layer!=3&&(layer!=5||center);Black[i].sharedMaterial=layer==2?depth:black;Edges[i].enabled=!center&&(layer==0||layer==2);
   }
   for(int i=0;i<2;i++)Bolts[i].Sample(age,Settings,layer==0||layer==3);context.StageRoot.SetActive(stage!=0);
  }
  public Texture Render(Rect rect,float age,float yaw,float pitch,int layer=0,int stage=0){if(Candidate==0)return comparison.Render(rect,age,yaw,pitch,Mathf.Min(layer,3),stage);Sample(age,layer,stage);var old=Settings.control.reference;Vector3 focus=stage==0?Vector3.zero:Vector3.up*old.context.stageFocusHeight;float distance=stage==0?old.oldEM.control.source.cameraDistance:old.context.stageDistance;utility.camera.backgroundColor=stage==0?old.oldEM.control.source.background:new Color(.24f,.30f,.37f);utility.camera.fieldOfView=stage==0?old.oldEM.control.source.fieldOfView:old.context.stageFieldOfView;utility.camera.transform.position=focus+Quaternion.Euler(pitch,yaw,0)*(Vector3.back*distance);utility.camera.transform.LookAt(focus);utility.BeginPreview(rect,GUIStyle.none);try{utility.Render(true);}catch{utility.EndPreview();throw;}return utility.EndPreview();}
  public Texture2D Capture(float age,float yaw=0,float pitch=18.435f,int layer=0,int stage=0,int size=480){var source=Render(new Rect(0,0,size,size),age,yaw,pitch,layer,stage);var rt=RenderTexture.GetTemporary(size,size,0,RenderTextureFormat.ARGB32);var previous=RenderTexture.active;try{Graphics.Blit(source,rt);RenderTexture.active=rt;var t=new Texture2D(size,size,TextureFormat.RGBA32,false);t.ReadPixels(new Rect(0,0,size,size),0,0);t.Apply();return t;}finally{RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);}}
  public void Dispose(){if(disposed)return;disposed=true;comparison?.Dispose();context?.Dispose();if(root!=null)Object.DestroyImmediate(root);if(Surfaces!=null)foreach(var m in Surfaces)if(m!=null)Object.DestroyImmediate(m);if(Bolts!=null)foreach(var b in Bolts)b?.Dispose();foreach(var m in new[]{black,red,depth})if(m!=null)Object.DestroyImmediate(m);if(Settings!=null)Object.DestroyImmediate(Settings);utility?.Cleanup();}
 }
 public sealed class StrokeHybridBolt:IDisposable{
  const int N=25,S=8;public readonly GameObject Root;public readonly Mesh Mesh;readonly MeshRenderer black,red;readonly BlackFlashStrokeBolt data;readonly int id;readonly Vector3[] vertices=new Vector3[N*S],normals=new Vector3[N*S];readonly Vector2[] uv=new Vector2[N*S];readonly MaterialPropertyBlock block=new MaterialPropertyBlock();
  public StrokeHybridBolt(BlackFlashStrokeBolt d,int index,Material b,Material r){data=d;id=index;Root=new GameObject("StrokeV2 owned independent bolt "+index){hideFlags=HideFlags.HideAndDontSave,layer=31};Mesh=new Mesh{name="StrokeV2 owned bolt mesh",hideFlags=HideFlags.HideAndDontSave};Mesh.MarkDynamic();Mesh.vertices=vertices;var tri=new List<int>();for(int i=0;i<N-1;i++)for(int j=0;j<S;j++){int a=i*S+j,c=(i+1)*S+j,b0=i*S+(j+1)%S,d0=(i+1)*S+(j+1)%S;tri.AddRange(new[]{a,b0,d0,a,d0,c});}Mesh.triangles=tri.ToArray();black=BlackFlashStrokePreview.Renderer(Root.transform,Mesh,b,"독립 방전 어두운 심");red=BlackFlashStrokePreview.Renderer(Root.transform,Mesh,r,"독립 붉은 방전");}
  public void Sample(float age,BlackFlashStrokeProfile p,bool show){bool alive=show&&age>=data.start&&age<data.end;Root.SetActive(alive);if(!alive)return;float life=BlackFlashStrokePreview.P(age,data.start,data.end);Vector3[] path=data.points;for(int k=0;k<N;k++){float u=k/(float)(N-1),at=u*(path.Length-1);int i=Mathf.Min(path.Length-2,(int)at);Vector3 point=Vector3.Lerp(path[i],path[i+1],at-i);float snap=Mathf.Sin(Mathf.Floor(age*70)+i*17+id*13);point+=new Vector3(snap,Mathf.Cos(snap*5+i),Mathf.Sin(snap*3+i))*data.motion*Mathf.Sin(u*Mathf.PI);point+=data.travel*life;Vector3 direction=(path[i+1]-path[i]).normalized,side=Vector3.Cross(direction,Vector3.up).normalized;if(side.sqrMagnitude<.01f)side=Vector3.right;Vector3 up=Vector3.Cross(direction,side);float width=data.width*Mathf.Pow(Mathf.Max(.02f,Mathf.Sin(u*Mathf.PI)),.5f)*(1-life*.7f);for(int j=0;j<S;j++){int index=k*S+j;Vector3 n=side*Mathf.Cos(j*Mathf.PI*2/S)+up*Mathf.Sin(j*Mathf.PI*2/S);vertices[index]=point+n*width;normals[index]=n;uv[index]=new Vector2(u,j/(float)S);}}
   Mesh.vertices=vertices;Mesh.normals=normals;Mesh.uv=uv;Mesh.RecalculateBounds();block.Clear();block.SetFloat("_SourceMode",2);block.SetFloat("_Head",BlackFlashStrokePreview.P(age,data.start,data.start+data.grow));block.SetFloat("_Progress",life);block.SetFloat("_Seed",id*7+3);block.SetFloat("_Age",age);block.SetFloat("_Glow",p.independentStrength);block.SetColor("_Color",p.blackColor);block.SetColor("_Red",p.redColor);black.SetPropertyBlock(block);red.SetPropertyBlock(block);
  }
  public void Dispose(){if(Root!=null)Object.DestroyImmediate(Root);if(Mesh!=null)Object.DestroyImmediate(Mesh);}
 }
}
