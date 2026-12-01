Shader "Hidden/Toony Colors Pro 2/Outline Only (Shader Model 2)" {
	Properties {
		_Outline ("Outline Width", Float) = 1
		_OutlineColor ("Outline Color", Vector) = (0.2,0.2,0.2,1)
		_MainTex ("Base (RGB) Gloss (A) ", 2D) = "white" {}
		_TexLod ("Texture Outline LOD", Range(0, 10)) = 5
		_ZSmooth ("Z Correction", Range(-3, 3)) = -0.5
		_Offset1 ("Z Offset 1", Float) = 0
		_Offset2 ("Z Offset 2", Float) = 0
		_SrcBlendOutline ("#BLEND# Blending Source", Float) = 0
		_DstBlendOutline ("#BLEND# Blending Dest", Float) = 0
	}
	// Restored by RipFix: inverted-hull outline pass rebuilt from the original properties.
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry+1" }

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
}
