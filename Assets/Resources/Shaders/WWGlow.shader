// Additive radial glow (canvas 'lighter' radial gradients: lamp tint, flashlight warmth). uv0 = centre, uv1 = (r, inner)
Shader "WW/Glow"
{
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            ZWrite Off ZTest Always Cull Off
            Blend One One
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct a2v { float4 pos : POSITION; float4 col : COLOR; float4 uv : TEXCOORD0; float4 uv1 : TEXCOORD1; };
            struct v2f { float4 pos : SV_POSITION; float4 col : COLOR; float2 w : TEXCOORD0; float4 c : TEXCOORD1; };
            v2f vert(a2v v) { v2f o; o.pos = UnityObjectToClipPos(v.pos); o.col = v.col; o.w = v.pos.xy; o.c = float4(v.uv.xy, v.uv1.xy); return o; }
            float4 frag(v2f i) : SV_Target
            {
                float d = length(i.w - i.c.xy); float k = saturate((d - i.c.w) / max(1e-4, i.c.z - i.c.w));
                float a = i.col.a * (1 - k);
                return float4(i.col.rgb * a, 0);
            }
            ENDHLSL
        }
    }
}
