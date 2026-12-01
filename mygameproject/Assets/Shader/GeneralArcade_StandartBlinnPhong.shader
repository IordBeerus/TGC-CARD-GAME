Shader "GeneralArcade/StandartBlinnPhong" {
	Properties {
		_Color ("Color", Vector) = (1,1,1,1)
		_MainTex ("Albedo (RGB)", 2D) = "white" {}
		_BumpMap ("Normal map", 2D) = "white" {}
		_GlossMapScale ("Gloss map scale", Range(0, 1)) = 0.5
		_Spec ("Specular", Range(0, 1)) = 0.5
	}
	// Restored by RipFix: the ripped export only had a placeholder for this shader.
	// Rebuilt as a lit Standard-style shader using the original properties (special effects simplified).
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		Cull Back
		LOD 200

		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0
		

		fixed4 _Color;
		float _GlossMapScale;
		sampler2D _MainTex;

		struct Input {
			float2 uv_MainTex;
		};

		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			fixed4 c = tex2D(_MainTex, IN.uv_MainTex);
			c.rgb *= (_Color).rgb;
			o.Albedo = c.rgb;
			o.Metallic = 0;
			o.Smoothness = saturate(_GlossMapScale * 0.5);
			o.Alpha = c.a;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
