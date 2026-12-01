Shader "Skybox/SkyboxBlender" {
	Properties {
		_Tint ("Tint Color", Color) = (0.5,0.5,0.5,1)
		_Tint2 ("Tint Color 2", Color) = (0.5,0.5,0.5,1)
		[Gamma] _Exposure ("Exposure", Range(0, 8)) = 1
		_Rotation ("Rotation", Range(0, 360)) = 0
		_BlendCubemaps ("Blend Cubemaps", Range(0, 1)) = 0
		[NoScaleOffset] _Tex ("Cubemap (HDR)", Cube) = "grey" {}
		[NoScaleOffset] _Tex2 ("Cubemap (HDR) 2", Cube) = "grey" {}
	}
	// Restored by RipFix: two-cubemap blended skybox (based on Unity's Skybox/Cubemap).
	SubShader {
		Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
		Cull Off
		ZWrite Off

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
			#include "UnityCG.cginc"

			samplerCUBE _Tex;
			half4 _Tex_HDR;
			samplerCUBE _Tex2;
			half4 _Tex2_HDR;
			half4 _Tint;
			half4 _Tint2;
			half _Exposure;
			float _Rotation;
			float _BlendCubemaps;

			float3 RotateAroundYInDegrees(float3 vertex, float degrees)
			{
				float alpha = degrees * UNITY_PI / 180.0;
				float sina, cosa;
				sincos(alpha, sina, cosa);
				float2x2 m = float2x2(cosa, -sina, sina, cosa);
				return float3(mul(m, vertex.xz), vertex.y).xzy;
			}

			struct appdata_t {
				float4 vertex : POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct v2f {
				float4 vertex : SV_POSITION;
				float3 texcoord : TEXCOORD0;
				UNITY_VERTEX_OUTPUT_STEREO
			};

			v2f vert(appdata_t v)
			{
				v2f o;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
				float3 rotated = RotateAroundYInDegrees(v.vertex.xyz, _Rotation);
				o.vertex = UnityObjectToClipPos(rotated);
				o.texcoord = v.vertex.xyz;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				half3 c1 = DecodeHDR(texCUBE(_Tex, i.texcoord), _Tex_HDR) * _Tint.rgb * unity_ColorSpaceDouble.rgb;
				half3 c2 = DecodeHDR(texCUBE(_Tex2, i.texcoord), _Tex2_HDR) * _Tint2.rgb * unity_ColorSpaceDouble.rgb;
				half3 c = lerp(c1, c2, saturate(_BlendCubemaps)) * _Exposure;
				return half4(c, 1);
			}
			ENDCG
		}
	}
	Fallback Off
}
