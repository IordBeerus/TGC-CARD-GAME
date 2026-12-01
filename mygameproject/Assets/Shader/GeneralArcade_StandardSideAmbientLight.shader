Shader "GeneralArcade/StandardSideAmbientLight" {
	Properties {
		_Base ("Base (RGB)", 2D) = "white" {}
		_SecondTex ("Second (RGB)", 2D) = "white" {}
		_YVectorInvert ("Y Vector Value", Range(0, 1)) = 0
		_NormalScale ("Normal Scale", Float) = 1
		_Metallic ("Metallic", Range(0, 1)) = 1
		_Smoothness ("Smoothness", Range(0, 1)) = 0.8
		_SideLightColor ("Side Light Color", Vector) = (1,1,1,1)
		_SideLightStrenght ("Side Light Strenght", Range(0, 8)) = 0.6
	}
	// Restored by RipFix: the ripped export only had a placeholder for this shader.
	// Rebuilt as a lit Standard-style shader using the original properties (special effects simplified).
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		Cull Back
		LOD 200

		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0
		

		sampler2D _Base;

		struct Input {
			float2 uv_Base;
		};

		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			fixed4 c = tex2D(_Base, IN.uv_Base);
			o.Albedo = c.rgb;
			o.Metallic = 0;
			o.Smoothness = saturate(0.15);
			o.Alpha = c.a;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
