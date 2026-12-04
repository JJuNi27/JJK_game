using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using Object=UnityEngine.Object;
namespace JJKGame.Shibuya.EditorTools {
 public sealed class BlackFlashPairedV3Preview:IDisposable {
  public const string Folder="Assets/Shibuya/Editor/BlackFlashPairedV3/",ProfilePath=Folder+"BlackFlash Paired V3 QA.asset";
  public static readonly string[] Names={"BASE · 보존된 V2 D","A · 배치만","R · 붉은 에너지만","T · 시간만","ART · 세 개선 결합"};
  public readonly int Candidate;public readonly BlackFlashPairedV3Profile Settings;public readonly BlackFlashPairedPolishPreview Engine;
  readonly BlackFlashPairedPolishProfile config;readonly BlackFlashPairedProfile timedSource;readonly PreviewRenderUtility modelHost;readonly GameObject placedModel;readonly Material energy;
  RenderTexture sceneRT,rimRT,priorRT,outputRT;bool disposed;
  public bool UsesPlacement=>Candidate==1||Candidate==4;public bool UsesEnergy=>Candidate==2||Candidate==4;public bool UsesTiming=>Candidate==3||Candidate==4;
  public BlackFlashPairedV3Preview(BlackFlashPairedV3Profile p,int candidate){
   if(p==null||p.baseline==null||p.energyShader==null||p.placements.Length!=5||p.timing.Length!=5)throw new InvalidOperationException("V2 대조·셰이더·획별 설정 5개가 필요합니다.");
   Candidate=candidate;Settings=Object.Instantiate(p);Settings.hideFlags=HideFlags.HideAndDontSave;Settings.ValidateValues();config=Object.Instantiate(p.baseline);config.hideFlags=HideFlags.HideAndDontSave;timedSource=Object.Instantiate(p.baseline.source);timedSource.hideFlags=HideFlags.HideAndDontSave;config.source=timedSource;
   try{
    if(UsesPlacement){modelHost=new PreviewRenderUtility();placedModel=Object.Instantiate(p.baseline.model);placedModel.hideFlags=HideFlags.HideAndDontSave;placedModel.name="V3 owned placement template";placedModel.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);placedModel.transform.localScale=Vector3.one;modelHost.AddSingleGO(placedModel);
     var renderers=placedModel.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderBy(x=>x.name,StringComparer.Ordinal).ToArray();if(renderers.Length!=5)throw new InvalidOperationException("모델의 파열 수가 다릅니다.");
     for(int i=0;i<5;i++){var data=Settings.placements[i];Quaternion q=Quaternion.Euler(data.rotation);var t=renderers[i].transform;t.position=q*(t.position*data.scale)+data.offset;t.rotation=q*t.rotation;t.localScale*=data.scale;var move=timedSource.pairs[i];move.travel=q*(move.travel*data.scale);var v=(q*Quaternion.Euler(move.turn)*Quaternion.Inverse(q)).eulerAngles;move.turn=new Vector3(Mathf.DeltaAngle(0,v.x),Mathf.DeltaAngle(0,v.y),Mathf.DeltaAngle(0,v.z));}
     config.model=placedModel;
    }
    if(UsesTiming){for(int i=0;i<5;i++){var t=timedSource.pairs[i];var delta=Settings.timing[i];t.tear+=delta.tearDelay;t.erode+=delta.erosionDelay;t.end+=delta.endDelay;}timedSource.ValidateValues();}
    Engine=new BlackFlashPairedPolishPreview(config,3);
    if(UsesEnergy)energy=new Material(p.energyShader){name="V3 owned red refinement",hideFlags=HideFlags.HideAndDontSave};
   }catch{Dispose();throw;}
  }
  RenderTexture Buffer(int w,int h,string name){var t=new RenderTexture(w,h,0,RenderTextureFormat.ARGBHalf){name=name,hideFlags=HideFlags.HideAndDontSave};t.Create();return t;}
  void Buffers(int w,int h){if(outputRT!=null&&outputRT.width==w&&outputRT.height==h)return;Release();sceneRT=Buffer(w,h,"V3 owned scene");rimRT=Buffer(w,h,"V3 owned exterior");priorRT=Buffer(w,h,"V3 owned previous exterior");outputRT=Buffer(w,h,"V3 owned output");}
  public Texture Render(Rect rect,float age,float yaw,float pitch,int layer=0,int stage=0){if(!UsesEnergy||layer==1||layer>=3)return Engine.Render(rect,age,yaw,pitch,layer,stage);
   var previous=RenderTexture.active;try{Buffers(Mathf.Clamp((int)rect.width,32,2048),Mathf.Clamp((int)rect.height,32,2048));rect=new Rect(0,0,outputRT.width,outputRT.height);
    if(layer!=2)Graphics.Blit(Engine.Render(rect,age,yaw,pitch,1,stage),sceneRT);
    float prior=Mathf.Max(-.001f,age-Settings.boundaryLookback);Graphics.Blit(Engine.Render(rect,prior,yaw,pitch,2,stage),priorRT);Graphics.Blit(Engine.Render(rect,age,yaw,pitch,2,stage),rimRT);
    energy.SetTexture("_Rim",rimRT);energy.SetTexture("_Prior",priorRT);energy.SetColor("_Red",config.source.redColor);energy.SetFloat("_Age",age);energy.SetFloat("_PriorAge",prior);energy.SetFloat("_LegacyG",config.source.redColor.g*config.rimBrightness);energy.SetFloat("_LegacyIrregular",config.brightnessIrregularity);
    energy.SetFloat("_Base",Settings.baseEnergy);energy.SetFloat("_BrightnessVariation",Settings.brightnessVariation);energy.SetFloat("_WidthVariation",Settings.widthVariation);energy.SetFloat("_PulseStrength",Settings.pulseStrength);energy.SetFloat("_PulseInterval",Settings.pulseInterval);energy.SetFloat("_PulseDuration",Settings.pulseDuration);energy.SetFloat("_Boundary",Settings.newBoundaryStrength);energy.SetFloat("_Layer",layer);Graphics.Blit(sceneRT,outputRT,energy);return outputRT;
   }finally{RenderTexture.active=previous;}}
  public Texture2D Capture(float age,float yaw=0,float pitch=18.435f,int layer=0,int stage=0,int size=480){var src=Render(new Rect(0,0,size,size),age,yaw,pitch,layer,stage);var tmp=RenderTexture.GetTemporary(size,size,0,RenderTextureFormat.ARGB32);var prev=RenderTexture.active;try{Graphics.Blit(src,tmp);RenderTexture.active=tmp;var t=new Texture2D(size,size,TextureFormat.RGBA32,false);t.ReadPixels(new Rect(0,0,size,size),0,0);t.Apply();return t;}finally{RenderTexture.active=prev;RenderTexture.ReleaseTemporary(tmp);}}
  void Release(){foreach(var t in new[]{sceneRT,rimRT,priorRT,outputRT})if(t!=null){if(RenderTexture.active==t)RenderTexture.active=null;t.Release();Object.DestroyImmediate(t);}sceneRT=rimRT=priorRT=outputRT=null;}
  public void Dispose(){if(disposed)return;disposed=true;Engine?.Dispose();if(energy!=null)Object.DestroyImmediate(energy);Release();if(placedModel!=null)Object.DestroyImmediate(placedModel);modelHost?.Cleanup();if(timedSource!=null)Object.DestroyImmediate(timedSource);if(config!=null)Object.DestroyImmediate(config);if(Settings!=null)Object.DestroyImmediate(Settings);}
 }
}
