using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using Object=UnityEngine.Object;
namespace JJKGame.Shibuya.EditorTools {
 public sealed class BlackFlashPairedPreview:IDisposable {
  public const string Folder="Assets/Shibuya/Editor/BlackFlashPaired3D/",ProfilePath=Folder+"BlackFlash Paired QA.asset";
  public static readonly string[] Candidates={"CONTROL · 보존된 B","PAIR · 단일 결합 파열","CLUSTER · 독립 결합 파열 5개"};
  public static readonly string[] Layers={"검정 + 붉은 외곽","검은 본체만","붉은 외곽만","가시 실루엣 마스크"};
  public readonly BlackFlashPairedProfile Settings;public readonly int Candidate;
  public readonly Mesh[] Meshes;public readonly SkinnedMeshRenderer[] Sources;public readonly Transform[] Pivots;public readonly MeshRenderer[] Renderers;
  public bool Discharge;public int Isolate=-1;
  readonly PreviewRenderUtility utility;readonly BlackFlashStrokePreview control;readonly BlackFlashRoughCompositePreview context;
  readonly GameObject root;readonly Material surface,mask,occluder,contour;readonly MaterialPropertyBlock block=new MaterialPropertyBlock();
  readonly Renderer[] stageRenderers;readonly Material[][] stageMaterials;readonly StrokeHybridBolt[] bolts;
  readonly Material boltBlack,boltRed;readonly BlackFlashStrokeProfile boltSettings;
  RenderTexture sceneRT,maskRT,outputRT;bool disposed;
  public BlackFlashPairedPreview(BlackFlashPairedProfile p,int candidate){
   if(p==null||p.control==null)throw new InvalidOperationException("QA 설정과 원본 B 참조가 필요합니다.");
   Settings=Object.Instantiate(p);Settings.hideFlags=HideFlags.HideAndDontSave;Settings.ValidateValues();Candidate=candidate;Discharge=p.discharge;
   try{
    if(candidate==0){control=new BlackFlashStrokePreview(p.control,1);return;}
    if(p.model==null||p.surfaceShader==null||p.contourShader==null||p.pairs.Length!=5)throw new InvalidOperationException("모델·셰이더·결합 파열 5개 참조를 확인해 주세요.");
    utility=new PreviewRenderUtility();surface=Mat(p.surfaceShader,"Paired owned surface");surface.SetColor("_Color",p.blackColor);mask=Mat(p.surfaceShader,"Paired owned visible mask");mask.SetFloat("_Mask",1);occluder=Mat(p.surfaceShader,"Paired owned mask occluder");occluder.SetColor("_Color",Color.black);contour=Mat(p.contourShader,"Paired owned contour");
    root=Object.Instantiate(p.model);root.hideFlags=HideFlags.HideAndDontSave;root.name="Paired owned root";root.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);root.transform.localScale=Vector3.one*Settings.size;utility.AddSingleGO(root);
    Sources=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderBy(x=>x.name,StringComparer.Ordinal).ToArray();if(Sources.Length!=5)throw new InvalidOperationException("독립 입체 파열 모델 5개가 필요합니다.");
    Meshes=new Mesh[5];Pivots=new Transform[5];Renderers=new MeshRenderer[5];
    for(int i=0;i<5;i++){var s=Sources[i];s.enabled=false;var pivot=new GameObject("Paired owned pivot "+i){hideFlags=HideFlags.HideAndDontSave};pivot.transform.SetParent(root.transform,false);s.transform.SetParent(pivot.transform,true);Pivots[i]=pivot.transform;Meshes[i]=new Mesh{name="Paired owned sampled surface",hideFlags=HideFlags.HideAndDontSave};Meshes[i].MarkDynamic();Renderers[i]=BlackFlashStrokePreview.Renderer(s.transform,Meshes[i],surface,"결합 파열 "+i);}
    foreach(var t in root.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;
    context=new BlackFlashRoughCompositePreview(p.control.control.reference.context,0);utility.AddSingleGO(context.StageRoot);stageRenderers=context.StageRoot.GetComponentsInChildren<Renderer>(true);stageMaterials=stageRenderers.Select(x=>x.sharedMaterials).ToArray();
    // Optional adjunct reuses existing bolt logic, never replaces the paired contour.
    boltSettings=Object.Instantiate(p.control);boltSettings.hideFlags=HideFlags.HideAndDontSave;boltSettings.independentStrength=Settings.dischargeStrength;
    boltBlack=Mat(p.control.blackShader,"Paired owned optional bolt black");boltRed=Mat(p.control.redShader,"Paired owned optional bolt red");bolts=new StrokeHybridBolt[2];for(int i=0;i<2;i++){bolts[i]=new StrokeHybridBolt(boltSettings.bolts[i],i,boltBlack,boltRed);utility.AddSingleGO(bolts[i].Root);bolts[i].Root.transform.localScale=Vector3.one*Settings.size;}
    utility.camera.cullingMask=1<<31;utility.camera.clearFlags=CameraClearFlags.SolidColor;utility.camera.nearClipPlane=.05f;utility.camera.farClipPlane=100;utility.camera.allowHDR=true;Sample(0);
   }catch{Dispose();throw;}
  }
  static Material Mat(Shader s,string n)=>new Material(s){name=n,hideFlags=HideFlags.HideAndDontSave};
  public static float Progress(float age,float a,float b)=>Mathf.Clamp01((age-a)/Mathf.Max(.00001f,b-a));
  public void Sample(float age){if(disposed)throw new ObjectDisposedException(nameof(BlackFlashPairedPreview));if(Candidate==0){control.Sample(age);return;}
   for(int i=0;i<5;i++){var t=Settings.pairs[i];bool alive=float.IsFinite(age)&&age>=t.start&&age<t.end&&(Candidate!=1||i==0)&&(Isolate<0||i==Isolate);Pivots[i].gameObject.SetActive(alive);if(!alive)continue;
    float birth=1-Mathf.Pow(1-Progress(age,t.start,t.peak),3),tear=Progress(age,t.tear,t.end),move=Progress(age,t.peak,t.end);
    var s=Sources[i];s.SetBlendShapeWeight(BlackFlashBurst3DPreview.ShapeIndex(s.sharedMesh,"Peak"),birth*(1-tear)*100);s.SetBlendShapeWeight(BlackFlashBurst3DPreview.ShapeIndex(s.sharedMesh,"Tear"),birth*tear*100);s.BakeMesh(Meshes[i]);
    Pivots[i].localScale=t.scale;Pivots[i].localPosition=t.travel*move;Pivots[i].localRotation=Quaternion.Euler(t.turn*move);
    block.Clear();block.SetFloat("_PairId",(i+1)/6f);block.SetFloat("_Erode",Progress(age,t.erode,t.end));block.SetFloat("_Tear",tear*Settings.tearStrength);block.SetFloat("_Seed",i*7+1);Renderers[i].SetPropertyBlock(block);
   }
   for(int i=0;i<bolts.Length;i++)bolts[i].Sample(age,boltSettings,Discharge);
  }
  void Buffers(int w,int h){if(outputRT!=null&&outputRT.width==w&&outputRT.height==h)return;ReleaseBuffers();sceneRT=RT(w,h,"Paired owned scene");maskRT=RT(w,h,"Paired owned mask");outputRT=RT(w,h,"Paired owned output");}
  static RenderTexture RT(int w,int h,string name){var r=new RenderTexture(w,h,0,RenderTextureFormat.ARGBHalf){name=name,hideFlags=HideFlags.HideAndDontSave,filterMode=FilterMode.Bilinear};r.Create();return r;}
  Texture Raw(Rect rect){utility.BeginPreview(rect,GUIStyle.none);try{utility.Render(true);}catch{utility.EndPreview();throw;}return utility.EndPreview();}
  public Texture Render(Rect rect,float age,float yaw,float pitch,int layer=0,int stage=0){
   if(Candidate==0)return control.Render(rect,age,yaw,pitch,Mathf.Min(layer,2),stage);
   var previousActive=RenderTexture.active;try{
   Sample(age);Buffers(Mathf.Clamp((int)rect.width,32,2048),Mathf.Clamp((int)rect.height,32,2048));rect=new Rect(0,0,outputRT.width,outputRT.height);
   var old=Settings.control.control.reference;Vector3 focus=stage==0?Vector3.zero:Vector3.up*old.context.stageFocusHeight;float distance=stage==0?old.oldEM.control.source.cameraDistance:old.context.stageDistance;
   var camera=utility.camera;camera.backgroundColor=stage==0?old.oldEM.control.source.background:new Color(.24f,.30f,.37f);camera.fieldOfView=stage==0?old.oldEM.control.source.fieldOfView:old.context.stageFieldOfView;camera.transform.position=focus+Quaternion.Euler(pitch,yaw,0)*(Vector3.back*distance);camera.transform.LookAt(focus);context.StageRoot.SetActive(stage!=0);
   foreach(var r in Renderers)r.sharedMaterial=surface;surface.SetColor("_Color",Settings.blackColor);Graphics.Blit(Raw(rect),sceneRT);
   // Second pass has the same baked vertices, camera, depth and clip parameters.
   // Only visible black fragments become white; stage proxies remain depth occluders.
   try{camera.backgroundColor=Color.black;foreach(var r in Renderers)r.sharedMaterial=mask;for(int i=0;i<bolts.Length;i++)bolts[i].Root.SetActive(false);
    for(int i=0;i<stageRenderers.Length;i++)stageRenderers[i].sharedMaterials=Enumerable.Repeat(occluder,stageMaterials[i].Length).ToArray();Graphics.Blit(Raw(rect),maskRT);
   }finally{for(int i=0;i<stageRenderers.Length;i++)stageRenderers[i].sharedMaterials=stageMaterials[i];foreach(var r in Renderers)r.sharedMaterial=surface;}
   contour.SetTexture("_Scene",sceneRT);contour.SetColor("_Red",Settings.redColor);contour.SetFloat("_Width",Settings.rimWidth*outputRT.height/480f);contour.SetFloat("_Brightness",Settings.rimBrightness);contour.SetFloat("_Irregular",Settings.rimIrregularity);contour.SetFloat("_Overlap",Settings.overlapRim);contour.SetFloat("_Age",age);contour.SetFloat("_Layer",layer);Graphics.Blit(maskRT,outputRT,contour);return outputRT;
   }finally{RenderTexture.active=previousActive;}
  }
  public Texture2D Capture(float age,float yaw=0,float pitch=18.435f,int layer=0,int stage=0,int size=480){var src=Render(new Rect(0,0,size,size),age,yaw,pitch,layer,stage);var rt=RenderTexture.GetTemporary(size,size,0,RenderTextureFormat.ARGB32);var prev=RenderTexture.active;try{Graphics.Blit(src,rt);RenderTexture.active=rt;var t=new Texture2D(size,size,TextureFormat.RGBA32,false);t.ReadPixels(new Rect(0,0,size,size),0,0);t.Apply();return t;}finally{RenderTexture.active=prev;RenderTexture.ReleaseTemporary(rt);}}
  void ReleaseBuffers(){foreach(var t in new[]{sceneRT,maskRT,outputRT})if(t!=null){if(RenderTexture.active==t)RenderTexture.active=null;t.Release();Object.DestroyImmediate(t);}sceneRT=maskRT=outputRT=null;}
  public void Dispose(){if(disposed)return;disposed=true;control?.Dispose();context?.Dispose();if(root!=null)Object.DestroyImmediate(root);if(Meshes!=null)foreach(var m in Meshes)if(m!=null)Object.DestroyImmediate(m);if(bolts!=null)foreach(var b in bolts)b?.Dispose();foreach(var m in new[]{surface,mask,occluder,contour,boltBlack,boltRed})if(m!=null)Object.DestroyImmediate(m);if(boltSettings!=null)Object.DestroyImmediate(boltSettings);if(Settings!=null)Object.DestroyImmediate(Settings);ReleaseBuffers();utility?.Cleanup();}
 }
}
