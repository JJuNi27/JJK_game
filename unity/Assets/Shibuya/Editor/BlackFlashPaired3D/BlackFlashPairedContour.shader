Shader "Hidden/JJK/BlackFlashPairedContour" {
 Properties { _MainTex("가시 실루엣",2D)="black"{} _Scene("원래 장면",2D)="black"{} }
 SubShader { Cull Off ZWrite Off ZTest Always
 Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Scene;float4 _MainTex_TexelSize,_Red;
 float _Width,_Brightness,_Irregular,_Overlap,_Age,_Layer;
 float Noise(float2 p){return .5+.5*sin(p.x*23.1+sin(p.y*17.7)*2.1);}
 float4 frag(v2f_img i):SV_Target {
  float2 uv=i.uv;float3 center=tex2D(_MainTex,uv).rgb;float m=center.r;
  float n=Noise(uv*8+floor(_Age*65)*.13);
  float w=_Width*(1-_Irregular*.65+_Irregular*n);
  float inner=0,outer=0,halo=0,visibleJoin=0;
  [unroll]for(int k=0;k<16;k++){
   float a=k*6.2831853/16;float2 d=float2(cos(a),sin(a))*_MainTex_TexelSize.xy;
   inner=max(inner,tex2D(_MainTex,uv+d*w*.4).r);
   outer=max(outer,tex2D(_MainTex,uv+d*w).r);
   halo=max(halo,tex2D(_MainTex,uv+d*w*2.2).r);
   float3 neighbor=tex2D(_MainTex,uv+d*w*.65).rgb;
   // Only a front visible fragment bordering a different, deeper visible Pair.
   // No hidden geometry is drawn, and no additive stacking is involved.
   visibleJoin=max(visibleJoin,step(.08,abs(neighbor.g-center.g))*step(.005,neighbor.b-center.b)*neighbor.r*m);
  }
  // Exterior of the union of depth-visible, clipped real 3D surfaces.
  // Buried contours cannot add over one another. New tear holes share this rule.
  float coverage=saturate((inner*.75+outer*.25+halo*.12)*(1-m)+visibleJoin*_Overlap);
  float3 scene=tex2D(_Scene,uv).rgb;
  if(_Layer>2.5)return float4(center,1);
  if(_Layer>1.5)scene=float3(.22,.24,.27);
  if(_Layer>.5&&_Layer<1.5)return float4(scene,1);
  float3 energy=_Red.rgb*_Brightness*(1-_Irregular*.85+_Irregular*.85*n);
  return float4(lerp(scene,energy,coverage),1);
 }
 ENDCG
 }}}
