using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HostTournamentScreen : UIScreenBase
{
	public HostTournamentSelectPrizeScreen m_HostTournamentSelectPrizeScreen;

	public ConfirmCancelTournamentScreen m_ConfirmCancelTournamentScreen;

	public List<TournamentPrizeUIGrp> m_TournamentPrizeUIGrpList;

	public List<GameObject> m_RegistrationShowList;

	public List<GameObject> m_HostingShowList;

	public TMP_InputField m_SetEntryFeeInput;

	public TextMeshProUGUI m_SetEntryFeeInputDisplay;

	public TextMeshProUGUI m_SetEntryFee;

	public TextMeshProUGUI m_EntryFeeSet;

	public TextMeshProUGUI m_TotalValueText;

	public TextMeshProUGUI m_PlayerCapacityText;

	public TextMeshProUGUI m_RegisteredAmountText;

	public TextMeshProUGUI m_ShopName;

	public TextMeshProUGUI m_ShopLevelRequiredText;

	public GameObject m_LockedGrp;

	public GameObject m_InputTextGrp;

	public GameObject m_PlayerSignUpButton;

	public GameObject m_PlayerSignOutButton;

	public List<Image> m_RewardSideItemImageList;

	public List<CardUI> m_RewardSideCardList;

	private List<Vector3> m_RewardSideItemImageScaleList = new List<Vector3>();

	private int m_CapacityAmount = 8;

	private int m_LevelRequirement;

	private float m_PriceSet;

	private float m_TotalValue;

	private bool m_IsHostingTournament;

	private bool m_HasReachedLevelRequired;

	protected override void OnOpenScreen()
	{
		if (m_RewardSideItemImageScaleList.Count == 0)
		{
			for (int i = 0; i < m_RewardSideItemImageList.Count; i++)
			{
				m_RewardSideItemImageScaleList.Add(m_RewardSideItemImageList[i].transform.localScale);
			}
		}
		m_IsHostingTournament = CPlayerData.m_TournamentData.m_IsHostingTournament;
		for (int j = 0; j < m_RegistrationShowList.Count; j++)
		{
			m_RegistrationShowList[j].SetActive(!m_IsHostingTournament);
		}
		for (int k = 0; k < m_HostingShowList.Count; k++)
		{
			m_HostingShowList[k].SetActive(m_IsHostingTournament);
		}
		for (int l = 0; l < m_TournamentPrizeUIGrpList.Count; l++)
		{
			m_TournamentPrizeUIGrpList[l].UpdatePrizeData(CPlayerData.m_TournamentData.m_PrizeDataList[l]);
		}
		if (m_IsHostingTournament)
		{
			m_PlayerSignUpButton.SetActive(!CPlayerData.m_IsPlayerRegisteredForTournament);
			m_PlayerSignOutButton.SetActive(CPlayerData.m_IsPlayerRegisteredForTournament);
		}
		else
		{
			m_PlayerSignUpButton.SetActive(value: false);
			m_PlayerSignOutButton.SetActive(value: false);
		}
		m_PriceSet = CPlayerData.m_TournamentData.m_TournamentFee;
		m_ShopName.text = CPlayerData.PlayerName;
		m_SetEntryFee.text = GameInstance.GetPriceString(m_PriceSet);
		m_EntryFeeSet.text = GameInstance.GetPriceString(m_PriceSet);
		m_SetEntryFeeInputDisplay.text = GameInstance.GetPriceString(m_PriceSet);
		m_SetEntryFeeInputDisplay.gameObject.SetActive(value: false);
		m_SetEntryFee.gameObject.SetActive(value: true);
		if (CPlayerData.m_TournamentData.m_TournamentMaxPlayerCount < 8)
		{
			CPlayerData.m_TournamentData.m_TournamentMaxPlayerCount = 8;
		}
		EvaluateSignedUpCountText();
		EvaluateTotalValue();
		EvaluateSideRewardImage();
		EvaluateAutoFeeCalculation();
		if (m_LevelRequirement == 0)
		{
			m_LevelRequirement = InventoryBase.GetFurniturePurchaseData(EObjectType.TournamentPrizeShelf).levelRequirement;
		}
		if (CPlayerData.m_ShopLevel + 1 >= m_LevelRequirement)
		{
			m_HasReachedLevelRequired = true;
			m_LockedGrp.SetActive(value: false);
			m_InputTextGrp.SetActive(value: true);
		}
		else
		{
			m_HasReachedLevelRequired = false;
			m_ShopLevelRequiredText.text = LocalizationManager.GetTranslation("Shop Level XXX Required").Replace("XXX", m_LevelRequirement.ToString());
			m_LockedGrp.SetActive(value: true);
			m_InputTextGrp.SetActive(value: false);
		}
		base.OnOpenScreen();
	}

	protected override void OnCloseScreen()
	{
		base.OnCloseScreen();
	}

	public void OnCloseTournamentSelectPrizeScreen()
	{
		for (int i = 0; i < m_TournamentPrizeUIGrpList.Count; i++)
		{
			m_TournamentPrizeUIGrpList[i].UpdatePrizeData(CPlayerData.m_TournamentData.m_PrizeDataList[i]);
		}
		EvaluateTotalValue();
		EvaluateSideRewardImage();
		EvaluateAutoFeeCalculation();
	}

	private void EvaluateSignedUpCountText()
	{
		m_CapacityAmount = CPlayerData.m_TournamentData.m_TournamentMaxPlayerCount;
		string translation = LocalizationManager.GetTranslation("XXX Players");
		translation = translation.Replace("XXX", m_CapacityAmount.ToString());
		m_PlayerCapacityText.text = translation;
		if (CPlayerData.m_TournamentData.m_TournamentSignedUpCustomerCount >= m_CapacityAmount)
		{
			m_RegisteredAmountText.text = LocalizationManager.GetTranslation("Full");
		}
		else
		{
			m_RegisteredAmountText.text = CPlayerData.m_TournamentData.m_TournamentSignedUpCustomerCount + "/" + m_CapacityAmount;
		}
	}

	private void EvaluateTotalValue()
	{
		m_TotalValue = 0f;
		for (int i = 0; i < CPlayerData.m_TournamentData.m_PrizeDataList.Count; i++)
		{
			for (int j = 0; j < CPlayerData.m_TournamentData.m_PrizeDataList[i].m_PrizeDataList.Count; j++)
			{
				if (CPlayerData.m_TournamentData.m_PrizeDataList[i].m_PrizeDataList[j].IsCard())
				{
					CardData cardData = CPlayerData.m_TournamentData.m_PrizeDataList[i].m_PrizeDataList[j].m_CardData;
					m_TotalValue += CPlayerData.GetCardMarketPrice(cardData) * (float)CPlayerData.m_TournamentData.m_PrizeDataList[i].m_PrizeDataList[j].m_Count;
				}
				else if (CPlayerData.m_TournamentData.m_PrizeDataList[i].m_PrizeDataList[j].IsItem())
				{
					m_TotalValue += CPlayerData.GetItemMarketPrice(CPlayerData.m_TournamentData.m_PrizeDataList[i].m_PrizeDataList[j].m_ItemType) * (float)CPlayerData.m_TournamentData.m_PrizeDataList[i].m_PrizeDataList[j].m_Count;
				}
			}
		}
		m_TotalValueText.text = GameInstance.GetPriceString(m_TotalValue);
	}

	private void EvaluateAutoFeeCalculation()
	{
		if (!m_IsHostingTournament)
		{
			m_PriceSet = m_TotalValue / (float)m_CapacityAmount;
			m_SetEntryFee.text = GameInstance.GetPriceString(m_PriceSet);
			m_EntryFeeSet.text = GameInstance.GetPriceString(m_PriceSet);
			m_SetEntryFeeInputDisplay.text = GameInstance.GetPriceString(m_PriceSet);
		}
	}

	private void EvaluateSideRewardImage()
	{
		List<CardData> list = new List<CardData>();
		if (CPlayerData.m_TournamentData.m_PrizeDataList.Count > 0 && CPlayerData.m_TournamentData.m_PrizeDataList[0].m_PrizeDataList.Count > 2)
		{
			for (int i = 0; i < CPlayerData.m_TournamentData.m_PrizeDataList[0].m_PrizeDataList.Count; i++)
			{
				if (!CPlayerData.m_TournamentData.m_PrizeDataList[0].m_PrizeDataList[i].IsCard())
				{
					continue;
				}
				CardData cardData = CPlayerData.m_TournamentData.m_PrizeDataList[0].m_PrizeDataList[i].m_CardData;
				float cardMarketPrice = CPlayerData.GetCardMarketPrice(cardData);
				bool flag = false;
				if (cardMarketPrice < 500f)
				{
					continue;
				}
				for (int j = 0; j < list.Count; j++)
				{
					float cardMarketPrice2 = CPlayerData.GetCardMarketPrice(list[j]);
					if (cardMarketPrice > cardMarketPrice2)
					{
						flag = true;
						list.Insert(j, cardData);
						break;
					}
				}
				if (!flag)
				{
					list.Add(cardData);
				}
			}
		}
		if (list.Count > 2)
		{
			for (int k = 0; k < m_RewardSideCardList.Count; k++)
			{
				m_RewardSideCardList[k].SetCardUI(list[k]);
				m_RewardSideCardList[k].gameObject.SetActive(value: true);
			}
			for (int l = 0; l < m_RewardSideItemImageList.Count; l++)
			{
				m_RewardSideItemImageList[l].gameObject.SetActive(value: false);
			}
			return;
		}
		List<EItemType> list2 = new List<EItemType>();
		List<CardData> list3 = new List<CardData>();
		EItemType eItemType = EItemType.None;
		CardData cardData2 = null;
		float num = 0f;
		float num2 = 0f;
		for (int m = 0; m < CPlayerData.m_TournamentData.m_PrizeDataList.Count; m++)
		{
			eItemType = EItemType.None;
			cardData2 = null;
			num = 0f;
			num2 = 0f;
			for (int n = 0; n < CPlayerData.m_TournamentData.m_PrizeDataList[m].m_PrizeDataList.Count; n++)
			{
				if (CPlayerData.m_TournamentData.m_PrizeDataList[m].m_PrizeDataList[n].IsCard())
				{
					CardData cardData3 = CPlayerData.m_TournamentData.m_PrizeDataList[m].m_PrizeDataList[n].m_CardData;
					float cardMarketPrice3 = CPlayerData.GetCardMarketPrice(cardData3);
					if (cardMarketPrice3 > num)
					{
						num = cardMarketPrice3;
						cardData2 = cardData3;
					}
				}
				else if (CPlayerData.m_TournamentData.m_PrizeDataList[m].m_PrizeDataList[n].IsItem())
				{
					float itemMarketPrice = CPlayerData.GetItemMarketPrice(CPlayerData.m_TournamentData.m_PrizeDataList[m].m_PrizeDataList[n].m_ItemType);
					if (itemMarketPrice > num2)
					{
						num2 = itemMarketPrice;
						eItemType = CPlayerData.m_TournamentData.m_PrizeDataList[m].m_PrizeDataList[n].m_ItemType;
					}
				}
			}
			if (eItemType != EItemType.None)
			{
				list2.Add(eItemType);
			}
			if (cardData2 != null && cardData2.monsterType != EMonsterType.None)
			{
				list3.Add(cardData2);
			}
		}
		for (int num3 = 0; num3 < m_RewardSideCardList.Count; num3++)
		{
			m_RewardSideCardList[num3].gameObject.SetActive(value: false);
		}
		for (int num4 = 0; num4 < m_RewardSideItemImageList.Count; num4++)
		{
			m_RewardSideItemImageList[num4].gameObject.SetActive(value: false);
		}
		if (list3.Count == 0)
		{
			for (int num5 = 0; num5 < list2.Count && num5 < m_RewardSideItemImageList.Count; num5++)
			{
				ItemData itemData = InventoryBase.GetItemData(list2[num5]);
				m_RewardSideItemImageList[num5].sprite = itemData.icon;
				m_RewardSideItemImageList[num5].transform.localScale = m_RewardSideItemImageScaleList[num5] * itemData.iconScale;
				m_RewardSideItemImageList[num5].gameObject.SetActive(value: true);
			}
			return;
		}
		if (list2.Count == 0)
		{
			for (int num6 = 0; num6 < list3.Count && num6 < m_RewardSideCardList.Count; num6++)
			{
				m_RewardSideCardList[num6].SetCardUI(list3[num6]);
				m_RewardSideCardList[num6].gameObject.SetActive(value: true);
			}
			return;
		}
		if (list3.Count > 0)
		{
			m_RewardSideCardList[0].SetCardUI(list3[0]);
			m_RewardSideCardList[0].gameObject.SetActive(value: true);
		}
		if (list3.Count > 1)
		{
			m_RewardSideCardList[1].SetCardUI(list3[1]);
			m_RewardSideCardList[1].gameObject.SetActive(value: true);
			if (list3.Count > 2)
			{
				m_RewardSideCardList[2].SetCardUI(list3[2]);
				m_RewardSideCardList[2].gameObject.SetActive(value: true);
			}
			else if (list2.Count > 0)
			{
				ItemData itemData2 = InventoryBase.GetItemData(list2[0]);
				m_RewardSideItemImageList[2].sprite = itemData2.icon;
				m_RewardSideItemImageList[2].transform.localScale = m_RewardSideItemImageScaleList[2] * itemData2.iconScale;
				m_RewardSideItemImageList[2].gameObject.SetActive(value: true);
			}
		}
		else if (list2.Count > 0)
		{
			ItemData itemData3 = InventoryBase.GetItemData(list2[0]);
			m_RewardSideItemImageList[1].sprite = itemData3.icon;
			m_RewardSideItemImageList[1].transform.localScale = m_RewardSideItemImageScaleList[1] * itemData3.iconScale;
			m_RewardSideItemImageList[1].gameObject.SetActive(value: true);
			if (list2.Count > 1)
			{
				itemData3 = InventoryBase.GetItemData(list2[1]);
				m_RewardSideItemImageList[2].sprite = itemData3.icon;
				m_RewardSideItemImageList[2].transform.localScale = m_RewardSideItemImageScaleList[2] * itemData3.iconScale;
				m_RewardSideItemImageList[2].gameObject.SetActive(value: true);
			}
		}
	}

	public void OnPressConfirm()
	{
		if (!m_HasReachedLevelRequired || CPlayerData.m_TournamentData.m_IsHostingTournament || CPlayerData.m_TournamentData.m_IsTournamentDay)
		{
			return;
		}
		if (m_TotalValue <= 0f)
		{
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.TournamentPrizeSetupRequired);
			return;
		}
		CSingleton<CPlayerData>.Instance.ResetPlayerTournamentData();
		CPlayerData.m_TournamentData.m_IsHostingTournament = true;
		CPlayerData.m_TournamentData.m_TournamentFee = m_PriceSet;
		CPlayerData.m_TournamentData.m_TournamentTotalValue = m_TotalValue;
		CPlayerData.m_TournamentData.m_TournamentMaxPlayerCount = m_CapacityAmount;
		CPlayerData.m_TournamentData.m_TournamentSignedUpCustomerCount = 0;
		SoundManager.GenericConfirm();
		m_IsHostingTournament = CPlayerData.m_TournamentData.m_IsHostingTournament;
		m_EntryFeeSet.text = GameInstance.GetPriceString(m_PriceSet);
		m_RegisteredAmountText.text = "0/" + m_CapacityAmount;
		for (int i = 0; i < m_RegistrationShowList.Count; i++)
		{
			m_RegistrationShowList[i].SetActive(!m_IsHostingTournament);
		}
		for (int j = 0; j < m_HostingShowList.Count; j++)
		{
			m_HostingShowList[j].SetActive(m_IsHostingTournament);
		}
		m_PlayerSignUpButton.SetActive(value: true);
		m_PlayerSignOutButton.SetActive(value: false);
		m_ControllerScreenUIExtension.UpdateNextActiveControllerButtonSelection();
	}

	public void OnPressCancel()
	{
		if (m_HasReachedLevelRequired && CPlayerData.m_TournamentData.m_IsHostingTournament && !CPlayerData.m_TournamentData.m_IsTournamentDay)
		{
			if (CPlayerData.m_TournamentData.m_TournamentSignedUpCustomerCount > 0)
			{
				OpenChildScreen(m_ConfirmCancelTournamentScreen);
			}
			else
			{
				ConfirmCancelTournament();
			}
		}
	}

	public void ConfirmCancelTournament()
	{
		CPlayerData.m_TournamentData.m_IsHostingTournament = false;
		CPlayerData.m_TournamentData.m_TournamentSignedUpCustomerCount = 0;
		m_IsHostingTournament = CPlayerData.m_TournamentData.m_IsHostingTournament;
		for (int i = 0; i < m_RegistrationShowList.Count; i++)
		{
			m_RegistrationShowList[i].SetActive(!m_IsHostingTournament);
		}
		for (int j = 0; j < m_HostingShowList.Count; j++)
		{
			m_HostingShowList[j].SetActive(m_IsHostingTournament);
		}
		m_PlayerSignUpButton.SetActive(value: false);
		m_PlayerSignOutButton.SetActive(value: false);
		m_ControllerScreenUIExtension.UpdateNextActiveControllerButtonSelection();
	}

	public void OnPressPlayerSignUpTournament()
	{
		if (CPlayerData.m_TournamentData.m_IsTournamentDay)
		{
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.NoSlotToJoinTournament);
		}
		else if (CPlayerData.m_IsPlayerRegisteredForTournament)
		{
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.PlayerAlreadyJoinedTournament);
		}
		else if (CPlayerData.m_TournamentData.m_TournamentSignedUpCustomerCount < CPlayerData.m_TournamentData.m_TournamentMaxPlayerCount)
		{
			CPlayerData.m_TournamentData.m_TournamentSignedUpCustomerCount++;
			CPlayerData.m_IsPlayerRegisteredForTournament = true;
			m_PlayerSignUpButton.SetActive(value: false);
			m_PlayerSignOutButton.SetActive(value: true);
			EvaluateSignedUpCountText();
		}
		else
		{
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.NoSlotToJoinTournament);
		}
	}

	public void OnPressPlayerSignOutTournament()
	{
		if (CPlayerData.m_TournamentData.m_IsTournamentDay)
		{
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.CannotWithdrawTournament);
		}
		else if (CPlayerData.m_IsPlayerRegisteredForTournament)
		{
			CPlayerData.m_TournamentData.m_TournamentSignedUpCustomerCount--;
			CPlayerData.m_IsPlayerRegisteredForTournament = false;
			m_PlayerSignUpButton.SetActive(value: true);
			m_PlayerSignOutButton.SetActive(value: false);
			EvaluateSignedUpCountText();
		}
	}

	public void OnPressPlusCapacityBtn()
	{
		if (m_HasReachedLevelRequired && !CPlayerData.m_TournamentData.m_IsHostingTournament)
		{
			m_CapacityAmount += 4;
			if (m_CapacityAmount > 32)
			{
				m_CapacityAmount = 32;
			}
			string translation = LocalizationManager.GetTranslation("XXX Players");
			translation = translation.Replace("XXX", m_CapacityAmount.ToString());
			m_PlayerCapacityText.text = translation;
			EvaluateAutoFeeCalculation();
		}
	}

	public void OnPressMinusCapacityBtn()
	{
		if (m_HasReachedLevelRequired && !CPlayerData.m_TournamentData.m_IsHostingTournament)
		{
			m_CapacityAmount -= 4;
			if (m_CapacityAmount < 8)
			{
				m_CapacityAmount = 8;
			}
			string translation = LocalizationManager.GetTranslation("XXX Players");
			translation = translation.Replace("XXX", m_CapacityAmount.ToString());
			m_PlayerCapacityText.text = translation;
			EvaluateAutoFeeCalculation();
		}
	}

	public void OnPressPrizeSetup(int index)
	{
		if (m_HasReachedLevelRequired && !CPlayerData.m_TournamentData.m_IsHostingTournament)
		{
			if (ShelfManager.GetTournamentPrizeShelfList().Count <= 0)
			{
				NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.TournamentPrizeShelfRequired);
				return;
			}
			m_HostTournamentSelectPrizeScreen.UpdatePrizeIndex(index);
			OpenChildScreen(m_HostTournamentSelectPrizeScreen);
		}
	}

	public void OnInputChanged(string text)
	{
		if (m_HasReachedLevelRequired && !CPlayerData.m_TournamentData.m_IsHostingTournament)
		{
			float num = GameInstance.GetInvariantCultureDecimal(text) / GameInstance.GetCurrencyConversionRate();
			num = (float)Mathf.RoundToInt(num * GameInstance.GetCurrencyRoundDivideAmount()) / GameInstance.GetCurrencyRoundDivideAmount();
			m_SetEntryFeeInputDisplay.text = GameInstance.GetPriceString(num);
			m_SetEntryFeeInputDisplay.gameObject.SetActive(value: true);
			m_SetEntryFee.gameObject.SetActive(value: false);
		}
	}

	public void OnInputTextSelected(string text)
	{
		if (m_HasReachedLevelRequired && !CPlayerData.m_TournamentData.m_IsHostingTournament)
		{
			m_SetEntryFeeInputDisplay.gameObject.SetActive(value: true);
			if (CSingleton<CGameManager>.Instance.m_CurrencyType == EMoneyCurrencyType.Yen)
			{
				m_SetEntryFeeInput.text = GameInstance.GetPriceString(m_PriceSet, useDashAsZero: false, useCurrencySymbol: false, useCentSymbol: false, "F0");
			}
			else
			{
				m_SetEntryFeeInput.text = GameInstance.GetPriceString(m_PriceSet, useDashAsZero: false, useCurrencySymbol: false);
			}
			m_SetEntryFee.gameObject.SetActive(value: false);
		}
	}

	public void OnInputTextUpdated(string text)
	{
		if (m_HasReachedLevelRequired && !CPlayerData.m_TournamentData.m_IsHostingTournament)
		{
			float num = GameInstance.GetInvariantCultureDecimal(text) / GameInstance.GetCurrencyConversionRate();
			m_PriceSet = (float)Mathf.RoundToInt(num * GameInstance.GetCurrencyRoundDivideAmount()) / GameInstance.GetCurrencyRoundDivideAmount();
			if (m_PriceSet < 0f)
			{
				m_PriceSet = 0f;
			}
			if (CSingleton<CGameManager>.Instance.m_CurrencyType == EMoneyCurrencyType.Yen)
			{
				m_SetEntryFeeInput.text = GameInstance.GetPriceString(m_PriceSet, useDashAsZero: false, useCurrencySymbol: false, useCentSymbol: false, "F0");
			}
			else
			{
				m_SetEntryFeeInput.text = GameInstance.GetPriceString(m_PriceSet, useDashAsZero: false, useCurrencySymbol: false);
			}
			m_SetEntryFeeInputDisplay.text = GameInstance.GetPriceString(m_PriceSet);
			m_SetEntryFee.text = GameInstance.GetPriceString(m_PriceSet);
			m_SetEntryFeeInputDisplay.gameObject.SetActive(value: false);
			m_SetEntryFee.gameObject.SetActive(value: true);
		}
	}
}
