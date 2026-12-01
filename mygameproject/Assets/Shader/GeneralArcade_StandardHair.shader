Shader "GeneralArcade/StandardHair" {
	Properties {
		_BaseColor ("Color", Vector) = (1,1,1,1)
		_Hair_Tint ("Hair Tint", Vector) = (0.2735849,0.1995469,0.138083,1)
		_Base ("Base (RGB)", 2D) = "white" {}
		_SecondTex ("Second (RGB)", 2D) = "white" {}
		_Smoothness ("Smoothness", Range(0, 1)) = 0.5
		_Metallic ("Metallic", Range(0, 1)) = 0
		_RimPower ("Rim Power", Range(1, 8)) = 3
		_RimStrength ("Rim Strength", Range(0, 8)) = 0.6
		_YVectorInvert ("Y Vector Value", Range(0, 1)) = 0
		_NormalScale ("Normal Scale", Float) = 1
		_BandCenter ("Band Center", Range(0, 1)) = 0
		_BandWidth ("Band Width", Range(0, 1)) = 0
		_Sharpness ("Band Sharpness", Range(0, 8)) = 0
		_BandStrength ("Band Strength", Range(0, 8)) = 0
		_DarknessStrength ("Darkness Strength", Range(0, 8)) = 0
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
		sampler2D _Base;
		fixed4 _BaseColor;
		struct Input { float2 uv_Base; float3 viewDir; };
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			// _Base is a packed strand map, not a colour map: use one channel as strand variation
			float strand = tex2D(_Base, IN.uv_Base).r;
			fixed3 c = _BaseColor.rgb * lerp(0.6, 1.3, strand);
			o.Albedo = c;
			o.Metallic = 0;
			o.Smoothness = 0.28;
			o.Alpha = 1;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
