// WW engine graphics: 2D lit surface for the URP 2D renderer (lights, normal maps, shadows).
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
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #pragma vertex vert
            #pragma fragment frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightShared.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/CombinedShapeLightShared.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_NormalMap); SAMPLER(sampler_NormalMap);
            TEXTURE2D(_EmisTex); SAMPLER(sampler_EmisTex);
            CBUFFER_START(UnityPerMaterial)
            half4 _Color; half4 _EmisColor; float4 _UVRect; half _Wet;
            CBUFFER_END
            struct A { float3 positionOS : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Vr { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; half2 lightingUV : TEXCOORD1; half4 color : COLOR; };
            Vr vert(A i)
            {
                Vr o = (Vr)0;
                o.positionCS = TransformObjectToHClip(i.positionOS);
                o.uv = _UVRect.xy + i.uv * _UVRect.zw;
                o.lightingUV = half2(ComputeScreenPos(o.positionCS / o.positionCS.w).xy);
                o.color = i.color * _Color;
                return o;
            }
            half4 frag(Vr i) : SV_Target
            {
                half4 main = i.color * SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                SurfaceData2D s; InputData2D d;
                InitializeSurfaceData(main.rgb, main.a, 1, half3(0,0,1), s);
                InitializeInputData(i.uv, i.lightingUV, d);
                half4 c = CombinedShapeLightShared(s, d);
                half3 e = SAMPLE_TEXTURE2D(_EmisTex, sampler_EmisTex, i.uv).rgb * _EmisColor.rgb * _EmisColor.a;
                c.rgb += e * main.a;
                return c;
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode" = "NormalsRendering"}
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/NormalsRenderingShared.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_NormalMap); SAMPLER(sampler_NormalMap);
            CBUFFER_START(UnityPerMaterial)
            half4 _Color; half4 _EmisColor; float4 _UVRect; half _Wet;
            CBUFFER_END
            struct A { float3 positionOS : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Vr { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; half3 n : TEXCOORD1; half3 t : TEXCOORD2; half3 b : TEXCOORD3; };
            Vr vert(A i)
            {
                Vr o = (Vr)0;
                o.positionCS = TransformObjectToHClip(i.positionOS);
                o.uv = _UVRect.xy + i.uv * _UVRect.zw;
                o.color = i.color * _Color;
                o.n = TransformObjectToWorldDir(float3(0,0,-1));
                o.t = TransformObjectToWorldDir(float3(1,0,0));
                o.b = cross(o.n, o.t) * -1;
                return o;
            }
            half4 frag(Vr i) : SV_Target
            {
                half4 main = i.color * SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                half3 nts = UnpackNormal(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, i.uv));
                nts.xy *= (1 + _Wet * 0.6);
                return NormalsRenderingShared(main, normalize(nts), i.t, i.b, i.n);
            }
            ENDHLSL
        }
    }
}
