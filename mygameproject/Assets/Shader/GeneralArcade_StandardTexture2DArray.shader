Shader "GeneralArcade/StandardTexture2DArray" {
	Properties {
		_MainTexArray ("Albedo Texture Array", 2DArray) = "" {}
		_SencondTex ("Second Texture", 2D) = "white" {}
		_TexIndex ("Texture Array Index", Float) = 0
		_NormalScale ("Normal Scale", Float) = 1
		_YVectorInvert ("Y Vector Value", Range(0, 1)) = 0
		_Metallic ("Metallic", Range(0, 1)) = 1
		_Smoothness ("Smoothness", Range(0, 1)) = 1
	}
	// Restored by RipFix: the ripped export only had a placeholder for this shader.
	// Rebuilt as a lit Standard-style shader using the original properties (special effects simplified).
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		Cull Back
		LOD 200

		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma require 2darray
		#pragma target 3.5
		

		UNITY_DECLARE_TEX2DARRAY(_MainTexArray);
		float _TexIndex;
		sampler2D _SencondTex;

		struct Input {
			float2 uv_SencondTex;
		};

		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			fixed4 c = UNITY_SAMPLE_TEX2DARRAY(_MainTexArray, float3(IN.uv_SencondTex, _TexIndex));
			o.Albedo = c.rgb;
			o.Metallic = 0;
			o.Smoothness = saturate(0.15);
			o.Alpha = c.a;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
