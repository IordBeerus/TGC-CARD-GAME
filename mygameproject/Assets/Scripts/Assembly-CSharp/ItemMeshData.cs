using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ItemMeshData
{
	public enum ItemShareTexture2DArrayMaterial : byte
	{
		None = 0,
		FirstMesh = 1,
		SecondMesh = 2,
		BothMeshes = 3,
		FirstMeshArraySecondDefault = 4
	}

	public string name;

	public Mesh mesh;

	public Material material;

	public Mesh meshSecondary;

	public Material materialSecondary;

	public List<Material> materialList;

	public ushort textureIndex;

	public ushort secondTextureIndex;

	public ItemShareTexture2DArrayMaterial arrayMaterialType;

	private static readonly int ID_TexIndex = Shader.PropertyToID("_TexIndex");

	private static MaterialPropertyBlock s_Mpb;

	public void ApplyToRenderer(MeshRenderer renderer)
	{
		if (renderer == null)
		{
			return;
		}
		if (arrayMaterialType != ItemShareTexture2DArrayMaterial.None && material != null)
		{
			renderer.sharedMaterial = material;
			if (s_Mpb == null)
			{
				s_Mpb = new MaterialPropertyBlock();
			}
			renderer.GetPropertyBlock(s_Mpb);
			s_Mpb.SetFloat(ID_TexIndex, (int)textureIndex);
			renderer.SetPropertyBlock(s_Mpb);
		}
		else
		{
			renderer.material = material;
		}
	}
}
