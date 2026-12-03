Shader "Custom/MovingDotsOverlay"
{
    Properties
    {
        _MainTex ("Base (RGB)", 2D) = "white" {}
        _Speed ("Dot Scroll Speed", Float) = 1
        _GlowColor ("Glow Color", Color) = (0.2, 0.8, 1, 1)
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 200

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _Speed;
            fixed4 _GlowColor;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 uv = i.uv;

                // Scroll animation
                uv.y += _Time.y * _Speed;

                // Sample base texture
                fixed4 col = tex2D(_MainTex, i.uv);

                // Create fake moving sparkles
                float sparkle = sin(uv.y * 50 + _Time.y * 5);
                sparkle = saturate(sparkle);
                col.rgb += sparkle * _GlowColor.rgb;

                return col;
            }
            ENDCG
        }
    }
}
