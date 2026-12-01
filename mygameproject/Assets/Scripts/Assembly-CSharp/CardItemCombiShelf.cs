using System.Collections.Generic;
using UnityEngine;

public class CardItemCombiShelf : CardShelf
{
	public bool m_GamepadQuickSelectSequenceReverse;

	public List<Transform> m_ShelfCompartmentGrpList;

	protected override void Awake()
	{
		m_RemoveCardShelfFromManager = false;
		ShelfManager.InitCardItemCombiShelf(this);
	}

	public override void Init()
	{
		if (m_HasInit)
		{
			return;
		}
		base.Init();
		for (int i = 0; i < m_ShelfCompartmentGrpList.Count; i++)
		{
			for (int j = 0; j < m_ShelfCompartmentGrpList[i].childCount; j++)
			{
				m_ItemCompartmentList.Add(m_ShelfCompartmentGrpList[i].GetChild(j).GetComponent<ShelfCompartment>());
			}
		}
		m_Shelf_WorldUIGrp = PriceTagUISpawner.SpawnShelfWorldUIGrp(base.transform);
		for (int k = 0; k < m_ItemCompartmentList.Count; k++)
		{
			m_ItemCompartmentList[k].m_ItemNotForSale = m_ItemNotForSale;
			m_ItemCompartmentList[k].InitCardItemCombiShelf(this);
			if (!m_GamepadQuickSelectSequenceReverse || m_ItemNotForSale)
			{
				m_GamepadQuickSelectTransformList.Add(m_ItemCompartmentList[k].m_GamepadQuickSelectAimLoc.transform);
			}
			if (m_ItemNotForSale)
			{
				continue;
			}
			if (m_ItemCompartmentList[k].m_InteractablePriceTagList.Count > 0)
			{
				m_GamepadQuickSelectTransformList.Add(m_ItemCompartmentList[k].m_InteractablePriceTagList[0].transform);
				m_GamepadQuickSelectPriceTagTransformList.Add(m_ItemCompartmentList[k].m_InteractablePriceTagList[0].transform);
				if (m_GamepadQuickSelectSequenceReverse)
				{
					m_GamepadQuickSelectTransformList.Add(m_ItemCompartmentList[k].m_GamepadQuickSelectAimLoc.transform);
				}
			}
			for (int l = 0; l < m_ItemCompartmentList[k].m_InteractablePriceTagList.Count; l++)
			{
				UI_PriceTag uI_PriceTag = PriceTagUISpawner.SpawnPriceTagWorldUIGrp(m_Shelf_WorldUIGrp, m_ItemCompartmentList[k].m_InteractablePriceTagList[l].transform);
				m_UIPriceTagList.Add(uI_PriceTag);
				m_ItemCompartmentList[k].m_InteractablePriceTagList[l].SetPriceTagUI(uI_PriceTag);
				m_ItemCompartmentList[k].m_InteractablePriceTagList[l].SetVisibility(isVisible: false);
			}
		}
	}

	public override void OnDestroyed()
	{
		ShelfManager.RemoveCardItemCombiShelf(this);
		for (int i = 0; i < m_CardCompartmentList.Count; i++)
		{
			if ((bool)m_CardCompartmentList[i])
			{
				m_CardCompartmentList[i].DisableAllCard();
			}
		}
		base.OnDestroyed();
	}

	public ShelfCompartment GetItemCompartmentWithTargetItemType(EItemType itemType)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < m_ItemCompartmentList.Count; i++)
		{
			if (m_ItemCompartmentList[i].GetItemType() == itemType && m_ItemCompartmentList[i].GetItemCount() > 0)
			{
				list.Add(i);
			}
		}
		if (list.Count > 0)
		{
			int index = list[Random.Range(0, list.Count)];
			return m_ItemCompartmentList[index];
		}
		return null;
	}

	public List<ShelfCompartment> GetItemCompartmentList()
	{
		return m_ItemCompartmentList;
	}

	public void LoadItemCompartment(List<ItemTypeAmount> itemTypeAmountList)
	{
		for (int i = 0; i < m_ItemCompartmentList.Count && i < itemTypeAmountList.Count; i++)
		{
			m_ItemCompartmentList[i].SetCompartmentItemType(itemTypeAmountList[i].itemType);
			m_ItemCompartmentList[i].CalculatePositionList();
			m_ItemCompartmentList[i].SpawnItem(itemTypeAmountList[i].amount, spawnFromFront: true);
		}
	}

	public List<ShelfCompartment> GetShelfItemCompartmentList()
	{
		return m_ItemCompartmentList;
	}
}
