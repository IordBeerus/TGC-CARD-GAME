using UnityEngine;

public class TableGameItemSet : MonoBehaviour
{
	public MeshFilter m_DeckBoxMeshFilter;

	public MeshFilter m_ComicBookMeshFilter;

	public MeshRenderer m_PlayMatMesh;

	public MeshRenderer m_DeckBoxMesh;

	public MeshRenderer m_ComicBookMesh;

	public TableGameItemSetData m_TableGameItemSetData = new TableGameItemSetData();

	private static readonly int ID_TexIndex = Shader.PropertyToID("_TexIndex");

	private static MaterialPropertyBlock s_Mpb;

	private static void ApplyItemMaterial(MeshRenderer renderer, ItemMeshData meshData)
	{
		if (meshData.arrayMaterialType != ItemMeshData.ItemShareTexture2DArrayMaterial.None && meshData.material != null)
		{
			renderer.sharedMaterial = meshData.material;
			if (s_Mpb == null)
			{
				s_Mpb = new MaterialPropertyBlock();
			}
			renderer.GetPropertyBlock(s_Mpb);
			s_Mpb.SetFloat(ID_TexIndex, (int)meshData.textureIndex);
			renderer.SetPropertyBlock(s_Mpb);
		}
		else
		{
			renderer.material = meshData.material;
		}
	}

	public void RandomizeSetup()
	{
		int num = Random.Range(0, 3);
		EItemType randomItemTypeFromCategory = InventoryBase.GetRandomItemTypeFromCategory(EItemCategory.Deckbox, unlockedOnly: true);
		int num2 = Random.Range(0, 100);
		if (randomItemTypeFromCategory != EItemType.None && num2 < 70)
		{
			m_TableGameItemSetData.deckBoxType = randomItemTypeFromCategory;
			ItemMeshData itemMeshData = InventoryBase.GetItemMeshData(randomItemTypeFromCategory);
			m_DeckBoxMeshFilter.mesh = itemMeshData.mesh;
			ApplyItemMaterial(m_DeckBoxMesh, itemMeshData);
			Vector3 localPosition = m_DeckBoxMesh.transform.localPosition;
			switch (num)
			{
			case 0:
				localPosition.x = 0.45f;
				break;
			case 1:
				localPosition.x = -0.45f;
				break;
			}
			localPosition.z = Random.Range(0.2f, 0.45f);
			Quaternion localRotation = m_DeckBoxMesh.transform.localRotation;
			Vector3 eulerAngles = localRotation.eulerAngles;
			eulerAngles.y = Random.Range(0, 360);
			localRotation.eulerAngles = eulerAngles;
			m_DeckBoxMesh.transform.localPosition = localPosition;
			m_DeckBoxMesh.transform.localRotation = localRotation;
			m_DeckBoxMesh.gameObject.SetActive(value: true);
		}
		else
		{
			m_TableGameItemSetData.deckBoxType = EItemType.None;
			m_DeckBoxMesh.gameObject.SetActive(value: false);
		}
		EItemType randomItemTypeFromCategory2 = InventoryBase.GetRandomItemTypeFromCategory(EItemCategory.Manga, unlockedOnly: true);
		num2 = Random.Range(0, 100);
		if (randomItemTypeFromCategory2 != EItemType.None && num2 < 20)
		{
			m_TableGameItemSetData.comicBookType = randomItemTypeFromCategory2;
			ItemMeshData itemMeshData2 = InventoryBase.GetItemMeshData(randomItemTypeFromCategory2);
			m_ComicBookMeshFilter.mesh = itemMeshData2.mesh;
			ApplyItemMaterial(m_ComicBookMesh, itemMeshData2);
			Vector3 localPosition2 = m_ComicBookMesh.transform.localPosition;
			switch (num)
			{
			case 0:
				localPosition2.x = -0.45f;
				break;
			case 1:
				localPosition2.x = 0.45f;
				break;
			}
			localPosition2.z = Random.Range(0.2f, 0.45f);
			Quaternion localRotation2 = m_ComicBookMesh.transform.localRotation;
			Vector3 eulerAngles2 = localRotation2.eulerAngles;
			eulerAngles2.y = Random.Range(0, 360);
			localRotation2.eulerAngles = eulerAngles2;
			m_ComicBookMesh.transform.localPosition = localPosition2;
			m_ComicBookMesh.transform.localRotation = localRotation2;
			m_ComicBookMesh.gameObject.SetActive(value: true);
		}
		else
		{
			m_TableGameItemSetData.comicBookType = EItemType.None;
			m_ComicBookMesh.gameObject.SetActive(value: false);
		}
		EItemType randomItemTypeFromCategory3 = InventoryBase.GetRandomItemTypeFromCategory(EItemCategory.Playmat, unlockedOnly: true);
		num2 = Random.Range(0, 100);
		if (randomItemTypeFromCategory3 != EItemType.None && num2 < 95)
		{
			m_TableGameItemSetData.playMatType = randomItemTypeFromCategory3;
			ItemMeshData itemMeshData3 = InventoryBase.GetItemMeshData(randomItemTypeFromCategory3);
			ApplyItemMaterial(m_PlayMatMesh, itemMeshData3);
			m_PlayMatMesh.gameObject.SetActive(value: true);
		}
		else
		{
			m_TableGameItemSetData.playMatType = EItemType.None;
			m_PlayMatMesh.gameObject.SetActive(value: false);
		}
	}

