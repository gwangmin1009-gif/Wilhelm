Shader "Nightwire/Flat" {
 SubShader {
  Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
  Pass {
   Tags { "LightMode"="Universal2D" }
   Blend SrcAlpha OneMinusSrcAlpha
   Cull Off ZWrite Off ZTest Always
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
   struct InVert {float3 pos : POSITION; half4 color : COLOR;};
   struct Vary {float4 pos : SV_POSITION; half4 color : COLOR;};
   Vary vert(InVert v){
       Vary o;
       o.pos=TransformObjectToHClip(v.pos);
       o.color=v.color;
       #if !defined(UNITY_COLORSPACE_GAMMA)
       o.color.rgb=SRGBToLinear(o.color.rgb);
       #endif
       return o;
   }
   half4 frag(Vary i):SV_Target{return i.color;}
   ENDHLSL
  }
 }
}