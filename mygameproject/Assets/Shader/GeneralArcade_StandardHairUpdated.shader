Shader "GeneralArcade/StandardHairUpdated" {
	Properties {
		_Hair_Tint ("Hair Tint", Vector) = (0.2735849,0.1995469,0.138083,1)
		_HairTintBrightness ("Hair Tint Brightness", Range(0, 8)) = 0
		_BaseHair ("Base Hair Map", 2D) = "white" {}
		_SpecPower1 ("Specular Power Primary", Range(0, 50)) = 0
		_SpecPower2 ("Specular Power Secondary", Range(0, 50)) = 0
		_SpecIntensity ("Specular Intensity", Range(0, 25)) = 0
		_NoiseHair ("Base Hair Noise", 2D) = "gray" {}
		_CutOutValue ("Alpha Value", Range(0, 1)) = 0
		_DitherStrength ("Dither Strength", Range(0, 1)) = 0
		_RootMap ("Base Hair Root", 2D) = "gray" {}
		_ShiftJitter1 ("Shift Jitter Primary", Range(0, 1)) = 0
		_ShiftJitter2 ("Shift Jitter Secondary", Range(0, 1)) = 0
		_RootShift ("Root Shift", Range(0, 25)) = 0
		_RootFade ("Root Fade", Range(0, 1)) = 0
	}
	// Restored by RipFix (character pass): rebuilt from the original properties for the built-in pipeline.
	SubShader {
		Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
		Cull Off
		AlphaToMask On
		LOD 200
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0
		sampler2D _BaseHair;
		fixed4 _Hair_Tint;
		float _CutOutValue, _HairTintBrightness;
		struct Input { float2 uv_BaseHair; };
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			fixed4 h = tex2D(_BaseHair, IN.uv_BaseHair);
			clip(h.a - clamp(_CutOutValue, 0.05, 0.5));
			float strand = h.r;
			o.Albedo = _Hair_Tint.rgb * lerp(0.55, 1.35, strand) * max(1, _HairTintBrightness * 0.5);
			o.Metallic = 0;
			o.Smoothness = 0.3;
			o.Alpha = h.a;
		}
		ENDCG
	}
	Fallback "Legacy Shaders/Transparent/Cutout/Diffuse"
}
