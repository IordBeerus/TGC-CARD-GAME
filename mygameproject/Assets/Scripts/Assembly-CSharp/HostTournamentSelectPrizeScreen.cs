using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HostTournamentSelectPrizeScreen : UIScreenBase
{
	public HostTournamentScreen m_HostTournamentScreen;

	public List<TournamentPrizePanelUI> m_SelectedPrizePanelUI;

	public List<ControllerButton> m_SelectedPrizePanelUIControllerBtn;

	public List<TournamentPrizePanelUI> m_SortedSelectedPrizePanelUI;

	public List<TournamentPrizePanelUI> m_InventoryPrizePanelUI;

	public Transform m_SelectedPrizePanelActiveParentGrp;

	public Transform m_SelectedPrizePanelHiddenParentGrp;

	public TextMeshProUGUI m_TotalValueText;

	public TextMeshProUGUI m_PrizeCapacityText;

	public TextMeshProUGUI m_CurrentPageText;

	public TextMeshProUGUI m_CurrentCapacityText;

	public Button m_NextButton;

	public Button m_PreviousButton;

	private int m_CurrentPrizeIndex;

	private int m_CurrentPageIndex;

	private int m_MaxPageIndex;

	private int m_CurrentCapacity;

	private int m_MaxCapacity = 8;

	private float m_TotalValue;

	private TournamentPrizeDataList m_SelectedPrizeDataList;

	private List<ItemTypeAmount> m_ItemTypeAmountList = new List<ItemTypeAmount>();

	private List<CompactCardDataAmount> m_CompactCardDataList = new List<CompactCardDataAmount>();

	protected override void Awake()
	{
		base.Awake();
		UILayer.Apply(this, 150);
	}

	protected override void Start()
	{
		for (int i = 0; i < m_SelectedPrizePanelUI.Count; i++)
		{
			m_SelectedPrizePanelUI[i].Init(this, isInventory: false);
			m_SelectedPrizePanelUI[i].UpdateIndex(i);
			m_SelectedPrizePanelUI[i].transform.SetParent(m_SelectedPrizePanelHiddenParentGrp, true);
		}
		for (int j = 0; j < m_InventoryPrizePanelUI.Count; j++)
		{
			m_InventoryPrizePanelUI[j].Init(this, isInventory: true);
			m_InventoryPrizePanelUI[j].UpdateIndex(j);
		}
		base.Start();
	}

	protected override void OnOpenScreen()
	{
		for (int i = 0; i < m_SelectedPrizePanelUI.Count; i++)
		{
			m_SelectedPrizePanelUI[i].SetActive(isActive: false);
			m_SelectedPrizePanelUI[i].gameObject.SetActive(value: false);
			m_SelectedPrizePanelUI[i].transform.SetParent(m_SelectedPrizePanelHiddenParentGrp, true);
		}
		m_SortedSelectedPrizePanelUI.Clear();
		m_ControllerScreenUIExtension.ClearControllerBtnRowList(2);
		for (int j = 0; j < m_SelectedPrizeDataList.m_PrizeDataList.Count; j++)
		{
			if (m_SelectedPrizeDataList.m_PrizeDataList[j].IsCard())
			{
				if (!m_SelectedPrizePanelUI[j].IsActive())
				{
					m_SelectedPrizePanelUI[j].InitCard(m_SelectedPrizeDataList.m_PrizeDataList[j].m_CardData, m_SelectedPrizeDataList.m_PrizeDataList[j].m_Count);
					m_SelectedPrizePanelUI[j].SetActive(isActive: true);
					m_SelectedPrizePanelUI[j].gameObject.SetActive(value: true);
					m_SelectedPrizePanelUI[j].transform.SetParent(m_SelectedPrizePanelActiveParentGrp, true);
					m_SortedSelectedPrizePanelUI.Add(m_SelectedPrizePanelUI[j]);
					m_ControllerScreenUIExtension.AddControllerBtnToRowList(2, m_SelectedPrizePanelUIControllerBtn[j]);
				}
			}
			else if (m_SelectedPrizeDataList.m_PrizeDataList[j].IsItem() && !m_SelectedPrizePanelUI[j].IsActive())
			{
				m_SelectedPrizePanelUI[j].InitItem(m_SelectedPrizeDataList.m_PrizeDataList[j].m_ItemType, m_SelectedPrizeDataList.m_PrizeDataList[j].m_Count);
				m_SelectedPrizePanelUI[j].SetActive(isActive: true);
				m_SelectedPrizePanelUI[j].gameObject.SetActive(value: true);
				m_SelectedPrizePanelUI[j].transform.SetParent(m_SelectedPrizePanelActiveParentGrp, true);
				m_SortedSelectedPrizePanelUI.Add(m_SelectedPrizePanelUI[j]);
				m_ControllerScreenUIExtension.AddControllerBtnToRowList(2, m_SelectedPrizePanelUIControllerBtn[j]);
			}
		}
		m_ItemTypeAmountList.Clear();
		m_CompactCardDataList.Clear();
		for (int k = 0; k < ShelfManager.GetTournamentPrizeShelfList().Count; k++)
		{
			for (int l = 0; l < ShelfManager.GetTournamentPrizeShelfList()[k].GetCardCompartmentList().Count; l++)
			{
				for (int m = 0; m < ShelfManager.GetTournamentPrizeShelfList()[k].GetCardCompartmentList()[l].m_StoredCardList.Count; m++)
				{
					if (!ShelfManager.GetTournamentPrizeShelfList()[k].GetCardCompartmentList()[l].m_StoredCardList[m])
					{
						continue;
					}
					CardData cardData = ShelfManager.GetTournamentPrizeShelfList()[k].GetCardCompartmentList()[l].m_StoredCardList[m].m_Card3dUI.m_CardUI.GetCardData();
					bool flag = false;
					for (int n = 0; n < m_CompactCardDataList.Count; n++)
					{
						if (m_CompactCardDataList[n].cardSaveIndex == CPlayerData.GetCardSaveIndex(cardData) && m_CompactCardDataList[n].expansionType == cardData.expansionType && m_CompactCardDataList[n].isDestiny == cardData.isDestiny && m_CompactCardDataList[n].gradedCardIndex == cardData.cardGrade)
						{
							m_CompactCardDataList[n].amount++;
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						CompactCardDataAmount compactCardDataAmount = new CompactCardDataAmount();
						compactCardDataAmount.cardSaveIndex = CPlayerData.GetCardSaveIndex(cardData);
						compactCardDataAmount.expansionType = cardData.expansionType;
						compactCardDataAmount.isDestiny = cardData.isDestiny;
						compactCardDataAmount.gradedCardIndex = cardData.cardGrade;
						compactCardDataAmount.amount = 1;
						m_CompactCardDataList.Add(compactCardDataAmount);
					}
				}
			}
			for (int num = 0; num < ShelfManager.GetTournamentPrizeShelfList()[k].GetShelfItemCompartmentList().Count; num++)
			{
				EItemType itemType = ShelfManager.GetTournamentPrizeShelfList()[k].GetShelfItemCompartmentList()[num].GetItemType();
				int num2 = 0;
				if (itemType == EItemType.None)
				{
					continue;
				}
				num2 = ShelfManager.GetTournamentPrizeShelfList()[k].GetShelfItemCompartmentList()[num].GetItemCount();
				if (num2 <= 0)
				{
					continue;
				}
				bool flag2 = false;
				for (int num3 = 0; num3 < m_ItemTypeAmountList.Count; num3++)
				{
					if (m_ItemTypeAmountList[num3].itemType == itemType)
					{
						m_ItemTypeAmountList[num3].amount += num2;
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					ItemTypeAmount itemTypeAmount = new ItemTypeAmount();
					itemTypeAmount.itemType = itemType;
					itemTypeAmount.amount = num2;
					m_ItemTypeAmountList.Add(itemTypeAmount);
				}
			}
		}
		for (int num4 = 0; num4 < CPlayerData.m_TournamentData.m_PrizeDataList.Count; num4++)
		{
			for (int num5 = 0; num5 < CPlayerData.m_TournamentData.m_PrizeDataList[num4].m_PrizeDataList.Count; num5++)
			{
				if (CPlayerData.m_TournamentData.m_PrizeDataList[num4].m_PrizeDataList[num5].IsCard())
				{
					CardData cardData2 = CPlayerData.m_TournamentData.m_PrizeDataList[num4].m_PrizeDataList[num5].m_CardData;
					bool flag3 = false;
					for (int num6 = 0; num6 < m_CompactCardDataList.Count; num6++)
					{
						if (m_CompactCardDataList[num6].cardSaveIndex == CPlayerData.GetCardSaveIndex(cardData2) && m_CompactCardDataList[num6].expansionType == cardData2.expansionType && m_CompactCardDataList[num6].isDestiny == cardData2.isDestiny && m_CompactCardDataList[num6].gradedCardIndex == cardData2.cardGrade)
						{
							m_CompactCardDataList[num6].amount -= CPlayerData.m_TournamentData.m_PrizeDataList[num4].m_PrizeDataList[num5].m_Count;
							flag3 = true;
							break;
						}
					}
					if (!flag3)
					{
						CompactCardDataAmount compactCardDataAmount2 = new CompactCardDataAmount();
						compactCardDataAmount2.cardSaveIndex = CPlayerData.GetCardSaveIndex(cardData2);
						compactCardDataAmount2.expansionType = cardData2.expansionType;
						compactCardDataAmount2.isDestiny = cardData2.isDestiny;
						compactCardDataAmount2.gradedCardIndex = cardData2.cardGrade;
						compactCardDataAmount2.amount = -CPlayerData.m_TournamentData.m_PrizeDataList[num4].m_PrizeDataList[num5].m_Count;
						m_CompactCardDataList.Add(compactCardDataAmount2);
					}
				}
				else
				{
					if (!CPlayerData.m_TournamentData.m_PrizeDataList[num4].m_PrizeDataList[num5].IsItem())
					{
						continue;
					}
					bool flag4 = false;
					for (int num7 = 0; num7 < m_ItemTypeAmountList.Count; num7++)
					{
						if (m_ItemTypeAmountList[num7].itemType == CPlayerData.m_TournamentData.m_PrizeDataList[num4].m_PrizeDataList[num5].m_ItemType)
						{
							flag4 = true;
							m_ItemTypeAmountList[num7].amount -= CPlayerData.m_TournamentData.m_PrizeDataList[num4].m_PrizeDataList[num5].m_Count;
							if (m_ItemTypeAmountList[num7].amount > 0)
							{
							}
							break;
						}
					}
					if (!flag4)
					{
						ItemTypeAmount itemTypeAmount2 = new ItemTypeAmount();
						itemTypeAmount2.itemType = CPlayerData.m_TournamentData.m_PrizeDataList[num4].m_PrizeDataList[num5].m_ItemType;
						itemTypeAmount2.amount = -CPlayerData.m_TournamentData.m_PrizeDataList[num4].m_PrizeDataList[num5].m_Count;
						m_ItemTypeAmountList.Add(itemTypeAmount2);
					}
				}
			}
		}
		m_CurrentPageIndex = 0;
		m_MaxPageIndex = (m_ItemTypeAmountList.Count + m_CompactCardDataList.Count) / 8;
		m_CurrentPageText.text = m_CurrentPageIndex + 1 + "/" + (m_MaxPageIndex + 1);
		m_TotalValue = 0f;
		for (int num8 = 0; num8 < CPlayerData.m_TournamentData.m_PrizeDataList[m_CurrentPrizeIndex].m_PrizeDataList.Count; num8++)
		{
			int count = CPlayerData.m_TournamentData.m_PrizeDataList[m_CurrentPrizeIndex].m_PrizeDataList[num8].m_Count;
			if (CPlayerData.m_TournamentData.m_PrizeDataList[m_CurrentPrizeIndex].m_PrizeDataList[num8].IsCard())
			{
				CardData cardData3 = CPlayerData.m_TournamentData.m_PrizeDataList[m_CurrentPrizeIndex].m_PrizeDataList[num8].m_CardData;
				m_TotalValue += CPlayerData.GetCardMarketPrice(cardData3) * (float)count;
			}
			else if (CPlayerData.m_TournamentData.m_PrizeDataList[m_CurrentPrizeIndex].m_PrizeDataList[num8].IsItem())
			{
				m_TotalValue += CPlayerData.GetItemMarketPrice(CPlayerData.m_TournamentData.m_PrizeDataList[m_CurrentPrizeIndex].m_PrizeDataList[num8].m_ItemType) * (float)count;
			}
		}
		m_TotalValueText.text = GameInstance.GetPriceString(m_TotalValue);
		RefreshPrizePanelUIIndex();
		EvaluateCurrentCapacity();
		EvaluateInventoryUI();
		base.OnOpenScreen();
	}

	private void EvaluateInventoryUI()
	{
		for (int i = 0; i < m_InventoryPrizePanelUI.Count; i++)
		{
			m_InventoryPrizePanelUI[i].SetActive(isActive: false);
		}
		int num = 0;
		for (int j = 0; j < m_InventoryPrizePanelUI.Count; j++)
		{
			num = m_CurrentPageIndex * 8 + j;
			bool flag = false;
			if (num > m_CompactCardDataList.Count - 1)
			{
				flag = true;
				num -= m_CompactCardDataList.Count;
			}
			if (flag)
			{
				if (num >= m_ItemTypeAmountList.Count)
				{
					break;
				}
				m_InventoryPrizePanelUI[j].InitItem(m_ItemTypeAmountList[num].itemType, m_ItemTypeAmountList[num].amount);
				m_InventoryPrizePanelUI[j].SetActive(isActive: true);
				continue;
			}
			if (num >= m_CompactCardDataList.Count)
			{
				break;
			}
			CardData cardData = CPlayerData.GetCardData(m_CompactCardDataList[num].cardSaveIndex, m_CompactCardDataList[num].expansionType, m_CompactCardDataList[num].isDestiny);
			cardData.cardGrade = m_CompactCardDataList[num].gradedCardIndex;
			m_InventoryPrizePanelUI[j].InitCard(cardData, m_CompactCardDataList[num].amount);
			m_InventoryPrizePanelUI[j].SetActive(isActive: true);
		}
		m_NextButton.interactable = m_CurrentPageIndex < m_MaxPageIndex;
		m_PreviousButton.interactable = m_CurrentPageIndex > 0;
	}

	protected override void OnCloseScreen()
	{
		m_HostTournamentScreen.OnCloseTournamentSelectPrizeScreen();
		base.OnCloseScreen();
	}

	public void UpdatePrizeIndex(int prizeIndex)
	{
		m_CurrentPrizeIndex = prizeIndex;
		m_SelectedPrizeDataList = CPlayerData.m_TournamentData.m_PrizeDataList[prizeIndex];
	}

	public void OnPressNextPageBtn()
	{
		if (m_CurrentPageIndex < m_MaxPageIndex)
		{
			m_CurrentPageIndex++;
			m_CurrentPageText.text = m_CurrentPageIndex + 1 + "/" + (m_MaxPageIndex + 1);
			EvaluateInventoryUI();
		}
	}

	public void OnPressPreviousPageBtn()
	{
		if (m_CurrentPageIndex > 0)
		{
			m_CurrentPageIndex--;
			m_CurrentPageText.text = m_CurrentPageIndex + 1 + "/" + (m_MaxPageIndex + 1);
			EvaluateInventoryUI();
		}
	}

	public void OnPressSelectPrizeItem(bool isInventory, int prizeDataIndex)
	{
		int index = prizeDataIndex - m_CompactCardDataList.Count + m_CurrentPageIndex * 8;
		if (isInventory)
		{
			int num = 1;
			if (!CSingleton<InteractionPlayerController>.Instance.IsCardPackType(m_ItemTypeAmountList[index].itemType))
			{
				num = 4;
			}
			if (CPlayerData.m_TournamentData.m_PrizeDataList[m_CurrentPrizeIndex].m_PrizeDataList.Count < 8 && m_CurrentCapacity + num <= m_MaxCapacity)
			{
				TournamentPrizeData tournamentPrizeData = new TournamentPrizeData();
				tournamentPrizeData.m_ItemType = m_ItemTypeAmountList[index].itemType;
				tournamentPrizeData.m_CardData = null;
				tournamentPrizeData.m_Count = 1;
				if (m_CurrentPrizeIndex == 3)
				{
					tournamentPrizeData.m_Count = 5;
				}
				if (m_ItemTypeAmountList[index].amount >= tournamentPrizeData.m_Count)
				{
					m_ItemTypeAmountList[index].amount -= tournamentPrizeData.m_Count;
					_ = m_ItemTypeAmountList[index].amount;
					_ = 0;
					CPlayerData.m_TournamentData.m_PrizeDataList[m_CurrentPrizeIndex].m_PrizeDataList.Add(tournamentPrizeData);
					m_TotalValue += CPlayerData.GetItemMarketPrice(m_ItemTypeAmountList[index].itemType) * (float)tournamentPrizeData.m_Count;
					for (int i = 0; i < m_SelectedPrizeDataList.m_PrizeDataList.Count; i++)
					{
						if (!m_SelectedPrizePanelUI[i].IsActive())
						{
							m_SelectedPrizePanelUI[i].InitItem(tournamentPrizeData.m_ItemType, tournamentPrizeData.m_Count);
							m_SelectedPrizePanelUI[i].SetActive(isActive: true);
							m_SelectedPrizePanelUI[i].gameObject.SetActive(value: true);
							m_SelectedPrizePanelUI[i].transform.SetParent(m_SelectedPrizePanelActiveParentGrp, true);
							m_SortedSelectedPrizePanelUI.Add(m_SelectedPrizePanelUI[i]);
							m_ControllerScreenUIExtension.AddControllerBtnToRowList(2, m_SelectedPrizePanelUIControllerBtn[i]);
							break;
						}
					}
				}
				else if (tournamentPrizeData.m_Count == 5)
				{
					NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.TournamentPrizeTop8NeedFiveItems);
				}
				else
				{
					NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.TournamentPrizeNotEnoughInventory);
				}
			}
			else
			{
				NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.GenericNoSlot);
			}
			RefreshPrizePanelUIIndex();
			EvaluateCurrentCapacity();
			EvaluateInventoryUI();
		}
		else
		{
			EItemType itemType = CPlayerData.m_TournamentData.m_PrizeDataList[m_CurrentPrizeIndex].m_PrizeDataList[prizeDataIndex].m_ItemType;
			int num2 = 1;
			if (m_CurrentPrizeIndex == 3)
			{
				num2 = 5;
			}
			bool flag = false;
			for (int j = 0; j < m_ItemTypeAmountList.Count; j++)
			{
				if (m_ItemTypeAmountList[j].itemType == itemType)
				{
					m_ItemTypeAmountList[j].amount += num2;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ItemTypeAmount itemTypeAmount = new ItemTypeAmount();
				itemTypeAmount.itemType = itemType;
				itemTypeAmount.amount = num2;
				m_ItemTypeAmountList.Add(itemTypeAmount);
			}
			CPlayerData.m_TournamentData.m_PrizeDataList[m_CurrentPrizeIndex].m_PrizeDataList.RemoveAt(prizeDataIndex);
			m_TotalValue -= CPlayerData.GetItemMarketPrice(itemType) * (float)num2;
			for (int k = 0; k < m_SortedSelectedPrizePanelUI.Count; k++)
			{
				if (m_SortedSelectedPrizePanelUI[k].GetIndex() == prizeDataIndex && m_SortedSelectedPrizePanelUI[k].IsActive())
				{
					m_SortedSelectedPrizePanelUI[k].UpdateIndex(-1);
					m_SortedSelectedPrizePanelUI[k].SetActive(isActive: false);
					m_SortedSelectedPrizePanelUI[k].gameObject.SetActive(value: false);
					m_SortedSelectedPrizePanelUI[k].transform.SetParent(m_SelectedPrizePanelHiddenParentGrp, true);
					m_SortedSelectedPrizePanelUI.RemoveAt(k);
					m_ControllerScreenUIExtension.RemoveControllerBtnFromRowListAt(2, k);
					break;
				}
			}
			RefreshPrizePanelUIIndex();
			EvaluateCurrentCapacity();
			EvaluateInventoryUI();
			m_ControllerScreenUIExtension.UpdateNextActiveControllerButtonSelection();
		}
		m_TotalValueText.text = GameInstance.GetPriceString(m_TotalValue);
	}

	public void OnPressSelectPrizeCard(bool isInventory, int prizeDataIndex)
	{
		int index = prizeDataIndex + m_CurrentPageIndex * 8;
		if (isInventory)
		{
			int num = 1;
			if (CPlayerData.m_TournamentData.m_PrizeDataList[m_CurrentPrizeIndex].m_PrizeDataList.Count < 8 && m_CurrentCapacity + num <= m_MaxCapacity)
			{
				TournamentPrizeData tournamentPrizeData = new TournamentPrizeData();
				CardData cardData = CPlayerData.GetCardData(m_CompactCardDataList[index].cardSaveIndex, m_CompactCardDataList[index].expansionType, m_CompactCardDataList[index].isDestiny);
				cardData.cardGrade = m_CompactCardDataList[index].gradedCardIndex;
				tournamentPrizeData.m_ItemType = EItemType.None;
				tournamentPrizeData.m_CardData = cardData;
				tournamentPrizeData.m_Count = 1;
				if (m_CurrentPrizeIndex == 3)
				{
					tournamentPrizeData.m_Count = 5;
				}
				if (m_CompactCardDataList[index].amount >= tournamentPrizeData.m_Count)
				{
					m_CompactCardDataList[index].amount -= tournamentPrizeData.m_Count;
					_ = m_CompactCardDataList[index].amount;
					_ = 0;
					CPlayerData.m_TournamentData.m_PrizeDataList[m_CurrentPrizeIndex].m_PrizeDataList.Add(tournamentPrizeData);
					m_TotalValue += CPlayerData.GetCardMarketPrice(cardData) * (float)tournamentPrizeData.m_Count;
					for (int i = 0; i < m_SelectedPrizeDataList.m_PrizeDataList.Count; i++)
					{
						if (!m_SelectedPrizePanelUI[i].IsActive())
						{
							m_SelectedPrizePanelUI[i].InitCard(tournamentPrizeData.m_CardData, tournamentPrizeData.m_Count);
							m_SelectedPrizePanelUI[i].SetActive(isActive: true);
							m_SelectedPrizePanelUI[i].gameObject.SetActive(value: true);
							m_SelectedPrizePanelUI[i].transform.SetParent(m_SelectedPrizePanelActiveParentGrp, true);
							m_SortedSelectedPrizePanelUI.Add(m_SelectedPrizePanelUI[i]);
							m_ControllerScreenUIExtension.AddControllerBtnToRowList(2, m_SelectedPrizePanelUIControllerBtn[i]);
							break;
						}
					}
				}
				else if (tournamentPrizeData.m_Count == 5)
				{
					NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.TournamentPrizeTop8NeedFiveItems);
				}
				else
				{
					NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.TournamentPrizeNotEnoughInventory);
				}
			}
			else
			{
				NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.GenericNoSlot);
			}
			RefreshPrizePanelUIIndex();
			EvaluateCurrentCapacity();
			EvaluateInventoryUI();
		}
		else
		{
			CardData cardData2 = CPlayerData.m_TournamentData.m_PrizeDataList[m_CurrentPrizeIndex].m_PrizeDataList[prizeDataIndex].m_CardData;
			int num2 = 1;
			if (m_CurrentPrizeIndex == 3)
			{
				num2 = 5;
			}
			bool flag = false;
			for (int j = 0; j < m_CompactCardDataList.Count; j++)
			{
				if (m_CompactCardDataList[j].cardSaveIndex == CPlayerData.GetCardSaveIndex(cardData2) && m_CompactCardDataList[j].expansionType == cardData2.expansionType && m_CompactCardDataList[j].isDestiny == cardData2.isDestiny && m_CompactCardDataList[j].gradedCardIndex == cardData2.cardGrade)
				{
					m_CompactCardDataList[j].amount += num2;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				CompactCardDataAmount compactCardDataAmount = new CompactCardDataAmount();
				compactCardDataAmount.cardSaveIndex = CPlayerData.GetCardSaveIndex(cardData2);
				compactCardDataAmount.expansionType = cardData2.expansionType;
				compactCardDataAmount.isDestiny = cardData2.isDestiny;
				compactCardDataAmount.gradedCardIndex = cardData2.cardGrade;
				compactCardDataAmount.amount = num2;
				m_CompactCardDataList.Add(compactCardDataAmount);
			}
			CPlayerData.m_TournamentData.m_PrizeDataList[m_CurrentPrizeIndex].m_PrizeDataList.RemoveAt(prizeDataIndex);
			m_TotalValue -= CPlayerData.GetCardMarketPrice(cardData2) * (float)num2;
			for (int k = 0; k < m_SortedSelectedPrizePanelUI.Count; k++)
			{
				if (m_SortedSelectedPrizePanelUI[k].GetIndex() == prizeDataIndex && m_SortedSelectedPrizePanelUI[k].IsActive())
				{
					m_SortedSelectedPrizePanelUI[k].UpdateIndex(-1);
					m_SortedSelectedPrizePanelUI[k].SetActive(isActive: false);
					m_SortedSelectedPrizePanelUI[k].gameObject.SetActive(value: false);
					m_SortedSelectedPrizePanelUI[k].transform.SetParent(m_SelectedPrizePanelHiddenParentGrp, true);
					m_SortedSelectedPrizePanelUI.RemoveAt(k);
					m_ControllerScreenUIExtension.RemoveControllerBtnFromRowListAt(2, k);
					break;
				}
			}
			RefreshPrizePanelUIIndex();
			EvaluateCurrentCapacity();
			EvaluateInventoryUI();
			m_ControllerScreenUIExtension.UpdateNextActiveControllerButtonSelection();
		}
		m_TotalValueText.text = GameInstance.GetPriceString(m_TotalValue);
	}

	private void RefreshPrizePanelUIIndex()
	{
		int num = 0;
		for (int i = 0; i < m_SortedSelectedPrizePanelUI.Count; i++)
		{
			if (m_SortedSelectedPrizePanelUI[i].IsActive())
			{
				m_SortedSelectedPrizePanelUI[i].UpdateIndex(num);
				num++;
			}
		}
	}

	private void EvaluateCurrentCapacity()
	{
		m_CurrentCapacity = 0;
		for (int i = 0; i < CPlayerData.m_TournamentData.m_PrizeDataList[m_CurrentPrizeIndex].m_PrizeDataList.Count; i++)
		{
			if (CPlayerData.m_TournamentData.m_PrizeDataList[m_CurrentPrizeIndex].m_PrizeDataList[i].IsCard())
			{
				m_CurrentCapacity++;
			}
			else if (CPlayerData.m_TournamentData.m_PrizeDataList[m_CurrentPrizeIndex].m_PrizeDataList[i].IsItem())
			{
				if (CSingleton<InteractionPlayerController>.Instance.IsCardPackType(CPlayerData.m_TournamentData.m_PrizeDataList[m_CurrentPrizeIndex].m_PrizeDataList[i].m_ItemType))
				{
					m_CurrentCapacity++;
				}
				else
				{
					m_CurrentCapacity += 4;
				}
			}
		}
		m_CurrentCapacityText.text = m_CurrentCapacity + "/" + m_MaxCapacity;
	}
}
