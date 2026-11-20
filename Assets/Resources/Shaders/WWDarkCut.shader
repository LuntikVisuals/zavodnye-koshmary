// Darkness mask: canvas 'destination-out' of radial-gradient light shapes (exact stops from i_render.js radial()/lightGrad()).
Shader "WW/DarkCut"
{
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            ZWrite Off ZTest Always Cull Off
            Blend Zero OneMinusSrcAlpha
            ColorMask A
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct a2v { float4 pos : POSITION; float4 uv : TEXCOORD0; float4 uv1 : TEXCOORD1; };
            struct v2f { float4 pos : SV_POSITION; float2 w : TEXCOORD0; float4 c : TEXCOORD1; };
            v2f vert(a2v v) { v2f o; o.pos = UnityObjectToClipPos(v.pos); o.w = v.pos.xy; o.c = float4(v.uv.xy, v.uv1.xy); return o; }
            // c.xy centre, c.z radius (<=0: flat), c.w alpha * 10 + mode (mode 0 radial(), 1 lightGrad())
            float4 frag(v2f i) : SV_Target
            {
                float a = floor(i.c.w) / 1000.0; float mode = frac(i.c.w) > 0.25 ? 1 : 0;
                if (i.c.z <= 0) return float4(0, 0, 0, a);
                float d = saturate(length(i.w - i.c.xy) / i.c.z);
                float k = mode < 0.5 ? (d < 0.55 ? lerp(1, 0.75, d / 0.55) : lerp(0.75, 0, (d - 0.55) / 0.45))
                                     : (d < 0.7 ? lerp(1, 0.9, d / 0.7) : lerp(0.9, 0, (d - 0.7) / 0.3));
                return float4(0, 0, 0, a * k);
            }
            ENDHLSL
        }
    }
}
