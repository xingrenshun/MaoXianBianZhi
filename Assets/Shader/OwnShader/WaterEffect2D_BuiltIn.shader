Shader "Custom/WaterEffect2D_Unscaled"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _WaveSpeed ("Wave Speed", Float) = 1.0
        _WaveStrength ("Wave Strength", Float) = 0.02
        _Frequency ("Wave Frequency", Float) = 20.0
        _UnscaledTime ("Unscaled Time", Float) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType"="Transparent" }
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _WaveSpeed;
            float _WaveStrength;
            float _Frequency;
            float _UnscaledTime;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float time = _UnscaledTime * _WaveSpeed;

                float2 uv = i.uv;
                uv.y += sin((uv.x + time) * _Frequency) * _WaveStrength;
                uv.x += cos((uv.y + time) * _Frequency) * _WaveStrength;

                fixed4 col = tex2D(_MainTex, uv);
                return col * i.color;
            }
            ENDCG
        }
    }
}
