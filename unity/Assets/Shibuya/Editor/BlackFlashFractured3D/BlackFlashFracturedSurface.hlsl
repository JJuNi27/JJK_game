#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
half4 _Color,_EdgeColor;
float _Outer,_Core,_Progress,_Mode,_NoiseStrength,_Seed,_Tip,_Width,_Segments;
float _SourceMode,_Crack,_Tear,_Age,_EdgeWidth,_Brightness,_Irregularity,_Coverage,_Rim;
float _ArcGrow,_ArcProgress,_ArcFlicker;
float _Role,_Cavity,_EdgeTear,_GlowNoise,_CrackGlow,_RedErosion;
CBUFFER_END
struct A{float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;float4 mask:COLOR;};
struct V{float4 p:SV_POSITION;float3 world:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;float4 mask:TEXCOORD3;};
V Vert(A a){V o;o.p=TransformObjectToHClip(a.p.xyz);o.world=TransformObjectToWorld(a.p.xyz);o.n=TransformObjectToWorldNormal(a.n);o.uv=a.uv;o.mask=a.mask;return o;}
float Hash(float2 v){return frac(sin(dot(v,float2(127.1,311.7)))*43758.5453);}
float Noise(float2 v){float2 i=floor(v),f=frac(v);f=f*f*(3-2*f);return lerp(lerp(Hash(i),Hash(i+float2(1,0)),f.x),lerp(Hash(i+float2(0,1)),Hash(i+1),f.x),f.y);}
// Black/depth and selective red evaluate identical actual surface removals.
float Surface(V i){
 if(_SourceMode>1.5){clip(_ArcGrow-i.uv.x+.001);clip(.99999-_ArcProgress);clip(.30+.65*Hash(float2(floor(i.uv.x*8),_Seed))-_ArcProgress*.85);return 1;}
 float rank=saturate(i.mask.r),path=i.mask.b;
 float rough=rank+.07-_EdgeTear*(.3+Noise(i.uv*float2(43,19)+_Seed)*1.4)*(.35+.65*path);
 // Sparse voids break the mass and silhouette from the start. Core is protected
 // more strongly; holes increase after the authored tear phase.
 float hole=Noise(i.uv*float2(18,9)+_Seed*2.7)-_Cavity*(_Role<.5?.23:.46)*(1+_Tear*.35);
 float seam=min(abs(i.uv.y-(.25+.045*sin(path*23+_Seed))),abs(i.uv.y-(.75-.035*sin(path*17+_Seed))));
 float band=smoothstep(.12,.28,path)*(1-smoothstep(.68,.9,path));float crack=seam-_Crack*_Tear*band;
 float remaining;
 if(_Mode<.5){float progress=lerp(_Outer,_Core,smoothstep(.2,.7,rank));remaining=rank+.055-progress*1.15+(Noise(i.uv*19+_Seed)-.5)*_NoiseStrength;}
 else {float p=saturate(_Progress);clip(.99999-p);float width=1.025-_Width*pow(p,.7)-i.mask.g;float tip=1.02-_Tip*smoothstep(.25+.25*Hash(float2(_Seed,8)),1,p)-path;float gate=.30+.65*Hash(float2(floor(path*9),_Seed*3.17))-p*_Segments;remaining=min(width,min(tip,gate));}
 clip(remaining);clip(crack);clip(rough);clip(hole);
 float motion=lerp(0,Noise(float2(_Age*76,_Seed))*.10,_GlowNoise);
 float gate=Noise(i.uv*float2(9,5)+_Seed*1.3+float2(motion,0));
 float selected=smoothstep(1-_Coverage-.04,1-_Coverage+.04,gate);
 float irregular=lerp(1,.35+Noise(i.uv*25+float2(_Age*95,_Seed))*1.3,_Irregularity);
 float w=max(.001,_EdgeWidth*irregular);
 float edge=1-smoothstep(0,w,rank);
 float bitten=1-smoothstep(0,w*.7,min(rough,hole));
 float cut=(1-smoothstep(0,w,remaining))*step(.001,max(_Outer,_Progress));
 float split=(1-smoothstep(0,w*.25,crack))*step(.001,_Tear*_Crack)*_CrackGlow;
 float fade=1-smoothstep(.15,1,saturate(max(_Outer,_Progress)*_RedErosion));
 float rim=pow(saturate(1-abs(dot(normalize(i.n),normalize(GetWorldSpaceViewDir(i.world))))),5)*_Rim;
 return saturate(max(max(edge,bitten)*selected,max(cut*selected,split*max(selected,.15)))+rim*selected)*irregular*fade;
}
