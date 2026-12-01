using UnityEngine;
using UnityEngine.UI;

public class PlayCardSearchSelectionCardUI : MonoBehaviour
{
	public CardUI m_CardUI;

	public Transform m_BtmLayerParentGrp;

	public Image m_BtnArea;

	public Button m_Btn;

	private bool m_IsAtBtmLayer;

	private bool m_IsHideAfterFinishLerp;

	private float m_LerpTimer;

	private int m_Index;

	private float m_LerpPosTimer;

	private float m_LerpPosSpeed = 20f;

	private Vector3 m_TargetLerpLocalPos = Vector3.zero;

	private Vector3 m_StartLerpPos = Vector3.zero;

	private PlayCardSetUIScreen_SearchCardSelection m_PlayCardSetUIScreen_SearchCardSelection;

	private bool m_IsVisible;

	public void Init(PlayCardSetUIScreen_SearchCardSelection playCardSetUIScreen_SearchCardSelection, int index, bool canInteract)
	{
		m_Index = index;
		m_PlayCardSetUIScreen_SearchCardSelection = playCardSetUIScreen_SearchCardSelection;
		m_BtnArea.raycastTarget = canInteract;
		m_Btn.interactable = canInteract;
	}

	private void Update()
	{
		if (m_IsHideAfterFinishLerp)
		{
			m_LerpPosTimer += Time.deltaTime * m_LerpPosSpeed;
			base.transform.localPosition = Vector3.Lerp(m_StartLerpPos, m_TargetLerpLocalPos, m_LerpPosTimer);
			if (m_LerpPosTimer >= 1f)
			{
				m_LerpPosTimer = 0f;
				OnFinishLerp();
			}
		}
		else
		{
			base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, m_TargetLerpLocalPos, Time.deltaTime * m_LerpPosSpeed);
		}
	}

	public void SetCardUI(CardData cardData)
	{
		m_CardUI.SetCardUI(cardData);
	}

	public void OnHoverEnterCardUI()
	{
		m_PlayCardSetUIScreen_SearchCardSelection.OnHoverEnterCardUI(this);
	}

	public void OnHoverExitCardUI()
	{
		m_PlayCardSetUIScreen_SearchCardSelection.OnHoverExitCardUI(this);
	}

	public void OnClickCardUI()
	{
		m_PlayCardSetUIScreen_SearchCardSelection.OnClickCardUI(m_Index);
	}

	public void PreSetVisibility(bool isVisible)
	{
		m_IsVisible = isVisible;
	}

	public void UpdateVisibility()
	{
		base.gameObject.SetActive(m_IsVisible);
	}

	public void SetIsBtmLayer(bool isBtmLayer)
	{
		m_IsAtBtmLayer = isBtmLayer;
	}

	public bool IsBtmLayer()
	{
		return m_IsAtBtmLayer;
	}

	public void SetTargetLerpPos(Vector3 targetLerpPos, bool isHideAfterFinishLerp, float lerpPosSpeed)
	{
		m_LerpPosTimer = 0f;
		m_StartLerpPos = base.transform.localPosition;
		m_TargetLerpLocalPos = targetLerpPos;
		m_IsHideAfterFinishLerp = isHideAfterFinishLerp;
		m_LerpPosSpeed = lerpPosSpeed;
	}

	private void OnFinishLerp()
	{
		if (m_IsHideAfterFinishLerp)
		{
			m_PlayCardSetUIScreen_SearchCardSelection.OnFinishLerp();
			m_IsHideAfterFinishLerp = false;
			base.gameObject.SetActive(value: false);
		}
	}
}
