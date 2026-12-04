Shader "Hidden/JJK/BlackFlashImpactPressureComposite" {
 Properties {_MainTex("보존된 G",2D)="black"{} _Pressure("공기 전면",2D)="black"{} _Rays("보조선",2D)="black"{} _Mask("검정 가시 영역",2D)="black"{}}
 SubShader {Cull Off ZWrite Off ZTest Always
 Pass {CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Pressure,_Rays,_Mask;float _Priority;
 float4 frag(v2f_img i):SV_Target {
   float3 core=tex2D(_MainTex,i.uv).rgb;float4 air=tex2D(_Pressure,i.uv);float3 rays=tex2D(_Rays,i.uv).rgb;
   float red=saturate((core.r-max(core.g,core.b))/.4);
   float allow=(1-step(.001,tex2D(_Mask,i.uv).r))*(1-red*_Priority);
   return float4(core*(1-saturate(air.a)*allow)+air.rgb*allow+rays*allow,1);
 }
 ENDCG}
 }
}
