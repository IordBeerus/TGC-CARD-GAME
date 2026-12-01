Shader "Sprites/PriceTagInstanced" {
	Properties {
		_MainTex ("Atlas", 2D) = "white" {}
		_AtlasGridSize ("Atlas Grid Size", Float) = 16
		_QuadAspect ("Quad Aspect (width/height)", Float) = 2
		_NarrowGlyphRatio ("Narrow glyph width fraction", Range(0.2, 1)) = 0.5
	}
	// Restored by RipFix: the ripped export only had a placeholder for this shader.
	// Draws the whole price tag on one quad from the per-tag data UI_PriceTag.cs sends:
	// background, icon panel + item icon, price panel + price glyphs, stock amount and barcode.
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "PreviewType"="Plane" }
		Cull Off
		ZWrite Off
		Blend SrcAlpha OneMinusSrcAlpha
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 3.0
			#pragma multi_compile_instancing
			#pragma multi_compile_fog
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float _AtlasGridSize, _QuadAspect, _NarrowGlyphRatio;
			fixed4 _BGColor, _IconBGColor, _PriceBGColor;
			float4 _Alphas;          // x = BG alpha, y = icon panel alpha, z = price panel alpha
			float _IconIndex;
			float4 _PriceSlots0, _PriceSlots1, _PriceSlots2;
			float4 _PriceWidths0, _PriceWidths1, _PriceWidths2;
			float _PriceLength;
			float4 _AmountSlots, _AmountWidths;
			float _AmountLength;
			float4 _AmtRect, _PriceRect, _BGRect;   // xMin, yMin, xMax, yMax in quad UV
			float4 _Flags;           // x = barcode, y = show amount, z = price is zero
			float _Brightness;

			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; UNITY_FOG_COORDS(1) UNITY_VERTEX_OUTPUT_STEREO };

			v2f vert(appdata v)
			{
				v2f o;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			float InRect(float2 p, float4 r) { return step(r.x, p.x) * step(p.x, r.z) * step(r.y, p.y) * step(p.y, r.w); }

			// sample one atlas cell; local is 0..1 inside the cell, scale converts quad-UV derivatives to atlas UV
			fixed4 Cell(float idx, float2 local, float2 dx, float2 dy, float2 scale)
			{
				float g = max(_AtlasGridSize, 1);
				float col = fmod(idx, g);
				float row = floor(idx / g);
				local = clamp(local, 0.004, 0.996);
				float2 auv = float2((col + local.x) / g, 1 - (row + 1 - local.y) / g);
				return tex2Dgrad(_MainTex, auv, dx * scale / g, dy * scale / g);
			}

			void Over(inout fixed4 dst, fixed4 src)
			{
				dst.rgb = lerp(dst.rgb, src.rgb, src.a);
				dst.a = src.a + dst.a * (1 - src.a);
			}

			// draws a row of glyphs centred in rect r; returns the composited colour
			void DrawText(inout fixed4 col, float2 uv, float4 r, float slots[12], float widths[12], int count, float heightFrac, float2 dx, float2 dy)
			{
				if (count <= 0) return;
				float total = 0;
				for (int i = 0; i < 12; i++) if (i < count) total += widths[i];
				float rectW = r.z - r.x, rectH = r.w - r.y;
				float h = rectH * heightFrac;                       // glyph height in quad UV (y)
				float unitW = h / max(_QuadAspect, 0.01);           // one full cell width in quad UV (x)
				float fit = min(1, (rectW * 0.94) / max(total * unitW, 1e-4));
				h *= fit; unitW *= fit;
				float x = (r.x + r.z) * 0.5 - total * unitW * 0.5;
				float y0 = (r.y + r.w) * 0.5 - h * 0.5;
				float ly = (uv.y - y0) / h;
				if (ly < 0 || ly > 1) return;
				for (int k = 0; k < 12; k++)
				{
					if (k >= count) break;
					float w = widths[k] * unitW;
					if (slots[k] >= 0 && uv.x >= x && uv.x < x + w)
					{
						float lx = 0.5 + ((uv.x - x) / w - 0.5) * widths[k];
						float2 scale = float2(widths[k] / w, 1 / h);
						Over(col, Cell(slots[k], float2(lx, ly), dx, dy, scale));
					}
					x += w;
				}
			}

			fixed4 frag(v2f i) : SV_Target
			{
				float2 uv = i.uv;
				float2 dx = ddx(uv), dy = ddy(uv);
				fixed4 col = fixed4(0, 0, 0, 0);

				// background
				float inBG = InRect(uv, _BGRect);
				Over(col, fixed4(_BGColor.rgb, _Alphas.x * inBG));

				// icon panel on the left of the tag
				float bgW = _BGRect.z - _BGRect.x, bgH = _BGRect.w - _BGRect.y;
				float iconH = bgH * 0.84;
				float iconW = iconH / max(_QuadAspect, 0.01);
				float2 ic = float2(_BGRect.x + bgW * 0.04 + iconW * 0.5, (_BGRect.y + _BGRect.w) * 0.5);
				float4 iconRect = float4(ic.x - iconW * 0.5, ic.y - iconH * 0.5, ic.x + iconW * 0.5, ic.y + iconH * 0.5);
				if (_Alphas.y > 0.001)
				{
					Over(col, fixed4(_IconBGColor.rgb, _Alphas.y * InRect(uv, iconRect)));
					if (_IconIndex >= 0 && InRect(uv, iconRect) > 0)
					{
						float2 local = (uv - iconRect.xy) / (iconRect.zw - iconRect.xy);
						local = (local - 0.5) * 1.08 + 0.5;   // small inset
						fixed4 ico = Cell(_IconIndex, local, dx, dy, 1 / (iconRect.zw - iconRect.xy));
						Over(col, ico);
					}
				}

				// price panel + price
				if (_Alphas.z > 0.001 || _PriceLength > 0)
				{
					Over(col, fixed4(_PriceBGColor.rgb, _Alphas.z * InRect(uv, _PriceRect)));
					float ps[12] = { _PriceSlots0.x, _PriceSlots0.y, _PriceSlots0.z, _PriceSlots0.w,
					                 _PriceSlots1.x, _PriceSlots1.y, _PriceSlots1.z, _PriceSlots1.w,
					                 _PriceSlots2.x, _PriceSlots2.y, _PriceSlots2.z, _PriceSlots2.w };
					float pw[12] = { _PriceWidths0.x, _PriceWidths0.y, _PriceWidths0.z, _PriceWidths0.w,
					                 _PriceWidths1.x, _PriceWidths1.y, _PriceWidths1.z, _PriceWidths1.w,
					                 _PriceWidths2.x, _PriceWidths2.y, _PriceWidths2.z, _PriceWidths2.w };
					if (_Alphas.z > 0.001 && InRect(uv, _PriceRect) > 0)
						DrawText(col, uv, _PriceRect, ps, pw, (int)_PriceLength, 0.9, dx, dy);
				}

				// stock amount (and barcode once the scanner upgrade is unlocked)
				if (_Flags.y > 0.5 && InRect(uv, _AmtRect) > 0)
				{
					float4 amt = _AmtRect;
					if (_Flags.x > 0.5)
					{
						float bw = (amt.z - amt.x) * 0.42;
						float4 bc = float4(amt.x, amt.y + (amt.w - amt.y) * 0.2, amt.x + bw, amt.w - (amt.w - amt.y) * 0.2);
						if (InRect(uv, bc) > 0)
						{
							float2 local = (uv - bc.xy) / (bc.zw - bc.xy);
							Over(col, Cell(25, local, dx, dy, 1 / (bc.zw - bc.xy)));
						}
						amt.x += bw;
					}
					float as[12] = { _AmountSlots.x, _AmountSlots.y, _AmountSlots.z, _AmountSlots.w, -1, -1, -1, -1, -1, -1, -1, -1 };
					float aw[12] = { _AmountWidths.x, _AmountWidths.y, _AmountWidths.z, _AmountWidths.w, 1, 1, 1, 1, 1, 1, 1, 1 };
					DrawText(col, uv, amt, as, aw, (int)_AmountLength, 0.62, dx, dy);
				}
				else if (_Flags.x > 0.5 && _Flags.y < 0.5 && InRect(uv, _AmtRect) > 0)
				{
					float4 bc = _AmtRect;
					float2 local = (uv - bc.xy) / (bc.zw - bc.xy);
					Over(col, Cell(25, local, dx, dy, 1 / (bc.zw - bc.xy)));
				}

				col.rgb *= _Brightness > 0 ? _Brightness : 1;
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}
			ENDCG
		}
	}
	Fallback Off
}
