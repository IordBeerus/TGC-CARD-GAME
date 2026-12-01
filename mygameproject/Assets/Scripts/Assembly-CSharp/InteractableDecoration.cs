using UnityEngine;

public class InteractableDecoration : InteractableObject
{
	public bool m_SoftPlaceObjectSFX;

	[Header("Texture2DArray material")]
	public MeshRenderer m_SpecialMesh;

	public int m_SpecialIndex;

	private MaterialPropertyBlock m_MaterialPropertyBlock;

	protected override void PlayPlaceMoveObjectSFX()
	{
		if (m_SoftPlaceObjectSFX)
		{
			SoundManager.PlayAudio("SFX_Throw", 0.3f);
		}
		else
		{
			base.PlayPlaceMoveObjectSFX();
		}
	}

	protected override void Awake()
	{
		base.Awake();
		if ((bool)m_SpecialMesh)
		{
			m_MaterialPropertyBlock = new MaterialPropertyBlock();
			m_SpecialMesh.GetPropertyBlock(m_MaterialPropertyBlock);
			m_MaterialPropertyBlock.SetFloat("_TexIndex", m_SpecialIndex);
			m_SpecialMesh.SetPropertyBlock(m_MaterialPropertyBlock);
		}
	}
}
