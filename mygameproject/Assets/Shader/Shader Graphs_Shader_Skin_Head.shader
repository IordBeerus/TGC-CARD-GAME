Shader "Shader Graphs/Shader_Skin_Head" {
	Properties {
		_Skin_Smoothness_Offset ("Skin Smoothness Offset", Float) = 0.5
		[NoScaleOffset] _Skin_Texture ("Skin Texture", 2D) = "white" {}
		[NoScaleOffset] _Hair_Shadow_Map ("Hair Shadow Map", 2D) = "white" {}
		[NoScaleOffset] _Eyebrow_Shadow_Map ("Eyebrow Shadow Map", 2D) = "white" {}
		[NoScaleOffset] _Beard_Shadow_Map ("Beard Shadow Map", 2D) = "white" {}
		_Hair_Tint ("Hair Tint", Vector) = (0.2735849,0.1995469,0.138083,0)
		_Eyebrow_Tint ("Eyebrow Tint", Vector) = (0.2735849,0.1995469,0.138083,0)
		_Eyebrow_Hair_Tint_Influence ("Eyebrow Hair Tint Influence", Float) = 0
		_Eye_AO ("Eye AO", Float) = 0.8
		_Skin_Tint ("Skin Tint", Vector) = (1,1,1,0)
		_Skin_Tint_Influence ("Skin Tint Influence", Float) = 0
		_Skin_Tint_Alpha ("Skin Tint Alpha", Float) = 0
		_Freckles ("Freckles", Float) = 0
		_Make_Up_Alpha ("Make Up Alpha", Float) = 1
		_Lipstick_Alpha ("Lipstick Alpha", Float) = 0
		_Lips_Tint ("Lips Tint", Vector) = (1,0,0,0)
		[NoScaleOffset] _Make_Up ("Make Up", 2D) = "white" {}
		_Wrinkles ("Wrinkles", Float) = 0
		_SSS ("SSS", Float) = 0
		[NoScaleOffset] _SampleTexture2D_44e811d4910343f9be45e5701141b6d3_Texture_1_Texture2D ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] _MFDetailMultiply_7a3bd1bc71454f2fa295c66ea8704d5f_Texture_1595795377_Texture2D ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] _MFDetailTintable_0340e290422b4d5f9d5fab9ca82c915f_Texture_1595795377_Texture2D ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] _SampleTexture2D_2f03c0025ae3451bab1ff3475f242b00_Texture_1_Texture2D ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] _SampleTexture2D_66a4ca3338f9458881afb1f05688e301_Texture_1_Texture2D ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] [Normal] _SampleTexture2D_b092676118094554bb9761a8ec83ad73_Texture_1_Texture2D ("Texture2D", 2D) = "bump" {}
		[NoScaleOffset] _MFNormalAndCurvature_dd40a98747214256b5c1de5d17afd99a_CurvatureTexture_1595795377_Texture2D ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] _MFNormalAndCurvature_dd40a98747214256b5c1de5d17afd99a_NormalTexture_2013629249_Texture2D ("Texture2D", 2D) = "white" {}
		[HideInInspector] _BUILTIN_QueueOffset ("Float", Float) = 0
		[HideInInspector] _BUILTIN_QueueControl ("Float", Float) = -1
		[HideInInspector] _RF_HeadMapST ("RipFix head map UV", Vector) = (2, 2, -1.037, -0.91)
		[HideInInspector] _RF_BrowMapST ("RipFix brow map UV", Vector) = (4, 4, -2.57, -2.29)
	}
	// Restored by RipFix (character pass): rebuilt from the original properties for the built-in pipeline.
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		LOD 200
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0
		sampler2D _Skin_Texture, _Hair_Shadow_Map, _Eyebrow_Shadow_Map, _Beard_Shadow_Map;
		sampler2D _SampleTexture2D_b092676118094554bb9761a8ec83ad73_Texture_1_Texture2D; // skin normal
		sampler2D _SampleTexture2D_44e811d4910343f9be45e5701141b6d3_Texture_1_Texture2D; // eye shadow
		sampler2D _MFDetailTintable_0340e290422b4d5f9d5fab9ca82c915f_Texture_1595795377_Texture2D; // lips
		fixed4 _Skin_Tint, _Hair_Tint, _Eyebrow_Tint, _Lips_Tint;
		float _Skin_Tint_Influence, _Skin_Tint_Alpha, _Eyebrow_Hair_Tint_Influence, _Eye_AO, _Lipstick_Alpha;

		float4 _RF_HeadMapST, _RF_BrowMapST;
		float2 RF_Map(float2 uv, float4 st) { return uv * st.xy + st.zw; }
		float RF_In(float2 p) { return step(0, p.x) * step(p.x, 1) * step(0, p.y) * step(p.y, 1); }
		// shadow maps are white where there is nothing; darker green channel = hair/brow/beard
		float RF_Amount(sampler2D s, float2 p) { return RF_In(p) * saturate((1 - tex2D(s, saturate(p)).g) * 1.15); }

		struct Input { float2 uv_Skin_Texture; };
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			float2 uv = IN.uv_Skin_Texture;
			fixed3 c = tex2D(_Skin_Texture, uv).rgb;
			c = lerp(c, c * _Skin_Tint.rgb * 2.0, saturate(_Skin_Tint_Alpha) * saturate(_Skin_Tint_Influence));
			float2 hp = RF_Map(uv, _RF_HeadMapST);
			float2 bp = RF_Map(uv, _RF_BrowMapST);
			float eyeAO = RF_In(hp) * (1 - tex2D(_SampleTexture2D_44e811d4910343f9be45e5701141b6d3_Texture_1_Texture2D, saturate(hp)).g);
			c *= 1 - eyeAO * saturate(_Eye_AO) * 0.6;
			float lips = RF_In(hp) * tex2D(_MFDetailTintable_0340e290422b4d5f9d5fab9ca82c915f_Texture_1595795377_Texture2D, saturate(hp)).r;
			c = lerp(c, c * _Lips_Tint.rgb * 1.6, lips * saturate(_Lipstick_Alpha));
			fixed3 hairC = _Hair_Tint.rgb;
			c = lerp(c, hairC, RF_Amount(_Hair_Shadow_Map, hp) * 0.85);
			c = lerp(c, hairC, RF_Amount(_Beard_Shadow_Map, hp) * 0.85);
			fixed3 browC = lerp(_Eyebrow_Tint.rgb, hairC, saturate(_Eyebrow_Hair_Tint_Influence));
			c = lerp(c, browC, RF_Amount(_Eyebrow_Shadow_Map, bp));
			o.Albedo = c;
			o.Normal = UnpackScaleNormal(tex2D(_SampleTexture2D_b092676118094554bb9761a8ec83ad73_Texture_1_Texture2D, uv), 0.6);
			o.Metallic = 0;
			o.Smoothness = 0.35;
			o.Alpha = 1;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
