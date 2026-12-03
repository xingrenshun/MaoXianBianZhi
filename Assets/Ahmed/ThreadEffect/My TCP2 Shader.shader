Shader "Toony Colors Pro 2/User/My TCP2 Shader With Dissolve"
{
    Properties
    {
        [Enum(Both,0, Back,1, Front,2)] _Cull ("Render Face", Float) = 0
        [TCP2ToggleNoKeyword] _ZWrite ("Depth Write", Float) = 1
        [HideInInspector] _RenderingMode ("rendering mode", Float) = 0
        [HideInInspector] _SrcBlend ("blending source", Float) = 1
        [HideInInspector] _DstBlend ("blending destination", Float) = 0

        [TCP2Separator] [TCP2HeaderHelp(Base)] _Color ("Color", Vector) = (1,1,1,1)
        [TCP2ColorNoAlpha] _HColor ("Highlight Color", Vector) = (0.75,0.75,0.75,1)
        [TCP2ColorNoAlpha] _SColor ("Shadow Color", Vector) = (0.2,0.2,0.2,1)
        _MainTex ("Albedo", 2D) = "white" {}

        [TCP2Separator] [TCP2Header(Ramp Shading)] _RampThreshold ("Threshold", Range(0.01, 1)) = 0.5
        _RampSmoothing ("Smoothing", Range(0.001, 1)) = 0.5

        [TCP2Separator] [TCP2HeaderHelp(Specular)] [TCP2ColorNoAlpha] _SpecularColor ("Specular Color", Vector) = (0.5,0.5,0.5,1)
        _SpecularSmoothness ("Smoothness", Float) = 0.2

        [TCP2Separator] [TCP2HeaderHelp(Rim Lighting)] [Toggle(TCP2_RIM_LIGHTING)] _UseRim ("Enable Rim Lighting", Float) = 0
        [TCP2ColorNoAlpha] _RimColor ("Rim Color", Vector) = (0.8,0.8,0.8,0.5)
        _RimMinVert ("Rim Min", Range(0, 2)) = 0.5
        _RimMaxVert ("Rim Max", Range(0, 2)) = 1

        [TCP2Separator] [TCP2HeaderHelp(Reflections)] [NoScaleOffset] _Cube ("Reflection Cubemap", Cube) = "black" {}
        [TCP2ColorNoAlpha] _ReflectionCubemapColor ("Color", Vector) = (0.3254717,0.7979886,1,1)
        _ReflectionCubemapRoughness ("Cubemap Roughness", Range(0, 1)) = 0.5
        _FresnelMin ("Fresnel Min", Range(0, 2)) = 2
        _FresnelMax ("Fresnel Max", Range(0, 2)) = 2

        [TCP2Separator] [TCP2HeaderHelp(Normal Mapping)] [Toggle(_NORMALMAP)] _UseNormalMap ("Enable Normal Mapping", Float) = 0
        [NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
        _BumpScale ("Scale", Float) = 1

        [TCP2Separator] [HideInInspector] __dummy__ ("unused", Float) = 0

        // Dissolve Properties
        _FillAmount ("Fill Amount", Float) = -2.0
        _Smoothness ("Smoothness", Float) = 0.1
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        // ✅ Respect material's Cull setting
        Cull [_Cull]

        CGPROGRAM
        #pragma surface surf Standard vertex:vert addshadow
        #pragma target 3.0

        sampler2D _MainTex;
        fixed4 _Color;

        float _FillAmount;
        float _Smoothness;

        struct Input
        {
            float2 uv_MainTex;
            float3 worldPos;
            float3 localPos;
        };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.uv_MainTex = v.texcoord;
            o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
            o.localPos = v.vertex.xyz;
        }

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            // Dissolve by local Y
            float dissolve = smoothstep(_FillAmount, _FillAmount + _Smoothness, IN.localPos.y);

            // Clip (discard) when dissolve not reached
            clip(dissolve - 0.001);

            fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            o.Albedo = c.rgb;
            o.Alpha = c.a;
        }
        ENDCG
    }

    Fallback "Diffuse"
    // CustomEditor "ToonyColorsPro.ShaderGenerator.MaterialInspector_SG2"
}
