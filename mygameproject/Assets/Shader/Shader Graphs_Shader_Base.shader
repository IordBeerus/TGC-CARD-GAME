Shader "Shader Graphs/Shader_Base" {
	Properties {
		[NoScaleOffset] _Base_Color ("Base Color", 2D) = "white" {}
		[NoScaleOffset] _Roughness ("Roughness", 2D) = "white" {}
		[NoScaleOffset] _Metallic ("Metallic", 2D) = "white" {}
		[NoScaleOffset] _Normal ("Normal", 2D) = "white" {}
		_Tint ("Tint", Vector) = (1,1,1,0)
		_Roughness_Offset ("Roughness Offset", Float) = 0
		_Tiling ("Tiling", Float) = 1
		[HideInInspector] _BUILTIN_QueueOffset ("Float", Float) = 0
		[HideInInspector] _BUILTIN_QueueControl ("Float", Float) = -1
		[HideInInspector] _CullMode ("Cull Mode", Float) = 2
	}
	// Restored by RipFix (character pass): rebuilt from the original properties for the built-in pipeline.
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		Cull [_CullMode]
		LOD 200
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0
		sampler2D _Base_Color, _Roughness, _Metallic, _Normal;
		fixed4 _Tint;
		float _Roughness_Offset, _Tiling;
		struct Input { float2 uv_Base_Color; };
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			float2 uv = IN.uv_Base_Color * max(_Tiling, 0.0001);
			fixed4 c = tex2D(_Base_Color, uv);
			o.Albedo = c.rgb * _Tint.rgb;
			o.Metallic = saturate(tex2D(_Metallic, uv).r);
			o.Smoothness = saturate(1 - tex2D(_Roughness, uv).r - _Roughness_Offset) * 0.6;
			o.Alpha = 1;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
