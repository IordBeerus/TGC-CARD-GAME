using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BulkDonationBoxUIScreen : UIScreenBase
{
	public CanvasGroup m_CanvasGrp;

	public BulkDonationBoxPlusMinusScreen m_CardPlusMinusScreen;

	public BulkDonationBoxQuickFillScreen m_QuickFillScreen;

	public List<BulkDonationBoxCardPanelUI> m_BulkDonationBoxCardPanelUIList;

	public Transform m_CardScrollOffsetPosStart;

	public Transform m_CardScrollOffsetPosEnd;

	public Image m_BoxCapacityBarImage;

	public TextMeshProUGUI m_BoxCapacityText;

	public TextMeshProUGUI m_TitleText;

	public TextMeshProUGUI m_PageText;

	private bool m_IsShowingCanvasGrpAlpha;

	private bool m_IsHidingCanvasGrpAlpha;

	private int m_CurrentSelectedSlotIndex;

	private int m_TotalCardCount;

	private int m_PageIndex;

	private int m_PageMaxIndex;

	private int m_PageLimitIndex = 12;

	private float m_CanvasGrpAlphaLerpTimer;

	private InteractableBulkDonationBox m_InteractableBulkDonationBox;

	private InteractableCardStorageShelf m_InteractableCardStorageShelf;

	private List<CompactCardDataAmount> m_CompactCardDataList = new List<CompactCardDataAmount>();

	public void OnPressNextPage()
	{
		if (m_PageIndex < m_PageMaxIndex)
		{
			m_PageIndex++;
			EvaluateCardPanelUI(m_PageIndex);
		}
	}

	public void OnPressPreviousPage()
	{
		if (m_PageIndex > 0)
		{
			m_PageIndex--;
			EvaluateCardPanelUI(m_PageIndex);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		UILayer.Apply(this, 150);
		for (int i = 0; i < m_BulkDonationBoxCardPanelUIList.Count; i++)
		{
			m_BulkDonationBoxCardPanelUIList[i].Init(this, i);
			m_BulkDonationBoxCardPanelUIList[i].SetActive(isActive: false);
		}
	}

	protected override void Init()
	{
		base.Init();
	}

	public void OpenBulkDonationBoxScreen(InteractableBulkDonationBox bulkDonationBox)
	{
		m_TitleText.text = LocalizationManager.GetTranslation("Bulk Donation Box");
		m_InteractableBulkDonationBox = bulkDonationBox;
		m_InteractableCardStorageShelf = null;
		m_CompactCardDataList = bulkDonationBox.GetCompactCardDataAmountList();
		OpenScreen();
	}

	public void OpenCardStorageShelfScreen(InteractableCardStorageShelf cardStorageShelf)
	{
		m_TitleText.text = LocalizationManager.GetTranslation("Card Storage Shelf");
		m_InteractableBulkDonationBox = null;
		m_InteractableCardStorageShelf = cardStorageShelf;
		m_CompactCardDataList = cardStorageShelf.GetCompactCardDataAmountList();
		OpenScreen();
	}

	protected override void OnOpenScreen()
	{
		m_PageIndex = 0;
		EvaluateCardPanelUI(m_PageIndex);
		base.OnOpenScreen();
		SoundManager.GenericMenuOpen();
	}

	protected override void OnCloseScreen()
	{
		base.OnCloseScreen();
		SoundManager.GenericMenuClose();
		CSingleton<InteractionPlayerController>.Instance.m_WalkerCtrl.SetStopMovement(isStop: false);
		CSingleton<InteractionPlayerController>.Instance.ExitUIMode();
		GameUIScreen.SetGameUIVisible(isVisible: true);
		TutorialManager.SetGameUIVisible(isVisible: true);
		if ((bool)m_InteractableBulkDonationBox)
		{
			m_InteractableBulkDonationBox.OnCloseBulkDonationBoxUIScreen();
		}
		else if ((bool)m_InteractableCardStorageShelf)
		{
			m_InteractableCardStorageShelf.OnCloseBulkDonationBoxUIScreen();
		}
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

	public void OnPressEmptySlot(int index)
	{
		m_CurrentSelectedSlotIndex = index;
		bool canSelectGradedCard = false;
		if ((bool)m_InteractableCardStorageShelf)
		{
			canSelectGradedCard = true;
		}
		CSingleton<InteractionPlayerController>.Instance.StartSelectingCardFromDeckBulkDonationBoxUIScreen(canSelectGradedCard);
		m_ControllerScreenUIExtension.SetControllerUIActive(isActive: false);
		SoundManager.GenericConfirm();
	}

	public void OnPressQuickFillButtton()
	{
		bool isDonationQuickFill = false;
		if ((bool)m_InteractableBulkDonationBox)
		{
			isDonationQuickFill = true;
		}
		m_QuickFillScreen.OpenScreen(this, GetBoxTotalCardCountMax() - m_TotalCardCount, m_BulkDonationBoxCardPanelUIList.Count * m_PageLimitIndex, isDonationQuickFill);
	}

	public void RemoveAllCard()
	{
		for (int num = m_CompactCardDataList.Count - 1; num >= 0; num--)
		{
			CardData cardData = null;
			int addAmount = m_CompactCardDataList[num].amount;
			if (m_CompactCardDataList[num].gradedCardIndex > 0)
			{
				cardData = CPlayerData.GetGradedCardData(m_CompactCardDataList[num]);
				addAmount = 1;
			}
			else
			{
				cardData = CPlayerData.GetCardData(m_CompactCardDataList[num].cardSaveIndex, m_CompactCardDataList[num].expansionType, m_CompactCardDataList[num].isDestiny);
			}
			CPlayerData.AddCard(cardData, addAmount);
			m_CompactCardDataList.RemoveAt(num);
		}
		m_PageIndex = 0;
		EvaluateCardPanelUI(m_PageIndex);
		if ((bool)m_InteractableBulkDonationBox)
		{
			m_InteractableBulkDonationBox.SetCompactCardDataAmountList(m_CompactCardDataList);
		}
		else if ((bool)m_InteractableCardStorageShelf)
		{
			m_InteractableCardStorageShelf.SetCompactCardDataAmountList(m_CompactCardDataList);
		}
	}

	public void QuickFillOutputCompactCardData(List<CompactCardDataAmount> compactCardDataList)
	{
		for (int i = 0; i < compactCardDataList.Count; i++)
		{
			if (m_CompactCardDataList.Count >= m_BulkDonationBoxCardPanelUIList.Count * m_PageLimitIndex)
			{
				break;
			}
			CardData cardData = new CardData();
			cardData = CPlayerData.GetCardData(compactCardDataList[i].cardSaveIndex, compactCardDataList[i].expansionType, compactCardDataList[i].isDestiny);
			CPlayerData.ReduceCardUsingIndex(compactCardDataList[i].cardSaveIndex, compactCardDataList[i].expansionType, compactCardDataList[i].isDestiny, compactCardDataList[i].amount);
			AddCardDataToCompactCardData(ref m_CompactCardDataList, cardData, compactCardDataList[i].amount);
		}
		EvaluateCardPanelUI(m_PageIndex);
		if ((bool)m_InteractableBulkDonationBox)
		{
			m_InteractableBulkDonationBox.SetCompactCardDataAmountList(m_CompactCardDataList);
		}
		else if ((bool)m_InteractableCardStorageShelf)
		{
			m_InteractableCardStorageShelf.SetCompactCardDataAmountList(m_CompactCardDataList);
		}
	}

	public void OnPressOpenEditCard(CardData cardData, int index)
	{
		m_CurrentSelectedSlotIndex = index + m_PageIndex * m_BulkDonationBoxCardPanelUIList.Count;
		int amount = m_CompactCardDataList[m_CurrentSelectedSlotIndex].amount;
		if (cardData.cardGrade > 0)
		{
			cardData.cardGrade = amount;
			m_CardPlusMinusScreen.OpenPlusMinusScreen(cardData, 1, m_TotalCardCount);
		}
		else
		{
			m_CardPlusMinusScreen.OpenPlusMinusScreen(cardData, amount, m_TotalCardCount);
		}
		SoundManager.GenericConfirm();
	}

	public void UpdateSelectedCardData(CardData cardData)
	{
		if (cardData != null)
		{
			int num = 1;
			if (cardData.cardGrade > 0)
			{
				num = 100;
			}
			if (m_TotalCardCount + num > GetBoxTotalCardCountMax())
			{
				CSingleton<InteractionPlayerController>.Instance.m_CollectionBinderFlipAnimCtrl.SetCanUpdateSort(canSort: true);
				CPlayerData.AddCard(cardData, 1);
				NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.MaxDeckCardLimitReached);
			}
			else
			{
				m_CurrentSelectedSlotIndex = AddCardDataToCompactCardData(ref m_CompactCardDataList, cardData, num);
				EvaluateCardPanelUI(m_PageIndex);
				if (CPlayerData.GetCardAmount(cardData) > 0 && cardData.cardGrade <= 0)
				{
					m_CardPlusMinusScreen.OpenPlusMinusScreen(cardData, m_CompactCardDataList[m_CurrentSelectedSlotIndex].amount, m_TotalCardCount);
				}
				if ((bool)m_InteractableBulkDonationBox)
				{
					m_InteractableBulkDonationBox.SetCompactCardDataAmountList(m_CompactCardDataList);
				}
				else if ((bool)m_InteractableCardStorageShelf)
				{
					m_InteractableCardStorageShelf.SetCompactCardDataAmountList(m_CompactCardDataList);
				}
			}
		}
		m_ControllerScreenUIExtension.SetControllerUIActive(isActive: true);
	}

	public void UpdateCompactData(int addCount)
	{
		m_CompactCardDataList[m_CurrentSelectedSlotIndex].amount += addCount;
		if (m_CompactCardDataList[m_CurrentSelectedSlotIndex].amount <= 0)
		{
			m_CompactCardDataList.RemoveAt(m_CurrentSelectedSlotIndex);
		}
		if ((bool)m_InteractableBulkDonationBox)
		{
			m_InteractableBulkDonationBox.SetCompactCardDataAmountList(m_CompactCardDataList);
		}
		else if ((bool)m_InteractableCardStorageShelf)
		{
			m_InteractableCardStorageShelf.SetCompactCardDataAmountList(m_CompactCardDataList);
		}
	}

	public void RemoveCompactData()
	{
		m_CompactCardDataList[m_CurrentSelectedSlotIndex].amount = 0;
		m_CompactCardDataList.RemoveAt(m_CurrentSelectedSlotIndex);
		if ((bool)m_InteractableBulkDonationBox)
		{
			m_InteractableBulkDonationBox.SetCompactCardDataAmountList(m_CompactCardDataList);
		}
		else if ((bool)m_InteractableCardStorageShelf)
		{
			m_InteractableCardStorageShelf.SetCompactCardDataAmountList(m_CompactCardDataList);
		}
	}

	private void EvaluateCardPanelUI(int pageIndex)
	{
		for (int i = 0; i < m_BulkDonationBoxCardPanelUIList.Count; i++)
		{
			m_BulkDonationBoxCardPanelUIList[i].SetActive(isActive: false);
		}
		CardData cardData = null;
		List<CompactCardDataAmount> compactCardDataList = m_CompactCardDataList;
		int num = 0;
		for (int j = 0; j < compactCardDataList.Count + 1; j++)
		{
			num = j;
			if (j >= m_BulkDonationBoxCardPanelUIList.Count)
			{
				break;
			}
			int num2 = j + m_PageIndex * m_BulkDonationBoxCardPanelUIList.Count;
			if (num2 >= compactCardDataList.Count || num2 % m_BulkDonationBoxCardPanelUIList.Count >= m_BulkDonationBoxCardPanelUIList.Count)
			{
				break;
			}
			int amount = compactCardDataList[num2].amount;
			if (compactCardDataList[num2].gradedCardIndex > 0)
			{
				cardData = CPlayerData.GetGradedCardData(compactCardDataList[num2]);
				amount = 1;
			}
			else
			{
				cardData = CPlayerData.GetCardData(compactCardDataList[num2].cardSaveIndex, compactCardDataList[num2].expansionType, compactCardDataList[num2].isDestiny);
			}
			m_BulkDonationBoxCardPanelUIList[j].SetCardUI(cardData, amount);
			m_BulkDonationBoxCardPanelUIList[j].SetActive(isActive: true);
		}
		int num3 = 0;
		for (int k = 0; k < compactCardDataList.Count; k++)
		{
			num3 = ((compactCardDataList[k].gradedCardIndex <= 0) ? (num3 + compactCardDataList[k].amount) : (num3 + 100));
		}
		if (num < m_BulkDonationBoxCardPanelUIList.Count && num3 < GetBoxTotalCardCountMax())
		{
			m_BulkDonationBoxCardPanelUIList[num].SetEmptyCardSlot();
			m_BulkDonationBoxCardPanelUIList[num].SetActive(isActive: true);
		}
		m_PageMaxIndex = compactCardDataList.Count / m_BulkDonationBoxCardPanelUIList.Count;
		if (m_PageMaxIndex > m_PageLimitIndex - 1)
		{
			m_PageMaxIndex = m_PageLimitIndex - 1;
		}
		m_PageText.text = m_PageIndex + 1 + "/" + (m_PageMaxIndex + 1);
		m_TotalCardCount = num3;
		m_BoxCapacityText.text = m_TotalCardCount + " / " + GetBoxTotalCardCountMax();
		m_BoxCapacityBarImage.fillAmount = (float)m_TotalCardCount / (float)GetBoxTotalCardCountMax();
		if ((bool)m_InteractableBulkDonationBox)
		{
			m_InteractableBulkDonationBox.UpdateFillPercent(m_BoxCapacityBarImage.fillAmount);
		}
		else
		{
			_ = (bool)m_InteractableCardStorageShelf;
		}
	}

	public void OnCloseCardPlusMinusScreen()
	{
		EvaluateCardPanelUI(m_PageIndex);
	}

	private int AddCardDataToCompactCardData(ref List<CompactCardDataAmount> compactCardDataAmountList, CardData cardData, int addAmount)
	{
		int result = 0;
		bool flag = false;
		int cardSaveIndex = CPlayerData.GetCardSaveIndex(cardData);
		int cardGrade = cardData.cardGrade;
		if (cardGrade <= 0)
		{
			for (int i = 0; i < compactCardDataAmountList.Count; i++)
			{
				if (compactCardDataAmountList[i].cardSaveIndex == cardSaveIndex && compactCardDataAmountList[i].expansionType == cardData.expansionType && compactCardDataAmountList[i].isDestiny == cardData.isDestiny)
				{
					flag = true;
					compactCardDataAmountList[i].amount += addAmount;
					result = i;
					break;
				}
			}
		}
		if (!flag)
		{
			CompactCardDataAmount compactCardDataAmount = new CompactCardDataAmount();
			compactCardDataAmount.expansionType = cardData.expansionType;
			compactCardDataAmount.isDestiny = cardData.isDestiny;
			compactCardDataAmount.cardSaveIndex = cardSaveIndex;
			compactCardDataAmount.gradedCardIndex = cardData.gradedCardIndex;
			compactCardDataAmount.amount = addAmount;
			if (cardGrade > 0)
			{
				compactCardDataAmount.amount = cardGrade;
			}
			result = compactCardDataAmountList.Count;
			compactCardDataAmountList.Add(compactCardDataAmount);
		}
		return result;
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

	public int GetBoxTotalCardCountMax()
	{
		if ((bool)m_InteractableBulkDonationBox)
		{
			return m_InteractableBulkDonationBox.GetBoxTotalCardCountMax();
		}
		if ((bool)m_InteractableCardStorageShelf)
		{
			return m_InteractableCardStorageShelf.GetBoxTotalCardCountMax();
		}
		return 10000;
	}
}
