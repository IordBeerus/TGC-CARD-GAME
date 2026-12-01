using UnityEngine;
using UnityEngine.UI;

public class PlayCardRulebookScreen : UIScreenBase
{
	public Transform m_SliderGrp;

	public Button m_NextPageBtn;

	public Button m_PreviousPageBtn;

	public Vector3 m_SliderOffsetAmount;

	public int m_PageMaxIndex = 3;

	private int m_PageIndex;

	public float m_SliderSpeed = 5f;

	private float m_Timer;

	private Vector3 m_SliderTargetPos;

	protected override void RunUpdate()
	{
		base.RunUpdate();
		if (m_Timer < 3f)
		{
			m_SliderGrp.transform.localPosition = Vector3.Lerp(m_SliderGrp.transform.localPosition, m_SliderTargetPos, Time.deltaTime * m_SliderSpeed);
			m_Timer += Time.deltaTime;
			if (m_Timer >= 3f)
			{
				m_SliderGrp.transform.localPosition = m_SliderTargetPos;
			}
		}
	}

	protected override void OnOpenScreen()
	{
		m_PageIndex = 0;
		EvaluateUI();
		m_SliderGrp.transform.localPosition = m_SliderTargetPos;
		base.OnOpenScreen();
		SoundManager.GenericMenuOpen();
	}

	protected override void OnCloseScreen()
	{
		base.OnCloseScreen();
		PlayCardGameManager.OnCloseDeckListScreen();
		SoundManager.GenericMenuClose();
	}

	public void OnPressNextPage()
	{
		if (m_PageIndex < m_PageMaxIndex)
		{
			m_Timer = 0f;
			m_PageIndex++;
			EvaluateUI();
		}
	}

	public void OnPressPreviousPage()
	{
		if (m_PageIndex > 0)
		{
			m_Timer = 0f;
			m_PageIndex--;
			EvaluateUI();
		}
	}

	private void EvaluateUI()
	{
		m_SliderTargetPos = m_SliderOffsetAmount * m_PageIndex;
		if (m_PageIndex == 0)
		{
			m_PreviousPageBtn.interactable = false;
			m_NextPageBtn.interactable = m_PageIndex < m_PageMaxIndex;
		}
		else if (m_PageIndex >= m_PageMaxIndex)
		{
			m_PreviousPageBtn.interactable = true;
			m_NextPageBtn.interactable = false;
		}
		else
		{
			m_PreviousPageBtn.interactable = true;
			m_NextPageBtn.interactable = true;
		}
	}
}
