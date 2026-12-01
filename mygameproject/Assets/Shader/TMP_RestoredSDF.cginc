// Restored TextMeshPro SDF shader core (rebuilt for the ripped project).
// Matches the vertex layout of TMP 3.2+/uGUI 2.0: texcoord0.xy = atlas UV,
// texcoord0.w = SDF scale (negative = bold), texcoord1 = face/outline UV.

#ifndef TMP_RESTORED_SDF_INCLUDED
#define TMP_RESTORED_SDF_INCLUDED

#include "UnityCG.cginc"
#include "UnityUI.cginc"

sampler2D _FaceTex;
float4 _FaceTex_ST;
float _FaceUVSpeedX, _FaceUVSpeedY;
fixed4 _FaceColor;
float _FaceDilate;

sampler2D _OutlineTex;
float4 _OutlineTex_ST;
float _OutlineUVSpeedX, _OutlineUVSpeedY;
fixed4 _OutlineColor;
float _OutlineWidth;
float _OutlineSoftness;

fixed4 _UnderlayColor;
float _UnderlayOffsetX, _UnderlayOffsetY, _UnderlayDilate, _UnderlaySoftness;

fixed4 _GlowColor;
float _GlowOffset, _GlowInner, _GlowOuter, _GlowPower;

float _WeightNormal, _WeightBold;
float _ScaleRatioA, _ScaleRatioB, _ScaleRatioC;

sampler2D _MainTex;
float _TextureWidth, _TextureHeight;
float _GradientScale;
float _ScaleX, _ScaleY;
float _PerspectiveFilter;
float _Sharpness;
float _VertexOffsetX, _VertexOffsetY;

float4 _ClipRect;
float _MaskSoftnessX, _MaskSoftnessY;

struct tmp_vertex_t
{
    UNITY_VERTEX_INPUT_INSTANCE_ID
    float4 position  : POSITION;
    float3 normal    : NORMAL;
    fixed4 color     : COLOR;
    float4 texcoord0 : TEXCOORD0;
    float2 texcoord1 : TEXCOORD1;
};

struct tmp_pixel_t
{
    UNITY_VERTEX_INPUT_INSTANCE_ID
    UNITY_VERTEX_OUTPUT_STEREO
    float4 position     : SV_POSITION;
    fixed4 color        : COLOR;
    float2 atlas        : TEXCOORD0;
    float4 param        : TEXCOORD1; // alphaClip, scale, bias, weight
    float4 mask         : TEXCOORD2;
    float4 textures     : TEXCOORD3; // face uv, outline uv
#if (UNDERLAY_ON || UNDERLAY_INNER)
    float4 underlayUV   : TEXCOORD4; // uv, scale, bias
    fixed4 underlayColor: COLOR1;
#endif
};

tmp_pixel_t TMPVert(tmp_vertex_t input)
{
    tmp_pixel_t output;
    UNITY_INITIALIZE_OUTPUT(tmp_pixel_t, output);
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_TRANSFER_INSTANCE_ID(input, output);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

    float bold = step(input.texcoord0.w, 0);

    float4 vert = input.position;
    vert.x += _VertexOffsetX;
    vert.y += _VertexOffsetY;
    float4 vPosition = UnityObjectToClipPos(vert);

    float2 pixelSize = vPosition.w;
    pixelSize /= float2(_ScaleX, _ScaleY) * abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));
    float scale = rsqrt(dot(pixelSize, pixelSize));
    scale *= abs(input.texcoord0.w) * _GradientScale * (_Sharpness + 1);
    if (UNITY_MATRIX_P[3][3] == 0)
        scale = lerp(abs(scale) * (1 - _PerspectiveFilter), scale,
                     abs(dot(UnityObjectToWorldNormal(input.normal.xyz), normalize(WorldSpaceViewDir(vert)))));

    float weight = lerp(_WeightNormal, _WeightBold, bold) / 4.0;
    weight = (weight + _FaceDilate) * _ScaleRatioA * 0.5;

    float bias = (0.5 - weight) + (0.5 / scale);

    float alphaClip = (1.0 - _OutlineWidth * _ScaleRatioA - _OutlineSoftness * _ScaleRatioA);
#if GLOW_ON
    alphaClip = min(alphaClip, 1.0 - _GlowOffset * _ScaleRatioB - _GlowOuter * _ScaleRatioB);
#endif
    alphaClip = alphaClip / 2.0 - (0.5 / scale) - weight;

