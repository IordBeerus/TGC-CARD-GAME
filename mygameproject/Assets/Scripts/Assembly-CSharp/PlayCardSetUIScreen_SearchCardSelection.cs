using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;

public class PlayCardSetUIScreen_SearchCardSelection : UIScreenBase
{
	public List<PlayCardSearchSelectionCardUI> m_SearchSelectionCardUIList;

	public TextMeshProUGUI m_DescriptionText;

	public CanvasGroup m_CanvasGrp;

	public Transform m_CardTopParentGrp;

	public Transform m_CardBtmParentGrp;

	public Transform m_CardSliderDistanceCheckL;

	public Transform m_CardSliderDistanceCheckR;

	public Transform m_CardSelectionGlowGrpParent;

	public GameObject m_CardSelectionGlowGrpPrefab;

	public TextMeshProUGUI m_NoValidCardSelectionText;

	public List<PlayCardSearchEmptySlot> m_PlayCardSearchEmptySlotList;

	public List<PlayCardSearchSelectionCardUI> m_SelectedCardUIDisplayList;

	private List<PlayCardSearchSelectionCardUI> m_ActiveSelectedCardUIDisplayList = new List<PlayCardSearchSelectionCardUI>();

	public Transform m_SelectedCardLerpPosLocator;

	private PlayTableGame m_PlayTableGame;

	private bool m_CanActionResolve;

	private int m_CardSelectAmount;

	private EActionResolveCardCondition m_CardSelectCondition;

	private List<CardData> m_CardDataList = new List<CardData>();

	public List<int> m_ValidCardDataIndexList = new List<int>();

	public List<int> m_CardDataIndexList = new List<int>();

	public List<int> m_SelectedCardDataIndexList = new List<int>();

	private List<GameObject> m_CardSelectionGlowGrpList = new List<GameObject>();

	private bool m_MustFufillCount;

	public bool m_MouseWheelScrollInverted = true;

	public bool m_CanSlide;

	private bool m_IsShowingCanvasGrpAlpha;

	private bool m_IsHidingCanvasGrpAlpha;

	public int m_CurrentScrollIndex;

	private int m_LastScrollIndex;

	public float m_PosX;

	private float m_LerpPosX;

	public float m_MinPosX = -10000f;

	public float m_MaxPosX = 10000f;

	private float m_CardSliderRangeDistance = 0.9f;

	private float m_CardIndexSliderRangeMax = 0.3f;

	private float m_PosSpreadAmount = 400f;

	public float m_ScrollSpeedMultiplier = 1f;

	public float m_MouseWheelScrollSpeed = 0.15f;

	public float m_GamepadScrollSpeed = 1f;

	private float m_CanvasGrpAlphaLerpTimer;

	public List<PlayCardSearchSelectionCardUI> m_ActiveSearchSelectionCardUIList = new List<PlayCardSearchSelectionCardUI>();

	private List<int> m_FinishLerpShowCardUIVisibilityIndexList = new List<int>();

