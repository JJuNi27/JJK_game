#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
half4 _Color,_EdgeColor;
float _Outer,_Core,_Progress,_Mode,_NoiseStrength,_Seed,_Tip,_Width,_Segments;
float _SourceMode,_Crack,_Tear,_Age,_EdgeWidth,_Brightness,_Irregularity,_Coverage,_Rim;
float _ArcGrow,_ArcProgress,_ArcFlicker;
CBUFFER_END
struct A{float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;float4 mask:COLOR;};
struct V{float4 p:SV_POSITION;float3 world:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;float4 mask:TEXCOORD3;};
V Vert(A a){V o;o.p=TransformObjectToHClip(a.p.xyz);o.world=TransformObjectToWorld(a.p.xyz);o.n=TransformObjectToWorldNormal(a.n);o.uv=a.uv;o.mask=a.mask;return o;}
float Hash(float2 v){return frac(sin(dot(v,float2(127.1,311.7)))*43758.5453);}
float Noise(float2 v){float2 i=floor(v),f=frac(v);f=f*f*(3-2*f);return lerp(lerp(Hash(i),Hash(i+float2(1,0)),f.x),lerp(Hash(i+float2(0,1)),Hash(i+1),f.x),f.y);}
// Same function in black, depth-only, and red passes. Red cannot keep a
// surface fragment that the corresponding black pass has clipped.
float Surface(V i){
    float rank=saturate(i.mask.r);float remaining=1,crack=1;
    if(_SourceMode>1.5){
        clip(_ArcGrow-i.uv.x+.001);clip(.99999-_ArcProgress);
        float gate=.3+.65*Hash(float2(floor(i.uv.x*8),_Seed));clip(gate-_ArcProgress*.85);
        return 1;
    }
    if(_Mode<.5){
        float progress=lerp(_Outer,_Core,smoothstep(.2,.7,rank));
        if(_SourceMode>.5)remaining=rank+.055-progress*1.15+(Noise(i.uv*19+_Seed)-.5)*_NoiseStrength;
        else{
            remaining=rank+.065-progress*1.16+(Noise(i.uv*21+_Seed)-.5)*_NoiseStrength;
            float seam=min(abs(i.uv.y-(.25+.045*sin(i.uv.x*19+_Seed))),abs(i.uv.y-(.75-.045*sin(i.uv.x*19+_Seed))));
            float band=smoothstep(.12,.28,i.uv.x)*(1-smoothstep(.52,.7,i.uv.x));crack=seam-_Crack*_Tear*band;
        }
    }else{
        float p=saturate(_Progress);clip(.99999-p);
        float path=_Mode>1.5?i.mask.b:i.uv.x;
        float width=1.025-_Width*pow(p,.7)-i.mask.g;
        float tip=1.02-_Tip*smoothstep(.25+.25*Hash(float2(_Seed,8)),1,p)-path;
        float gate=.30+.65*Hash(float2(floor(path*9),_Seed*3.17))-p*_Segments;
        remaining=min(width,min(tip,gate));
    }
    clip(remaining);clip(crack);
    float irregular=lerp(1,.55+Noise(i.uv*27+float2(_Age*81,_Seed))*1.1,_Irregularity);
    float width=max(.0001,_EdgeWidth*irregular);
    float authored=1-smoothstep(0,width,_Mode<.5?rank:1-i.mask.g);
    float cut=(1-smoothstep(0,width,remaining))*step(.001,max(_Outer,_Progress));
    float split=(1-smoothstep(0,width*.22,crack))*step(.001,_Tear*_Crack);
    float rim=pow(saturate(1-abs(dot(normalize(i.n),normalize(GetWorldSpaceViewDir(i.world))))),4)*_Rim;
    return saturate(max(max(authored*_Coverage,rim),max(cut,split)))*irregular;
}
