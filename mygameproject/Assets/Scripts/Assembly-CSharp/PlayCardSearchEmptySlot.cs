using UnityEngine;

public class PlayCardSearchEmptySlot : MonoBehaviour
{
	private int m_Index;

	private PlayCardSetUIScreen_SearchCardSelection m_PlayCardSetUIScreen_SearchCardSelection;

	public void Init(PlayCardSetUIScreen_SearchCardSelection playCardSetUIScreen_SearchCardSelection, int index)
	{
		m_Index = index;
		m_PlayCardSetUIScreen_SearchCardSelection = playCardSetUIScreen_SearchCardSelection;
	}

	public void OnClickEmptySlotUI()
	{
		m_PlayCardSetUIScreen_SearchCardSelection.OnClickEmptySlotUI(m_Index);
	}

	public void OnHoverEnterCardUI()
	{
		m_PlayCardSetUIScreen_SearchCardSelection.OnHoverEnterEmptySlotUI(m_Index);
	}

	public void OnHoverExitCardUI()
	{
		m_PlayCardSetUIScreen_SearchCardSelection.OnHoverExitEmptySlotUI(m_Index);
	}
}
