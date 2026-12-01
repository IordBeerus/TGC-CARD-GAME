Shader "Shader Graphs/Shader_Eye_Water" {
	Properties {
		_Opacity ("Opacity", Float) = 0.2
		_Normal_Strength ("Normal Strength", Float) = 0.5
		[NoScaleOffset] [Normal] _SampleTexture2D_a5d7e93d58de40ada26f94cd6fb90cce_Texture_1_Texture2D ("Texture2D", 2D) = "bump" {}
		[HideInInspector] _BUILTIN_QueueOffset ("Float", Float) = 0
		[HideInInspector] _BUILTIN_QueueControl ("Float", Float) = -1
	}
	// Restored by RipFix (character pass): rebuilt from the original properties for the built-in pipeline.
	// Wet film over the eye: only adds reflections/highlights, never covers the eye.
	SubShader {
		Tags { "RenderType"="Transparent" "Queue"="Transparent" "IgnoreProjector"="True" }
		ZWrite Off
		LOD 200
		CGPROGRAM
		#pragma surface surf Standard alpha:premul nolightmap nofog
		#pragma target 3.0
		float _Opacity;
		struct Input { float3 viewDir; };
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			o.Albedo = 0;
			o.Metallic = 0;
			o.Smoothness = 0.92;
			o.Alpha = 0;
		}
		ENDCG
	}
}
