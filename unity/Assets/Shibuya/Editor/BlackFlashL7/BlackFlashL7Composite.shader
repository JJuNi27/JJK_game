Shader "Hidden/JJK/BlackFlashL7Composite" {
 Properties {_MainTex("기준 G와 L4",2D)="black"{} _Visibility("최전방 세트·깊이",2D)="black"{}}
 SubShader {Cull Off ZWrite Off ZTest Always Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Visibility;float4 _Visibility_TexelSize,_Red,_Black,_Background;
 float4 _Widths,_Bright,_Radii,_Glow;
 float _Age,_Tolerance,_Debug,_Fixture;
 float Id(float4 m){return m.r>.001?floor(m.g/max(m.r,.0001)*8+.5):0;}
 float Depth(float4 m){return m.r>.001?m.b/max(m.r,.0001):m.g<-.001?m.a/max(.0001,-m.g):1000;}
 float4 frag(v2f_img i):SV_Target {
   float4 center=tex2D(_Visibility,i.uv);float cid=Id(center),depth=Depth(center);
   if(_Debug>.5)return float4(cid==1?float3(.3,.3,.3):cid==2?float3(.15,.8,1):cid==3?float3(1,.8,.15):cid==4?float3(.8,.2,1):0,1);
   float3 color=_Fixture>.5?_Background.rgb:tex2D(_MainTex,i.uv).rgb;
   if(cid>=2)color=_Black.rgb;
   // A set is a union: never derive a rim from per-part IDs or touching seams.
   // Different sets may draw a FRONT rim over a BACK black body, never the reverse.
   [unroll]for(int set=0;set<3;set++){
     float id=set+2,width=_Widths[set],radius=_Radii[set],sharp=0,glow=0;
     if(abs(cid-id)<.1)continue;
     [unroll]for(int k=0;k<12;k++){
       float angle=k*6.2831853/12;float2 dir=float2(cos(angle),sin(angle))*_Visibility_TexelSize.xy;
       float4 n=tex2D(_Visibility,i.uv+dir*width);
       float valid=abs(Id(n)-id)<.1&&Depth(n)<depth-_Tolerance?1:0;
       sharp=max(sharp,valid*n.r);
       [unroll]for(int ring=1;ring<=3;ring++){
         float4 g=tex2D(_Visibility,i.uv+dir*radius*(ring/3.0));
         float visible=abs(Id(g)-id)<.1&&Depth(g)<depth-_Tolerance?1:0;
         glow+=visible*g.r*exp(-ring*ring*.30)/36;
       }
     }
     float noise=.78+.22*sin(i.uv.x*93+i.uv.y*51+floor(_Age*85)*1.7+set*2);
     color=lerp(color,_Red.rgb*_Bright[set]*noise,saturate(sharp));
     color+=_Red.rgb*(1-exp(-glow*_Glow[set]*4));
   }
   return float4(color,1);
 }
 ENDCG
 }}}
