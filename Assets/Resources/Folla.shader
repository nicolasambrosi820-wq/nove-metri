Shader "Nove/Folla" { // ogni persona cambia posa per conto suo, si alza ed esulta quando il pubblico si scalda
  Properties { _Atlante("Persone",2D)="white"{} _Ecc("Entusiasmo",Float)=0 _Ora("Ora",Float)=0 _Luce("Luce",Color)=(.6,.62,.7,1) }
  SubShader { Tags { "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" }
    Pass { Tags { "LightMode"="UniversalForward" } Cull Off AlphaToMask On
      HLSLPROGRAM
      #pragma vertex vert
      #pragma fragment frag
      #pragma multi_compile_fog
      #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
      CBUFFER_START(UnityPerMaterial) half4 _Luce; float _Ecc,_Ora; CBUFFER_END TEXTURE2D(_Atlante); SAMPLER(sampler_Atlante);
      struct A { float4 v:POSITION; float2 uv:TEXCOORD0; float4 d:TEXCOORD1; half4 c:COLOR; }; struct V { float4 p:SV_POSITION; float2 uv:TEXCOORD0; half4 c:TEXCOORD1; half f:TEXCOORD2; float3 w:TEXCOORD3; };
      V vert(A i) { V o; float ph=i.d.y, su=smoothstep(0,.18,_Ecc-i.d.z*.75); float t=_Ora*(1+ph*.4)+ph*40; float lento=floor(frac(t*.07)*2), svelto=su>.05 ? 4+floor(frac(t*.55+ph*3)*4) : 0; float batte=step(.45,_Ecc+ph*.4)*step(su,.05); float posa=su>.05 ? svelto : batte>.5 ? 2+floor(frac(t*2.6)*2) : lento; float3 v=i.v.xyz; v.y+=su*(.42+.10*abs(sin(t*4.5+ph*9)))+(1-su)*.012*sin(t*2); v.x+=(1-su)*.02*sin(t*.9+ph*7)*i.uv.y; o.p=TransformObjectToHClip(v); o.uv=float2((i.d.x+i.uv.x)/16,1-(posa+1-i.uv.y)/8); o.c=i.c; o.w=i.v.xyz; o.f=ComputeFogFactor(o.p.z); return o; }
      half4 frag(V i):SV_Target { half4 b=SAMPLE_TEXTURE2D_BIAS(_Atlante,sampler_Atlante,i.uv,-.6); clip(b.a-.42); half3 c=b.rgb*b.rgb*.35+b.rgb*.65; half alt=saturate((i.w.y-1.2)/5.2), on=sin(i.w.x*.16+i.w.z*.11+_Ora*.35); half3 lu=_Luce.rgb*lerp(1.9,.62,alt)*lerp(.75,1.25,i.uv.y*8-floor(i.uv.y*8))+lerp(half3(.30,.03,.10),half3(.03,.08,.36),smoothstep(-9,9,i.w.x+sin(i.w.z*.2+_Ora*.3)*4))*(.75+.9*_Ecc)*(.8+.35*on); c=lerp(dot(c,half3(.3,.6,.1)).xxx,c,.72); return half4(MixFog(c*lu*i.c.rgb,i.f),saturate((b.a-.42)/max(fwidth(b.a),1e-3)+.5)); }
      ENDHLSL }
  } }
