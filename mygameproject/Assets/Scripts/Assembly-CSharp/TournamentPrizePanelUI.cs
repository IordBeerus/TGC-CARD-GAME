using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TournamentPrizePanelUI : UIElementBase
{
	public Image m_ItemImage;

	public TextMeshProUGUI m_NameText;

	public TextMeshProUGUI m_PriceValueText;

	public TextMeshProUGUI m_ItemCountText;

	public CardUI m_CardUI;

	public GameObject m_AddItemGrp;

	public GameObject m_RemoveItemGrp;

	private bool m_IsItem;

	private bool m_IsCard;

	private bool m_IsInventory;

	public int m_Index;

	private int m_ItemCount;

	private float m_TotalPrice;

	private EItemType m_ItemType = EItemType.None;

	private CardData m_CardData;

	private HostTournamentSelectPrizeScreen m_HostTournamentSelectPrizeScreen;

	public void Init(HostTournamentSelectPrizeScreen hostTournamentSelectPrizeScreen, bool isInventory)
	{
		m_HostTournamentSelectPrizeScreen = hostTournamentSelectPrizeScreen;
		m_IsInventory = isInventory;
		m_AddItemGrp.SetActive(value: false);
		m_RemoveItemGrp.SetActive(value: false);
	}

	public void UpdateIndex(int index)
	{
		m_Index = index;
	}

	public void InitItem(EItemType itemType, int count)
	{
		m_IsItem = true;
		m_IsCard = false;
		m_ItemType = itemType;
		ItemData itemData = InventoryBase.GetItemData(m_ItemType);
		m_ItemImage.sprite = itemData.icon;
		m_TotalPrice = CPlayerData.GetItemMarketPrice(m_ItemType);
		m_PriceValueText.text = GameInstance.GetPriceString(m_TotalPrice);
		m_ItemCount = count;
		if (count >= 0)
		{
			m_ItemCountText.text = "X" + count;
		}
		else
		{
			m_ItemCountText.text = "(" + count + ")";
		}
		m_NameText.text = itemData.GetName();
		m_ItemImage.enabled = true;
		m_CardUI.gameObject.SetActive(value: false);
		m_AddItemGrp.SetActive(value: false);
		m_RemoveItemGrp.SetActive(value: false);
		m_UIGrp.SetActive(value: true);
	}

	public void InitCard(CardData cardData, int count)
	{
		m_IsItem = false;
		m_IsCard = true;
		m_CardData = cardData;
		m_CardUI.SetCardUI(cardData);
		m_TotalPrice = CPlayerData.GetCardMarketPrice(cardData);
		m_PriceValueText.text = GameInstance.GetPriceString(m_TotalPrice);
		m_NameText.text = InventoryBase.GetMonsterData(cardData.monsterType).GetName() + " - " + CPlayerData.GetFullCardTypeName(cardData);
		m_ItemCount = count;
		if (count >= 0)
		{
			m_ItemCountText.text = "X" + count;
		}
		else
		{
			m_ItemCountText.text = "(" + count + ")";
		}
		m_ItemImage.enabled = false;
		m_CardUI.gameObject.SetActive(value: true);
		m_AddItemGrp.SetActive(value: false);
		m_RemoveItemGrp.SetActive(value: false);
		m_UIGrp.SetActive(value: true);
	}

	public override void OnPressButton()
	{
		if (m_ItemCount > 0 && IsActive())
		{
			SoundManager.GenericConfirm();
			if (m_IsItem)
			{
				m_HostTournamentSelectPrizeScreen.OnPressSelectPrizeItem(m_IsInventory, m_Index);
			}
			else if (m_IsCard)
			{
				m_HostTournamentSelectPrizeScreen.OnPressSelectPrizeCard(m_IsInventory, m_Index);
			}
			if (m_ItemCount > 0)
			{
				OnHoverEnter();
			}
		}
	}

	public void OnHoverEnter()
	{
		if (m_ItemCount > 0)
		{
			m_AddItemGrp.SetActive(m_IsInventory);
			m_RemoveItemGrp.SetActive(!m_IsInventory);
		}
	}

	public void OnHoverExit()
	{
		m_AddItemGrp.SetActive(value: false);
		m_RemoveItemGrp.SetActive(value: false);
	}

	public int GetIndex()
	{
		return m_Index;
	}
}
