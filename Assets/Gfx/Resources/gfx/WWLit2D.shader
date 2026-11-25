// WW engine graphics: surface lit by the WW light buffer (_WWLightTex, screen space) + normal-map relief towards the main light.
// Vertex colour + _Color tint, frame rect for sprite-sheet animation, optional emission (added after lighting),
// blend factors selectable (premultiplied for Skia canvas layers).
Shader "WW/Lit2D"
{
    Properties
    {
        _MainTex("Diffuse", 2D) = "white" {}
        _NormalMap("Normal Map", 2D) = "bump" {}
        _EmisTex("Emission", 2D) = "black" {}
        _Color("Tint", Color) = (1,1,1,1)
        _EmisColor("Emission tint", Color) = (1,1,1,1)
        _UVRect("Frame rect", Vector) = (0,0,1,1)
        _Relief("Normal relief", Range(0,1)) = 0.55
        _Wet("Wetness", Range(0,1)) = 0
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend("Src", Float) = 5
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend("Dst", Float) = 10
    }
    SubShader
    {
        Tags {"Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend [_SrcBlend] [_DstBlend], One OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        Pass
        {
            Tags { "LightMode" = "Universal2D" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_NormalMap); SAMPLER(sampler_NormalMap);
            TEXTURE2D(_EmisTex); SAMPLER(sampler_EmisTex);
            TEXTURE2D(_WWLightTex); SAMPLER(sampler_WWLightTex);
            float4 _WWMainLight;   // world x, y (unity), radius, strength
            float4 _WWLightFlip;   // x: flip v of the light buffer
            float _WWLightK;      // light buffer scale (0.5 when stored in 8 bit)
            CBUFFER_START(UnityPerMaterial)
            half4 _Color; half4 _EmisColor; float4 _UVRect; half _Relief; half _Wet; float _SrcBlend; float _DstBlend;
            CBUFFER_END
            struct A { float3 positionOS : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Vr { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float4 sp : TEXCOORD1; half4 color : COLOR; float2 wp : TEXCOORD2; };
            Vr vert(A i)
            {
                Vr o = (Vr)0;
                float3 w = TransformObjectToWorld(i.positionOS);
                o.positionCS = TransformWorldToHClip(w);
                o.sp = ComputeScreenPos(o.positionCS);
                o.uv = _UVRect.xy + i.uv * _UVRect.zw;
                o.color = i.color * _Color; o.wp = w.xy;
                return o;
            }
            half4 frag(Vr i) : SV_Target
            {
                half4 main = i.color * SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                if (main.a <= 0.001) discard;
                float2 suv = i.sp.xy / i.sp.w; if (_WWLightFlip.x > 0.5) suv.y = 1 - suv.y;
                half3 light = SAMPLE_TEXTURE2D(_WWLightTex, sampler_WWLightTex, suv).rgb / max(0.25, _WWLightK);
                // soft shoulder: overlapping lights never wash surfaces out (the original caps visibility at full colour)
                light = light < 0.85 ? light : 0.85 + (light - 0.85) / (1.0 + (light - 0.85) * 3.0);
                // relief: normal map lit from the main light (player's flashlight) with a fixed height
                half3 n = UnpackNormal(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, i.uv));
                float3 L = normalize(float3(_WWMainLight.xy - i.wp, 70.0));
                half ndl = saturate(dot(n, L));
                half fall = saturate(1.0 - length(_WWMainLight.xy - i.wp) / max(1.0, _WWMainLight.z));
                half relief = lerp(1.0, 0.35 + ndl * 0.9, _Relief * _WWMainLight.w * (0.35 + 0.65 * fall));
                half3 c = main.rgb * light * relief;
                c += SAMPLE_TEXTURE2D(_EmisTex, sampler_EmisTex, i.uv).rgb * _EmisColor.rgb * _EmisColor.a * main.a;
                // premultiplied (Skia canvas) materials: rgb already carries alpha
                return half4(c, main.a);
            }
            ENDHLSL
        }
    }
}
