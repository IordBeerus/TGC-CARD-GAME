Shader "GeneralArcade/StandardMaskOptimized" {
	Properties {
		_BaseColor ("Base Color", Vector) = (1,1,1,1)
		_MainTex ("Albedo Texture", 2D) = "white" {}
		_SencondTex ("Second Texture", 2D) = "white" {}
		_MaskTex ("Mask Texture", 2D) = "white" {}
		_AOTex ("Ambient Occlusion Texture", 2D) = "white" {}
		_AOValue ("Additional AO value", Float) = 1
		_NormalScale ("Normal Scale", Float) = 1
		_YVectorInvert ("Y Vector Value", Range(0, 1)) = 0
		_Metallic ("Metallic", Range(0, 1)) = 1
		_Smoothness ("Smoothness", Range(0, 1)) = 1
	}
	// Restored by RipFix (character pass): rebuilt from the original properties for the built-in pipeline.
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		LOD 200
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows
		#pragma target 3.0
		sampler2D _MainTex, _MaskTex;
		fixed4 _BaseColor, _Color, _InnerColor;
		float _Smoothness;
		struct Input { float2 uv_MainTex; float2 uv_MaskTex; };
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			fixed3 sclera = tex2D(_MainTex, IN.uv_MainTex).rgb * _BaseColor.rgb;
			fixed4 m = tex2D(_MaskTex, IN.uv_MaskTex);   // G = iris disc, B = inner iris, A = limbal ring
			fixed3 iris = lerp(_Color.rgb, _InnerColor.rgb, m.b * 0.6);
			float d = length(IN.uv_MaskTex - 0.5);
			float pupil = 1 - smoothstep(0.03, 0.045, d);
			iris = lerp(iris, fixed3(0.02, 0.02, 0.02), pupil * m.g);
			fixed3 c = lerp(sclera, iris, saturate(m.g));
			c *= lerp(0.35, 1, m.a);
			o.Albedo = c;
			o.Metallic = 0;
			o.Smoothness = saturate(_Smoothness) * 0.9;
			o.Alpha = 1;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
