Shader "XGame/SurfaceFill" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_FillAmount ("Fill Amount", Range(0, 1)) = 1
		_FlipFillAmount ("Flip Fill Amount", Range(0, 1)) = 1
		_MaxValue ("_MaxValue", Range(-100, 100)) = 0
		_MinValue ("_MinValue", Range(-100, 100)) = 0
		_FillDir ("_FillDir", Vector) = (1,1,1,1)
		_Color ("Color Tint", Vector) = (1,1,1,1)
		_LightIntensity ("Light Intensity", Range(0, 2)) = 1
		_Shininess ("Shininess", Range(1, 100)) = 20
		_SpecularColor ("Specular Color", Vector) = (1,1,1,1)
		_NormalStrength ("Normal Strength", Range(0, 5)) = 1
		_NormalLightingInfluence ("Normal Lighting Influence", Range(0, 1)) = 1
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
		LOD 200
		CGPROGRAM
#pragma surface surf Standard
#pragma target 3.0

		sampler2D _MainTex;
		fixed4 _Color;
		struct Input
		{
			float2 uv_MainTex;
		};
		
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
			o.Albedo = c.rgb;
			o.Alpha = c.a;
		}
		ENDCG
	}
	Fallback "Diffuse"
}