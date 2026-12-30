Shader "Nove/Base" { // superfici del palazzetto e pallone
  Properties { _BaseMap("Colore",2D)="white"{} _BumpMap("Rilievo",2D)="bump"{} _Color("Tinta",Color)=(1,1,1,1) _Emi("Luce propria",Color)=(0,0,0,0) _Smooth("Lucido",Float)=.4 _Metal("Metallo",Float)=0 _Scorre("Scorre",Float)=0 _Rim("Bordo",Float)=0 [Enum(UnityEngine.Rendering.BlendMode)] _Src("Src",Float)=1 [Enum(UnityEngine.Rendering.BlendMode)] _Dst("Dst",Float)=0 _ZW("ZW",Float)=1 [Enum(UnityEngine.Rendering.CullMode)] _Cull("Facce",Float)=2 _Colpo("Colpo rete",Vector)=(0,2,0,9) _Sch("Schiaccia",Vector)=(0,1,0,0) }
  SubShader { Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
    HLSLINCLUDE
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    CBUFFER_START(UnityPerMaterial) float4 _BaseMap_ST,_Colpo,_Sch; half4 _Color,_Emi; float _Smooth,_Metal,_Scorre,_Rim,_Src,_Dst,_ZW,_Cull; CBUFFER_END
    float3 Onda(float3 w) { if (_Colpo.w<3) { float d=distance(float2(w.x,w.y),_Colpo.xy); w.z+=_Colpo.z*exp(-_Colpo.w*3.2)*cos(_Colpo.w*17-d*2.2)*exp(-d*.75)*(1-smoothstep(4.2,4.75,abs(w.x))); } return w; }
    float3 Molle(float3 v) { return v+_Sch.xyz*dot(v,_Sch.xyz)*_Sch.w-(v-_Sch.xyz*dot(v,_Sch.xyz))*_Sch.w*.4; }
    ENDHLSL
    Pass { Name "ForwardLit" Tags { "LightMode"="UniversalForward" } Cull [_Cull] Blend [_Src] [_Dst] ZWrite [_ZW]
      HLSLPROGRAM
      #pragma vertex vert
      #pragma fragment frag
      #pragma target 3.5
      #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
      #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
      #pragma multi_compile_fog
      #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
      TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
      struct A { float4 v:POSITION; float3 n:NORMAL; float4 t:TANGENT; float2 uv:TEXCOORD0; half4 c:COLOR; }; struct V { float4 p:SV_POSITION; float2 uv:TEXCOORD0; float3 w:TEXCOORD1; half3 n:TEXCOORD2; half4 t:TEXCOORD3; half4 c:TEXCOORD4; half f:TEXCOORD5; };
      V vert(A i) { V o; o.w=Onda(TransformObjectToWorld(Molle(i.v.xyz))); o.p=TransformWorldToHClip(o.w); o.n=TransformObjectToWorldNormal(i.n); o.t=half4(TransformObjectToWorldDir(i.t.xyz),i.t.w); o.uv=TRANSFORM_TEX(i.uv,_BaseMap)+float2(_Time.y*_Scorre,0); o.c=i.c; o.f=ComputeFogFactor(o.p.z); return o; }
      half4 frag(V i, FRONT_FACE_TYPE face:FRONT_FACE_SEMANTIC):SV_Target { half4 b=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv)*_Color*i.c; half3 N0=normalize(i.n)*IS_FRONT_VFACE(face,1,-1); half3 nt=UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,i.uv)); half3 T=normalize(i.t.xyz+half3(1e-4,0,0)); half3 N=normalize(nt.x*T+nt.y*cross(N0,T)*i.t.w+nt.z*N0);
        InputData d=(InputData)0; d.positionWS=i.w; d.normalWS=N; d.viewDirectionWS=GetWorldSpaceNormalizeViewDir(i.w); d.shadowCoord=TransformWorldToShadowCoord(i.w); d.bakedGI=SampleSH(N); d.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.p); d.shadowMask=1; SurfaceData s=(SurfaceData)0; s.albedo=b.rgb; s.smoothness=_Smooth; s.metallic=_Metal; s.occlusion=1; s.alpha=b.a; s.emission=_Emi.rgb*b.rgb; half4 c=UniversalFragmentPBR(d,s); c.rgb+=pow(1-saturate(dot(N,d.viewDirectionWS)),3)*_Rim*b.rgb; c.rgb=MixFog(c.rgb,i.f); return half4(c.rgb,b.a); }
      ENDHLSL }
    Pass { Name "ShadowCaster" Tags { "LightMode"="ShadowCaster" } ZWrite On ColorMask 0 Cull Off
      HLSLPROGRAM
      #pragma vertex vs
      #pragma fragment fs
      #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
      float3 _LightDirection; struct A { float4 v:POSITION; float3 n:NORMAL; };
      float4 vs(A i):SV_POSITION { return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(Onda(TransformObjectToWorld(i.v.xyz)),TransformObjectToWorldNormal(i.n),_LightDirection))); } half4 fs():SV_Target { return 0; }
      ENDHLSL }
    Pass { Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ZWrite On ColorMask R Cull [_Cull]
      HLSLPROGRAM
      #pragma vertex vs
      #pragma fragment fs
      float4 vs(float4 v:POSITION):SV_POSITION { return TransformObjectToHClip(v.xyz); } half4 fs(float4 p:SV_POSITION):SV_Target { return p.z; }
      ENDHLSL }
  } }
