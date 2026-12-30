Shader "Nove/Segno" { // segnali a terra, scie, polvere
  Properties { _Solo("Solo alfa",Float)=0 _BaseMap("Forma",2D)="white"{} _Color("Colore",Color)=(1,1,1,1) [Enum(UnityEngine.Rendering.BlendMode)] _Dst("Dst",Float)=10 [Enum(UnityEngine.Rendering.CompareFunction)] _ZT("ZTest",Float)=4 }
  SubShader { Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
    Pass { Tags { "LightMode"="UniversalForward" } Cull Off ZWrite Off ZTest [_ZT] Blend SrcAlpha [_Dst] Offset -1,-1
      HLSLPROGRAM
      #pragma vertex vert
      #pragma fragment frag
      #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
      CBUFFER_START(UnityPerMaterial) float4 _BaseMap_ST; half4 _Color; float _Dst,_ZT,_Solo; CBUFFER_END TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); struct V { float4 p:SV_POSITION; float2 uv:TEXCOORD0; half4 c:TEXCOORD1; };
      V vert(float4 v:POSITION, float2 uv:TEXCOORD0, half4 c:COLOR) { V o; o.p=TransformObjectToHClip(v.xyz); o.uv=uv; o.c=c; return o; } half4 frag(V i):SV_Target { half4 t=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv); t.rgb=lerp(t.rgb,1,_Solo); return t*_Color*i.c; }
      ENDHLSL }
  } }