	public void Init(PlayTableGame playTableGame)
	{
		m_PlayTableGame = playTableGame;
		for (int i = 0; i < m_SearchSelectionCardUIList.Count; i++)
		{
			m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - i - 1].gameObject.SetActive(value: false);
			m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - i - 1].Init(this, i, canInteract: true);
		}
		for (int j = 0; j < m_CardSelectionGlowGrpParent.childCount; j++)
		{
			m_CardSelectionGlowGrpList.Add(m_CardSelectionGlowGrpParent.GetChild(j).gameObject);
		}
		for (int k = 0; k < m_PlayCardSearchEmptySlotList.Count; k++)
		{
			m_PlayCardSearchEmptySlotList[k].gameObject.SetActive(value: false);
			m_PlayCardSearchEmptySlotList[k].Init(this, k);
		}
		for (int l = 0; l < m_SelectedCardUIDisplayList.Count; l++)
		{
			m_SelectedCardUIDisplayList[l].gameObject.SetActive(value: false);
			m_SelectedCardUIDisplayList[l].Init(this, l, canInteract: false);
		}
	}

	protected override void RunUpdate()
	{
		if (InputManager.GetKeyUpAction(EGameAction.Jump))
		{
			OnPressConfirmButton();
			return;
		}
		base.RunUpdate();
		EvaluateScreenDrag();
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < m_ActiveSearchSelectionCardUIList.Count; i++)
		{
			float num = (m_CardIndexSliderRangeMax * (float)(i + 1) - m_LerpPosX) / m_CardSliderRangeDistance;
			zero.x = Mathf.Lerp(0f - m_PosSpreadAmount, m_PosSpreadAmount, num);
			if (num < 0.45f)
			{
				if (!m_ActiveSearchSelectionCardUIList[i].IsBtmLayer())
				{
					m_ActiveSearchSelectionCardUIList[i].SetIsBtmLayer(isBtmLayer: true);
					m_ActiveSearchSelectionCardUIList[i].transform.SetParent(m_CardBtmParentGrp, true);
				}
			}
			else if (m_ActiveSearchSelectionCardUIList[i].IsBtmLayer())
			{
				m_ActiveSearchSelectionCardUIList[i].SetIsBtmLayer(isBtmLayer: false);
				m_ActiveSearchSelectionCardUIList[i].transform.SetParent(m_CardTopParentGrp, true);
			}
			m_ActiveSearchSelectionCardUIList[i].SetTargetLerpPos(zero, isHideAfterFinishLerp: false, 20f);
		}
		m_CurrentScrollIndex = Mathf.FloorToInt(m_PosX / m_CardIndexSliderRangeMax - m_CardIndexSliderRangeMax / 2f);
		m_CurrentScrollIndex = Mathf.Clamp(m_CurrentScrollIndex + 1, 0, m_ActiveSearchSelectionCardUIList.Count - 1);
		if (m_LastScrollIndex != m_CurrentScrollIndex)
		{
			m_LastScrollIndex = m_CurrentScrollIndex;
			for (int j = 0; j < m_ActiveSearchSelectionCardUIList.Count; j++)
			{
				if (j < m_CurrentScrollIndex + 4 && j > m_CurrentScrollIndex - 4)
				{
					m_ActiveSearchSelectionCardUIList[j].m_CardUI.gameObject.SetActive(value: true);
				}
				else
				{
					m_ActiveSearchSelectionCardUIList[j].m_CardUI.gameObject.SetActive(value: false);
				}
			}
		}
		if (m_IsShowingCanvasGrpAlpha)
		{
			m_CanvasGrpAlphaLerpTimer += Time.deltaTime * 5f;
			m_CanvasGrp.alpha = Mathf.Lerp(0f, 1f, m_CanvasGrpAlphaLerpTimer);
			if (m_CanvasGrpAlphaLerpTimer >= 1f)
			{
				m_IsShowingCanvasGrpAlpha = false;
				m_CanvasGrpAlphaLerpTimer = 1f;
			}
		}
		else if (m_IsHidingCanvasGrpAlpha)
		{
			m_CanvasGrpAlphaLerpTimer -= Time.deltaTime * 5f;
			m_CanvasGrp.alpha = Mathf.Lerp(0f, 1f, m_CanvasGrpAlphaLerpTimer);
			if (m_CanvasGrpAlphaLerpTimer <= 0f)
			{
				m_IsShowingCanvasGrpAlpha = false;
				m_CanvasGrpAlphaLerpTimer = 0f;
			}
		}
	}

	protected void EvaluateScreenDrag()
	{
		m_PosX -= CSingleton<TouchManager>.Instance.m_DragRatioX * m_ScrollSpeedMultiplier;
		if (m_MouseWheelScrollInverted)
		{
			m_PosX += Input.mouseScrollDelta.y * m_MouseWheelScrollSpeed * m_ScrollSpeedMultiplier;
			if (!CSingleton<CGameManager>.Instance.m_DisableController && CSingleton<InputManager>.Instance.m_IsControllerActive)
			{
				m_PosX += InputManager.GetRightStickValue().y * m_GamepadScrollSpeed * m_ScrollSpeedMultiplier;
			}
		}
		else
		{
			m_PosX -= Input.mouseScrollDelta.y * m_MouseWheelScrollSpeed * m_ScrollSpeedMultiplier;
			if (!CSingleton<CGameManager>.Instance.m_DisableController && CSingleton<InputManager>.Instance.m_IsControllerActive)
			{
				m_PosX -= InputManager.GetRightStickValue().y * m_GamepadScrollSpeed * m_ScrollSpeedMultiplier;
			}
		}
		m_PosX = Mathf.Clamp(m_PosX, m_MinPosX, m_MaxPosX);
		if (TouchManager.IsSnappingToFinger())
		{
			m_PosX = m_LerpPosX;
		}
		m_LerpPosX = Mathf.Lerp(m_LerpPosX, m_PosX, Time.deltaTime * CSingleton<TouchManager>.Instance.m_LerpSpeed * 2f);
	}

	private void SlideToCardIndex(int cardIndex)
	{
		m_PosX = m_CardIndexSliderRangeMax * (float)cardIndex - m_CardIndexSliderRangeMax / 2f;
	}

	public void ShowSearchCardSelection(List<CardData> cardDataList, int cardSelectAmount, bool mustFufillCount, EActionResolveCardCondition condition, List<EMonsterType> specificMonsterTypeList = null)
	{
		m_MustFufillCount = mustFufillCount;
		HideAllCardGlow();
		m_MinPosX = 0f - (m_CardSliderRangeDistance - m_CardIndexSliderRangeMax);
		m_MaxPosX = m_CardIndexSliderRangeMax * (float)cardDataList.Count;
		m_PosX = (0f - m_CardIndexSliderRangeMax) / 2f;
		m_LerpPosX = m_PosX;
		m_PosSpreadAmount = (m_CardSliderDistanceCheckL.transform.position - m_CardSliderDistanceCheckR.transform.position).magnitude;
		m_PosSpreadAmount = Mathf.Clamp(m_PosSpreadAmount, 330f, 400f);
		m_ActiveSelectedCardUIDisplayList.Clear();
		m_ActiveSearchSelectionCardUIList.Clear();
		m_SelectedCardDataIndexList.Clear();
		m_ValidCardDataIndexList.Clear();
		m_CardDataIndexList.Clear();
		m_CardDataList = cardDataList;
		for (int i = 0; i < m_CardDataList.Count; i++)
		{
			if (m_PlayTableGame.IsCardDataConditionValid(m_CardDataList[i], condition, specificMonsterTypeList))
			{
				m_ValidCardDataIndexList.Add(i);
			}
			else
			{
				m_CardDataIndexList.Add(i);
			}
		}
		m_CardSelectAmount = cardSelectAmount;
		m_CardSelectCondition = condition;
		for (int num = m_SearchSelectionCardUIList.Count - 1; num >= 0; num--)
		{
			m_SearchSelectionCardUIList[num].PreSetVisibility(isVisible: false);
			m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - num - 1].transform.SetParent(m_CardBtmParentGrp, true);
		}
		int num2 = m_SearchSelectionCardUIList.Count - 1;
		for (int j = 0; j < m_ValidCardDataIndexList.Count; j++)
		{
			m_SearchSelectionCardUIList[num2].SetCardUI(m_CardDataList[m_ValidCardDataIndexList[j]]);
			m_SearchSelectionCardUIList[num2].PreSetVisibility(isVisible: true);
			m_ActiveSearchSelectionCardUIList.Add(m_SearchSelectionCardUIList[num2]);
			ShowCardGlow(m_SearchSelectionCardUIList[num2]);
			num2--;
		}
		for (int k = 0; k < m_CardDataIndexList.Count; k++)
		{
			m_SearchSelectionCardUIList[num2].SetCardUI(m_CardDataList[m_CardDataIndexList[k]]);
			m_SearchSelectionCardUIList[num2].PreSetVisibility(isVisible: true);
			m_ActiveSearchSelectionCardUIList.Add(m_SearchSelectionCardUIList[num2]);
			num2--;
		}
		for (int l = 0; l < m_SearchSelectionCardUIList.Count; l++)
		{
			m_SearchSelectionCardUIList[l].SetIsBtmLayer(isBtmLayer: false);
			m_SearchSelectionCardUIList[l].transform.SetParent(m_CardTopParentGrp, true);
			m_SearchSelectionCardUIList[l].SetTargetLerpPos(Vector3.zero, isHideAfterFinishLerp: false, 20f);
			m_SearchSelectionCardUIList[l].transform.localPosition = Vector3.zero;
			m_SearchSelectionCardUIList[l].UpdateVisibility();
		}
		m_LastScrollIndex = -1;
		m_CurrentScrollIndex = Mathf.FloorToInt(m_PosX / m_CardIndexSliderRangeMax - m_CardIndexSliderRangeMax / 2f);
		m_CurrentScrollIndex = Mathf.Clamp(m_CurrentScrollIndex + 1, 0, m_ActiveSearchSelectionCardUIList.Count - 1);
		for (int m = 0; m < m_PlayCardSearchEmptySlotList.Count; m++)
		{
			m_PlayCardSearchEmptySlotList[m].gameObject.SetActive(value: false);
		}
		for (int n = 0; n < m_CardSelectAmount; n++)
		{
			m_PlayCardSearchEmptySlotList[n].gameObject.SetActive(value: true);
		}
		for (int num3 = 0; num3 < m_SelectedCardUIDisplayList.Count; num3++)
		{
			m_SelectedCardUIDisplayList[num3].gameObject.SetActive(value: false);
		}
		m_NoValidCardSelectionText.enabled = false;
		if (cardDataList.Count == 0)
		{
			m_NoValidCardSelectionText.enabled = true;
		}
		if (m_ValidCardDataIndexList.Count == 0)
		{
			m_DescriptionText.text = LocalizationManager.GetTranslation("No valid selection");
		}
		OpenScreen();
	}

	public void OnClickEmptySlotUI(int index)
	{
		if (m_SelectedCardDataIndexList.Count <= index)
		{
			return;
		}
		SoundManager.PlayAudio("PlayCard_SelectCard", 0.2f);
		HideAllCardGlow();
		PlayCardSearchSelectionCardUI playCardSearchSelectionCardUI = m_ActiveSelectedCardUIDisplayList[index];
		m_SelectedCardLerpPosLocator.transform.position = m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - 1].transform.position;
		playCardSearchSelectionCardUI.transform.position = m_PlayCardSearchEmptySlotList[index].transform.position;
		playCardSearchSelectionCardUI.SetTargetLerpPos(m_SelectedCardLerpPosLocator.transform.localPosition, isHideAfterFinishLerp: true, 5f);
		m_ValidCardDataIndexList.Insert(0, m_SelectedCardDataIndexList[index]);
		m_SelectedCardDataIndexList.RemoveAt(index);
		m_ActiveSelectedCardUIDisplayList.RemoveAt(index);
		for (int i = 0; i < m_ActiveSelectedCardUIDisplayList.Count; i++)
		{
			if (i >= index)
			{
				m_SelectedCardLerpPosLocator.transform.position = m_PlayCardSearchEmptySlotList[i].transform.position;
				m_ActiveSelectedCardUIDisplayList[i].SetTargetLerpPos(m_SelectedCardLerpPosLocator.transform.localPosition, isHideAfterFinishLerp: false, 10f);
			}
		}
		m_ActiveSearchSelectionCardUIList.Clear();
		List<Vector3> list = new List<Vector3>();
		for (int num = m_SearchSelectionCardUIList.Count - 1; num >= 0; num--)
		{
			m_SearchSelectionCardUIList[num].PreSetVisibility(isVisible: false);
			list.Add(m_SearchSelectionCardUIList[num].transform.localPosition);
		}
		List<int> list2 = new List<int>();
		for (int j = 0; j < m_ValidCardDataIndexList.Count; j++)
		{
			list2.Add(m_ValidCardDataIndexList[j]);
		}
		for (int k = 0; k < m_CardDataIndexList.Count; k++)
		{
			list2.Add(m_CardDataIndexList[k]);
		}
		for (int l = 0; l < list2.Count; l++)
		{
			if (l > index && list.Count > l - 1)
			{
				m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - l - 1].transform.localPosition = list[l - 1];
			}
			m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - l - 1].SetCardUI(m_CardDataList[list2[l]]);
			m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - l - 1].PreSetVisibility(isVisible: true);
			m_ActiveSearchSelectionCardUIList.Add(m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - l - 1]);
			if (l < m_ValidCardDataIndexList.Count)
			{
				ShowCardGlow(m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - l - 1]);
			}
		}
		m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - 1].PreSetVisibility(isVisible: false);
		m_FinishLerpShowCardUIVisibilityIndexList.Add(m_SearchSelectionCardUIList.Count - 1);
		for (int num2 = m_SearchSelectionCardUIList.Count - 1; num2 >= 0; num2--)
		{
			m_SearchSelectionCardUIList[num2].UpdateVisibility();
		}
	}

	public void OnFinishLerp()
	{
		if (m_FinishLerpShowCardUIVisibilityIndexList.Count > 0)
		{
			m_SearchSelectionCardUIList[m_FinishLerpShowCardUIVisibilityIndexList[0]].PreSetVisibility(isVisible: true);
			m_SearchSelectionCardUIList[m_FinishLerpShowCardUIVisibilityIndexList[0]].UpdateVisibility();
			m_FinishLerpShowCardUIVisibilityIndexList.RemoveAt(0);
		}
	}

	public void OnClickCardUI(int index)
	{
		if (m_SelectedCardDataIndexList.Count >= m_CardSelectAmount || index >= m_ValidCardDataIndexList.Count)
		{
			return;
		}
		SoundManager.PlayAudio("PlayCard_SelectCard", 0.2f);
		HideAllCardGlow();
		m_SelectedCardLerpPosLocator.transform.position = m_PlayCardSearchEmptySlotList[m_SelectedCardDataIndexList.Count].transform.position;
		PlayCardSearchSelectionCardUI selectedCardUIDisplay = GetSelectedCardUIDisplay();
		selectedCardUIDisplay.transform.position = m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - index - 1].transform.position;
		selectedCardUIDisplay.SetTargetLerpPos(m_SelectedCardLerpPosLocator.transform.localPosition, isHideAfterFinishLerp: false, 13f);
		selectedCardUIDisplay.m_CardUI.SetCardUI(m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - index - 1].m_CardUI.GetCardData());
		selectedCardUIDisplay.gameObject.SetActive(value: true);
		m_ActiveSelectedCardUIDisplayList.Add(selectedCardUIDisplay);
		m_SelectedCardDataIndexList.Add(m_ValidCardDataIndexList[index]);
		m_ValidCardDataIndexList.RemoveAt(index);
		m_ActiveSearchSelectionCardUIList.Clear();
		List<Vector3> list = new List<Vector3>();
		for (int num = m_SearchSelectionCardUIList.Count - 1; num >= 0; num--)
		{
			m_SearchSelectionCardUIList[num].PreSetVisibility(isVisible: false);
			list.Add(m_SearchSelectionCardUIList[num].transform.localPosition);
		}
		List<int> list2 = new List<int>();
		for (int i = 0; i < m_ValidCardDataIndexList.Count; i++)
		{
			list2.Add(m_ValidCardDataIndexList[i]);
		}
		for (int j = 0; j < m_CardDataIndexList.Count; j++)
		{
			list2.Add(m_CardDataIndexList[j]);
		}
		for (int k = 0; k < list2.Count; k++)
		{
			if (k >= index && list.Count > k + 1)
			{
				m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - k - 1].transform.localPosition = list[k + 1];
			}
			m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - k - 1].SetCardUI(m_CardDataList[list2[k]]);
			m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - k - 1].PreSetVisibility(isVisible: true);
			m_ActiveSearchSelectionCardUIList.Add(m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - k - 1]);
			if (k < m_ValidCardDataIndexList.Count)
			{
				ShowCardGlow(m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - k - 1]);
			}
		}
		for (int num2 = m_SearchSelectionCardUIList.Count - 1; num2 >= 0; num2--)
		{
			m_SearchSelectionCardUIList[num2].UpdateVisibility();
		}
		m_MaxPosX = m_CardIndexSliderRangeMax * (float)m_ActiveSearchSelectionCardUIList.Count;
	}

	public void OnPressConfirmButton()
	{
		if (!m_MustFufillCount || m_SelectedCardDataIndexList.Count >= m_CardSelectAmount || m_ValidCardDataIndexList.Count <= 0)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < m_ValidCardDataIndexList.Count; i++)
			{
				list.Add(m_ValidCardDataIndexList[i]);
			}
			for (int j = 0; j < m_CardDataIndexList.Count; j++)
			{
				list.Add(m_CardDataIndexList[j]);
			}
			m_PlayTableGame.OnPressConfirmSearchCardSelection(m_SelectedCardDataIndexList, list, !m_MustFufillCount || m_CardSelectAmount > 0);
			SoundManager.GenericConfirm();
		}
	}

	public void OnPressPreviousButton()
	{
		m_LastScrollIndex = m_CurrentScrollIndex;
		m_CurrentScrollIndex = Mathf.Clamp(m_CurrentScrollIndex - 1, 0, m_ActiveSearchSelectionCardUIList.Count - 1);
		SlideToCardIndex(m_CurrentScrollIndex);
	}

	public void OnPressNextButton()
	{
		m_LastScrollIndex = m_CurrentScrollIndex;
		m_CurrentScrollIndex = Mathf.Clamp(m_CurrentScrollIndex + 1, 0, m_ActiveSearchSelectionCardUIList.Count - 1);
		SlideToCardIndex(m_CurrentScrollIndex);
	}

	public void OnHoverEnterCardUI(PlayCardSearchSelectionCardUI cardUI)
	{
		m_PlayTableGame.OnHoverEnterCardUI(cardUI);
	}

	public void OnHoverExitCardUI(PlayCardSearchSelectionCardUI cardUI)
	{
		m_PlayTableGame.OnHoverExitCardUI();
	}

	public void OnHoverEnterEmptySlotUI(int index)
	{
		if (m_ActiveSelectedCardUIDisplayList.Count > index)
		{
			m_PlayTableGame.OnHoverEnterCardUI(m_ActiveSelectedCardUIDisplayList[index]);
		}
	}

	public void OnHoverExitEmptySlotUI(int index)
	{
		if (m_ActiveSelectedCardUIDisplayList.Count > index)
		{
			m_PlayTableGame.OnHoverExitCardUI();
		}
	}

	public void OnHoverEnterInfoBtn()
	{
	}

	public void OnHoverExitInfoBtn()
	{
	}

	public void OnClickInspectButton()
	{
		m_PlayTableGame.OpenScreenInspectBoard();
	}

	public void SetDescriptionText(string text)
	{
		m_DescriptionText.text = text;
	}

	public void OnClickGamepadMiddleSelection()
	{
		if (m_CurrentScrollIndex >= 0)
		{
			OnClickCardUI(m_CurrentScrollIndex);
		}
	}

	public void OnHoverEnterGamepadMiddleSelection()
	{
		if (m_CurrentScrollIndex >= 0)
		{
			OnHoverEnterCardUI(m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - m_CurrentScrollIndex - 1]);
		}
	}

	public void OnHoverExitGamepadMiddleSelection()
	{
		if (m_CurrentScrollIndex >= 0)
		{
			OnHoverExitCardUI(m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - m_CurrentScrollIndex - 1]);
		}
	}

	public void OnGamepadSelectionGoLeft()
	{
		if (m_CurrentScrollIndex >= 0)
		{
			OnPressPreviousButton();
			OnHoverEnterCardUI(m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - m_CurrentScrollIndex - 1]);
		}
	}

	public void OnGamepadSelectionGoRight()
	{
		if (m_CurrentScrollIndex >= 0)
		{
			OnPressNextButton();
			OnHoverEnterCardUI(m_SearchSelectionCardUIList[m_SearchSelectionCardUIList.Count - m_CurrentScrollIndex - 1]);
		}
	}

	private void ShowCardGlow(PlayCardSearchSelectionCardUI card)
	{
		GameObject cardSelectionGlowGrp = GetCardSelectionGlowGrp();
		cardSelectionGlowGrp.transform.SetParent(card.m_BtmLayerParentGrp.transform, true);
		cardSelectionGlowGrp.transform.localPosition = new Vector3(-4f, 0f, 0f);
		Quaternion localRotation = new Quaternion
		{
			eulerAngles = new Vector3(0f, 0f, 180f)
		};
		cardSelectionGlowGrp.transform.localRotation = localRotation;
		cardSelectionGlowGrp.transform.localScale = new Vector3(0.505f, 0.515f, 0.5f);
	}

	private void HideCardGlow(PlayCardSearchSelectionCardUI card)
	{
		if ((bool)card && card.m_BtmLayerParentGrp.transform.childCount > 0)
		{
			HideCardSelectionGlowGrp(card.m_BtmLayerParentGrp.transform.GetChild(0).gameObject);
		}
	}

	private GameObject GetCardSelectionGlowGrp()
	{
		for (int i = 0; i < m_CardSelectionGlowGrpList.Count; i++)
		{
			if (!m_CardSelectionGlowGrpList[i].activeSelf)
			{
				m_CardSelectionGlowGrpList[i].SetActive(value: true);
				return m_CardSelectionGlowGrpList[i];
			}
		}
		GameObject gameObject = Object.Instantiate(m_CardSelectionGlowGrpPrefab, new Vector3(0f, 0f, 0f), Quaternion.identity, m_CardSelectionGlowGrpParent);
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.name = "CardSelectionGlowGrp_" + m_CardSelectionGlowGrpList.Count;
		gameObject.gameObject.SetActive(value: true);
		m_CardSelectionGlowGrpList.Add(gameObject);
		return gameObject;
	}

	private void HideCardSelectionGlowGrp(GameObject cardSelectionGlowGrp)
	{
		if (cardSelectionGlowGrp == null)
		{
			return;
		}
		for (int i = 0; i < m_CardSelectionGlowGrpList.Count; i++)
		{
			if (m_CardSelectionGlowGrpList[i] == cardSelectionGlowGrp)
			{
				m_CardSelectionGlowGrpList[i].SetActive(value: false);
				m_CardSelectionGlowGrpList[i].transform.SetParent(m_CardSelectionGlowGrpParent, true);
				break;
			}
		}
	}

	private void HideAllCardGlow()
	{
		for (int i = 0; i < m_CardSelectionGlowGrpList.Count; i++)
		{
			m_CardSelectionGlowGrpList[i].SetActive(value: false);
			m_CardSelectionGlowGrpList[i].transform.SetParent(m_CardSelectionGlowGrpParent, true);
		}
	}

	public void SetGameUIVisible(bool isVisible)
	{
		m_CanvasGrp.interactable = isVisible;
		m_CanvasGrp.blocksRaycasts = isVisible;
		if (isVisible)
		{
			if (m_CanvasGrp.alpha != 1f)
			{
				m_IsShowingCanvasGrpAlpha = true;
				m_IsHidingCanvasGrpAlpha = false;
			}
		}
		else if (m_CanvasGrp.alpha != 0f)
		{
			m_IsShowingCanvasGrpAlpha = false;
			m_IsHidingCanvasGrpAlpha = true;
		}
	}

	public bool IsHidingCanvasGrpAlpha()
	{
		return m_IsHidingCanvasGrpAlpha;
	}

	private PlayCardSearchSelectionCardUI GetSelectedCardUIDisplay()
	{
		for (int i = 0; i < m_SelectedCardUIDisplayList.Count; i++)
		{
			if (!m_SelectedCardUIDisplayList[i].gameObject.activeSelf)
			{
				return m_SelectedCardUIDisplayList[i];
			}
		}
		return null;
	}
}
