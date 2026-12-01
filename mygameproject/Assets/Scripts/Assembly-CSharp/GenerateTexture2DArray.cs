using UnityEngine;

[CreateAssetMenu(fileName = "GenerateTexture2DArray", menuName = "Scriptable Objects/GenerateTexture2DArray")]
public class GenerateTexture2DArray : ScriptableObject
{
	public Texture2D[] Textures;

	public TextureFormat FormatSwitch = TextureFormat.ASTC_8x8;

	public TextureFormat FormatPS4 = TextureFormat.DXT5;

	public int MaxResolution = 1024;

	public uint MipMaxLevel;

	public string TextureArrayName;

	public string TextureArraySavePath;

	public Material UsedMaterial;

	public string MainTexProperty = "_MainTexArray";

	[Tooltip("Shrink source textures to 32x32 + non-readable after baking (footprint only — does not affect the bake).")]
	public bool ShrinkSourcesAfterBake = true;
}
