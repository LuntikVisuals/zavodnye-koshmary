// Additive unlit (slash / hit flash). Ignores the WW light buffer so the motion
// stays readable on a dark map. Drawn in the Universal2D pass at a high queue
// so it lands after lit characters and the light multiply.
Shader "WW/Unlit"
{
    Properties
    {
        _MainTex("Tex", 2D) = "white" {}
        _Color("Color", Color) = (1,1,1,1)
        _UVRect("Frame rect", Vector) = (0,0,1,1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent+80" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
        Blend One One
        Cull Off
        ZWrite Off
        ZTest Always
        Pass
        {
            Tags { "LightMode" = "Universal2D" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
            float4 _Color; float4 _UVRect;
            CBUFFER_END
            struct A { float4 pos : POSITION; float2 uv : TEXCOORD0; };
            struct V { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert(A v)
            {
                V o;
                o.pos = TransformObjectToHClip(v.pos.xyz);
                float4 r = _UVRect;
                if (r.z < 1e-4 || r.w < 1e-4) r = float4(0, 0, 1, 1);
                o.uv = r.xy + v.uv * r.zw;
                return o;
            }
            float4 frag(V i) : SV_Target
            {
                // R = white-core mask, A = coverage. Edge uses _Color (killer tint).
                float4 t = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                float3 edge = _Color.rgb;
                float3 core = float3(1.25, 1.25, 1.22);
                float3 rgb = lerp(edge, core, saturate(t.r));
                float a = t.a * _Color.a;
                return float4(rgb * a, a);
            }
            ENDHLSL
        }
    }
}
