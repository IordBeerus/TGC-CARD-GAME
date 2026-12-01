using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeckboxPlaymatNameEditScreen : UIScreenBase
{
	public DeckListScreen m_DeckListScreen;

	public DeckEditScreen m_DeckEditScreen;

	public TextMeshProUGUI m_DeckNameText;

	public TMP_InputField m_SetNameInput;

	public TextMeshProUGUI m_SetNameInputDisplay;

	public Image m_DeckBoxImage;

	public Image m_PlaymatImage;

	public GameObject m_DeckBoxLockImage;

	public GameObject m_PlaymatLockImage;

	public Color m_LockedColor;

	private bool m_IsDeckBoxUnlocked;

	private bool m_IsPlaymatUnlocked;

	private int m_DeckIndex;

	private int m_CurrentDeckboxListIndex;

	private int m_CurrentPlaymatListIndex;

	private List<EItemType> m_PlayMatItemTypeList = new List<EItemType>();

	private List<EItemType> m_DeckboxItemTypeList = new List<EItemType>();

	private List<EItemType> m_PlayMatItemTypeUnlockedList = new List<EItemType>();

	private List<EItemType> m_DeckboxItemTypeUnlockedList = new List<EItemType>();

	private EItemType m_CurrentItemTypeDeckbox = EItemType.None;

	private EItemType m_CurrentItemTypePlaymat = EItemType.None;

	public void OpenDeckboxPlaymatNameEditScreen(int deckIndex)
	{
		if (GameInstance.m_IsItemLicenseUnlocked || m_PlayMatItemTypeList.Count == 0)
		{
			GameInstance.m_IsItemLicenseUnlocked = false;
			m_PlayMatItemTypeList = InventoryBase.GetItemTypeListFromCategory(EItemCategory.Playmat, unlockedOnly: false);
			m_PlayMatItemTypeList.Insert(0, EItemType.None);
			m_DeckboxItemTypeList = InventoryBase.GetItemTypeListFromCategory(EItemCategory.Deckbox, unlockedOnly: false);
			m_DeckboxItemTypeList.Insert(0, EItemType.None);
			m_PlayMatItemTypeUnlockedList = InventoryBase.GetItemTypeListFromCategory(EItemCategory.Playmat, unlockedOnly: true);
			m_DeckboxItemTypeUnlockedList = InventoryBase.GetItemTypeListFromCategory(EItemCategory.Deckbox, unlockedOnly: true);
		}
		m_DeckIndex = deckIndex;
		new DeckCompactCardDataList
		{
			deckBoxIndex = CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].deckBoxIndex,
			playmatIndex = CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].playmatIndex
		};
		m_SetNameInput.text = CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].deckName;
		m_SetNameInputDisplay.text = CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].deckName;
		m_SetNameInputDisplay.gameObject.SetActive(value: true);
		if (CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].deckBoxIndex > 0)
		{
			m_CurrentItemTypeDeckbox = (EItemType)CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].deckBoxIndex;
			m_CurrentDeckboxListIndex = m_DeckboxItemTypeList.IndexOf(m_CurrentItemTypeDeckbox);
			m_DeckBoxImage.sprite = InventoryBase.GetItemData(m_CurrentItemTypeDeckbox).icon;
		}
		else
		{
			m_DeckBoxImage.sprite = m_DeckListScreen.m_EmptySpriteDeckbox;
		}
		if (CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].playmatIndex > 0)
		{
			m_CurrentItemTypePlaymat = (EItemType)CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].playmatIndex;
			m_CurrentPlaymatListIndex = m_PlayMatItemTypeList.IndexOf(m_CurrentItemTypePlaymat);
			m_PlaymatImage.sprite = InventoryBase.GetItemData(m_CurrentItemTypePlaymat).icon;
		}
		else
		{
			m_PlaymatImage.sprite = m_DeckListScreen.m_EmptySpritePlaymat;
		}
		m_DeckBoxLockImage.SetActive(value: false);
		m_DeckBoxImage.color = Color.white;
		m_PlaymatLockImage.SetActive(value: false);
		m_PlaymatImage.color = Color.white;
		OpenScreen();
	}

	public void OnPressDone()
	{
		if (string.IsNullOrEmpty(m_DeckNameText.text))
		{
			m_DeckNameText.text = LocalizationManager.GetTranslation("Deck") + " " + (m_DeckIndex + 1);
		}
		CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].deckName = m_DeckNameText.text;
		if (m_CurrentDeckboxListIndex != 0)
		{
			if (m_IsDeckBoxUnlocked)
			{
				CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].deckBoxIndex = (int)m_CurrentItemTypeDeckbox;
			}
		}
		else
		{
			CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].deckBoxIndex = 0;
		}
		if (m_CurrentPlaymatListIndex != 0)
		{
			if (m_IsPlaymatUnlocked)
			{
				CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].playmatIndex = (int)m_CurrentItemTypePlaymat;
			}
		}
		else
		{
			CPlayerData.m_DeckCompactCardDataList[m_DeckIndex].playmatIndex = 0;
		}
		OnPressBack();
		SoundManager.GenericConfirm();
	}

	protected override void OnCloseScreen()
	{
		base.OnCloseScreen();
		m_DeckEditScreen.OnCloseDeckboxPlaymatNameEditScreen();
	}

	public void OnPressNextButton_Playmat()
	{
		m_CurrentPlaymatListIndex++;
		if (m_CurrentPlaymatListIndex >= m_PlayMatItemTypeList.Count)
		{
			m_CurrentPlaymatListIndex = 0;
		}
		if (m_PlayMatItemTypeList[m_CurrentPlaymatListIndex] != EItemType.None)
		{
			m_CurrentItemTypePlaymat = m_PlayMatItemTypeList[m_CurrentPlaymatListIndex];
			m_PlaymatImage.sprite = InventoryBase.GetItemData(m_CurrentItemTypePlaymat).icon;
		}
		else
		{
			m_PlaymatImage.sprite = m_DeckListScreen.m_EmptySpritePlaymat;
		}
		if (m_PlayMatItemTypeUnlockedList.Contains(m_CurrentItemTypePlaymat) || m_CurrentPlaymatListIndex == 0)
		{
			m_IsPlaymatUnlocked = true;
			m_PlaymatLockImage.SetActive(value: false);
			m_PlaymatImage.color = Color.white;
		}
		else
		{
			m_IsPlaymatUnlocked = false;
			m_PlaymatLockImage.SetActive(value: true);
			m_PlaymatImage.color = m_LockedColor;
		}
		SoundManager.GenericConfirm();
	}

	public void OnPressPreviousButton_Playmat()
	{
		m_CurrentPlaymatListIndex--;
		if (m_CurrentPlaymatListIndex < 0)
		{
			m_CurrentPlaymatListIndex = m_PlayMatItemTypeList.Count - 1;
		}
		if (m_PlayMatItemTypeList[m_CurrentPlaymatListIndex] != EItemType.None)
		{
			m_CurrentItemTypePlaymat = m_PlayMatItemTypeList[m_CurrentPlaymatListIndex];
			m_PlaymatImage.sprite = InventoryBase.GetItemData(m_CurrentItemTypePlaymat).icon;
		}
		else
		{
			m_PlaymatImage.sprite = m_DeckListScreen.m_EmptySpritePlaymat;
		}
		if (m_PlayMatItemTypeUnlockedList.Contains(m_CurrentItemTypePlaymat) || m_CurrentPlaymatListIndex == 0)
		{
			m_IsPlaymatUnlocked = true;
			m_PlaymatLockImage.SetActive(value: false);
			m_PlaymatImage.color = Color.white;
		}
		else
		{
			m_IsPlaymatUnlocked = false;
			m_PlaymatLockImage.SetActive(value: true);
			m_PlaymatImage.color = m_LockedColor;
		}
		SoundManager.GenericConfirm();
	}

	public void OnPressNextButton_Deckbox()
	{
		m_CurrentDeckboxListIndex++;
		if (m_CurrentDeckboxListIndex >= m_DeckboxItemTypeList.Count)
		{
			m_CurrentDeckboxListIndex = 0;
		}
		if (m_DeckboxItemTypeList[m_CurrentDeckboxListIndex] != EItemType.None)
		{
			m_CurrentItemTypeDeckbox = m_DeckboxItemTypeList[m_CurrentDeckboxListIndex];
			m_DeckBoxImage.sprite = InventoryBase.GetItemData(m_CurrentItemTypeDeckbox).icon;
		}
		else
		{
			m_DeckBoxImage.sprite = m_DeckListScreen.m_EmptySpriteDeckbox;
		}
		if (m_DeckboxItemTypeUnlockedList.Contains(m_CurrentItemTypeDeckbox) || m_CurrentDeckboxListIndex == 0)
		{
			m_IsDeckBoxUnlocked = true;
			m_DeckBoxLockImage.SetActive(value: false);
			m_DeckBoxImage.color = Color.white;
		}
		else
		{
			m_IsDeckBoxUnlocked = false;
			m_DeckBoxLockImage.SetActive(value: true);
			m_DeckBoxImage.color = m_LockedColor;
		}
		SoundManager.GenericConfirm();
	}

	public void OnPressPreviousButton_Deckbox()
	{
		m_CurrentDeckboxListIndex--;
		if (m_CurrentDeckboxListIndex < 0)
		{
			m_CurrentDeckboxListIndex = m_DeckboxItemTypeList.Count - 1;
		}
		if (m_DeckboxItemTypeList[m_CurrentDeckboxListIndex] != EItemType.None)
		{
			m_CurrentItemTypeDeckbox = m_DeckboxItemTypeList[m_CurrentDeckboxListIndex];
			m_DeckBoxImage.sprite = InventoryBase.GetItemData(m_CurrentItemTypeDeckbox).icon;
		}
		else
		{
			m_DeckBoxImage.sprite = m_DeckListScreen.m_EmptySpriteDeckbox;
		}
		if (m_DeckboxItemTypeUnlockedList.Contains(m_CurrentItemTypeDeckbox) || m_CurrentDeckboxListIndex == 0)
		{
			m_IsDeckBoxUnlocked = true;
			m_DeckBoxLockImage.SetActive(value: false);
			m_DeckBoxImage.color = Color.white;
		}
		else
		{
			m_IsDeckBoxUnlocked = false;
			m_DeckBoxLockImage.SetActive(value: true);
			m_DeckBoxImage.color = m_LockedColor;
		}
		SoundManager.GenericConfirm();
	}

	public void OnInputChanged(string text)
	{
		m_SetNameInputDisplay.text = text;
		m_DeckNameText.text = text;
		m_SetNameInputDisplay.gameObject.SetActive(value: true);
		m_DeckNameText.gameObject.SetActive(value: false);
	}

	public void OnInputTextSelected(string text)
	{
		m_SetNameInputDisplay.gameObject.SetActive(value: true);
		m_SetNameInput.text = text;
		m_DeckNameText.gameObject.SetActive(value: false);
	}

	public void OnInputTextUpdated(string text)
	{
		m_SetNameInput.text = text;
		m_SetNameInputDisplay.text = text;
		m_DeckNameText.text = text;
		m_SetNameInputDisplay.gameObject.SetActive(value: false);
		m_DeckNameText.gameObject.SetActive(value: true);
	}
}
