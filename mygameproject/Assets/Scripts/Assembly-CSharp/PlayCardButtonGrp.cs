using UnityEngine;

public class PlayCardButtonGrp : MonoBehaviour
{
	public Transform m_CardParentGrp;

	public GameObject m_BtnArea;

	public Animation m_Anim;

	private PlayCardSetUI m_PlayCardSetUI;

	private int m_Index;

	public void InitButton(PlayCardSetUI playCardSetUI, int index)
	{
		m_PlayCardSetUI = playCardSetUI;
		m_Index = index;
	}

	public void UpdateIndex(int index)
	{
		m_Index = index;
	}

	public void OnPressButton()
	{
		m_PlayCardSetUI.OnPressPlayCardButton(m_Index);
	}

	public void OnReleaseButton()
	{
		m_PlayCardSetUI.OnReleasePlayCardButton(m_Index);
	}

	public void OnEnterButtonArea()
	{
		m_PlayCardSetUI.OnEnterPlayCardButtonArea(m_Index);
	}

	public void OnExitButtonArea()
	{
		m_PlayCardSetUI.OnExitPlayCardButtonArea(m_Index);
	}
}
