using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Object=UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools {
    public sealed class BlackFlashCohesionPreview:IDisposable {
        public const string Folder="Assets/Shibuya/Editor/BlackFlashL7Cohesion/",ProfilePath=Folder+"BlackFlash Cohesion QA.asset";
        public const int MotionCandidate = 6;
        public static readonly string[] Names={"BASE · G + P-CT","CURRENT-DEPTH · 보존 원본","CONNECT · 연결성만","CORE · 중심 밀도만","CORE-CONNECT · 두 개선 결합","CORE-CONNECT-DYNAMIC · 시차·연결 방출·재점화","L7 MOTION-REFINED"};
        public readonly BlackFlashCohesionProfile Settings;
        public readonly BlackFlashCrackleProfile LongSettings;
        public readonly int Candidate;
        public bool Main=true,Pressure=true,Core=true,Connected=true,Independent=true,Outgoing=true;
        public bool ContactLight, Haze;
        public int Fixture;
        public bool Repairs=>Candidate==2||Candidate>=4;
        public bool AddsCore=>Candidate>=3;
        public bool Dynamic=>Candidate==5;
        public readonly CohesionPart[] Parts;
        public readonly MeshRenderer[] Renderers;
        public BlackFlashSpatialGlowPreview G=>source.G;
        public Camera Camera=>utility.camera;
        public RenderTexture Mask=>maskRT;
        readonly BlackFlashCracklePreview source;
        readonly PreviewRenderUtility utility;
        readonly GameObject root;
        readonly MeshRenderer[] main=new MeshRenderer[5],fixtures=new MeshRenderer[3];
        readonly Material legacy,strict,occluder,compose;
        readonly MaterialPropertyBlock block=new MaterialPropertyBlock();
        readonly bool[] originalEnabled;
        readonly CrackleTrack[] coreTracks;
        readonly bool[] visibleParts;
        readonly BlackFlashMotionProfile motionProfile;
        readonly BlackFlashMotionMesh[] motionMeshes = Array.Empty<BlackFlashMotionMesh>();
        readonly MeshRenderer[] motionRenderers = Array.Empty<MeshRenderer>();
        BlackFlashMotionAccents accents;
        internal IReadOnlyList<BlackFlashMotionMesh> MotionMeshes => motionMeshes;
        internal IReadOnlyList<MeshRenderer> MotionRenderers => motionRenderers;
        BlackFlashRoughCompositePreview context;
        RenderTexture maskRT,outputRT;
        bool prepared,disposed;
        public BlackFlashCohesionPreview(BlackFlashCohesionProfile p,int candidate,BlackFlashMotionProfile motion=null){
            if(p==null||p.current==null||p.connectedMask==null||p.cores==null||p.cores.Any(c=>c==null||c.knots==null||c.knots.Length<3))throw new ArgumentException("보존 기준·중심부 설계·셰이더가 필요합니다.");
            Candidate=Mathf.Clamp(candidate,0,MotionCandidate);
            motionProfile=motion;
            if(Candidate==MotionCandidate&&motionProfile==null)
                throw new ArgumentException("MOTION-REFINED 설정을 선택하세요.",nameof(motion));
            Settings=Object.Instantiate(p);Settings.hideFlags=HideFlags.HideAndDontSave;Settings.ValidateValues();
            LongSettings=Object.Instantiate(p.current);LongSettings.hideFlags=HideFlags.HideAndDontSave;originalEnabled=LongSettings.tracks.Select(t=>t.enabled).ToArray();
            if(Dynamic)for(int i=0;i<LongSettings.tracks.Length;i++){float shift=(i%3-1)*Settings.dynamicStagger;var t=LongSettings.tracks[i];t.start+=shift;t.holdUntil+=shift;t.reformUntil+=shift;t.cutAt+=shift;t.end+=shift;}
            try{
                source=new BlackFlashCracklePreview(p.current,3);source.Settings.inspectionMargin=Settings.inspectionMargin;
                utility=new PreviewRenderUtility();utility.camera.cullingMask=1<<31;utility.camera.allowHDR=true;utility.camera.clearFlags=CameraClearFlags.SolidColor;utility.camera.backgroundColor=Color.clear;utility.camera.nearClipPlane=.05f;utility.camera.farClipPlane=100;
                root=new GameObject("Cohesion owned preview"){hideFlags=HideFlags.HideAndDontSave,layer=31};utility.AddSingleGO(root);
                legacy=Mat(p.current.maskShader,"legacy mask");legacy.SetFloat("_Mask",1);strict=Mat(p.connectedMask,"connected mask");strict.SetFloat("_Mask",1);occluder=Mat(p.connectedMask,"foreground depth");occluder.SetFloat("_Mask",2);occluder.SetFloat("_Fixture",1);compose=Mat(p.compositeShader,"shared rim glow");
                var parts=new List<CohesionPart>();var renderers=new List<MeshRenderer>();
                if(Candidate==MotionCandidate)
                {
                    var strokes=motionProfile.strokes.Where(s=>s?.knots!=null&&s.knots.Length>=2&&s.knots.All(k=>k!=null)).ToArray();
                    motionMeshes=new BlackFlashMotionMesh[strokes.Length];
                    motionRenderers=new MeshRenderer[strokes.Length];
                    for(int i=0;i<strokes.Length;i++)
                    {
                        motionMeshes[i]=new BlackFlashMotionMesh(strokes[i],i);
                        motionRenderers[i]=Renderer(motionMeshes[i].Mesh,strict,"motion "+i);
                    }
                }
                else
                {
                    for(int i=0;i<LongSettings.tracks.Length;i++)for(int k=0;k<2;k++){var f=new CohesionPart(LongSettings.tracks[i],i,k,false);parts.Add(f);renderers.Add(Renderer(f.fragment.Mesh,Repairs?strict:legacy,"long "+i+"/"+k));}
                    coreTracks=Settings.cores.Select((c,i)=>CoreTrack(c,i)).ToArray();for(int i=0;i<coreTracks.Length;i++)for(int k=0;k<2;k++){var f=new CohesionPart(coreTracks[i],i,k,true);parts.Add(f);renderers.Add(Renderer(f.fragment.Mesh,strict,"core "+i+"/"+k));}
                }
                Parts=parts.ToArray();Renderers=renderers.ToArray();visibleParts=new bool[Parts.Length];
                for(int i=0;i<3;i++)fixtures[i]=Renderer(Resources.GetBuiltinResource<Mesh>("Cube.fbx"),strict,"fixture "+i);
            }catch{Dispose();throw;}
        }
        CohesionRole Role(int i)=>Settings.longRoles!=null&&i<Settings.longRoles.Length?Settings.longRoles[i]:CohesionRole.Independent;
        CrackleTrack CoreTrack(CohesionCore c,int i){float shift=Dynamic?i*Settings.dynamicStagger*.5f:0;return new CrackleTrack{role=c.role,enabled=c.enabled,start=c.start+shift,rise=c.rise,holdUntil=c.holdUntil+shift,reformUntil=c.reformUntil+shift,cutAt=c.end+1,end=c.end+shift,cutIndex=Mathf.Clamp(c.knots.Length/2,1,c.knots.Length-2),thickness=c.thickness,breakTravel=Vector3.zero,knots=c.knots.Select(k=>new CrackleKnot{initial=CorePosition(k.initial),reformed=CorePosition(k.reformed),width=k.width*Settings.coreWidth,roll=k.roll}).ToArray()};}
        Vector3 CorePosition(Vector3 v){var xy=Vector2.ClampMagnitude(new Vector2(v.x,v.y),Settings.coreRadius);return new Vector3(xy.x,xy.y,v.z*Settings.coreDepth);}
        Material Mat(Shader shader,string name)=>new Material(shader){name="Cohesion owned "+name,hideFlags=HideFlags.HideAndDontSave};
        MeshRenderer Renderer(Mesh m,Material material,string name){var r=BlackFlashStrokePreview.Renderer(root.transform,m,material,"Cohesion owned "+name);r.gameObject.layer=31;return r;}
        void Prepare(){if(prepared)return;source.Main=Main;source.Pressure=Pressure;source.L7=false;source.Render(new Rect(0,0,64,64),0,0,18.435f);for(int i=0;i<5;i++)main[i]=Renderer(G.Strokes[i].GetComponent<MeshFilter>().sharedMesh,legacy,"G depth "+i);prepared=true;}
        Texture Base(Rect r,float age,float yaw,float pitch,int stage,bool current){Prepare();source.Main=Main;source.Pressure=Pressure;source.L7=current;for(int i=0;i<source.Settings.tracks.Length;i++)source.Settings.tracks[i].enabled=originalEnabled[i]&&Outgoing&&(Role(i)==CohesionRole.Connected?Connected:Independent);return source.Render(r,age,yaw,pitch,stage);}
        Vector3 LongRoot(int i,float age){var t=LongSettings.tracks[i];float morph=Mathf.SmoothStep(0,1,Mathf.InverseLerp(t.holdUntil,t.reformUntil,age));var v=Vector3.Lerp(t.knots[0].initial,t.knots[0].reformed,morph);v.z+=(t.depthLane+t.depthTravel*LongSettings.depthMotion.Evaluate(Mathf.InverseLerp(t.start,t.end,age)))*LongSettings.depthStrength;return v;}
        public void Sample(float age){Prepare();for(int i=0;i<5;i++){var src=G.Strokes[i];var dst=main[i];dst.gameObject.SetActive(Fixture==0&&Main&&src.gameObject.activeSelf);dst.transform.SetPositionAndRotation(src.transform.position,src.transform.rotation);dst.transform.localScale=src.transform.lossyScale;src.GetPropertyBlock(block);block.SetFloat("_Mask",1);block.SetFloat("_SetId",1f/8);block.SetFloat("_New",0);dst.SetPropertyBlock(block);}
            int activeCore=0;for(int i=0;i<Parts.Length;i++){var f=Parts[i];if(f.core){int parent=Settings.cores[f.index].parentLong;if(parent>=0&&parent<LongSettings.tracks.Length){var end=f.data.knots[f.data.knots.Length-1];end.initial=end.reformed=LongRoot(parent,age);}}
                f.Sample(age,LongSettings,Settings,f.core||Repairs,Dynamic,f.core?CohesionRole.Connected:Role(f.index));bool visible=f.fragment.Alive&&(f.core?AddsCore&&Core&&(Settings.cores[f.index].parentLong>=0?Connected:Independent):Outgoing&&(Role(f.index)==CohesionRole.Connected?Connected:Independent));if(f.core&&f.part==0&&visible)activeCore++;if(f.core&&activeCore>Settings.maxActiveCore)visible=false;visibleParts[i]=visible;
                float fadeStart=f.data.end-LongSettings.fadeDuration;if(f.core){int parent=Settings.cores[f.index].parentLong;if(parent>=0&&parent<LongSettings.tracks.Length)fadeStart=Mathf.Min(f.data.end-.002f,Mathf.Max(fadeStart,LongSettings.tracks[parent].end));}
                var r=Renderers[i];r.gameObject.SetActive(Fixture==0&&Candidate>=2&&visible);r.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);block.Clear();block.SetFloat("_Mask",1);block.SetFloat("_SetId",2f/8);block.SetFloat("_New",1);float code=f.core?LongSettings.tracks.Length+f.index+1:f.index+1;block.SetFloat("_Track",f.core&&Settings.cores[f.index].parentLong>=0?-code:code);block.SetFloat("_Seed",LongSettings.seed+f.index*13);block.SetFloat("_Fade",Mathf.InverseLerp(fadeStart,f.data.end,age));r.SetPropertyBlock(block);
            }
            SampleMotion(age);
            Fixtures();
        }
        void SampleMotion(float age)
        {
            foreach(var part in motionMeshes)
            {
                var role=part.Stroke;
                var renderer=motionRenderers[part.Index];
                bool visible=(Fixture==0||Fixture==6)&&(role.core?Core:Outgoing)&&(role.anchored?Connected:Independent);
                visible=visible&&part.Sample(age,motionProfile,LongSettings.seed);
                renderer.gameObject.SetActive(visible);
                if(!visible)continue;
                block.Clear();
                block.SetFloat("_Mask",1);
                block.SetFloat("_SetId",2f/8);
                block.SetFloat("_New",1);
                block.SetFloat("_Track",(role.anchored?-1:1)*(part.Index+1));
                block.SetFloat("_Fade",part.Fade);
                renderer.SetPropertyBlock(block);
            }
        }
        void Fixtures(){for(int i=0;i<3;i++)fixtures[i].gameObject.SetActive(Fixture>0&&(Fixture==5||i<2));if(Fixture==0)return;for(int i=0;i<3;i++){var r=fixtures[i];r.sharedMaterial=strict;r.transform.rotation=Quaternion.identity;r.transform.position=new Vector3(i==0?-.35f:.35f,0,0);r.transform.localScale=new Vector3(1,1.5f,.25f);int id=2;if(Fixture==2||Fixture==3){bool front=i==0;r.transform.position=new Vector3(front?-.17f:0,0,front?-1:1);r.transform.localScale=front?new Vector3(.8f,1.4f,.25f):new Vector3(2.2f,2.2f,.25f);id=(Fixture==2?front:!front)?1:2;}if(Fixture==4||Fixture==5){r.transform.position=new Vector3((i-1)*.17f,0,(i-1)*.025f);r.transform.rotation=Quaternion.Euler(0,0,i*53);r.transform.localScale=new Vector3(.45f,2,.15f);id=i==0?1:2;}block.Clear();block.SetFloat("_Fixture",1);block.SetFloat("_Mask",1);block.SetFloat("_SetId",id/8f);r.SetPropertyBlock(block);}
            if(Fixture==6){for(int i=0;i<2;i++)fixtures[i].gameObject.SetActive(false);fixtures[2].gameObject.SetActive(true);fixtures[2].sharedMaterial=occluder;fixtures[2].transform.position=new Vector3(0,0,-5);fixtures[2].transform.localScale=new Vector3(30,30,.1f);fixtures[2].SetPropertyBlock(null);for(int i=0;i<Parts.Length;i++)Renderers[i].gameObject.SetActive(visibleParts[i]&&Candidate>=2);}}
        void Context(int stage){if(stage!=0&&context==null){context=new BlackFlashRoughCompositePreview(Settings.current.baseline.source.raysPreset.legacy,0);utility.AddSingleGO(context.StageRoot);foreach(var r in context.StageRoot.GetComponentsInChildren<Renderer>(true)){r.sharedMaterials=Enumerable.Repeat(occluder,r.sharedMaterials.Length).ToArray();r.SetPropertyBlock(null);}}if(context!=null){context.Sample(0,2,stage!=0&&Fixture==0?1:0);context.StageRoot.SetActive(stage!=0&&Fixture==0);}}
        RenderTexture Buffer(int w,int h,string name,RenderTextureFormat format){var r=new RenderTexture(w,h,0,format){name="Cohesion owned "+name,hideFlags=HideFlags.HideAndDontSave,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};r.Create();return r;}
        void Buffers(Rect rect){int w=Mathf.Clamp((int)rect.width,32,1600),h=Mathf.Clamp((int)rect.height,32,1600);if(outputRT!=null&&outputRT.width==w&&outputRT.height==h)return;Release();maskRT=Buffer(w,h,"shared mask",RenderTextureFormat.ARGBFloat);outputRT=Buffer(w,h,"shared composite",RenderTextureFormat.ARGBHalf);}
        Texture Raw(Rect r){utility.BeginPreview(r,GUIStyle.none);try{utility.Render(true);}catch{utility.EndPreview();throw;}return utility.EndPreview();}
        public Texture Render(Rect rect,float age,float yaw,float pitch,int stage=0,int layer=0){var bg=Base(rect,age,yaw,pitch,stage,Candidate==1);if(Candidate<=1&&Fixture==0&&layer==0)return bg;if(Candidate==1&&Fixture==0)return source.Render(rect,age,yaw,pitch,stage,layer);Sample(age);utility.camera.transform.SetPositionAndRotation(G.Camera.transform.position,G.Camera.transform.rotation);utility.camera.fieldOfView=G.Camera.fieldOfView;Context(stage);var prior=RenderTexture.active;try{Buffers(rect);Graphics.Blit(Raw(new Rect(0,0,outputRT.width,outputRT.height)),maskRT);var cfg=Settings.current;compose.SetTexture("_Visibility",maskRT);compose.SetColor("_Black",G.Engine.Settings.blackColor);compose.SetColor("_Red",G.Engine.Settings.redColor);compose.SetColor("_Background",cfg.baseline.source.raysPreset.legacy.em.control.source.background);compose.SetFloat("_Width",G.Engine.Tuning.rimWidth*cfg.rimWidthScale*outputRT.height/480f);compose.SetFloat("_Brightness",G.Engine.Tuning.rimBrightness*cfg.rimBrightnessScale);compose.SetFloat("_MainWidth",G.Engine.Tuning.rimWidth*outputRT.height/480f);compose.SetFloat("_MainBrightness",G.Engine.Tuning.rimBrightness);compose.SetFloat("_Radius",G.Settings.glowRadius*cfg.glowRadiusScale*outputRT.height/480f);compose.SetFloat("_Strength",G.Settings.glowStrength*cfg.glowStrengthScale);compose.SetFloat("_Separation",cfg.separatedRimDistance/20);compose.SetFloat("_Layer",layer);compose.SetFloat("_Fixture",Fixture>0?1:0);Graphics.Blit(bg,outputRT,compose);return layer==0&&(Fixture==0||Fixture==6)?RenderAccents(age):outputRT;}finally{RenderTexture.active=prior;}}
        Texture RenderAccents(float age)
        {
            if(motionProfile==null||(!ContactLight&&!Haze))return outputRT;
            accents??=new BlackFlashMotionAccents(root.transform,LongSettings.seed);
            if(!accents.Sample(age,Camera,maskRT,motionProfile,ContactLight,Haze))return outputRT;
            int originalMask=Camera.cullingMask;
            try
            {
                Camera.cullingMask=1<<BlackFlashMotionAccents.Layer;
                return accents.Composite(outputRT,Raw(new Rect(0,0,outputRT.width,outputRT.height)));
            }
            finally{Camera.cullingMask=originalMask;}
        }
        public Texture2D Capture(float age,float yaw=0,float pitch=18.435f,int stage=0,int layer=0,int size=480){var src=Render(new Rect(0,0,size,size),age,yaw,pitch,stage,layer);var rt=RenderTexture.GetTemporary(size,size,0,RenderTextureFormat.ARGB32);var prior=RenderTexture.active;try{Graphics.Blit(src,rt);RenderTexture.active=rt;var t=new Texture2D(size,size,TextureFormat.RGBA32,false);t.ReadPixels(new Rect(0,0,size,size),0,0);t.Apply();return t;}finally{RenderTexture.active=prior;RenderTexture.ReleaseTemporary(rt);}}
        public Texture2D CaptureMask(float age,float yaw=0,float pitch=18.435f,int stage=0,int size=480){Render(new Rect(0,0,size,size),age,yaw,pitch,stage,4);var prior=RenderTexture.active;try{RenderTexture.active=maskRT;var t=new Texture2D(size,size,TextureFormat.RGBAFloat,false,true);t.ReadPixels(new Rect(0,0,size,size),0,0);t.Apply();return t;}finally{RenderTexture.active=prior;}}
        public string Status(float age)=>Candidate==MotionCandidate
            ? string.Join("\n",motionMeshes.Select(p=>$"{(p.Stroke.enabled&&age>=p.Stroke.start&&age<p.Stroke.end?"점화":"대기/종료")} · {p.Stroke.role}"))
            : "시간표 기준 · 실제 가시성은 ID/깊이 표시로 확인\n"+string.Join("\n",Parts.Where(f=>f.part==0).Select(f=>(f.core?"중심 ":"장획 ")+f.index+" · "+(f.data.enabled&&age>=f.data.start&&age<f.data.end?"점화 구간":"대기/종료")+" · "+((f.core?Settings.cores[f.index].parentLong>=0:Role(f.index)==CohesionRole.Connected)?"뿌리 연결형":"별도 루트 재점화")+" · "+((f.core||Repairs)?"획 내부 연결 보존":"원본 절단 유지")));
        void Release(){foreach(var r in new[]{maskRT,outputRT})if(r!=null){if(RenderTexture.active==r)RenderTexture.active=null;r.Release();Object.DestroyImmediate(r);}maskRT=outputRT=null;}
        public void Dispose(){if(disposed)return;disposed=true;Release();accents?.Dispose();context?.Dispose();if(root!=null)Object.DestroyImmediate(root);if(Parts!=null)foreach(var p in Parts)p.Dispose();foreach(var mesh in motionMeshes)mesh?.Dispose();foreach(var m in new[]{legacy,strict,occluder,compose})if(m!=null)Object.DestroyImmediate(m);source?.Dispose();utility?.Cleanup();if(LongSettings!=null)Object.DestroyImmediate(LongSettings);if(Settings!=null)Object.DestroyImmediate(Settings);}
    }
}
