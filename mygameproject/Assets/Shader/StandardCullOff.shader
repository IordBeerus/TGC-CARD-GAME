Shader "StandardCullOff" {
	Properties {
		_Color ("Albedo Color", Vector) = (1,1,1,1)
		_MainTex ("Albedo Texture", 2D) = "white" {}
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		_BumpScale ("Normal Scale", Float) = 1
		[Normal] _BumpMap ("Normal Map", 2D) = "bump" {}
		_Metallic ("Metallic", Range(0, 1)) = 1
		_Smoothness ("Smoothness", Range(0, 1)) = 0.8
	}
	// Restored by RipFix: the ripped export only had a placeholder for this shader.
	// Rebuilt as a lit Standard-style shader using the original properties (special effects simplified).
	SubShader {
		Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
		Cull Off
		LOD 200

		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0
		

		fixed4 _Color;
		float _Cutoff;
		sampler2D _MainTex;

		struct Input {
			float2 uv_MainTex;
		};

		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			fixed4 c = tex2D(_MainTex, IN.uv_MainTex);
			c.rgb *= (_Color).rgb;
			clip(c.a - (_Cutoff));
			o.Albedo = c.rgb;
			o.Metallic = 0;
			o.Smoothness = saturate(0.15);
			o.Alpha = c.a;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
