Shader "Hidden/JJK/BlackFlashMotionAccentBlend"
{
    Properties
    {
        _MainTex("기준 합성", 2D) = "black" {}
        _Accents("접촉광과 연무", 2D) = "black" {}
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment Frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _Accents;

            half4 Frag(v2f_img i) : SV_Target
            {
                half3 basis = tex2D(_MainTex, i.uv).rgb;
                half4 accents = tex2D(_Accents, i.uv);
                return half4(basis * (1 - saturate(accents.a)) + accents.rgb, 1);
            }
            ENDCG
        }
    }
}
