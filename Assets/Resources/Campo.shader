Shader "Nove/Campo" { // taraflex: colori della zona, linee nitide, usura vera e riflesso sfocato del palazzetto
  Properties { _Mappa("Zone, linee, usura",2D)="black"{} _Grana("Grana",2D)="bump"{} _Fuori("Fuori",Color)=(.05,.2,.4,1) _Campo("Campo",Color)=(.7,.3,.1,1) _Att("Attacco",Color)=(.6,.2,.1,1) }
  SubShader { Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
    Pass { Name "ForwardLit" Tags { "LightMode"="UniversalForward" }
      HLSLPROGRAM
      #pragma vertex vert
      #pragma fragment frag
      #pragma target 3.5
      #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
      #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
      #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
      #pragma multi_compile_fog
      #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
      CBUFFER_START(UnityPerMaterial) half4 _Fuori,_Campo,_Att; CBUFFER_END
      TEXTURE2D(_Mappa); SAMPLER(sampler_Mappa); TEXTURE2D(_Grana); SAMPLER(sampler_Grana); TEXTURE2D(_Riflesso); SAMPLER(sampler_Riflesso); float4x4 _RifVP; float _RifK; float4 _Piedi[26];
      struct V { float4 p:SV_POSITION; float2 uv:TEXCOORD0; float3 w:TEXCOORD1; half f:TEXCOORD2; float4 r:TEXCOORD3; };
      V vert(float4 v:POSITION, float2 uv:TEXCOORD0) { V o; o.w=TransformObjectToWorld(v.xyz); o.p=TransformWorldToHClip(o.w); o.uv=uv; o.f=ComputeFogFactor(o.p.z); o.r=mul(_RifVP,float4(o.w,1)); return o; }
      half4 frag(V i):SV_Target { half3 m=SAMPLE_TEXTURE2D(_Mappa,sampler_Mappa,i.uv).rgb; float2 aw=abs(i.w.xz); half3 c=(aw.x<4.475&&aw.y<8.975)?(aw.y<2.975?_Att.rgb:_Campo.rgb):_Fuori.rgb; c*=1+(m.b-.5)*.55; c=lerp(c,half3(.86,.87,.88)*(1+(m.b-.5)*.25),m.g);
        half3 g; g=UnpackNormal(SAMPLE_TEXTURE2D(_Grana,sampler_Grana,i.w.xz*2.2)); half3 N=normalize(half3(g.x*.35,1,g.y*.35)); float3 Vd=GetWorldSpaceNormalizeViewDir(i.w);
        Light L=GetMainLight(TransformWorldToShadowCoord(i.w)); half ao=1; for (int k=0;k<26;k++) { float4 q=_Piedi[k]; float2 d=i.w.xz-q.xy; ao*=1-q.z*exp(-dot(d,d)*q.w); }
        half sh=lerp(.34,1,L.shadowAttenuation); half pozza=.82+.18*exp(-dot(i.w.xz/float2(9,13),i.w.xz/float2(9,13))); half3 o=c*(L.color*saturate(dot(N,L.direction))*sh+SampleSH(N)*lerp(1,ao,.9))*pozza*lerp(1,ao,.45);
        half fr=.022+.46*pow(1-saturate(Vd.y),4.2); float2 u=i.r.xy/i.r.w*.5+.5;
        #if UNITY_UV_STARTS_AT_TOP
        #endif
        u+=g.xy*.006; half3 r=0; r+=min(SAMPLE_TEXTURE2D_LOD(_Riflesso,sampler_Riflesso,u,2.6).rgb,1.6)*.5; r+=min(SAMPLE_TEXTURE2D_LOD(_Riflesso,sampler_Riflesso,u,4.2).rgb,1.6)*.5; o+=r*fr*_RifK*(1+(m.b-.5)*.8)*(1-m.g*.3)*ao;
        half3 H=normalize(L.direction+Vd); o+=pow(saturate(dot(N,H)),90)*.35*L.color*sh; o=MixFog(o,i.f); return half4(o,1); }
      ENDHLSL }
    Pass { Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ZWrite On ColorMask R
      HLSLPROGRAM
      #pragma vertex vs
      #pragma fragment fs
      #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
      float4 vs(float4 v:POSITION):SV_POSITION { return TransformObjectToHClip(v.xyz); } half4 fs(float4 p:SV_POSITION):SV_Target { return p.z; }
      ENDHLSL }
  } }
