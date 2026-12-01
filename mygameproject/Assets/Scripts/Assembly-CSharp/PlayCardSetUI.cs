using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayCardSetUI : MonoBehaviour
{
	public GameObject m_ScreenGrp;

	public Animation m_SetupAnim;

	public Animation m_HPDamagedAnim;

	public Animation m_TamerShieldDamagedAnim;

	public Transform m_UIGrp;

	public Transform m_FollowMouseGrp;

	public Transform m_PlayCardBtnGrpParent;

	public Transform m_CardSelectionGlowGrpParent;

	public Transform m_CardHorizontalLayoutSliderGrp;

	public Image m_HpSprite;

	public Image m_HpBorderSprite;

	public Transform m_OpponentHPOffsetGrp;

	public Color m_HPSpriteOpponentColor;

	public Color m_HPBorderSpriteOpponentColor;

	public List<Transform> m_OpponentFlip180UIList;

	public List<GameObject> m_OpponentHideObjectList;

	public GameObject m_TurnSelectUIGrp;

	public GameObject m_EmptyBtnArea;

	public GameObject m_CardSelectionGlowGrpPrefab;

	public GameObject m_ShieldGrp;

	public GameObject m_FreezeCounterGrp;

	public GameObject m_NoEvoGrp;

	public GameObject m_NoPlayEffectGrp;

	public GameObject m_DarkenPlaymatBG;

	public TextMeshProUGUI m_DeckCountText;

	public TextMeshProUGUI m_DiscardPileCountText;

	public TextMeshProUGUI m_HPText;

	public TextMeshProUGUI m_ShieldHPText;

	public TextMeshProUGUI m_FreezeCounterText;

	public List<TextMeshProUGUI> m_ElementAtkPowerTextList;

	public List<Animation> m_ElementAreaGlowAnimList;

	public List<Animation> m_ElementAreaSelectionGlowAnimList;

	public List<Animation> m_TurnSelectAreaAnimList;

	public List<GameObject> m_TurnSelectAreaFirstSecondListA;

	public List<GameObject> m_TurnSelectAreaFirstSecondListB;

	public List<GameObject> m_ElementAreaFrozenSlotList = new List<GameObject>();

	public List<PlayCardButtonGrp> m_PlayCardBtnGrpList;

	public ControllerButton m_ControllerButtonDiscardArea;

	public ControllerButton m_ControllerButtonEndTurnBtn;

	public Button m_EndTurnBtn;

	public InputTooltipUI m_EndTurnTooltipUI;

	public InputTooltipUI m_EndTurnTooltipUI_Gamepad;

	private List<GameObject> m_CardSelectionGlowGrpList = new List<GameObject>();

	private PlayCardSet m_PlayCardSet;

	private bool m_IsMouseDown;

	private bool m_IsLeftMouseDown;

	private bool m_IsRightMouseDown;

	private bool m_IsDragging;

	private bool m_IsShowingShield;

	private bool m_IsShowingFreezeCounter;

	private bool m_IsReleasingPlayCardButton;

	private int m_CurrentPlayCardIndex;

	private int m_ActiveCardCount;

	private float m_DragMouseMagnitude;

	private Vector3 m_BtnDownMousePos;

	public List<int> m_BaseAtkPowerList = new List<int>();

	public List<int> m_BoostAtkPowerList = new List<int>();

	public bool m_CanSlide;

	private bool m_LastCanSlide;

	public bool m_MouseWheelScrollInverted = true;

	public int m_CardCountSlideLimit = 5;

	private float m_PosX;

	private float m_LerpPosX;

	private float m_MinPosX = -1f;

	private float m_MaxPosX = 1f;

	public float m_ScrollSpeedMultiplier = 0.5f;

	public float m_PosSpreadAmount = 10f;

	public float m_CardSliderRangeDistance = 0.9f;

	public float m_CardIndexSliderRangeMax = 0.3f;

	public float m_MouseWheelScrollSpeed = 0.15f;

	private float m_GamepadScrollSpeed = 0.05f;

	public int m_CardCountSlideLimitMin = 3;

	public int m_CardCountSlideLimitMax = 10;

	public void Init(PlayCardSet playCardSet)
	{
		m_PlayCardSet = playCardSet;
		m_EmptyBtnArea.SetActive(m_PlayCardSet.m_IsPlayer);
		for (int i = 0; i < m_PlayCardBtnGrpList.Count; i++)
		{
			m_PlayCardBtnGrpList[i].m_BtnArea.SetActive(m_PlayCardSet.m_IsPlayer);
		}
		if (!m_PlayCardSet.m_IsPlayer)
		{
			Quaternion localRotation = new Quaternion
			{
				eulerAngles = new Vector3(0f, 0f, 180f)
			};
			for (int j = 0; j < m_OpponentFlip180UIList.Count; j++)
			{
				m_OpponentFlip180UIList[j].localRotation = localRotation;
			}
			m_OpponentHPOffsetGrp.localPosition = new Vector3(0f, -1.5f, 0f);
			m_HpSprite.color = m_HPSpriteOpponentColor;
			m_HpBorderSprite.color = m_HPBorderSpriteOpponentColor;
			for (int k = 0; k < m_OpponentHideObjectList.Count; k++)
			{
				m_OpponentHideObjectList[k].SetActive(value: false);
			}
		}
	}

	public void SetActive(bool isActive)
	{
		m_ScreenGrp.SetActive(isActive);
	}

	private void Awake()
	{
		for (int i = 0; i < m_PlayCardBtnGrpList.Count; i++)
		{
			m_PlayCardBtnGrpList[i].InitButton(this, i);
		}
		for (int j = 0; j < m_CardSelectionGlowGrpParent.childCount; j++)
		{
			m_CardSelectionGlowGrpList.Add(m_CardSelectionGlowGrpParent.GetChild(j).gameObject);
		}
		for (int k = 0; k < m_ElementAtkPowerTextList.Count; k++)
		{
			m_BaseAtkPowerList.Add(0);
			m_BoostAtkPowerList.Add(0);
		}
		m_UIGrp.gameObject.SetActive(value: false);
		m_DarkenPlaymatBG.SetActive(value: false);
		m_TurnSelectUIGrp.SetActive(value: false);
		m_ShieldGrp.SetActive(value: false);
		m_FreezeCounterGrp.SetActive(value: false);
		m_NoEvoGrp.SetActive(value: false);
		m_NoPlayEffectGrp.SetActive(value: false);
		SetFrozenSlotVisibility(isVisible: false);
	}

	private void Update()
	{
		if (!(m_PlayCardSet == null) && !(m_PlayCardSet.m_PlayTableGame == null) && m_PlayCardSet.m_PlayTableGame.IsPlayTableGameMode() && m_PlayCardSet.m_IsPlayer && !m_IsDragging)
		{
			if ((m_IsRightMouseDown && Input.GetMouseButtonUp(1)) || InputManager.GetKeyUpAction(EGameAction.OpenPhone))
			{
				m_PlayCardSet.DisplayCardInfo();
			}
			if (m_CanSlide)
			{
				EvaluateScreenDrag();
			}
			Vector3 zero = Vector3.zero;
			float num = (m_CardIndexSliderRangeMax - m_LerpPosX) / m_CardSliderRangeDistance;
			zero.x = m_PosSpreadAmount * num;
			m_CardHorizontalLayoutSliderGrp.transform.localPosition = zero;
		}
	}

	public void ResetSlider()
	{
		EvaluatePosXMinMax();
		m_PosX = (m_MaxPosX + m_MinPosX) / 2f;
		m_LerpPosX = m_PosX;
	}

	private void EvaluatePosXMinMax()
	{
		float num = (float)Screen.width / (float)Screen.height;
		m_CardCountSlideLimit = Mathf.RoundToInt(Mathf.Lerp(m_CardCountSlideLimitMin, m_CardCountSlideLimitMax, num - 1f));
		int num2 = m_ActiveCardCount - m_CardCountSlideLimit;
		if (num2 < 0)
		{
			num2 = 0;
		}
		m_MinPosX = 0f - m_CardIndexSliderRangeMax / 2f * (float)num2 + (m_CardSliderRangeDistance - m_CardIndexSliderRangeMax) / 2f;
		m_MaxPosX = m_CardIndexSliderRangeMax / 2f * (float)num2 + (m_CardSliderRangeDistance - m_CardIndexSliderRangeMax) / 2f;
		m_PosSpreadAmount = 0f;
		float num3 = 1.7777778f;
		if (num < num3 + 0.1f && num > num3 - 0.1f)
		{
			if (m_ActiveCardCount < 15)
			{
				m_PosSpreadAmount += 1.65f;
			}
			else if (m_ActiveCardCount < 23)
			{
				m_PosSpreadAmount += 0.75f;
			}
			else
			{
				m_PosSpreadAmount += 0.3f;
			}
		}
		for (int i = 0; i < m_ActiveCardCount; i++)
		{
			if (i > 20)
			{
				m_PosSpreadAmount += 0.02f;
			}
			else if (i > 15)
			{
				m_PosSpreadAmount += 0.05f;
			}
			else if (i > 10)
			{
				m_PosSpreadAmount += 0.15f;
			}
			else if (i > 8)
			{
				m_PosSpreadAmount += 0.35f;
			}
			else if (i > 5)
			{
				m_PosSpreadAmount += 0.5f;
			}
			else
			{
				m_PosSpreadAmount += 1.5f;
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
				m_PosX -= InputManager.GetRightStickValue().x * m_GamepadScrollSpeed * m_ScrollSpeedMultiplier;
			}
		}
		else
		{
			m_PosX -= Input.mouseScrollDelta.y * m_MouseWheelScrollSpeed * m_ScrollSpeedMultiplier;
			if (!CSingleton<CGameManager>.Instance.m_DisableController && CSingleton<InputManager>.Instance.m_IsControllerActive)
			{
				m_PosX += InputManager.GetRightStickValue().x * m_GamepadScrollSpeed * m_ScrollSpeedMultiplier;
			}
		}
		m_PosX = Mathf.Clamp(m_PosX, m_MinPosX, m_MaxPosX);
		if (TouchManager.IsSnappingToFinger())
		{
			m_PosX = m_LerpPosX;
		}
		m_LerpPosX = Mathf.Lerp(m_LerpPosX, m_PosX, Time.deltaTime * CSingleton<TouchManager>.Instance.m_LerpSpeed);
	}

	private void LateUpdate()
	{
		if (m_PlayCardSet == null || m_PlayCardSet.m_PlayTableGame == null || !m_PlayCardSet.m_PlayTableGame.IsPlayTableGameMode())
		{
			return;
		}
		base.transform.position = m_PlayCardSet.transform.position;
		base.transform.rotation = m_PlayCardSet.transform.rotation;
		if (Input.GetMouseButtonDown(0) || InputManager.GetKeyDownAction(EGameAction.MenuConfirm))
		{
			m_IsLeftMouseDown = true;
			m_IsRightMouseDown = false;
			m_IsReleasingPlayCardButton = false;
		}
		else if (Input.GetMouseButtonDown(1))
		{
			m_IsMouseDown = false;
			m_IsLeftMouseDown = false;
			m_IsRightMouseDown = true;
		}
		if (!m_PlayCardSet.m_IsPlayer)
		{
			return;
		}
		if (m_IsMouseDown && m_IsLeftMouseDown && !m_IsDragging && !CSingleton<InputManager>.Instance.m_IsControllerActive)
		{
			m_DragMouseMagnitude = (Input.mousePosition - m_BtnDownMousePos).magnitude;
			if (m_DragMouseMagnitude > 50f)
			{
				m_IsDragging = true;
				m_PlayCardSet.StartDragCardOnHand(m_CurrentPlayCardIndex);
			}
		}
		if (m_IsDragging)
		{
			Vector3 mousePosition = Input.mousePosition;
			mousePosition.z = 0.61f;
			Vector3 position = CSingleton<InteractionPlayerController>.Instance.m_Cam.ScreenToWorldPoint(mousePosition);
			m_FollowMouseGrp.transform.position = position;
			if (Input.GetMouseButtonUp(0))
			{
				OnReleasePlayCardButton(m_CurrentPlayCardIndex);
			}
		}
	}

	public void OnPressEmptyArea()
	{
		if (m_PlayCardSet.m_IsPlayer)
		{
			m_PlayCardSet.OnPressEmptyArea();
		}
	}

	public void OnPressPlayCardButton(int index)
	{
		m_IsMouseDown = true;
		m_IsDragging = false;
		m_BtnDownMousePos = Input.mousePosition;
		m_CurrentPlayCardIndex = index;
	}

	public void OnPressEndTurnButton()
	{
		m_PlayCardSet.OnPressEndTurn();
	}

	public void OnReleasePlayCardButton(int index)
	{
		if (m_IsReleasingPlayCardButton)
		{
			return;
		}
		if (m_IsDragging)
		{
			if (m_PlayCardSet.m_IsPlayer)
			{
				m_PlayCardSet.ReleaseDraggingCard();
			}
		}
		else if ((m_IsLeftMouseDown || CSingleton<InputManager>.Instance.m_IsControllerActive) && m_PlayCardSet.m_IsPlayer)
		{
			m_PlayCardSet.SelectCardOnHand(index);
		}
		m_IsMouseDown = false;
		m_IsDragging = false;
		m_IsReleasingPlayCardButton = true;
	}

	public void OnEnterPlayCardButtonArea(int index)
	{
		if (!m_PlayCardSet.m_IsPlayer || m_IsMouseDown)
		{
			return;
		}
		m_PlayCardSet.OnEnterPlayCardButtonArea(index);
		if (!CSingleton<InputManager>.Instance.m_IsControllerActive)
		{
			return;
		}
		int num = m_ActiveCardCount - m_CardCountSlideLimit;
		if (num > 0)
		{
			if (index < num)
			{
				m_PosX = Mathf.Lerp(m_MinPosX, (m_MaxPosX + m_MinPosX) / 2f, (float)index / (float)num);
			}
			else if (index > m_CardCountSlideLimit - 1)
			{
				m_PosX = Mathf.Lerp((m_MaxPosX + m_MinPosX) / 2f, m_MaxPosX, (float)(index - m_CardCountSlideLimit + 1) / (float)num);
			}
		}
	}

	public void OnExitPlayCardButtonArea(int index)
	{
		if (m_PlayCardSet.m_IsPlayer)
		{
			m_PlayCardSet.OnExitPlayCardButtonArea(index);
		}
	}

	public void OnEnterElementButtonArea(int index)
	{
		if (m_PlayCardSet.m_IsPlayer)
		{
			m_PlayCardSet.OnEnterElementButtonArea(index, isPlayer: true);
			return;
		}
		m_PlayCardSet.OnEnterElementButtonArea(index, isPlayer: false);
		GetPlayerPlayCardSetOnly().OnEnterEnemyElementButtonArea(index);
	}

	public void OnExitElementButtonArea(int index)
	{
		if (m_PlayCardSet.m_IsPlayer)
		{
			m_PlayCardSet.OnExitElementButtonArea(index, isPlayer: true);
			return;
		}
		m_PlayCardSet.OnExitElementButtonArea(index, isPlayer: false);
		GetPlayerPlayCardSetOnly().OnExitEnemyElementButtonArea(index);
	}

	public void OnClickElementButtonArea(int index)
	{
		if (m_IsLeftMouseDown || CSingleton<InputManager>.Instance.m_IsControllerActive)
		{
			m_PlayCardSet.OnClickElementButtonArea(index);
		}
	}

	public void OnEnterDiscardButtonArea()
	{
		if (m_PlayCardSet.m_IsPlayer)
		{
			m_PlayCardSet.OnEnterDiscardButtonArea(isPlayer: true);
		}
		else
		{
			m_PlayCardSet.OnEnterDiscardButtonArea(isPlayer: false);
		}
	}

	public void OnExitDiscardButtonArea()
	{
		if (m_PlayCardSet.m_IsPlayer)
		{
			m_PlayCardSet.OnExitDiscardButtonArea(isPlayer: true);
		}
		else
		{
			m_PlayCardSet.OnExitDiscardButtonArea(isPlayer: false);
		}
	}

	public void OnClickDiscardButtonArea()
	{
		if (m_PlayCardSet.m_IsPlayer)
		{
			if (m_IsLeftMouseDown || CSingleton<InputManager>.Instance.m_IsControllerActive)
			{
				m_PlayCardSet.OnClickDiscardButtonArea();
			}
		}
		else
		{
			GetPlayerPlayCardSetOnly().ShowDiscardPileList(isPlayer: false);
		}
	}

	public void ActivatePlayCardButton()
	{
		for (int i = 0; i < m_PlayCardBtnGrpList.Count; i++)
		{
			if (!m_PlayCardBtnGrpList[i].gameObject.activeSelf)
			{
				m_ActiveCardCount++;
				EvaluatePosXMinMax();
				m_PlayCardBtnGrpList[i].gameObject.SetActive(value: true);
				break;
			}
		}
	}

	public void DeactivatePlayCardButton()
	{
		for (int num = m_PlayCardBtnGrpList.Count - 1; num >= 0; num--)
		{
			if (m_PlayCardBtnGrpList[num].gameObject.activeSelf)
			{
				m_ActiveCardCount--;
				EvaluatePosXMinMax();
				m_PlayCardBtnGrpList[num].gameObject.SetActive(value: false);
				break;
			}
		}
	}

	public void DeactivateAllPlayCardButton()
	{
		m_ActiveCardCount = 0;
		EvaluatePosXMinMax();
		for (int num = m_PlayCardBtnGrpList.Count - 1; num >= 0; num--)
		{
			m_PlayCardBtnGrpList[num].m_Anim.Stop();
			m_PlayCardBtnGrpList[num].m_CardParentGrp.transform.localPosition = Vector3.zero;
			m_PlayCardBtnGrpList[num].gameObject.SetActive(value: false);
		}
	}

	public void ShowElementAreaSelectionGlow(int index, bool isVisible)
	{
		m_ElementAreaGlowAnimList[index].Rewind();
		m_ElementAreaGlowAnimList[index].gameObject.SetActive(isVisible);
	}

	public void ShowElementAreaSelectionConfirmedGlow(int index, bool isVisible)
	{
		m_ElementAreaSelectionGlowAnimList[index].Rewind();
		m_ElementAreaSelectionGlowAnimList[index].gameObject.SetActive(isVisible);
	}

	public void OnPressTurnSelectCard(int index)
	{
		m_PlayCardSet.m_PlayTableGame.OnPressTurnSelectCard(index);
	}

	public void UpdateHp(int newHp)
	{
		m_HPText.text = newHp.ToString();
	}

	public void UpdateShieldHp(int newHp)
	{
		if (newHp > 0 && !m_IsShowingShield)
		{
			m_IsShowingShield = true;
			m_ShieldGrp.SetActive(value: true);
		}
		else if (newHp <= 0 && m_IsShowingShield)
		{
			m_IsShowingShield = false;
			m_ShieldGrp.SetActive(value: false);
		}
		m_ShieldHPText.text = newHp.ToString();
	}

	public void UpdateFreezeCounter(int newAmount)
	{
		if (newAmount > 0 && !m_IsShowingFreezeCounter)
		{
			m_IsShowingFreezeCounter = true;
			m_FreezeCounterGrp.SetActive(value: true);
		}
		else if (newAmount <= 0 && m_IsShowingFreezeCounter)
		{
			m_IsShowingFreezeCounter = false;
			m_FreezeCounterGrp.SetActive(value: false);
		}
		m_FreezeCounterText.text = newAmount.ToString();
	}

	public void SetFrozenSlotVisibility(bool isVisible)
	{
		for (int i = 0; i < m_ElementAreaFrozenSlotList.Count; i++)
		{
			m_ElementAreaFrozenSlotList[i].SetActive(isVisible);
		}
	}

	public void SetNoEvoVisibility(bool isVisible)
	{
		m_NoEvoGrp.SetActive(isVisible);
	}

	public void SetNoPlayEffectVisibility(bool isVisible)
	{
		m_NoPlayEffectGrp.SetActive(isVisible);
	}

	public void UpdateElementAttackPower(int index, int newValue)
	{
		m_BaseAtkPowerList[index] = newValue;
		EvaluateElementAtkPowerText(index);
	}

	public void UpdateBoostedElementAttackPower(int index, int newValue)
	{
		m_BoostAtkPowerList[index] = newValue;
		EvaluateElementAtkPowerText(index);
	}

	private void EvaluateElementAtkPowerText(int index)
	{
		if (m_BoostAtkPowerList[index] > 0)
		{
			m_ElementAtkPowerTextList[index].text = m_BaseAtkPowerList[index] + "<color=#FFE800>+" + m_BoostAtkPowerList[index] + "</color>";
		}
		else
		{
			m_ElementAtkPowerTextList[index].text = m_BaseAtkPowerList[index].ToString();
		}
	}

	public PlayCardSet GetPlayerPlayCardSetOnly()
	{
		if (!m_PlayCardSet.m_IsPlayer)
		{
			return m_PlayCardSet.m_PlayTableGame.m_PlayCardSetPlayer;
		}
		return m_PlayCardSet;
	}

	public GameObject GetCardSelectionGlowGrp()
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

	public void HideCardSelectionGlowGrp(GameObject cardSelectionGlowGrp)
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

	public void HideAllCardSelectionGlowGrp()
	{
		for (int i = 0; i < m_CardSelectionGlowGrpList.Count; i++)
		{
			m_CardSelectionGlowGrpList[i].SetActive(value: false);
			m_CardSelectionGlowGrpList[i].transform.SetParent(m_CardSelectionGlowGrpParent, true);
		}
	}

	public void PlaySetupAnim()
	{
		m_SetupAnim.Rewind();
		m_SetupAnim.Play();
	}

	public void PlayHPDamagedAnim()
	{
		m_HPDamagedAnim.Play();
		m_TamerShieldDamagedAnim.Play();
	}

	public void HideUIGrp()
	{
		m_UIGrp.gameObject.SetActive(value: false);
		CSingleton<InteractionPlayerController>.Instance.m_InputTooltipListDisplay.UpdateTooltip(m_EndTurnTooltipUI, EGameAction.Jump, isHold: false, singleKeyOnly: true);
		CSingleton<InteractionPlayerController>.Instance.m_InputTooltipListDisplay.UpdateTooltip(m_EndTurnTooltipUI_Gamepad, EGameAction.Jump, isHold: false, singleKeyOnly: true);
		m_EndTurnTooltipUI.SetActive(!CSingleton<InputManager>.Instance.m_IsControllerActive);
		m_EndTurnTooltipUI_Gamepad.SetActive(CSingleton<InputManager>.Instance.m_IsControllerActive);
	}

	public void RefreshActiveTooltip()
	{
		CSingleton<InteractionPlayerController>.Instance.m_InputTooltipListDisplay.UpdateTooltip(m_EndTurnTooltipUI, EGameAction.Jump, isHold: false, singleKeyOnly: true);
		CSingleton<InteractionPlayerController>.Instance.m_InputTooltipListDisplay.UpdateTooltip(m_EndTurnTooltipUI_Gamepad, EGameAction.Jump, isHold: false, singleKeyOnly: true);
		m_EndTurnTooltipUI.SetActive(!CSingleton<InputManager>.Instance.m_IsControllerActive);
		m_EndTurnTooltipUI_Gamepad.SetActive(CSingleton<InputManager>.Instance.m_IsControllerActive);
	}

	public void TempAllowSlide(bool canSlide)
	{
		if (canSlide)
		{
			m_LastCanSlide = m_CanSlide;
			m_CanSlide = true;
		}
		else
		{
			m_CanSlide = m_LastCanSlide;
		}
	}

	public void SetIgnoreCtrlBtnSelection_PlaceCard(bool isIgnore)
	{
		if (!CSingleton<InputManager>.Instance.m_IsControllerActive & isIgnore)
		{
			isIgnore = false;
		}
		m_ControllerButtonDiscardArea.SetIgnoreSelection(isIgnore);
		m_ControllerButtonEndTurnBtn.SetIgnoreSelection(isIgnore);
	}

	public void SetDeckCountText(int count)
	{
		m_DeckCountText.text = count.ToString();
	}

	public void SetDiscardPileCountText(int count)
	{
		m_DiscardPileCountText.text = count.ToString();
	}

	public void SetEndTurnBtnVisibility(bool isPlayerTurn)
	{
		m_ControllerButtonEndTurnBtn.gameObject.SetActive(isPlayerTurn);
	}
}
