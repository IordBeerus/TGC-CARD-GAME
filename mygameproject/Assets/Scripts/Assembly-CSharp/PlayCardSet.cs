using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayCardSet : MonoBehaviour
{
	public int m_DeckIndex;

	public bool m_IsPlayer = true;

	public PlayTableGame m_PlayTableGame;

	public PlayCardSetUI m_PlayCardSetUI;

	public Animation m_PlayCardSetAnim;

	public Transform m_SpawnCardPos;

	public Transform m_DeckFakeVisual;

	public Transform m_DeckStartPos;

	public Transform m_DeckEndPos;

	public Transform m_SearchCardStartPos;

	public Transform m_SearchDiscardPileCardStartPos;

	public Transform m_DiscardFakeVisual;

	public Transform m_DiscardStartPos;

	public Transform m_DiscardEndPos;

	public Transform m_HoldCardPosParent;

	public Transform m_GuardCardPosListGrp;

	public Transform m_CenterAreaShowPos;

	public Transform m_ShowBeforeGoDeckBottomPos;

	public Transform m_LeftRightCardCheckerA;

	public Transform m_LeftRightCardCheckerB;

	public Transform m_MeshParentGrp_Playmat;

	public Transform m_MeshParentGrp_Deckbox;

	public Transform m_ItemSpawnPos;

	public MeshRenderer m_Mesh_Playmat;

	public MeshFilter m_MeshFilter_Deckbox;

	public MeshRenderer m_Mesh_Deckbox;

	public List<TransformList> m_ElementAreaPosList;

	public List<Transform> m_DeckPosList;

	public List<Transform> m_DiscardPosList;

	public List<Transform> m_GuardianCardPosList;

	public List<Transform> m_HoldCardPosList;

	public List<Animation> m_PlayCardElemAtkAnimList;

	public GameObject m_DamagedVFX;

	public List<GameObject> m_EvoVFXList;

	public GameObject m_FreezeCounterExplodeVFX;

	public GameObject m_FreezeElementAreaExplodeVFX;

	public GameObject m_ShuffleVFX;

	public int m_CurrentHoverElementAreaIndex = -1;

	public InteractableCard3d m_CurrentSelectedCard = null;

	public InteractableCard3d m_CurrentDraggingCard = null;

	public InteractableCard3d m_CurrentHoverOverCard = null;

	public PlayCardSearchSelectionCardUI m_CurrentHoverOverSearchCardUI = null;

	public List<InteractableCard3d> m_AllCard3dList = new List<InteractableCard3d>();

	public List<InteractableCard3d> m_DeckCard3dList = new List<InteractableCard3d>();

	public List<InteractableCard3d> m_CenterShowCardList = new List<InteractableCard3d>();

	public List<InteractableCard3d> m_DiscardCard3dList = new List<InteractableCard3d>();

	public List<InteractableCard3d> m_GuardianCard3dList = new List<InteractableCard3d>();

	public List<InteractableCard3d> m_HoldCard3dList = new List<InteractableCard3d>();

	public List<Card3dList> m_ElementAreaCardList = new List<Card3dList>();

	public List<MonsterData> m_ElementAreaMonsterDataList = new List<MonsterData>();

	public List<InteractableCard3d> m_TopDeckCard3dList = new List<InteractableCard3d>();

	public List<InteractableCard3d> m_BottomDeckCard3dList = new List<InteractableCard3d>();

	public List<InteractableCard3d> m_ResolveActionSelectedCardList = new List<InteractableCard3d>();

	public List<InteractableCard3d> m_ResolveActionValidCardList = new List<InteractableCard3d>();

	public List<InteractableCard3d> m_LastTriggerDiscardedCard3dList = new List<InteractableCard3d>();

	private List<InteractableCard3d> m_LastTriggerSearchedCard3dList = new List<InteractableCard3d>();

	private bool m_IsTurnActive;

	private bool m_IsStoppingAction;

	private bool m_IsSideA;

	private bool m_IsUpdateHoverDiscardArea;

	private bool m_IsUpdateHoverElementArea;

	public bool m_IsWaitingActionResolve;

	private bool m_PreviousWaitingActionResolve;

	private bool m_IsConfirmedActionResolve;

	private bool m_IsLastActionResolveSuccess;

	private bool m_SearchedLastTurn;

	private int m_ResolveActionSelectCardAmountTarget;

	private int m_UpdateHoverElementAreaIndex;

	private int m_DeckMaxCard = 50;

	private int m_DeckShowCardTopDisplayLimit = 13;

	private int m_DeckShowCardBtmDisplayLimit = 2;

	private int m_DiscardShowCardTopDisplayLimit = 5;

	private int m_CardDiscardedAmountThisTurn;

	private int m_CardDiscardedAmountCurrentTrigger;

	private int m_MaxGuardianCardCount = 4;

	private int m_LastAddedElementAreaIndex;

	private float m_CardDrawQueueTimer;

	private MonsterData m_CurrentDragCardMonsterData = new MonsterData();

	private List<CardDrawQueueData> m_CardDrawQueueData = new List<CardDrawQueueData>();

	public List<EMonsterType> m_ActionResolveMonsterTypeNoRepeatCheckList = new List<EMonsterType>();

	public List<EMonsterType> m_ActionResolveMonsterTypeSelectedList = new List<EMonsterType>();

	private ECardDrawQueueType m_SearchCardAttrSelectedCard = ECardDrawQueueType.None;

	private ECardDrawQueueType m_SearchCardAttrRemainingCard = ECardDrawQueueType.None;

	private bool m_SearchCardRevealCard;

	private bool m_SearchCardShuffleDeckFirst;

	private bool m_SearchCardShuffleDeckAfterRemaining;

	private bool m_SearchCardShuffleDeckEnd;

	private bool m_IsSearchingDiscardPile;

	private bool m_ResolveActionMustFufillCount;

	private bool m_IsFrozen;

	private bool m_IsUnableToEvolve;

	private bool m_IsNoPlayEffect;

	private bool m_IsPressingEndTurnBtn;

	private int m_CurrentHP = 500;

	private int m_CurrentHPLerp = 500;

	private int m_CurrentHPLerpIncrementAmount;

	private int m_CurrentTamerShieldHP;

	private int m_CurrentTamerShieldHPLerp;

	private int m_CurrentTamerShieldHPLerpIncrementAmount;

	private int m_FreezeCounterAmount;

	private int m_FrozenTurnCount;

	private int m_CannotEvolveTurnCount;

	private int m_DamageTaken;

	public List<int> m_AtkPowerList = new List<int>();

	public List<int> m_BoostElementAtkPowerList = new List<int>();

	public List<int> m_BoostCardAtkPowerList = new List<int>();

	private List<bool> m_IsNewSummonList = new List<bool>();

	private List<bool> m_CanQuickEvolveList = new List<bool>();

	public List<CardData> m_SetupCardDataList = new List<CardData>();

	public List<CardData> m_DeckCardDataList = new List<CardData>();

	public bool m_IsAIControlled;

	private bool m_IsAIEvoCheckFirst = true;

	private bool m_IsAILastPlayCheck;

	private float m_AITimer;

	private float m_AIWaitTime = 0.5f;

	private int m_AIUnablePlaceCardCount;

	public List<EMonsterType> m_AIHandMonsterTypeList = new List<EMonsterType>();

	public List<EMonsterType> m_AIPrioritizeGetMonsterTypeList = new List<EMonsterType>();

	public List<EMonsterType> m_AIPrioritizeHoldMonsterTypeList = new List<EMonsterType>();

	private bool m_AIHoldDeckNoChange;

	private PlayCardDeckData m_PlayCardDeckData;

	private void Awake()
	{
		if (!m_IsPlayer)
		{
			Quaternion identity = Quaternion.identity;
			identity.eulerAngles = new Vector3(180f, 0f, -0.01f);
			for (int i = 0; i < m_PlayCardSetUI.m_PlayCardBtnGrpList.Count; i++)
			{
				m_PlayCardSetUI.m_PlayCardBtnGrpList[i].m_CardParentGrp.transform.localRotation = identity;
			}
		}
		m_ElementAreaCardList.Clear();
		for (int j = 0; j < 4; j++)
		{
			Card3dList item = new Card3dList();
			m_ElementAreaCardList.Add(item);
		}
		EvaluateHoldCardPos();
		float num = (m_DeckEndPos.position.y - m_DeckStartPos.position.y) / (float)m_DeckMaxCard;
		Vector3 vector = default;
		for (int num2 = m_DeckPosList.Count - 1; num2 >= 0; num2--)
		{
			vector = m_DeckStartPos.position;
			vector.y += num * (float)num2;
			m_DeckPosList[num2].position = vector;
			vector = m_DiscardStartPos.position;
			vector.y += num * (float)num2;
			m_DiscardPosList[num2].position = vector;
		}
		if (m_MaxGuardianCardCount == 6)
		{
			Vector3 zero = Vector3.zero;
			zero.z = -0.036f;
			m_GuardCardPosListGrp.transform.localPosition = zero;
		}
		else if (m_MaxGuardianCardCount == 5)
		{
			Vector3 zero2 = Vector3.zero;
			zero2.z = -0.018f;
			m_GuardCardPosListGrp.transform.localPosition = zero2;
		}
		else
		{
			m_GuardCardPosListGrp.transform.localPosition = Vector3.zero;
		}
		m_DeckFakeVisual.gameObject.SetActive(value: false);
		m_DiscardFakeVisual.gameObject.SetActive(value: false);
	}

	public void EvaluatePlaymatDeckboxMesh()
	{
		EItemType eItemType = EItemType.None;
		EItemType eItemType2 = EItemType.None;
		if (m_IsPlayer)
		{
			int playmatIndex = CPlayerData.m_DeckCompactCardDataList[CPlayerData.m_CurrentSelectedDeckIndex].playmatIndex;
			int deckBoxIndex = CPlayerData.m_DeckCompactCardDataList[CPlayerData.m_CurrentSelectedDeckIndex].deckBoxIndex;
			if (playmatIndex != 0)
			{
				eItemType = (EItemType)playmatIndex;
			}
			if (deckBoxIndex != 0)
			{
				eItemType2 = (EItemType)deckBoxIndex;
			}
		}
		else
		{
			eItemType = InventoryBase.GetRandomItemTypeFromCategory(EItemCategory.Playmat, unlockedOnly: true);
			eItemType2 = InventoryBase.GetRandomItemTypeFromCategory(EItemCategory.Deckbox, unlockedOnly: true);
		}
		if (eItemType != EItemType.None)
		{
			InventoryBase.GetItemMeshData(eItemType).ApplyToRenderer(m_Mesh_Playmat);
			m_Mesh_Playmat.enabled = true;
			m_PlayCardSetUI.m_DarkenPlaymatBG.SetActive(value: true);
		}
		else
		{
			m_Mesh_Playmat.enabled = false;
			m_PlayCardSetUI.m_DarkenPlaymatBG.SetActive(value: false);
		}
		if (eItemType2 != EItemType.None)
		{
			ItemMeshData itemMeshData = InventoryBase.GetItemMeshData(eItemType2);
			m_MeshFilter_Deckbox.mesh = itemMeshData.mesh;
			itemMeshData.ApplyToRenderer(m_Mesh_Deckbox);
			m_Mesh_Deckbox.enabled = true;
		}
		else
		{
			m_Mesh_Deckbox.enabled = false;
		}
	}

	public void ResetBoard(bool canUpdateDeck)
	{
		m_IsStoppingAction = true;
		for (int num = m_AllCard3dList.Count - 1; num >= 0; num--)
		{
			if ((bool)m_AllCard3dList[num])
			{
				m_AllCard3dList[num].OnDestroyed();
			}
		}
		m_IsWaitingActionResolve = false;
		m_IsConfirmedActionResolve = false;
		m_IsUpdateHoverDiscardArea = false;
		m_IsUpdateHoverElementArea = false;
		m_ResolveActionMustFufillCount = false;
		m_IsLastActionResolveSuccess = false;
		m_AIHoldDeckNoChange = false;
		m_UpdateHoverElementAreaIndex = -1;
		m_LastAddedElementAreaIndex = 0;
		m_CurrentHoverOverCard = null;
		m_CurrentHoverOverSearchCardUI = null;
		m_AllCard3dList.Clear();
		m_DeckCard3dList.Clear();
		m_DiscardCard3dList.Clear();
		m_GuardianCard3dList.Clear();
		m_HoldCard3dList.Clear();
		m_ElementAreaCardList.Clear();
		if (canUpdateDeck)
		{
			m_SetupCardDataList.Clear();
		}
		m_DeckCardDataList.Clear();
		m_TopDeckCard3dList.Clear();
		m_BottomDeckCard3dList.Clear();
		m_CenterShowCardList.Clear();
		m_ElementAreaMonsterDataList.Clear();
		m_CardDrawQueueData.Clear();
		m_AtkPowerList.Clear();
		m_BoostElementAtkPowerList.Clear();
		m_BoostCardAtkPowerList.Clear();
		m_IsNewSummonList.Clear();
		m_CanQuickEvolveList.Clear();
		m_ActionResolveMonsterTypeNoRepeatCheckList.Clear();
		m_ActionResolveMonsterTypeSelectedList.Clear();
		m_LastTriggerDiscardedCard3dList.Clear();
		m_LastTriggerSearchedCard3dList.Clear();
		m_DeckMaxCard = GameInstance.GetMaxDeckCardCount();
		m_CardDrawQueueTimer = 0f;
		m_AITimer = 0f;
		for (int i = 0; i < 4; i++)
		{
			Card3dList item = new Card3dList();
			m_ElementAreaCardList.Add(item);
			m_ElementAreaMonsterDataList.Add(new MonsterData());
			m_AtkPowerList.Add(0);
			m_BoostElementAtkPowerList.Add(0);
			m_BoostCardAtkPowerList.Add(0);
			m_PlayCardSetUI.UpdateElementAttackPower(i, 0);
			m_PlayCardSetUI.UpdateBoostedElementAttackPower(i, 0);
			m_IsNewSummonList.Add(item: false);
			m_CanQuickEvolveList.Add(item: false);
		}
		m_PlayCardSetUI.m_CanSlide = false;
		m_PlayCardSetUI.SetEndTurnBtnVisibility(isPlayerTurn: false);
		m_PlayCardSetUI.HideUIGrp();
		m_PlayCardSetUI.ResetSlider();
		m_PlayCardSetUI.DeactivateAllPlayCardButton();
		EvaluateHoldCardPos();
		HideAllCardGlow();
		if (m_IsPlayer && !m_IsAIControlled)
		{
			CompactCardDataAmount compactCardDataAmount = null;
			CardData cardData = null;
			for (int j = 0; j < CPlayerData.m_DeckCompactCardDataList[CPlayerData.m_CurrentSelectedDeckIndex].compactCardDataAmountList.Count; j++)
			{
				compactCardDataAmount = CPlayerData.m_DeckCompactCardDataList[CPlayerData.m_CurrentSelectedDeckIndex].compactCardDataAmountList[j];
				cardData = CPlayerData.GetCardData(compactCardDataAmount.cardSaveIndex, compactCardDataAmount.expansionType, compactCardDataAmount.isDestiny);
				for (int k = 0; k < compactCardDataAmount.amount; k++)
				{
					m_SetupCardDataList.Add(cardData);
				}
			}
		}
		else if (canUpdateDeck)
		{
			m_PlayCardDeckData = m_PlayTableGame.m_PlayCardEffect_SO.m_PlayCardDeckDataList[m_DeckIndex];
			EMonsterType eMonsterType = EMonsterType.None;
			ECardBorderType borderType = ECardBorderType.Base;
			ECardExpansionType expansionType = ECardExpansionType.Tetramon;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			if (Random.Range(0, 100) < 70)
			{
				flag = true;
			}
			if (Random.Range(0, 100) < 3)
			{
				flag = false;
				flag3 = true;
			}
			if (Random.Range(0, 100) < 5)
			{
				flag2 = true;
			}
			List<ECardBorderType> list = new List<ECardBorderType>();
			for (int l = 0; l < 35; l++)
			{
				list.Add(ECardBorderType.Base);
			}
			for (int m = 0; m < 20; m++)
			{
				list.Add(ECardBorderType.FirstEdition);
			}
			for (int n = 0; n < 20; n++)
			{
				list.Add(ECardBorderType.Silver);
			}
			for (int num2 = 0; num2 < 15; num2++)
			{
				list.Add(ECardBorderType.Gold);
			}
			for (int num3 = 0; num3 < 8; num3++)
			{
				list.Add(ECardBorderType.EX);
			}
			for (int num4 = 0; num4 < 3; num4++)
			{
				list.Add(ECardBorderType.FullArt);
			}
			for (int num5 = m_DeckMaxCard - 1; num5 >= 0; num5--)
			{
				CardData cardData2 = new CardData();
				cardData2.monsterType = m_PlayCardDeckData.monsterTypeList[num5];
				if (flag3 || (!flag && eMonsterType != cardData2.monsterType) || (flag && !flag4))
				{
					eMonsterType = cardData2.monsterType;
					borderType = list[Random.Range(0, list.Count)];
					int num6 = Mathf.FloorToInt(Mathf.Clamp((float)CPlayerData.m_ShopLevel / 50f, 0f, 1f) * 33f);
					int num7 = Mathf.FloorToInt(Mathf.Clamp((float)CPlayerData.m_ShopLevel / 25f, 0f, 1f) * 33f);
					expansionType = ((Random.Range(0, 100) < num6) ? ECardExpansionType.Ascension : ((Random.Range(0, 100) < num7) ? ECardExpansionType.Destiny : ECardExpansionType.Tetramon));
					flag4 = true;
				}
				cardData2.borderType = borderType;
				cardData2.expansionType = expansionType;
				if (flag2 || Random.Range(0, 100) > 60)
				{
					cardData2.isFoil = true;
				}
				m_SetupCardDataList.Add(cardData2);
			}
		}
		m_CurrentHP = m_PlayTableGame.GetStartingHP();
		m_CurrentHPLerp = m_CurrentHP;
		m_PlayCardSetUI.UpdateHp(m_CurrentHP);
		m_CurrentTamerShieldHP = 0;
		m_CurrentTamerShieldHPLerp = 0;
		m_PlayCardSetUI.UpdateShieldHp(0);
		m_FreezeCounterAmount = 0;
		m_PlayCardSetUI.UpdateFreezeCounter(0);
		m_CardDiscardedAmountThisTurn = 0;
		m_CardDiscardedAmountCurrentTrigger = 0;
		m_IsFrozen = false;
		m_FrozenTurnCount = 0;
		m_IsUnableToEvolve = false;
		m_CannotEvolveTurnCount = 0;
		m_IsNoPlayEffect = false;
		m_IsPressingEndTurnBtn = false;
		m_PlayCardSetUI.SetFrozenSlotVisibility(isVisible: false);
		m_PlayCardSetUI.SetNoPlayEffectVisibility(isVisible: false);
		m_PlayCardSetUI.SetNoEvoVisibility(isVisible: false);
		m_PlayCardSetUI.SetDeckCountText(m_DeckMaxCard);
		m_PlayCardSetUI.SetDiscardPileCountText(0);
		m_DeckFakeVisual.gameObject.SetActive(value: false);
		m_DiscardFakeVisual.gameObject.SetActive(value: false);
		HideAllElementAreaGlow();
	}

	public void OnStopGame()
	{
		m_PlayCardSetUI.m_DarkenPlaymatBG.SetActive(value: false);
		m_PlayCardSetUI.HideUIGrp();
	}

	private void Update()
	{
		if (!m_PlayTableGame.IsPlayTableGameMode())
		{
			return;
		}
		if (CanTakeAction())
		{
			m_PlayCardSetUI.m_EndTurnBtn.interactable = true;
			if (InputManager.GetKeyDownAction(EGameAction.Jump))
			{
				m_IsPressingEndTurnBtn = true;
			}
		}
		else
		{
			m_PlayCardSetUI.m_EndTurnBtn.interactable = false;
		}
		if (m_IsPressingEndTurnBtn && InputManager.GetKeyUpAction(EGameAction.Jump))
		{
			m_IsPressingEndTurnBtn = false;
			OnPressEndTurn();
			return;
		}
		if (m_CurrentTamerShieldHPLerp != m_CurrentTamerShieldHP)
		{
			m_CurrentTamerShieldHPLerp += m_CurrentTamerShieldHPLerpIncrementAmount;
			if (m_CurrentTamerShieldHPLerp < m_CurrentTamerShieldHP && m_CurrentTamerShieldHPLerpIncrementAmount < 0)
			{
				m_CurrentTamerShieldHPLerp = m_CurrentTamerShieldHP;
			}
			else if (m_CurrentTamerShieldHPLerp > m_CurrentTamerShieldHP && m_CurrentTamerShieldHPLerpIncrementAmount > 0)
			{
				m_CurrentTamerShieldHPLerp = m_CurrentTamerShieldHP;
			}
			m_PlayCardSetUI.UpdateShieldHp(m_CurrentTamerShieldHPLerp);
		}
		if (m_CurrentTamerShieldHPLerp <= 0 && m_CurrentHPLerp != m_CurrentHP)
		{
			m_CurrentHPLerp += m_CurrentHPLerpIncrementAmount;
			if (m_CurrentHPLerp < m_CurrentHP && m_CurrentHPLerpIncrementAmount < 0)
			{
				m_CurrentHPLerp = m_CurrentHP;
			}
			else if (m_CurrentHPLerp > m_CurrentHP && m_CurrentHPLerpIncrementAmount > 0)
			{
				m_CurrentHPLerp = m_CurrentHP;
			}
			if (m_CurrentHPLerp <= 0)
			{
				m_CurrentHPLerp = 0;
				m_CurrentHP = 0;
			}
			m_PlayCardSetUI.UpdateHp(m_CurrentHPLerp);
		}
		EvaluateEnemyAI();
		if (m_CardDrawQueueData.Count <= 0)
		{
			return;
		}
		m_CardDrawQueueTimer += Time.deltaTime;
		if (m_CardDrawQueueTimer >= m_CardDrawQueueData[0].delayTime)
		{
			if (m_CardDrawQueueData[0].queueType == ECardDrawQueueType.ToHand)
			{
				SoundManager.PlayAudio("PlayCard_PlaceCard4", 0.5f);
				AddToHoldCard(m_CardDrawQueueData[0].card, -1);
			}
			else if (m_CardDrawQueueData[0].queueType == ECardDrawQueueType.ToGuardian)
			{
				PlayDrawCardSound();
				AddToGuardianArea(m_CardDrawQueueData[0].card);
			}
			else if (m_CardDrawQueueData[0].queueType == ECardDrawQueueType.ToDiscard)
			{
				PlayPlaceCardSound();
				AddToDiscardPile(m_CardDrawQueueData[0].card);
			}
			else if (m_CardDrawQueueData[0].queueType == ECardDrawQueueType.ToCenterShow)
			{
				PlayDrawCardSound();
				AddToCenterShowArea(m_CardDrawQueueData[0].card);
			}
			else if (m_CardDrawQueueData[0].queueType == ECardDrawQueueType.RemoveFromCenterShow)
			{
				RemoveFromCenterShowAreaSpecificCard(m_CardDrawQueueData[0].card);
			}
			else if (m_CardDrawQueueData[0].queueType == ECardDrawQueueType.ToElementArea)
			{
				PlayPlaceCardSound();
				AddToElementArea(m_CardDrawQueueData[0].card, m_CardDrawQueueData[0].index);
			}
			else if (m_CardDrawQueueData[0].queueType == ECardDrawQueueType.ToDeckTop)
			{
				AddToDeckTop(m_CardDrawQueueData[0].card);
			}
			else if (m_CardDrawQueueData[0].queueType == ECardDrawQueueType.ToDeckBtm)
			{
				AddToDeckBottom(m_CardDrawQueueData[0].card);
			}
			else if (m_CardDrawQueueData[0].queueType == ECardDrawQueueType.ToShowBeforeGoDeckBtm)
			{
				PlayPlaceCardSound();
				AddToShowBeforeGoDeckBottom(m_CardDrawQueueData[0].card);
			}
			m_CardDrawQueueTimer = 0f;
			m_CardDrawQueueData.RemoveAt(0);
		}
	}

	public void SetupStartDeck()
	{
		m_IsStoppingAction = true;
		float z = Mathf.Lerp(0f, 1.125f, (float)(m_DeckMaxCard - m_DeckShowCardTopDisplayLimit) / (float)m_DeckMaxCard);
		Vector3 one = Vector3.one;
		one.z = z;
		m_DeckFakeVisual.localScale = one;
		m_DeckFakeVisual.gameObject.SetActive(value: true);
		m_PlayCardSetUI.PlaySetupAnim();
		for (int i = 0; i < 50; i++)
		{
			m_DeckCardDataList.Insert(0, m_SetupCardDataList[i]);
		}
		for (int j = 0; j < m_DeckShowCardTopDisplayLimit; j++)
		{
			InteractableCard3d newCard3d = GetNewCard3d(m_DeckCardDataList[j]);
			newCard3d.transform.SetParent(m_DeckPosList[m_DeckCardDataList.Count - j - 1].transform, true);
			newCard3d.transform.position = m_DeckPosList[m_DeckCardDataList.Count - j - 1].position;
			newCard3d.transform.rotation = m_DeckPosList[m_DeckCardDataList.Count - j - 1].rotation;
			newCard3d.transform.localScale = m_DeckPosList[m_DeckCardDataList.Count - j - 1].localScale;
			newCard3d.m_Card3dUI.SetAlwaysCulling(alwaysCulling: true);
			m_TopDeckCard3dList.Add(newCard3d);
		}
		for (int k = 0; k < m_DeckShowCardBtmDisplayLimit; k++)
		{
			InteractableCard3d newCard3d2 = GetNewCard3d(m_DeckCardDataList[m_DeckCardDataList.Count - k - 1]);
			newCard3d2.transform.SetParent(m_DeckPosList[k].transform, true);
			newCard3d2.transform.position = m_DeckPosList[k].position;
			newCard3d2.transform.rotation = m_DeckPosList[k].rotation;
			newCard3d2.transform.localScale = m_DeckPosList[k].localScale;
			newCard3d2.m_Card3dUI.SetAlwaysCulling(alwaysCulling: true);
			m_BottomDeckCard3dList.Add(newCard3d2);
		}
	}

	public void OnSetupFinish()
	{
		m_IsStoppingAction = false;
		m_PlayCardSetUI.m_CanSlide = true;
		Debug.Log("OnSetupFinish");
	}

	public void SetIsTurnActive(bool isTurnActive)
	{
		m_IsTurnActive = isTurnActive;
	}

	public void OnTurnStart()
	{
		if (m_IsPlayer)
		{
			m_PlayCardSetUI.SetEndTurnBtnVisibility(m_IsTurnActive);
		}
		if (m_IsTurnActive)
		{
			m_LastTriggerDiscardedCard3dList.Clear();
			m_LastTriggerSearchedCard3dList.Clear();
			m_CardDiscardedAmountThisTurn = 0;
			m_CardDiscardedAmountCurrentTrigger = 0;
			m_SearchedLastTurn = false;
		}
	}

	public void OnTurnEnded(bool isPlayerTurn)
	{
		if (!(m_IsPlayer & isPlayerTurn) && (m_IsPlayer || isPlayerTurn))
		{
			return;
		}
		for (int i = 0; i < m_IsNewSummonList.Count; i++)
		{
			m_IsNewSummonList[i] = false;
			m_CanQuickEvolveList[i] = false;
		}
		for (int j = 0; j < m_BoostCardAtkPowerList.Count; j++)
		{
			m_BoostCardAtkPowerList[j] = 0;
		}
		for (int k = 0; k < m_BoostElementAtkPowerList.Count; k++)
		{
			m_BoostElementAtkPowerList[k] = 0;
			m_PlayCardSetUI.UpdateBoostedElementAttackPower(k, 0);
		}
		if (m_IsFrozen)
		{
			m_FrozenTurnCount--;
			if (m_FrozenTurnCount <= 0)
			{
				m_IsFrozen = false;
				m_PlayCardSetUI.SetFrozenSlotVisibility(isVisible: false);
				m_FreezeElementAreaExplodeVFX.gameObject.SetActive(value: true);
				SoundManager.PlayAudio("PlayCard_Heal", 0.25f);
			}
		}
		if (m_IsUnableToEvolve)
		{
			m_CannotEvolveTurnCount--;
			if (m_CannotEvolveTurnCount <= 0)
			{
				m_IsUnableToEvolve = false;
				m_PlayCardSetUI.SetNoEvoVisibility(isVisible: false);
			}
		}
	}

	public void PlayTakeDamageSFX(List<int> atkPowerList)
	{
		int num = 0;
		for (int i = 0; i < atkPowerList.Count; i++)
		{
			num += atkPowerList[i];
		}
		if (num > 0)
		{
			float num2 = 0.002f * (float)Random.Range(1, 8);
			float num3 = 0.001f * (float)Random.Range(1, 8);
			SoundManager.PlayAudio("PlayCard_ChargeAttack", 0.5f + num3, 1f + num2);
		}
	}

	public void TakeDamage(int damage)
	{
		if (m_CurrentTamerShieldHP > 0)
		{
			m_CurrentTamerShieldHP -= damage;
			if (m_CurrentTamerShieldHP < 0)
			{
				damage = -m_CurrentTamerShieldHP;
				m_CurrentTamerShieldHP = 0;
			}
			else
			{
				damage = 0;
			}
		}
		m_CurrentHP -= damage;
		m_DamageTaken += damage;
		m_CurrentHPLerpIncrementAmount = Mathf.RoundToInt((float)(m_CurrentTamerShieldHP - m_CurrentTamerShieldHPLerp + m_CurrentHP - m_CurrentHPLerp) / 20f);
		if (m_CurrentHPLerpIncrementAmount == 0)
		{
			if (damage > 0)
			{
				m_CurrentHPLerpIncrementAmount = -1;
			}
			else
			{
				m_CurrentHPLerpIncrementAmount = 1;
			}
		}
		m_CurrentTamerShieldHPLerpIncrementAmount = m_CurrentHPLerpIncrementAmount;
		m_PlayCardSetUI.PlayHPDamagedAnim();
		m_DamagedVFX.SetActive(value: true);
		if (m_CurrentHP <= 0)
		{
			CSingleton<LightManager>.Instance.SetCanChangeBGM(canChange: true);
			CSingleton<LightManager>.Instance.RefreshBGM();
		}
	}

	public void EvaluatePostDamage()
	{
		int num = (m_PlayTableGame.GetStartingHP() - m_CurrentHP) / m_PlayTableGame.GetTakeGuardianCardHpThreshold();
		int num2 = m_PlayTableGame.GetGuardianCardMaxAmount() - m_GuardianCard3dList.Count;
		int num3 = num - num2;
		if (num3 > 0)
		{
			SoundManager.PlayAudio("PlayCard_MonsterKO", 0.15f);
		}
		for (int i = 0; i < num3; i++)
		{
			InteractableCard3d card3d = RemoveFromGuardianArea();
			if (m_IsPlayer)
			{
				QueueCardPlacement(card3d, ECardDrawQueueType.ToCenterShow, 0.2f);
				QueueCardPlacement(card3d, ECardDrawQueueType.RemoveFromCenterShow, 0.01f);
			}
			QueueCardPlacement(card3d, ECardDrawQueueType.ToHand, 0.5f);
		}
	}

	public void AddTamerShield(int amount)
	{
		m_CurrentTamerShieldHP += amount;
		m_CurrentTamerShieldHPLerpIncrementAmount = Mathf.RoundToInt((float)(m_CurrentTamerShieldHP - m_CurrentTamerShieldHPLerp) / 20f);
		if (m_CurrentTamerShieldHPLerpIncrementAmount == 0 && amount > 0)
		{
			m_CurrentTamerShieldHPLerpIncrementAmount = 1;
		}
		m_IsLastActionResolveSuccess = true;
		m_PlayTableGame.OnPlayEffectTriggerEnded(m_IsLastActionResolveSuccess);
		SoundManager.PlayAudio("PlayCard_Powerup", 0.5f);
	}

	public void DestroyTamerShield()
	{
		if (m_CurrentTamerShieldHP > 0)
		{
			m_IsLastActionResolveSuccess = true;
		}
		else
		{
			m_IsLastActionResolveSuccess = false;
		}
		ReduceTamerShield(m_CurrentTamerShieldHP);
		m_PlayTableGame.OnPlayEffectTriggerEnded(m_IsLastActionResolveSuccess);
		SoundManager.PlayAudio("PlayCard_SandShot", 0.4f);
	}

	private void ReduceTamerShield(int amount)
	{
		m_CurrentTamerShieldHP -= amount;
		if (m_CurrentTamerShieldHP < 0)
		{
			m_CurrentTamerShieldHP = 0;
		}
		m_CurrentTamerShieldHPLerpIncrementAmount = Mathf.RoundToInt((float)(m_CurrentTamerShieldHP - m_CurrentTamerShieldHPLerp) / 20f);
		if (m_CurrentTamerShieldHPLerpIncrementAmount == 0 && amount > 0)
		{
			m_CurrentTamerShieldHPLerpIncrementAmount = -1;
		}
	}

	public int GetTamerShieldHP()
	{
		return m_CurrentTamerShieldHP;
	}

	public void AddFreezeCounter(int amount, int freezeTurnCount)
	{
		m_FreezeCounterAmount += amount;
		m_PlayCardSetUI.UpdateFreezeCounter(m_FreezeCounterAmount);
		m_IsLastActionResolveSuccess = true;
		if (m_FreezeCounterAmount >= 8)
		{
			StartCoroutine(DelayFreezeEffect(freezeTurnCount));
		}
		else
		{
			m_PlayTableGame.OnPlayEffectTriggerEnded(m_IsLastActionResolveSuccess);
		}
	}

	public void SetCanQuickEvolve(int elementIndex)
	{
		m_CanQuickEvolveList[elementIndex] = true;
		m_PlayTableGame.OnPlayEffectTriggerEnded(isActionResolveSuccess: true);
	}

	private IEnumerator DelayFreezeEffect(int freezeTurn)
	{
		m_FreezeCounterAmount = 0;
		m_IsStoppingAction = true;
		SoundManager.PlayAudio("PlayCard_IceBurst", 0.4f);
		yield return new WaitForSeconds(1f);
		m_FrozenTurnCount = freezeTurn;
		m_IsFrozen = true;
		m_IsStoppingAction = false;
		m_PlayCardSetUI.UpdateFreezeCounter(m_FreezeCounterAmount);
		m_PlayCardSetUI.SetFrozenSlotVisibility(isVisible: true);
		m_FreezeCounterExplodeVFX.gameObject.SetActive(value: true);
		m_FreezeElementAreaExplodeVFX.gameObject.SetActive(value: true);
		m_PlayTableGame.OnPlayEffectTriggerEnded(m_IsLastActionResolveSuccess);
	}

	public void ReduceFreezeCounter(int amount)
	{
		m_FreezeCounterAmount -= amount;
		if (m_FreezeCounterAmount < 0)
		{
			m_FreezeCounterAmount = 0;
		}
		m_PlayCardSetUI.UpdateFreezeCounter(m_FreezeCounterAmount);
		m_IsLastActionResolveSuccess = true;
		m_PlayTableGame.OnPlayEffectTriggerEnded(m_IsLastActionResolveSuccess);
		SoundManager.PlayAudio("PlayCard_Heal", 0.25f);
	}

	public void SetUnableToEvolve(bool isUnableToEvolve, int turnCount)
	{
		m_IsUnableToEvolve = isUnableToEvolve;
		m_CannotEvolveTurnCount = turnCount;
		m_PlayCardSetUI.SetNoEvoVisibility(isUnableToEvolve);
		m_IsLastActionResolveSuccess = true;
		m_PlayTableGame.OnPlayEffectTriggerEnded(m_IsLastActionResolveSuccess);
		SoundManager.PlayAudio("PlayCard_Miss", 0.15f);
	}

	public void SetNoPlayEffect(bool isNoPlayEffect)
	{
		m_IsNoPlayEffect = isNoPlayEffect;
		m_PlayCardSetUI.SetNoPlayEffectVisibility(isNoPlayEffect);
		SoundManager.PlayAudio("PlayCard_PoisonMist", 0.15f);
	}

	public void AddBoostAtkPower(int elementIndex, int amount, bool isTiedToCard)
	{
		if (isTiedToCard)
		{
			if (m_ElementAreaCardList[elementIndex] != null && m_ElementAreaCardList[elementIndex].cardList.Count > 0)
			{
				m_BoostCardAtkPowerList[elementIndex] += amount;
			}
		}
		else
		{
			m_BoostElementAtkPowerList[elementIndex] += amount;
		}
		m_PlayCardSetUI.UpdateBoostedElementAttackPower(elementIndex, m_BoostCardAtkPowerList[elementIndex] + m_BoostElementAtkPowerList[elementIndex]);
		m_IsLastActionResolveSuccess = true;
		m_PlayTableGame.OnPlayEffectTriggerEnded(m_IsLastActionResolveSuccess);
	}

	public void AddBoostAtkPowerCurrentCard(int amount)
	{
		AddBoostAtkPower(m_LastAddedElementAreaIndex, amount, isTiedToCard: true);
	}

	public void AddBoostElementPowerCurrentCard(int elementIndex, int amount)
	{
		if (elementIndex == m_LastAddedElementAreaIndex)
		{
			AddBoostAtkPower(m_LastAddedElementAreaIndex, amount, isTiedToCard: true);
		}
		else
		{
			AddBoostAtkPower(elementIndex, 0, isTiedToCard: true);
		}
	}

	public void QueueCardDrawFromDeck(ECardDrawQueueType queueType, int drawAmount, float delayTime, bool showCenter = false, float showCenterDelayTime = 0.5f)
	{
		for (int i = 0; i < drawAmount; i++)
		{
			InteractableCard3d interactableCard3d = RemoveFromDeckTop();
			if ((bool)interactableCard3d)
			{
				if (m_IsPlayer)
				{
					interactableCard3d.SetUpDownMotionToLerp(isLocal: false, 0.3f);
					interactableCard3d.SetUpDownMotionToLerp(isLocal: true, 0.045f);
				}
				else
				{
					interactableCard3d.SetUpDownMotionToLerp(isLocal: true, 0.075f);
				}
				CardDrawQueueData cardDrawQueueData = new CardDrawQueueData();
				cardDrawQueueData.card = interactableCard3d;
				cardDrawQueueData.queueType = queueType;
				if (!m_IsPlayer)
				{
					showCenter = false;
				}
				if (showCenter)
				{
					cardDrawQueueData.queueType = ECardDrawQueueType.ToCenterShow;
				}
				cardDrawQueueData.delayTime = delayTime;
				if (m_CardDrawQueueData.Count == 0)
				{
					cardDrawQueueData.delayTime = 0f;
				}
				m_CardDrawQueueData.Add(cardDrawQueueData);
				if (showCenter)
				{
					QueueCardPlacement(interactableCard3d, ECardDrawQueueType.RemoveFromCenterShow, 0.01f);
					CardDrawQueueData cardDrawQueueData2 = new CardDrawQueueData();
					cardDrawQueueData2.card = interactableCard3d;
					cardDrawQueueData2.queueType = queueType;
					cardDrawQueueData2.delayTime = showCenterDelayTime;
					m_CardDrawQueueData.Add(cardDrawQueueData2);
				}
			}
		}
	}

	public void QueueCardPlacement(InteractableCard3d card3d, ECardDrawQueueType queueType, float delayTime, int index = 0)
	{
		if (!card3d)
		{
			return;
		}
		float num = 0f;
		if (queueType == ECardDrawQueueType.ToDeckBtm)
		{
			CardDrawQueueData cardDrawQueueData = new CardDrawQueueData();
			cardDrawQueueData.card = card3d;
			cardDrawQueueData.queueType = ECardDrawQueueType.ToShowBeforeGoDeckBtm;
			cardDrawQueueData.delayTime = delayTime;
			cardDrawQueueData.index = index;
			if (m_CardDrawQueueData.Count == 0)
			{
				cardDrawQueueData.delayTime = 0f;
			}
			m_CardDrawQueueData.Add(cardDrawQueueData);
			num = 0.15f;
		}
		CardDrawQueueData cardDrawQueueData2 = new CardDrawQueueData();
		cardDrawQueueData2.card = card3d;
		cardDrawQueueData2.queueType = queueType;
		cardDrawQueueData2.delayTime = delayTime + num;
		cardDrawQueueData2.index = index;
		if (m_CardDrawQueueData.Count == 0)
		{
			cardDrawQueueData2.delayTime = 0f;
		}
		m_CardDrawQueueData.Add(cardDrawQueueData2);
	}

	public void ShuffleDeck(bool ableToActionAfterShuffle = true)
	{
		if (ableToActionAfterShuffle)
		{
			StartCoroutine(StopAllowAction(1f));
		}
		else
		{
			m_IsStoppingAction = true;
		}
		if (m_DeckCardDataList.Count > 0)
		{
			m_PlayCardSetAnim.Play("PlayCardSetShuffle");
			SoundManager.PlayAudio("PlayCard_Shuffle", 0.6f);
			m_ShuffleVFX.SetActive(value: true);
		}
		int num = m_DeckCardDataList.Count;
		while (num > 1)
		{
			num--;
			int index = Random.Range(0, num + 1);
			CardData value = m_DeckCardDataList[index];
			m_DeckCardDataList[index] = m_DeckCardDataList[num];
			m_DeckCardDataList[num] = value;
		}
		for (int i = 0; i < m_TopDeckCard3dList.Count; i++)
		{
			m_TopDeckCard3dList[i].m_Card3dUI.m_CardUI.SetCardUI(m_DeckCardDataList[i]);
			m_TopDeckCard3dList[i].m_Card3dUI.m_CardUI.SetFoilMaterialListFromSettingData(isWorldView: false);
			m_TopDeckCard3dList[i].m_Card3dUI.m_CardUI.SetFoilBlendedMaterialListFromSettingData(isWorldView: false);
		}
		for (int j = 0; j < m_BottomDeckCard3dList.Count; j++)
		{
			m_BottomDeckCard3dList[j].m_Card3dUI.m_CardUI.SetCardUI(m_DeckCardDataList[m_DeckCardDataList.Count - j - 1]);
			m_BottomDeckCard3dList[j].m_Card3dUI.m_CardUI.SetFoilMaterialListFromSettingData(isWorldView: false);
			m_BottomDeckCard3dList[j].m_Card3dUI.m_CardUI.SetFoilBlendedMaterialListFromSettingData(isWorldView: false);
		}
	}

	public void TestInput()
	{
		if (CanTakeAction())
		{
			StartCoroutine(ActionResolve_DiscardDeck(5));
		}
	}

	public void TestInputB()
	{
		if (CanTakeAction())
		{
			QueueCardDrawFromDeck(ECardDrawQueueType.ToHand, 1, 0.2f, showCenter: true, 0.4f);
		}
	}

	public void TestInputC()
	{
		if (CanTakeAction())
		{
			InteractableCard3d card3d = RemoveFromGuardianArea();
			QueueCardPlacement(card3d, ECardDrawQueueType.ToCenterShow, 0.2f);
			QueueCardPlacement(card3d, ECardDrawQueueType.RemoveFromCenterShow, 0.01f);
			QueueCardPlacement(card3d, ECardDrawQueueType.ToHand, 0.5f);
			AddFreezeCounter(1, 1);
			AddTamerShield(10);
		}
	}

	public IEnumerator ActionResolve_Mulligan()
	{
		m_IsWaitingActionResolve = true;
		m_IsStoppingAction = true;
		m_CardDiscardedAmountCurrentTrigger = 0;
		int drawCount = m_HoldCard3dList.Count;
		for (int num = m_HoldCard3dList.Count - 1; num >= 0; num--)
		{
			QueueCardPlacement(RemoveFromHoldCard(num), ECardDrawQueueType.ToDeckBtm, 0.1f);
		}
		yield return new WaitUntil(() => m_CardDrawQueueData.Count == 0);
		yield return new WaitForSeconds(0.55f);
		QueueCardDrawFromDeck(ECardDrawQueueType.ToHand, drawCount, 0.2f, showCenter: true, 0.4f);
		yield return new WaitUntil(() => m_CardDrawQueueData.Count == 0);
		ShuffleDeck();
		yield return new WaitUntil(() => !m_IsStoppingAction);
		m_IsLastActionResolveSuccess = true;
		m_IsWaitingActionResolve = false;
		m_PlayTableGame.OnFinishMulligan(m_IsPlayer);
	}

	public IEnumerator ActionResolve_ShuffleHandToDeckAndDraw(int drawCount)
	{
		m_IsWaitingActionResolve = true;
		m_IsStoppingAction = true;
		m_CardDiscardedAmountCurrentTrigger = 0;
		for (int num = m_HoldCard3dList.Count - 1; num >= 0; num--)
		{
			QueueCardPlacement(RemoveFromHoldCard(num), ECardDrawQueueType.ToDeckTop, 0.02f);
		}
		yield return new WaitUntil(() => m_CardDrawQueueData.Count == 0);
		yield return new WaitForSeconds(0.2f);
		ShuffleDeck();
		yield return new WaitUntil(() => !m_IsStoppingAction);
		m_IsStoppingAction = true;
		QueueCardDrawFromDeck(ECardDrawQueueType.ToHand, drawCount, 0.2f, showCenter: true, 0.4f);
		yield return new WaitUntil(() => m_CardDrawQueueData.Count == 0);
		m_IsLastActionResolveSuccess = true;
		m_IsStoppingAction = false;
		m_IsWaitingActionResolve = false;
		m_PlayTableGame.OnPlayEffectTriggerEnded(m_IsLastActionResolveSuccess);
	}

	public void SetSearchCardAttribute(bool isSearchingDiscardPile, bool searchCardRevealCard, ECardDrawQueueType selectedCard, ECardDrawQueueType remainingCard, bool shuffleDeckFirst, bool shuffleDeckAfterRemaining, bool shuffleDeckEnd)
	{
		m_SearchCardAttrSelectedCard = selectedCard;
		m_SearchCardAttrRemainingCard = remainingCard;
		m_SearchCardShuffleDeckFirst = shuffleDeckFirst;
		m_SearchCardShuffleDeckAfterRemaining = shuffleDeckAfterRemaining;
		m_SearchCardShuffleDeckEnd = shuffleDeckEnd;
		m_IsSearchingDiscardPile = isSearchingDiscardPile;
		m_SearchCardRevealCard = searchCardRevealCard;
	}

	public void ActionResolve_SearchCardSelection(List<CardData> cardDataList, int cardSelectAmount, bool mustFufillCount, EActionResolveCardCondition condition, List<EMonsterType> specificMonsterTypeList = null)
	{
		m_IsWaitingActionResolve = true;
		m_IsStoppingAction = true;
		m_CardDiscardedAmountCurrentTrigger = 0;
		m_SearchedLastTurn = true;
		if (m_IsPlayer && !m_IsAIControlled)
		{
			if (cardDataList.Count > 0)
			{
				SoundManager.PlayAudio("PlayCard_Riffle", 0.5f);
			}
			m_PlayTableGame.OpenScreenSearchCardSelection(cardDataList, cardSelectAmount, mustFufillCount, condition, specificMonsterTypeList);
			m_PlayCardSetUI.m_CanSlide = false;
			return;
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < cardDataList.Count; i++)
		{
			if (m_PlayTableGame.IsCardDataConditionValid(cardDataList[i], condition, specificMonsterTypeList))
			{
				list.Add(i);
			}
			else
			{
				list2.Add(i);
			}
		}
		List<int> list3 = new List<int>();
		for (int j = 0; j < cardSelectAmount; j++)
		{
			bool flag = false;
			for (int k = 0; k < m_AIPrioritizeGetMonsterTypeList.Count; k++)
			{
				for (int l = 0; l < list.Count; l++)
				{
					if (cardDataList[list[l]].monsterType == m_AIPrioritizeGetMonsterTypeList[k])
					{
						m_AIPrioritizeGetMonsterTypeList.RemoveAt(k);
						list3.Add(list[l]);
						list.RemoveAt(l);
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			for (int m = 0; m < list.Count; m++)
			{
				if (m_AIPrioritizeGetMonsterTypeList.Contains(cardDataList[list[m]].monsterType))
				{
					m_AIPrioritizeGetMonsterTypeList.Remove(cardDataList[list[m]].monsterType);
					list3.Add(list[m]);
					list.RemoveAt(m);
					flag = true;
					break;
				}
			}
			if (!flag && list.Count > 0)
			{
				int index = Random.Range(0, list.Count);
				list3.Add(list[index]);
				list.RemoveAt(index);
			}
		}
		List<int> list4 = new List<int>();
		for (int n = 0; n < list.Count; n++)
		{
			list4.Add(list[n]);
		}
		for (int num = 0; num < list2.Count; num++)
		{
			list4.Add(list2[num]);
		}
		StartCoroutine(OnFinishSearchCardSelection(list3, list4, !mustFufillCount || list3.Count > 0));
	}

	public IEnumerator OnFinishSearchCardSelection(List<int> cardDataSelectedIndexList, List<int> cardDataRemainingIndexList, bool isResolveSuccess)
	{
		List<int> list = new List<int>();
		List<InteractableCard3d> cardListToAdd = new List<InteractableCard3d>();
		List<InteractableCard3d> cardListRemaining = new List<InteractableCard3d>();
		m_IsLastActionResolveSuccess = isResolveSuccess;
		if (m_IsSearchingDiscardPile)
		{
			for (int i = 0; i < cardDataSelectedIndexList.Count; i++)
			{
				InteractableCard3d interactableCard3d = null;
				int num = cardDataSelectedIndexList[i];
				if (num < m_DiscardCard3dList.Count)
				{
					interactableCard3d = m_DiscardCard3dList[num];
					interactableCard3d.m_Card3dUI.SetAlwaysCulling(alwaysCulling: false);
				}
				list.Add(num);
				cardListToAdd.Add(interactableCard3d);
			}
			if (m_SearchCardAttrRemainingCard != ECardDrawQueueType.None)
			{
				for (int num2 = cardDataRemainingIndexList.Count - 1; num2 >= 0; num2--)
				{
					InteractableCard3d interactableCard3d2 = null;
					int num3 = cardDataSelectedIndexList[num2];
					if (num3 < m_DiscardCard3dList.Count)
					{
						interactableCard3d2 = m_DiscardCard3dList[num3];
						interactableCard3d2.m_Card3dUI.SetAlwaysCulling(alwaysCulling: false);
					}
					list.Add(num3);
					cardListRemaining.Add(interactableCard3d2);
				}
			}
			list.Sort();
			for (int num4 = list.Count - 1; num4 >= 0; num4--)
			{
				m_DiscardCard3dList.RemoveAt(list[num4]);
			}
			Vector3 position = m_SearchDiscardPileCardStartPos.transform.position;
			for (int num5 = cardListRemaining.Count - 1; num5 >= 0; num5--)
			{
				cardListRemaining[num5].transform.position = position;
				cardListRemaining[num5].transform.rotation = m_SearchDiscardPileCardStartPos.transform.rotation;
				position += Vector3.up * 0.005f;
			}
			for (int num6 = cardListToAdd.Count - 1; num6 >= 0; num6--)
			{
				cardListToAdd[num6].transform.SetParent(null, true);
				cardListToAdd[num6].transform.position = position;
				cardListToAdd[num6].transform.rotation = m_SearchDiscardPileCardStartPos.transform.rotation;
				position += Vector3.up * 0.005f;
			}
			RefreshAllDiscardCardPosition(0, 10f);
			EvaluateMiddleDiscardCulling();
		}
		else
		{
			int num7 = 0;
			int num8 = 0;
			for (int j = 0; j < cardDataSelectedIndexList.Count; j++)
			{
				InteractableCard3d interactableCard3d3 = null;
				bool flag = false;
				int num9 = cardDataSelectedIndexList[j];
				if (num9 < m_TopDeckCard3dList.Count)
				{
					interactableCard3d3 = m_TopDeckCard3dList[num9];
					flag = true;
					num7++;
				}
				else
				{
					for (int k = 0; k < m_BottomDeckCard3dList.Count; k++)
					{
						if (num9 == m_DeckCardDataList.Count - k - 1)
						{
							interactableCard3d3 = m_BottomDeckCard3dList[k];
							flag = true;
							num8++;
							break;
						}
					}
				}
				if (!flag)
				{
					interactableCard3d3 = GetNewCard3d(m_DeckCardDataList[num9]);
					interactableCard3d3.transform.SetParent(m_DeckPosList[m_DeckCardDataList.Count - num9 - 1].transform, true);
					interactableCard3d3.transform.position = m_DeckPosList[m_DeckCardDataList.Count - num9 - 1].position;
					interactableCard3d3.transform.rotation = m_DeckPosList[m_DeckCardDataList.Count - num9 - 1].rotation;
					interactableCard3d3.transform.localScale = m_DeckPosList[m_DeckCardDataList.Count - num9 - 1].localScale;
					interactableCard3d3.m_Card3dUI.SetAlwaysCulling(alwaysCulling: false);
				}
				list.Add(num9);
				cardListToAdd.Add(interactableCard3d3);
			}
			if (m_SearchCardAttrRemainingCard != ECardDrawQueueType.None)
			{
				for (int num10 = cardDataRemainingIndexList.Count - 1; num10 >= 0; num10--)
				{
					InteractableCard3d interactableCard3d4 = null;
					bool flag2 = false;
					int num11 = cardDataRemainingIndexList[num10];
					if (num11 < m_TopDeckCard3dList.Count)
					{
						interactableCard3d4 = m_TopDeckCard3dList[num11];
						flag2 = true;
						num7++;
					}
					else
					{
						for (int l = 0; l < m_BottomDeckCard3dList.Count; l++)
						{
							if (num11 == m_DeckCardDataList.Count - l - 1)
							{
								interactableCard3d4 = m_BottomDeckCard3dList[l];
								flag2 = true;
								num8++;
								break;
							}
						}
					}
					if (!flag2)
					{
						interactableCard3d4 = GetNewCard3d(m_DeckCardDataList[num11]);
						interactableCard3d4.transform.SetParent(m_DeckPosList[m_DeckCardDataList.Count - num11 - 1].transform, true);
						interactableCard3d4.transform.position = m_DeckPosList[m_DeckCardDataList.Count - num11 - 1].position;
						interactableCard3d4.transform.rotation = m_DeckPosList[m_DeckCardDataList.Count - num11 - 1].rotation;
						interactableCard3d4.transform.localScale = m_DeckPosList[m_DeckCardDataList.Count - num11 - 1].localScale;
						interactableCard3d4.m_Card3dUI.SetAlwaysCulling(alwaysCulling: false);
					}
					list.Add(num11);
					cardListRemaining.Add(interactableCard3d4);
				}
			}
			list.Sort();
			for (int num12 = list.Count - 1; num12 >= 0; num12--)
			{
				if (list[num12] < m_TopDeckCard3dList.Count)
				{
					m_TopDeckCard3dList.RemoveAt(list[num12]);
				}
				else
				{
					for (int m = 0; m < m_BottomDeckCard3dList.Count; m++)
					{
						if (list[num12] == m_DeckCardDataList.Count - m - 1)
						{
							m_BottomDeckCard3dList.RemoveAt(m);
							break;
						}
					}
				}
				m_DeckCardDataList.RemoveAt(list[num12]);
			}
			Vector3 position2 = m_SearchCardStartPos.transform.position;
			for (int num13 = cardListRemaining.Count - 1; num13 >= 0; num13--)
			{
				cardListRemaining[num13].transform.position = position2;
				cardListRemaining[num13].transform.rotation = m_SearchCardStartPos.transform.rotation;
				position2 += Vector3.up * 0.005f;
			}
			for (int num14 = cardListToAdd.Count - 1; num14 >= 0; num14--)
			{
				cardListToAdd[num14].transform.SetParent(null, true);
				cardListToAdd[num14].transform.position = position2;
				cardListToAdd[num14].transform.rotation = m_SearchCardStartPos.transform.rotation;
				position2 += Vector3.up * 0.005f;
			}
			for (int n = 0; n < m_TopDeckCard3dList.Count; n++)
			{
				m_TopDeckCard3dList[n].LerpToTransform(m_DeckPosList[m_DeckCardDataList.Count - n - 1], m_DeckPosList[m_DeckCardDataList.Count - n - 1], 10f);
			}
			for (int num15 = 0; num15 < m_BottomDeckCard3dList.Count; num15++)
			{
				m_BottomDeckCard3dList[num15].LerpToTransform(m_DeckPosList[num15], m_DeckPosList[num15], 10f);
			}
			for (int num16 = 0; num16 < num7; num16++)
			{
				if (m_TopDeckCard3dList.Count < m_DeckShowCardTopDisplayLimit && m_DeckCardDataList.Count > m_TopDeckCard3dList.Count + m_BottomDeckCard3dList.Count)
				{
					int num17 = m_DeckCardDataList.Count - m_DeckMaxCard;
					if (num17 < 0)
					{
						num17 = 0;
					}
					int num18 = m_DeckMaxCard + num17;
					int num19 = num18 - m_DeckCardDataList.Count + m_TopDeckCard3dList.Count;
					if (num19 >= 0)
					{
						InteractableCard3d newCard3d = GetNewCard3d(m_DeckCardDataList[m_TopDeckCard3dList.Count]);
						newCard3d.m_Card3dUI.SetAlwaysCulling(alwaysCulling: true);
						newCard3d.transform.SetParent(m_DeckPosList[num18 - num19 - 1].transform, true);
						newCard3d.transform.position = m_DeckPosList[num18 - num19 - 1].position;
						newCard3d.transform.rotation = m_DeckPosList[num18 - num19 - 1].rotation;
						newCard3d.transform.localScale = m_DeckPosList[num18 - num19 - 1].localScale;
						m_TopDeckCard3dList.Add(newCard3d);
					}
				}
			}
			for (int num20 = 0; num20 < num8; num20++)
			{
				if (m_BottomDeckCard3dList.Count < m_DeckShowCardBtmDisplayLimit && m_DeckCardDataList.Count > m_TopDeckCard3dList.Count + m_BottomDeckCard3dList.Count)
				{
					int count = m_BottomDeckCard3dList.Count;
					if (count >= 0)
					{
						InteractableCard3d newCard3d2 = GetNewCard3d(m_DeckCardDataList[m_DeckCardDataList.Count - count - 1]);
						newCard3d2.transform.SetParent(m_DeckPosList[count].transform, true);
						newCard3d2.transform.position = m_DeckPosList[count].position;
						newCard3d2.transform.rotation = m_DeckPosList[count].rotation;
						newCard3d2.transform.localScale = m_DeckPosList[count].localScale;
						newCard3d2.m_Card3dUI.SetAlwaysCulling(alwaysCulling: true);
						m_BottomDeckCard3dList.Add(newCard3d2);
					}
				}
			}
			EvaluateMiddleDeckCulling();
		}
		if (m_SearchCardShuffleDeckFirst)
		{
			ShuffleDeck();
			yield return new WaitUntil(() => !m_IsStoppingAction);
			m_IsStoppingAction = true;
		}
		if (m_SearchCardAttrRemainingCard != ECardDrawQueueType.None)
		{
			for (int num21 = cardListRemaining.Count - 1; num21 >= 0; num21--)
			{
				QueueCardPlacement(cardListRemaining[num21], m_SearchCardAttrRemainingCard, 0.1f);
			}
		}
		yield return new WaitUntil(() => m_CardDrawQueueData.Count == 0);
		if (m_SearchCardShuffleDeckAfterRemaining)
		{
			ShuffleDeck();
			yield return new WaitUntil(() => !m_IsStoppingAction);
			m_IsStoppingAction = true;
		}
		if (m_SearchCardAttrSelectedCard != ECardDrawQueueType.None)
		{
			for (int num22 = cardListToAdd.Count - 1; num22 >= 0; num22--)
			{
				if (m_IsSearchingDiscardPile)
				{
					cardListToAdd[num22].m_Card3dUI.SetVisibility(isVisible: true);
					cardListToAdd[num22].m_Card3dUI.SetAlwaysCulling(alwaysCulling: false);
				}
				if (m_SearchCardRevealCard)
				{
					float delayTime = (m_IsPlayer ? 0.2f : 0.5f);
					cardListToAdd[num22].m_Card3dUI.SetAlwaysCulling(alwaysCulling: false);
					QueueCardPlacement(cardListToAdd[num22], ECardDrawQueueType.ToCenterShow, 0.2f);
					QueueCardPlacement(cardListToAdd[num22], ECardDrawQueueType.RemoveFromCenterShow, delayTime);
				}
				QueueCardPlacement(cardListToAdd[num22], m_SearchCardAttrSelectedCard, 0.2f);
				m_LastTriggerSearchedCard3dList.Add(cardListToAdd[num22]);
			}
		}
		yield return new WaitUntil(() => m_CardDrawQueueData.Count == 0);
		m_IsStoppingAction = false;
		if (m_SearchCardShuffleDeckEnd)
		{
			ShuffleDeck();
		}
		yield return new WaitUntil(() => !m_IsStoppingAction);
		m_PlayCardSetUI.m_CanSlide = true;
		m_IsConfirmedActionResolve = false;
		m_IsStoppingAction = false;
		m_IsWaitingActionResolve = false;
		m_PlayTableGame.OnPlayEffectTriggerEnded(m_IsLastActionResolveSuccess);
		m_CurrentHoverOverSearchCardUI = null;
	}

	public IEnumerator ActionResolve_SelectCardToDiscard(int discardAmount, EActionResolveCardCondition condition, bool mustFufillCount, bool failIfNotEnoughCard, List<EMonsterType> specificMonsterTypeList = null, bool monsterTypeNoRepeat = false, bool isInstantEvo = false)
	{
		if (m_IsPlayer && !m_IsAIControlled)
		{
			m_PlayTableGame.OpenScreenActionResolve(discardAmount, condition, mustFufillCount, specificMonsterTypeList, isInstantEvo);
			if ((bool)m_CurrentSelectedCard)
			{
				DeselectCardOnHand();
			}
			if ((bool)m_CurrentDraggingCard)
			{
				ReleaseDraggingCard(forceBackToHand: true);
			}
		}
		m_IsWaitingActionResolve = true;
		m_IsStoppingAction = true;
		m_IsConfirmedActionResolve = false;
		m_ResolveActionMustFufillCount = mustFufillCount;
		m_CardDiscardedAmountCurrentTrigger = 0;
		m_ResolveActionValidCardList.Clear();
		m_ResolveActionSelectedCardList.Clear();
		bool flag = true;
		m_ActionResolveMonsterTypeNoRepeatCheckList.Clear();
		if (monsterTypeNoRepeat)
		{
			for (int i = 0; i < specificMonsterTypeList.Count; i++)
			{
				m_ActionResolveMonsterTypeNoRepeatCheckList.Add(specificMonsterTypeList[i]);
			}
			m_ActionResolveMonsterTypeSelectedList.Clear();
			int num = 0;
			for (int j = 0; j < m_ActionResolveMonsterTypeNoRepeatCheckList.Count; j++)
			{
				for (int k = 0; k < m_HoldCard3dList.Count; k++)
				{
					if (m_ActionResolveMonsterTypeNoRepeatCheckList[j] == m_HoldCard3dList[k].m_Card3dUI.m_CardUI.GetCardData().monsterType)
					{
						num++;
						break;
					}
				}
			}
			if (num < m_ActionResolveMonsterTypeNoRepeatCheckList.Count)
			{
				flag = false;
				m_IsLastActionResolveSuccess = false;
			}
		}
		if (flag)
		{
			for (int num2 = m_HoldCard3dList.Count - 1; num2 >= 0; num2--)
			{
				if (m_PlayTableGame.IsCardDataConditionValid(m_HoldCard3dList[num2].m_Card3dUI.m_CardUI.GetCardData(), condition, specificMonsterTypeList))
				{
					if (m_IsPlayer && !m_IsAIControlled)
					{
						ShowCardGlow(m_HoldCard3dList[num2]);
					}
					m_ResolveActionValidCardList.Add(m_HoldCard3dList[num2]);
				}
			}
			if (isInstantEvo && m_ResolveActionValidCardList.Count == 0)
			{
				flag = false;
			}
		}
		m_ResolveActionSelectCardAmountTarget = discardAmount;
		if (m_ResolveActionSelectCardAmountTarget > m_HoldCard3dList.Count)
		{
			m_ResolveActionSelectCardAmountTarget = m_HoldCard3dList.Count;
		}
		if (m_ResolveActionSelectCardAmountTarget > m_ResolveActionValidCardList.Count)
		{
			m_ResolveActionSelectCardAmountTarget = m_ResolveActionValidCardList.Count;
		}
		m_IsLastActionResolveSuccess = true;
		if (m_HoldCard3dList.Count == 0 || !flag)
		{
			m_IsConfirmedActionResolve = true;
			m_ResolveActionSelectCardAmountTarget = 0;
			if (m_IsPlayer && !m_IsAIControlled)
			{
				m_PlayTableGame.OnPressConfirmActionResolve();
			}
			m_IsLastActionResolveSuccess = false;
		}
		else if (failIfNotEnoughCard && m_ResolveActionMustFufillCount && m_HoldCard3dList.Count < discardAmount)
		{
			m_IsConfirmedActionResolve = true;
			m_ResolveActionSelectCardAmountTarget = 0;
			if (m_IsPlayer && !m_IsAIControlled)
			{
				m_PlayTableGame.OnPressConfirmActionResolve();
			}
			m_IsLastActionResolveSuccess = false;
		}
		m_PlayTableGame.m_PlayCardSetUIScreen_ActionResolve.UpdateActionResolveReadiness(CanActionResolve());
		if (m_ResolveActionMustFufillCount)
		{
			yield return new WaitUntil(() => m_IsConfirmedActionResolve && m_ResolveActionSelectedCardList.Count >= m_ResolveActionSelectCardAmountTarget);
		}
		else
		{
			yield return new WaitUntil(() => m_IsConfirmedActionResolve);
			if (failIfNotEnoughCard)
			{
				if (m_HoldCard3dList.Count > 0 && m_ResolveActionSelectedCardList.Count >= m_ResolveActionSelectCardAmountTarget && m_ResolveActionSelectCardAmountTarget != 0)
				{
					m_IsLastActionResolveSuccess = true;
				}
				else
				{
					m_IsLastActionResolveSuccess = false;
				}
			}
		}
		HideAllCardGlow();
		yield return new WaitForSeconds(0.1f);
		List<int> list = new List<int>();
		for (int num3 = m_ResolveActionSelectedCardList.Count - 1; num3 >= 0; num3--)
		{
			int item = m_HoldCard3dList.IndexOf(m_ResolveActionSelectedCardList[num3]);
			list.Add(item);
		}
		list.Sort();
		for (int num4 = list.Count - 1; num4 >= 0; num4--)
		{
			InteractableCard3d interactableCard3d = RemoveFromHoldCard(list[num4]);
			if (m_IsPlayer)
			{
				interactableCard3d.SetUpDownMotionToLerp(isLocal: true, 0.1f);
			}
			interactableCard3d.m_Card3dUI.SetAlwaysCulling(alwaysCulling: false);
			if (isInstantEvo && m_LastAddedElementAreaIndex >= 0)
			{
				QueueCardPlacement(interactableCard3d, ECardDrawQueueType.ToElementArea, 0.1f, m_LastAddedElementAreaIndex);
			}
			else
			{
				QueueCardPlacement(interactableCard3d, ECardDrawQueueType.ToDiscard, 0.1f);
			}
		}
		yield return new WaitUntil(() => m_CardDrawQueueData.Count == 0);
		m_IsStoppingAction = false;
		m_IsWaitingActionResolve = false;
		m_PlayTableGame.OnPlayEffectTriggerEnded(m_IsLastActionResolveSuccess);
		m_ResolveActionValidCardList.Clear();
		m_ResolveActionSelectedCardList.Clear();
	}

	public IEnumerator ActionResolve_SelectElementArea(bool canSelectSelfArea, bool canSelectOpponentArea, EActionResolveCardCondition condition, ECardDrawQueueType queueType, ECardRemoveType cardRemoveType)
	{
		if (m_IsPlayer)
		{
			m_PlayTableGame.SetSelectElementAreaAttribute(canSelectSelfArea, canSelectOpponentArea);
			if (!m_IsAIControlled)
			{
				m_PlayTableGame.OpenScreenSelectElementArea(condition);
				if ((bool)m_CurrentSelectedCard)
				{
					DeselectCardOnHand();
				}
				if ((bool)m_CurrentDraggingCard)
				{
					ReleaseDraggingCard(forceBackToHand: true);
				}
			}
		}
		else
		{
			m_PlayTableGame.SetSelectElementAreaAttribute(!canSelectSelfArea, !canSelectOpponentArea);
		}
		m_IsWaitingActionResolve = true;
		m_IsStoppingAction = true;
		m_IsConfirmedActionResolve = false;
		m_CardDiscardedAmountCurrentTrigger = 0;
		if (canSelectSelfArea)
		{
			for (int i = 0; i < m_ElementAreaCardList.Count; i++)
			{
				if (m_ElementAreaCardList[i] != null && m_ElementAreaCardList[i].cardList.Count > 0 && i != m_LastAddedElementAreaIndex)
				{
					m_PlayTableGame.AddValidElementAreaIndex(m_IsPlayer, i);
				}
			}
		}
		if (canSelectOpponentArea)
		{
			PlayCardSet playCardSet = m_PlayTableGame.m_PlayCardSetEnemy;
			if (!m_IsPlayer)
			{
				playCardSet = m_PlayTableGame.m_PlayCardSetPlayer;
			}
			for (int j = 0; j < playCardSet.GetElementAreaCardList().Count; j++)
			{
				if (playCardSet.GetElementAreaCardList()[j] != null && playCardSet.GetElementAreaCardList()[j].cardList.Count > 0)
				{
					m_PlayTableGame.AddValidElementAreaIndex(!m_IsPlayer, j);
				}
			}
		}
		if (m_IsPlayer && !m_IsAIControlled)
		{
			HighlightValidElementAreaTargetSelection();
		}
		m_IsLastActionResolveSuccess = true;
		if (m_PlayTableGame.GetValidElementAreaIndex(isPlayer: true).Count + m_PlayTableGame.GetValidElementAreaIndex(isPlayer: false).Count == 0)
		{
			m_PlayTableGame.ConfirmSelectElementArea(isPlayer: true, forceConfirm: true);
			m_IsLastActionResolveSuccess = false;
		}
		yield return new WaitUntil(() => m_IsConfirmedActionResolve);
		yield return new WaitForSeconds(0.1f);
		HideAllElementAreaGlow();
		m_PlayTableGame.m_PlayCardSetEnemy.HideAllElementAreaGlow();
		int selectedPlayerElementAreaIndex = m_PlayTableGame.GetSelectedPlayerElementAreaIndex();
		int selectedEnemyElementAreaIndex = m_PlayTableGame.GetSelectedEnemyElementAreaIndex();
		if (selectedPlayerElementAreaIndex != -1)
		{
			if (m_IsPlayer)
			{
				ResolveElementAreaSelectAction(selectedPlayerElementAreaIndex, queueType, cardRemoveType);
			}
			else
			{
				m_PlayTableGame.m_PlayCardSetPlayer.ResolveElementAreaSelectAction(selectedPlayerElementAreaIndex, queueType, cardRemoveType);
			}
		}
		if (selectedEnemyElementAreaIndex != -1)
		{
			if (m_IsPlayer)
			{
				m_PlayTableGame.m_PlayCardSetEnemy.ResolveElementAreaSelectAction(selectedEnemyElementAreaIndex, queueType, cardRemoveType);
			}
			else
			{
				ResolveElementAreaSelectAction(selectedEnemyElementAreaIndex, queueType, cardRemoveType);
			}
		}
		yield return new WaitUntil(() => m_CardDrawQueueData.Count == 0);
		m_IsStoppingAction = false;
		m_IsWaitingActionResolve = false;
		m_PlayTableGame.OnPlayEffectTriggerEnded(m_IsLastActionResolveSuccess);
	}

	public IEnumerator ActionResolve_DiscardDeck(int discardAmount, bool fromDeckBottom = false)
	{
		m_IsWaitingActionResolve = true;
		m_IsStoppingAction = true;
		m_IsConfirmedActionResolve = false;
		m_CardDiscardedAmountCurrentTrigger = 0;
		for (int i = 0; i < discardAmount; i++)
		{
			InteractableCard3d interactableCard3d = ((!fromDeckBottom) ? RemoveFromDeckTop() : RemoveFromDeckBottom());
			if ((bool)interactableCard3d)
			{
				interactableCard3d.SetUpDownMotionToLerp(isLocal: false, 0.5f);
				interactableCard3d.SetUpDownMotionToLerp(isLocal: true, 0.05f);
				QueueCardPlacement(interactableCard3d, ECardDrawQueueType.ToDiscard, 0.2f);
			}
		}
		yield return new WaitUntil(() => m_CardDrawQueueData.Count == 0);
		m_IsStoppingAction = false;
		m_IsWaitingActionResolve = false;
		m_IsLastActionResolveSuccess = true;
		m_PlayTableGame.OnPlayEffectTriggerEnded(m_IsLastActionResolveSuccess);
	}

	public IEnumerator ActionResolve_DrawCard(int drawAmount)
	{
		m_IsWaitingActionResolve = true;
		m_IsStoppingAction = true;
		m_IsConfirmedActionResolve = false;
		m_CardDiscardedAmountCurrentTrigger = 0;
		QueueCardDrawFromDeck(ECardDrawQueueType.ToHand, drawAmount, 0.2f, showCenter: true, 0.4f);
		yield return new WaitUntil(() => m_CardDrawQueueData.Count == 0);
		m_IsStoppingAction = false;
		m_IsWaitingActionResolve = false;
		m_IsLastActionResolveSuccess = true;
		m_PlayTableGame.OnPlayEffectTriggerEnded(m_IsLastActionResolveSuccess);
	}

	public IEnumerator ActionResolve_DiscardAllHandCard(bool failIfNotEnoughCard)
	{
		m_IsWaitingActionResolve = true;
		m_IsStoppingAction = true;
		m_IsConfirmedActionResolve = false;
		m_CardDiscardedAmountCurrentTrigger = 0;
		m_IsLastActionResolveSuccess = true;
		if (failIfNotEnoughCard && m_HoldCard3dList.Count == 0)
		{
			m_IsLastActionResolveSuccess = false;
		}
		for (int num = m_HoldCard3dList.Count - 1; num >= 0; num--)
		{
			m_HoldCard3dList[num].SetUpDownMotionToLerp(isLocal: true, 0.05f);
			QueueCardPlacement(RemoveFromHoldCard(num), ECardDrawQueueType.ToDiscard, 0.1f);
		}
		yield return new WaitUntil(() => m_CardDrawQueueData.Count == 0);
		m_IsStoppingAction = false;
		m_IsWaitingActionResolve = false;
		m_PlayTableGame.OnPlayEffectTriggerEnded(m_IsLastActionResolveSuccess);
	}

	public IEnumerator DiscardElementAreaCard(int elementAreaIndex)
	{
		m_IsWaitingActionResolve = true;
		m_IsStoppingAction = true;
		m_IsConfirmedActionResolve = false;
		m_CardDiscardedAmountCurrentTrigger = 0;
		m_IsLastActionResolveSuccess = false;
		if (m_ElementAreaCardList[elementAreaIndex] != null && m_ElementAreaCardList[elementAreaIndex].cardList.Count > 0)
		{
			m_IsLastActionResolveSuccess = true;
			List<InteractableCard3d> list = RemoveFromElementArea(elementAreaIndex, ECardRemoveType.All);
			for (int i = 0; i < list.Count; i++)
			{
				list[i].SetUpDownMotionToLerp(isLocal: false, 0.5f);
				QueueCardPlacement(list[i], ECardDrawQueueType.ToDiscard, 0.1f);
			}
		}
		yield return new WaitUntil(() => m_CardDrawQueueData.Count == 0);
		m_IsStoppingAction = false;
		m_IsWaitingActionResolve = false;
		m_PlayTableGame.OnPlayEffectTriggerEnded(m_IsLastActionResolveSuccess);
	}

	private void HighlightValidElementAreaTargetSelection()
	{
		for (int i = 0; i < m_PlayTableGame.GetValidElementAreaIndex(isPlayer: true).Count; i++)
		{
			m_PlayCardSetUI.ShowElementAreaSelectionGlow(m_PlayTableGame.GetValidElementAreaIndex(isPlayer: true)[i], isVisible: true);
		}
		for (int j = 0; j < m_PlayTableGame.GetValidElementAreaIndex(isPlayer: false).Count; j++)
		{
			m_PlayTableGame.m_PlayCardSetEnemy.m_PlayCardSetUI.ShowElementAreaSelectionGlow(m_PlayTableGame.GetValidElementAreaIndex(isPlayer: false)[j], isVisible: true);
		}
	}

	public void HideAllElementAreaGlow()
	{
		for (int i = 0; i < m_ElementAreaCardList.Count; i++)
		{
			m_PlayCardSetUI.ShowElementAreaSelectionGlow(i, isVisible: false);
			m_PlayCardSetUI.ShowElementAreaSelectionConfirmedGlow(i, isVisible: false);
		}
	}

	public void ResolveElementAreaSelectAction(int elementAreaIndex, ECardDrawQueueType queueType, ECardRemoveType cardRemoveType)
	{
		if (m_ElementAreaCardList[elementAreaIndex] != null && m_ElementAreaCardList[elementAreaIndex].cardList.Count > 0)
		{
			List<InteractableCard3d> list = RemoveFromElementArea(elementAreaIndex, cardRemoveType);
			for (int i = 0; i < list.Count; i++)
			{
				QueueCardPlacement(list[i], queueType, 0.1f);
			}
		}
	}

	public bool CanActionResolve()
	{
		if (m_ResolveActionSelectedCardList.Count < m_ResolveActionSelectCardAmountTarget)
		{
			return !m_ResolveActionMustFufillCount;
		}
		return true;
	}

	public void ConfirmActionResolve()
	{
		m_IsConfirmedActionResolve = true;
	}

	public bool IsAllElementAreaEmpty()
	{
		for (int i = 0; i < m_ElementAreaCardList.Count; i++)
		{
			if (m_ElementAreaCardList[i] != null && m_ElementAreaCardList[i].cardList.Count > 0)
			{
				return false;
			}
		}
		return true;
	}

	public void ConfirmSelectElementArea()
	{
		m_IsConfirmedActionResolve = true;
	}

	public void StartDragCardOnHand(int index)
	{
		if (!m_IsWaitingActionResolve && m_PlayCardSetUI.m_CanSlide && !m_IsAIControlled && !m_CurrentDraggingCard)
		{
			if ((bool)m_CurrentSelectedCard)
			{
				int index2 = m_HoldCard3dList.IndexOf(m_CurrentSelectedCard);
				m_PlayCardSetUI.m_PlayCardBtnGrpList[index2].m_Anim.Play("PlayCardBtnOnClickExitHide");
				m_CurrentSelectedCard = null;
			}
			PlayDrawCardSound();
			m_CurrentDraggingCard = RemoveFromHoldCard(index);
			if ((bool)m_CurrentDraggingCard)
			{
				m_CurrentDragCardMonsterData = InventoryBase.GetMonsterData(m_CurrentDraggingCard.m_Card3dUI.m_CardUI.GetCardData().monsterType);
				m_CurrentDraggingCard.LerpToTransform(m_PlayCardSetUI.m_FollowMouseGrp, m_PlayCardSetUI.m_FollowMouseGrp, 7f);
				m_CurrentHoverElementAreaIndex = -1;
				m_CurrentDraggingCard.SetPlayAnimAfterTime("CardOnStartDrag");
				m_PlayCardSetUI.m_PlayCardBtnGrpList[index].m_Anim.Stop();
				m_PlayCardSetUI.m_PlayCardBtnGrpList[index].m_CardParentGrp.transform.localPosition = Vector3.zero;
				m_CurrentDraggingCard.transform.position = m_PlayCardSetUI.m_FollowMouseGrp.transform.position;
			}
			if (CanTakeAction())
			{
				EvaluateElementAreaSelectionGlowUI(m_CurrentDraggingCard);
			}
		}
	}

	public void ReleaseDraggingCard(bool forceBackToHand = false)
	{
		if (!CanTakeAction())
		{
			forceBackToHand = true;
		}
		if (!m_CurrentDraggingCard)
		{
			return;
		}
		m_CurrentDraggingCard.SetPlayAnimAfterTime("CardIdle");
		bool flag = false;
		if (!forceBackToHand)
		{
			flag = EvaluatePlaceCardOnElementArea(m_CurrentDraggingCard);
		}
		if (flag)
		{
			QueueCardPlacement(m_CurrentDraggingCard, ECardDrawQueueType.ToCenterShow, 0.1f);
			QueueCardPlacement(m_CurrentDraggingCard, ECardDrawQueueType.RemoveFromCenterShow, 0.01f);
			QueueCardPlacement(m_CurrentDraggingCard, ECardDrawQueueType.ToElementArea, 0.05f, m_CurrentHoverElementAreaIndex);
		}
		else
		{
			int num = 0;
			float num2 = 1000f;
			Vector3 position = m_PlayCardSetUI.m_FollowMouseGrp.transform.position;
			Vector3 zero = Vector3.zero;
			position.y = 0f;
			for (int i = 0; i < m_HoldCard3dList.Count; i++)
			{
				zero = m_HoldCard3dList[i].transform.position;
				zero.y = 0f;
				float magnitude = (zero - position).magnitude;
				if (magnitude < num2)
				{
					num2 = magnitude;
					num = i;
				}
			}
			if (m_HoldCard3dList.Count > 0)
			{
				m_LeftRightCardCheckerA.transform.position = m_HoldCard3dList[num].transform.position;
				m_LeftRightCardCheckerB.transform.position = m_PlayCardSetUI.m_FollowMouseGrp.transform.position;
				if (m_LeftRightCardCheckerB.localPosition.x >= m_LeftRightCardCheckerA.localPosition.x)
				{
					num++;
				}
			}
			AddToHoldCard(m_CurrentDraggingCard, num);
		}
		m_CurrentDraggingCard = null;
		m_CurrentDragCardMonsterData = null;
		EvaluateElementAreaSelectionGlowUI(null);
		m_PlayCardSetUI.SetIgnoreCtrlBtnSelection_PlaceCard(isIgnore: false);
		m_PlayTableGame.m_PlayCardElementDamageDisplay.HideUI();
	}

	private List<int> GetValidElementAreaIndexList(InteractableCard3d placeCard, bool canReplaceWithBasic = true)
	{
		List<int> list = new List<int>();
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			num = i;
			if (num < 0 || num >= 4)
			{
				continue;
			}
			bool flag = false;
			bool flag2 = false;
			if (((m_CurrentDragCardMonsterData.PreviousEvolution == EMonsterType.None) & canReplaceWithBasic) && !m_IsNewSummonList[num])
			{
				flag = false;
				flag2 = true;
			}
			if (!m_IsUnableToEvolve && !flag2 && m_ElementAreaCardList[num] != null && m_ElementAreaCardList[num].cardList.Count > 0 && (!m_IsNewSummonList[num] || m_CanQuickEvolveList[num]))
			{
				InteractableCard3d interactableCard3d = m_ElementAreaCardList[num].cardList[m_ElementAreaCardList[num].cardList.Count - 1];
				if (m_CurrentDragCardMonsterData.PreviousEvolution == interactableCard3d.m_Card3dUI.m_CardUI.GetCardData().monsterType)
				{
					flag = true;
					flag2 = true;
				}
			}
			if (flag2)
			{
				if (flag)
				{
					list.Add(num);
				}
				else
				{
					list.Add(num);
				}
			}
		}
		return list;
	}

	private bool EvaluatePlaceCardOnElementArea(InteractableCard3d placeCard, bool canReplaceWithBasic = true)
	{
		bool result = false;
		if (m_CurrentHoverElementAreaIndex >= 0 && m_CurrentHoverElementAreaIndex < 4)
		{
			bool flag = false;
			bool flag2 = false;
			if (((m_CurrentDragCardMonsterData.PreviousEvolution == EMonsterType.None) & canReplaceWithBasic) && !m_IsNewSummonList[m_CurrentHoverElementAreaIndex])
			{
				flag = false;
				flag2 = true;
			}
			if (!m_IsUnableToEvolve && !flag2 && m_ElementAreaCardList[m_CurrentHoverElementAreaIndex] != null && m_ElementAreaCardList[m_CurrentHoverElementAreaIndex].cardList.Count > 0 && (!m_IsNewSummonList[m_CurrentHoverElementAreaIndex] || m_CanQuickEvolveList[m_CurrentHoverElementAreaIndex]))
			{
				InteractableCard3d interactableCard3d = m_ElementAreaCardList[m_CurrentHoverElementAreaIndex].cardList[m_ElementAreaCardList[m_CurrentHoverElementAreaIndex].cardList.Count - 1];
				if (m_CurrentDragCardMonsterData.PreviousEvolution == interactableCard3d.m_Card3dUI.m_CardUI.GetCardData().monsterType)
				{
					flag = true;
					flag2 = true;
				}
			}
			if (flag2)
			{
				if (flag)
				{
					result = true;
				}
				else
				{
					if (m_ElementAreaCardList[m_CurrentHoverElementAreaIndex] != null && m_ElementAreaCardList[m_CurrentHoverElementAreaIndex].cardList.Count > 0)
					{
						List<InteractableCard3d> list = RemoveFromElementArea(m_CurrentHoverElementAreaIndex, ECardRemoveType.All);
						for (int i = 0; i < list.Count; i++)
						{
							list[i].SetUpDownMotionToLerp(isLocal: false, 0.5f);
							QueueCardPlacement(list[i], ECardDrawQueueType.ToDiscard, 0.1f);
						}
					}
					result = true;
				}
			}
		}
		return result;
	}

	public void SelectCardOnHand(int index)
	{
		if (m_IsAIControlled)
		{
			return;
		}
		if (m_IsWaitingActionResolve)
		{
			InteractableCard3d interactableCard3d = null;
			if (m_HoldCard3dList.Count > index)
			{
				interactableCard3d = m_HoldCard3dList[index];
			}
			if (!interactableCard3d)
			{
				return;
			}
			if (m_ResolveActionSelectedCardList.Contains(interactableCard3d))
			{
				if (m_ActionResolveMonsterTypeNoRepeatCheckList.Count > 0)
				{
					EMonsterType monsterType = interactableCard3d.m_Card3dUI.m_CardUI.GetCardData().monsterType;
					if (m_ActionResolveMonsterTypeSelectedList.Contains(monsterType))
					{
						m_ActionResolveMonsterTypeSelectedList.Remove(monsterType);
					}
				}
				m_PlayCardSetUI.m_PlayCardBtnGrpList[index].m_Anim.Play("PlayCardBtnOnClickExitHide");
				m_ResolveActionSelectedCardList.Remove(interactableCard3d);
				SoundManager.PlayAudio("PlayCard_SelectCard", 0.25f);
			}
			else if (m_ResolveActionSelectedCardList.Count < m_ResolveActionSelectCardAmountTarget && m_ResolveActionValidCardList.Contains(interactableCard3d))
			{
				if (m_ActionResolveMonsterTypeNoRepeatCheckList.Count > 0)
				{
					EMonsterType monsterType2 = interactableCard3d.m_Card3dUI.m_CardUI.GetCardData().monsterType;
					if (m_ActionResolveMonsterTypeNoRepeatCheckList.Contains(monsterType2) && !m_ActionResolveMonsterTypeSelectedList.Contains(monsterType2))
					{
						m_ActionResolveMonsterTypeSelectedList.Add(monsterType2);
						m_PlayCardSetUI.m_PlayCardBtnGrpList[index].m_Anim.Play("PlayCardBtnOnClickStartReveal");
						m_ResolveActionSelectedCardList.Add(interactableCard3d);
						SoundManager.PlayAudio("PlayCard_SelectCard", 0.25f);
					}
				}
				else
				{
					m_PlayCardSetUI.m_PlayCardBtnGrpList[index].m_Anim.Play("PlayCardBtnOnClickStartReveal");
					m_ResolveActionSelectedCardList.Add(interactableCard3d);
					SoundManager.PlayAudio("PlayCard_SelectCard", 0.25f);
				}
			}
			m_PlayTableGame.m_PlayCardSetUIScreen_ActionResolve.UpdateActionResolveReadiness(CanActionResolve());
		}
		else
		{
			if (!CanTakeAction())
			{
				return;
			}
			InteractableCard3d interactableCard3d2 = null;
			if (m_HoldCard3dList.Count > index)
			{
				interactableCard3d2 = m_HoldCard3dList[index];
			}
			if (m_CurrentSelectedCard == interactableCard3d2)
			{
				m_CurrentSelectedCard = null;
				m_PlayCardSetUI.m_PlayCardBtnGrpList[index].m_Anim.Play("PlayCardBtnOnClickExitHide");
				m_PlayCardSetUI.SetIgnoreCtrlBtnSelection_PlaceCard(isIgnore: false);
				SoundManager.PlayAudio("PlayCard_SelectCard", 0.25f);
			}
			else
			{
				if ((bool)m_CurrentSelectedCard)
				{
					int index2 = m_HoldCard3dList.IndexOf(m_CurrentSelectedCard);
					m_PlayCardSetUI.m_PlayCardBtnGrpList[index2].m_Anim.Play("PlayCardBtnOnClickExitHide");
					SoundManager.PlayAudio("PlayCard_SelectCard", 0.25f);
				}
				m_CurrentSelectedCard = interactableCard3d2;
				m_PlayCardSetUI.m_PlayCardBtnGrpList[index].m_Anim.Play("PlayCardBtnOnClickStartReveal");
				SoundManager.PlayAudio("PlayCard_SelectCard", 0.25f);
			}
			if ((bool)m_CurrentSelectedCard)
			{
				m_CurrentDragCardMonsterData = InventoryBase.GetMonsterData(m_CurrentSelectedCard.m_Card3dUI.m_CardUI.GetCardData().monsterType);
				m_PlayCardSetUI.SetIgnoreCtrlBtnSelection_PlaceCard(isIgnore: true);
			}
			m_CurrentHoverElementAreaIndex = -1;
			EvaluateElementAreaSelectionGlowUI(m_CurrentSelectedCard);
		}
	}

	public void DeselectCardOnHand()
	{
		if (CanTakeAction() && (bool)m_CurrentSelectedCard)
		{
			int index = m_HoldCard3dList.IndexOf(m_CurrentSelectedCard);
			m_PlayCardSetUI.m_PlayCardBtnGrpList[index].m_Anim.Play("PlayCardBtnOnClickExitHide");
			m_CurrentSelectedCard = null;
			EvaluateElementAreaSelectionGlowUI(null);
			m_PlayCardSetUI.SetIgnoreCtrlBtnSelection_PlaceCard(isIgnore: false);
			m_PlayTableGame.m_PlayCardElementDamageDisplay.HideUI();
		}
	}

	public void OnPressEmptyArea()
	{
		if (m_PlayTableGame.IsWaitingSelectElementArea())
		{
			HideAllElementAreaGlow();
			m_PlayTableGame.m_PlayCardSetEnemy.HideAllElementAreaGlow();
			HighlightValidElementAreaTargetSelection();
			m_PlayTableGame.SetSelectedPlayerElementAreaIndex(-1);
			m_PlayTableGame.SetSelectedEnemyElementAreaIndex(-1);
		}
		else
		{
			DeselectCardOnHand();
		}
	}

	public void OnEnterPlayCardButtonArea(int index)
	{
		if (m_HoldCard3dList.Count > index && !m_CurrentDraggingCard)
		{
			InteractableCard3d interactableCard3d = null;
			if (m_HoldCard3dList.Count > index)
			{
				interactableCard3d = m_HoldCard3dList[index];
				interactableCard3d.SetPlayAnimAfterTime("CardOnHoverEnterReveal");
				m_CurrentHoverOverCard = interactableCard3d;
			}
		}
	}

	public void OnExitPlayCardButtonArea(int index)
	{
		if (m_HoldCard3dList.Count > index && !m_CurrentDraggingCard && (bool)m_CurrentHoverOverCard)
		{
			m_CurrentHoverOverCard = null;
			if (m_HoldCard3dList.Count > index)
			{
				m_HoldCard3dList[index].SetPlayAnimAfterTime("CardOnHoverExitHide");
			}
		}
	}

	public void OnEnterElementButtonArea(int index, bool isPlayer)
	{
		m_IsUpdateHoverElementArea = true;
		m_UpdateHoverElementAreaIndex = index;
		if (m_ElementAreaCardList[index] != null && m_ElementAreaCardList[index].cardList.Count > 0)
		{
			m_CurrentHoverOverCard = m_ElementAreaCardList[index].cardList[m_ElementAreaCardList[index].cardList.Count - 1];
		}
		if (m_IsPlayer)
		{
			if (!m_IsAIControlled)
			{
				m_CurrentHoverElementAreaIndex = index;
			}
			if ((bool)m_CurrentSelectedCard)
			{
				m_PlayTableGame.m_PlayCardElementDamageDisplay.ShowElementPower(index, GetAtkPowerOnElement(m_CurrentDragCardMonsterData, index), GetBoostElementAtkPowerAmount(index), m_CurrentSelectedCard.m_Card3dUI.m_BtmLayerParentGrp);
			}
			else if ((bool)m_CurrentDraggingCard)
			{
				m_PlayTableGame.m_PlayCardElementDamageDisplay.ShowElementPower(index, GetAtkPowerOnElement(m_CurrentDragCardMonsterData, index), GetBoostElementAtkPowerAmount(index), m_CurrentDraggingCard.m_Card3dUI.m_BtmLayerParentGrp);
			}
			else if ((bool)m_CurrentHoverOverCard)
			{
				m_PlayTableGame.m_PlayCardElementDamageDisplay.ShowElementPower(index, GetAtkPowerList()[index], GetBoostElementAtkPowerAmount(index), m_CurrentHoverOverCard.m_Card3dUI.m_BtmLayerParentGrp);
			}
		}
	}

	public void OnEnterEnemyElementButtonArea(int index)
	{
		if (!m_CurrentSelectedCard && !m_CurrentDraggingCard && (bool)GetEnemyCurrentHoverOverCard())
		{
			m_PlayTableGame.m_PlayCardElementDamageDisplay.ShowElementPower(index, m_PlayTableGame.m_PlayCardSetEnemy.GetAtkPowerList()[index], m_PlayTableGame.m_PlayCardSetEnemy.GetBoostElementAtkPowerAmount(index), GetEnemyCurrentHoverOverCard().m_Card3dUI.m_BtmLayerParentGrp, isEnemy: true);
		}
	}

	public void OnExitElementButtonArea(int index, bool isPlayer)
	{
		m_IsUpdateHoverElementArea = false;
		m_UpdateHoverElementAreaIndex = -1;
		if (!m_IsPlayer)
		{
			m_CurrentHoverOverCard = null;
			return;
		}
		if (!m_IsAIControlled)
		{
			m_CurrentHoverElementAreaIndex = -1;
		}
		m_CurrentHoverOverCard = null;
		m_PlayTableGame.m_PlayCardElementDamageDisplay.HideUI();
	}

	public void OnExitEnemyElementButtonArea(int index)
	{
		m_PlayTableGame.m_PlayCardElementDamageDisplay.HideUI();
	}

	public void OnClickElementButtonArea(int index)
	{
		if (!m_PlayTableGame.IsPlayTableGameMode())
		{
			return;
		}
		if (m_PlayTableGame.IsWaitingSelectElementArea())
		{
			if ((!m_IsPlayer || !m_PlayTableGame.CanSelectPlayerElementArea()) && (m_IsPlayer || !m_PlayTableGame.CanSelectEnemyElementArea()))
			{
				return;
			}
			bool flag = false;
			flag = ((!m_IsPlayer) ? m_PlayTableGame.GetValidElementAreaIndex(isPlayer: false).Contains(index) : m_PlayTableGame.GetValidElementAreaIndex(isPlayer: true).Contains(index));
			if ((m_ElementAreaCardList[index] != null && m_ElementAreaCardList[index].cardList.Count > 0) & flag)
			{
				HideAllElementAreaGlow();
				m_PlayTableGame.m_PlayCardSetEnemy.HideAllElementAreaGlow();
				if (m_IsPlayer)
				{
					m_PlayTableGame.SetSelectedPlayerElementAreaIndex(index);
					m_PlayCardSetUI.ShowElementAreaSelectionConfirmedGlow(index, isVisible: true);
				}
				else
				{
					m_PlayTableGame.SetSelectedEnemyElementAreaIndex(index);
					m_PlayCardSetUI.ShowElementAreaSelectionConfirmedGlow(index, isVisible: true);
				}
			}
			else
			{
				Debug.Log("invalid element area selection");
			}
		}
		else if (m_IsPlayer && CanTakeAction() && (bool)m_CurrentSelectedCard && !m_IsAIControlled)
		{
			m_CurrentHoverElementAreaIndex = index;
			if (EvaluatePlaceCardOnElementArea(m_CurrentSelectedCard))
			{
				int index2 = m_HoldCard3dList.IndexOf(m_CurrentSelectedCard);
				m_PlayCardSetUI.m_PlayCardBtnGrpList[index2].m_Anim.Play("PlayCardBtnOnClickExitHide");
				m_CurrentSelectedCard = null;
				InteractableCard3d card3d = RemoveFromHoldCard(index2);
				QueueCardPlacement(card3d, ECardDrawQueueType.ToCenterShow, 0.1f);
				QueueCardPlacement(card3d, ECardDrawQueueType.RemoveFromCenterShow, 0.01f);
				QueueCardPlacement(card3d, ECardDrawQueueType.ToElementArea, 0.35f, m_CurrentHoverElementAreaIndex);
				EvaluateElementAreaSelectionGlowUI(null);
				m_PlayCardSetUI.SetIgnoreCtrlBtnSelection_PlaceCard(isIgnore: false);
				m_PlayTableGame.m_PlayCardElementDamageDisplay.HideUI();
			}
		}
		else if (m_IsPlayer)
		{
			DisplayCardInfo();
		}
		else
		{
			m_PlayTableGame.m_PlayCardSetPlayer.DisplayCardInfo();
		}
	}

	private void EvaluateElementAreaSelectionGlowUI(InteractableCard3d card, bool canReplaceWithBasic = true)
	{
		List<int> list = new List<int>();
		if ((bool)card)
		{
			list = GetValidElementAreaIndexList(card, canReplaceWithBasic);
		}
		for (int i = 0; i < 4; i++)
		{
			m_PlayCardSetUI.ShowElementAreaSelectionGlow(i, list.Contains(i));
		}
	}

	public void OnEnterDiscardButtonArea(bool isPlayer)
	{
		m_IsUpdateHoverDiscardArea = true;
		if (m_DiscardCard3dList.Count > 0)
		{
			m_CurrentHoverOverCard = m_DiscardCard3dList[0];
		}
	}

	public void OnExitDiscardButtonArea(bool isPlayer)
	{
		m_IsUpdateHoverDiscardArea = false;
		m_CurrentHoverOverCard = null;
	}

	public void OnClickDiscardButtonArea()
	{
		if (m_PlayTableGame.IsPlayTableGameMode())
		{
			ShowDiscardPileList(isPlayer: true);
		}
	}

	public void OnPressEndTurn()
	{
		if (!CanTakeAction())
		{
			return;
		}
		if (m_IsPlayer && !m_IsAIControlled)
		{
			if ((bool)m_CurrentSelectedCard)
			{
				DeselectCardOnHand();
			}
			if ((bool)m_CurrentDraggingCard)
			{
				ReleaseDraggingCard(forceBackToHand: true);
			}
		}
		m_PlayTableGame.SwitchTurn();
		m_PlayTableGame.m_PlayCardElementDamageDisplay.HideUI();
	}

	public void DisplayCardInfo()
	{
		if (m_PlayTableGame.IsPlayTableGameMode())
		{
			if ((bool)m_CurrentDraggingCard)
			{
				ReleaseDraggingCard(forceBackToHand: true);
			}
			if ((bool)m_CurrentHoverOverSearchCardUI)
			{
				m_PlayTableGame.OpenScreenDisplayCardInfo(m_CurrentHoverOverSearchCardUI.m_CardUI.GetCardData(), m_CurrentHoverOverSearchCardUI.transform.position, isScreenSpacePos: true);
			}
			else if ((bool)m_CurrentHoverOverCard)
			{
				m_PlayTableGame.OpenScreenDisplayCardInfo(m_CurrentHoverOverCard.m_Card3dUI.m_CardUI.GetCardData(), m_CurrentHoverOverCard.transform.position);
			}
			else if ((bool)GetEnemyCurrentHoverOverCard())
			{
				m_PlayTableGame.OpenScreenDisplayCardInfo(GetEnemyCurrentHoverOverCard().m_Card3dUI.m_CardUI.GetCardData(), GetEnemyCurrentHoverOverCard().transform.position);
			}
			else
			{
				Debug.Log("DisplayCardInfo null ");
			}
		}
	}

	public void OnHoverEnterCardUI(PlayCardSearchSelectionCardUI cardUI)
	{
		m_CurrentHoverOverSearchCardUI = cardUI;
	}

	public void OnHoverExitCardUI()
	{
		m_CurrentHoverOverSearchCardUI = null;
	}

	public void ShowDiscardPileList(bool isPlayer)
	{
		List<CardData> list = new List<CardData>();
		if (isPlayer)
		{
			for (int i = 0; i < m_DiscardCard3dList.Count; i++)
			{
				list.Add(m_DiscardCard3dList[i].m_Card3dUI.m_CardUI.GetCardData());
			}
		}
		else
		{
			for (int j = 0; j < GetEnemyDiscardCardList().Count; j++)
			{
				list.Add(GetEnemyDiscardCardList()[j].m_Card3dUI.m_CardUI.GetCardData());
			}
		}
		if (list.Count > 0)
		{
			m_PlayTableGame.OpenScreenDiscardPileList(list, 0, EActionResolveCardCondition.NoValid);
			m_PlayCardSetUI.m_CanSlide = false;
			m_PreviousWaitingActionResolve = m_IsWaitingActionResolve;
			m_IsWaitingActionResolve = true;
			m_IsStoppingAction = true;
		}
	}

	public void OnCloseDiscardPileScreen()
	{
		m_IsWaitingActionResolve = m_PreviousWaitingActionResolve;
		m_IsStoppingAction = false;
		m_PlayCardSetUI.m_CanSlide = true;
	}

	private void EvaluateHoldCardPos()
	{
		for (int i = 0; i < m_HoldCardPosList.Count; i++)
		{
			m_HoldCardPosList[i].gameObject.SetActive(value: false);
			m_HoldCardPosList[i].SetParent(m_HoldCardPosParent.transform, true);
		}
		for (int j = 0; j < m_PlayCardSetUI.m_PlayCardBtnGrpList.Count && m_PlayCardSetUI.m_PlayCardBtnGrpList[j].gameObject.activeSelf; j++)
		{
			m_HoldCardPosList[j].SetParent(m_PlayCardSetUI.m_PlayCardBtnGrpList[j].m_CardParentGrp.transform, true);
			m_HoldCardPosList[j].transform.position = m_PlayCardSetUI.m_PlayCardBtnGrpList[j].m_CardParentGrp.transform.position;
			m_HoldCardPosList[j].transform.rotation = m_PlayCardSetUI.m_PlayCardBtnGrpList[j].m_CardParentGrp.transform.rotation;
			m_HoldCardPosList[j].gameObject.SetActive(value: true);
		}
		for (int k = 0; k < m_HoldCard3dList.Count; k++)
		{
			m_HoldCard3dList[k].StopLerpToTransform();
			m_HoldCard3dList[k].LerpToTransform(m_HoldCardPosList[k], m_HoldCardPosList[k], 4f);
		}
	}

	private void AddToDeckTop(InteractableCard3d card3d)
	{
		m_TopDeckCard3dList.Insert(0, card3d);
		m_DeckCardDataList.Insert(0, card3d.m_Card3dUI.m_CardUI.GetCardData());
		card3d.LerpToTransform(m_DeckPosList[m_DeckCardDataList.Count - 1], m_DeckPosList[m_DeckCardDataList.Count - 1], 5f);
		card3d.SetFinishLerpPlayAnim("CardSettleBounce");
		card3d.m_Card3dUI.SetAlwaysCulling(alwaysCulling: true);
		if (m_TopDeckCard3dList.Count > m_DeckShowCardTopDisplayLimit)
		{
			m_TopDeckCard3dList[m_TopDeckCard3dList.Count - 1].OnDestroyed();
			m_TopDeckCard3dList.RemoveAt(m_TopDeckCard3dList.Count - 1);
		}
		if (m_BottomDeckCard3dList.Count < m_DeckShowCardBtmDisplayLimit && m_DeckCardDataList.Count > m_DeckShowCardBtmDisplayLimit - 1 + m_TopDeckCard3dList.Count)
		{
			int count = m_BottomDeckCard3dList.Count;
			if (count >= 0)
			{
				InteractableCard3d newCard3d = GetNewCard3d(m_DeckCardDataList[m_DeckCardDataList.Count - count - 1]);
				newCard3d.transform.SetParent(m_DeckPosList[count].transform, true);
				newCard3d.transform.position = m_DeckPosList[count].position;
				newCard3d.transform.rotation = m_DeckPosList[count].rotation;
				newCard3d.transform.localScale = m_DeckPosList[count].localScale;
				newCard3d.m_Card3dUI.SetAlwaysCulling(alwaysCulling: true);
				m_BottomDeckCard3dList.Add(newCard3d);
			}
		}
		EvaluateMiddleDeckCulling();
	}

	private void AddToDeckBottom(InteractableCard3d card3d)
	{
		for (int i = 0; i < m_TopDeckCard3dList.Count; i++)
		{
			m_TopDeckCard3dList[i].LerpToTransform(m_DeckPosList[m_DeckCardDataList.Count - i - 1 + 1], m_DeckPosList[m_DeckCardDataList.Count - i - 1 + 1], 10f);
		}
		for (int j = 0; j < m_BottomDeckCard3dList.Count; j++)
		{
			m_BottomDeckCard3dList[j].LerpToTransform(m_DeckPosList[j + 1], m_DeckPosList[j + 1], 10f);
		}
		card3d.LerpToTransform(m_DeckPosList[0], m_DeckPosList[0], 5f);
		card3d.SetFinishLerpPlayAnim("CardSettleBounce");
		m_DeckCardDataList.Add(card3d.m_Card3dUI.m_CardUI.GetCardData());
		if (m_DeckCardDataList.Count < m_DeckShowCardTopDisplayLimit)
		{
			m_TopDeckCard3dList.Add(card3d);
		}
		else
		{
			m_BottomDeckCard3dList.Insert(0, card3d);
		}
		if (m_TopDeckCard3dList.Count > m_DeckShowCardTopDisplayLimit)
		{
			m_TopDeckCard3dList[m_TopDeckCard3dList.Count - 1].OnDestroyed();
			m_TopDeckCard3dList.RemoveAt(m_TopDeckCard3dList.Count - 1);
		}
		if (m_BottomDeckCard3dList.Count > m_DeckShowCardBtmDisplayLimit)
		{
			m_BottomDeckCard3dList[m_BottomDeckCard3dList.Count - 1].OnDestroyed();
			m_BottomDeckCard3dList.RemoveAt(m_BottomDeckCard3dList.Count - 1);
		}
		EvaluateMiddleDeckCulling();
	}

	private InteractableCard3d RemoveFromDeckTop()
	{
		InteractableCard3d interactableCard3d = null;
		if (m_TopDeckCard3dList.Count > 0)
		{
			interactableCard3d = m_TopDeckCard3dList[0];
			interactableCard3d.m_Card3dUI.SetAlwaysCulling(alwaysCulling: false);
			m_TopDeckCard3dList.RemoveAt(0);
			m_DeckCardDataList.RemoveAt(0);
			if (m_TopDeckCard3dList.Count < m_DeckShowCardTopDisplayLimit && m_DeckCardDataList.Count > m_TopDeckCard3dList.Count + m_BottomDeckCard3dList.Count)
			{
				int num = m_DeckCardDataList.Count - m_DeckMaxCard;
				if (num < 0)
				{
					num = 0;
				}
				int num2 = m_DeckMaxCard + num;
				int num3 = num2 - m_DeckCardDataList.Count + m_TopDeckCard3dList.Count;
				if (num3 >= 0)
				{
					InteractableCard3d newCard3d = GetNewCard3d(m_DeckCardDataList[m_TopDeckCard3dList.Count]);
					newCard3d.m_Card3dUI.SetAlwaysCulling(alwaysCulling: true);
					newCard3d.transform.SetParent(m_DeckPosList[num2 - num3 - 1].transform, true);
					newCard3d.transform.position = m_DeckPosList[num2 - num3 - 1].position;
					newCard3d.transform.rotation = m_DeckPosList[num2 - num3 - 1].rotation;
					newCard3d.transform.localScale = m_DeckPosList[num2 - num3 - 1].localScale;
					m_TopDeckCard3dList.Add(newCard3d);
				}
			}
			EvaluateMiddleDeckCulling();
		}
		else if (m_BottomDeckCard3dList.Count > 0)
		{
			interactableCard3d = m_BottomDeckCard3dList[m_BottomDeckCard3dList.Count - 1];
			interactableCard3d.m_Card3dUI.SetAlwaysCulling(alwaysCulling: false);
			m_BottomDeckCard3dList.RemoveAt(m_BottomDeckCard3dList.Count - 1);
			m_DeckCardDataList.RemoveAt(0);
			EvaluateMiddleDeckCulling();
		}
		return interactableCard3d;
	}

	private InteractableCard3d RemoveFromDeckBottom()
	{
		InteractableCard3d interactableCard3d = null;
		if (m_DeckCardDataList.Count > m_TopDeckCard3dList.Count)
		{
			for (int i = 0; i < m_TopDeckCard3dList.Count; i++)
			{
				m_TopDeckCard3dList[i].LerpToTransform(m_DeckPosList[m_DeckCardDataList.Count - i - 1 - 1], m_DeckPosList[m_DeckCardDataList.Count - i - 1 - 1], 10f);
			}
		}
		if (m_BottomDeckCard3dList.Count > 0)
		{
			interactableCard3d = m_BottomDeckCard3dList[0];
			interactableCard3d.m_Card3dUI.SetAlwaysCulling(alwaysCulling: false);
			m_BottomDeckCard3dList.RemoveAt(0);
			m_DeckCardDataList.RemoveAt(m_DeckCardDataList.Count - 1);
			if (m_BottomDeckCard3dList.Count < m_DeckShowCardBtmDisplayLimit && m_DeckCardDataList.Count > m_BottomDeckCard3dList.Count + m_TopDeckCard3dList.Count)
			{
				int num = m_BottomDeckCard3dList.Count - 1;
				if (num >= 0)
				{
					InteractableCard3d newCard3d = GetNewCard3d(m_DeckCardDataList[m_DeckCardDataList.Count - m_DeckShowCardBtmDisplayLimit - 1]);
					newCard3d.transform.SetParent(m_DeckPosList[num].transform, true);
					newCard3d.transform.position = m_DeckPosList[num].position;
					newCard3d.transform.rotation = m_DeckPosList[num].rotation;
					newCard3d.transform.localScale = m_DeckPosList[num].localScale;
					newCard3d.m_Card3dUI.SetAlwaysCulling(alwaysCulling: true);
					m_BottomDeckCard3dList.Add(newCard3d);
				}
			}
			EvaluateMiddleDeckCulling();
		}
		else if (m_TopDeckCard3dList.Count > 0)
		{
			interactableCard3d = m_TopDeckCard3dList[m_TopDeckCard3dList.Count - 1];
			interactableCard3d.m_Card3dUI.SetAlwaysCulling(alwaysCulling: false);
			m_TopDeckCard3dList.RemoveAt(m_TopDeckCard3dList.Count - 1);
			m_DeckCardDataList.RemoveAt(m_DeckCardDataList.Count - 1);
			for (int j = 0; j < m_TopDeckCard3dList.Count; j++)
			{
				m_TopDeckCard3dList[j].LerpToTransform(m_DeckPosList[m_TopDeckCard3dList.Count - j - 1], m_DeckPosList[m_TopDeckCard3dList.Count - j - 1], 10f);
			}
			EvaluateMiddleDeckCulling();
		}
		for (int k = 0; k < m_BottomDeckCard3dList.Count; k++)
		{
			m_BottomDeckCard3dList[k].LerpToTransform(m_DeckPosList[k], m_DeckPosList[k], 10f);
		}
		return interactableCard3d;
	}

	private void EvaluateMiddleDeckCulling()
	{
		if (m_DeckCardDataList.Count > m_TopDeckCard3dList.Count + m_BottomDeckCard3dList.Count)
		{
			float z = Mathf.Lerp(0f, 1.125f, (float)(m_DeckCardDataList.Count - m_TopDeckCard3dList.Count) / (float)m_DeckMaxCard);
			Vector3 one = Vector3.one;
			one.z = z;
			m_DeckFakeVisual.localScale = one;
			m_DeckFakeVisual.gameObject.SetActive(value: true);
		}
		else
		{
			m_DeckFakeVisual.gameObject.SetActive(value: false);
		}
		m_PlayCardSetUI.SetDeckCountText(m_DeckCardDataList.Count);
	}

	private void AddToDiscardPile(InteractableCard3d card3d)
	{
		if (m_IsUpdateHoverDiscardArea)
		{
			m_CurrentHoverOverCard = card3d;
		}
		card3d.LerpToTransform(m_DiscardPosList[m_DiscardCard3dList.Count], m_DiscardPosList[m_DiscardCard3dList.Count], 5f);
		card3d.SetFinishLerpPlayAnim("CardSettleBounce");
		card3d.m_Card3dUI.SetAlwaysCulling(alwaysCulling: false);
		m_DiscardCard3dList.Insert(0, card3d);
		m_LastTriggerDiscardedCard3dList.Add(card3d);
		EvaluateMiddleDiscardCulling();
		m_CardDiscardedAmountThisTurn++;
		m_CardDiscardedAmountCurrentTrigger++;
	}

	private void AddToCenterShowArea(InteractableCard3d card3d)
	{
		if (!m_IsPlayer)
		{
			card3d.LerpToTransform(m_PlayTableGame.m_PlayCardSetPlayer.m_CenterAreaShowPos, m_PlayTableGame.m_PlayCardSetPlayer.m_CenterAreaShowPos, 5f);
		}
		else
		{
			card3d.LerpToTransform(m_CenterAreaShowPos, m_CenterAreaShowPos, 5f);
		}
		card3d.SetPlayAnimAfterTime("CardSettleBounce", 0.2f);
		m_CenterShowCardList.Add(card3d);
	}

	private void AddToShowBeforeGoDeckBottom(InteractableCard3d card3d)
	{
		card3d.LerpToTransform(m_ShowBeforeGoDeckBottomPos, m_ShowBeforeGoDeckBottomPos, 5f);
		card3d.SetPlayAnimAfterTime("CardSettleBounce", 0.2f);
	}

	private InteractableCard3d RemoveFromCenterShowArea()
	{
		InteractableCard3d result = null;
		if (m_CenterShowCardList.Count > 0)
		{
			result = m_CenterShowCardList[0];
			m_CenterShowCardList.RemoveAt(0);
		}
		return result;
	}

	private void RemoveFromCenterShowAreaSpecificCard(InteractableCard3d card)
	{
		m_CenterShowCardList.Remove(card);
	}

	private InteractableCard3d RemoveFromDiscardPile(int index)
	{
		InteractableCard3d result = null;
		if (m_DiscardCard3dList.Count > index)
		{
			result = m_DiscardCard3dList[index];
			m_DiscardCard3dList.RemoveAt(index);
			RefreshAllDiscardCardPosition(0, 10f);
			EvaluateMiddleDiscardCulling();
		}
		return result;
	}

	private void RefreshAllDiscardCardPosition(int indexOffset = 0, float lerpSpeed = 3f)
	{
		for (int i = 0; i < m_DiscardCard3dList.Count; i++)
		{
			m_DiscardCard3dList[i].LerpToTransform(m_DiscardPosList[m_DiscardCard3dList.Count - i - 1 + indexOffset], m_DiscardPosList[m_DiscardCard3dList.Count - i - 1], lerpSpeed);
		}
	}

	private void EvaluateMiddleDiscardCulling()
	{
		for (int i = 0; i < m_DiscardCard3dList.Count; i++)
		{
			if (i < m_DiscardShowCardTopDisplayLimit)
			{
				m_DiscardCard3dList[i].m_Card3dUI.SetVisibility(isVisible: true);
			}
			else
			{
				m_DiscardCard3dList[i].m_Card3dUI.SetVisibility(isVisible: false);
			}
		}
		if (m_DiscardCard3dList.Count > m_DiscardShowCardTopDisplayLimit)
		{
			float z = Mathf.Lerp(0f, 1.125f, (float)(m_DiscardCard3dList.Count - m_DiscardShowCardTopDisplayLimit) / (float)m_DeckMaxCard);
			Vector3 one = Vector3.one;
			one.z = z;
			m_DiscardFakeVisual.localScale = one;
			m_DiscardFakeVisual.gameObject.SetActive(value: true);
		}
		else
		{
			m_DiscardFakeVisual.gameObject.SetActive(value: false);
		}
		m_PlayCardSetUI.SetDiscardPileCountText(m_DiscardCard3dList.Count);
	}

	private void AddToGuardianArea(InteractableCard3d card3d)
	{
		if (m_GuardianCard3dList.Count < m_MaxGuardianCardCount)
		{
			card3d.LerpToTransform(m_GuardianCardPosList[m_GuardianCard3dList.Count], m_GuardianCardPosList[m_GuardianCard3dList.Count], 5f);
			card3d.SetFinishLerpPlayAnim("CardSettleBounce");
			card3d.m_Card3dUI.SetAlwaysCulling(alwaysCulling: true);
			m_GuardianCard3dList.Insert(0, card3d);
		}
	}

	private InteractableCard3d RemoveFromGuardianArea()
	{
		InteractableCard3d interactableCard3d = null;
		if (m_GuardianCard3dList.Count > 0)
		{
			interactableCard3d = m_GuardianCard3dList[0];
			interactableCard3d.m_Card3dUI.SetAlwaysCulling(alwaysCulling: false);
			m_GuardianCard3dList.RemoveAt(0);
		}
		return interactableCard3d;
	}

	private void AddToElementArea(InteractableCard3d card3d, int areaIndex)
	{
		if (m_ElementAreaCardList[areaIndex].cardList.Count < 4)
		{
			if (m_IsUpdateHoverElementArea && m_UpdateHoverElementAreaIndex == areaIndex)
			{
				m_CurrentHoverOverCard = card3d;
			}
			m_LastAddedElementAreaIndex = areaIndex;
			m_ElementAreaCardList[areaIndex].cardList.Add(card3d);
			m_ElementAreaMonsterDataList[areaIndex] = InventoryBase.GetMonsterData(card3d.m_Card3dUI.m_CardUI.GetCardData().monsterType);
			m_AtkPowerList[areaIndex] = GetAtkPowerOnElement(m_ElementAreaMonsterDataList[areaIndex], areaIndex);
			m_PlayCardSetUI.UpdateElementAttackPower(areaIndex, m_AtkPowerList[areaIndex]);
			m_PlayCardSetUI.UpdateBoostedElementAttackPower(areaIndex, GetTotalBoostAtkPowerAmount(areaIndex));
			int num = m_ElementAreaCardList[areaIndex].cardList.Count - 1;
			if (num == 0)
			{
				m_IsNewSummonList[areaIndex] = true;
				m_CanQuickEvolveList[areaIndex] = false;
			}
			else
			{
				m_CanQuickEvolveList[areaIndex] = false;
				m_EvoVFXList[areaIndex].SetActive(value: false);
				m_EvoVFXList[areaIndex].SetActive(value: true);
				SoundManager.PlayAudio("PlayCard_GeneralSkillCast", 0.15f);
			}
			card3d.LerpToTransform(m_ElementAreaPosList[areaIndex].transformList[num], m_ElementAreaPosList[areaIndex].transformList[num], 7f);
			card3d.SetFinishLerpPlayAnim("CardSettleBounce");
			ResetLastTriggerSearchedAndDiscardedCard();
			if (!m_PlayTableGame.IsNoPlayEffectDebuffTriggered())
			{
				StartCoroutine(DelayShowEffectTriggerScreen(card3d));
			}
		}
	}

	private IEnumerator DelayShowEffectTriggerScreen(InteractableCard3d card3d)
	{
		m_PlayTableGame.SetIsWaitingResponse();
		m_IsStoppingAction = true;
		yield return new WaitForSeconds(0.35f);
		m_PlayTableGame.OpenScreenEffectTriggerCardInfo(card3d.m_Card3dUI.m_CardUI.GetCardData(), card3d.transform.position);
		m_IsStoppingAction = false;
		if (m_PlayTableGame.m_PlayCardSetPlayer.m_IsAIControlled)
		{
			yield return new WaitForSeconds(0.7f);
			m_PlayTableGame.CloseScreenEffectTriggerCardInfo();
		}
	}

	private List<InteractableCard3d> RemoveFromElementArea(int areaIndex, ECardRemoveType removeType)
	{
		List<InteractableCard3d> list = new List<InteractableCard3d>();
		switch (removeType)
		{
		case ECardRemoveType.All:
		{
			for (int i = 0; i < m_ElementAreaCardList[areaIndex].cardList.Count; i++)
			{
				list.Add(m_ElementAreaCardList[areaIndex].cardList[i]);
			}
			m_ElementAreaCardList[areaIndex].cardList.Clear();
			m_ElementAreaMonsterDataList[areaIndex] = null;
			m_BoostCardAtkPowerList[areaIndex] = 0;
			m_PlayCardSetUI.UpdateBoostedElementAttackPower(areaIndex, GetBoostElementAtkPowerAmount(areaIndex));
			break;
		}
		case ECardRemoveType.Top:
		{
			for (int num = m_ElementAreaCardList[areaIndex].cardList.Count - 1; num >= 0; num--)
			{
				if (m_ElementAreaCardList[areaIndex].cardList[num] != null)
				{
					list.Add(m_ElementAreaCardList[areaIndex].cardList[num]);
					m_ElementAreaCardList[areaIndex].cardList.RemoveAt(num);
					break;
				}
			}
			break;
		}
		case ECardRemoveType.Bottom:
			if (m_ElementAreaCardList[areaIndex].cardList.Count > 0 && m_ElementAreaCardList[areaIndex].cardList[0] != null)
			{
				list.Add(m_ElementAreaCardList[areaIndex].cardList[0]);
				m_ElementAreaCardList[areaIndex].cardList.RemoveAt(0);
			}
			break;
		}
		EMonsterType monsterTypeOnElementArea = GetMonsterTypeOnElementArea(areaIndex);
		if (monsterTypeOnElementArea != EMonsterType.None)
		{
			m_ElementAreaMonsterDataList[areaIndex] = InventoryBase.GetMonsterData(monsterTypeOnElementArea);
			m_AtkPowerList[areaIndex] = GetAtkPowerOnElement(m_ElementAreaMonsterDataList[areaIndex], areaIndex);
			m_CanQuickEvolveList[areaIndex] = false;
			m_PlayCardSetUI.UpdateElementAttackPower(areaIndex, m_AtkPowerList[areaIndex]);
		}
		else
		{
			m_ElementAreaMonsterDataList[areaIndex] = null;
			m_AtkPowerList[areaIndex] = 0;
			m_IsNewSummonList[areaIndex] = false;
			m_CanQuickEvolveList[areaIndex] = false;
			m_BoostCardAtkPowerList[areaIndex] = 0;
			m_PlayCardSetUI.UpdateElementAttackPower(areaIndex, m_AtkPowerList[areaIndex]);
			m_PlayCardSetUI.UpdateBoostedElementAttackPower(areaIndex, GetBoostElementAtkPowerAmount(areaIndex));
		}
		if (m_IsUpdateHoverElementArea && m_UpdateHoverElementAreaIndex == areaIndex)
		{
			if (m_ElementAreaCardList[areaIndex].cardList.Count > 0 && m_ElementAreaCardList[areaIndex].cardList[0] != null)
			{
				m_CurrentHoverOverCard = m_ElementAreaCardList[areaIndex].cardList[m_ElementAreaCardList[areaIndex].cardList.Count - 1];
			}
			else
			{
				m_CurrentHoverOverCard = null;
			}
		}
		return list;
	}

	private void AddToHoldCard(InteractableCard3d card3d, int addToIndex)
	{
		if (addToIndex < 0)
		{
			m_HoldCard3dList.Add(card3d);
		}
		else
		{
			m_HoldCard3dList.Insert(addToIndex, card3d);
		}
		if (m_IsAIControlled)
		{
			m_IsAIEvoCheckFirst = true;
			if (m_AIPrioritizeGetMonsterTypeList.Contains(card3d.m_Card3dUI.m_CardUI.GetCardData().monsterType))
			{
				m_AIPrioritizeGetMonsterTypeList.Remove(card3d.m_Card3dUI.m_CardUI.GetCardData().monsterType);
			}
		}
		m_PlayCardSetUI.ActivatePlayCardButton();
		EvaluateHoldCardPos();
		card3d.SetPlayAnimAfterTime("CardSettleGeneric", 0.145f);
		if (m_IsPlayer)
		{
			card3d.m_Card3dUI.SetAlwaysCulling(alwaysCulling: false);
		}
		else
		{
			card3d.m_Card3dUI.SetAlwaysCulling(alwaysCulling: true);
		}
	}

	private InteractableCard3d RemoveFromHoldCard(int index)
	{
		InteractableCard3d interactableCard3d = null;
		if (m_HoldCard3dList.Count > index)
		{
			m_CurrentSelectedCard = null;
			interactableCard3d = m_HoldCard3dList[index];
			m_HoldCard3dList.RemoveAt(index);
			m_PlayCardSetUI.m_PlayCardBtnGrpList[index].m_Anim.Stop();
			m_PlayCardSetUI.m_PlayCardBtnGrpList[index].m_CardParentGrp.transform.localPosition = Vector3.zero;
			if (!m_IsPlayer)
			{
				interactableCard3d.m_Card3dUI.SetAlwaysCulling(alwaysCulling: false);
			}
		}
		m_PlayCardSetUI.DeactivatePlayCardButton();
		EvaluateHoldCardPos();
		return interactableCard3d;
	}

	private InteractableCard3d GetNewCard3d(CardData cardData)
	{
		if (cardData == null)
		{
			cardData = new CardData();
			cardData.monsterType = EMonsterType.PiggyA;
			cardData.borderType = ECardBorderType.Base;
			cardData.expansionType = ECardExpansionType.Tetramon;
		}
		Card3dUIGroup cardUI = CSingleton<Card3dUISpawner>.Instance.GetCardUI();
		InteractableCard3d component = ShelfManager.SpawnInteractableObject(EObjectType.Card3d).GetComponent<InteractableCard3d>();
		cardUI.m_IgnoreCulling = true;
		cardUI.m_CardUI.SetFoilCullListVisibility(isActive: true);
		cardUI.m_CardUI.ResetFarDistanceCull();
		cardUI.m_CardUIAnimGrp.gameObject.SetActive(value: true);
		cardUI.m_CardUI.SetCardUI(cardData);
		cardUI.m_CardUI.SetFoilMaterialListFromSettingData(isWorldView: false);
		cardUI.m_CardUI.SetFoilBlendedMaterialListFromSettingData(isWorldView: false);
		cardUI.transform.position = component.transform.position;
		cardUI.transform.rotation = component.transform.rotation;
		component.SetCardUIFollow(cardUI);
		component.SetEnableCollision(isEnable: false);
		component.transform.position = m_SpawnCardPos.position;
		component.transform.rotation = m_SpawnCardPos.rotation;
		component.transform.SetParent(m_SpawnCardPos, true);
		component.SetTargetLocalScale(Vector3.one * 1.6f);
		component.SetTargetLocalPos(Vector3.zero);
		component.SetTargetRotation(Quaternion.identity);
		cardUI.m_IgnoreCulling = true;
		m_AllCard3dList.Add(component);
		return component;
	}

	public void SetAllCardVisibility(bool isVisible)
	{
		for (int i = 0; i < m_AllCard3dList.Count; i++)
		{
			if ((bool)m_AllCard3dList[i])
			{
				m_AllCard3dList[i].m_Card3dUI.SetAlwaysCulling(alwaysCulling: false);
				m_AllCard3dList[i].m_Card3dUI.SetVisibility(isVisible);
			}
		}
	}

	public void SetIsSideA(bool isSideA)
	{
		m_IsSideA = isSideA;
	}

	private IEnumerator StopAllowAction(float stopDuration)
	{
		m_IsStoppingAction = true;
		yield return new WaitForSeconds(stopDuration);
		m_IsStoppingAction = false;
	}

	public void PlayAttackAnimation(int elementIndex)
	{
		m_PlayCardElemAtkAnimList[elementIndex].Rewind();
		m_PlayCardElemAtkAnimList[elementIndex].Play();
	}

	public void ShowCardGlow(InteractableCard3d card)
	{
		GameObject cardSelectionGlowGrp = m_PlayCardSetUI.GetCardSelectionGlowGrp();
		cardSelectionGlowGrp.transform.SetParent(card.m_Card3dUI.m_BtmLayerParentGrp.transform, true);
		cardSelectionGlowGrp.transform.localPosition = Vector3.zero;
		cardSelectionGlowGrp.transform.localRotation = Quaternion.identity;
		cardSelectionGlowGrp.transform.localScale = Vector3.one;
	}

	public void HideCardGlow(InteractableCard3d card)
	{
		if ((bool)card && card.m_Card3dUI.m_BtmLayerParentGrp.transform.childCount > 0)
		{
			m_PlayCardSetUI.HideCardSelectionGlowGrp(card.m_Card3dUI.m_BtmLayerParentGrp.transform.GetChild(0).gameObject);
		}
	}

	public void HideAllCardGlow()
	{
		m_PlayCardSetUI.HideAllCardSelectionGlowGrp();
	}

	public InteractableCard3d GetCurrentHoverOverCard()
	{
		return m_CurrentHoverOverCard;
	}

	public InteractableCard3d GetEnemyCurrentHoverOverCard()
	{
		return m_PlayTableGame.m_PlayCardSetEnemy.GetCurrentHoverOverCard();
	}

	public List<InteractableCard3d> GetDiscardCardList()
	{
		return m_DiscardCard3dList;
	}

	public List<InteractableCard3d> GetEnemyDiscardCardList()
	{
		return m_PlayTableGame.m_PlayCardSetEnemy.GetDiscardCardList();
	}

	public PlayCardSearchSelectionCardUI GetCurrentHoverOverSearchCardUI()
	{
		return m_CurrentHoverOverSearchCardUI;
	}

	private bool CanTakeAction()
	{
		if (m_IsTurnActive && !m_IsStoppingAction && !m_PlayTableGame.IsWaitingResponse())
		{
			return !m_PlayTableGame.IsTriggeringPlayEffect();
		}
		return false;
	}

	public bool IsFrozen()
	{
		return m_IsFrozen;
	}

	public bool IsLastActionResolveSuccess()
	{
		return m_IsLastActionResolveSuccess;
	}

	public int GetTotalAtkPower()
	{
		int num = 0;
		for (int i = 0; i < m_AtkPowerList.Count; i++)
		{
			num += m_AtkPowerList[i] + GetTotalBoostAtkPowerAmount(i);
		}
		return num;
	}

	public List<int> GetAtkPowerList()
	{
		return m_AtkPowerList;
	}

	public int GetBoostElementAtkPowerAmount(int elementIndex)
	{
		return m_BoostElementAtkPowerList[elementIndex];
	}

	public int GetBoostCardAtkPowerAmount(int elementIndex)
	{
		return m_BoostCardAtkPowerList[elementIndex];
	}

	public int GetTotalBoostAtkPowerAmount(int elementIndex)
	{
		return m_BoostElementAtkPowerList[elementIndex] + m_BoostCardAtkPowerList[elementIndex];
	}

	public List<Card3dList> GetElementAreaCardList()
	{
		return m_ElementAreaCardList;
	}

	public InteractableCard3d GettEffectTriggeredCard()
	{
		if (m_ElementAreaCardList[m_LastAddedElementAreaIndex] != null && m_ElementAreaCardList[m_LastAddedElementAreaIndex].cardList.Count > 0)
		{
			return m_ElementAreaCardList[m_LastAddedElementAreaIndex].cardList[m_ElementAreaCardList[m_LastAddedElementAreaIndex].cardList.Count - 1];
		}
		return null;
	}

	public int GetMonsterTypeCountOnField(EMonsterType monsterType, bool includeBottomCards = false)
	{
		int num = 0;
		for (int i = 0; i < m_ElementAreaCardList.Count; i++)
		{
			if (m_ElementAreaCardList[i] == null || m_ElementAreaCardList[i].cardList.Count <= 0)
			{
				continue;
			}
			if (includeBottomCards)
			{
				for (int j = 0; j < m_ElementAreaCardList[i].cardList.Count; j++)
				{
					InteractableCard3d interactableCard3d = m_ElementAreaCardList[i].cardList[j];
					if (monsterType == interactableCard3d.m_Card3dUI.m_CardUI.GetCardData().monsterType)
					{
						num++;
					}
				}
			}
			else
			{
				InteractableCard3d interactableCard3d2 = m_ElementAreaCardList[i].cardList[m_ElementAreaCardList[i].cardList.Count - 1];
				if (monsterType == interactableCard3d2.m_Card3dUI.m_CardUI.GetCardData().monsterType)
				{
					num++;
				}
			}
		}
		return num;
	}

	public EMonsterType GetMonsterTypeOnElementArea(int elementIndex)
	{
		if (m_ElementAreaCardList[elementIndex] != null && m_ElementAreaCardList[elementIndex].cardList.Count > 0)
		{
			return m_ElementAreaCardList[elementIndex].cardList[m_ElementAreaCardList[elementIndex].cardList.Count - 1].m_Card3dUI.m_CardUI.GetCardData().monsterType;
		}
		return EMonsterType.None;
	}

	public int GetMonsterTypeCountInDiscardPile(EMonsterType monsterType)
	{
		int num = 0;
		for (int i = 0; i < m_DiscardCard3dList.Count; i++)
		{
			if (m_DiscardCard3dList[i] != null && monsterType == m_DiscardCard3dList[i].m_Card3dUI.m_CardUI.GetCardData().monsterType)
			{
				num++;
			}
		}
		return num;
	}

	public int HandCardWithMonsterTypeCount(EMonsterType monsterType)
	{
		int num = 0;
		for (int i = 0; i < m_HoldCard3dList.Count; i++)
		{
			if (monsterType == m_HoldCard3dList[i].m_Card3dUI.m_CardUI.GetCardData().monsterType)
			{
				num++;
			}
		}
		return num;
	}

	public bool HasHandCardWithMonsterType(EMonsterType monsterType)
	{
		for (int i = 0; i < m_HoldCard3dList.Count; i++)
		{
			if (monsterType == m_HoldCard3dList[i].m_Card3dUI.m_CardUI.GetCardData().monsterType)
			{
				return true;
			}
		}
		return false;
	}

	public bool SearchedLastTurn()
	{
		return m_SearchedLastTurn;
	}

	private int GetAtkPowerOnElement(MonsterData monsterData, int elementIndex)
	{
		int num = 0;
		if (monsterData.BaseStats.FireElement != 0)
		{
			return monsterData.BaseStats.GetElementPower(elementIndex);
		}
		switch (elementIndex)
		{
		case 0:
			num = monsterData.BaseStats.Strength;
			break;
		case 1:
			num = monsterData.BaseStats.Vitality;
			break;
		case 2:
			num = monsterData.BaseStats.Spirit;
			break;
		case 3:
			num = monsterData.BaseStats.Magic;
			break;
		}
		return num / 2;
	}

	public int GetGuardianCardTakenAmount()
	{
		return m_MaxGuardianCardCount - m_GuardianCard3dList.Count;
	}

	public int GetCardDiscardedAmountCurrentTrigger()
	{
		return m_CardDiscardedAmountCurrentTrigger;
	}

	public int GetCardDiscardedAmountThisTurn()
	{
		return m_CardDiscardedAmountThisTurn;
	}

	public List<InteractableCard3d> GetHoldCard3dList()
	{
		return m_HoldCard3dList;
	}

	public List<CardData> GetDeckCardDataList()
	{
		return m_DeckCardDataList;
	}

	public void ResetLastTriggerSearchedAndDiscardedCard()
	{
		m_LastTriggerDiscardedCard3dList.Clear();
		m_LastTriggerSearchedCard3dList.Clear();
	}

	public int GetLastDiscardedCardElementPower(int elementIndex)
	{
		int num = 0;
		for (int i = 0; i < m_LastTriggerDiscardedCard3dList.Count; i++)
		{
			num += GetAtkPowerOnElement(InventoryBase.GetMonsterData(m_LastTriggerDiscardedCard3dList[i].m_Card3dUI.m_CardUI.GetCardData().monsterType), elementIndex);
		}
		m_LastTriggerDiscardedCard3dList.Clear();
		return num;
	}

	public int GetLastSearchedCardElementPower(int elementIndex)
	{
		int num = 0;
		for (int i = 0; i < m_LastTriggerSearchedCard3dList.Count; i++)
		{
			num += GetAtkPowerOnElement(InventoryBase.GetMonsterData(m_LastTriggerSearchedCard3dList[i].m_Card3dUI.m_CardUI.GetCardData().monsterType), elementIndex);
		}
		m_LastTriggerSearchedCard3dList.Clear();
		return num;
	}

	public int GetLastAddedElementAreaIndex()
	{
		return m_LastAddedElementAreaIndex;
	}

	public int GetCardDrawQueueDataCount()
	{
		return m_CardDrawQueueData.Count;
	}

	public int GetFreezeCounterAmount()
	{
		return m_FreezeCounterAmount;
	}

	public int GetCurrentHP()
	{
		return m_CurrentHP;
	}

	public int GetEvoCardCountOnHand()
	{
		int num = 0;
		for (int i = 0; i < m_HoldCard3dList.Count; i++)
		{
			if (InventoryBase.GetMonsterData(m_HoldCard3dList[i].m_Card3dUI.m_CardUI.GetCardData().monsterType).PreviousEvolution != EMonsterType.None)
			{
				num++;
			}
		}
		return num;
	}

	private void PlayDrawCardSound()
	{
		int num = Random.Range(0, 3);
		float num2 = 0.002f * (float)Random.Range(1, 8);
		float num3 = 0.001f * (float)Random.Range(1, 8);
		switch (num)
		{
		case 0:
			SoundManager.PlayAudio("PlayCard_Draw1", 0.5f + num3, 1f + num2);
			break;
		case 1:
			SoundManager.PlayAudio("PlayCard_Draw2", 0.5f + num3, 1f + num2);
			break;
		default:
			SoundManager.PlayAudio("PlayCard_Draw3", 0.5f + num3, 1f + num2);
			break;
		}
	}

	private void PlayPlaceCardSound()
	{
		int num = Random.Range(0, 10);
		float num2 = 0.002f * (float)Random.Range(1, 8);
		float num3 = 0.001f * (float)Random.Range(1, 8);
		switch (num)
		{
		case 0:
			SoundManager.PlayAudio("PlayCard_PlaceCard1", 0.5f + num3, 1f + num2);
			break;
		case 1:
			SoundManager.PlayAudio("PlayCard_PlaceCard2", 0.5f + num3, 1f + num2);
			break;
		case 2:
			SoundManager.PlayAudio("PlayCard_PlaceCard3", 0.5f + num3, 1f + num2);
			break;
		case 3:
			SoundManager.PlayAudio("PlayCard_PlaceCard4", 0.5f + num3, 1f + num2);
			break;
		case 4:
			SoundManager.PlayAudio("PlayCard_PlaceCard5", 0.5f + num3, 1f + num2);
			break;
		case 5:
			SoundManager.PlayAudio("PlayCard_PlaceCard6", 0.5f + num3, 1f + num2);
			break;
		case 6:
			SoundManager.PlayAudio("PlayCard_PlaceCard7", 0.5f + num3, 1f + num2);
			break;
		case 7:
			SoundManager.PlayAudio("PlayCard_PlaceCard8", 0.5f + num3, 1f + num2);
			break;
		case 8:
			SoundManager.PlayAudio("PlayCard_PlaceCard9", 0.5f + num3, 1f + num2);
			break;
		default:
			SoundManager.PlayAudio("PlayCard_PlaceCard10", 0.5f + num3, 1f + num2);
			break;
		}
	}

	public List<CardData> GetDeckCardDataList(bool getDiscardPileInstead, int getAmount)
	{
		List<CardData> list = new List<CardData>();
		if (getDiscardPileInstead)
		{
			for (int i = 0; i < getAmount && i < m_DiscardCard3dList.Count; i++)
			{
				list.Add(m_DiscardCard3dList[i].m_Card3dUI.m_CardUI.GetCardData());
			}
		}
		else
		{
			for (int j = 0; j < getAmount && j < m_DeckCardDataList.Count; j++)
			{
				list.Add(m_DeckCardDataList[j]);
			}
		}
		return list;
	}

	public PlayCardSet GetOpponent()
	{
		if (m_IsPlayer)
		{
			return m_PlayTableGame.m_PlayCardSetEnemy;
		}
		return m_PlayTableGame.m_PlayCardSetPlayer;
	}

	private void EvaluateEnemyAI()
	{
		if (m_IsAIControlled && m_IsWaitingActionResolve && m_PlayTableGame.BothPlayerDrawQueueEmpty() && m_CenterShowCardList.Count == 0)
		{
			m_AITimer += Time.deltaTime;
			if (!(m_AITimer >= m_AIWaitTime))
			{
				return;
			}
			m_AITimer = 0f;
			if (m_PlayTableGame.IsWaitingSelectElementArea())
			{
				if (m_PlayTableGame.CanSelectPlayerElementArea())
				{
					int num = -1;
					int num2 = 0;
					for (int i = 0; i < m_PlayTableGame.m_PlayCardSetPlayer.GetAtkPowerList().Count; i++)
					{
						if (m_PlayTableGame.m_PlayCardSetPlayer.GetAtkPowerList()[i] > num2 && m_PlayTableGame.m_PlayCardSetPlayer.GetAtkPowerList()[i] > 0)
						{
							num2 = m_PlayTableGame.m_PlayCardSetPlayer.GetAtkPowerList()[i];
							num = i;
						}
					}
					if (num >= 0)
					{
						m_PlayTableGame.SetSelectedPlayerElementAreaIndex(num);
					}
					else
					{
						List<int> validElementAreaIndex = m_PlayTableGame.GetValidElementAreaIndex(isPlayer: true);
						if (validElementAreaIndex.Count > 0)
						{
							m_PlayTableGame.SetSelectedPlayerElementAreaIndex(validElementAreaIndex[Random.Range(0, validElementAreaIndex.Count)]);
						}
					}
				}
				else if (m_PlayTableGame.CanSelectEnemyElementArea())
				{
					int num3 = -1;
					int num4 = 0;
					for (int j = 0; j < m_PlayTableGame.m_PlayCardSetEnemy.GetAtkPowerList().Count; j++)
					{
						if (GetOpponent().m_PlayTableGame.m_PlayCardSetEnemy.GetAtkPowerList()[j] > num4 && GetOpponent().m_PlayTableGame.m_PlayCardSetEnemy.GetAtkPowerList()[j] > 0)
						{
							num4 = GetOpponent().m_PlayTableGame.m_PlayCardSetEnemy.GetAtkPowerList()[j];
							num3 = j;
						}
					}
					if (num3 >= 0)
					{
						m_PlayTableGame.SetSelectedEnemyElementAreaIndex(num3);
					}
					else
					{
						List<int> validElementAreaIndex2 = m_PlayTableGame.GetValidElementAreaIndex(isPlayer: false);
						if (validElementAreaIndex2.Count > 0)
						{
							m_PlayTableGame.SetSelectedEnemyElementAreaIndex(validElementAreaIndex2[Random.Range(0, validElementAreaIndex2.Count)]);
						}
					}
				}
				if (m_IsPlayer && m_IsAIControlled)
				{
					m_PlayTableGame.ConfirmSelectElementArea(isPlayer: true);
				}
				else if (!m_IsPlayer && m_IsAIControlled)
				{
					m_PlayTableGame.ConfirmSelectElementArea(isPlayer: false);
				}
			}
			else if (m_ResolveActionValidCardList.Count > 0)
			{
				List<int> list = new List<int>();
				if (m_ActionResolveMonsterTypeNoRepeatCheckList.Count > 0)
				{
					for (int k = 0; k < m_ResolveActionValidCardList.Count; k++)
					{
						EMonsterType monsterType = m_ResolveActionValidCardList[k].m_Card3dUI.m_CardUI.GetCardData().monsterType;
						if (m_ActionResolveMonsterTypeNoRepeatCheckList.Contains(monsterType) && !m_ActionResolveMonsterTypeSelectedList.Contains(monsterType))
						{
							m_ActionResolveMonsterTypeSelectedList.Add(monsterType);
							list.Add(k);
							break;
						}
					}
				}
				else
				{
					for (int l = 0; l < m_ResolveActionValidCardList.Count; l++)
					{
						int num5 = HandCardWithMonsterTypeCount(m_ResolveActionValidCardList[l].m_Card3dUI.m_CardUI.GetCardData().monsterType);
						if (!m_AIPrioritizeHoldMonsterTypeList.Contains(m_ResolveActionValidCardList[l].m_Card3dUI.m_CardUI.GetCardData().monsterType) || num5 >= m_ResolveActionSelectCardAmountTarget + 1)
						{
							list.Add(l);
						}
					}
				}
				int num6 = -1;
				if (list.Count > 0)
				{
					num6 = list[Random.Range(0, list.Count)];
				}
				if (num6 == -1)
				{
					num6 = Random.Range(0, m_ResolveActionValidCardList.Count);
				}
				m_ResolveActionSelectedCardList.Add(m_ResolveActionValidCardList[num6]);
				m_ResolveActionValidCardList.RemoveAt(num6);
				m_IsConfirmedActionResolve = CanActionResolve();
				if (m_IsConfirmedActionResolve)
				{
					m_AIWaitTime = 0.5f;
				}
				else
				{
					m_AIWaitTime = 0.1f;
				}
			}
			else
			{
				m_IsConfirmedActionResolve = CanActionResolve();
			}
		}
		else
		{
			if (!m_IsAIControlled || !CanTakeAction() || m_IsWaitingActionResolve || !m_PlayTableGame.BothPlayerDrawQueueEmpty() || m_CenterShowCardList.Count != 0)
			{
				return;
			}
			m_AITimer += Time.deltaTime;
			if (!(m_AITimer >= m_AIWaitTime))
			{
				return;
			}
			m_AITimer = 0f;
			if (GetTotalAtkPower() >= GetOpponent().GetCurrentHP() + GetOpponent().GetTamerShieldHP())
			{
				OnPressEndTurn();
				return;
			}
			m_AIHandMonsterTypeList.Clear();
			for (int m = 0; m < m_HoldCard3dList.Count; m++)
			{
				m_AIHandMonsterTypeList.Add(m_HoldCard3dList[m].m_Card3dUI.m_CardUI.GetCardData().monsterType);
			}
			bool flag = false;
			_ = m_HoldCard3dList.Count;
			MonsterData monsterData = null;
			EMonsterType eMonsterType = EMonsterType.None;
			EMonsterType eMonsterType2 = EMonsterType.None;
			EMonsterType eMonsterType3 = EMonsterType.None;
			List<EMonsterType> list2 = new List<EMonsterType>();
			List<EMonsterType> list3 = new List<EMonsterType>();
			List<EMonsterType> list4 = new List<EMonsterType>();
			List<EMonsterType> list5 = new List<EMonsterType>();
			if (!m_AIHoldDeckNoChange)
			{
				m_AIPrioritizeHoldMonsterTypeList.Clear();
			}
			if (m_PlayTableGame.GetTurnCount() < 4)
			{
				list2 = m_PlayCardDeckData.earlyWinConMonsterTypeList;
			}
			else if (m_PlayTableGame.GetTurnCount() > 5)
			{
				list2 = m_PlayCardDeckData.lateWinConMonsterTypeList;
			}
			if (list2.Count == 0)
			{
				list2 = m_PlayCardDeckData.mainWinConMonsterTypeList;
			}
			for (int n = 0; n < list2.Count; n++)
			{
				if (!m_AIHoldDeckNoChange)
				{
					m_AIPrioritizeHoldMonsterTypeList.Add(list2[n]);
				}
				list3.Add(list2[n]);
			}
			if (GetOpponent().GetHoldCard3dList().Count > 5 || GetOpponent().SearchedLastTurn())
			{
				for (int num7 = 0; num7 < m_PlayCardDeckData.disruptionMonsterTypeList.Count; num7++)
				{
					list5.Add(m_PlayCardDeckData.disruptionMonsterTypeList[num7]);
					list3.Add(m_PlayCardDeckData.disruptionMonsterTypeList[num7]);
					m_AIPrioritizeHoldMonsterTypeList.Add(m_PlayCardDeckData.disruptionMonsterTypeList[num7]);
				}
			}
			bool flag2 = false;
			for (int num8 = 0; num8 < 4; num8++)
			{
				if (GetMonsterTypeOnElementArea(num8) == EMonsterType.None)
				{
					flag2 = true;
				}
				else
				{
					if (m_AIHoldDeckNoChange || GetMonsterTypeOnElementArea(num8) == EMonsterType.None || !HasHandCardWithMonsterType(m_ElementAreaMonsterDataList[num8].NextEvolution) || m_ElementAreaMonsterDataList[num8].NextEvolution == EMonsterType.None)
					{
						continue;
					}
					if (!m_AIPrioritizeHoldMonsterTypeList.Contains(m_ElementAreaMonsterDataList[num8].NextEvolution))
					{
						m_AIPrioritizeHoldMonsterTypeList.Add(m_ElementAreaMonsterDataList[num8].NextEvolution);
					}
					EMonsterType nextEvolution = InventoryBase.GetMonsterData(m_ElementAreaMonsterDataList[num8].NextEvolution).NextEvolution;
					if (nextEvolution != EMonsterType.None && HasHandCardWithMonsterType(nextEvolution))
					{
						if (!m_AIPrioritizeHoldMonsterTypeList.Contains(nextEvolution))
						{
							m_AIPrioritizeHoldMonsterTypeList.Add(nextEvolution);
						}
						nextEvolution = InventoryBase.GetMonsterData(nextEvolution).NextEvolution;
						if (nextEvolution != EMonsterType.None && HasHandCardWithMonsterType(nextEvolution) && !m_AIPrioritizeHoldMonsterTypeList.Contains(nextEvolution))
						{
							m_AIPrioritizeHoldMonsterTypeList.Add(nextEvolution);
						}
					}
				}
			}
			if (!m_AIHoldDeckNoChange && ((m_PlayTableGame.GetTurnCount() < 4) | flag2))
			{
				for (int num9 = 0; num9 < m_HoldCard3dList.Count; num9++)
				{
					EMonsterType monsterType2 = m_HoldCard3dList[num9].m_Card3dUI.m_CardUI.GetCardData().monsterType;
					if (InventoryBase.GetMonsterData(monsterType2).PreviousEvolution == EMonsterType.None && !m_AIPrioritizeHoldMonsterTypeList.Contains(monsterType2))
					{
						m_AIPrioritizeHoldMonsterTypeList.Add(monsterType2);
					}
				}
			}
			for (int num10 = 0; num10 < m_PlayCardDeckData.searcherMonsterTypeList.Count; num10++)
			{
				list4.Add(m_PlayCardDeckData.searcherMonsterTypeList[num10]);
			}
			bool flag3 = false;
			for (int num11 = list3.Count - 1; num11 >= 0; num11--)
			{
				eMonsterType2 = list3[num11];
				if (HasHandCardWithMonsterType(eMonsterType2))
				{
					monsterData = InventoryBase.GetMonsterData(eMonsterType2);
					if (monsterData.PreviousEvolution == EMonsterType.None)
					{
						eMonsterType = eMonsterType2;
						flag3 = true;
						break;
					}
					if (GetMonsterTypeCountOnField(monsterData.PreviousEvolution) > 0)
					{
						bool flag4 = false;
						for (int num12 = 0; num12 < m_ElementAreaCardList.Count; num12++)
						{
							if (m_ElementAreaCardList[num12] != null && m_ElementAreaCardList[num12].cardList.Count > 0 && (!m_IsNewSummonList[num12] || m_CanQuickEvolveList[num12]))
							{
								InteractableCard3d interactableCard3d = m_ElementAreaCardList[num12].cardList[m_ElementAreaCardList[num12].cardList.Count - 1];
								if (monsterData.PreviousEvolution == interactableCard3d.m_Card3dUI.m_CardUI.GetCardData().monsterType)
								{
									flag4 = true;
									break;
								}
							}
						}
						if (flag4)
						{
							eMonsterType = eMonsterType2;
							flag3 = true;
							break;
						}
					}
				}
			}
			m_AIPrioritizeGetMonsterTypeList.Clear();
			for (int num13 = 0; num13 < list3.Count; num13++)
			{
				if (!HasHandCardWithMonsterType(list3[num13]) && GetMonsterTypeCountOnField(list3[num13], includeBottomCards: true) == 0)
				{
					m_AIPrioritizeGetMonsterTypeList.Add(list3[num13]);
				}
			}
			if (m_AIPrioritizeGetMonsterTypeList.Count == 0)
			{
				for (int num14 = 0; num14 < list4.Count; num14++)
				{
					if (!HasHandCardWithMonsterType(list4[num14]) && GetMonsterTypeCountOnField(list4[num14], includeBottomCards: true) == 0)
					{
						m_AIPrioritizeGetMonsterTypeList.Add(list4[num14]);
					}
				}
			}
			if (!flag3)
			{
				for (int num15 = m_PlayCardDeckData.searcherMonsterTypeList.Count - 1; num15 >= 0; num15--)
				{
					eMonsterType3 = m_PlayCardDeckData.searcherMonsterTypeList[num15];
					if (HasHandCardWithMonsterType(eMonsterType3))
					{
						monsterData = InventoryBase.GetMonsterData(eMonsterType3);
						if (monsterData.PreviousEvolution == EMonsterType.None || GetMonsterTypeCountOnField(monsterData.PreviousEvolution) > 0)
						{
							eMonsterType = eMonsterType3;
							flag3 = true;
							break;
						}
					}
				}
				for (int num16 = 0; num16 < 4; num16++)
				{
					if (GetMonsterTypeOnElementArea(num16) != EMonsterType.None && HasHandCardWithMonsterType(m_ElementAreaMonsterDataList[num16].NextEvolution))
					{
						eMonsterType = m_ElementAreaMonsterDataList[num16].NextEvolution;
						break;
					}
				}
			}
			for (int num17 = m_HoldCard3dList.Count - 1; num17 >= 0; num17--)
			{
				m_CurrentSelectedCard = m_HoldCard3dList[num17];
				m_CurrentDragCardMonsterData = InventoryBase.GetMonsterData(m_CurrentSelectedCard.m_Card3dUI.m_CardUI.GetCardData().monsterType);
				PlayEffectData playEffectData = m_PlayTableGame.m_PlayCardEffect_SO.GetPlayEffectData(m_CurrentDragCardMonsterData.MonsterType);
				if ((eMonsterType != EMonsterType.None && m_CurrentDragCardMonsterData.MonsterType != eMonsterType && m_AIUnablePlaceCardCount == 0) || (m_IsFrozen && !flag2) || (m_IsNoPlayEffect && GetHoldCard3dList().Count < 7) || (!m_IsAILastPlayCheck && m_PlayCardDeckData.lastPlayCardMonsterTypeList.Contains(m_CurrentDragCardMonsterData.MonsterType)))
				{
					continue;
				}
				int num18 = 0;
				if (HasHandCardWithMonsterType(EMonsterType.TronD))
				{
					m_AIPrioritizeGetMonsterTypeList.Clear();
					m_AIPrioritizeHoldMonsterTypeList.Clear();
					if (!m_AIPrioritizeHoldMonsterTypeList.Contains(EMonsterType.TronD))
					{
						m_AIPrioritizeHoldMonsterTypeList.Add(EMonsterType.TronA);
						m_AIPrioritizeHoldMonsterTypeList.Add(EMonsterType.TronB);
						m_AIPrioritizeHoldMonsterTypeList.Add(EMonsterType.TronC);
						m_AIPrioritizeHoldMonsterTypeList.Add(EMonsterType.TronD);
						m_AIHoldDeckNoChange = true;
					}
					if (HasHandCardWithMonsterType(EMonsterType.TronA) && HasHandCardWithMonsterType(EMonsterType.TronB) && HasHandCardWithMonsterType(EMonsterType.TronC) && m_CurrentDragCardMonsterData.MonsterType != EMonsterType.TronD)
					{
						continue;
					}
					if (!HasHandCardWithMonsterType(EMonsterType.TronA) && !m_AIPrioritizeGetMonsterTypeList.Contains(EMonsterType.TronA))
					{
						m_AIPrioritizeGetMonsterTypeList.Add(EMonsterType.TronA);
					}
					if (!HasHandCardWithMonsterType(EMonsterType.TronB) && !m_AIPrioritizeGetMonsterTypeList.Contains(EMonsterType.TronB))
					{
						m_AIPrioritizeGetMonsterTypeList.Add(EMonsterType.TronB);
					}
					if (!HasHandCardWithMonsterType(EMonsterType.TronC) && !m_AIPrioritizeGetMonsterTypeList.Contains(EMonsterType.TronC))
					{
						m_AIPrioritizeGetMonsterTypeList.Add(EMonsterType.TronC);
					}
				}
				else if (HasHandCardWithMonsterType(EMonsterType.TronA) || HasHandCardWithMonsterType(EMonsterType.TronB) || HasHandCardWithMonsterType(EMonsterType.TronC))
				{
					m_AIPrioritizeGetMonsterTypeList.Clear();
					m_AIPrioritizeHoldMonsterTypeList.Clear();
					if (!m_AIPrioritizeHoldMonsterTypeList.Contains(EMonsterType.TronD))
					{
						m_AIPrioritizeHoldMonsterTypeList.Add(EMonsterType.TronA);
						m_AIPrioritizeHoldMonsterTypeList.Add(EMonsterType.TronB);
						m_AIPrioritizeHoldMonsterTypeList.Add(EMonsterType.TronC);
						m_AIPrioritizeHoldMonsterTypeList.Add(EMonsterType.TronD);
						m_AIHoldDeckNoChange = true;
					}
					if (!HasHandCardWithMonsterType(EMonsterType.TronD) && !m_AIPrioritizeGetMonsterTypeList.Contains(EMonsterType.TronD))
					{
						m_AIPrioritizeGetMonsterTypeList.Add(EMonsterType.TronD);
					}
					if (!HasHandCardWithMonsterType(EMonsterType.TronA) && !m_AIPrioritizeGetMonsterTypeList.Contains(EMonsterType.TronA))
					{
						m_AIPrioritizeGetMonsterTypeList.Add(EMonsterType.TronA);
					}
					if (!HasHandCardWithMonsterType(EMonsterType.TronB) && !m_AIPrioritizeGetMonsterTypeList.Contains(EMonsterType.TronB))
					{
						m_AIPrioritizeGetMonsterTypeList.Add(EMonsterType.TronB);
					}
					if (!HasHandCardWithMonsterType(EMonsterType.TronC) && !m_AIPrioritizeGetMonsterTypeList.Contains(EMonsterType.TronC))
					{
						m_AIPrioritizeGetMonsterTypeList.Add(EMonsterType.TronC);
					}
				}
				if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.TronD)
				{
					if (!HasHandCardWithMonsterType(EMonsterType.TronA) || !HasHandCardWithMonsterType(EMonsterType.TronB) || !HasHandCardWithMonsterType(EMonsterType.TronC))
					{
						if (!HasHandCardWithMonsterType(EMonsterType.TronA) && !m_AIPrioritizeGetMonsterTypeList.Contains(EMonsterType.TronA))
						{
							m_AIPrioritizeGetMonsterTypeList.Add(EMonsterType.TronA);
						}
						if (!HasHandCardWithMonsterType(EMonsterType.TronB) && !m_AIPrioritizeGetMonsterTypeList.Contains(EMonsterType.TronB))
						{
							m_AIPrioritizeGetMonsterTypeList.Add(EMonsterType.TronB);
						}
						if (!HasHandCardWithMonsterType(EMonsterType.TronC) && !m_AIPrioritizeGetMonsterTypeList.Contains(EMonsterType.TronC))
						{
							m_AIPrioritizeGetMonsterTypeList.Add(EMonsterType.TronC);
						}
						continue;
					}
					num18 = 90;
				}
				if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.HalloweenA)
				{
					if (m_DiscardCard3dList.Count < 2 || m_HoldCard3dList.Count < 5)
					{
						continue;
					}
				}
				else if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.Mosquito)
				{
					if (m_DiscardCard3dList.Count < 2)
					{
						continue;
					}
				}
				else if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.TronA || m_CurrentDragCardMonsterData.MonsterType == EMonsterType.TronB || m_CurrentDragCardMonsterData.MonsterType == EMonsterType.TronC)
				{
					int num19 = 0;
					int num20 = HandCardWithMonsterTypeCount(EMonsterType.TronA);
					if (HasHandCardWithMonsterType(EMonsterType.TronA))
					{
						num19++;
					}
					if (HasHandCardWithMonsterType(EMonsterType.TronB))
					{
						num19++;
					}
					if (HasHandCardWithMonsterType(EMonsterType.TronC))
					{
						num19++;
					}
					if (HasHandCardWithMonsterType(EMonsterType.TronD))
					{
						num19++;
					}
					if (num20 < 2 && num19 >= 2 && !HasHandCardWithMonsterType(EMonsterType.HalloweenA) && !HasHandCardWithMonsterType(EMonsterType.Mosquito))
					{
						continue;
					}
				}
				else if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.NinjaBirdC)
				{
					if (GetMonsterTypeCountOnField(EMonsterType.NinjaBirdC) > 0)
					{
						continue;
					}
				}
				else if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.NinjaBirdD)
				{
					if (GetMonsterTypeCountOnField(EMonsterType.NinjaBirdC) == 0)
					{
						continue;
					}
				}
				else if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.NinjaBirdB)
				{
					if (GetMonsterTypeCountOnField(EMonsterType.NinjaBirdC) == 0 && HasHandCardWithMonsterType(EMonsterType.NinjaBirdC))
					{
						continue;
					}
				}
				else if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.FoxC)
				{
					if (!HasHandCardWithMonsterType(EMonsterType.FoxD))
					{
						continue;
					}
				}
				else if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.FireWolfB)
				{
					if (m_HoldCard3dList.Count < 5)
					{
						continue;
					}
				}
				else if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.FireWolfC)
				{
					if (m_HoldCard3dList.Count < 4)
					{
						continue;
					}
				}
				else if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.FireWolfD)
				{
					if (m_HoldCard3dList.Count < 2)
					{
						continue;
					}
				}
				else if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.Beetle)
				{
					if (GetOpponent().GetTamerShieldHP() <= 0)
					{
						continue;
					}
				}
				else if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.CloudA)
				{
					if (GetOpponent().GetHoldCard3dList().Count <= 4 && GetHoldCard3dList().Count >= 5)
					{
						continue;
					}
				}
				else if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.CloudB || m_CurrentDragCardMonsterData.MonsterType == EMonsterType.CloudC)
				{
					if (GetOpponent().GetHoldCard3dList().Count <= 2)
					{
						continue;
					}
				}
				else if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.FishA)
				{
					if (m_DiscardCard3dList.Count < 5)
					{
						continue;
					}
				}
				else if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.FishB || m_CurrentDragCardMonsterData.MonsterType == EMonsterType.Skull)
				{
					if (m_DiscardCard3dList.Count < 10)
					{
						continue;
					}
				}
				else if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.FishC)
				{
					if (m_DiscardCard3dList.Count < 20 && GetOpponent().GetCurrentHP() > 100)
					{
						continue;
					}
				}
				else if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.FishD && m_DiscardCard3dList.Count < 30 && GetOpponent().GetCurrentHP() > 100)
				{
					continue;
				}
				bool flag5 = false;
				for (int num21 = 0; num21 < playEffectData.playEffectQueueDataList.Count; num21++)
				{
					if (playEffectData.playEffectQueueDataList[num21].playEffectTypeSecondary == PlayEffectTypeSecondary.ForEachGuardianCardTakenSelf && GetGuardianCardTakenAmount() <= Random.Range(2, 4))
					{
						flag5 = true;
						break;
					}
					if (playEffectData.playEffectQueueDataList[num21].playEffectTypeSecondary == PlayEffectTypeSecondary.ForEachFreezeCounterEnemy)
					{
						if (GetOpponent().GetFreezeCounterAmount() <= Random.Range(3, 7) && m_CurrentDragCardMonsterData.PreviousEvolution != EMonsterType.None)
						{
							flag5 = true;
							break;
						}
					}
					else if (playEffectData.playEffectQueueDataList[num21].playEffectType == PlayEffectType.DrawCardUntilXInHand && (playEffectData.playEffectQueueDataList[num21].isTargetBoth || playEffectData.playEffectQueueDataList[num21].isTargetEnemy))
					{
						if (playEffectData.playEffectQueueDataList[num21].countList.Count > 0 && GetOpponent().GetHoldCard3dList().Count < playEffectData.playEffectQueueDataList[num21].countList[0])
						{
							flag5 = true;
							break;
						}
					}
					else if (playEffectData.playEffectQueueDataList[num21].playEffectType == PlayEffectType.DiscardAllHandCard && m_CurrentDragCardMonsterData.MonsterType != EMonsterType.FireWolfD)
					{
						bool flag6 = true;
						for (int num22 = 0; num22 < list3.Count; num22++)
						{
							if (HasHandCardWithMonsterType(list3[num22]))
							{
								flag6 = false;
								break;
							}
						}
						if (!((m_AIUnablePlaceCardCount > m_HoldCard3dList.Count - 2) & flag6))
						{
							flag5 = true;
							break;
						}
					}
					else
					{
						if (playEffectData.playEffectQueueDataList[num21].playEffectType != PlayEffectType.AddFreezeCounter)
						{
							continue;
						}
						for (int num23 = 0; num23 < m_PlayCardDeckData.freezeCounterCardMonsterTypeList.Count; num23++)
						{
							if (HasHandCardWithMonsterType(m_PlayCardDeckData.freezeCounterCardMonsterTypeList[num23]) && GetOpponent().GetFreezeCounterAmount() >= 8 - playEffectData.playEffectQueueDataList[num21].countList[0] && GetGuardianCardTakenAmount() < 3)
							{
								flag5 = true;
								break;
							}
							if (GetOpponent().IsFrozen() && GetOpponent().GetFreezeCounterAmount() >= 8 - playEffectData.playEffectQueueDataList[num21].countList[0])
							{
								flag5 = true;
								break;
							}
						}
					}
				}
				if (flag5)
				{
					if (eMonsterType == m_CurrentDragCardMonsterData.MonsterType)
					{
						eMonsterType = EMonsterType.None;
					}
					continue;
				}
				int num24 = -1;
				int num25 = 0;
				for (int num26 = 0; num26 < playEffectData.playEffectQueueDataList.Count; num26++)
				{
					if (playEffectData.playEffectQueueDataList[num26].countList.Count > 0)
					{
						num25 = playEffectData.playEffectQueueDataList[num26].countList[0];
						if (playEffectData.playEffectQueueDataList[num26].playEffectTypeSecondary == PlayEffectTypeSecondary.ForEachFreezeCounterEnemy)
						{
							num25 *= m_PlayTableGame.m_PlayCardSetEnemy.GetFreezeCounterAmount();
						}
						else if (playEffectData.playEffectQueueDataList[num26].playEffectTypeSecondary == PlayEffectTypeSecondary.ForEachCardInDiscardPile)
						{
							num25 = ((!playEffectData.playEffectQueueDataList[num26].isTargetEnemy) ? (num25 * m_PlayTableGame.m_PlayCardSetEnemy.GetDiscardCardList().Count) : (num25 * m_PlayTableGame.m_PlayCardSetEnemy.GetDiscardCardList().Count));
						}
					}
					if (playEffectData.playEffectQueueDataList[num26].playEffectType == PlayEffectType.BoostActiveCardFireElement)
					{
						num24 = 0;
					}
					else if (playEffectData.playEffectQueueDataList[num26].playEffectType == PlayEffectType.BoostActiveCardEarthElement)
					{
						num24 = 1;
					}
					else if (playEffectData.playEffectQueueDataList[num26].playEffectType == PlayEffectType.BoostActiveCardWaterElement)
					{
						num24 = 2;
					}
					else if (playEffectData.playEffectQueueDataList[num26].playEffectType == PlayEffectType.BoostActiveCardWindElement)
					{
						num24 = 3;
					}
					else if (playEffectData.playEffectQueueDataList[num26].playEffectType == PlayEffectType.BoostCardActiveElement)
					{
						num24 = 4;
					}
					else if (playEffectData.playEffectQueueDataList[num26].playEffectType == PlayEffectType.BoostFireElement)
					{
						num24 = 4;
					}
					else if (playEffectData.playEffectQueueDataList[num26].playEffectType == PlayEffectType.BoostEarthElement)
					{
						num24 = 4;
					}
					else if (playEffectData.playEffectQueueDataList[num26].playEffectType == PlayEffectType.BoostWaterElement)
					{
						num24 = 4;
					}
					else if (playEffectData.playEffectQueueDataList[num26].playEffectType == PlayEffectType.BoostWindElement)
					{
						num24 = 4;
					}
				}
				if (num24 != -1 && m_PlayTableGame.GetTurnCount() == 0)
				{
					continue;
				}
				List<int> validElementAreaIndexList = GetValidElementAreaIndexList(m_CurrentSelectedCard);
				int num27 = 0;
				m_CurrentHoverElementAreaIndex = -1;
				for (int num28 = 0; num28 < validElementAreaIndexList.Count && !m_IsAIEvoCheckFirst; num28++)
				{
					if (GetBoostCardAtkPowerAmount(validElementAreaIndexList[num28]) != 0 || (num24 != -1 && num24 != 4 && validElementAreaIndexList[num28] != num24))
					{
						continue;
					}
					EMonsterType monsterTypeOnElementArea = GetMonsterTypeOnElementArea(validElementAreaIndexList[num28]);
					if (monsterTypeOnElementArea != EMonsterType.None)
					{
						GetMonsterTypeCountOnField(monsterTypeOnElementArea);
						EMonsterType nextEvolution2 = m_ElementAreaMonsterDataList[validElementAreaIndexList[num28]].NextEvolution;
						if ((list3.Contains(monsterTypeOnElementArea) && nextEvolution2 != EMonsterType.None) || monsterTypeOnElementArea == EMonsterType.NinjaBirdC)
						{
							continue;
						}
					}
					if (num24 != -1 && (validElementAreaIndexList[num28] == num24 || validElementAreaIndexList[num28] == 4))
					{
						num18 += num25;
					}
					if (m_CurrentDragCardMonsterData.MonsterType == EMonsterType.HydraA && m_PlayCardDeckData.mainWinConMonsterTypeList.Contains(EMonsterType.SerpentA) && validElementAreaIndexList[num28] == 3)
					{
						num18 += 20;
					}
					int num29 = GetAtkPowerOnElement(m_CurrentDragCardMonsterData, validElementAreaIndexList[num28]) + GetBoostElementAtkPowerAmount(validElementAreaIndexList[num28]) + num18 - (m_AtkPowerList[validElementAreaIndexList[num28]] + GetTotalBoostAtkPowerAmount(validElementAreaIndexList[num28]));
					if (num29 > num27)
					{
						num27 = num29;
						m_CurrentHoverElementAreaIndex = validElementAreaIndexList[num28];
					}
				}
				if (m_CurrentHoverElementAreaIndex == -1 && validElementAreaIndexList.Count > 0)
				{
					EMonsterType eMonsterType4 = EMonsterType.None;
					List<int> list6 = new List<int>();
					for (int num30 = 0; num30 < validElementAreaIndexList.Count; num30++)
					{
						int num31 = validElementAreaIndexList[num30];
						if (m_ElementAreaCardList[num31] == null || m_ElementAreaCardList[num31].cardList.Count <= 0 || (m_IsNewSummonList[num31] && !m_CanQuickEvolveList[num31]))
						{
							continue;
						}
						bool flag7 = false;
						eMonsterType4 = m_ElementAreaCardList[num31].cardList[m_ElementAreaCardList[num31].cardList.Count - 1].m_Card3dUI.m_CardUI.GetCardData().monsterType;
						if (m_CurrentDragCardMonsterData.PreviousEvolution != EMonsterType.None && m_CurrentDragCardMonsterData.PreviousEvolution == eMonsterType4)
						{
							if (m_PlayCardDeckData.waitGuardianCardMonsterTypeList.Contains(eMonsterType4))
							{
								if (GetGuardianCardTakenAmount() > 2)
								{
									flag7 = true;
								}
							}
							else
							{
								flag7 = true;
							}
						}
						if (flag7)
						{
							list6.Add(num31);
						}
					}
					if (list6.Count > 0)
					{
						m_CurrentHoverElementAreaIndex = list6[Random.Range(0, list6.Count)];
					}
				}
				if (m_CurrentHoverElementAreaIndex == -1 && validElementAreaIndexList.Count > 0 && !m_IsAIEvoCheckFirst)
				{
					for (int num32 = 0; num32 < validElementAreaIndexList.Count; num32++)
					{
						int num33 = validElementAreaIndexList[num32];
						if (m_ElementAreaCardList[num33] != null && m_ElementAreaCardList[num33].cardList.Count > 0 && (!m_IsNewSummonList[num33] || m_CanQuickEvolveList[num33]))
						{
							EMonsterType monsterType3 = m_ElementAreaCardList[num33].cardList[m_ElementAreaCardList[num33].cardList.Count - 1].m_Card3dUI.m_CardUI.GetCardData().monsterType;
							int monsterTypeCountOnField = GetMonsterTypeCountOnField(monsterType3);
							EMonsterType nextEvolution3 = m_ElementAreaMonsterDataList[validElementAreaIndexList[num32]].NextEvolution;
							if ((!list3.Contains(monsterType3) || monsterTypeCountOnField > 1 || nextEvolution3 == EMonsterType.None) && GetBoostCardAtkPowerAmount(num33) == 0)
							{
								m_CurrentHoverElementAreaIndex = num33;
							}
							int num34 = m_AtkPowerList[num33] + GetTotalBoostAtkPowerAmount(num33);
							if (m_HoldCard3dList.Count < 6 && num34 < 18 && !list3.Contains(m_CurrentDragCardMonsterData.MonsterType))
							{
								m_CurrentHoverElementAreaIndex = -1;
							}
							else if (monsterType3 == EMonsterType.NinjaBirdC)
							{
								m_CurrentHoverElementAreaIndex = -1;
							}
						}
					}
				}
				if (num24 != -1 && num24 != 4 && m_CurrentHoverElementAreaIndex != num24)
				{
					m_CurrentHoverElementAreaIndex = -1;
				}
				if (m_CurrentHoverElementAreaIndex >= 0 && EvaluatePlaceCardOnElementArea(m_CurrentSelectedCard))
				{
					flag = true;
					InteractableCard3d card3d = RemoveFromHoldCard(num17);
					QueueCardPlacement(card3d, ECardDrawQueueType.ToElementArea, 0.35f, m_CurrentHoverElementAreaIndex);
					m_AIUnablePlaceCardCount = 0;
					m_IsAIEvoCheckFirst = true;
					m_AIWaitTime = 0.1f;
				}
				if (flag)
				{
					break;
				}
			}
			if (flag)
			{
				return;
			}
			m_IsAIEvoCheckFirst = false;
			m_AIWaitTime = 0.05f;
			m_AIUnablePlaceCardCount++;
			if (m_AIUnablePlaceCardCount >= m_HoldCard3dList.Count)
			{
				m_AIUnablePlaceCardCount = 0;
				if (!m_IsAILastPlayCheck && m_PlayCardDeckData.lastPlayCardMonsterTypeList.Count > 0)
				{
					m_IsAILastPlayCheck = true;
					return;
				}
				m_IsAILastPlayCheck = false;
				m_AIWaitTime = 0.5f;
				OnPressEndTurn();
			}
		}
	}
}
