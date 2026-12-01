using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

public class DeckListScreen : GenericSliderScreen
{
	public DeckEditScreen m_DeckEditScreen;

	public List<DeckListPanelUI> m_DeckListPanelUIList;

	public GameObject m_ScrollEndParent;

	public Transform m_CardScrollOffsetPosStart;

	public Transform m_CardScrollOffsetPosEnd;

	public Sprite m_EmptySpriteDeckbox;

	public Sprite m_EmptySpritePlaymat;

	private bool m_IsGamepadDeckListPanelUIActive;

	private bool m_IsAddOrRemoveDeck;

	protected override void Awake()
	{
		base.Awake();
		for (int i = 0; i < m_DeckListPanelUIList.Count; i++)
		{
			m_DeckListPanelUIList[i].Init(this, i);
			m_DeckListPanelUIList[i].SetActive(isActive: false);
		}
	}

	protected override void Init()
	{
		base.Init();
	}

	protected override void OnOpenScreen()
	{
		EvaluateDeckListPanelUI();
		m_PosX = 0f;
		m_LerpPosX = 0f;
		base.OnOpenScreen();
		SoundManager.GenericMenuOpen();
	}

	protected override void OnCloseScreen()
	{
		base.OnCloseScreen();
		PlayCardGameManager.OnCloseDeckListScreen();
		SoundManager.GenericMenuClose();
	}

