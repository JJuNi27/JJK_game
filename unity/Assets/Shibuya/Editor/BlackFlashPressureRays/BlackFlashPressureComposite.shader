Shader "Hidden/JJK/BlackFlashPressureReferenceComposite" {
 Properties {_MainTex("읽기 전용 L2·L3",2D)="black"{} _Rays("압력선",2D)="black"{} _Mask("가시 검정 영역",2D)="black"{}}
 SubShader {Cull Off ZWrite Off ZTest Always
 Pass {CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Rays,_Mask;float _Priority;
 float4 frag(v2f_img i):SV_Target {
   float3 core=tex2D(_MainTex,i.uv).rgb,ray=tex2D(_Rays,i.uv).rgb;float black=tex2D(_Mask,i.uv).r;
   // Conservative QA priority: pressure cannot paint the camera-visible black union.
   // This is an illustrative layered comparison, not physically exact L4/L2 depth sorting.
   float red=saturate((core.r-max(core.g,core.b))/.4);
   float allow=(1-step(.001,black))*(1-red*_Priority);
   return float4(core+ray*allow,1);
 }
 ENDCG}
 }
}
