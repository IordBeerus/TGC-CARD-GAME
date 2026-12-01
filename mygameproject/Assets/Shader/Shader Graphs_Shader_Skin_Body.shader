Shader "Shader Graphs/Shader_Skin_Body" {
	Properties {
		_Skin_Smoothness_Offset ("Skin Smoothness Offset", Float) = 0.5
		[NoScaleOffset] _Skin_Texture ("Skin Texture", 2D) = "white" {}
		[NoScaleOffset] _UpperBodyMask ("UpperBodyMask", 2D) = "white" {}
		[NoScaleOffset] _LowerBodyMask ("LowerBodyMask", 2D) = "white" {}
		[NoScaleOffset] _FootwearMask ("FootwearMask", 2D) = "white" {}
		_Skin_Tint ("Skin Tint", Vector) = (1,1,1,0)
		_Skin_Tint_Influence ("Skin Tint Influence", Float) = 0.5
		_Skin_Tint_Alpha ("Skin Tint Alpha", Float) = 0
		_Muscular ("Muscular", Float) = 0
		_SSS ("SSS", Float) = 0
		[NoScaleOffset] _SampleTexture2D_e30673cccbcd4ebfb42c585ad2f9e70c_Texture_1_Texture2D ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] _Texture2DAsset_f2239aa47957479ead16e60d864c95f5_Out_0_Texture2D ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] [Normal] _SampleTexture2D_b092676118094554bb9761a8ec83ad73_Texture_1_Texture2D ("Texture2D", 2D) = "bump" {}
		[NoScaleOffset] _MFNormalAndCurvature_c966246b3ab84d64aafe57c802a1294d_CurvatureTexture_1595795377_Texture2D ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] _MFNormalAndCurvature_c966246b3ab84d64aafe57c802a1294d_NormalTexture_2013629249_Texture2D ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] _SampleTexture2D_2f03c0025ae3451bab1ff3475f242b00_Texture_1_Texture2D ("Texture2D", 2D) = "white" {}
		[HideInInspector] _BUILTIN_QueueOffset ("Float", Float) = 0
		[HideInInspector] _BUILTIN_QueueControl ("Float", Float) = -1
	}
	// Restored by RipFix (character pass): rebuilt from the original properties for the built-in pipeline.
	SubShader {
		Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
		LOD 200
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow vertex:RF_vert
		#pragma target 3.0
		sampler2D _Skin_Texture;
		sampler2D _UpperBodyMask, _LowerBodyMask, _FootwearMask;
		sampler2D _SampleTexture2D_b092676118094554bb9761a8ec83ad73_Texture_1_Texture2D; // skin normal
		fixed4 _Skin_Tint;
		float _Skin_Tint_Influence, _Skin_Tint_Alpha, _Skin_Smoothness_Offset;
		struct Input { float2 uv_Skin_Texture; };
		// Skin that sits near or under clothing is pulled slightly inward so it can't poke through the clothes when the body bends.
		void RF_vert(inout appdata_full v)
		{
			float4 uv = float4(v.texcoord.xy, 0, 0);
			float m = min(min(tex2Dlod(_UpperBodyMask, uv).r, tex2Dlod(_LowerBodyMask, uv).r), tex2Dlod(_FootwearMask, uv).r);
			float covered = 1 - smoothstep(0.6, 0.98, m);
			v.vertex.xyz -= v.normal * (0.012 * covered);
		}
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			float2 uv = IN.uv_Skin_Texture;
			// apparel masks: black where clothing covers the body, so hide that skin
			float2 muv = uv; // apparel masks share the skin UV layout
			float m = min(min(tex2D(_UpperBodyMask, muv).r, tex2D(_LowerBodyMask, muv).r), tex2D(_FootwearMask, muv).r);
			clip(m - 0.5);
			fixed3 c = tex2D(_Skin_Texture, uv).rgb;
			c = lerp(c, c * _Skin_Tint.rgb * 2.0, saturate(_Skin_Tint_Alpha) * saturate(_Skin_Tint_Influence));
			o.Albedo = c;
			o.Normal = UnpackScaleNormal(tex2D(_SampleTexture2D_b092676118094554bb9761a8ec83ad73_Texture_1_Texture2D, uv), 0.6);
			o.Metallic = 0;
			o.Smoothness = 0.32;
			o.Alpha = 1;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
