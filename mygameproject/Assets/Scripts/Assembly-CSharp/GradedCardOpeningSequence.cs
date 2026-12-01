using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GradedCardOpeningSequence : CSingleton<GradedCardOpeningSequence>
{
	public bool m_HoldCardAtEnd;

	public CardOpeningSequenceUI m_CardOpeningSequenceUI;

	public GameObject m_ScreenGrp;

	public List<Card3dUIGroup> m_Card3dUISequencedList;

	public List<Card3dUIGroup> m_Card3dUIList;

	public List<Card3dUIGroup> m_RevalCard3dUIList;

	public Animation m_CardRevealFromBoxAnim;

	public List<Animation> m_CardAnimList;

	public List<Transform> m_RevalCardPosList;

	public ParticleSystem m_OpenPackVFX;

	public GameObject m_HighValueCardIcon;

	public List<Transform> m_StoredCardStartPosList;

	private bool m_IsScreenActive;

	private bool m_IsAutoFire;

	private bool m_IsAutoFireKeydown;

	private bool m_IsGetHighValueCard;

	private bool m_StateRunOnce;

	private float m_AutoFireTimer;

	private float m_StateTimer;

	private float m_MultiplierStateTimer = 1f;

	private int m_StateIndex;

	private int m_CurrentOpenedCardIndex;

	private List<Card3dUIGroup> m_Card3dUIRevealList = new List<Card3dUIGroup>();

	private List<CardData> m_StoredCardDataList = new List<CardData>();

	private List<InteractableCard3d> m_StoredCardList = new List<InteractableCard3d>();

	private void Start()
	{
		m_IsScreenActive = false;
		m_ScreenGrp.SetActive(value: false);
		m_HighValueCardIcon.SetActive(value: false);
		for (int i = 0; i < m_Card3dUIList.Count; i++)
		{
			m_Card3dUIList[i].gameObject.SetActive(value: false);
		}
		for (int j = 0; j < m_RevalCard3dUIList.Count; j++)
		{
			m_RevalCard3dUIList[j].gameObject.SetActive(value: false);
		}
	}

	public void OpenScreen(List<CardData> gradedCardDataList)
	{
		m_StateTimer = 0f;
		m_StateIndex = 0;
		m_CurrentOpenedCardIndex = 0;
		CSingleton<InteractionPlayerController>.Instance.EnterLockMoveMode();
		CSingleton<InteractionPlayerController>.Instance.OnEnterOpenPackState();
		CSingleton<InteractionPlayerController>.Instance.m_BlackBGWorldUIFade.SetFadeIn(3f);
		InteractionPlayerController.TempHideToolTip();
		CSingleton<InteractionPlayerController>.Instance.m_CameraFOVController.StartLerpToFOV(40f);
		CenterDot.SetVisibility(isVisible: false);
		m_IsScreenActive = true;
		m_StateRunOnce = false;
		m_ScreenGrp.SetActive(value: true);
		for (int i = 0; i < m_Card3dUIList.Count; i++)
		{
			m_Card3dUIList[i].gameObject.SetActive(value: false);
		}
		for (int j = 0; j < m_RevalCard3dUIList.Count; j++)
		{
			m_CardAnimList[j].Play("RevealGradeCardSingleIdle");
			m_RevalCard3dUIList[j].gameObject.SetActive(value: false);
		}
		m_StoredCardDataList = gradedCardDataList;
		for (int k = 0; k < m_StoredCardDataList.Count; k++)
		{
			if (m_StoredCardDataList[k].cardGrade > 0)
			{
				m_StoredCardDataList[k].gradedCardIndex = CPlayerData.m_GradedCardInventoryList.Count + 1;
			}
			CPlayerData.AddCard(m_StoredCardDataList[k], 1);
			m_Card3dUIList[k].m_CardUI.SetCardUI(m_StoredCardDataList[k]);
			m_Card3dUIList[k].gameObject.SetActive(value: true);
			if (m_StoredCardDataList[k].cardGrade == 10)
			{
				CPlayerData.m_GameReportDataCollectPermanent.gemMintCardObtained++;
			}
		}
		m_Card3dUIRevealList.Clear();
		for (int l = 0; l < m_Card3dUISequencedList.Count; l++)
		{
			if (m_Card3dUISequencedList[l].gameObject.activeSelf)
			{
				m_Card3dUIRevealList.Add(m_Card3dUISequencedList[l]);
			}
		}
		m_CardRevealFromBoxAnim.Rewind();
		m_CardRevealFromBoxAnim.Play();
		SoundManager.PlayAudioDelayed("SFX_Throw", 1.1f, 0.6f);
		CSingleton<InteractionPlayerController>.Instance.m_CollectionBinderFlipAnimCtrl.SetCanUpdateSort(canSort: true);
	}

	private IEnumerator CardRevealEnd()
	{
		yield return new WaitForSeconds(0.1f);
		CSingleton<InteractionPlayerController>.Instance.ExitLockMoveMode();
		CSingleton<InteractionPlayerController>.Instance.OnExitOpenPackState();
		InteractionPlayerController.RestoreHiddenToolTip();
		InteractionPlayerController.SetAllHoldItemVisibility(isVisible: true);
		CSingleton<InteractionPlayerController>.Instance.m_BlackBGWorldUIFade.SetFadeOut(3f);
		CSingleton<InteractionPlayerController>.Instance.m_CameraFOVController.StopLerpFOV();
		CenterDot.SetVisibility(isVisible: true);
		m_ScreenGrp.SetActive(value: false);
		if (m_HoldCardAtEnd)
		{
			for (int i = 0; i < m_StoredCardDataList.Count; i++)
			{
				Card3dUIGroup cardUI = CSingleton<Card3dUISpawner>.Instance.GetCardUI();
				InteractableCard3d component = ShelfManager.SpawnInteractableObject(EObjectType.Card3d).GetComponent<InteractableCard3d>();
				cardUI.m_IgnoreCulling = true;
				cardUI.SetSimplifyCardDistanceCull(isCull: false);
				cardUI.m_CardUI.SetFoilCullListVisibility(isActive: true);
				cardUI.m_CardUI.ResetFarDistanceCull();
				cardUI.m_CardUI.SetCardUI(m_Card3dUIRevealList[i].m_CardUI.GetCardData());
				cardUI.transform.position = m_StoredCardStartPosList[i].position;
				cardUI.transform.rotation = m_StoredCardStartPosList[i].rotation;
				component.SetCardUIFollow(cardUI);
				component.SetEnableCollision(isEnable: false);
				cardUI.m_IgnoreCulling = false;
				component.transform.position = m_StoredCardStartPosList[i].position;
				component.transform.rotation = m_StoredCardStartPosList[i].rotation;
				m_StoredCardList.Add(component);
			}
		}
		yield return new WaitForSeconds(0.15f);
		if (m_StoredCardList.Count > 0)
		{
			if (m_HoldCardAtEnd)
			{
				CSingleton<InteractionPlayerController>.Instance.EnterHoldCardMode();
				for (int j = 0; j < m_StoredCardList.Count; j++)
				{
					if (m_StoredCardDataList[j].cardGrade > 0)
					{
						CPlayerData.RemoveGradedCard(m_StoredCardDataList[j]);
					}
					else
					{
						CPlayerData.ReduceCard(m_StoredCardDataList[j], 1);
					}
					InteractionPlayerController.AddHoldCard(m_StoredCardList[j]);
				}
			}
			m_StoredCardList.Clear();
		}
		m_StoredCardDataList.Clear();
		AchievementManager.OnCheckGemMintCardCount(CPlayerData.m_GameReportDataCollectPermanent.gemMintCardObtained);
		AchievementManager.OnCheckCollectedGradedCardSet();
	}

	private void Update()
	{
		m_IsAutoFire = false;
		if (!m_IsScreenActive)
		{
			return;
		}
		if (InputManager.GetKeyDownAction(EGameAction.OpenPack))
		{
			m_IsAutoFireKeydown = true;
		}
		if (InputManager.GetKeyUpAction(EGameAction.OpenPack))
		{
			m_IsAutoFireKeydown = false;
		}
		if (m_IsAutoFireKeydown)
		{
			m_AutoFireTimer += Time.deltaTime;
			if (m_AutoFireTimer >= 0.05f)
			{
				m_AutoFireTimer = 0f;
				m_IsAutoFire = true;
			}
		}
		else if (m_AutoFireTimer > 0f)
		{
			m_AutoFireTimer = 0f;
			m_IsAutoFire = true;
		}
		if (m_StateIndex == 0)
		{
			m_StateTimer += Time.deltaTime * m_MultiplierStateTimer;
			if (!m_StateRunOnce && m_StateTimer > 1.5f)
			{
				m_StateRunOnce = true;
				if (!m_Card3dUISequencedList[m_Card3dUISequencedList.Count - 1].gameObject.activeSelf)
				{
					m_RevalCard3dUIList[0].gameObject.SetActive(value: true);
					m_CardAnimList[0].Play("RevealGradeCardSingleIdle");
				}
			}
			if (!(m_StateTimer > 2.2f))
			{
				return;
			}
			m_StateTimer = 0f;
			m_StateIndex++;
			m_StateRunOnce = false;
			for (int i = 0; i < m_Card3dUIList.Count; i++)
			{
				m_Card3dUIList[i].gameObject.SetActive(value: false);
			}
			if (m_StoredCardDataList.Count > 1)
			{
				for (int j = 0; j < m_RevalCard3dUIList.Count; j++)
				{
					m_RevalCard3dUIList[j].gameObject.SetActive(value: true);
					m_RevalCard3dUIList[j].m_CardUI.SetCardUI(m_Card3dUIRevealList[j].m_CardUI.GetCardData());
					m_RevalCard3dUIList[j].transform.position = m_RevalCardPosList[j].position;
				}
			}
			else
			{
				m_RevalCard3dUIList[0].gameObject.SetActive(value: true);
				m_RevalCard3dUIList[0].m_CardUI.SetCardUI(m_Card3dUIRevealList[0].m_CardUI.GetCardData());
				m_RevalCard3dUIList[0].transform.position = m_RevalCardPosList[0].position;
			}
		}
		else if (m_StateIndex == 1)
		{
			if (m_IsAutoFire || (!m_IsGetHighValueCard && CSingleton<CGameManager>.Instance.m_OpenPacAutoNextCard))
			{
				int num = m_CurrentOpenedCardIndex % 2;
				int index = 1 - num;
				m_CardAnimList[index].transform.position = m_RevalCardPosList[num].position;
				m_CardAnimList[index].Play("RevealGradeCardSingleIdle");
				m_CardAnimList[num].Rewind();
				m_CardAnimList[num].Play("RevealGradeCardSingle");
				m_StateTimer = 0f;
				m_StateIndex++;
				if (m_CurrentOpenedCardIndex + 1 >= m_StoredCardDataList.Count)
				{
					m_RevalCard3dUIList[(m_CurrentOpenedCardIndex + 1) % 2].gameObject.SetActive(value: false);
				}
			}
		}
		else if (m_StateIndex == 2)
		{
			int num2 = m_CurrentOpenedCardIndex % 2;
			int index2 = 1 - num2;
			m_StateTimer += Time.deltaTime * m_MultiplierStateTimer;
			if (!m_StateRunOnce && m_StateTimer > 0.5f)
			{
				m_StateRunOnce = true;
				int num3 = Random.Range(0, 3);
				float num4 = 0.002f * (float)m_CurrentOpenedCardIndex;
				float num5 = 0.001f * (float)m_CurrentOpenedCardIndex;
				switch (num3)
				{
				case 0:
					SoundManager.PlayAudio("SFX_CardReveal1", 0.6f + num5, 1f + num4);
					break;
				case 1:
					SoundManager.PlayAudio("SFX_CardReveal2", 0.6f + num5, 1f + num4);
					break;
				default:
					SoundManager.PlayAudio("SFX_CardReveal3", 0.6f + num5, 1f + num4);
					break;
				}
				if (m_RevalCard3dUIList[m_CurrentOpenedCardIndex % 2].m_CardUI.GetCardData().cardGrade >= 10)
				{
					m_HighValueCardIcon.SetActive(value: true);
					m_IsGetHighValueCard = true;
					SoundManager.PlayAudio("SFX_FinalizeCard", 0.6f, 1.2f);
				}
				CardData cardData = new CardData();
				cardData.CopyData(m_RevalCard3dUIList[m_CurrentOpenedCardIndex % 2].m_CardUI.GetCardData());
				cardData.cardGrade = 0;
				float cardMarketPrice = CPlayerData.GetCardMarketPrice(cardData);
				float cardMarketPrice2 = CPlayerData.GetCardMarketPrice(m_RevalCard3dUIList[m_CurrentOpenedCardIndex % 2].m_CardUI.GetCardData());
				m_CardOpeningSequenceUI.ShowGradedCardValue(cardMarketPrice, cardMarketPrice2);
			}
			if (!(m_StateTimer > 1f))
			{
				return;
			}
			m_CardAnimList[num2].Play("RevealGradeCardSingleRevealedIdle");
			if (m_IsAutoFire || (!m_IsGetHighValueCard && CSingleton<CGameManager>.Instance.m_OpenPacAutoNextCard))
			{
				m_StateRunOnce = false;
				m_StateTimer = 0f;
				m_StateIndex++;
				m_CardAnimList[num2].Play("RevealGradeCardSingleExit");
				m_CardAnimList[index2].transform.position = m_RevalCardPosList[num2].position;
				m_HighValueCardIcon.SetActive(value: false);
				m_IsGetHighValueCard = false;
				m_CurrentOpenedCardIndex++;
				num2 = m_CurrentOpenedCardIndex % 2;
				if (m_CurrentOpenedCardIndex >= m_StoredCardDataList.Count)
				{
					m_RevalCard3dUIList[num2].gameObject.SetActive(value: false);
				}
				else
				{
					m_RevalCard3dUIList[num2].m_CardUI.SetCardUI(m_Card3dUIRevealList[m_CurrentOpenedCardIndex].m_CardUI.GetCardData());
				}
			}
		}
		else if (m_StateIndex == 3)
		{
			m_StateTimer += Time.deltaTime * m_MultiplierStateTimer;
			if (m_StateTimer > 0.35f)
			{
				m_StateTimer = 0f;
				if (m_CurrentOpenedCardIndex >= m_StoredCardDataList.Count)
				{
					m_StateIndex = 4;
				}
				else
				{
					m_StateIndex = 1;
				}
				m_CardOpeningSequenceUI.HideGradedCardValue();
			}
		}
		else if (m_StateIndex == 4)
		{
			StartCoroutine(CardRevealEnd());
			m_StateIndex++;
		}
	}
}