#if (UNDERLAY_ON || UNDERLAY_INNER)
    float4 underlayColor = _UnderlayColor;
    underlayColor.rgb *= underlayColor.a;

    float bScale = scale;
    bScale /= 1 + ((_UnderlaySoftness * _ScaleRatioC) * bScale);
    float bBias = (0.5 - weight) * bScale - 0.5 - ((_UnderlayDilate * _ScaleRatioC) * 0.5 * bScale);

    float x = -(_UnderlayOffsetX * _ScaleRatioC) * _GradientScale / _TextureWidth;
    float y = -(_UnderlayOffsetY * _ScaleRatioC) * _GradientScale / _TextureHeight;
    float2 bOffset = float2(x, y);
    output.underlayUV = float4(input.texcoord0.xy + bOffset, bScale, bBias);
    output.underlayColor = underlayColor;
#endif

    // UI rect clipping / soft masking
    float4 clampedRect = clamp(_ClipRect, -2e10, 2e10);
    output.mask = float4(vert.xy * 2 - clampedRect.xy - clampedRect.zw,
                         0.25 / (0.25 * float2(_MaskSoftnessX, _MaskSoftnessY) + pixelSize.xy));

    float2 textureUV = input.texcoord1;
    float2 faceUV = TRANSFORM_TEX(textureUV, _FaceTex);
    float2 outlineUV = TRANSFORM_TEX(textureUV, _OutlineTex);

    output.position = vPosition;
    output.color = input.color;
    output.atlas = input.texcoord0.xy;
    output.param = float4(alphaClip, scale, bias, weight);
    output.textures = float4(faceUV, outlineUV);
    return output;
}

fixed4 TMPGetColor(half d, fixed4 faceColor, fixed4 outlineColor, half outline, half softness)
{
    half faceAlpha = 1 - saturate((d - outline * 0.5 + softness * 0.5) / (1.0 + softness));
    half outlineAlpha = saturate((d + outline * 0.5)) * sqrt(min(1.0, outline));

    faceColor.rgb *= faceColor.a;
    outlineColor.rgb *= outlineColor.a;

    faceColor = lerp(faceColor, outlineColor, outlineAlpha);
    faceColor *= faceAlpha;
    return faceColor;
}

float4 TMPGetGlowColor(float d, float scale)
{
    float glow = d - (_GlowOffset * _ScaleRatioB) * 0.5 * scale;
    float t = lerp(_GlowInner, (_GlowOuter * _ScaleRatioB), step(0.0, glow)) * 0.5 * scale;
    glow = saturate(abs(glow / (1.0 + t)));
    glow = 1.0 - pow(glow, _GlowPower);
    glow *= sqrt(min(1.0, t));
    return float4(_GlowColor.rgb, saturate(_GlowColor.a * glow * 2));
}

fixed4 TMPFrag(tmp_pixel_t input) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(input);

    float c = tex2D(_MainTex, input.atlas).a;

#if !(UNDERLAY_ON || UNDERLAY_INNER)
    clip(c - input.param.x);
#endif

    float scale = input.param.y;
    float bias = input.param.z;
    float weight = input.param.w;
    float sd = (bias - c) * scale;

    float outline = (_OutlineWidth * _ScaleRatioA) * scale;
    float softness = (_OutlineSoftness * _ScaleRatioA) * scale;

    fixed4 faceColor = _FaceColor;
    fixed4 outlineColor = _OutlineColor;

    faceColor.rgb *= input.color.rgb;
    faceColor *= tex2D(_FaceTex, input.textures.xy + float2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.y);
    outlineColor *= tex2D(_OutlineTex, input.textures.zw + float2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.y);

    faceColor = TMPGetColor(sd, faceColor, outlineColor, outline, softness);

#if UNDERLAY_ON
    float d = tex2D(_MainTex, input.underlayUV.xy).a * input.underlayUV.z;
    faceColor += input.underlayColor * saturate(d - input.underlayUV.w) * (1 - faceColor.a);
#endif

#if UNDERLAY_INNER
    float sd2 = saturate(c * scale - (bias - 0.5) * scale);  // inside of the glyph
    float d2 = tex2D(_MainTex, input.underlayUV.xy).a * input.underlayUV.z;
    faceColor += input.underlayColor * (1 - saturate(d2 - input.underlayUV.w)) * sd2 * (1 - faceColor.a);
#endif

#if GLOW_ON
    float4 glowColor = TMPGetGlowColor(sd, scale);
    faceColor.rgb += glowColor.rgb * glowColor.a;
#endif

#if UNITY_UI_CLIP_RECT
    half2 m = saturate((_ClipRect.zw - _ClipRect.xy - abs(input.mask.xy)) * input.mask.zw);
    faceColor *= m.x * m.y;
#endif

#if UNITY_UI_ALPHACLIP
    clip(faceColor.a - 0.001);
#endif

    return faceColor * input.color.a;
}

#endif
