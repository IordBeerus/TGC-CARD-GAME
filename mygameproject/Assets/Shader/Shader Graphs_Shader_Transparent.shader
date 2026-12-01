Shader "Shader Graphs/Shader_Transparent" {
	Properties {
		[NoScaleOffset] _Base_Color ("Base Color", 2D) = "white" {}
		[NoScaleOffset] _Roughness ("Roughness", 2D) = "white" {}
		[NoScaleOffset] _Metallic ("Metallic", 2D) = "white" {}
		[NoScaleOffset] _Normal ("Normal", 2D) = "white" {}
		_Tint ("Tint", Vector) = (1,1,1,0)
		_Roughness_Offset ("Roughness Offset", Float) = 0
		_Tiling ("Tiling", Float) = 1
		_Opacity_Power ("Opacity Power", Float) = 1
		_Opacity_Multiply ("Opacity Multiply", Float) = 1
		[HideInInspector] _BUILTIN_QueueOffset ("Float", Float) = 0
		[HideInInspector] _BUILTIN_QueueControl ("Float", Float) = -1
	}
	// Restored by RipFix (character pass): rebuilt from the original properties for the built-in pipeline.
	SubShader {
		Tags { "RenderType"="Transparent" "Queue"="Transparent" "IgnoreProjector"="True" }
		Cull Off
		ZWrite Off
		LOD 200
		CGPROGRAM
		#pragma surface surf Standard alpha:fade
		#pragma target 3.0
		sampler2D _Base_Color;
		fixed4 _Tint;
		float _Opacity_Power, _Opacity_Multiply, _Tiling;
		struct Input { float2 uv_Base_Color; };
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			fixed4 c = tex2D(_Base_Color, IN.uv_Base_Color * max(_Tiling, 0.0001));
			o.Albedo = c.rgb * _Tint.rgb;
			o.Metallic = 0;
			o.Smoothness = 0.2;
			o.Alpha = saturate(pow(saturate(c.a), max(_Opacity_Power, 0.01)) * _Opacity_Multiply);
		}
		ENDCG
	}
	Fallback "Transparent/Diffuse"
}
