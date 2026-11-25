// WW engine graphics: one light fan (visibility polygon) accumulated additively into the light buffer.
// uv0 = (offset from the light centre x, y (world px), radius, falloff power), uv1 = (cos outer, cos inner, inner radius frac, 0), normal = cone direction
Shader "WW/Light"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" }
        Blend One One
        ZWrite Off ZTest Always Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct A { float4 pos : POSITION; float4 col : COLOR; float4 a : TEXCOORD0; float4 b : TEXCOORD1; float3 nd : NORMAL; };
            struct V { float4 pos : SV_POSITION; float4 col : COLOR; float4 a : TEXCOORD0; float4 b : TEXCOORD1; float2 dir : TEXCOORD2; };
            V vert(A i) { V o; o.pos = UnityObjectToClipPos(i.pos); o.col = i.col; o.a = i.a; o.b = i.b; o.dir = i.nd.xy; return o; }
            float _WWLightDbg; float _WWLightK;
            float4 frag(V i) : SV_Target
            {
                if (_WWLightDbg > 0.5 && _WWLightDbg < 1.5) return float4(i.a.z / 1000, i.a.w / 10, i.b.x, 1);
                if (_WWLightDbg > 1.5 && _WWLightDbg < 2.5) return float4(abs(i.a.xy) / 1000, i.col.a / 10, 1);
                float d = length(i.a.xy); float r = i.a.z;
                // the original's radial(): 1 at the centre, 0.75 at 55 % of the radius, 0 at the edge (same readability)
                float tt = saturate(d / r);
                float k = tt < 0.55 ? 1.0 - 0.25 * tt / 0.55 : 0.75 * (1.0 - (tt - 0.55) / 0.45);
                k = pow(max(k, 1e-5), max(0.6, i.a.w * 0.7));
                float c = dot(i.a.xy / max(d, 1e-3), i.dir);
                float cone = i.b.x < -1.5 ? 1.0 : saturate((c - i.b.x) / max(1e-3, i.b.y - i.b.x));
                cone = d < 6.0 ? 1.0 : cone;
                return float4(i.col.rgb * (k * cone * i.col.a * _WWLightK), 1);
            }
            ENDHLSL
        }
    }
}
