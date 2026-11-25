// WW engine graphics: textured additive light (explored-area glow, cookies)
Shader "WW/TexLight"
{
    Properties { _MainTex("Tex", 2D) = "white" {} _Color("Color", Color) = (1,1,1,1) }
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
            sampler2D _MainTex; half4 _Color;
            struct A { float4 pos : POSITION; float2 uv : TEXCOORD0; };
            struct V { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert(A i) { V o; o.pos = UnityObjectToClipPos(i.pos); o.uv = i.uv; return o; }
            half4 frag(V i) : SV_Target { return half4(tex2D(_MainTex, i.uv).rgb * _Color.rgb * _Color.a, 1); }
            ENDHLSL
        }
    }
}
