Shader "Hidden/JJK/BlackFlashCoupledBlack"
{
    Properties {_Color("검은 주력",Color)=(.002,.001,.003,1) [HideInInspector]_ColorMask("색상 기록",Float)=15}
    SubShader {Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest"}
        Pass {Tags {"LightMode"="SRPDefaultUnlit"} Cull Back ZWrite On ZTest LEqual ColorMask [_ColorMask]
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "BlackFlashCoupledSurface.hlsl"
            half4 Frag(V i):SV_Target{Surface(i);return half4(_Color.rgb,1);}
            ENDHLSL
        }
    }
}
