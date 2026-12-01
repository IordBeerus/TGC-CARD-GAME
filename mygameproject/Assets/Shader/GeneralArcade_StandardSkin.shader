Shader "GeneralArcade/StandardSkin" {
	Properties {
		_Skin_Texture ("Skin Texture (fallback when atlas not bound)", 2D) = "white" {}
		[NoScaleOffset] _Skin_TexArray ("Skin Texture Array", 2DArray) = "white" {}
		_SecondTex ("Second Texture", 2D) = "white" {}
		_NormalScale ("Normal Scale", Float) = 1
		_YVectorInvert ("Y Vector Value", Range(0, 1)) = 0
		_Smoothness ("Smoothness", Range(0, 1)) = 1
		_AmbientLightColor ("Ambient light color", Vector) = (1,1,1,1)
		_AmbientLightIntensity ("Ambient light intensity", Range(0, 8)) = 0
	}
	// Restored by RipFix (character pass): rebuilt from the original properties for the built-in pipeline.
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		LOD 200
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0
		sampler2D _Skin_Texture;
		struct Input { float2 uv_Skin_Texture; };
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			o.Albedo = tex2D(_Skin_Texture, IN.uv_Skin_Texture).rgb;
			o.Metallic = 0;
			o.Smoothness = 0.3;
			o.Alpha = 1;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
