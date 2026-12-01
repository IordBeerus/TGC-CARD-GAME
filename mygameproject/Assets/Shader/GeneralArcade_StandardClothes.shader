Shader "GeneralArcade/StandardClothes" {
	Properties {
		_Color ("Albedo Color", Vector) = (1,1,1,1)
		_MainTex ("Albedo Texture", 2D) = "white" {}
		_SencondTex ("Second Texture", 2D) = "white" {}
		_NormalScale ("Normal Scale", Float) = 1
		_YVectorInvert ("Y Vector Value", Range(0, 1)) = 0
		_Metallic ("Metallic", Range(0, 1)) = 1
		_Smoothness ("Smoothness", Range(0, 1)) = 1
		_CullOff ("Cull", Range(0, 1)) = 1
		_AmbientLightColor ("Ambient light color", Vector) = (1,1,1,1)
		_AmbientLightIntensity ("Ambient light intensity", Range(0, 8)) = 0
	}
	// Restored by RipFix (character pass): rebuilt from the original properties for the built-in pipeline.
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		Cull Off
		LOD 200
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0
		sampler2D _MainTex;
		fixed4 _Color;
		struct Input { float2 uv_MainTex; };
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			o.Albedo = tex2D(_MainTex, IN.uv_MainTex).rgb * _Color.rgb;
			o.Metallic = 0;
			o.Smoothness = 0.12;
			o.Alpha = 1;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
