Shader "Hidden/JJK/BlackFlashFullComposite"
{
    Properties
    {
        _MainTex("기준 색",2D)="black"{}
        _Visibility("합성 깊이",2D)="black"{}
        _GMask("G 가시 영역",2D)="black"{}
        _Matte("전경 깊이",2D)="black"{}
        _Own("새 가시 영역",2D)="black"{}
        _Air("P-CT 색",2D)="black"{}
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        CGINCLUDE
        #include "UnityCG.cginc"
        sampler2D _MainTex, _Matte, _GMask, _Own, _Visibility, _Air;
        float4 _Visibility_TexelSize, _Impact, _RimColor, _GlowColor, _Screen;
        float _Body, _BodyStrength, _GSize, _Rim, _RimSize, _Rupture, _AirSize, _AirStrength, _ImpactSize;
        float Id(float4 v) { return v.r > .001 ? floor(v.g / v.r * 8 + .5) : 0; }
        float Depth(float4 v) { return v.r>.001?v.b/v.r:(v.g<-.001?v.a/-v.g:1000); }
        float4 Near(float4 a, float4 b) { return Depth(a) <= Depth(b) ? a : b; }
        float2 ScaleAt(float2 uv, float scale) { return _Impact.xy + (uv-_Impact.xy)/scale; }
        float4 G(float2 uv)
        {
            float2 sampleUV = ScaleAt(uv, _GSize);
            float4 g = tex2D(_GMask, sampleUV);
            return Id(g)==1 && all(sampleUV>=0) && all(sampleUV<=1) ? g : 0;
        }
        float4 Merge(v2f_img i) : SV_Target
        {
            float4 winner = Near(tex2D(_Matte, i.uv),tex2D(_Own, i.uv));
            if (_Body > .5) winner = Near(winner,G(i.uv));
            return winner;
        }

        float4 Main(v2f_img i) : SV_Target
        {
            float2 uv=i.uv;
            float3 bg=tex2D(_MainTex,uv).rgb;
            float4 v=tex2D(_Visibility,uv);
            float id=Id(v), depth=Depth(v);
            if (_AirStrength>0 && depth>_Impact.z-.018)
            {
                float2 source=ScaleAt(uv,_AirSize);
                float4 dstMatte=tex2D(_Matte,uv), srcMatte=tex2D(_Matte,source);
                if (abs(Depth(dstMatte)-Depth(srcMatte))<.045)
                    bg+=_AirStrength*(tex2D(_Air,source).rgb-tex2D(_MainTex,source).rgb);
            }
            if (id>0)
            {
                float3 body=id==4?float3(.019,.006,.008):float3(.005,.0015,.002);
                return float4(id==1?lerp(bg,body,saturate(_BodyStrength)):body,1);
            }

            float mainRim=0, mainGlow=0, ruptureRim=0, ruptureGlow=0;
            float px=_Visibility_TexelSize.w/480;
            float4 ownG=G(uv);
            [unroll] for(int k=0;k<8;k++)
            {
                float a=k*UNITY_PI/4;
                float2 dir=float2(cos(a),sin(a))*_Visibility_TexelSize.xy*px;
                float4 n=tex2D(_Visibility,uv+dir*1.45);
                float4 h=tex2D(_Visibility,uv+dir*5.2);
                if (Id(n)==3 && Depth(n)<depth-.001) ruptureRim=max(ruptureRim,saturate(n.a));
                if (Id(h)==3 && Depth(h)<depth-.001) ruptureGlow+=saturate(h.a)/8;
                if (_Rim>0 && Id(ownG)==0)
                {
                    float4 g=G(uv+dir*1.75*_RimSize), gh=G(uv+dir*6.7*_RimSize);
                    if(Id(g)==1 && Depth(g)<depth-.001) mainRim=max(mainRim,g.r);
                    if(Id(gh)==1 && Depth(gh)<depth-.001) mainGlow+=gh.r/8;
                }
            }
            float edge = saturate(max(mainRim*_Rim*.83,ruptureRim*_Rupture));
            float glow = mainGlow*_Rim*.68 + ruptureGlow*_Rupture*1.12;
            return float4(lerp(bg,_RimColor.rgb,edge)+_GlowColor.rgb*glow,1);
        }

        float3 Refract(float2 uv, float2 target)
        {
            float4 v=tex2D(_Visibility,uv), n=tex2D(_Visibility,target);
            if (Id(v)>0 || Id(n)>0 || min(Depth(v),Depth(n)) < _Impact.z-.021 ||
                abs(Depth(v)-Depth(n))>.043)
                return tex2D(_MainTex,uv).rgb;
            return tex2D(_MainTex,target).rgb;
        }
        float4 Screen(v2f_img i):SV_Target
        {
            float2 uv=i.uv, delta=uv-_Impact.xy;
            float2 metric=delta*float2(_Visibility_TexelSize.z/_Visibility_TexelSize.w,1);
            float r=length(metric)/_ImpactSize;
            float response=1-smoothstep(.04,.49,r);
            float3 color=tex2D(_MainTex,uv).rgb;
            if (_Screen.z+_Screen.w > 0)
            {
                float ring=exp(-pow((r-_Impact.w)*12,2));
                float2 warp=normalize(delta+float2(.000001,0))*ring*_Screen.w;
                color=Refract(uv,uv+warp);
                color=lerp(color,(Refract(uv,uv-delta*_Screen.z+warp)+Refract(uv,uv-delta*_Screen.z*2+warp))*.5,response*.65);
            }
            float gray=dot(color,float3(.2126,.7152,.0722));
            float blackBody=Id(tex2D(_Visibility,uv))>0;
            float3 inversion=blackBody?gray*.24:saturate(.85-gray*1.24);
            color=lerp(color,inversion,saturate(_Screen.x)*lerp(.57,1,response));
            float3 tint=color*float3(1.26,.56,.65)+float3(.15,.002,.011);
            color=lerp(color,tint,_Screen.y*lerp(.12,.9,response)*(1-blackBody));
            return float4(color,1);
        }
        ENDCG
        Pass {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment Merge
            ENDCG
        }
        Pass {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment Main
            ENDCG
        }
        Pass {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment Screen
            ENDCG
        }
    }
}
