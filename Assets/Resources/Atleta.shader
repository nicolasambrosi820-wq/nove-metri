Shader "Nove/Atleta" {
  Properties { _BaseMap("Colore",2D)="white"{} _BumpMap("Rilievo",2D)="bump"{} _SpecMap("Lucido",2D)="black"{} _MaskMap("Maschera",2D)="black"{} _Decal("Stampe",2D)="black"{}
    _C1("Maglia",Color)=(0,.2,.8,1) _C2("Bordi",Color)=(1,.8,0,1) _C3("Fianchi",Color)=(0,.1,.4,1) _CN("Numeri",Color)=(1,1,1,1) _CS("Pantaloncini",Color)=(.05,.1,.3,1) _Skin("Pelle",Color)=(1,1,1,1) _Parte("Parte",Float)=0 _Cutoff("Taglio",Float)=.4 _Sudore("Sudore",Float)=.3 [Enum(UnityEngine.Rendering.CullMode)] _Cull("Facce",Float)=2 }
  SubShader { Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
    HLSLINCLUDE
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    CBUFFER_START(UnityPerMaterial) float4 _BaseMap_ST; half4 _C1,_C2,_C3,_CN,_CS,_Skin; float _Parte,_Cutoff,_Sudore,_Cull; CBUFFER_END
    TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap); TEXTURE2D(_SpecMap); TEXTURE2D(_MaskMap); TEXTURE2D(_Decal); SAMPLER(sampler_Decal);
    ENDHLSL
    Pass { Name "ForwardLit" Tags { "LightMode"="UniversalForward" } Cull [_Cull] AlphaToMask Off
      HLSLPROGRAM
      #pragma vertex vert
      #pragma fragment frag
      #pragma target 3.5
      #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
      #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
      #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
      #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
      #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
      #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
      #pragma multi_compile_instancing
      #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
      struct A { float4 v:POSITION; float3 n:NORMAL; float4 t:TANGENT; float2 uv:TEXCOORD0; half4 c:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
      struct V { float4 p:SV_POSITION; float2 uv:TEXCOORD0; float3 w:TEXCOORD1; half3 n:TEXCOORD2; half4 t:TEXCOORD3; half4 c:TEXCOORD4; UNITY_VERTEX_OUTPUT_STEREO };
      V vert(A i) { V o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); VertexPositionInputs P=GetVertexPositionInputs(i.v.xyz); VertexNormalInputs N=GetVertexNormalInputs(i.n,i.t); o.p=P.positionCS; o.w=P.positionWS; o.n=N.normalWS; o.t=half4(N.tangentWS,i.t.w*GetOddNegativeScale()); o.uv=i.uv; o.c=i.c; return o; }
      half inR(float2 u,float4 r){ return step(r.x,u.x)*step(u.x,r.z)*step(r.y,u.y)*step(u.y,r.w); }
      half4 frag(V i, FRONT_FACE_TYPE face:FRONT_FACE_SEMANTIC):SV_Target {
        half4 b=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv); half3 nt=UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,i.uv)); half sp=SAMPLE_TEXTURE2D(_SpecMap,sampler_BaseMap,i.uv).g; half4 m=SAMPLE_TEXTURE2D(_MaskMap,sampler_BaseMap,i.uv);
        half pelle=1, liscio=.36+sp*.22+_Sudore*.12, ao=1; half3 col=b.rgb; half spec=.04;
        if (_Parte<.5) { // maglia e braccia
          half k=m.r, zo=m.a; float2 u=i.uv; half3 nero=zo<.25?_C1.rgb:zo<.75?_CS.rgb:_C1.rgb, bian=zo<.25?_C3.rgb:zo<.75?_C2.rgb:half3(.86,.86,.86); half3 kit=lerp(nero,bian,m.b); kit=lerp(kit,_C2.rgb,m.g);
          float4 rb=float4(.375,.585,.625,.80), rf=float4(.375,.225,.625,.475); half dk=inR(u,rb)+inR(u,rf); if (dk>.5) { float2 q=inR(u,rb)>.5 ? float2((rb.z-u.x)/(rb.z-rb.x),.5+.5*(rb.w-u.y)/(rb.w-rb.y)) : float2((u.x-rf.x)/(rf.z-rf.x),.5*(u.y-rf.y)/(rf.w-rf.y)); half d=SAMPLE_TEXTURE2D(_Decal,sampler_Decal,q).r; kit=lerp(kit,_CN.rgb,d); }
          half pie=b.g*b.g*4.6; half gp=i.c.g; col=lerp(b.rgb*_Skin.rgb,kit*lerp(1,pie,.85),k); col=lerp(col,half3(.022,.023,.027)*(.85+.15*sin(u.y*1500)),smoothstep(.45,.55,gp)); pelle=(1-k)*(1-gp); liscio=lerp(liscio,.26,max(k,gp));
        } else if (_Parte<1.5) { col=lerp(b.rgb,_C1.rgb*.8,m.a); pelle=0; liscio=.42; }
        else if (_Parte<2.5) { col=b.rgb*_Skin.rgb; }
        else { clip(b.a-_Cutoff); pelle=0; liscio=.38; }
        half3 N0=normalize(i.n)*IS_FRONT_VFACE(face,1,-1); half3 T=normalize(i.t.xyz), Bt=cross(N0,T)*i.t.w; half3 N=normalize(nt.x*T+nt.y*Bt+nt.z*N0); half3 Vd=GetWorldSpaceNormalizeViewDir(i.w);
        InputData d=(InputData)0; d.positionWS=i.w; d.normalWS=N; d.viewDirectionWS=Vd; d.shadowCoord=TransformWorldToShadowCoord(i.w); d.bakedGI=SampleSH(N); d.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.p); d.shadowMask=half4(1,1,1,1);
        SurfaceData s=(SurfaceData)0; s.albedo=col; s.smoothness=saturate(liscio); s.occlusion=ao; s.alpha=1; s.metallic=0; half4 c=UniversalFragmentPBR(d,s);
        // la luce entra nella pelle: passaggio luce-ombra rosso e morbido, bordi vivi
        Light L=GetMainLight(d.shadowCoord,i.w,1); half3 Ns=normalize(lerp(N,N0,.6)); half nl=dot(Ns,L.direction); half3 wr=half3(.42,.16,.08); half3 sk=saturate((nl+wr)/((1+wr)*(1+wr)))-saturate(nl)*half3(1,1,1); c.rgb+=max(0,sk)*col*L.color*pelle*lerp(.35,1,L.shadowAttenuation)*.9; half fr=pow(1-saturate(dot(N,Vd)),4); c.rgb+=fr*pelle*col*half3(.55,.22,.14)*d.bakedGI*1.2;
        return half4(c.rgb,1);
      }
      ENDHLSL }
    Pass { Name "ShadowCaster" Tags { "LightMode"="ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0 Cull [_Cull]
      HLSLPROGRAM
      #pragma vertex vs
      #pragma fragment fs
      #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
      #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
      float3 _LightDirection, _LightPosition; struct A { float4 v:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; }; struct V { float4 p:SV_POSITION; float2 uv:TEXCOORD0; };
      V vs(A i) { V o; float3 w=TransformObjectToWorld(i.v.xyz), n=TransformObjectToWorldNormal(i.n);
        #if _CASTING_PUNCTUAL_LIGHT_SHADOW
        float3 l=normalize(_LightPosition-w);
        #else
        float3 l=_LightDirection;
        #endif
        o.p=ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(w,n,l))); o.uv=i.uv; return o; }
      half4 fs(V i):SV_Target { if (_Parte>2.5) clip(SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).a-_Cutoff); return 0; }
      ENDHLSL }
    Pass { Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ZWrite On ColorMask R Cull [_Cull]
      HLSLPROGRAM
      #pragma vertex vs
      #pragma fragment fs
      struct A { float4 v:POSITION; float2 uv:TEXCOORD0; }; struct V { float4 p:SV_POSITION; float2 uv:TEXCOORD0; }; V vs(A i) { V o; o.p=TransformObjectToHClip(i.v.xyz); o.uv=i.uv; return o; } half4 fs(V i):SV_Target { if (_Parte>2.5) clip(SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).a-_Cutoff); return i.p.z; }
      ENDHLSL }
    Pass { Name "DepthNormals" Tags { "LightMode"="DepthNormals" } ZWrite On Cull [_Cull]
      HLSLPROGRAM
      #pragma vertex vs
      #pragma fragment fs
      struct A { float4 v:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; }; struct V { float4 p:SV_POSITION; float2 uv:TEXCOORD0; half3 n:TEXCOORD1; }; V vs(A i) { V o; o.p=TransformObjectToHClip(i.v.xyz); o.uv=i.uv; o.n=TransformObjectToWorldNormal(i.n); return o; } half4 fs(V i):SV_Target { if (_Parte>2.5) clip(SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).a-_Cutoff); return half4(normalize(i.n),0); }
      ENDHLSL }
  } }