	public void SpecificSetup(TableGameItemSetData tableGameItemSetData)
	{
		int num = Random.Range(0, 3);
		if (tableGameItemSetData.deckBoxType != EItemType.None)
		{
			m_TableGameItemSetData.deckBoxType = tableGameItemSetData.deckBoxType;
			ItemMeshData itemMeshData = InventoryBase.GetItemMeshData(tableGameItemSetData.deckBoxType);
			m_DeckBoxMeshFilter.mesh = itemMeshData.mesh;
			ApplyItemMaterial(m_DeckBoxMesh, itemMeshData);
			Vector3 localPosition = m_DeckBoxMesh.transform.localPosition;
			switch (num)
			{
			case 0:
				localPosition.x = 0.45f;
				break;
			case 1:
				localPosition.x = -0.45f;
				break;
			}
			localPosition.z = Random.Range(0.2f, 0.45f);
			Quaternion localRotation = m_DeckBoxMesh.transform.localRotation;
			Vector3 eulerAngles = localRotation.eulerAngles;
			eulerAngles.y = Random.Range(0, 360);
			localRotation.eulerAngles = eulerAngles;
			m_DeckBoxMesh.transform.localPosition = localPosition;
			m_DeckBoxMesh.transform.localRotation = localRotation;
			m_DeckBoxMesh.gameObject.SetActive(value: true);
		}
		else
		{
			m_TableGameItemSetData.deckBoxType = EItemType.None;
			m_DeckBoxMesh.gameObject.SetActive(value: false);
		}
		if (tableGameItemSetData.comicBookType != EItemType.None)
		{
			m_TableGameItemSetData.comicBookType = tableGameItemSetData.comicBookType;
			ItemMeshData itemMeshData2 = InventoryBase.GetItemMeshData(m_TableGameItemSetData.comicBookType);
			m_ComicBookMeshFilter.mesh = itemMeshData2.mesh;
			ApplyItemMaterial(m_ComicBookMesh, itemMeshData2);
			Vector3 localPosition2 = m_ComicBookMesh.transform.localPosition;
			switch (num)
			{
			case 0:
				localPosition2.x = -0.45f;
				break;
			case 1:
				localPosition2.x = 0.45f;
				break;
			}
			localPosition2.z = Random.Range(0.2f, 0.45f);
			Quaternion localRotation2 = m_ComicBookMesh.transform.localRotation;
			Vector3 eulerAngles2 = localRotation2.eulerAngles;
			eulerAngles2.y = Random.Range(0, 360);
			localRotation2.eulerAngles = eulerAngles2;
			m_ComicBookMesh.transform.localPosition = localPosition2;
			m_ComicBookMesh.transform.localRotation = localRotation2;
			m_ComicBookMesh.gameObject.SetActive(value: true);
		}
		else
		{
			m_TableGameItemSetData.comicBookType = EItemType.None;
			m_ComicBookMesh.gameObject.SetActive(value: false);
		}
		if (tableGameItemSetData.playMatType != EItemType.None)
		{
			m_TableGameItemSetData.playMatType = tableGameItemSetData.playMatType;
			ItemMeshData itemMeshData3 = InventoryBase.GetItemMeshData(m_TableGameItemSetData.playMatType);
			ApplyItemMaterial(m_PlayMatMesh, itemMeshData3);
			m_PlayMatMesh.gameObject.SetActive(value: true);
		}
		else
		{
			m_TableGameItemSetData.playMatType = EItemType.None;
			m_PlayMatMesh.gameObject.SetActive(value: false);
		}
	}
}
