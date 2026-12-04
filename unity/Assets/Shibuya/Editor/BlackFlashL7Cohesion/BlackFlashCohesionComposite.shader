Shader "Hidden/JJK/BlackFlashCohesionComposite" {
 Properties {_MainTex("보존된 기준 합성",2D)="black"{} _Visibility("공유 가시영역·깊이",2D)="black"{}}
 SubShader {Cull Off ZWrite Off ZTest Always Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Visibility;float4 _Visibility_TexelSize,_Black,_Red,_Background;
 float _Width,_Brightness,_Radius,_Strength,_Separation,_Layer,_Fixture,_MainWidth,_MainBrightness;
 float Id(float4 m){return m.r>.001?floor(m.g/max(m.r,.0001)*8+.5):0;}
 float Depth(float4 m){return m.r>.001?m.b/max(m.r,.0001):m.g<-.001?m.a/max(.0001,-m.g):1000;}
 float4 frag(v2f_img i):SV_Target {
   float4 c=tex2D(_Visibility,i.uv);float id=Id(c),depth=Depth(c);float3 baseColor=_Fixture>.5?_Background.rgb:tex2D(_MainTex,i.uv).rgb;
   if(_Layer>3.5&&_Layer<4.5)return float4(id==1?float3(.35,.35,.35):id==2?float3(.1,.8,1):0,1);
   if(_Layer>5.5)return float4(id==2?.3+.7*cos(c.a*2+float3(0,2,4)):id==1?float3(.3,.3,.3):0,1);
   if(_Layer>4.5)return float4(c.r>.001?frac(depth*float3(1,3,7)):0,1);
   float sharp=0,glow=0,frontMain=0;
   if(id==2&&c.a>=0){[unroll]for(int k=0;k<16;k++){
     float2 dir=float2(cos(k*6.2831853/16),sin(k*6.2831853/16))*_Visibility_TexelSize.xy;
     float4 n=tex2D(_Visibility,i.uv+dir*_MainWidth);
     frontMain=max(frontMain,(Id(n)==1&&Depth(n)<depth-_Separation)?n.r:0);
   }}
   if(id!=2){
    [unroll]for(int k=0;k<16;k++){
     float2 dir=float2(cos(k*6.2831853/16),sin(k*6.2831853/16))*_Visibility_TexelSize.xy;
     float4 n=tex2D(_Visibility,i.uv+dir*_Width);
     // Touching/similar-depth black regions share their outer silhouette.
     // Distinct FRONT sets may retain a sharp rim when genuinely separated in depth.
     float gap=id==1?_Separation:.001;
     sharp=max(sharp,(Id(n)==2&&Depth(n)<depth-gap&&!(id==1&&n.a<0))?n.r:0);
     // Soft light never paints inside any visible black body or foreground matte.
     if(id==0){[unroll]for(int ring=1;ring<=3;ring++){
       float4 g=tex2D(_Visibility,i.uv+dir*_Radius*(ring/3.0));
       glow+=(Id(g)==2&&Depth(g)<depth-.001)?g.r*exp(-ring*ring*.3)/48:0;
     }}
    }
   }
   float3 color=baseColor;if(id==2||(_Fixture>.5&&id==1))color=_Black.rgb;
   if(_Layer>.5)color=_Background.rgb;
   if(_Layer>.5&&_Layer<1.5){if(id==2)color=_Black.rgb;return float4(color,1);}
   float3 rim=_Red.rgb*_Brightness*saturate(sharp),halo=_Red.rgb*(1-exp(-glow*_Strength*4));
   if(_Layer>1.5&&_Layer<2.5)return float4(color+rim,1);
   if(_Layer>2.5&&_Layer<3.5)return float4(color+halo,1);
   color=lerp(color,_Red.rgb*_Brightness,saturate(sharp));color+=halo;
   color=lerp(color,_Red.rgb*_MainBrightness,saturate(frontMain));
   return float4(color,1);
 }
 ENDCG
 }}}
