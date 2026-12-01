using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeckListPanelUI : UIElementBase
{
	public ControllerScreenUIExtension m_ControllerScreenUIExtension;

	public GameObject m_EmptyAddNewCardSlot;

	public GameObject m_InUseBtn;

	public GameObject m_DeckIncomplete;

	public Image m_DeckBoxImage;

	public Image m_PlaymatImage;

	public TextMeshProUGUI m_DeckNameText;

	private DeckListScreen m_DeckListScreen;

	private int m_Index;

	private bool m_IsEmptyAddNewCardSlot;

	public void Init(DeckListScreen deckListScreen, int index)
	{
		m_DeckListScreen = deckListScreen;
		m_Index = index;
	}

	public void SetEmptyCardSlot()
	{
		m_IsEmptyAddNewCardSlot = true;
		m_EmptyAddNewCardSlot.SetActive(value: true);
		m_DeckNameText.text = "";
		m_DeckIncomplete.SetActive(value: false);
	}

	public void SetDeckUI(string deckName, int deckBoxIndex, int playmatIndex, int cardCount)
	{
		m_DeckNameText.text = deckName;
		m_IsEmptyAddNewCardSlot = false;
		m_EmptyAddNewCardSlot.SetActive(value: false);
		if (deckBoxIndex > 0)
		{
			m_DeckBoxImage.sprite = InventoryBase.GetItemData((EItemType)deckBoxIndex).icon;
		}
		else
		{
			m_DeckBoxImage.sprite = m_DeckListScreen.m_EmptySpriteDeckbox;
		}
		if (playmatIndex > 0)
		{
			m_PlaymatImage.sprite = InventoryBase.GetItemData((EItemType)playmatIndex).icon;
		}
		else
		{
			m_PlaymatImage.sprite = m_DeckListScreen.m_EmptySpritePlaymat;
		}
		m_DeckIncomplete.SetActive(cardCount < GameInstance.GetMaxDeckCardCount());
	}

	public void SetAsSelected(bool isActiveDeck)
	{
		m_InUseBtn.SetActive(isActiveDeck);
	}

	public override void OnPressButton()
	{
		SoundManager.GenericConfirm();
		if (m_IsEmptyAddNewCardSlot)
		{
			m_DeckListScreen.OnPressEmptySlot(m_Index);
			return;
		}
		if (m_DeckListScreen.IsGamepadDeckListPanelUIActive())
		{
			ControllerScreenUIExtManager.OnCloseScreen(m_ControllerScreenUIExtension);
		}
		else
		{
			ControllerScreenUIExtManager.OnOpenScreen(m_ControllerScreenUIExtension);
		}
		m_DeckListScreen.OnPressDeckSelect(m_Index);
	}

	public void OnPressDeckEdit()
	{
		m_DeckListScreen.OnPressDeckEdit(m_Index);
	}

	public void OnPressDeckSetActive()
	{
		m_DeckListScreen.OnPressDeckSetActive(m_Index);
	}
}
