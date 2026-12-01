using TMPro;
using UnityEngine;

public class DeckCardEditPanelUI : UIElementBase
{
	public GameObject m_EmptyAddNewCardSlot;

	public CardUI m_CardUI;

	public GameObject m_CardCountGrp;

	public TextMeshProUGUI m_CountText;

	private DeckEditScreen m_DeckEditScreen;

	private int m_Index;

	private bool m_IsEmptyAddNewCardSlot;

	public void Init(DeckEditScreen deckEditScreen, int index)
	{
		m_DeckEditScreen = deckEditScreen;
		m_Index = index;
	}

	public void SetEmptyCardSlot()
	{
		m_IsEmptyAddNewCardSlot = true;
		m_EmptyAddNewCardSlot.SetActive(value: true);
		m_CardUI.gameObject.SetActive(value: false);
		m_CountText.text = "";
		m_CardCountGrp.SetActive(value: false);
	}

	public void SetCardUI(CardData cardData, int amount)
	{
		m_IsEmptyAddNewCardSlot = false;
		m_EmptyAddNewCardSlot.SetActive(value: false);
		m_CardUI.SetCardUI(cardData);
		m_CountText.text = amount.ToString();
		m_CardCountGrp.SetActive(value: true);
		m_CardUI.gameObject.SetActive(value: true);
	}

	public override void OnPressButton()
	{
		if (CSingleton<InputManager>.Instance.m_IsControllerActive || CSingleton<TouchManager>.Instance.m_AllowButtonPress)
		{
			SoundManager.GenericConfirm();
			if (m_IsEmptyAddNewCardSlot)
			{
				m_DeckEditScreen.OnPressEmptySlot(m_Index);
			}
			else
			{
				m_DeckEditScreen.OnPressOpenEditCard(m_CardUI.GetCardData(), m_Index);
			}
		}
	}

	public void OnHoverEnter()
	{
		if (!m_IsEmptyAddNewCardSlot)
		{
			m_DeckEditScreen.OnHoverEnter(m_CardUI.GetCardData());
		}
	}

	public void OnHoverExit()
	{
		if (!m_IsEmptyAddNewCardSlot)
		{
			m_DeckEditScreen.OnHoverExit();
		}
	}
}
