using UnityEngine;

public class PlayCardSetUIScreen : UIScreenBase
{
	public Transform m_DisplayCardInfoScreen;

	public Transform m_EffectTriggerScreen;

	public CardUI m_DisplayInfoCardUI;

	public CardUI m_EffectTriggerCardUI;

	public Animation m_DisplayInfoCardAnim;

	public Animation m_EffectTriggerCardAnim;

	private PlayTableGame m_PlayTableGame;

	private float m_DisplayCardInfoLerpTimer;

	private Vector3 m_DIsplayCardInfoLerpStartPos = Vector3.zero;

	private Vector3 m_DIsplayCardInfoLerpStartScale = Vector3.one;

	private bool m_IsLerpingDisplayCardInfo;

	private bool m_IsEffectTriggerScreen;

	public void Init(PlayTableGame playTableGame)
	{
		m_PlayTableGame = playTableGame;
	}

	protected override void RunUpdate()
	{
		base.RunUpdate();
		if (InputManager.GetKeyUpAction(EGameAction.Jump))
		{
			OnPressCloseScreenButton();
		}
		else
		{
			if (!m_IsLerpingDisplayCardInfo)
			{
				return;
			}
			if (m_IsEffectTriggerScreen)
			{
				m_DisplayCardInfoLerpTimer += Time.deltaTime * 5f;
				m_EffectTriggerCardUI.transform.localPosition = Vector3.Lerp(m_DIsplayCardInfoLerpStartPos, Vector3.zero, m_DisplayCardInfoLerpTimer);
				m_EffectTriggerCardUI.transform.localScale = Vector3.Lerp(m_DIsplayCardInfoLerpStartScale, Vector3.one, m_DisplayCardInfoLerpTimer);
				if (m_DisplayCardInfoLerpTimer >= 1f)
				{
					m_DisplayCardInfoLerpTimer = 0f;
					m_IsLerpingDisplayCardInfo = false;
					m_EffectTriggerCardAnim.Rewind();
					m_EffectTriggerCardAnim.Play();
				}
			}
			else
			{
				m_DisplayCardInfoLerpTimer += Time.deltaTime * 5f;
				m_DisplayInfoCardUI.transform.localPosition = Vector3.Lerp(m_DIsplayCardInfoLerpStartPos, Vector3.zero, m_DisplayCardInfoLerpTimer);
				m_DisplayInfoCardUI.transform.localScale = Vector3.Lerp(m_DIsplayCardInfoLerpStartScale, Vector3.one, m_DisplayCardInfoLerpTimer);
				if (m_DisplayCardInfoLerpTimer >= 1f)
				{
					m_DisplayCardInfoLerpTimer = 0f;
					m_IsLerpingDisplayCardInfo = false;
					m_DisplayInfoCardAnim.Rewind();
					m_DisplayInfoCardAnim.Play();
				}
			}
		}
	}

	protected override void Start()
	{
		base.Start();
	}

	protected override void OnOpenScreen()
	{
		SoundManager.GenericMenuOpen();
		base.OnOpenScreen();
	}

	protected override void OnCloseScreen()
	{
		SoundManager.GenericMenuClose();
		base.OnCloseScreen();
	}

	public void ShowDisplayCardInfo(CardData cardData, Vector3 worldPosition, bool isScreenSpacePos = false)
	{
		m_IsEffectTriggerScreen = false;
		m_DisplayCardInfoScreen.gameObject.SetActive(value: true);
		m_EffectTriggerScreen.gameObject.SetActive(value: false);
		Vector3 position = CSingleton<InteractionPlayerController>.Instance.m_Cam.WorldToScreenPoint(worldPosition);
		if (isScreenSpacePos)
		{
			position = worldPosition;
		}
		float t = (worldPosition.y - 0.79f) / 0.74f;
		m_DisplayInfoCardUI.transform.position = position;
		m_DisplayInfoCardUI.transform.localScale = Vector3.one * Mathf.Lerp(0.2f, 0.45f, t);
		m_DIsplayCardInfoLerpStartPos = m_DisplayInfoCardUI.transform.localPosition;
		m_DIsplayCardInfoLerpStartScale = m_DisplayInfoCardUI.transform.localScale;
		m_DisplayInfoCardAnim.Stop();
		m_DisplayInfoCardUI.SetCardUI(cardData);
		m_DisplayInfoCardUI.SetFoilMaterialListFromSettingData(isWorldView: false);
		m_DisplayInfoCardUI.SetFoilBlendedMaterialListFromSettingData(isWorldView: false);
		OpenScreen();
		m_IsLerpingDisplayCardInfo = true;
		m_DisplayCardInfoLerpTimer = 0f;
	}

	public void ShowEffectTriggerCardInfo(CardData cardData, Vector3 worldPosition)
	{
		m_IsEffectTriggerScreen = true;
		m_DisplayCardInfoScreen.gameObject.SetActive(value: false);
		m_EffectTriggerScreen.gameObject.SetActive(value: true);
		Vector3 position = CSingleton<InteractionPlayerController>.Instance.m_Cam.WorldToScreenPoint(worldPosition);
		float t = (worldPosition.y - 0.79f) / 0.74f;
		m_EffectTriggerCardUI.transform.position = position;
		m_EffectTriggerCardUI.transform.localScale = Vector3.one * Mathf.Lerp(0.2f, 0.45f, t);
		m_DIsplayCardInfoLerpStartPos = m_EffectTriggerCardUI.transform.localPosition;
		m_DIsplayCardInfoLerpStartScale = m_EffectTriggerCardUI.transform.localScale;
		m_EffectTriggerCardAnim.Stop();
		m_EffectTriggerCardUI.SetCardUI(cardData);
		m_EffectTriggerCardUI.SetFoilMaterialListFromSettingData(isWorldView: false);
		m_EffectTriggerCardUI.SetFoilBlendedMaterialListFromSettingData(isWorldView: false);
		OpenScreen();
		m_IsLerpingDisplayCardInfo = true;
		m_DisplayCardInfoLerpTimer = 0f;
	}

	public void OnPressCloseScreenButton()
	{
		if (m_IsEffectTriggerScreen)
		{
			m_PlayTableGame.CloseScreenEffectTriggerCardInfo();
		}
		else
		{
			m_PlayTableGame.CloseScreenDisplayCardInfo();
		}
	}
}
