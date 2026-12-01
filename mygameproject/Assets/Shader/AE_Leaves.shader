Shader "AE/Leaves" {
	Properties {
		_Cutoff ("Mask Clip Value", Float) = 0.45
		_Color_Tilling ("Color_Tilling", Vector) = (0.9716981,0.9716981,0.9716981,0)
		_Color ("Color", Vector) = (0.9716981,0.9716981,0.9716981,0)
		_Scale_Normal ("Scale_Normal", Range(0, 3)) = 0
		_WindScale ("Wind Scale", Range(0, 1)) = 0.3622508
		_WindPower ("Wind Power", Range(0, 0.5)) = 0.2506492
		_WindSpeed ("Wind Speed", Range(0, 1)) = 0.2327153
		_Wind_Size ("Wind_Size", Range(0, 1)) = 0.5
		_Ambient_Occlusion ("Ambient_Occlusion", Range(0, 3)) = 0
		_Smoothness_Power ("Smoothness_Power", Range(-3, 3)) = 0
		_Tilling_Color ("Tilling_Color", Float) = 1.49
		_Base_Color ("Base_Color", 2D) = "white" {}
		_Mask ("Mask", 2D) = "white" {}
		_Noise ("Noise", 2D) = "black" {}
		[Normal] _Normal ("Normal", 2D) = "bump" {}
		_Tilling ("Tilling", Vector) = (0,0,0,0)
		[HideInInspector] _texcoord ("", 2D) = "white" {}
		[HideInInspector] __dirty ("", Float) = 1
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
		sampler2D _Base_Color;

		struct Input {
			float2 uv_Base_Color;
		};

		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			fixed4 c = tex2D(_Base_Color, IN.uv_Base_Color);
			c.rgb *= (_Color).rgb;
			clip(c.a - (_Cutoff));
			o.Albedo = c.rgb;
			o.Metallic = 0;
			o.Smoothness = saturate(0.05);
			o.Alpha = c.a;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
