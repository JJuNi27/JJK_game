#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
half4 _Color,_Red;
float _SourceMode,_Line,_Outer,_Core,_Progress,_Tear,_Seed,_Age,_Rough,_EdgeWidth,_Glow,_Head;
CBUFFER_END
struct A{float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;float4 mask:COLOR;};
struct V{float4 p:SV_POSITION;float3 world:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;float4 mask:TEXCOORD3;};
V Vert(A a){V o;o.p=TransformObjectToHClip(a.p.xyz);o.world=TransformObjectToWorld(a.p.xyz);o.n=TransformObjectToWorldNormal(a.n);o.uv=a.uv;o.mask=a.mask;return o;}
float Hash(float2 v){return frac(sin(dot(v,float2(127.1,311.7)))*43758.5453);}
float Noise(float2 v){float2 i=floor(v),f=frac(v);f=f*f*(3-2*f);return lerp(lerp(Hash(i),Hash(i+float2(1,0)),f.x),lerp(Hash(i+float2(0,1)),Hash(i+1),f.x),f.y);}
float Surface(V i){
 if(_SourceMode>1.5){clip(_Head-i.uv.x+.001);clip(.99999-_Progress);clip(.35+.6*Hash(float2(floor(i.uv.x*7),_Seed))-_Progress*.78);float rim=1-abs(dot(normalize(i.n),normalize(GetWorldSpaceViewDir(i.world))));return (.15+.85*rim)*(1-_Progress)*(.8+.2*Noise(float2(_Age*93,_Seed)));}
 float rank=saturate(i.mask.r),path=i.mask.b;float rough=rank+.075-_Rough*Noise(i.uv*float2(37,11)+_Seed)*(.3+.7*path);float remaining;
 if(_Line<.5){float progress=lerp(_Outer,_Core,smoothstep(.2,.7,rank));remaining=rank+.055-progress*1.15;}
 else {clip(.99999-_Progress);float width=1.025-.9*pow(saturate(_Progress),.7)-i.mask.g;float tip=1.02-.65*smoothstep(.2,1,_Progress)-path;float gate=.3+.65*Hash(float2(floor(path*9),_Seed))- _Progress*.9;remaining=min(width,min(tip,gate));}
 float seam=min(abs(i.uv.y-(.25+.025*sin(path*17+_Seed))),abs(i.uv.y-(.75-.025*sin(path*13+_Seed))));float split=seam-.025*_Tear*smoothstep(.2,.4,path)*(1-smoothstep(.7,.85,path));
 clip(rough);clip(remaining);clip(split);
 float width=_EdgeWidth*(.75+.25*Noise(float2(path*9,_Age*45+_Seed)));
 float edge=1-smoothstep(0,width,rank),cut=(1-smoothstep(0,width,remaining))*step(.001,_Outer+_Progress),crack=(1-smoothstep(0,width*.35,split))*step(.001,_Tear);
 // Large authored runs of energy, not tiny random coverage islands.
 float authored=smoothstep(.12,.55,i.mask.a);float pulse=.8+.2*Noise(float2(_Age*70,_Seed));
 return max(max(edge,cut)*authored,crack*.6)*pulse*(1-smoothstep(.65,1,max(_Outer,_Progress)));
}
