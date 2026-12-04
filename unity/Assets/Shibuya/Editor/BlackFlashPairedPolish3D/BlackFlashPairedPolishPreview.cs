using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Object=UnityEngine.Object;
namespace JJKGame.Shibuya.EditorTools {
 public sealed class BlackFlashPairedPolishPreview:IDisposable {
  public const string Folder="Assets/Shibuya/Editor/BlackFlashPairedPolish3D/",ProfilePath=Folder+"BlackFlash Paired Polish QA.asset";
  public static readonly string[] Candidates={"A · 기존 CLUSTER 그대로","B · 새 형상만","C · 통합 외곽만","D · 형상+통합+과감한 찢김","E · 형상+통합 / 기존 애니메이션"};
  public static readonly string[] Layers={"검정+붉은 외곽","검정만","붉은 외곽만","가시 영역·획 식별 마스크","접합부 위치 디버그 (발광 아님)"};
  public static readonly string[] Scenes={"일반 파열","실제 파열 접촉→겹침→분리","정확히 맞닿은 두 상자 (검증용)","같은 깊이 겹침 (검증용)","깊이가 다른 투영 겹침 (검증용)","분리된 두 형상 (검증용)","앞쪽 물체에 가림 (검증용)","뒤쪽 배경에서 외곽 유지 (검증용)"};
  public readonly BlackFlashPairedPolishProfile Tuning;public readonly BlackFlashPairedProfile Settings;public readonly int Candidate;
  public readonly Mesh[] Meshes;public readonly SkinnedMeshRenderer[] Sources;public readonly Transform[] Pivots;public readonly MeshRenderer[] Renderers;
  public int Isolate=-1,DebugScene;public float SampleAge;
  readonly PreviewRenderUtility utility;readonly BlackFlashPairedPreview original;readonly BlackFlashRoughCompositePreview context;
  readonly GameObject root,fixtures;readonly Material surface,mask,occluder,cover,contour,debugContour;
  readonly MaterialPropertyBlock block=new MaterialPropertyBlock();readonly Renderer[] stageRenderers;readonly Material[][] stageMaterials,stageMaskMaterials;
  readonly MeshRenderer[] boxes=new MeshRenderer[2];readonly MeshRenderer blocker;readonly int[][][] rings;
  RenderTexture sceneRT,maskRT,outputRT;bool disposed;
  readonly List<ScriptableObject> cameraCopies=new List<ScriptableObject>();
  bool NewShape=>Candidate==1||Candidate==3||Candidate==4;bool Aggressive=>Candidate==3;
  bool Union=>Tuning.unified&&(Candidate==2||Candidate==3||Candidate==4);
  public BlackFlashPairedPolishPreview(BlackFlashPairedPolishProfile p,int candidate){
   if(p==null||p.source==null||p.model==null||p.surfaceShader==null||p.unionShader==null)throw new InvalidOperationException("대조·새 모델·새 셰이더 참조가 필요합니다.");
   Tuning=Object.Instantiate(p);Tuning.hideFlags=HideFlags.HideAndDontSave;Tuning.ValidateValues();Settings=Object.Instantiate(p.source);Settings.hideFlags=HideFlags.HideAndDontSave;Candidate=candidate;
   try{
    // Clone the complete reference path before adjusting the QA-only camera distance.
    // Never write a shared source asset through its nested profile references.
    Settings.control=Copy(Settings.control);Settings.control.control=Copy(Settings.control.control);
    Settings.control.control.reference=Copy(Settings.control.control.reference);
    var reference=Settings.control.control.reference;reference.oldEM=Copy(reference.oldEM);reference.oldEM.control=Copy(reference.oldEM.control);reference.oldEM.control.source=Copy(reference.oldEM.control.source);reference.oldEM.control.source.cameraDistance=Tuning.cameraDistance;
    if(candidate==0)original=new BlackFlashPairedPreview(Settings,2);
    utility=new PreviewRenderUtility();surface=Mat(p.surfaceShader,"Polish owned black");mask=Mat(p.surfaceShader,"Polish owned ID mask");mask.SetFloat("_Mask",1);occluder=Mat(p.surfaceShader,"Polish owned mask occluder");occluder.SetFloat("_Mask",2);occluder.SetFloat("_Fixture",1);cover=Mat(p.surfaceShader,"Polish owned cover");cover.SetFloat("_Fixture",1);cover.SetColor("_Color",new Color(.20f,.34f,.43f));
    contour=Mat(Union?p.unionShader:p.source.contourShader,"Polish owned rim");debugContour=Mat(p.unionShader,"Polish owned debug");
    root=Object.Instantiate(NewShape?p.model:p.source.model);root.name="Polish owned root";root.hideFlags=HideFlags.HideAndDontSave;root.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);root.transform.localScale=Vector3.one*Settings.size;utility.AddSingleGO(root);
    Sources=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderBy(x=>x.name,StringComparer.Ordinal).ToArray();if(Sources.Length!=5)throw new InvalidOperationException("획 5개 구성을 확인하세요.");
    Meshes=new Mesh[5];Pivots=new Transform[5];Renderers=new MeshRenderer[5];rings=new int[5][][];
    for(int i=0;i<5;i++){var s=Sources[i];s.enabled=false;var go=new GameObject("Polish owned pivot "+i){hideFlags=HideFlags.HideAndDontSave};go.transform.SetParent(root.transform,false);s.transform.SetParent(go.transform,true);Pivots[i]=go.transform;Meshes[i]=new Mesh{name="Polish owned sampled mesh",hideFlags=HideFlags.HideAndDontSave};Meshes[i].MarkDynamic();Renderers[i]=BlackFlashStrokePreview.Renderer(s.transform,Meshes[i],surface,"새 파열 "+i);rings[i]=Enumerable.Range(0,s.sharedMesh.vertexCount).GroupBy(k=>Mathf.RoundToInt(s.sharedMesh.uv[k].x*10000)).OrderBy(g=>g.Key).Select(g=>g.ToArray()).ToArray();}
    foreach(var t in root.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;
    context=new BlackFlashRoughCompositePreview(Settings.control.control.reference.context,0);utility.AddSingleGO(context.StageRoot);stageRenderers=context.StageRoot.GetComponentsInChildren<Renderer>(true);stageMaterials=stageRenderers.Select(x=>x.sharedMaterials).ToArray();stageMaskMaterials=stageMaterials.Select(x=>Enumerable.Repeat(occluder,x.Length).ToArray()).ToArray();
    fixtures=new GameObject("Polish owned union verification fixtures"){hideFlags=HideFlags.HideAndDontSave,layer=31};utility.AddSingleGO(fixtures);var cube=Resources.GetBuiltinResource<Mesh>("Cube.fbx");for(int i=0;i<2;i++)boxes[i]=BlackFlashStrokePreview.Renderer(fixtures.transform,cube,surface,"검증 형상 "+i);blocker=BlackFlashStrokePreview.Renderer(fixtures.transform,cube,cover,"검증 가림 물체");
    utility.camera.cullingMask=1<<31;utility.camera.clearFlags=CameraClearFlags.SolidColor;utility.camera.nearClipPlane=.05f;utility.camera.farClipPlane=100;utility.camera.allowHDR=true;Sample(0);
   }catch{Dispose();throw;}
  }
  static Material Mat(Shader s,string name)=>new Material(s){name=name,hideFlags=HideFlags.HideAndDontSave};
  T Copy<T>(T value)where T:ScriptableObject{var x=Object.Instantiate(value);x.hideFlags=HideFlags.HideAndDontSave;cameraCopies.Add(x);return x;}
  static float P(float age,float start,float end)=>BlackFlashPairedPreview.Progress(age,start,end);
  static int Shape(Mesh m,string name){for(int i=0;i<m.blendShapeCount;i++)if(m.GetBlendShapeName(i)==name||m.GetBlendShapeName(i).EndsWith("."+name,StringComparison.Ordinal))return i;throw new InvalidOperationException("Missing shape "+name);}
  void Values(int id,float erosion,float tear,bool fixture){block.Clear();block.SetFloat("_PairId",(id+1)/6f);block.SetFloat("_Seed",id*7+1);block.SetFloat("_Erode",erosion);block.SetFloat("_Tear",tear);block.SetFloat("_Aggressive",Aggressive?Tuning.separation:0);block.SetFloat("_Fixture",fixture?1:0);block.SetFloat("_TipSplit",NewShape?Tuning.tipSplit:1);}
  public void Sample(float age){if(disposed)throw new ObjectDisposedException(nameof(BlackFlashPairedPolishPreview));SampleAge=age;float a=DebugScene==1?.055f:age;
   root.SetActive(DebugScene<2);fixtures.SetActive(DebugScene>=2);
   for(int i=0;i<5;i++){
    var t=Settings.pairs[i];float end=t.end+(Aggressive?i*Tuning.endStagger:0),peak=t.start+(t.peak-t.start)/(Aggressive?Tuning.birthSpeed:1),tearStart=Aggressive?Mathf.Max(peak,t.tear-Tuning.tearAdvance):t.tear;
    bool alive=float.IsFinite(a)&&a>=t.start&&a<end&&(Isolate<0||i==Isolate)&&(DebugScene!=1||i<2);Pivots[i].gameObject.SetActive(alive);if(!alive)continue;
    float birth=1-Mathf.Pow(1-P(a,t.start,peak),3),tear=P(a,tearStart,end),move=P(a,peak,end);var s=Sources[i];
    for(int k=0;k<s.sharedMesh.blendShapeCount;k++)s.SetBlendShapeWeight(k,0);s.SetBlendShapeWeight(Shape(s.sharedMesh,"Peak"),birth*(1-tear)*100);
    float violent=Aggressive?Mathf.Clamp01(Tuning.separation):0;s.SetBlendShapeWeight(Shape(s.sharedMesh,"Tear"),birth*tear*(1-violent)*100);if(Aggressive)s.SetBlendShapeWeight(Shape(s.sharedMesh,"ViolentTear"),birth*tear*violent*100);s.BakeMesh(Meshes[i]);
    if(NewShape){var verts=Meshes[i].vertices;Vector3 origin=Vector3.zero;foreach(int k in rings[i][0])origin+=verts[k];origin/=rings[i][0].Length;var uv=s.sharedMesh.uv;
     foreach(var group in rings[i]){Vector3 center=Vector3.zero;foreach(int k in group)center+=verts[k];center/=group.Length;float u=uv[group[0]].x;float tail=Aggressive?Mathf.Lerp(1,.15f,P(a,t.erode,end)*Mathf.SmoothStep(.18f,1,u)):1;
      Vector3 target=origin+(center-origin)*Tuning.length*(Aggressive?Mathf.Lerp(1,Tuning.expansion,move):1);target.z*=Tuning.depth;float rootWidth=Mathf.Lerp(Tuning.rootThickness,1,Mathf.SmoothStep(0,.40f,u));foreach(int k in group){var cross=(verts[k]-center)*Tuning.width*rootWidth*tail;cross.z*=Tuning.depth;verts[k]=target+cross;}}
     Meshes[i].vertices=verts;Meshes[i].RecalculateNormals();Meshes[i].RecalculateBounds();}
    Pivots[i].localScale=t.scale;Pivots[i].localPosition=t.travel*move*(Aggressive?1.65f:1);Pivots[i].localRotation=Quaternion.Euler(t.turn*move*(Aggressive?1.65f:1));
    if(DebugScene==1){float shift=Mathf.Abs(Mathf.Cos(age*Mathf.PI*2))*1.6f;Pivots[0].localPosition=new Vector3(-shift,0,0);Pivots[1].localPosition=new Vector3(shift,0,0);}
    Values(i,P(a,t.erode,end)*(Aggressive?Tuning.erosionSpeed:1),tear*Settings.tearStrength,false);Renderers[i].SetPropertyBlock(block);
   }
   if(DebugScene>=2){float x=DebugScene==2?.5f:DebugScene==5?.9f:.25f;for(int i=0;i<2;i++){boxes[i].gameObject.SetActive(Isolate<0||Isolate==i);boxes[i].transform.localScale=Vector3.one;boxes[i].transform.localPosition=new Vector3(i==0?-x:x,0,DebugScene==4?(i==0?-.8f:.8f):0);Values(i,0,0,true);boxes[i].SetPropertyBlock(block);}blocker.gameObject.SetActive(DebugScene>=6);blocker.transform.localPosition=new Vector3(0,0,DebugScene==7?1.7f:-1.7f);blocker.transform.localScale=new Vector3(.65f,2,.2f);}
  }
  RenderTexture Buffer(int w,int h,string name){var t=new RenderTexture(w,h,0,RenderTextureFormat.ARGBHalf){name=name,hideFlags=HideFlags.HideAndDontSave,filterMode=FilterMode.Bilinear};t.Create();return t;}
  void Buffers(int w,int h){if(outputRT!=null&&outputRT.width==w&&outputRT.height==h)return;Release();sceneRT=Buffer(w,h,"Polish owned scene");maskRT=Buffer(w,h,"Polish owned mask");outputRT=Buffer(w,h,"Polish owned output");}
  Texture Raw(Rect rect){utility.BeginPreview(rect,GUIStyle.none);try{utility.Render(true);}catch{utility.EndPreview();throw;}return utility.EndPreview();}
  void SetMaterial(Material mat){foreach(var r in Renderers)r.sharedMaterial=mat;foreach(var r in boxes)r.sharedMaterial=mat;}
  public Texture Render(Rect rect,float age,float yaw,float pitch,int layer=0,int stage=0){
   if(Candidate==0&&DebugScene==0&&layer<4){original.Isolate=Isolate;return original.Render(rect,age,yaw,pitch,layer,stage);}
   var previous=RenderTexture.active;try{Sample(age);Buffers(Mathf.Clamp((int)rect.width,32,2048),Mathf.Clamp((int)rect.height,32,2048));rect=new Rect(0,0,outputRT.width,outputRT.height);var old=Settings.control.control.reference;
    var cam=utility.camera;Vector3 focus=stage==0?Vector3.zero:Vector3.up*old.context.stageFocusHeight;float distance=stage==0?old.oldEM.control.source.cameraDistance:old.context.stageDistance;cam.fieldOfView=stage==0?old.oldEM.control.source.fieldOfView:old.context.stageFieldOfView;cam.transform.position=focus+Quaternion.Euler(pitch,yaw,0)*Vector3.back*distance;cam.transform.LookAt(focus);cam.backgroundColor=stage==0?old.oldEM.control.source.background:new Color(.24f,.30f,.37f);context.StageRoot.SetActive(stage!=0);
    surface.SetColor("_Color",Settings.blackColor);SetMaterial(surface);blocker.sharedMaterial=cover;Graphics.Blit(Raw(rect),sceneRT);
    try{cam.backgroundColor=new Color(0,0,0,0);SetMaterial(mask);for(int i=0;i<stageRenderers.Length;i++)stageRenderers[i].sharedMaterials=stageMaskMaterials[i];blocker.sharedMaterial=occluder;Graphics.Blit(Raw(rect),maskRT);}finally{SetMaterial(surface);for(int i=0;i<stageRenderers.Length;i++)stageRenderers[i].sharedMaterials=stageMaterials[i];blocker.sharedMaterial=cover;}
    var c=layer==4?debugContour:contour;c.SetTexture("_Scene",sceneRT);c.SetColor("_Red",Settings.redColor);c.SetFloat("_Width",Tuning.rimWidth*outputRT.height/480f);c.SetFloat("_Brightness",Tuning.rimBrightness);c.SetFloat("_Irregular",Tuning.widthIrregularity);c.SetFloat("_WidthIrregular",Tuning.widthIrregularity);c.SetFloat("_BrightnessIrregular",Tuning.brightnessIrregularity);c.SetFloat("_Overlap",Settings.overlapRim);c.SetFloat("_Tolerance",Tuning.unionTolerance);c.SetFloat("_Age",age);c.SetFloat("_Layer",layer);Graphics.Blit(maskRT,outputRT,c);return outputRT;
   }finally{RenderTexture.active=previous;}
  }
  public Texture2D Capture(float age,float yaw=0,float pitch=18.435f,int layer=0,int stage=0,int size=480){var src=Render(new Rect(0,0,size,size),age,yaw,pitch,layer,stage);var tmp=RenderTexture.GetTemporary(size,size,0,RenderTextureFormat.ARGB32);var prev=RenderTexture.active;try{Graphics.Blit(src,tmp);RenderTexture.active=tmp;var t=new Texture2D(size,size,TextureFormat.RGBA32,false);t.ReadPixels(new Rect(0,0,size,size),0,0);t.Apply();return t;}finally{RenderTexture.active=prev;RenderTexture.ReleaseTemporary(tmp);}}
  void Release(){foreach(var t in new[]{sceneRT,maskRT,outputRT})if(t!=null){if(RenderTexture.active==t)RenderTexture.active=null;t.Release();Object.DestroyImmediate(t);}sceneRT=maskRT=outputRT=null;}
  public void Dispose(){if(disposed)return;disposed=true;original?.Dispose();context?.Dispose();if(root!=null)Object.DestroyImmediate(root);if(fixtures!=null)Object.DestroyImmediate(fixtures);if(Meshes!=null)foreach(var m in Meshes)if(m!=null)Object.DestroyImmediate(m);foreach(var m in new[]{surface,mask,occluder,cover,contour,debugContour})if(m!=null)Object.DestroyImmediate(m);Release();if(Settings!=null)Object.DestroyImmediate(Settings);if(Tuning!=null)Object.DestroyImmediate(Tuning);foreach(var x in cameraCopies)if(x!=null)Object.DestroyImmediate(x);utility?.Cleanup();}
 }
}