	public void DeleteDeck(int deckIndex)
	{
		if (CPlayerData.m_CurrentSelectedDeckIndex == deckIndex && CPlayerData.m_TournamentData.m_IsTournamentDay && !CPlayerData.m_TournamentData.m_IsTournamentDayOver && CPlayerData.m_PlayerTournamentData.m_IsTournamentCustomer && (CPlayerData.m_TournamentData.m_TournamentCurrentRound > 0 || CPlayerData.m_PlayerTournamentData.m_HasRegisteredTournamentResult))
		{
			SoundManager.GenericMenuClose();
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.CannotModifyDeckDuringTournament);
			return;
		}
		m_IsAddOrRemoveDeck = true;
		CompactCardDataAmount compactCardDataAmount = null;
		for (int i = 0; i < CPlayerData.m_DeckCompactCardDataList[deckIndex].compactCardDataAmountList.Count; i++)
		{
			compactCardDataAmount = CPlayerData.m_DeckCompactCardDataList[deckIndex].compactCardDataAmountList[i];
			CPlayerData.AddCard(CPlayerData.GetCardData(compactCardDataAmount.cardSaveIndex, compactCardDataAmount.expansionType, compactCardDataAmount.isDestiny), compactCardDataAmount.amount);
		}
		CPlayerData.m_DeckCompactCardDataList.RemoveAt(deckIndex);
		if (CPlayerData.m_CurrentSelectedDeckIndex > deckIndex)
		{
			CPlayerData.m_CurrentSelectedDeckIndex--;
		}
		else if (CPlayerData.m_CurrentSelectedDeckIndex == deckIndex)
		{
			CPlayerData.m_CurrentSelectedDeckIndex = 0;
		}
		for (int j = 0; j < m_DeckListPanelUIList.Count; j++)
		{
			m_DeckListPanelUIList[j].SetAsSelected(isActiveDeck: false);
		}
		m_DeckListPanelUIList[CPlayerData.m_CurrentSelectedDeckIndex].SetAsSelected(isActiveDeck: true);
	}

	public void OnPressEmptySlot(int index)
	{
		m_IsAddOrRemoveDeck = true;
		DeckCompactCardDataList deckCompactCardDataList = new DeckCompactCardDataList();
		deckCompactCardDataList.compactCardDataAmountList = new List<CompactCardDataAmount>();
		deckCompactCardDataList.deckName = LocalizationManager.GetTranslation("Deck") + " " + (index + 1);
		CPlayerData.m_DeckCompactCardDataList.Add(deckCompactCardDataList);
		m_DeckEditScreen.OpenDeckEditScreen(index);
		EvaluateDeckListPanelUI();
	}

	public void OnPressDeckSelect(int index)
	{
		m_IsGamepadDeckListPanelUIActive = !m_IsGamepadDeckListPanelUIActive;
	}

	public bool IsGamepadDeckListPanelUIActive()
	{
		return m_IsGamepadDeckListPanelUIActive;
	}

	public void OnPressDeckEdit(int index)
	{
		if (CPlayerData.m_CurrentSelectedDeckIndex == index && CPlayerData.m_TournamentData.m_IsTournamentDay && !CPlayerData.m_TournamentData.m_IsTournamentDayOver && CPlayerData.m_PlayerTournamentData.m_IsTournamentCustomer && (CPlayerData.m_TournamentData.m_TournamentCurrentRound > 0 || CPlayerData.m_PlayerTournamentData.m_HasRegisteredTournamentResult))
		{
			SoundManager.GenericMenuClose();
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.CannotModifyDeckDuringTournament);
		}
		else
		{
			m_DeckEditScreen.OpenDeckEditScreen(index);
			SoundManager.GenericConfirm();
		}
	}

	public void OnPressDeckSetActive(int index)
	{
		if (CPlayerData.m_CurrentSelectedDeckIndex != index && CPlayerData.m_TournamentData.m_IsTournamentDay && !CPlayerData.m_TournamentData.m_IsTournamentDayOver && CPlayerData.m_PlayerTournamentData.m_IsTournamentCustomer && (CPlayerData.m_TournamentData.m_TournamentCurrentRound > 0 || CPlayerData.m_PlayerTournamentData.m_HasRegisteredTournamentResult))
		{
			SoundManager.GenericMenuClose();
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.CannotModifyDeckDuringTournament);
			return;
		}
		if (CPlayerData.m_DeckCompactCardDataList[index].GetTotalCardCount() < GameInstance.GetMaxDeckCardCount())
		{
			SoundManager.GenericMenuClose();
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.DeckIncomplete);
			return;
		}
		CPlayerData.m_CurrentSelectedDeckIndex = index;
		for (int i = 0; i < m_DeckListPanelUIList.Count; i++)
		{
			m_DeckListPanelUIList[i].SetAsSelected(isActiveDeck: false);
		}
		m_DeckListPanelUIList[CPlayerData.m_CurrentSelectedDeckIndex].SetAsSelected(isActiveDeck: true);
		SoundManager.GenericConfirm();
	}

	public void OnCloseDeckEditScreen()
	{
		EvaluateDeckListPanelUI();
		StartCoroutine(EvaluateActiveRestockUIScroller());
		SoundManager.GenericMenuClose();
	}

	private void EvaluateDeckListPanelUI()
	{
		for (int i = 0; i < m_DeckListPanelUIList.Count; i++)
		{
			m_DeckListPanelUIList[i].SetActive(isActive: false);
		}
		for (int j = 0; j < CPlayerData.m_DeckCompactCardDataList.Count + 1 && j < 30 && j <= m_DeckListPanelUIList.Count; j++)
		{
			if (j == CPlayerData.m_DeckCompactCardDataList.Count)
			{
				m_DeckListPanelUIList[j].SetEmptyCardSlot();
				if (m_IsAddOrRemoveDeck)
				{
					m_IsAddOrRemoveDeck = false;
					ScrollToUI(m_DeckListPanelUIList[j].gameObject, instantSnapToPos: false, 100f);
				}
			}
			else
			{
				int totalCardCount = CPlayerData.m_DeckCompactCardDataList[j].GetTotalCardCount();
				m_DeckListPanelUIList[j].SetDeckUI(CPlayerData.m_DeckCompactCardDataList[j].deckName, CPlayerData.m_DeckCompactCardDataList[j].deckBoxIndex, CPlayerData.m_DeckCompactCardDataList[j].playmatIndex, totalCardCount);
			}
			m_DeckListPanelUIList[j].SetAsSelected(isActiveDeck: false);
			m_DeckListPanelUIList[j].SetActive(isActive: true);
			m_ScrollEndParent.transform.SetParent(m_DeckListPanelUIList[j].transform, true);
			m_ScrollEndParent.transform.position = m_DeckListPanelUIList[j].transform.position;
			Vector3 position = m_ScrollEndParent.transform.position;
			position.y += m_CardScrollOffsetPosEnd.position.y - m_CardScrollOffsetPosStart.position.y;
			m_ScrollEndParent.transform.position = position;
			m_ScrollEndPosParent = m_ScrollEndParent;
		}
		if (CPlayerData.m_CurrentSelectedDeckIndex >= 0)
		{
			m_DeckListPanelUIList[CPlayerData.m_CurrentSelectedDeckIndex].SetAsSelected(isActiveDeck: true);
		}
	}
}
