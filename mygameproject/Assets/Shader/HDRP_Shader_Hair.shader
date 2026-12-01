Shader "HDRP/Shader_Hair" {
	Properties {
		[NoScaleOffset] _BaseColorMap ("Base Color Map", 2D) = "white" {}
		[NoScaleOffset] _Alpha_Map ("Alpha Map", 2D) = "white" {}
		_Hair_Color ("Hair Color", Vector) = (0.5,0.5,0.5,1)
		_AlphaClipThreshold ("Alpha Clip Threshold", Range(0, 1)) = 0
		_AlphaClipThresholdDepthPrepass ("Alpha Clip Threshold Depth Prepass", Range(0, 1)) = 0.9
		_AlphaClipThresholdDepthPostpass ("Alpha Clip Threshold Depth Postpass", Range(0, 1)) = 0.6
		_AlphaThresholdShadow ("Alpha Clip Threshold Shadows", Range(0, 1)) = 0.5
		[NoScaleOffset] [Normal] _NormalMap ("Normal Map", 2D) = "bump" {}
		_NormalScale ("Normal Strength", Range(0, 8)) = 1
		[NoScaleOffset] _SmoothnessMask ("Smoothness Mask", 2D) = "white" {}
		_SmoothnessMin ("Smoothness Min", Range(0, 1)) = 0.3
		_SmoothnessMax ("Smoothness Max", Range(0, 1)) = 0.7
		_Specular ("Specular Multiplier", Range(0, 1)) = 1
		_SpecularShift ("Specular Shift", Range(0, 1)) = 0.5
		_SecondarySpecular ("Secondary Specular Multiplier", Range(0, 1)) = 1
		_SecondarySpecularShift ("Secondary Specular Shift", Range(0, 1)) = 0.9
		[HDR] _TransmissionColor ("Transmission Color", Vector) = (1,0.8666667,0.627451,1)
		_TransmissionRim ("Transmission Rim", Range(0, 1)) = 0.2
		_Alpha_Multiply ("Alpha Multiply", Float) = 1
		_AO ("AO", Float) = 0
		_Specular_Lerp ("Specular Lerp", Float) = 0.5
		[HideInInspector] _BUILTIN_QueueOffset ("Float", Float) = 0
		[HideInInspector] _BUILTIN_QueueControl ("Float", Float) = -1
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
		sampler2D _BaseColorMap, _Alpha_Map;
		fixed4 _Hair_Color;
		float _AlphaClipThreshold, _Alpha_Multiply;
		struct Input { float2 uv_BaseColorMap; };
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			float2 uv = IN.uv_BaseColorMap;
			float strand = tex2D(_BaseColorMap, uv).r;
			float a = saturate(tex2D(_Alpha_Map, uv).r * max(_Alpha_Multiply, 1));
			clip(a - clamp(_AlphaClipThreshold, 0.2, 0.6));
			o.Albedo = _Hair_Color.rgb * lerp(0.65, 1.25, strand);
			o.Metallic = 0;
			o.Smoothness = 0.3;
			o.Alpha = a;
		}
		ENDCG
	}
	Fallback "Legacy Shaders/Transparent/Cutout/Diffuse"
}
