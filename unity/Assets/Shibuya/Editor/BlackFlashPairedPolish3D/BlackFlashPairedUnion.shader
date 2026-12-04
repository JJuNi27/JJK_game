Shader "Hidden/JJK/BlackFlashPairedUnion" {
 Properties {_MainTex("가시 마스크",2D)="black"{} _Scene("원래 장면",2D)="black"{}}
 SubShader {Cull Off ZWrite Off ZTest Always
 Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Scene;float4 _MainTex_TexelSize,_Red;
 float _Width,_Brightness,_WidthIrregular,_BrightnessIrregular,_Tolerance,_Age,_Layer;
 float Noise(float2 p){return .5+.5*sin(p.x*23.1+sin(p.y*17.7)*2.1);}
 float4 frag(v2f_img i):SV_Target {
  float2 uv=i.uv;float4 data=tex2D(_MainTex,uv);float3 m=data.rgb;float n=Noise(uv*8+floor(_Age*65)*.13);
  float w=_Width*(1-_WidthIrregular*.65+_WidthIrregular*n);
  float inner=0,outer=0,halo=0,join=0,visibleDepth=1000;
  [unroll]for(int k=0;k<16;k++){
   float angle=k*6.2831853/16;float2 d=float2(cos(angle),sin(angle))*_MainTex_TexelSize.xy;
   float3 a=tex2D(_MainTex,uv+d*w*.4).rgb;
   float3 b=tex2D(_MainTex,uv+d*w).rgb;
   float3 c=tex2D(_MainTex,uv+d*w*2.2).rgb;
   inner=max(inner,a.r);outer=max(outer,b.r);halo=max(halo,c.r);
   if(a.r>.5)visibleDepth=min(visibleDepth,a.b/a.r);
   if(b.r>.5)visibleDepth=min(visibleDepth,b.b/b.r);
   if(c.r>.5)visibleDepth=min(visibleDepth,c.b/c.r);
   float3 neighbor=tex2D(_MainTex,uv+d*w*.65).rgb;
   join=max(join,step(.08,abs(neighbor.g-m.g))*m.r*neighbor.r);
  }
  // No Pair-ID/depth join term is added to the rim. The camera-visible union is final.
  // This does not grow or permanently merge geometry, close holes, or bridge empty gaps.
  float coverage=saturate((inner*.75+outer*.25+halo*.12)*(1-saturate(m.r+_Tolerance)));
  // Foreground stage/fixture fragments write depth but no Pair mask. Do not glow through them.
  float occluderCoverage=max(0,-m.g);
  float occluderDepth=data.a/max(.0001,occluderCoverage);
  if(m.r<.001&&occluderCoverage>.001&&occluderDepth<visibleDepth-.001)coverage=0;
  if(_Layer>3.5)return float4(join,0,0,1);
  if(_Layer>2.5)return float4(m.r,max(0,m.g),m.r>.001?m.b/max(.0001,m.r):occluderCoverage>.001?occluderDepth:0,1);
  float3 scene=tex2D(_Scene,uv).rgb;
  if(_Layer>1.5)scene=float3(.22,.24,.27);
  if(_Layer>.5&&_Layer<1.5)return float4(scene,1);
  float3 red=_Red.rgb*_Brightness*(1-_BrightnessIrregular*.85+_BrightnessIrregular*.85*n);
  return float4(lerp(scene,red,coverage),1);
 }
 ENDCG
 }}}
