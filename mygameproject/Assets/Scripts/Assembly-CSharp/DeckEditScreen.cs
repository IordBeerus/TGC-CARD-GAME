using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeckEditScreen : GenericSliderScreen
{
	public CanvasGroup m_CanvasGrp;

	public DeckListScreen m_DeckListScreen;

	public DeckCardPlusMinusScreen m_DeckCardPlusMinusScreen;

	public DeckboxPlaymatNameEditScreen m_DeckboxPlaymatNameEditScreen;

	public List<DeckCardEditPanelUI> m_DeckCardEditPanelUIList;

	public GameObject m_ScrollEndParent;

	public Transform m_InfoCardGrp;

	public Transform m_DeckInfoGrp;

	public Transform m_CardScrollOffsetPosStart;

	public Transform m_CardScrollOffsetPosEnd;

	public CardUI m_InfoCardUI;

	public Animation m_InfoCardAnim;

	public Image m_DeckBoxImage;

	public Image m_PlaymatImage;

	public Transform m_ScreenRatioScaleCheckStart;

	public Transform m_ScreenRatioScaleCheckEnd;

	public TextMeshProUGUI m_DeckNameText;

	public TextMeshProUGUI m_DeckCardCountText;

	public TextMeshProUGUI m_BasicCardCountText;

	public TextMeshProUGUI m_EvoCardCountText;

	public TextMeshProUGUI m_CardFireCountText;

	public TextMeshProUGUI m_CardEarthCountText;

	public TextMeshProUGUI m_CardWaterCountText;

	public TextMeshProUGUI m_CardWindCountText;

	public TextMeshProUGUI m_FireAtkRangeText;

	public TextMeshProUGUI m_EarthAtkRangeText;

	public TextMeshProUGUI m_WaterAtkRangeText;

	public TextMeshProUGUI m_WindAtkRangeText;

	public List<PlayCardElementDamageDisplay> m_PlayCardElementDamageDisplayList;

	private DeckCompactCardDataList m_CopiedDeckData;

	private bool m_IsShowingCanvasGrpAlpha;

	private bool m_IsHidingCanvasGrpAlpha;

	public bool m_PasteDeckCanReplaceMissingCard = true;

	private float m_CanvasGrpAlphaLerpTimer;

	private float m_InfoGrpScale = 1f;

	private int m_DeckIndex;

	private int m_CurrentSelectedSlotIndex;

	private int m_TotalDeckCardCount;

	protected override void Awake()
	{
		base.Awake();
		for (int i = 0; i < m_DeckCardEditPanelUIList.Count; i++)
		{
			m_DeckCardEditPanelUIList[i].Init(this, i);
			m_DeckCardEditPanelUIList[i].SetActive(isActive: false);
		}
		for (int j = 0; j < m_PlayCardElementDamageDisplayList.Count; j++)
		{
			m_PlayCardElementDamageDisplayList[j].ShowElementPower(j, 0, 0, null);
		}
		m_InfoCardUI.gameObject.SetActive(value: false);
	}

	protected override void Init()
	{
		base.Init();
	}

	public void OpenDeckEditScreen(int deckIndex)
	{
		m_DeckIndex = deckIndex;
		OpenScreen();
	}

	protected override void OnOpenScreen()
	{
		EvaluateCardPanelUI();
		m_PosX = 0f;
		m_LerpPosX = 0f;
		base.OnOpenScreen();
		m_InfoCardUI.gameObject.SetActive(value: false);
		EvaluateScreenRatioScaleCheck();
	}

	protected override void OnCloseScreen()
	{
		base.OnCloseScreen();
		m_DeckListScreen.OnCloseDeckEditScreen();
	}

	protected override void RunUpdate()
	{
		base.RunUpdate();
		if (m_IsShowingCanvasGrpAlpha)
		{
			m_CanvasGrpAlphaLerpTimer += Time.deltaTime * 2f;
			m_CanvasGrp.alpha = Mathf.Lerp(0f, 1f, m_CanvasGrpAlphaLerpTimer);
			if (m_CanvasGrpAlphaLerpTimer >= 1f)
			{
				m_IsShowingCanvasGrpAlpha = false;
				m_CanvasGrpAlphaLerpTimer = 1f;
				CSingleton<InteractionPlayerController>.Instance.ExitSelectingCardFromGradedCardUIScreenResetCamera();
			}
		}
		else if (m_IsHidingCanvasGrpAlpha)
		{
			m_CanvasGrpAlphaLerpTimer -= Time.deltaTime * 2f;
			m_CanvasGrp.alpha = Mathf.Lerp(0f, 1f, m_CanvasGrpAlphaLerpTimer);
			if (m_CanvasGrpAlphaLerpTimer <= 0f)
			{
				m_IsShowingCanvasGrpAlpha = false;
				m_CanvasGrpAlphaLerpTimer = 0f;
			}
		}
	}

	public void OnPressCopyButton()
	{
		DeckCompactCardDataList deckCompactCardDataList = new DeckCompactCardDataList();
		deckCompactCardDataList.deckName = CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].deckName;
		deckCompactCardDataList.deckBoxIndex = CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].deckBoxIndex;
		deckCompactCardDataList.playmatIndex = CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].playmatIndex;
		deckCompactCardDataList.compactCardDataAmountList = new List<CompactCardDataAmount>();
		for (int i = 0; i < CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].compactCardDataAmountList.Count; i++)
		{
			CompactCardDataAmount compactCardDataAmount = new CompactCardDataAmount();
			compactCardDataAmount.amount = CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].compactCardDataAmountList[i].amount;
			compactCardDataAmount.cardSaveIndex = CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].compactCardDataAmountList[i].cardSaveIndex;
			compactCardDataAmount.expansionType = CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].compactCardDataAmountList[i].expansionType;
			compactCardDataAmount.gradedCardIndex = CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].compactCardDataAmountList[i].gradedCardIndex;
			compactCardDataAmount.isDestiny = CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].compactCardDataAmountList[i].isDestiny;
			deckCompactCardDataList.compactCardDataAmountList.Add(compactCardDataAmount);
		}
		m_CopiedDeckData = deckCompactCardDataList;
		NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.DeckDataCopied);
		SoundManager.GenericConfirm();
	}

	public void OnPressPasteButton()
	{
		if (CPlayerData.m_CurrentSelectedDeckIndex == m_DeckIndex && CPlayerData.m_TournamentData.m_IsTournamentDay && !CPlayerData.m_TournamentData.m_IsTournamentDayOver && CPlayerData.m_PlayerTournamentData.m_IsTournamentCustomer && (CPlayerData.m_TournamentData.m_TournamentCurrentRound > 0 || CPlayerData.m_PlayerTournamentData.m_HasRegisteredTournamentResult))
		{
			SoundManager.GenericMenuClose();
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.CannotModifyDeckDuringTournament);
			return;
		}
		if (m_CopiedDeckData == null)
		{
			SoundManager.GenericMenuClose();
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.NoDeckDataToPaste);
			return;
		}
		List<EMonsterType> list = new List<EMonsterType>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		List<int> list4 = new List<int>();
		if (m_CopiedDeckData == null)
		{
			return;
		}
		CompactCardDataAmount compactCardDataAmount = null;
		for (int i = 0; i < CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].compactCardDataAmountList.Count; i++)
		{
			compactCardDataAmount = CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].compactCardDataAmountList[i];
			CPlayerData.AddCard(CPlayerData.GetCardData(compactCardDataAmount.cardSaveIndex, compactCardDataAmount.expansionType, compactCardDataAmount.isDestiny), compactCardDataAmount.amount);
		}
		DeckCompactCardDataList deckCompactCardDataList = new DeckCompactCardDataList();
		deckCompactCardDataList.deckName = m_CopiedDeckData.deckName;
		deckCompactCardDataList.deckBoxIndex = m_CopiedDeckData.deckBoxIndex;
		deckCompactCardDataList.playmatIndex = m_CopiedDeckData.playmatIndex;
		deckCompactCardDataList.compactCardDataAmountList = new List<CompactCardDataAmount>();
		for (int j = 0; j < m_CopiedDeckData.compactCardDataAmountList.Count; j++)
		{
			CompactCardDataAmount compactCardDataAmount2 = new CompactCardDataAmount();
			compactCardDataAmount2.amount = m_CopiedDeckData.compactCardDataAmountList[j].amount;
			compactCardDataAmount2.cardSaveIndex = m_CopiedDeckData.compactCardDataAmountList[j].cardSaveIndex;
			compactCardDataAmount2.expansionType = m_CopiedDeckData.compactCardDataAmountList[j].expansionType;
			compactCardDataAmount2.gradedCardIndex = m_CopiedDeckData.compactCardDataAmountList[j].gradedCardIndex;
			compactCardDataAmount2.isDestiny = m_CopiedDeckData.compactCardDataAmountList[j].isDestiny;
			deckCompactCardDataList.compactCardDataAmountList.Add(compactCardDataAmount2);
		}
		bool flag = true;
		CompactCardDataAmount compactCardDataAmount3 = null;
		CardData cardData = null;
		for (int k = 0; k < deckCompactCardDataList.compactCardDataAmountList.Count; k++)
		{
			compactCardDataAmount3 = deckCompactCardDataList.compactCardDataAmountList[k];
			cardData = CPlayerData.GetCardData(compactCardDataAmount3.cardSaveIndex, compactCardDataAmount3.expansionType, compactCardDataAmount3.isDestiny);
			int cardAmount = CPlayerData.GetCardAmount(cardData);
			int num = 0;
			if (cardAmount >= compactCardDataAmount3.amount)
			{
				CPlayerData.ReduceCard(cardData, compactCardDataAmount3.amount);
			}
			else if (cardAmount > 0)
			{
				num = deckCompactCardDataList.compactCardDataAmountList[k].amount - cardAmount;
				deckCompactCardDataList.compactCardDataAmountList[k].amount = cardAmount;
				CPlayerData.ReduceCard(cardData, cardAmount);
				flag = false;
			}
			else
			{
				num = deckCompactCardDataList.compactCardDataAmountList[k].amount;
				deckCompactCardDataList.compactCardDataAmountList[k].amount = 0;
				flag = false;
			}
			if (m_PasteDeckCanReplaceMissingCard && num > 0)
			{
				list4.Add(compactCardDataAmount3.cardSaveIndex);
				list.Add(cardData.monsterType);
				list2.Add(num);
				list3.Add(k);
			}
		}
		if (list.Count > 0)
		{
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				EMonsterType eMonsterType = list[num2];
				int num3 = list4[num2] - 30;
				if (num3 < 0)
				{
					num3 = 0;
				}
				int num4 = list4[num2] + 30;
				int count = CPlayerData.GetCardCollectedList(ECardExpansionType.Tetramon, isDimension: false).Count;
				if (num4 > count)
				{
					num4 = count;
				}
				for (int l = num3; l < num4; l++)
				{
					CardData cardData2 = CPlayerData.GetCardData(l, ECardExpansionType.Tetramon, isDestiny: false);
					if (cardData2.monsterType == eMonsterType && CPlayerData.GetCardAmount(cardData2) >= list2[num2])
					{
						CompactCardDataAmount compactCardDataAmount4 = new CompactCardDataAmount();
						compactCardDataAmount4.cardSaveIndex = l;
						compactCardDataAmount4.expansionType = ECardExpansionType.Tetramon;
						compactCardDataAmount4.isDestiny = false;
						compactCardDataAmount4.amount = list2[num2];
						deckCompactCardDataList.compactCardDataAmountList.Insert(list3[num2], compactCardDataAmount4);
						CPlayerData.ReduceCard(cardData2, list2[num2]);
						break;
					}
				}
			}
		}
		if (flag)
		{
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.DeckDataPasted);
		}
		else
		{
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.NotEnoughCardToPasteDeck);
			for (int num5 = deckCompactCardDataList.compactCardDataAmountList.Count - 1; num5 >= 0; num5--)
			{
				if (deckCompactCardDataList.compactCardDataAmountList[num5].amount == 0)
				{
					deckCompactCardDataList.compactCardDataAmountList.RemoveAt(num5);
				}
			}
		}
		CPlayerData.m_DeckCompactCardDataList[m_DeckIndex] = deckCompactCardDataList;
		EvaluateCardPanelUI();
		StartCoroutine(EvaluateActiveRestockUIScroller());
		SoundManager.GenericConfirm();
	}

	public void OnPressExportDeckDataAsText()
	{
		SoundManager.GenericConfirm();
		NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.DeckDataExported);
		CSingleton<PlayCardGameManager>.Instance.CopyDeckDataToClipboard(CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].compactCardDataAmountList);
	}

	public void OnPressImportDeckDataUsingText()
	{
		DeckCompactCardDataList deckCompactCardDataList = new DeckCompactCardDataList();
		if (m_CopiedDeckData != null)
		{
			deckCompactCardDataList.deckName = m_CopiedDeckData.deckName;
			deckCompactCardDataList.deckBoxIndex = m_CopiedDeckData.deckBoxIndex;
			deckCompactCardDataList.playmatIndex = m_CopiedDeckData.playmatIndex;
		}
		deckCompactCardDataList.compactCardDataAmountList = CSingleton<PlayCardGameManager>.Instance.PasteDeckDataFromClipboard(GUIUtility.systemCopyBuffer);
		if (deckCompactCardDataList.compactCardDataAmountList == null)
		{
			SoundManager.GenericMenuClose();
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.DeckDataImportFailed);
		}
		else
		{
			m_CopiedDeckData = deckCompactCardDataList;
			OnPressPasteButton();
		}
	}

	public void OnPressDeleteButton()
	{
		m_DeckListScreen.DeleteDeck(m_DeckIndex);
		OnPressBack();
		SoundManager.GenericConfirm();
	}

	public void OnPressEmptySlot(int index)
	{
		if (!m_IsShowingCanvasGrpAlpha && !m_IsHidingCanvasGrpAlpha)
		{
			m_CurrentSelectedSlotIndex = index;
			CSingleton<InteractionPlayerController>.Instance.StartSelectingCardFromDeckEditUIScreen();
			m_ControllerScreenUIExtension.SetControllerUIActive(isActive: false);
			SoundManager.GenericConfirm();
		}
	}

	public void OnPressOpenEditCard(CardData cardData, int index)
	{
		if (!m_IsShowingCanvasGrpAlpha && !m_IsHidingCanvasGrpAlpha)
		{
			m_CurrentSelectedSlotIndex = index;
			m_DeckCardPlusMinusScreen.OpenPlusMinusScreen(cardData, GetCurrentDeckCompactDataCardCount(), m_TotalDeckCardCount);
			SoundManager.GenericConfirm();
		}
	}

	public void OnPressEditDeck()
	{
		if (!m_IsShowingCanvasGrpAlpha && !m_IsHidingCanvasGrpAlpha)
		{
			m_DeckboxPlaymatNameEditScreen.OpenDeckboxPlaymatNameEditScreen(m_DeckIndex);
			SoundManager.GenericConfirm();
		}
	}

	public void UpdateSelectedCardData(CardData cardData)
	{
		if (cardData != null)
		{
			if (GetCurrentDeckSameMonsterTypeCardCount(cardData.monsterType) >= 4)
			{
				CPlayerData.AddCard(cardData, 1);
				NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.OnlyFourCopiesEachCardAllowed);
			}
			else if (m_TotalDeckCardCount >= GameInstance.GetMaxDeckCardCount())
			{
				CPlayerData.AddCard(cardData, 1);
				NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.MaxDeckCardLimitReached);
			}
			else
			{
				m_CurrentSelectedSlotIndex = AddCardDataToCompactCardData(ref CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].compactCardDataAmountList, cardData);
				EvaluateCardPanelUI();
				StartCoroutine(EvaluateActiveRestockUIScroller());
				m_InfoCardUI.SetCardUI(cardData);
				m_InfoCardUI.gameObject.SetActive(value: true);
				m_InfoCardAnim.Rewind();
				m_InfoCardAnim.Play();
				if (CPlayerData.GetCardAmount(cardData) > 0)
				{
					m_DeckCardPlusMinusScreen.OpenPlusMinusScreen(cardData, GetCurrentDeckCompactDataCardCount(), m_TotalDeckCardCount);
				}
			}
		}
		m_ControllerScreenUIExtension.SetControllerUIActive(isActive: true);
	}

	public void UpdateDeckCompactData(int addCount)
	{
		CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].compactCardDataAmountList[m_CurrentSelectedSlotIndex].amount += addCount;
		if (CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].compactCardDataAmountList[m_CurrentSelectedSlotIndex].amount <= 0)
		{
			CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].compactCardDataAmountList.RemoveAt(m_CurrentSelectedSlotIndex);
		}
	}

	public int GetCurrentDeckCompactDataCardCount()
	{
		return CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].compactCardDataAmountList[m_CurrentSelectedSlotIndex].amount;
	}

	public int GetCurrentDeckSameMonsterTypeCardCount(EMonsterType monsterType = EMonsterType.None)
	{
		int num = 0;
		CompactCardDataAmount compactCardDataAmount = null;
		EMonsterType eMonsterType = monsterType;
		if (monsterType == EMonsterType.None)
		{
			compactCardDataAmount = CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].compactCardDataAmountList[m_CurrentSelectedSlotIndex];
			eMonsterType = CPlayerData.GetCardData(compactCardDataAmount.cardSaveIndex, compactCardDataAmount.expansionType, compactCardDataAmount.isDestiny).monsterType;
		}
		for (int i = 0; i < CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].compactCardDataAmountList.Count; i++)
		{
			compactCardDataAmount = CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].compactCardDataAmountList[i];
			if (CPlayerData.GetCardData(compactCardDataAmount.cardSaveIndex, compactCardDataAmount.expansionType, compactCardDataAmount.isDestiny).monsterType == eMonsterType)
			{
				num += compactCardDataAmount.amount;
			}
		}
		return num;
	}

	private int AddCardDataToCompactCardData(ref List<CompactCardDataAmount> compactCardDataAmountList, CardData cardData)
	{
		int result = 0;
		bool flag = false;
		int cardSaveIndex = CPlayerData.GetCardSaveIndex(cardData);
		for (int i = 0; i < compactCardDataAmountList.Count; i++)
		{
			if (compactCardDataAmountList[i].cardSaveIndex == cardSaveIndex && compactCardDataAmountList[i].expansionType == cardData.expansionType && compactCardDataAmountList[i].isDestiny == cardData.isDestiny)
			{
				flag = true;
				compactCardDataAmountList[i].amount++;
				result = i;
				break;
			}
		}
		if (!flag)
		{
			CompactCardDataAmount compactCardDataAmount = new CompactCardDataAmount();
			compactCardDataAmount.expansionType = cardData.expansionType;
			compactCardDataAmount.isDestiny = cardData.isDestiny;
			compactCardDataAmount.cardSaveIndex = cardSaveIndex;
			compactCardDataAmount.amount = 1;
			result = compactCardDataAmountList.Count;
			compactCardDataAmountList.Add(compactCardDataAmount);
		}
		return result;
	}

	private void EvaluateCardPanelUI()
	{
		for (int i = 0; i < m_DeckCardEditPanelUIList.Count; i++)
		{
			m_DeckCardEditPanelUIList[i].SetActive(isActive: false);
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 1000;
		int num9 = 0;
		int num10 = 1000;
		int num11 = 0;
		int num12 = 1000;
		int num13 = 0;
		int num14 = 1000;
		int num15 = 0;
		CardData cardData = null;
		MonsterData monsterData = null;
		List<CompactCardDataAmount> compactCardDataAmountList = CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].compactCardDataAmountList;
		for (int j = 0; j < compactCardDataAmountList.Count + 1; j++)
		{
			if (num >= GameInstance.GetMaxDeckCardCount())
			{
				break;
			}
			if (j >= m_DeckCardEditPanelUIList.Count)
			{
				break;
			}
			if (j == compactCardDataAmountList.Count)
			{
				m_DeckCardEditPanelUIList[j].SetEmptyCardSlot();
				ScrollToUI(m_DeckCardEditPanelUIList[j].gameObject, instantSnapToPos: false, 0f);
			}
			else
			{
				cardData = CPlayerData.GetCardData(compactCardDataAmountList[j].cardSaveIndex, compactCardDataAmountList[j].expansionType, compactCardDataAmountList[j].isDestiny);
				int amount = compactCardDataAmountList[j].amount;
				m_DeckCardEditPanelUIList[j].SetCardUI(cardData, amount);
				num += amount;
				monsterData = InventoryBase.GetMonsterData(cardData.monsterType);
				if (monsterData.ElementIndex == EElementIndex.Fire)
				{
					num4 += amount;
				}
				else if (monsterData.ElementIndex == EElementIndex.Earth)
				{
					num5 += amount;
				}
				else if (monsterData.ElementIndex == EElementIndex.Water)
				{
					num6 += amount;
				}
				else if (monsterData.ElementIndex == EElementIndex.Wind)
				{
					num7 += amount;
				}
				if (monsterData.PreviousEvolution != EMonsterType.None)
				{
					num3 += amount;
				}
				else
				{
					num2 += amount;
				}
				if (monsterData.BaseStats.FireElement < num8)
				{
					num8 = monsterData.BaseStats.FireElement;
				}
				if (monsterData.BaseStats.FireElement > num9)
				{
					num9 = monsterData.BaseStats.FireElement;
				}
				if (monsterData.BaseStats.EarthElement < num10)
				{
					num10 = monsterData.BaseStats.EarthElement;
				}
				if (monsterData.BaseStats.EarthElement > num11)
				{
					num11 = monsterData.BaseStats.EarthElement;
				}
				if (monsterData.BaseStats.WaterElement < num12)
				{
					num12 = monsterData.BaseStats.WaterElement;
				}
				if (monsterData.BaseStats.WaterElement > num13)
				{
					num13 = monsterData.BaseStats.WaterElement;
				}
				if (monsterData.BaseStats.WindElement < num14)
				{
					num14 = monsterData.BaseStats.WindElement;
				}
				if (monsterData.BaseStats.WindElement > num15)
				{
					num15 = monsterData.BaseStats.WindElement;
				}
			}
			m_DeckCardEditPanelUIList[j].SetActive(isActive: true);
			m_ScrollEndParent.transform.SetParent(m_DeckCardEditPanelUIList[j].transform, true);
			m_ScrollEndParent.transform.position = m_DeckCardEditPanelUIList[j].transform.position;
			Vector3 position = m_ScrollEndParent.transform.position;
			position.y += m_CardScrollOffsetPosEnd.position.y - m_CardScrollOffsetPosStart.position.y;
			m_ScrollEndParent.transform.position = position;
			m_ScrollEndPosParent = m_ScrollEndParent;
		}
		if (num8 >= 1000)
		{
			num8 = 0;
		}
		if (num10 >= 1000)
		{
			num10 = 0;
		}
		if (num12 >= 1000)
		{
			num12 = 0;
		}
		if (num14 >= 1000)
		{
			num14 = 0;
		}
		m_TotalDeckCardCount = num;
		m_DeckCardCountText.text = num + "/" + GameInstance.GetMaxDeckCardCount() + " " + LocalizationManager.GetTranslation("Cards");
		m_BasicCardCountText.text = num2 + " " + LocalizationManager.GetTranslation("Basic");
		m_EvoCardCountText.text = num3 + " " + LocalizationManager.GetTranslation("Evolution");
		m_CardFireCountText.text = num4.ToString();
		m_CardEarthCountText.text = num5.ToString();
		m_CardWaterCountText.text = num6.ToString();
		m_CardWindCountText.text = num7.ToString();
		m_FireAtkRangeText.text = num8 + "-" + num9;
		m_EarthAtkRangeText.text = num10 + "-" + num11;
		m_WaterAtkRangeText.text = num12 + "-" + num13;
		m_WindAtkRangeText.text = num14 + "-" + num15;
		EvaluateDeckNamePlayMatDeckboxUI();
	}

	private void EvaluateDeckNamePlayMatDeckboxUI()
	{
		m_DeckNameText.text = CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].deckName;
		if (CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].deckBoxIndex > 0)
		{
			m_DeckBoxImage.sprite = InventoryBase.GetItemData((EItemType)CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].deckBoxIndex).icon;
		}
		else
		{
			m_DeckBoxImage.sprite = m_DeckListScreen.m_EmptySpriteDeckbox;
		}
		if (CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].playmatIndex > 0)
		{
			m_PlaymatImage.sprite = InventoryBase.GetItemData((EItemType)CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].playmatIndex).icon;
		}
		else
		{
			m_PlaymatImage.sprite = m_DeckListScreen.m_EmptySpritePlaymat;
		}
	}

	public void SetGameUIVisible(bool isVisible)
	{
		if (isVisible)
		{
			if (m_CanvasGrp.alpha != 1f)
			{
				m_IsShowingCanvasGrpAlpha = true;
				m_IsHidingCanvasGrpAlpha = false;
				m_CanvasGrp.interactable = true;
				m_CanvasGrp.blocksRaycasts = true;
			}
		}
		else if (m_CanvasGrp.alpha != 0f)
		{
			m_IsShowingCanvasGrpAlpha = false;
			m_IsHidingCanvasGrpAlpha = true;
			m_CanvasGrp.interactable = false;
			m_CanvasGrp.blocksRaycasts = false;
		}
	}

	public void OnHoverEnter(CardData cardData)
	{
		m_InfoCardUI.SetCardUI(cardData);
		m_InfoCardUI.gameObject.SetActive(value: true);
		m_InfoCardAnim.Rewind();
		m_InfoCardAnim.Play();
	}

	public void OnHoverExit()
	{
	}

	public void OnCloseDeckCardPlusMinusScreen(int deckCardCount)
	{
		if (deckCardCount == 0)
		{
			m_InfoCardUI.gameObject.SetActive(value: false);
		}
		EvaluateCardPanelUI();
		StartCoroutine(EvaluateActiveRestockUIScroller());
	}

	public void OnCloseDeckboxPlaymatNameEditScreen()
	{
		EvaluateDeckNamePlayMatDeckboxUI();
	}

	private void EvaluateScreenRatioScaleCheck()
	{
		m_InfoGrpScale = 1f;
		m_InfoCardGrp.transform.localScale = Vector3.one * m_InfoGrpScale;
		m_DeckInfoGrp.transform.localScale = Vector3.one * m_InfoGrpScale;
		m_InfoCardGrp.gameObject.SetActive(value: true);
		m_DeckInfoGrp.gameObject.SetActive(value: true);
		for (int i = 0; i < 50; i++)
		{
			float num = m_ScreenRatioScaleCheckEnd.position.x - m_ScreenRatioScaleCheckStart.position.x;
			if (num > 5f)
			{
				m_InfoGrpScale += 0.02f;
				m_InfoCardGrp.transform.localScale = Vector3.one * m_InfoGrpScale;
				m_DeckInfoGrp.transform.localScale = Vector3.one * m_InfoGrpScale;
				if (m_InfoGrpScale > 1.3f)
				{
					m_InfoGrpScale = 1.3f;
					break;
				}
			}
			else
			{
				if (!(num < -5f))
				{
					break;
				}
				m_InfoGrpScale -= 0.02f;
				m_InfoCardGrp.transform.localScale = Vector3.one * m_InfoGrpScale;
				m_DeckInfoGrp.transform.localScale = Vector3.one * m_InfoGrpScale;
			}
		}
		if (m_InfoGrpScale < 0.5f)
		{
			m_InfoCardGrp.gameObject.SetActive(value: false);
			m_DeckInfoGrp.gameObject.SetActive(value: false);
		}
		if (m_InfoGrpScale < 0.6f)
		{
			m_InfoGrpScale = 0.6f;
		}
		m_InfoCardGrp.transform.localScale = Vector3.one * m_InfoGrpScale;
		m_DeckInfoGrp.transform.localScale = Vector3.one * m_InfoGrpScale;
	}
}
