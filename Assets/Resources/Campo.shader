Shader "Nove/Campo" { // parquet a listoni: legno, zone verniciate, righe nitide a ogni distanza, usura e riflesso sfocato del palazzetto
  Properties { _Mappa("Zone, linee, usura",2D)="black"{} _Grana("Rilievo listoni",2D)="bump"{} _Parquet("Listoni",2D)="white"{} _Fuori("Fuori",Color)=(.05,.2,.4,1) _Campo("Campo",Color)=(.7,.3,.1,1) _Att("Attacco",Color)=(.6,.2,.1,1) }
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
      TEXTURE2D(_Mappa); SAMPLER(sampler_Mappa); TEXTURE2D(_Grana); SAMPLER(sampler_Grana); TEXTURE2D(_Parquet); SAMPLER(sampler_Parquet); TEXTURE2D(_Riflesso); SAMPLER(sampler_Riflesso); float4x4 _RifVP; float _RifK; float4 _Piedi[26];
      struct V { float4 p:SV_POSITION; float2 uv:TEXCOORD0; float3 w:TEXCOORD1; half f:TEXCOORD2; float4 r:TEXCOORD3; };
      V vert(float4 v:POSITION, float2 uv:TEXCOORD0) { V o; o.w=TransformObjectToWorld(v.xyz); o.p=TransformWorldToHClip(o.w); o.uv=uv; o.f=ComputeFogFactor(o.p.z); o.r=mul(_RifVP,float4(o.w,1)); return o; }
      half4 frag(V i):SV_Target { float2 w=i.w.xz, aw=abs(w), tu=w/2.4; half3 m=SAMPLE_TEXTURE2D(_Mappa,sampler_Mappa,i.uv).rgb, q0=SAMPLE_TEXTURE2D(_Parquet,sampler_Parquet,tu).rgb; half us=(m.g-.5);
        half3 legno=lerp(half3(.95,1,1.07),half3(1.05,1,.92),q0.g)*(1+(q0.r/.8-1)*1.15)*(1+us*.16);
        // zone, righe e scritte: distanze in metri, bordo sempre di un pixel
        float af=max(max(fwidth(w.x),fwidth(w.y))*.75,.0012), dc=max(aw.x-4.5,aw.y-9);
        half3 c=dc<0?(aw.y<2.97?_Att.rgb:_Campo.rgb)*legno:_Fuori.rgb*(1+(q0.r/.8-1)*.55)*(1+us*.25);
        float r=max(dc,-(dc+.05)); r=min(r,max(abs(aw.y-2.975)-.025,aw.x-4.5)); r=min(r,max(aw.y-.025,aw.x-4.5)); float tr=aw.x-4.5; if (tr>0&&tr<1.75) { float k=frac(tr/.35)*.35; r=min(r,max(abs(aw.y-2.975)-.025,abs(k-.275)-.075)); } r=min(r,max(abs(aw.x-4.475)-.025,abs(aw.y-9.275)-.075));
        half ri=saturate(.5-r/af); float ds=(m.r-.5)*.25; half sc=saturate(.5+ds/af)*step(0,dc); half3 vern=half3(.80,.80,.78)*(1+(q0.r/.8-1)*.45)*(1+us*.20); c=lerp(c,vern,ri*(.96-saturate(-us)*.25)); c=lerp(c,vern*.80,sc*.92); c=lerp(c,c*1.10+.012,m.b*.55);
        half3 g=UnpackNormal(SAMPLE_TEXTURE2D(_Grana,sampler_Grana,tu)); half3 N=normalize(half3(g.x*.55,1,g.y*.55)); float3 Vd=GetWorldSpaceNormalizeViewDir(i.w);
        Light L=GetMainLight(TransformWorldToShadowCoord(i.w)); half ao=1; for (int k2=0;k2<26;k2++) { float4 q=_Piedi[k2]; float2 d=w-q.xy; ao*=1-q.z*exp(-dot(d,d)*q.w); }
        half sh=lerp(.20,1,L.shadowAttenuation); float2 lo=max(aw-float2(5.2,9.6),0); half pozza=.26+.74*exp(-dot(lo,lo)*.085); half3 o=c*(L.color*saturate(dot(N,L.direction))*sh+SampleSH(N)*lerp(1,ao,.9))*pozza*lerp(1,ao,.45);
        half ruv=saturate(.30+(q0.b-.5)*.5+us*.55+m.b*.5+sc*.1+ri*.12); half fr=(.040+.62*pow(1-saturate(Vd.y),4.6))*(1-ruv*.45); float2 u=i.r.xy/i.r.w*.5+.5+g.xy*.016*(1+ruv);
        half3 rf=min(SAMPLE_TEXTURE2D_LOD(_Riflesso,sampler_Riflesso,u,1.4+ruv*2.6).rgb,2.2)*.58+min(SAMPLE_TEXTURE2D_LOD(_Riflesso,sampler_Riflesso,u,4.6).rgb,1.4)*.42; o+=rf*fr*_RifK*ao;
        half3 H=normalize(L.direction+Vd); o+=pow(saturate(dot(N,H)),70)*.30*(1-ruv*.6)*L.color*sh*pozza; o=MixFog(o,i.f); return half4(o,1); }
      ENDHLSL }
    Pass { Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ZWrite On ColorMask R
      HLSLPROGRAM
      #pragma vertex vs
      #pragma fragment fs
      #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
      float4 vs(float4 v:POSITION):SV_POSITION { return TransformObjectToHClip(v.xyz); } half4 fs(float4 p:SV_POSITION):SV_Target { return p.z; }
      ENDHLSL }
  } }
