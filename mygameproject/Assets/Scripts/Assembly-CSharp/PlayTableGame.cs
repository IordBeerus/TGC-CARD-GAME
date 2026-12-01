using System.Collections;
using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

public class PlayTableGame : MonoBehaviour
{
	public bool m_CanPlayTableMode;

	public PlayCardEffect_ScriptableObject m_PlayCardEffect_SO;

	public ControllerScreenUIExtension m_ControllerScreenUIExtension_PlayCardSet;

	public ControllerScreenUIExtension m_ControllerScreenUIExtension_WhoGoesFirst;

	public PlayCardSetUIScreen m_PlayCardSetUIScreen;

	public PlayCardSetUIScreen_ActionResolve m_PlayCardSetUIScreen_ActionResolve;

	public PlayCardSetUIScreen_SelectElementArea m_PlayCardSetUIScreen_SelectElementArea;

	public PlayCardSetUIScreen_SearchCardSelection m_PlayCardSetUIScreen_SearchCardSelection;

	public PlayCardSetUIScreen_SearchCardSelection m_PlayCardSetUIScreen_DiscardPileScreen;

	public PlayCardSetUIScreen_InspectBoard m_PlayCardSetUIScreen_InspectBoard;

	public PlayCardSetUIScreen_Mulligan m_PlayCardSetUIScreen_Mulligan;

	public PlayCardSetUIScreen_WinLoseScreen m_PlayCardSetUIScreen_WinLoseScreen;

	public PlayCardSetUIScreen_EndGameConversation m_PlayCardSetUIScreen_EndGameConversation;

	public PlayCardElementDamageDisplay m_PlayCardElementDamageDisplay;

	public QuitBattleScreen m_QuitBattleScreen;

	public GameObject m_Grp;

	public Transform m_SitLoc;

	public Transform m_SitLocB;

	public Transform m_ExitLoc;

	public Transform m_ExitLocB;

	public Transform m_ExitLoc_Alt;

	public Transform m_ExitLocB_Alt;

	public Transform m_LookTarget;

	public Transform m_LookTargetB;

	public Transform m_CamLoc;

	public Transform m_CamDownTarget;

	public Transform m_ItemSpawnParentGrp;

	public GameObject m_ItemSpawnPhysicsBlocker;

	public BoxCollider m_PhysicsBlocker;

	public PlayCardSet m_PlayCardSetPlayer;

	public PlayCardSet m_PlayCardSetEnemy;

	private PlayCardSet m_TriggerPlayer;

	private PlayCardSet m_TriggerOpposingPlayer;

	private PlayEffectData m_CurrentPlayEffectData;

	private PlayEffectQueueData m_CurrentPlayEffectQueueData;

	private bool m_IsPlayTableGameMode;

	private bool m_IsSideA;

	private bool m_CanExit;

	private bool m_IsShowingDiscardPile;

	private bool m_IsPlayerTurn;

	private bool m_IsWaitingSelectElementArea;

	private bool m_CanSelectPlayerElementArea;

	private bool m_CanSelectEnemyElementArea;

	private bool m_HasSelectedTurnStartCard;

	private bool m_HasFinishMulligan;

	private bool m_HasPlayerMulligan;

	private bool m_HasEnemyMulligan;

	private bool m_IsPlayerMulliganing;

	private bool m_IsEnemyMulliganing;

	public bool m_IsWaitingResponse;

	public bool m_IsTriggeringPlayEffect;

	private bool m_TargetBothEffectTriggered;

	private bool m_IsRematch;

	private bool m_IsEndGameConversationDone;

	private bool m_IsPlayerWin;

	private bool m_IsDraw;

	private int m_SelectedPlayerElementAreaIndex = -1;

	private int m_SelectedEnemyElementAreaIndex = -1;

	private int m_NoPlayEffectAmount;

	private int m_CurrentPlayEffecTriggeredIndex;

	private List<int> m_ValidPlayerElementAreaIndexList = new List<int>();

	private List<int> m_ValidEnemyElementAreaIndexList = new List<int>();

	private int m_StartHandCardAmount = 5;

	private int m_StartGuardianCardAmount = 4;

	private int m_StartingHP = 500;

	private int m_TurnCount;

	private GameObject m_CardDisplayHiddenCard;

	private Coroutine m_StartGameCoroutine;

	private InteractablePlayTable m_CurrentInteractablePlayTable;

	private Customer m_CustomerOpponent;

	private EItemType m_EndGameGiftItemType = EItemType.None;

	private List<EItemType> m_EndGameGiftItemTypeList = new List<EItemType>();

	private Item m_SpawnedItem;

	private List<Item> m_SpawnedItemList = new List<Item>();

	public int m_PlayerWinCount;

	public List<int> m_PlayerWinCountList = new List<int>();

	public int m_EnemyWinCount;

	public List<int> m_EnemyWinCountList = new List<int>();

	public bool m_DeckSwapAtEnd = true;

	public float m_DebugTimeScale = 1f;

	public int m_DebugPlayerDeckIndex = -1;

	public int m_DebugEnemyDeckIndex = -1;

	private void Awake()
	{
		m_PlayCardSetUIScreen.Init(this);
		m_PlayCardSetUIScreen_ActionResolve.Init(this);
		m_PlayCardSetUIScreen_SelectElementArea.Init(this);
		m_PlayCardSetUIScreen_SearchCardSelection.Init(this);
		m_PlayCardSetUIScreen_DiscardPileScreen.Init(this);
		m_PlayCardSetUIScreen_InspectBoard.Init(this);
		m_PlayCardSetUIScreen_Mulligan.Init(this);
		m_PlayCardSetUIScreen_WinLoseScreen.Init(this);
		m_PlayCardSetUIScreen_EndGameConversation.Init(this);
		m_QuitBattleScreen.Init(this);
		m_PlayCardSetPlayer.m_PlayCardSetUI.Init(m_PlayCardSetPlayer);
		m_PlayCardSetEnemy.m_PlayCardSetUI.Init(m_PlayCardSetEnemy);
		m_Grp.SetActive(value: false);
		m_PlayCardElementDamageDisplay.gameObject.SetActive(value: false);
		m_ItemSpawnPhysicsBlocker.SetActive(value: false);
		m_ItemSpawnParentGrp.gameObject.SetActive(value: false);
		for (int i = 0; i < m_PlayCardEffect_SO.m_PlayCardDeckDataList.Count; i++)
		{
			m_PlayerWinCountList.Add(0);
			m_EnemyWinCountList.Add(0);
		}
		if (m_DeckSwapAtEnd)
		{
			m_PlayCardSetEnemy.m_DeckIndex = Random.Range(0, m_PlayCardEffect_SO.m_PlayCardDeckDataList.Count - 1);
		}
	}

