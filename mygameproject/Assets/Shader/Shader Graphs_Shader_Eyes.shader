Shader "Shader Graphs/Shader_Eyes" {
	Properties {
		_Eye_Color ("Eye Color", Vector) = (0.2958793,0.4295832,0.5754717,0)
		_Eye_Color_Inner ("Eye Color Inner", Vector) = (0.3888741,0.4433962,0.3450961,0)
		_Smoothness ("Smoothness", Float) = 0.85
		_Eye_Normal_Strength ("Eye Normal Strength", Float) = 0.2
		_Iris_Normal_Strength ("Iris Normal Strength", Float) = 0.6
		_Sclera_Normal_Strength ("Sclera Normal Strength", Float) = 0.5
		_Iris_Size ("Iris Size", Float) = 2
		_Pupil_Size ("Pupil Size", Float) = 5
		_Iris_Brightness ("Iris Brightness", Float) = 1.5
		_Limbal_Ring_Opacity ("Limbal Ring Opacity", Float) = 0.8
		[NoScaleOffset] _SampleTexture2D_c972fd92b3454c7ea54874f41a8601af_Texture_1_Texture2D ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] _SampleTexture2D_f68cf31512444d7a84e19601ae187df5_Texture_1_Texture2D ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] _SampleTexture2D_92db116e24e24a7fad7c11d016cbca7b_Texture_1_Texture2D ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] _SampleTexture2D_9cb2ded053e44cf298fdc4721bf696a6_Texture_1_Texture2D ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] _SampleTexture2D_d48a21e27a0645d38013ed1abd559213_Texture_1_Texture2D ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] [Normal] _SampleTexture2D_1220a75c05ea456eb8a68ad7b7d874ef_Texture_1_Texture2D ("Texture2D", 2D) = "bump" {}
		[NoScaleOffset] [Normal] _SampleTexture2D_83ed417409624978a782703f283e4a6c_Texture_1_Texture2D ("Texture2D", 2D) = "bump" {}
		[NoScaleOffset] [Normal] _SampleTexture2D_e65d811c067f46fab018c019d105beaa_Texture_1_Texture2D ("Texture2D", 2D) = "bump" {}
		[HideInInspector] _BUILTIN_QueueOffset ("Float", Float) = 0
		[HideInInspector] _BUILTIN_QueueControl ("Float", Float) = -1
	}
	// Restored by RipFix (character pass): rebuilt from the original properties for the built-in pipeline.
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		LOD 200
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows
		#pragma target 3.0
		sampler2D _SampleTexture2D_f68cf31512444d7a84e19601ae187df5_Texture_1_Texture2D; // sclera
		sampler2D _SampleTexture2D_92db116e24e24a7fad7c11d016cbca7b_Texture_1_Texture2D; // iris (G = detail/pupil, B = inner->outer)
		sampler2D _SampleTexture2D_9cb2ded053e44cf298fdc4721bf696a6_Texture_1_Texture2D; // iris mask
		fixed4 _Eye_Color, _Eye_Color_Inner;
		float _Iris_Size, _Iris_Brightness, _Limbal_Ring_Opacity, _Smoothness;
		struct Input { float2 uv_SampleTexture2D_f68cf31512444d7a84e19601ae187df5_Texture_1_Texture2D; };
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			float2 uv = IN.uv_SampleTexture2D_f68cf31512444d7a84e19601ae187df5_Texture_1_Texture2D;
			fixed3 sclera = tex2D(_SampleTexture2D_f68cf31512444d7a84e19601ae187df5_Texture_1_Texture2D, uv).rgb;
			float2 iuv = (uv - 0.5) * max(_Iris_Size, 0.5) + 0.5;
			float inside = step(0, iuv.x) * step(iuv.x, 1) * step(0, iuv.y) * step(iuv.y, 1);
			float mask = inside * tex2D(_SampleTexture2D_9cb2ded053e44cf298fdc4721bf696a6_Texture_1_Texture2D, saturate(iuv)).r;
			fixed4 ir = tex2D(_SampleTexture2D_92db116e24e24a7fad7c11d016cbca7b_Texture_1_Texture2D, saturate(iuv));
			fixed3 irisCol = lerp(_Eye_Color_Inner.rgb, _Eye_Color.rgb, saturate(ir.b)) * ir.g * max(_Iris_Brightness, 0.5);
			float ring = saturate(mask * (1 - mask) * 4) * saturate(_Limbal_Ring_Opacity);
			fixed3 c = lerp(sclera, irisCol, mask);
			c *= 1 - ring * 0.7;
			o.Albedo = c;
			o.Metallic = 0;
			o.Smoothness = saturate(_Smoothness);
			o.Alpha = 1;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
