using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayCardSetUIScreen_EndGameConversation : UIScreenBase
{
	public Image m_GiftImage;

	public TextMeshProUGUI m_CustomerText;

	public List<string> m_PlayerWinTextList;

	public List<string> m_PlayerLoseTextList;

	private PlayTableGame m_PlayTableGame;

	public void Init(PlayTableGame playTableGame)
	{
		m_PlayTableGame = playTableGame;
	}

	public void OpenEndGameConversationScreen(int playerWinCount, int enemyWinCount, EItemType endGameGiftItemType)
	{
		if (endGameGiftItemType == EItemType.None)
		{
			m_GiftImage.enabled = false;
		}
		else
		{
			m_GiftImage.sprite = InventoryBase.GetItemData(endGameGiftItemType).icon;
			m_GiftImage.enabled = true;
		}
		if (playerWinCount >= enemyWinCount && playerWinCount > 0)
		{
			m_CustomerText.text = LocalizationManager.GetTranslation(m_PlayerWinTextList[Random.Range(0, m_PlayerWinTextList.Count)]);
		}
		else
		{
			m_CustomerText.text = LocalizationManager.GetTranslation(m_PlayerLoseTextList[Random.Range(0, m_PlayerLoseTextList.Count)]);
		}
		OpenScreen();
	}

	public void OnPressDoneButton()
	{
		m_PlayTableGame.EndGameConversationDone();
		OnPressBack();
		SoundManager.GenericConfirm();
	}
}