	public void SetPlayTable(InteractablePlayTable playTable, bool isSideA)
	{
		if (m_DebugTimeScale != 1f)
		{
			Time.timeScale = m_DebugTimeScale;
		}
		if (!m_CanPlayTableMode || m_IsPlayTableGameMode)
		{
			return;
		}
		if (CPlayerData.m_CurrentSelectedDeckIndex >= CPlayerData.m_DeckCompactCardDataList.Count || CPlayerData.m_DeckCompactCardDataList[CPlayerData.m_CurrentSelectedDeckIndex].GetTotalCardCount() < GameInstance.GetMaxDeckCardCount())
		{
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.DeckIncomplete);
			return;
		}
		m_IsPlayTableGameMode = true;
		m_CanExit = false;
		m_IsRematch = false;
		m_IsEndGameConversationDone = false;
		m_IsSideA = isSideA;
		m_PlayCardSetPlayer.SetIsSideA(m_IsSideA);
		m_PlayCardSetEnemy.SetIsSideA(m_IsSideA);
		base.transform.position = playTable.transform.position;
		base.transform.rotation = playTable.transform.rotation;
		m_CurrentInteractablePlayTable = playTable;
		m_PlayerWinCount = 0;
		m_EnemyWinCount = 0;
		CSingleton<InteractionPlayerController>.Instance.StopCameraLerp();
		CSingleton<InteractionPlayerController>.Instance.EnterUIMode();
		CSingleton<InteractionPlayerController>.Instance.OnEnterPlayTableGameMode(this);
		GameUIScreen.HideEnterGoNextDayIndicatorVisible();
		if (!m_IsSideA)
		{
			Quaternion rotation = base.transform.rotation;
			Vector3 eulerAngles = rotation.eulerAngles;
			eulerAngles += new Vector3(0f, 180f, 0f);
			rotation.eulerAngles = eulerAngles;
			base.transform.rotation = rotation;
		}
		InteractionPlayerController.SetPlayerPos(m_SitLoc.position);
		CSingleton<InteractionPlayerController>.Instance.StartAimLookAt(m_LookTargetB, 5f);
		if (m_StartGameCoroutine != null)
		{
			StopCoroutine(m_StartGameCoroutine);
		}
		m_StartGameCoroutine = StartCoroutine(DelayStart());
	}

	private IEnumerator DelayStart()
	{
		CSingleton<LightManager>.Instance.SetCanChangeBGM(canChange: false);
		SoundManager.BlendToMusic("BGM_FightOpening", 0.5f, isLinearBlend: true);
		SoundManager.QueueMusic("BGM_FightOpening", "BGM_FightLoop", 1f);
		bool canUpdateDeck = false;
		if (m_DeckSwapAtEnd && !m_IsRematch)
		{
			m_PlayCardSetEnemy.m_DeckIndex = Random.Range(0, m_PlayCardEffect_SO.m_PlayCardDeckDataList.Count - 1);
			canUpdateDeck = true;
		}
		if (m_DebugEnemyDeckIndex >= 0)
		{
			m_PlayCardSetEnemy.m_DeckIndex = m_DebugEnemyDeckIndex;
			canUpdateDeck = true;
		}
		m_CanExit = false;
		ControllerScreenUIExtManager.OnOpenScreen(m_ControllerScreenUIExtension_PlayCardSet);
		m_PlayCardSetPlayer.m_PlayCardSetUI.SetActive(isActive: true);
		m_PlayCardSetEnemy.m_PlayCardSetUI.SetActive(isActive: true);
		m_PhysicsBlocker.gameObject.SetActive(value: false);
		m_ItemSpawnPhysicsBlocker.SetActive(value: false);
		m_ItemSpawnParentGrp.gameObject.SetActive(value: false);
		m_PlayCardSetPlayer.m_PlayCardSetUI.m_TurnSelectUIGrp.SetActive(value: false);
		m_PlayCardSetPlayer.ResetBoard(canUpdateDeck: true);
		m_PlayCardSetEnemy.ResetBoard(canUpdateDeck);
		m_PlayCardSetPlayer.SetIsTurnActive(isTurnActive: false);
		m_PlayCardSetEnemy.SetIsTurnActive(isTurnActive: false);
		m_PlayCardElementDamageDisplay.HideUI();
		yield return new WaitForSeconds(0.5f);
		m_Grp.SetActive(value: true);
		m_PlayCardSetPlayer.m_PlayCardSetUI.m_TurnSelectUIGrp.SetActive(value: false);
		m_PlayCardSetPlayer.SetAllCardVisibility(isVisible: true);
		m_PlayCardSetEnemy.SetAllCardVisibility(isVisible: true);
		if (!m_IsRematch)
		{
			m_PlayCardSetPlayer.EvaluatePlaymatDeckboxMesh();
			m_PlayCardSetEnemy.EvaluatePlaymatDeckboxMesh();
		}
		m_PhysicsBlocker.gameObject.SetActive(value: true);
		m_PhysicsBlocker.isTrigger = true;
		yield return new WaitForSeconds(0.01f);
		m_PhysicsBlocker.isTrigger = false;
		m_HasSelectedTurnStartCard = false;
		CSingleton<InteractionPlayerController>.Instance.SetCameraWorldPositionTarget(m_CamLoc);
		CSingleton<InteractionPlayerController>.Instance.StartAimLookAt(m_CamDownTarget, 8f);
		CSingleton<InteractionPlayerController>.Instance.m_IsPlayingTopDownGameMode = true;
		CSingleton<InteractionPlayerController>.Instance.m_CameraFOVController.StartLerpToFOV(40f);
		m_PlayCardSetPlayer.m_PlayCardSetUI.m_TurnSelectAreaAnimList[0].Play("PlayCardTurnSelectShuffleA");
		m_PlayCardSetPlayer.m_PlayCardSetUI.m_TurnSelectAreaAnimList[1].Play("PlayCardTurnSelectShuffleB");
		m_PlayCardSetPlayer.m_PlayCardSetUI.m_TurnSelectUIGrp.SetActive(value: true);
		SoundManager.PlayAudio("PlayCard_Shuffle2", 0.3f);
		yield return new WaitForSeconds(1.75f);
		ControllerScreenUIExtManager.OnOpenScreen(m_ControllerScreenUIExtension_WhoGoesFirst);
		m_IsWaitingResponse = true;
		if (m_PlayCardSetPlayer.m_IsAIControlled)
		{
			OnPressTurnSelectCard(Random.Range(0, 2));
		}
		yield return new WaitUntil(() => m_HasSelectedTurnStartCard);
		m_IsWaitingResponse = false;
		ControllerScreenUIExtManager.OnCloseScreen(m_ControllerScreenUIExtension_WhoGoesFirst);
		yield return new WaitForSeconds(1.5f);
		ControllerScreenUIExtManager.OnOpenScreen(m_ControllerScreenUIExtension_PlayCardSet);
		m_PlayCardSetPlayer.m_PlayCardSetUI.m_TurnSelectUIGrp.SetActive(value: false);
		m_TurnCount = 0;
		m_NoPlayEffectAmount = 0;
		m_IsTriggeringPlayEffect = false;
		yield return new WaitForSeconds(0.5f);
		m_PlayCardSetPlayer.SetupStartDeck();
		m_PlayCardSetEnemy.SetupStartDeck();
		yield return new WaitForSeconds(1f);
		m_PlayCardSetPlayer.ShuffleDeck(ableToActionAfterShuffle: false);
		m_PlayCardSetEnemy.ShuffleDeck(ableToActionAfterShuffle: false);
		yield return new WaitForSeconds(0.8f);
		m_PlayCardSetPlayer.QueueCardDrawFromDeck(ECardDrawQueueType.ToHand, m_StartHandCardAmount, 0.2f, showCenter: true, 0.4f);
		yield return new WaitForSeconds(2f);
		m_PlayCardSetEnemy.QueueCardDrawFromDeck(ECardDrawQueueType.ToHand, m_StartHandCardAmount, 0.2f);
		yield return new WaitForSeconds(1f);
		m_PlayCardSetPlayer.OnSetupFinish();
		m_PlayCardSetEnemy.OnSetupFinish();
		m_PhysicsBlocker.gameObject.SetActive(value: false);
		m_CurrentInteractablePlayTable.StartPlayerCardGame();
		m_HasFinishMulligan = false;
		m_HasPlayerMulligan = false;
		m_HasEnemyMulligan = false;
		m_IsPlayerMulliganing = false;
		m_IsEnemyMulliganing = false;
		if (!m_PlayCardSetPlayer.m_IsAIControlled)
		{
			m_ControllerScreenUIExtension_PlayCardSet.HideAllControllerButtonOverlayHighlight();
			m_PlayCardSetUIScreen_Mulligan.OpenScreen();
		}
		else
		{
			bool isPlayerMulligan = m_PlayCardSetPlayer.GetEvoCardCountOnHand() >= Random.Range(3, 5);
			if (isPlayerMulligan)
			{
				yield return new WaitForSeconds(1.2f);
			}
			SelectionMulliganOrKeep(isPlayerMulligan, isPlayer: true);
		}
		bool isEnemyMulligan = m_PlayCardSetEnemy.GetEvoCardCountOnHand() >= Random.Range(3, 5);
		if (isEnemyMulligan)
		{
			yield return new WaitForSeconds(1.2f);
		}
		SelectionMulliganOrKeep(isEnemyMulligan, isPlayer: false);
		yield return new WaitUntil(() => m_HasFinishMulligan);
		yield return new WaitForSeconds(0.75f);
		m_PlayCardSetPlayer.QueueCardDrawFromDeck(ECardDrawQueueType.ToGuardian, m_StartGuardianCardAmount, 0.2f);
		yield return new WaitForSeconds(0.75f);
		m_PlayCardSetEnemy.QueueCardDrawFromDeck(ECardDrawQueueType.ToGuardian, m_StartGuardianCardAmount, 0.2f);
		yield return new WaitForSeconds(0.75f);
		m_PlayCardSetPlayer.SetIsTurnActive(m_IsPlayerTurn);
		m_PlayCardSetEnemy.SetIsTurnActive(!m_IsPlayerTurn);
		m_PlayCardSetPlayer.OnTurnStart();
		m_PlayCardSetEnemy.OnTurnStart();
		if (!m_PlayCardSetPlayer.m_IsAIControlled && CSingleton<InputManager>.Instance.m_IsControllerActive)
		{
			m_ControllerScreenUIExtension_PlayCardSet.HideAllControllerButtonOverlayHighlight();
			m_ControllerScreenUIExtension_PlayCardSet.ShowCurrentControllerButtonOverlayHighlight();
		}
		if (m_IsPlayerTurn)
		{
			m_PlayCardSetPlayer.QueueCardDrawFromDeck(ECardDrawQueueType.ToHand, 1, 0.2f, showCenter: true, 0.4f);
		}
		else
		{
			m_PlayCardSetEnemy.QueueCardDrawFromDeck(ECardDrawQueueType.ToHand, 1, 0.2f);
		}
		m_CanExit = true;
	}

	public void SelectionMulliganOrKeep(bool isMulligan, bool isPlayer)
	{
		if (isPlayer && !m_HasPlayerMulligan)
		{
			if (!m_PlayCardSetPlayer.m_IsAIControlled && CSingleton<InputManager>.Instance.m_IsControllerActive)
			{
				m_ControllerScreenUIExtension_PlayCardSet.HideAllControllerButtonOverlayHighlight();
				m_ControllerScreenUIExtension_PlayCardSet.ShowCurrentControllerButtonOverlayHighlight();
			}
			m_HasPlayerMulligan = true;
			m_IsPlayerMulliganing = isMulligan;
			if (isMulligan)
			{
				StartCoroutine(m_PlayCardSetPlayer.ActionResolve_Mulligan());
			}
		}
		else if (!isPlayer && !m_HasEnemyMulligan)
		{
			m_HasEnemyMulligan = true;
			m_IsEnemyMulliganing = isMulligan;
			if (isMulligan)
			{
				StartCoroutine(m_PlayCardSetEnemy.ActionResolve_Mulligan());
			}
		}
		if (m_HasPlayerMulligan && m_HasEnemyMulligan && !m_IsPlayerMulliganing && !m_IsEnemyMulliganing)
		{
			m_HasFinishMulligan = true;
		}
	}

	public void OnFinishMulligan(bool isPlayer)
	{
		if (isPlayer)
		{
			m_IsPlayerMulliganing = false;
			if (!m_PlayCardSetPlayer.m_IsAIControlled && CSingleton<InputManager>.Instance.m_IsControllerActive)
			{
				m_ControllerScreenUIExtension_PlayCardSet.HideAllControllerButtonOverlayHighlight();
				m_ControllerScreenUIExtension_PlayCardSet.ShowCurrentControllerButtonOverlayHighlight();
			}
		}
		else
		{
			m_IsEnemyMulliganing = false;
		}
		if (m_HasPlayerMulligan && m_HasEnemyMulligan && !m_IsPlayerMulliganing && !m_IsEnemyMulliganing)
		{
			m_HasFinishMulligan = true;
		}
	}

	private IEnumerator DelayExit()
	{
		m_Grp.SetActive(value: false);
		m_PlayCardSetPlayer.SetAllCardVisibility(isVisible: false);
		m_PlayCardSetEnemy.SetAllCardVisibility(isVisible: false);
		m_IsPlayTableGameMode = false;
		if (m_PlayCardSetUIScreen_Mulligan.IsScreenOpened())
		{
			m_PlayCardSetUIScreen_Mulligan.CloseScreen();
		}
		if (m_PlayCardSetUIScreen_InspectBoard.IsScreenOpened())
		{
			m_PlayCardSetUIScreen_InspectBoard.CloseScreen();
		}
		if (m_PlayCardSetUIScreen_DiscardPileScreen.IsScreenOpened())
		{
			m_PlayCardSetUIScreen_DiscardPileScreen.CloseScreen();
		}
		if (m_PlayCardSetUIScreen_SearchCardSelection.IsScreenOpened())
		{
			m_PlayCardSetUIScreen_SearchCardSelection.CloseScreen();
		}
		if (m_PlayCardSetUIScreen_ActionResolve.IsScreenOpened())
		{
			m_PlayCardSetUIScreen_ActionResolve.CloseScreen();
		}
		if (m_PlayCardSetUIScreen.IsScreenOpened())
		{
			m_PlayCardSetUIScreen.OnPressCloseScreenButton();
		}
		m_PlayCardElementDamageDisplay.HideUI();
		m_ControllerScreenUIExtension_PlayCardSet.HideCurrentControllerButtonOverlayHighlight();
		m_PlayCardSetPlayer.OnStopGame();
		m_PlayCardSetEnemy.OnStopGame();
		m_PlayCardSetPlayer.m_PlayCardSetUI.m_TurnSelectUIGrp.SetActive(value: false);
		m_PlayCardSetPlayer.m_PlayCardSetUI.SetActive(isActive: false);
		m_PlayCardSetEnemy.m_PlayCardSetUI.SetActive(isActive: false);
		m_ControllerScreenUIExtension_PlayCardSet.HideAllControllerButtonOverlayHighlight();
		ControllerScreenUIExtManager.OnCloseScreen(m_ControllerScreenUIExtension_PlayCardSet);
		ControllerScreenUIExtManager.OnCloseScreen(m_ControllerScreenUIExtension_WhoGoesFirst);
		CSingleton<InteractionPlayerController>.Instance.SetCameraWorldPositionTarget(null);
		CSingleton<InteractionPlayerController>.Instance.m_CameraFOVController.StopLerpFOV();
		CSingleton<InteractionPlayerController>.Instance.StartAimLookAt(m_LookTargetB, 5f);
		CSingleton<InteractionPlayerController>.Instance.m_IsPlayingTopDownGameMode = false;
		EvaluateEndGameGift();
		m_IsEndGameConversationDone = false;
		m_PlayCardSetUIScreen_EndGameConversation.OpenEndGameConversationScreen(m_PlayerWinCount, m_EnemyWinCount, m_EndGameGiftItemType);
		yield return new WaitUntil(() => m_IsEndGameConversationDone);
		bool useStandLocPosB = (m_IsSideA ? (!m_CurrentInteractablePlayTable.m_IsStandLocBValid[0]) : (!m_CurrentInteractablePlayTable.m_IsStandLocValid[1]));
		m_CurrentInteractablePlayTable.ExitPlayerCardGame(m_IsPlayerWin, m_IsDraw);
		m_CurrentInteractablePlayTable = null;
		yield return new WaitForSeconds(0.5f);
		if (useStandLocPosB)
		{
			InteractionPlayerController.SetPlayerPos(m_ExitLoc_Alt.position);
		}
		else
		{
			InteractionPlayerController.SetPlayerPos(m_ExitLoc.position);
		}
		CSingleton<InteractionPlayerController>.Instance.StopCameraLerp();
		yield return new WaitForSeconds(0.5f);
		CSingleton<InteractionPlayerController>.Instance.OnExitPlayTableGameMode();
		CSingleton<InteractionPlayerController>.Instance.ExitUIMode();
		GameUIScreen.ResetEnterGoNextDayIndicatorVisible();
		TakeEndGameGiftItem();
	}

	public void SwitchTurn()
	{
		StartCoroutine(DelaySwitchTurn());
	}

	public void SetNoPlayEffect(int amount)
	{
		m_NoPlayEffectAmount += amount;
		m_PlayCardSetPlayer.SetNoPlayEffect(isNoPlayEffect: true);
		m_PlayCardSetEnemy.SetNoPlayEffect(isNoPlayEffect: true);
		OnPlayEffectTriggerEnded(isActionResolveSuccess: true);
	}

	public bool IsNoPlayEffectDebuffTriggered()
	{
		if (m_NoPlayEffectAmount > 0)
		{
			m_NoPlayEffectAmount--;
			if (m_NoPlayEffectAmount <= 0)
			{
				m_PlayCardSetPlayer.SetNoPlayEffect(isNoPlayEffect: false);
				m_PlayCardSetEnemy.SetNoPlayEffect(isNoPlayEffect: false);
				m_NoPlayEffectAmount = 0;
			}
			return true;
		}
		return false;
	}

	private IEnumerator TriggerPlayEffect()
	{
		m_IsTriggeringPlayEffect = true;
		m_CurrentPlayEffecTriggeredIndex = 0;
		if (m_IsPlayerTurn)
		{
			m_TriggerPlayer = m_PlayCardSetPlayer;
			m_TriggerOpposingPlayer = m_PlayCardSetEnemy;
		}
		else
		{
			m_TriggerPlayer = m_PlayCardSetEnemy;
			m_TriggerOpposingPlayer = m_PlayCardSetPlayer;
		}
		InteractableCard3d triggeredCard = m_TriggerPlayer.GettEffectTriggeredCard();
		yield return new WaitForSeconds(0.1f);
		if ((bool)triggeredCard)
		{
			m_CurrentPlayEffectData = m_PlayCardEffect_SO.GetPlayEffectData(triggeredCard.m_Card3dUI.m_CardUI.GetCardData().monsterType);
			if (m_CurrentPlayEffectData == null)
			{
				m_IsTriggeringPlayEffect = false;
			}
			else
			{
				m_CurrentPlayEffectQueueData = m_CurrentPlayEffectData.playEffectQueueDataList[m_CurrentPlayEffecTriggeredIndex];
				OnPlayEffectTriggered(m_CurrentPlayEffectQueueData, isPreviousActionResolveSuccess: true);
				yield return new WaitUntil(() => m_CurrentPlayEffecTriggeredIndex >= m_CurrentPlayEffectData.playEffectQueueDataList.Count);
			}
			m_PlayCardSetPlayer.ResetLastTriggerSearchedAndDiscardedCard();
			m_PlayCardSetEnemy.ResetLastTriggerSearchedAndDiscardedCard();
		}
		else
		{
			m_IsTriggeringPlayEffect = false;
			Debug.Log("no trigger card");
			m_PlayCardSetPlayer.ResetLastTriggerSearchedAndDiscardedCard();
			m_PlayCardSetEnemy.ResetLastTriggerSearchedAndDiscardedCard();
		}
	}

	public void OnPlayEffectTriggered(PlayEffectQueueData playEffectQueueData, bool isPreviousActionResolveSuccess)
	{
		Debug.Log("OnPlayEffectTriggered " + playEffectQueueData.playEffectType);
		if (playEffectQueueData.playEffectTypeSecondary == PlayEffectTypeSecondary.AmountCheckDiscardPile)
		{
			if (m_TriggerPlayer.GetDiscardCardList().Count < playEffectQueueData.countList[1])
			{
				isPreviousActionResolveSuccess = false;
			}
		}
		else if (playEffectQueueData.playEffectTypeSecondary == PlayEffectTypeSecondary.AmountCheckDiscardPileEnemy)
		{
			if (m_TriggerOpposingPlayer.GetDiscardCardList().Count < playEffectQueueData.countList[1])
			{
				isPreviousActionResolveSuccess = false;
			}
		}
		else if (playEffectQueueData.playEffectTypeSecondary == PlayEffectTypeSecondary.IsCardOnYourField)
		{
			int num = 0;
			for (int i = 0; i < m_CurrentPlayEffectData.effectMonsterTypeList.Count; i++)
			{
				num += m_TriggerPlayer.GetMonsterTypeCountOnField(m_CurrentPlayEffectData.effectMonsterTypeList[i]);
			}
			isPreviousActionResolveSuccess = num > 0;
		}
		else if (playEffectQueueData.playEffectTypeSecondary == PlayEffectTypeSecondary.DiscardSelfIfFailLastQueue && !isPreviousActionResolveSuccess)
		{
			StartCoroutine(m_TriggerPlayer.DiscardElementAreaCard(m_TriggerPlayer.GetLastAddedElementAreaIndex()));
		}
		else if (playEffectQueueData.playEffectTypeSecondary == PlayEffectTypeSecondary.IsTamerShieldActive)
		{
			isPreviousActionResolveSuccess = m_TriggerPlayer.GetTamerShieldHP() > 0;
		}
		if (playEffectQueueData.onlyRunIfPreviousQueueSuccess && !isPreviousActionResolveSuccess)
		{
			OnPlayEffectTriggerEnded(isActionResolveSuccess: false);
			return;
		}
		if (playEffectQueueData.onlyRunIfPreviousQueueFailed & isPreviousActionResolveSuccess)
		{
			OnPlayEffectTriggerEnded(isActionResolveSuccess: false);
			return;
		}
		int num2 = playEffectQueueData.countList[0];
		int num3 = 1;
		if (playEffectQueueData.countList.Count > 1)
		{
			num3 = playEffectQueueData.countList[1];
		}
		int num4 = 1;
		if (playEffectQueueData.playEffectTypeSecondary == PlayEffectTypeSecondary.ForEachGuardianCardTakenSelf)
		{
			num4 = m_TriggerPlayer.GetGuardianCardTakenAmount() / num3;
		}
		else if (playEffectQueueData.playEffectTypeSecondary == PlayEffectTypeSecondary.ForEachDiscardedCardLastTrigger)
		{
			num4 = m_TriggerPlayer.GetCardDiscardedAmountCurrentTrigger() / num3;
		}
		else if (playEffectQueueData.playEffectTypeSecondary == PlayEffectTypeSecondary.ForEachDiscardedCardThisTurn)
		{
			num4 = m_TriggerPlayer.GetCardDiscardedAmountThisTurn() / num3;
		}
		else if (playEffectQueueData.playEffectTypeSecondary == PlayEffectTypeSecondary.ForEachCardInDeck)
		{
			num4 = m_TriggerPlayer.GetDeckCardDataList().Count / num3;
		}
		else if (playEffectQueueData.playEffectTypeSecondary == PlayEffectTypeSecondary.ForEachCardInHand)
		{
			num4 = m_TriggerPlayer.GetHoldCard3dList().Count / num3;
		}
		else if (playEffectQueueData.playEffectTypeSecondary == PlayEffectTypeSecondary.ForEachCardInHandEnemy)
		{
			num4 = m_TriggerOpposingPlayer.GetHoldCard3dList().Count / num3;
		}
		else if (playEffectQueueData.playEffectTypeSecondary == PlayEffectTypeSecondary.ForEachCardInDiscardPile)
		{
			num4 = m_TriggerPlayer.GetDiscardCardList().Count / num3;
		}
		else if (playEffectQueueData.playEffectTypeSecondary == PlayEffectTypeSecondary.ForEachCardInDiscardPileEnemy)
		{
			num4 = m_TriggerOpposingPlayer.GetDiscardCardList().Count / num3;
		}
		else if (playEffectQueueData.playEffectTypeSecondary == PlayEffectTypeSecondary.ForEachFreezeCounterEnemy)
		{
			num4 = m_TriggerOpposingPlayer.GetFreezeCounterAmount() / num3;
		}
		else if (playEffectQueueData.playEffectTypeSecondary == PlayEffectTypeSecondary.ForEachMonsterTypeInFieldAndDiscardPile)
		{
			int num5 = 0;
			for (int j = 0; j < m_CurrentPlayEffectData.effectMonsterTypeList.Count; j++)
			{
				num5 += m_TriggerPlayer.GetMonsterTypeCountOnField(m_CurrentPlayEffectData.effectMonsterTypeList[j]);
				num5 += m_TriggerOpposingPlayer.GetMonsterTypeCountOnField(m_CurrentPlayEffectData.effectMonsterTypeList[j]);
				num5 += m_TriggerPlayer.GetMonsterTypeCountInDiscardPile(m_CurrentPlayEffectData.effectMonsterTypeList[j]);
				num5 += m_TriggerOpposingPlayer.GetMonsterTypeCountInDiscardPile(m_CurrentPlayEffectData.effectMonsterTypeList[j]);
			}
			num4 = num5 / num3;
		}
		bool flag = true;
		bool flag2 = false;
		if (playEffectQueueData.isTargetBoth)
		{
			flag = true;
			flag2 = true;
		}
		else if (playEffectQueueData.isTargetEnemy)
		{
			flag = false;
			flag2 = true;
		}
		int num6 = num2 * num4;
		if (playEffectQueueData.playEffectType == PlayEffectType.BoostCardActiveElement)
		{
			m_TriggerPlayer.AddBoostAtkPowerCurrentCard(num6);
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.BoostActiveCardFireElement)
		{
			m_TriggerPlayer.AddBoostElementPowerCurrentCard(0, num6);
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.BoostActiveCardEarthElement)
		{
			m_TriggerPlayer.AddBoostElementPowerCurrentCard(1, num6);
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.BoostActiveCardWaterElement)
		{
			m_TriggerPlayer.AddBoostElementPowerCurrentCard(2, num6);
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.BoostActiveCardWindElement)
		{
			m_TriggerPlayer.AddBoostElementPowerCurrentCard(3, num6);
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.BoostFireElement)
		{
			m_TriggerPlayer.AddBoostAtkPower(0, num6, isTiedToCard: false);
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.BoostEarthElement)
		{
			m_TriggerPlayer.AddBoostAtkPower(1, num6, isTiedToCard: false);
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.BoostWaterElement)
		{
			m_TriggerPlayer.AddBoostAtkPower(2, num6, isTiedToCard: false);
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.BoostWindElement)
		{
			m_TriggerPlayer.AddBoostAtkPower(3, num6, isTiedToCard: false);
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.AbsorbDiscardedCardBoostActiveElement)
		{
			m_TriggerPlayer.AddBoostAtkPowerCurrentCard(m_TriggerPlayer.GetLastDiscardedCardElementPower(m_TriggerPlayer.GetLastAddedElementAreaIndex()));
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.AbsorbBothPlayersDiscardedCardBoostActiveElement)
		{
			int lastDiscardedCardElementPower = m_TriggerPlayer.GetLastDiscardedCardElementPower(m_TriggerPlayer.GetLastAddedElementAreaIndex());
			int lastDiscardedCardElementPower2 = m_TriggerOpposingPlayer.GetLastDiscardedCardElementPower(m_TriggerPlayer.GetLastAddedElementAreaIndex());
			m_TriggerPlayer.AddBoostAtkPowerCurrentCard(lastDiscardedCardElementPower + lastDiscardedCardElementPower2);
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.AbsorbDiscardedCardBoostFireElement)
		{
			m_TriggerPlayer.AddBoostAtkPowerCurrentCard(m_TriggerPlayer.GetLastDiscardedCardElementPower(0));
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.AbsorbSearchedCardBoostActiveElement)
		{
			m_TriggerPlayer.AddBoostAtkPowerCurrentCard(m_TriggerPlayer.GetLastSearchedCardElementPower(m_TriggerPlayer.GetLastAddedElementAreaIndex()));
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.DiscardHandCard)
		{
			if (flag)
			{
				if (num6 > 0)
				{
					StartCoroutine(m_TriggerPlayer.ActionResolve_SelectCardToDiscard(num6, EActionResolveCardCondition.Any, !playEffectQueueData.isOptional, playEffectQueueData.failIfNotEnoughCard));
				}
				else
				{
					OnPlayEffectTriggerEnded(isActionResolveSuccess: false);
				}
			}
			if (flag2)
			{
				if (num6 > 0)
				{
					StartCoroutine(m_TriggerOpposingPlayer.ActionResolve_SelectCardToDiscard(num6, EActionResolveCardCondition.Any, !playEffectQueueData.isOptional, playEffectQueueData.failIfNotEnoughCard));
				}
				else
				{
					OnPlayEffectTriggerEnded(isActionResolveSuccess: false);
				}
			}
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.DiscardHandCardSpecificMonsterType)
		{
			if (flag)
			{
				StartCoroutine(m_TriggerPlayer.ActionResolve_SelectCardToDiscard(num6, EActionResolveCardCondition.MonsterTypeListOnly, !playEffectQueueData.isOptional, playEffectQueueData.failIfNotEnoughCard, m_CurrentPlayEffectData.effectMonsterTypeList, monsterTypeNoRepeat: true));
			}
			if (flag2)
			{
				StartCoroutine(m_TriggerOpposingPlayer.ActionResolve_SelectCardToDiscard(num6, EActionResolveCardCondition.MonsterTypeListOnly, !playEffectQueueData.isOptional, playEffectQueueData.failIfNotEnoughCard, m_CurrentPlayEffectData.effectMonsterTypeList, monsterTypeNoRepeat: true));
			}
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.InstantEvolve)
		{
			StartCoroutine(m_TriggerPlayer.ActionResolve_SelectCardToDiscard(1, EActionResolveCardCondition.MonsterTypeListOnly, !playEffectQueueData.isOptional, playEffectQueueData.failIfNotEnoughCard, m_CurrentPlayEffectData.effectMonsterTypeList, monsterTypeNoRepeat: true, isInstantEvo: true));
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.QuickEvolve)
		{
			m_TriggerPlayer.SetCanQuickEvolve(m_TriggerPlayer.GetLastAddedElementAreaIndex());
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.DrawCard)
		{
			if (flag)
			{
				if (num6 > 0)
				{
					StartCoroutine(m_TriggerPlayer.ActionResolve_DrawCard(num6));
				}
				else
				{
					OnPlayEffectTriggerEnded(isActionResolveSuccess: false);
				}
			}
			if (flag2)
			{
				if (num6 > 0)
				{
					StartCoroutine(m_TriggerOpposingPlayer.ActionResolve_DrawCard(num6));
				}
				else
				{
					OnPlayEffectTriggerEnded(isActionResolveSuccess: false);
				}
			}
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.DrawCardUntilXInHand)
		{
			if (flag)
			{
				int num7 = num6 - m_TriggerPlayer.GetHoldCard3dList().Count;
				if (num7 > 0)
				{
					StartCoroutine(m_TriggerPlayer.ActionResolve_DrawCard(num7));
				}
				else
				{
					OnPlayEffectTriggerEnded(isActionResolveSuccess: false);
				}
			}
			if (flag2)
			{
				int num8 = num6 - m_TriggerOpposingPlayer.GetHoldCard3dList().Count;
				if (num8 > 0)
				{
					StartCoroutine(m_TriggerOpposingPlayer.ActionResolve_DrawCard(num8));
				}
				else
				{
					OnPlayEffectTriggerEnded(isActionResolveSuccess: false);
				}
			}
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.DiscardDeckTop)
		{
			if (flag)
			{
				StartCoroutine(m_TriggerPlayer.ActionResolve_DiscardDeck(num6));
			}
			if (flag2)
			{
				StartCoroutine(m_TriggerOpposingPlayer.ActionResolve_DiscardDeck(num6));
			}
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.ShuffleHandToDeckAndDraw)
		{
			if (flag)
			{
				StartCoroutine(m_TriggerPlayer.ActionResolve_ShuffleHandToDeckAndDraw(num6));
			}
			if (flag2)
			{
				StartCoroutine(m_TriggerOpposingPlayer.ActionResolve_ShuffleHandToDeckAndDraw(num6));
			}
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.DiscardAllHandCard)
		{
			if (flag)
			{
				StartCoroutine(m_TriggerPlayer.ActionResolve_DiscardAllHandCard(playEffectQueueData.failIfNotEnoughCard));
			}
			if (flag2)
			{
				StartCoroutine(m_TriggerOpposingPlayer.ActionResolve_DiscardAllHandCard(playEffectQueueData.failIfNotEnoughCard));
			}
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.BounceToHand)
		{
			StartCoroutine(m_TriggerPlayer.ActionResolve_SelectElementArea(flag, flag2, EActionResolveCardCondition.Any, ECardDrawQueueType.ToHand, ECardRemoveType.All));
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.DestoryCard)
		{
			StartCoroutine(m_TriggerPlayer.ActionResolve_SelectElementArea(flag, flag2, EActionResolveCardCondition.Any, ECardDrawQueueType.ToDiscard, ECardRemoveType.All));
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.DestroyTopFieldCard)
		{
			StartCoroutine(m_TriggerPlayer.ActionResolve_SelectElementArea(flag, flag2, EActionResolveCardCondition.Any, ECardDrawQueueType.ToDiscard, ECardRemoveType.Top));
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.SearchDeck || playEffectQueueData.playEffectType == PlayEffectType.SearchDiscardPile)
		{
			bool isSearchingDiscardPile = m_CurrentPlayEffectData.searchData.isSearchingDiscardPile;
			bool isRevealCard = m_CurrentPlayEffectData.searchData.isRevealCard;
			bool mustFufillCount = m_CurrentPlayEffectData.searchData.mustFufillCount;
			bool shuffleDeckFirst = m_CurrentPlayEffectData.searchData.shuffleDeckFirst;
			bool shuffleDeckAfterRemaining = m_CurrentPlayEffectData.searchData.shuffleDeckAfterRemaining;
			bool shuffleDeckEnd = m_CurrentPlayEffectData.searchData.shuffleDeckEnd;
			ECardDrawQueueType selectedCardQueueType = m_CurrentPlayEffectData.searchData.selectedCardQueueType;
			ECardDrawQueueType remainingCardQueueType = m_CurrentPlayEffectData.searchData.remainingCardQueueType;
			List<CardData> deckCardDataList = m_TriggerPlayer.GetDeckCardDataList(isSearchingDiscardPile, m_CurrentPlayEffectData.searchData.searchLookAtCount);
			m_TriggerPlayer.SetSearchCardAttribute(isSearchingDiscardPile, isRevealCard, selectedCardQueueType, remainingCardQueueType, shuffleDeckFirst, shuffleDeckAfterRemaining, shuffleDeckEnd);
			m_TriggerPlayer.ActionResolve_SearchCardSelection(deckCardDataList, m_CurrentPlayEffectData.searchData.searchPickCount, mustFufillCount, m_CurrentPlayEffectData.searchData.resolveCardCondition, m_CurrentPlayEffectData.searchData.specificMonsterTypeList);
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.AddTamerShield)
		{
			m_TriggerPlayer.AddTamerShield(num6);
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.DestroyTamerShield)
		{
			if (flag)
			{
				m_TriggerPlayer.DestroyTamerShield();
			}
			if (flag2)
			{
				m_TriggerOpposingPlayer.DestroyTamerShield();
			}
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.AddFreezeCounter)
		{
			if (flag)
			{
				m_TriggerPlayer.AddFreezeCounter(num6, 1);
			}
			if (flag2)
			{
				m_TriggerOpposingPlayer.AddFreezeCounter(num6, 1);
			}
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.RemoveAllFreezeCounter)
		{
			if (flag)
			{
				m_TriggerPlayer.ReduceFreezeCounter(99999);
			}
			if (flag2)
			{
				m_TriggerOpposingPlayer.ReduceFreezeCounter(99999);
			}
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.CannotEvolve)
		{
			if (flag)
			{
				m_TriggerPlayer.SetUnableToEvolve(isUnableToEvolve: true, 1);
			}
			if (flag2)
			{
				m_TriggerOpposingPlayer.SetUnableToEvolve(isUnableToEvolve: true, 1);
			}
		}
		else if (playEffectQueueData.playEffectType == PlayEffectType.StopPlayEffect)
		{
			SetNoPlayEffect(num6);
		}
	}

	public void OnPlayEffectTriggerEnded(bool isActionResolveSuccess)
	{
		Debug.Log("OnPlayEffectTriggerEnded " + isActionResolveSuccess);
		if (!m_IsTriggeringPlayEffect)
		{
			return;
		}
		if (m_CurrentPlayEffectQueueData.isTargetBoth)
		{
			if (!m_TargetBothEffectTriggered)
			{
				m_TargetBothEffectTriggered = true;
				return;
			}
			m_CurrentPlayEffecTriggeredIndex++;
			m_TargetBothEffectTriggered = false;
		}
		else
		{
			m_CurrentPlayEffecTriggeredIndex++;
		}
		if (m_CurrentPlayEffecTriggeredIndex < m_CurrentPlayEffectData.playEffectQueueDataList.Count)
		{
			m_CurrentPlayEffectQueueData = m_CurrentPlayEffectData.playEffectQueueDataList[m_CurrentPlayEffecTriggeredIndex];
			if (m_CurrentPlayEffectQueueData.delayStartTime > 0f)
			{
				StartCoroutine(DelayPlayEffectTrigger(m_CurrentPlayEffectQueueData.delayStartTime, m_CurrentPlayEffectQueueData, isActionResolveSuccess));
			}
			else
			{
				OnPlayEffectTriggered(m_CurrentPlayEffectQueueData, isActionResolveSuccess);
			}
		}
		else
		{
			m_IsTriggeringPlayEffect = false;
			m_PlayCardSetPlayer.ResetLastTriggerSearchedAndDiscardedCard();
			m_PlayCardSetEnemy.ResetLastTriggerSearchedAndDiscardedCard();
		}
	}

	private IEnumerator DelayPlayEffectTrigger(float delayTime, PlayEffectQueueData playEffectQueueData, bool isActionResolveSuccess)
	{
		yield return new WaitForSeconds(delayTime);
		OnPlayEffectTriggered(playEffectQueueData, isActionResolveSuccess);
	}

	private IEnumerator DelaySwitchTurn()
	{
		m_PlayCardSetPlayer.SetIsTurnActive(isTurnActive: false);
		m_PlayCardSetEnemy.SetIsTurnActive(isTurnActive: false);
		if (m_TurnCount > 0)
		{
			if (m_IsPlayerTurn)
			{
				if (!m_PlayCardSetPlayer.IsFrozen() && !m_PlayCardSetPlayer.IsAllElementAreaEmpty())
				{
					float waitTime = 0f;
					List<int> atkPowerList = m_PlayCardSetPlayer.GetAtkPowerList();
					List<int> boostAtkPowerList = new List<int>();
					for (int i = 0; i < atkPowerList.Count; i++)
					{
						boostAtkPowerList.Add(m_PlayCardSetPlayer.GetTotalBoostAtkPowerAmount(i));
					}
					m_PlayCardSetEnemy.PlayTakeDamageSFX(atkPowerList);
					int i2 = 0;
					while (i2 < atkPowerList.Count)
					{
						if (atkPowerList[i2] > 0)
						{
							yield return new WaitForSeconds(0.1f);
							waitTime += 0.1f;
							m_PlayCardSetPlayer.PlayAttackAnimation(i2);
						}
						int num = i2 + 1;
						i2 = num;
					}
					yield return new WaitForSeconds(0.45f - waitTime);
					i2 = 0;
					while (i2 < atkPowerList.Count)
					{
						if (atkPowerList[i2] > 0)
						{
							yield return new WaitForSeconds(0.1f);
							m_PlayCardSetEnemy.TakeDamage(atkPowerList[i2] + boostAtkPowerList[i2]);
						}
						int num = i2 + 1;
						i2 = num;
					}
					yield return new WaitForSeconds(0.5f);
					m_PlayCardSetEnemy.EvaluatePostDamage();
				}
				yield return new WaitForSeconds(0.5f);
			}
			else
			{
				if (!m_PlayCardSetEnemy.IsFrozen() && !m_PlayCardSetEnemy.IsAllElementAreaEmpty())
				{
					float waitTime = 0f;
					List<int> boostAtkPowerList = m_PlayCardSetEnemy.GetAtkPowerList();
					List<int> atkPowerList = new List<int>();
					for (int j = 0; j < boostAtkPowerList.Count; j++)
					{
						atkPowerList.Add(m_PlayCardSetEnemy.GetTotalBoostAtkPowerAmount(j));
					}
					m_PlayCardSetPlayer.PlayTakeDamageSFX(boostAtkPowerList);
					int i2 = 0;
					while (i2 < boostAtkPowerList.Count)
					{
						if (boostAtkPowerList[i2] > 0)
						{
							yield return new WaitForSeconds(0.1f);
							waitTime += 0.1f;
							m_PlayCardSetEnemy.PlayAttackAnimation(i2);
						}
						int num = i2 + 1;
						i2 = num;
					}
					yield return new WaitForSeconds(0.45f - waitTime);
					i2 = 0;
					while (i2 < boostAtkPowerList.Count)
					{
						if (boostAtkPowerList[i2] > 0)
						{
							yield return new WaitForSeconds(0.1f);
							m_PlayCardSetPlayer.TakeDamage(boostAtkPowerList[i2] + atkPowerList[i2]);
						}
						int num = i2 + 1;
						i2 = num;
					}
					yield return new WaitForSeconds(0.5f);
					m_PlayCardSetPlayer.EvaluatePostDamage();
				}
				yield return new WaitForSeconds(0.5f);
			}
		}
		Debug.Log("Switching turn");
		m_PlayCardSetPlayer.OnTurnEnded(m_IsPlayerTurn);
		m_PlayCardSetEnemy.OnTurnEnded(m_IsPlayerTurn);
		yield return new WaitForSeconds(0.5f);
		m_TurnCount++;
		m_IsPlayerTurn = !m_IsPlayerTurn;
		m_PlayCardSetPlayer.SetIsTurnActive(m_IsPlayerTurn);
		m_PlayCardSetEnemy.SetIsTurnActive(!m_IsPlayerTurn);
		m_PlayCardSetPlayer.OnTurnStart();
		m_PlayCardSetEnemy.OnTurnStart();
		if (m_PlayCardSetUIScreen.IsScreenOpened())
		{
			m_PlayCardSetUIScreen.OnPressCloseScreenButton();
		}
		if (m_IsPlayerTurn)
		{
			m_PlayCardSetPlayer.QueueCardDrawFromDeck(ECardDrawQueueType.ToHand, 1, 0.2f, showCenter: true, 0.4f);
		}
		else
		{
			m_PlayCardSetEnemy.QueueCardDrawFromDeck(ECardDrawQueueType.ToHand, 1, 0.2f);
		}
		if (m_PlayCardSetPlayer.GetCurrentHP() <= 0 && m_PlayCardSetEnemy.GetCurrentHP() <= 0)
		{
			ReportWinner(isPlayerWin: false, isDraw: true);
		}
		else if (m_PlayCardSetPlayer.GetCurrentHP() <= 0)
		{
			ReportWinner(isPlayerWin: false, isDraw: false);
		}
		else if (m_PlayCardSetEnemy.GetCurrentHP() <= 0)
		{
			ReportWinner(isPlayerWin: true, isDraw: false);
		}
	}

	public void ReportWinner(bool isPlayerWin, bool isDraw)
	{
		m_PlayCardSetPlayer.SetIsTurnActive(isTurnActive: false);
		m_PlayCardSetEnemy.SetIsTurnActive(isTurnActive: false);
		if (isDraw)
		{
			Debug.Log("Draw");
		}
		else if (isPlayerWin)
		{
			m_PlayerWinCount++;
			m_PlayerWinCountList[m_PlayCardSetEnemy.m_DeckIndex]++;
		}
		else
		{
			m_EnemyWinCount++;
			m_EnemyWinCountList[m_PlayCardSetEnemy.m_DeckIndex]++;
		}
		m_PlayCardSetUIScreen_WinLoseScreen.OpenWinLoseScreen(isPlayerWin, isDraw);
		m_IsPlayerWin = isPlayerWin;
		m_IsDraw = isDraw;
	}

	public void ConfirmQuitGame()
	{
		ReportWinner(isPlayerWin: false, isDraw: false);
	}

	public void FinishLeaveGame(bool isPlayerWin)
	{
		for (int i = 0; i < m_CurrentInteractablePlayTable.GetOccupiedCustomerList().Count; i++)
		{
			if ((bool)m_CurrentInteractablePlayTable.GetOccupiedCustomerList()[i])
			{
				m_CustomerOpponent = m_CurrentInteractablePlayTable.GetOccupiedCustomerList()[i];
				m_CustomerOpponent.m_Anim.SetBool("IsPlaying", value: false);
				m_CustomerOpponent.m_GameCardFanOut.SetActive(value: false);
				m_CustomerOpponent.m_GameCardSingle.SetActive(value: false);
				break;
			}
		}
		StartCoroutine(DelayExit());
	}

	public void Rematch(bool isPlayerWin)
	{
		m_IsRematch = true;
		StartCoroutine(DelayStart());
	}

	public void EndGameConversationDone()
	{
		m_IsEndGameConversationDone = true;
	}

	public void EvaluateEndGameGift()
	{
		List<EItemType> list = new List<EItemType>();
		int count = CSingleton<InventoryBase>.Instance.m_StockItemData_SO.m_CardPackItemTypeList.Count;
		for (int i = 0; i < count; i++)
		{
			list.Add(CSingleton<InventoryBase>.Instance.m_StockItemData_SO.m_CardPackItemTypeList[i]);
		}
		float num = Mathf.Clamp(CPlayerData.m_ShopLevel / 50, 0f, 1f);
		int num2 = Mathf.FloorToInt((float)count * num) - 1;
		if (num2 < 0)
		{
			num2 = 0;
		}
		int num3 = Mathf.FloorToInt((float)count * num) + 3;
		if (num3 > count)
		{
			num3 = count;
		}
		for (int j = num2; j < num3; j++)
		{
			list.Add(CSingleton<InventoryBase>.Instance.m_StockItemData_SO.m_CardPackItemTypeList[j]);
			list.Add(CSingleton<InventoryBase>.Instance.m_StockItemData_SO.m_CardPackItemTypeList[j]);
			list.Add(CSingleton<InventoryBase>.Instance.m_StockItemData_SO.m_CardPackItemTypeList[j]);
			list.Add(CSingleton<InventoryBase>.Instance.m_StockItemData_SO.m_CardPackItemTypeList[j]);
			list.Add(CSingleton<InventoryBase>.Instance.m_StockItemData_SO.m_CardPackItemTypeList[j]);
			list.Add(EItemType.AscensionCardPack);
			list.Add(EItemType.AscensionCardPack);
			list.Add(EItemType.AscensionCardPack);
			list.Add(EItemType.AscensionCardPack);
			list.Add(EItemType.AscensionCardPack);
		}
		m_EndGameGiftItemTypeList.Clear();
		Item item = null;
		int num4 = Random.Range(1, 5);
		if (m_PlayerWinCount <= 0 && Random.Range(0, 100) < 50)
		{
			num4 = 1;
		}
		if (m_PlayerWinCount + m_EnemyWinCount == 0)
		{
			num4 = 0;
		}
		for (int k = 0; k < num4; k++)
		{
			m_EndGameGiftItemTypeList.Add(list[Random.Range(0, list.Count)]);
		}
		m_ItemSpawnPhysicsBlocker.SetActive(value: true);
		m_ItemSpawnParentGrp.gameObject.SetActive(value: true);
		m_ItemSpawnParentGrp.transform.position = m_PlayCardSetEnemy.m_ItemSpawnPos.position;
		m_ItemSpawnParentGrp.transform.rotation = m_PlayCardSetEnemy.m_ItemSpawnPos.rotation;
		for (int l = 0; l < m_EndGameGiftItemTypeList.Count; l++)
		{
			ItemMeshData itemMeshData = InventoryBase.GetItemMeshData(m_EndGameGiftItemTypeList[l]);
			item = ItemSpawnManager.GetItem(m_ItemSpawnParentGrp);
			item.SetItemType(m_EndGameGiftItemTypeList[l]);
			item.SetSharedMeshForFirstSlot(ref itemMeshData.mesh);
			item.SetSharedMaterialForFirstSlot(ref itemMeshData.material);
			item.SetSharedMeshForSecondSlot(ref itemMeshData.meshSecondary);
			item.SetSharedMaterialForSecondSlot(ref itemMeshData.materialSecondary);
			item.SetPropertyBlock(ref item.m_Mesh, ref itemMeshData.textureIndex);
			item.SetPropertyBlock(ref item.m_MeshSecondary, ref itemMeshData.textureIndex);
			item.transform.localPosition = Vector3.up * 0.025f * (l + 1) + Vector3.right * 0.005f * (l + 1) + Vector3.back * -0.005f * (l + 1);
			item.transform.localRotation = Quaternion.identity;
			item.m_Collider.enabled = true;
			item.GetOrCreateRigidbody().isKinematic = false;
			item.gameObject.SetActive(value: true);
			m_SpawnedItemList.Add(item);
		}
		CPlayerData.m_GameReportDataCollect.duelWinCount++;
		CPlayerData.m_GameReportDataCollectPermanent.duelWinCount++;
		AchievementManager.OnDuelWin(CPlayerData.m_GameReportDataCollect.duelWinCount);
	}

	private void TakeEndGameGiftItem()
	{
		if ((bool)m_SpawnedItem)
		{
			m_SpawnedItem.m_Collider.enabled = false;
			m_SpawnedItem.GetOrCreateRigidbody().isKinematic = true;
			CSingleton<InteractionPlayerController>.Instance.AddHoldItemToFront(m_SpawnedItem);
		}
		for (int i = 0; i < m_SpawnedItemList.Count; i++)
		{
			m_SpawnedItemList[i].m_Collider.enabled = false;
			m_SpawnedItemList[i].GetOrCreateRigidbody().isKinematic = true;
			CSingleton<InteractionPlayerController>.Instance.AddHoldItemToFront(m_SpawnedItemList[i]);
		}
		m_ItemSpawnPhysicsBlocker.SetActive(value: false);
		m_ItemSpawnParentGrp.gameObject.SetActive(value: false);
		m_SpawnedItem = null;
		m_SpawnedItemList.Clear();
	}

	public void Update()
	{
		if (m_IsPlayTableGameMode && m_CanExit && InputManager.GetKeyUpAction(EGameAction.PauseGame) && !m_QuitBattleScreen.IsScreenOpened())
		{
			m_QuitBattleScreen.OpenScreen();
		}
	}

	public void OpenScreenDisplayCardInfo(CardData cardData, Vector3 worldPosition, bool isScreenSpacePos = false)
	{
		if (m_IsWaitingResponse || !m_IsPlayerTurn)
		{
			return;
		}
		if (m_PlayCardSetUIScreen.IsScreenOpened())
		{
			m_PlayCardSetUIScreen.OnPressCloseScreenButton();
			return;
		}
		if (m_PlayCardSetUIScreen_SearchCardSelection.IsScreenOpened() && !m_PlayCardSetUIScreen_SearchCardSelection.IsHidingCanvasGrpAlpha())
		{
			m_CardDisplayHiddenCard = m_PlayCardSetPlayer.GetCurrentHoverOverSearchCardUI().gameObject;
			m_CardDisplayHiddenCard.SetActive(value: false);
			m_PlayCardSetUIScreen_SearchCardSelection.enabled = false;
		}
		else if (m_PlayCardSetUIScreen_DiscardPileScreen.IsScreenOpened() && !m_PlayCardSetUIScreen_DiscardPileScreen.IsHidingCanvasGrpAlpha())
		{
			m_CardDisplayHiddenCard = m_PlayCardSetPlayer.GetCurrentHoverOverSearchCardUI().gameObject;
			m_CardDisplayHiddenCard.SetActive(value: false);
			m_PlayCardSetUIScreen_DiscardPileScreen.enabled = false;
		}
		else
		{
			if ((bool)m_PlayCardSetPlayer.GetCurrentHoverOverCard())
			{
				m_CardDisplayHiddenCard = m_PlayCardSetPlayer.GetCurrentHoverOverCard().m_Card3dUI.gameObject;
			}
			else if ((bool)m_PlayCardSetPlayer.GetEnemyCurrentHoverOverCard())
			{
				m_CardDisplayHiddenCard = m_PlayCardSetPlayer.GetEnemyCurrentHoverOverCard().m_Card3dUI.gameObject;
			}
			if ((bool)m_CardDisplayHiddenCard)
			{
				m_CardDisplayHiddenCard.SetActive(value: false);
			}
		}
		m_ControllerScreenUIExtension_PlayCardSet.HideCurrentControllerButtonOverlayHighlight();
		m_PlayCardSetUIScreen.ShowDisplayCardInfo(cardData, worldPosition, isScreenSpacePos);
	}

	public void CloseScreenDisplayCardInfo()
	{
		if (m_PlayCardSetUIScreen_SearchCardSelection.IsScreenOpened() && !m_PlayCardSetUIScreen_SearchCardSelection.IsHidingCanvasGrpAlpha())
		{
			m_PlayCardSetUIScreen_SearchCardSelection.enabled = true;
		}
		else if (m_PlayCardSetUIScreen_DiscardPileScreen.IsScreenOpened() && !m_PlayCardSetUIScreen_DiscardPileScreen.IsHidingCanvasGrpAlpha())
		{
			m_PlayCardSetUIScreen_DiscardPileScreen.enabled = true;
		}
		if ((bool)m_CardDisplayHiddenCard)
		{
			m_CardDisplayHiddenCard.SetActive(value: true);
		}
		m_PlayCardSetUIScreen.CloseScreen();
		if (CSingleton<InputManager>.Instance.m_IsControllerActive && !m_PlayCardSetUIScreen_ActionResolve.IsScreenOpened() && !m_PlayCardSetUIScreen_SelectElementArea.IsScreenOpened() && !m_PlayCardSetUIScreen_DiscardPileScreen.enabled && !m_PlayCardSetUIScreen_SearchCardSelection.enabled)
		{
			m_ControllerScreenUIExtension_PlayCardSet.HideAllControllerButtonOverlayHighlight();
			m_ControllerScreenUIExtension_PlayCardSet.ShowCurrentControllerButtonOverlayHighlight();
		}
	}

	public void OpenScreenEffectTriggerCardInfo(CardData cardData, Vector3 worldPosition)
	{
		if ((bool)m_CardDisplayHiddenCard)
		{
			m_CardDisplayHiddenCard.SetActive(value: true);
		}
		m_IsWaitingResponse = true;
		m_ControllerScreenUIExtension_PlayCardSet.HideCurrentControllerButtonOverlayHighlight();
		m_PlayCardSetUIScreen.ShowEffectTriggerCardInfo(cardData, worldPosition);
	}

	public void CloseScreenEffectTriggerCardInfo()
	{
		m_IsWaitingResponse = false;
		m_PlayCardSetUIScreen.CloseScreen();
		StartCoroutine(TriggerPlayEffect());
		if (CSingleton<InputManager>.Instance.m_IsControllerActive)
		{
			m_ControllerScreenUIExtension_PlayCardSet.HideAllControllerButtonOverlayHighlight();
			m_ControllerScreenUIExtension_PlayCardSet.ShowCurrentControllerButtonOverlayHighlight();
		}
	}

	public void OpenScreenActionResolve(int cardAmount, EActionResolveCardCondition condition, bool mustFufillCount, List<EMonsterType> specificMonsterTypeList = null, bool isInstantEvo = false)
	{
		m_ControllerScreenUIExtension_PlayCardSet.HideCurrentControllerButtonOverlayHighlight();
		m_PlayCardSetUIScreen_ActionResolve.ShowActionResolve(cardAmount, condition, mustFufillCount, specificMonsterTypeList, isInstantEvo);
	}

	public void OnPressConfirmActionResolve()
	{
		if (m_PlayCardSetPlayer.CanActionResolve())
		{
			m_PlayCardSetPlayer.ConfirmActionResolve();
			m_PlayCardSetUIScreen_ActionResolve.CloseScreen();
			if (CSingleton<InputManager>.Instance.m_IsControllerActive)
			{
				m_ControllerScreenUIExtension_PlayCardSet.HideAllControllerButtonOverlayHighlight();
				m_ControllerScreenUIExtension_PlayCardSet.ShowCurrentControllerButtonOverlayHighlight();
			}
		}
	}

	public void SetSelectElementAreaAttribute(bool canSelectPlayerArea, bool canSelectEnemyArea)
	{
		m_SelectedPlayerElementAreaIndex = -1;
		m_SelectedEnemyElementAreaIndex = -1;
		m_IsWaitingSelectElementArea = true;
		m_CanSelectPlayerElementArea = canSelectPlayerArea;
		m_CanSelectEnemyElementArea = canSelectEnemyArea;
		m_ValidPlayerElementAreaIndexList.Clear();
		m_ValidEnemyElementAreaIndexList.Clear();
	}

	public void OpenScreenSelectElementArea(EActionResolveCardCondition condition)
	{
		m_ControllerScreenUIExtension_PlayCardSet.HideCurrentControllerButtonOverlayHighlight();
		m_PlayCardSetUIScreen_SelectElementArea.ShowActionResolve(m_CanSelectPlayerElementArea, m_CanSelectEnemyElementArea, condition);
	}

	public bool CanConfirmSelectElementArea()
	{
		if (m_CanSelectPlayerElementArea && m_CanSelectEnemyElementArea)
		{
			if (m_SelectedPlayerElementAreaIndex != -1 || m_SelectedEnemyElementAreaIndex != -1)
			{
				return true;
			}
		}
		else
		{
			if (m_CanSelectPlayerElementArea && (m_SelectedPlayerElementAreaIndex != -1 || m_PlayCardSetPlayer.IsAllElementAreaEmpty()))
			{
				return true;
			}
			if (m_CanSelectEnemyElementArea && (m_SelectedEnemyElementAreaIndex != -1 || m_PlayCardSetEnemy.IsAllElementAreaEmpty()))
			{
				return true;
			}
		}
		return false;
	}

	public void OnPressConfirmSelectElementArea()
	{
		ConfirmSelectElementArea(isPlayer: true);
	}

	public void ConfirmSelectElementArea(bool isPlayer, bool forceConfirm = false)
	{
		if (!(CanConfirmSelectElementArea() | forceConfirm))
		{
			return;
		}
		m_IsWaitingSelectElementArea = false;
		if (isPlayer)
		{
			m_PlayCardSetPlayer.ConfirmSelectElementArea();
			m_PlayCardSetUIScreen_SelectElementArea.CloseScreen();
			if (CSingleton<InputManager>.Instance.m_IsControllerActive)
			{
				m_ControllerScreenUIExtension_PlayCardSet.HideAllControllerButtonOverlayHighlight();
				m_ControllerScreenUIExtension_PlayCardSet.ShowCurrentControllerButtonOverlayHighlight();
			}
		}
		else
		{
			m_PlayCardSetEnemy.ConfirmSelectElementArea();
		}
	}

	public void OpenScreenSearchCardSelection(List<CardData> cardDataList, int cardSelectAmount, bool mustFufillCount, EActionResolveCardCondition condition, List<EMonsterType> specificMonsterTypeList = null)
	{
		m_IsShowingDiscardPile = false;
		string term = "Select XXX card";
		if (cardSelectAmount > 1)
		{
			term = "Select XXX cards";
		}
		if (!mustFufillCount)
		{
			term = "Select up to XXX card";
			if (cardSelectAmount > 1)
			{
				term = "Select up to XXX cards";
			}
		}
		term = LocalizationManager.GetTranslation(term);
		term = term.Replace("XXX", cardSelectAmount.ToString());
		m_PlayCardSetUIScreen_SearchCardSelection.SetDescriptionText(term);
		m_ControllerScreenUIExtension_PlayCardSet.HideCurrentControllerButtonOverlayHighlight();
		m_PlayCardSetUIScreen_SearchCardSelection.ShowSearchCardSelection(cardDataList, cardSelectAmount, mustFufillCount, condition, specificMonsterTypeList);
	}

	public void OpenScreenDiscardPileList(List<CardData> cardDataList, int cardSelectAmount, EActionResolveCardCondition condition, List<EMonsterType> specificMonsterTypeList = null)
	{
		m_IsShowingDiscardPile = true;
		m_ControllerScreenUIExtension_PlayCardSet.HideCurrentControllerButtonOverlayHighlight();
		m_PlayCardSetUIScreen_DiscardPileScreen.ShowSearchCardSelection(cardDataList, cardSelectAmount, mustFufillCount: false, condition, specificMonsterTypeList);
		m_PlayCardSetUIScreen_DiscardPileScreen.SetDescriptionText(LocalizationManager.GetTranslation("Discard Pile"));
	}

	public void OnPressConfirmSearchCardSelection(List<int> cardDataSelectedIndexList, List<int> cardDataRemainingIndexList, bool isResolveSuccess)
	{
		if (m_IsShowingDiscardPile)
		{
			m_PlayCardSetUIScreen_DiscardPileScreen.CloseScreen();
			if (!m_PlayCardSetUIScreen_InspectBoard.IsScreenOpened())
			{
				m_PlayCardSetPlayer.OnCloseDiscardPileScreen();
			}
			m_IsShowingDiscardPile = false;
		}
		else
		{
			StartCoroutine(m_PlayCardSetPlayer.OnFinishSearchCardSelection(cardDataSelectedIndexList, cardDataRemainingIndexList, isResolveSuccess));
			m_PlayCardSetUIScreen_SearchCardSelection.CloseScreen();
		}
		if (CSingleton<InputManager>.Instance.m_IsControllerActive)
		{
			m_ControllerScreenUIExtension_PlayCardSet.HideAllControllerButtonOverlayHighlight();
			m_ControllerScreenUIExtension_PlayCardSet.ShowCurrentControllerButtonOverlayHighlight();
		}
	}

	public void OpenScreenInspectBoard()
	{
		m_PlayCardSetPlayer.m_PlayCardSetUI.TempAllowSlide(canSlide: true);
		m_PlayCardSetUIScreen_SearchCardSelection.SetGameUIVisible(isVisible: false);
		m_PlayCardSetUIScreen_InspectBoard.OpenScreen();
	}

	public void CloseInspectBoardScreen()
	{
		m_PlayCardSetPlayer.m_PlayCardSetUI.TempAllowSlide(canSlide: false);
		m_PlayCardSetUIScreen_InspectBoard.CloseScreen();
		m_PlayCardSetUIScreen_SearchCardSelection.SetGameUIVisible(isVisible: true);
	}

	public void OnHoverEnterCardUI(PlayCardSearchSelectionCardUI cardUI)
	{
		m_PlayCardSetPlayer.OnHoverEnterCardUI(cardUI);
	}

	public void OnHoverExitCardUI()
	{
		m_PlayCardSetPlayer.OnHoverExitCardUI();
	}

	public bool IsCardDataConditionValid(CardData inCardData, EActionResolveCardCondition condition, List<EMonsterType> specificMonsterTypeList = null)
	{
		switch (condition)
		{
		case EActionResolveCardCondition.BasicOnly:
			if (InventoryBase.GetMonsterData(inCardData.monsterType).PreviousEvolution == EMonsterType.None)
			{
				return true;
			}
			break;
		case EActionResolveCardCondition.EvoOnly:
			if (InventoryBase.GetMonsterData(inCardData.monsterType).PreviousEvolution != EMonsterType.None)
			{
				return true;
			}
			break;
		case EActionResolveCardCondition.MonsterTypeListOnly:
			if (specificMonsterTypeList.Contains(inCardData.monsterType))
			{
				return true;
			}
			break;
		case EActionResolveCardCondition.FireTypeOnly:
			if (InventoryBase.GetMonsterData(inCardData.monsterType).ElementIndex == EElementIndex.Fire)
			{
				return true;
			}
			break;
		case EActionResolveCardCondition.EarthTypeOnly:
			if (InventoryBase.GetMonsterData(inCardData.monsterType).ElementIndex == EElementIndex.Earth)
			{
				return true;
			}
			break;
		case EActionResolveCardCondition.WaterTypeOnly:
			if (InventoryBase.GetMonsterData(inCardData.monsterType).ElementIndex == EElementIndex.Water)
			{
				return true;
			}
			break;
		case EActionResolveCardCondition.WindTypeOnly:
			if (InventoryBase.GetMonsterData(inCardData.monsterType).ElementIndex == EElementIndex.Wind)
			{
				return true;
			}
			break;
		case EActionResolveCardCondition.Any:
			return true;
		default:
			_ = 8;
			return false;
		}
		return false;
	}

	public void OnPressTurnSelectCard(int index)
	{
		if (m_HasSelectedTurnStartCard || !m_IsWaitingResponse)
		{
			return;
		}
		m_HasSelectedTurnStartCard = true;
		m_IsPlayerTurn = true;
		if (Random.Range(0, 100) < 50)
		{
			m_IsPlayerTurn = false;
		}
		if (index == 0)
		{
			if (m_IsPlayerTurn)
			{
				m_PlayCardSetPlayer.m_PlayCardSetUI.m_TurnSelectAreaFirstSecondListA[0].SetActive(value: true);
				m_PlayCardSetPlayer.m_PlayCardSetUI.m_TurnSelectAreaFirstSecondListA[1].SetActive(value: false);
			}
			else
			{
				m_PlayCardSetPlayer.m_PlayCardSetUI.m_TurnSelectAreaFirstSecondListA[1].SetActive(value: true);
				m_PlayCardSetPlayer.m_PlayCardSetUI.m_TurnSelectAreaFirstSecondListA[0].SetActive(value: false);
			}
		}
		else if (m_IsPlayerTurn)
		{
			m_PlayCardSetPlayer.m_PlayCardSetUI.m_TurnSelectAreaFirstSecondListB[0].SetActive(value: true);
			m_PlayCardSetPlayer.m_PlayCardSetUI.m_TurnSelectAreaFirstSecondListB[1].SetActive(value: false);
		}
		else
		{
			m_PlayCardSetPlayer.m_PlayCardSetUI.m_TurnSelectAreaFirstSecondListB[1].SetActive(value: true);
			m_PlayCardSetPlayer.m_PlayCardSetUI.m_TurnSelectAreaFirstSecondListB[0].SetActive(value: false);
		}
		m_PlayCardSetPlayer.m_PlayCardSetUI.m_TurnSelectAreaAnimList[index].Play("PlayCardTurnSelectFlip");
		SoundManager.PlayAudio("PlayCard_FlipCard", 0.5f);
	}

	public bool IsPlayTableGameMode()
	{
		return m_IsPlayTableGameMode;
	}

	public int GetTakeGuardianCardHpThreshold()
	{
		return m_StartingHP / (m_StartGuardianCardAmount + 1);
	}

	public int GetGuardianCardMaxAmount()
	{
		return m_StartGuardianCardAmount;
	}

	public int GetStartingHP()
	{
		return m_StartingHP;
	}

	public bool IsWaitingSelectElementArea()
	{
		return m_IsWaitingSelectElementArea;
	}

	public bool CanSelectPlayerElementArea()
	{
		return m_CanSelectPlayerElementArea;
	}

	public bool CanSelectEnemyElementArea()
	{
		return m_CanSelectEnemyElementArea;
	}

	public void SetSelectedPlayerElementAreaIndex(int elementAreaIndex)
	{
		m_SelectedPlayerElementAreaIndex = elementAreaIndex;
	}

	public void SetSelectedEnemyElementAreaIndex(int elementAreaIndex)
	{
		m_SelectedEnemyElementAreaIndex = elementAreaIndex;
	}

	public int GetSelectedPlayerElementAreaIndex()
	{
		return m_SelectedPlayerElementAreaIndex;
	}

	public int GetSelectedEnemyElementAreaIndex()
	{
		return m_SelectedEnemyElementAreaIndex;
	}

	public bool BothPlayerDrawQueueEmpty()
	{
		if (m_PlayCardSetPlayer.GetCardDrawQueueDataCount() == 0)
		{
			return m_PlayCardSetEnemy.GetCardDrawQueueDataCount() == 0;
		}
		return false;
	}

	public void AddValidElementAreaIndex(bool isPlayer, int elementAreaIndex)
	{
		if (isPlayer)
		{
			m_ValidPlayerElementAreaIndexList.Add(elementAreaIndex);
		}
		else
		{
			m_ValidEnemyElementAreaIndexList.Add(elementAreaIndex);
		}
	}

	public List<int> GetValidElementAreaIndex(bool isPlayer)
	{
		if (isPlayer)
		{
			return m_ValidPlayerElementAreaIndexList;
		}
		return m_ValidEnemyElementAreaIndexList;
	}

	public int GetTurnCount()
	{
		return m_TurnCount;
	}

	public bool IsWaitingResponse()
	{
		return m_IsWaitingResponse;
	}

	public void SetIsWaitingResponse()
	{
		m_IsWaitingResponse = true;
	}

	public bool IsTriggeringPlayEffect()
	{
		return m_IsTriggeringPlayEffect;
	}
}
