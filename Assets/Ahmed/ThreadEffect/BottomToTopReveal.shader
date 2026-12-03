Shader "Custom/BottomToTopReveal"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        _Fill ("Fill Amount", Range(0,1)) = 0
        _Color ("Tint Color", Color) = (1,1,1,1)
        _MinY ("Min Y", Float) = -0.5     // bottom bound of mesh (local space)
        _MaxY ("Max Y", Float) = 0.5      // top bound of mesh (local space)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _Fill;
            float4 _Color;
            float _MinY;
            float _MaxY;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float localY : TEXCOORD1;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.localY = v.vertex.y;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv) * _Color;

                // normalize y between 0..1 using min/max
                float height01 = saturate((i.localY - _MinY) / (_MaxY - _MinY));

                // visible when height <= fill
                float mask = step(height01, _Fill);

                col.a *= mask;
                return col;
            }
            ENDCG
        }
    }
}
