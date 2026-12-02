// Additive slash drawn on a Screen Space Overlay canvas, AFTER the world
// camera and its lighting / post-process, so darkness cannot tint it.
Shader "WW/SlashUI"
{
    Properties
    {
        _MainTex ("Tex", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "Queue"="Overlay" "IgnoreProjector"="True" "RenderType"="Transparent" "CanvaskItem"="True" "PreviewType"="Plane" }
        Cull Off ZWrite Off ZTest Always
        Blend One One
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _Color;
            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 texcoord : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.color = v.color * _Color;
                return o;
            }
            fixed4 frag (v2f i) : SV_Target
            {
                // R = white-core mask, A = coverage. Edge uses vertex/material tint.
                fixed4 t = tex2D(_MainTex, i.uv);
                float3 edge = i.color.rgb;
                float3 core = float3(1.25, 1.25, 1.22);
                float3 rgb = lerp(edge, core, saturate(t.r));
                float a = t.a * i.color.a;
                return fixed4(rgb * a, a);
            }
            ENDCG
        }
    }
}
