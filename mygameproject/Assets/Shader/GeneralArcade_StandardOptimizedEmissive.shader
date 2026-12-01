Shader "GeneralArcade/StandardOptimizedEmissive" {
	Properties {
		_Color ("Albedo Color", Vector) = (1,1,1,1)
		_MainTex ("Albedo Texture", 2D) = "white" {}
		_SencondTex ("Second Texture", 2D) = "white" {}
		_EmissionTex ("Emission Texture", 2D) = "grey" {}
		_LightState ("Emission state", Range(0, 1)) = 0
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
		#pragma target 3.0
		

		fixed4 _Color;
		float _LightState;
		sampler2D _MainTex;

		struct Input {
			float2 uv_MainTex;
		};

		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			fixed4 c = tex2D(_MainTex, IN.uv_MainTex);
			c.rgb *= (_Color).rgb;
			o.Albedo = c.rgb;
			o.Metallic = 0;
			o.Smoothness = saturate(0.15);
			o.Alpha = c.a;
			o.Emission = c.rgb * _LightState;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
