using System;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    [Flags]
    public enum FullFlashLayers
    {
        None=0,L0=1,L1=2,L2=4,L3=8,L4=16,L5=32,L6=64,L7=128,All=255
    }

    public sealed class BlackFlashFullPreview : IDisposable
    {
        public FullFlashLayers Layers=FullFlashLayers.All;
        public float ScreenGain=1;
        public bool Fixture;
        internal BlackFlashFullGeometry Geometry { get; private set; }
        internal RenderTexture Visibility => visibility;
        internal Vector4 LastScreen { get; private set; }
        internal Camera Camera => utility.camera;

        readonly BlackFlashFullProfile profile;
        readonly BlackFlashCohesionPreview baseline;
        readonly BlackFlashImpactPressureProfile pressure;
        readonly BlackFlashMotionProfile accentsProfile, dustProfile;
        readonly PreviewRenderUtility utility;
        readonly GameObject root, wall, contactHost;
        readonly Material compose, mask, arc, opaqueWall;
        readonly BlackFlashMotionAccents accents, dust, contact;
        RenderTexture stage, stageMask, air, gMask, own, visibility, colors, result;
        bool disposed;

        public BlackFlashFullPreview(BlackFlashCohesionProfile basis,BlackFlashFullProfile settings)
        {
            if (basis==null||settings==null) throw new ArgumentException("기존 G·P-CT 설정과 전체 합성 설정이 필요합니다.");
            profile=settings;
            pressure=basis.current.baseline.source;
            try
            {
                baseline=new BlackFlashCohesionPreview(basis,0);
                compose=Material("Hidden/JJK/BlackFlashFullComposite");
                mask=Material("Hidden/JJK/BlackFlashFullMask");
                arc=Material("Hidden/JJK/BlackFlashFullArc");
                opaqueWall=new Material(basis.connectedMask) {name="Full Flash foreground wall",hideFlags=HideFlags.HideAndDontSave};
                opaqueWall.SetFloat("_Mask",2);
                opaqueWall.SetFloat("_Fixture",1);

                utility=new PreviewRenderUtility();
                Camera.cullingMask=1<<31;
                Camera.allowHDR=true;
                Camera.clearFlags=CameraClearFlags.SolidColor;
                Camera.backgroundColor=Color.clear;
                Camera.nearClipPlane=.05f;
                Camera.farClipPlane=100;
                root=new GameObject("Full Flash preview root") {hideFlags=HideFlags.HideAndDontSave,layer=31};
                utility.AddSingleGO(root);
                wall=new GameObject("Full Flash foreground fixture") {hideFlags=HideFlags.HideAndDontSave,layer=31};
                wall.transform.SetParent(root.transform,false);
                wall.AddComponent<MeshFilter>().sharedMesh=Resources.GetBuiltinResource<Mesh>("Cube.fbx");
                wall.AddComponent<MeshRenderer>().sharedMaterial=opaqueWall;
                wall.transform.localScale=new Vector3(18,18,.1f);
                wall.SetActive(false);
                Geometry=new BlackFlashFullGeometry(settings,root.transform,mask,arc);
                accents=new BlackFlashMotionAccents(root.transform,settings.seed);
                dust=new BlackFlashMotionAccents(root.transform,settings.seed+157);
                contactHost=new GameObject("Full Flash contact host"){hideFlags=HideFlags.HideAndDontSave};
                contactHost.transform.SetParent(root.transform,false);
                contact=new BlackFlashMotionAccents(contactHost.transform,settings.seed);
                accentsProfile=AccentSettings(false);
                dustProfile=AccentSettings(true);
            }
            catch { Dispose(); throw; }
        }

        static Material Material(string name)
        {
            var shader=Shader.Find(name);
            if (shader==null||!shader.isSupported) throw new InvalidOperationException("셰이더를 불러올 수 없습니다. "+name);
            return new Material(shader){name="Full Flash "+name,hideFlags=HideFlags.HideAndDontSave};
        }

        BlackFlashMotionProfile AccentSettings(bool asDust)
        {
            var p=ScriptableObject.CreateInstance<BlackFlashMotionProfile>();
            p.hideFlags=HideFlags.HideAndDontSave;
            var light=profile.l1;
            p.contact.size=2.55f*light.size*profile.size;
            p.contact.intensity=3.55f*light.strength;
            p.contact.color=profile.contactColor;
            p.contact.start=light.start;
            p.contact.hold=light.lifetime*.31f;
            p.contact.fade=light.lifetime*.69f;

            float scale=profile.l5.size*profile.size;
            p.haze.offset=(asDust?new Vector3(.13f,-.61f,.48f):new Vector3(-.36f,-.18f,.47f))*scale;
            p.haze.spread=(asDust?new Vector3(1.06f,.24f,.87f):new Vector3(.92f,.49f,1.08f))*scale;
            p.haze.size=(asDust?profile.dustSize:profile.smokeSize)*scale;
            p.haze.color=asDust?profile.dustColor:profile.smokeColor;
            p.haze.opacity=Mathf.Clamp01((asDust?profile.dustOpacity:profile.smokeOpacity)*profile.l5.strength);
            p.haze.speed=profile.smokeSpeed*(asDust?1.24f:1)*scale;
            p.haze.direction=asDust?new Vector3(.85f,-.10f,.58f):new Vector3(-.50f,.30f,1);
            p.haze.start=profile.l5.start+profile.l5.lifetime*(asDust?.16f:.25f);
            p.haze.lifetime=Mathf.Max(.001f,profile.l5.lifetime*(asDust?.52f:.75f)-BlackFlashHaze.EmissionSpan);
            return p;
        }

        bool Enabled(FullFlashLayers flag,FullFlashBeat beat,float age) => (Layers&flag)!=0&&beat.Active(age);

        public Texture Render(Rect rect,float age,float yaw,float pitch,int shot)
        {
            int w=Mathf.Clamp((int)rect.width,32,1600),h=Mathf.Clamp((int)rect.height,32,1600);
            rect=new Rect(0,0,w,h);
            Buffers(w,h);
            var prior=RenderTexture.active;
            try
            {
                baseline.Main=false;
                baseline.Pressure=false;
                Graphics.Blit(baseline.Render(rect,0,yaw,pitch,shot),stage);
                baseline.Render(rect,0,yaw,pitch,shot,4);
                Graphics.Blit(baseline.Mask,stageMask);
                bool wantAir=Enabled(FullFlashLayers.L4,profile.l4,age);
                if (wantAir)
                {
                    baseline.Pressure=true;
                    float t=Mathf.Lerp(pressure.start,pressure.End,profile.l4.Phase(age));
                    Graphics.Blit(baseline.Render(rect,t,yaw,pitch,shot),air);
                    baseline.Pressure=false;
                }

                bool body=Enabled(FullFlashLayers.L2,profile.l2,age);
                bool rim=Enabled(FullFlashLayers.L3,profile.l3,age);
                var gClock=(body||!rim)?profile.l2:profile.l3;
                if (body||rim)
                {
                    baseline.Main=true;
                    baseline.Render(rect,gClock.At(age,.28f),yaw,pitch,shot,4);
                    Graphics.Blit(baseline.Mask,gMask);
                    baseline.Main=false;
                }

                var source=baseline.G.Camera;
                Camera.transform.SetPositionAndRotation(source.transform.position,source.transform.rotation);
                Camera.fieldOfView=source.fieldOfView;
                wall.SetActive(Fixture);
                if (Fixture)
                    wall.transform.SetPositionAndRotation(source.transform.position+source.transform.forward*(source.transform.position.magnitude*.55f),source.transform.rotation);
                bool rupture=Enabled(FullFlashLayers.L7,profile.l7,age);
                bool debris=Enabled(FullFlashLayers.L5,profile.l5,age);
                Geometry.Sample(age,rupture,debris);
                Graphics.Blit(Raw(rect,31),own);

                var impact=Camera.WorldToViewportPoint(Vector3.zero);
                compose.SetVector("_Impact",new Vector4(impact.x,impact.y,impact.z/20,0));
                compose.SetTexture("_Matte",stageMask);
                compose.SetTexture("_GMask",body||rim?(Texture)gMask:Texture2D.blackTexture);
                compose.SetTexture("_Own",own);
                compose.SetFloat("_Body",body?1:0);
                compose.SetFloat("_BodyStrength",profile.l2.strength);
                compose.SetFloat("_GSize",profile.size*(body?profile.l2.size:1));
                Graphics.Blit(null,visibility,compose,0);

                compose.SetTexture("_Visibility",visibility);
                compose.SetTexture("_Air",wantAir?(Texture)air:Texture2D.blackTexture);
                compose.SetFloat("_AirSize",profile.size*profile.l4.size);
                compose.SetFloat("_AirStrength",wantAir?profile.l4.strength:0);
                float rimPhase=profile.l3.Phase(age);
                compose.SetFloat("_Rim",rim?profile.l3.strength*(1-.58f*Mathf.SmoothStep(0,1,rimPhase)):0);
                compose.SetFloat("_RimSize",profile.l3.size);
                compose.SetFloat("_Rupture",rupture?1:0);
                compose.SetColor("_RimColor",profile.rimColor);
                compose.SetColor("_GlowColor",profile.glowColor);
                Graphics.Blit(stage,colors,compose,1);

                contactHost.SetActive(false);
                bool ready=accents.Sample(age,Camera,visibility,accentsProfile,false,debris);
                ready|=dust.Sample(age,Camera,visibility,dustProfile,false,debris);
                ready|=Geometry.SampleArcs(age,Enabled(FullFlashLayers.L6,profile.l6,age),visibility);
                Texture color=ready?accents.Composite(colors,Raw(rect,BlackFlashMotionAccents.Layer)):colors;

                float phase=profile.l0.Phase(age);
                LastScreen=Vector4.zero;
                if (Enabled(FullFlashLayers.L0,profile.l0,age)&&ScreenGain>0)
                {
                    float monoAge=age-profile.l0.start;
                    float envelope=1-Mathf.SmoothStep(0,1,phase);
                    float strength=ScreenGain*profile.l0.strength;
                    float contrast=monoAge<profile.monochrome
                        ? profile.contrast*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(profile.monochrome*.66f,profile.monochrome,monoAge))) : 0;
                    float wash=profile.colorWash*envelope*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.034f,.074f,monoAge));
                    LastScreen=strength*new Vector4(contrast,wash,profile.radialBlur*envelope,profile.distortion*envelope);
                }
                if (LastScreen!=Vector4.zero)
                {
                    compose.SetVector("_Screen",LastScreen);
                    compose.SetFloat("_ImpactSize",profile.l0.size);
                    compose.SetVector("_Impact",new Vector4(impact.x,impact.y,impact.z/20,Mathf.Lerp(.035f,.54f,phase)));
                    Graphics.Blit(color,result,compose,2);
                    color=result;
                }
                if (!Enabled(FullFlashLayers.L1,profile.l1,age)) return color;

                // Keep the local white contact readable after the screen beat. It still reads the same opaque depth.
                if (ready)
                {
                    accents.Sample(age,Camera,visibility,accentsProfile,false,false);
                    dust.Sample(age,Camera,visibility,dustProfile,false,false);
                    Geometry.SampleArcs(age,false,visibility);
                }
                contactHost.SetActive(true);
                return contact.Sample(age,Camera,visibility,accentsProfile,true,false)
                    ? contact.Composite((RenderTexture)color,Raw(rect,BlackFlashMotionAccents.Layer))
                    : color;
            }
            finally { RenderTexture.active=prior; }
        }

        Texture Raw(Rect rect,int layer)
        {
            Camera.cullingMask=1<<layer;
            utility.BeginPreview(rect,GUIStyle.none);
            try { utility.Render(true); }
            catch { utility.EndPreview(); throw; }
            return utility.EndPreview();
        }

        void Buffers(int w,int h)
        {
            if (stage!=null&&stage.width==w&&stage.height==h) return;
            Release();
            RenderTexture Create(string name,RenderTextureFormat format,FilterMode filter)
            {
                var rt=new RenderTexture(w,h,0,format) {name="Full Flash "+name,hideFlags=HideFlags.HideAndDontSave,
                    filterMode=filter,wrapMode=TextureWrapMode.Clamp};
                rt.Create();
                return rt;
            }
            stage=Create("stage",RenderTextureFormat.ARGBHalf,FilterMode.Bilinear);
            air=Create("P-CT",RenderTextureFormat.ARGBHalf,FilterMode.Bilinear);
            stageMask=Create("stage matte",RenderTextureFormat.ARGBFloat,FilterMode.Point);
            gMask=Create("G depth",RenderTextureFormat.ARGBFloat,FilterMode.Point);
            own=Create("rupture and debris depth",RenderTextureFormat.ARGBFloat,FilterMode.Point);
            visibility=Create("combined depth",RenderTextureFormat.ARGBFloat,FilterMode.Point);
            colors=Create("world colors",RenderTextureFormat.ARGBHalf,FilterMode.Bilinear);
            result=Create("screen result",RenderTextureFormat.ARGBHalf,FilterMode.Bilinear);
        }

        void Release()
        {
            foreach(var rt in new[]{stage,stageMask,air,gMask,own,visibility,colors,result})
            {
                if (rt==null) continue;
                if (RenderTexture.active==rt) RenderTexture.active=null;
                rt.Release();
                Object.DestroyImmediate(rt);
            }
            stage=stageMask=air=gMask=own=visibility=colors=result=null;
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed=true;
            Release();
            accents?.Dispose();
            dust?.Dispose();
            contact?.Dispose();
            Geometry?.Dispose();
            baseline?.Dispose();
            if (root!=null) Object.DestroyImmediate(root);
            utility?.Cleanup();
            foreach(var m in new[]{compose,mask,arc,opaqueWall}) if(m!=null) Object.DestroyImmediate(m);
            if(accentsProfile!=null) Object.DestroyImmediate(accentsProfile);
            if(dustProfile!=null) Object.DestroyImmediate(dustProfile);
        }
    }
}
