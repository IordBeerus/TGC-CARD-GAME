Shader "Hidden/Toony Colors Pro 2/Standard PBS Outline (Specular)" {
	Properties {
		_Color ("Color", Vector) = (1,1,1,1)
		_MainTex ("Albedo", 2D) = "white" {}
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		_Glossiness ("Smoothness", Range(0, 1)) = 0.5
		_GlossMapScale ("Smoothness Factor", Range(0, 1)) = 1
		[Enum(Specular Alpha,0,Albedo Alpha,1)] _SmoothnessTextureChannel ("Smoothness texture channel", Float) = 0
		_SpecColor ("Specular", Vector) = (0.2,0.2,0.2,1)
		_SpecGlossMap ("Specular", 2D) = "white" {}
		[ToggleOff] _SpecularHighlights ("Specular Highlights", Float) = 1
		[ToggleOff] _GlossyReflections ("Glossy Reflections", Float) = 1
		_BumpScale ("Scale", Float) = 1
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_Parallax ("Height Scale", Range(0.005, 0.08)) = 0.02
		_ParallaxMap ("Height Map", 2D) = "black" {}
		_OcclusionStrength ("Strength", Range(0, 1)) = 1
		_OcclusionMap ("Occlusion", 2D) = "white" {}
		_EmissionColor ("Color", Vector) = (0,0,0,1)
		_EmissionMap ("Emission", 2D) = "white" {}
		_DetailMask ("Detail Mask", 2D) = "white" {}
		_DetailAlbedoMap ("Detail Albedo x2", 2D) = "grey" {}
		_DetailNormalMapScale ("Scale", Float) = 1
		_DetailNormalMap ("Normal Map", 2D) = "bump" {}
		[Enum(UV0,0,UV1,1)] _UVSec ("UV Set for secondary textures", Float) = 0
		[HideInInspector] _Mode ("__mode", Float) = 0
		[HideInInspector] _SrcBlend ("__src", Float) = 1
		[HideInInspector] _DstBlend ("__dst", Float) = 0
		[HideInInspector] _ZWrite ("__zw", Float) = 1
		_HColor ("Highlight Color", Vector) = (1,1,1,1)
		_SColor ("Shadow Color", Vector) = (0.25,0.25,0.25,1)
		[Toggle(TCP2_DISABLE_WRAPPED_LIGHT)] _TCP2_DISABLE_WRAPPED_LIGHT ("Disable Wrapped Lighting", Float) = 1
		[Toggle(TCP2_RAMPTEXT)] _TCP2_RAMPTEXT ("Ramp Texture", Float) = 0
		[TCP2Gradient] _Ramp ("Toon Ramp (RGB)", 2D) = "gray" {}
		_RampThreshold ("Ramp Threshold", Range(0, 1)) = 0.5
		_RampSmooth ("Ramp Smoothing", Range(0, 1)) = 0.2
		_RampSmoothAdd ("Additive Lights Ramp Smoothing", Range(0, 1)) = 0.2
		[Toggle(TCP2_SPEC_TOON)] _TCP2_SPEC_TOON ("Stylized Specular", Float) = 0
		_SpecSmooth ("Specular Smoothing", Range(0, 1)) = 1
		_SpecBlend ("Stylized Specular Blending", Range(0, 1)) = 1
		[Toggle(TCP2_STYLIZED_FRESNEL)] _TCP2_STYLIZED_FRESNEL ("Stylized Fresnel", Float) = 0
		_RimColor ("Fresnel Color (RGB) / Strength (A)", Vector) = (0.8,0.8,0.8,0.6)
		[PowerSlider(3)] _RimStrength ("Fresnel Strength", Range(0, 2)) = 0.5
		_RimMin ("Fresnel Ramp Min", Range(0, 1)) = 0.6
		_RimMax ("Fresnel Ramp Max", Range(0, 1)) = 0.85
		_OutlineColor ("Outline Color", Vector) = (0.2,0.2,0.2,1)
		_Outline ("Outline Width", Float) = 1
		[Toggle(TCP2_OUTLINE_TEXTURED)] _TCP2_OUTLINE_TEXTURED ("Textured Outline", Float) = 0
		_TexLod ("Texture Outline LOD", Range(0, 10)) = 5
		[Toggle(TCP2_OUTLINE_CONST_SIZE)] _TCP2_OUTLINE_CONST_SIZE ("Constant Size Outline", Float) = 0
		[Toggle(TCP2_ZSMOOTH_ON)] _TCP2_ZSMOOTH_ON ("Outline ZSMooth", Float) = 0
		_ZSmooth ("Z Correction", Range(-3, 3)) = -0.5
		_Offset1 ("Z Offset 1", Float) = 0
		_Offset2 ("Z Offset 2", Float) = 0
		[TCP2MaterialKeywordEnumNoPrefix(Regular, _, Vertex Colors, TCP2_COLORS_AS_NORMALS, Tangents, TCP2_TANGENT_AS_NORMALS, UV1, TCP2_UV1_AS_NORMALS, UV2, TCP2_UV2_AS_NORMALS, UV3, TCP2_UV3_AS_NORMALS, UV4, TCP2_UV4_AS_NORMALS)] _NormalsSource ("Outline Normals Source", Float) = 0
		[TCP2MaterialKeywordEnumNoPrefix(Full XYZ, TCP2_UV_NORMALS_FULL, Compressed XY, _, Compressed ZW, TCP2_UV_NORMALS_ZW)] _NormalsUVType ("UV Data Type", Float) = 0
		[HideInInspector] _EnableOutline ("Enable Outline", Float) = 0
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
		float _Glossiness;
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
			o.Smoothness = saturate(_Glossiness * 0.5);
			o.Alpha = c.a;
		}
		ENDCG

		Pass {
			Name "OUTLINE"
			Tags { "LightMode"="Always" }
			Cull Front
			ZWrite On
			
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			float _Outline;
			fixed4 _OutlineColor;
			struct v2f { float4 pos : SV_POSITION; UNITY_FOG_COORDS(0) };
			v2f vert(appdata_base v)
			{
				v2f o;
				float3 n = normalize(v.normal);
				o.pos = UnityObjectToClipPos(v.vertex + float4(n * _Outline * 0.01, 0));
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}
			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 c = _OutlineColor;
				UNITY_APPLY_FOG(i.fogCoord, c);
				return c;
			}
			#pragma multi_compile_fog
			ENDCG
		}
	}
	Fallback "Diffuse"
}
