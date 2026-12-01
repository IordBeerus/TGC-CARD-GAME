using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TournamentPrizeUIGrp : MonoBehaviour
{
	public List<CardUI> m_CardList;

	public List<Image> m_ItemImageList;

	public Transform m_ActiveParentGrp;

	public Transform m_HiddenParentGrp;

	public HorizontalLayoutGroup m_HLayoutGrp;

	public void UpdatePrizeData(TournamentPrizeDataList prizeDataList)
	{
		if (prizeDataList.m_PrizeDataList.Count > 5)
		{
			m_HLayoutGrp.spacing = -25f;
		}
		else
		{
			m_HLayoutGrp.spacing = 0f;
		}
		for (int i = 0; i < m_CardList.Count; i++)
		{
			m_CardList[i].gameObject.SetActive(value: false);
			m_CardList[i].transform.SetParent(m_HiddenParentGrp, true);
		}
		for (int j = 0; j < m_ItemImageList.Count; j++)
		{
			m_ItemImageList[j].gameObject.SetActive(value: false);
			m_ItemImageList[j].transform.SetParent(m_HiddenParentGrp, true);
		}
		for (int k = 0; k < prizeDataList.m_PrizeDataList.Count; k++)
		{
			if (prizeDataList.m_PrizeDataList[k].IsCard())
			{
				m_CardList[k].SetCardUI(prizeDataList.m_PrizeDataList[k].m_CardData);
				m_CardList[k].gameObject.SetActive(value: true);
				m_CardList[k].transform.SetParent(m_ActiveParentGrp, true);
			}
			else if (prizeDataList.m_PrizeDataList[k].IsItem())
			{
				ItemData itemData = InventoryBase.GetItemData(prizeDataList.m_PrizeDataList[k].m_ItemType);
				m_ItemImageList[k].sprite = itemData.icon;
				m_ItemImageList[k].gameObject.SetActive(value: true);
				m_ItemImageList[k].transform.SetParent(m_ActiveParentGrp, true);
			}
		}
	}
}
