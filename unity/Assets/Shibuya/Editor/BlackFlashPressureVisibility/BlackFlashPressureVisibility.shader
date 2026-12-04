Shader "Hidden/JJK/BlackFlashPressureVisibility" {
 Properties {_Color("공기색",Color)=(.96,1,1.05,1)}
 SubShader {Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-20" "RenderType"="Transparent"}
 Pass {Tags {"LightMode"="SRPDefaultUnlit"} Blend One OneMinusSrcAlpha ZWrite Off ZTest LEqual Cull Off
 HLSLPROGRAM
 #pragma vertex Vert
 #pragma fragment Frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _Color;float _Opacity,_Age,_Dissolve,_Irregularity,_Flow;float _InnerGain,_Brightness,_Shade,_Contrast,_EdgeOpacity,_EdgePower;
 CBUFFER_END
 struct A{float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;float2 data:TEXCOORD1;};
 struct V{float4 p:SV_POSITION;float3 world:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;float2 data:TEXCOORD3;};
 V Vert(A a){V o;o.p=TransformObjectToHClip(a.p.xyz);o.world=TransformObjectToWorld(a.p.xyz);o.n=TransformObjectToWorldNormal(a.n);o.uv=a.uv;o.data=a.data;return o;}
 float Hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
 float Noise(float2 p){float2 a=floor(p),b=frac(p);b=b*b*(3-2*b);return lerp(lerp(Hash(a),Hash(a+float2(1,0)),b.x),lerp(Hash(a+float2(0,1)),Hash(a+1),b.x),b.y);}
 half4 Frag(V i):SV_Target {
   float u=i.uv.x,v=i.uv.y,phase=i.data.x;
   float n=Noise(float2(u*2.3-_Age*_Flow,v*9+phase));
   float detail=Noise(float2(u*4-_Age*_Flow*.7,v*23-phase));
   float edgeWidth=.08+_Irregularity*(.06+.13*n);
   float edge=smoothstep(0,edgeWidth,v)*smoothstep(0,edgeWidth,1-v);
   float ends=smoothstep(.02,.20,u)*(1-smoothstep(.85,1,u));
   float front=exp(-pow((u-(.77+.10*(n-.5)))/.075,2));
   float wake=.055+.20*pow(detail,2)+.22*pow(saturate(sin(v*22+u*2+phase)),10);
   float fragments=smoothstep(.05+_Dissolve*.67,.35+_Dissolve*.65,lerp(.65,n*.65+detail*.35,_Irregularity));
   float facing=.6+.4*sqrt(saturate(abs(dot(normalize(i.n),normalize(GetWorldSpaceViewDir(i.world))))));
   float alpha=saturate(_Opacity*i.data.y*edge*ends*(wake+front*.72)*fragments*facing*_Color.a);
   // Preserve the original soft boundary; boost selected interior compression, not the whole sheet.
   float inside=smoothstep(.12,.32,v)*smoothstep(.12,.32,1-v)*smoothstep(.18,.38,u)*(1-smoothstep(.84,.98,u));
   float gain=lerp(_EdgeOpacity,_InnerGain,inside);
   alpha=min(.65,alpha*lerp(1,gain,_Contrast)*pow(max(edge,.0001),_EdgePower-1));
   float crease=inside*(1-front)*smoothstep(.36,.8,detail);
   float3 color=_Color.rgb*lerp(1,_Brightness,inside*_Contrast);
   color*=1-_Shade*_Contrast*crease*.7;
   clip(alpha-.001);
   return half4(color*alpha,alpha);
 }
 ENDHLSL
 }
 }
}
