Shader "Shader Graphs/Shader_Apparel" {
	Properties {
		[NoScaleOffset] _Packed ("Packed", 2D) = "white" {}
		_Packed_Tiling ("Packed Tiling", Float) = 1
		_Packed_Color_Influence ("Packed Color Influence", Float) = 1
		[NoScaleOffset] _Base_Color ("Base Color", 2D) = "white" {}
		[NoScaleOffset] _Tint_Mask ("Tint Mask", 2D) = "white" {}
		[NoScaleOffset] _Normal ("Normal", 2D) = "white" {}
		_Normal_Tiling ("Normal Tiling", Float) = 1
		_Normal_Strength ("Normal Strength", Float) = 1
		_Tint ("Tint", Vector) = (1,1,1,0)
		_Roughness_Offset ("Roughness Offset", Float) = 0
		_Base_Color_Tiling ("Base Color Tiling", Float) = 1
		[NoScaleOffset] _Detail ("Detail", 2D) = "white" {}
		_Detail_Tiling ("Detail Tiling", Float) = 1
		_Detail_Strength ("Detail Strength", Float) = 0
		_Tint_R ("Tint R", Vector) = (0,0,0,0)
		[NoScaleOffset] _Detail_R ("Detail R", 2D) = "white" {}
		_Detail_Strength_R ("Detail Strength R", Float) = 0
		_Detail_Tiling_R ("Detail Tiling R", Float) = 1
		_Tint_G ("Tint G", Vector) = (0,0,0,0)
		[NoScaleOffset] _Detail_G ("Detail G", 2D) = "white" {}
		_Detail_Strength_G ("Detail Strength G", Float) = 0
		_Detail_Tiling_G ("Detail Tiling G", Float) = 1
		_Tint_B ("Tint B", Vector) = (0,0,0,0)
		[NoScaleOffset] _Detail_B ("Detail B", 2D) = "white" {}
		_Detail_Strength_B ("Detail Strength B", Float) = 0
		_Detail_Tiling_B ("Detail Tiling B", Float) = 1
		_Metallic_Offset ("Metallic Offset", Float) = 0
		[NoScaleOffset] _Detail_Normal ("Detail Normal", 2D) = "white" {}
		_Detail_Normal_Strength ("Detail Normal Strength", Float) = 0
		_Print_Scale ("Print Scale", Float) = 1
		_Print_Offset ("Print Offset", Vector) = (0,0,0,0)
		_Print_Rotation ("Print Rotation", Vector) = (0,0,0,0)
		[NoScaleOffset] _Print ("Print", 2D) = "white" {}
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
		sampler2D _Base_Color, _Packed, _Tint_Mask, _Normal, _Detail;
		fixed4 _Tint, _Tint_R, _Tint_G, _Tint_B;
		float _Base_Color_Tiling, _Packed_Tiling, _Packed_Color_Influence, _Normal_Tiling, _Normal_Strength;
		float _Detail_Tiling, _Detail_Strength, _Roughness_Offset, _Metallic_Offset;
		struct Input { float2 uv_Base_Color; };
		fixed3 RF_TintBy(fixed3 col, fixed4 tint, float m)
		{
			// a black tint means "not used" for that mask channel
			float used = step(0.002, dot(tint.rgb, 1));
			return lerp(col, tint.rgb, saturate(m) * used);
		}
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			float2 uv = IN.uv_Base_Color;
			fixed3 base = tex2D(_Base_Color, uv * max(_Base_Color_Tiling, 0.0001)).rgb;
			fixed4 id = tex2D(_Tint_Mask, uv);
			fixed3 tint = _Tint.rgb;
			tint = RF_TintBy(tint, _Tint_R, id.r);
			tint = RF_TintBy(tint, _Tint_G, id.g);
			tint = RF_TintBy(tint, _Tint_B, id.b);
			fixed3 c = base * tint;
			fixed4 pk = tex2D(_Packed, uv * max(_Packed_Tiling, 0.0001));   // R = cavity/AO, G = roughness, B = metal
			c *= lerp(1, pk.r, saturate(_Packed_Color_Influence) * 0.85);
			fixed3 det = tex2D(_Detail, uv * max(_Detail_Tiling, 0.0001)).rgb;
			c *= lerp(1, det * 1.25, saturate(_Detail_Strength) * 0.5);
			o.Albedo = c;
			o.Metallic = saturate(_Metallic_Offset);
			o.Smoothness = saturate(1 - pk.g - _Roughness_Offset) * 0.7;
			o.Alpha = 1;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
