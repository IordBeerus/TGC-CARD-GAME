Shader "GeneralArcade/StandardHead" {
	Properties {
		[NoScaleOffset] _Skin_Texture ("Skin Texture (fallback when atlas not bound)", 2D) = "white" {}
		[NoScaleOffset] _Skin_TexArray ("Skin Texture Array", 2DArray) = "white" {}
		[NoScaleOffset] _Beard_TexArray ("Beard Shadow Array", 2DArray) = "white" {}
		[NoScaleOffset] _Eyebrow_TexArray ("Eyebrow Shadow Array", 2DArray) = "white" {}
		[NoScaleOffset] _Hair_TexArray ("Hair Shadow Array", 2DArray) = "white" {}
		[NoScaleOffset] _SecondTex ("Second Texture", 2D) = "white" {}
		_Hair_Tint ("Hair Tint", Vector) = (0.2735849,0.1995469,0.138083,0)
		_Hair_Shadow_Map ("Hair Shadow Map (fallback)", 2D) = "white" {}
		_Eyebrow_Shadow_Map ("Eyebrow Shadow Map (fallback)", 2D) = "white" {}
		_Beard_Shadow_Map ("Beard Shadow Map (fallback)", 2D) = "white" {}
		_NormalScale ("Normal Scale", Float) = 1
		_YVectorInvert ("Y Vector Value", Range(0, 1)) = 0
		_Smoothness ("Smoothness", Range(0, 1)) = 1
		_AmbientLightColor ("Ambient light color", Vector) = (1,1,1,1)
		_AmbientLightIntensity ("Ambient light intensity", Range(0, 8)) = 0
	}
	// Restored by RipFix (character pass): rebuilt from the original properties for the built-in pipeline.
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		LOD 200
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0
		sampler2D _Skin_Texture, _Hair_Shadow_Map, _Eyebrow_Shadow_Map, _Beard_Shadow_Map;
		float4 _Hair_Shadow_Map_ST, _Eyebrow_Shadow_Map_ST, _Beard_Shadow_Map_ST;
		fixed4 _Hair_Tint;
		float RF_In(float2 p) { return step(0, p.x) * step(p.x, 1) * step(0, p.y) * step(p.y, 1); }
		float RF_Amount(sampler2D s, float2 p) { return RF_In(p) * saturate((1 - tex2D(s, saturate(p)).g) * 1.15); }
		struct Input { float2 uv_Skin_Texture; };
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			float2 uv = IN.uv_Skin_Texture;
			fixed3 c = tex2D(_Skin_Texture, uv).rgb;
			c = lerp(c, _Hair_Tint.rgb, RF_Amount(_Hair_Shadow_Map, uv * _Hair_Shadow_Map_ST.xy + _Hair_Shadow_Map_ST.zw) * 0.85);
			c = lerp(c, _Hair_Tint.rgb, RF_Amount(_Beard_Shadow_Map, uv * _Beard_Shadow_Map_ST.xy + _Beard_Shadow_Map_ST.zw) * 0.85);
			c = lerp(c, _Hair_Tint.rgb * 0.8, RF_Amount(_Eyebrow_Shadow_Map, uv * _Eyebrow_Shadow_Map_ST.xy + _Eyebrow_Shadow_Map_ST.zw));
			o.Albedo = c;
			o.Metallic = 0;
			o.Smoothness = 0.32;
			o.Alpha = 1;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
