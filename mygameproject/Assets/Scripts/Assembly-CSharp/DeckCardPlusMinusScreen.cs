using I2.Loc;
using TMPro;
using UnityEngine;

public class DeckCardPlusMinusScreen : UIScreenBase
{
	public DeckEditScreen m_DeckEditScreen;

	public CardUI m_CardUI;

	public TextMeshProUGUI m_DeckCardCountText;

	public TextMeshProUGUI m_InAlbumCountText;

	public TMP_InputField m_DeckCardAmountInput;

	public TextMeshProUGUI m_DeckCardAmountInputDisplay;

	private int m_AlbumCount;

	private int m_SameMonsterTypeCardCount;

	private int m_DeckCardCount;

	private int m_TotalDeckCardCount;

	private CardData m_CardData;

	private bool m_IsUpdateDeckEditUI;

	protected override void OnOpenScreen()
	{
		base.OnOpenScreen();
		m_DeckCardAmountInputDisplay.gameObject.SetActive(value: false);
		m_DeckCardCountText.gameObject.SetActive(value: true);
	}

	public void OpenPlusMinusScreen(CardData cardData, int deckCardCount, int totalDeckCardCount)
	{
		m_CardData = cardData;
		m_DeckCardCount = deckCardCount;
		m_TotalDeckCardCount = totalDeckCardCount;
		m_CardUI.SetCardUI(m_CardData);
		m_AlbumCount = CPlayerData.GetCardAmount(m_CardData);
		m_SameMonsterTypeCardCount = m_DeckEditScreen.GetCurrentDeckSameMonsterTypeCardCount(cardData.monsterType);
		m_InAlbumCountText.text = LocalizationManager.GetTranslation("In Album") + " : " + m_AlbumCount;
		m_DeckCardCountText.text = m_DeckCardCount.ToString();
		OpenScreen();
	}

	public void OnPressAddBtn()
	{
		if (m_SameMonsterTypeCardCount >= 4)
		{
			SoundManager.GenericMenuClose();
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.OnlyFourCopiesEachCardAllowed);
		}
		else if (m_TotalDeckCardCount >= GameInstance.GetMaxDeckCardCount())
		{
			SoundManager.GenericMenuClose();
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.MaxDeckCardLimitReached);
		}
		else if (m_AlbumCount > 0)
		{
			CPlayerData.ReduceCard(m_CardData, 1);
			m_DeckEditScreen.UpdateDeckCompactData(1);
			m_SameMonsterTypeCardCount++;
			m_AlbumCount--;
			m_DeckCardCount++;
			m_TotalDeckCardCount++;
			m_InAlbumCountText.text = LocalizationManager.GetTranslation("In Album") + " : " + m_AlbumCount;
			m_DeckCardCountText.text = m_DeckCardCount.ToString();
			m_IsUpdateDeckEditUI = true;
			SoundManager.GenericConfirm();
		}
	}

	public void OnPressMinusBtn()
	{
		if (m_DeckCardCount <= 1)
		{
			OnPressRemoveAllBtn();
			return;
		}
		CPlayerData.AddCard(m_CardData, 1);
		m_DeckEditScreen.UpdateDeckCompactData(-1);
		m_SameMonsterTypeCardCount--;
		m_AlbumCount++;
		m_DeckCardCount--;
		m_TotalDeckCardCount--;
		m_InAlbumCountText.text = LocalizationManager.GetTranslation("In Album") + " : " + m_AlbumCount;
		m_DeckCardCountText.text = m_DeckCardCount.ToString();
		m_IsUpdateDeckEditUI = true;
		SoundManager.GenericConfirm();
	}

	public void OnPressDoneBtn()
	{
		OnPressBack();
		if (m_IsUpdateDeckEditUI)
		{
			m_IsUpdateDeckEditUI = false;
			m_DeckEditScreen.OnCloseDeckCardPlusMinusScreen(m_DeckCardCount);
			SoundManager.GenericConfirm();
		}
	}

	public void OnPressRemoveAllBtn()
	{
		if (m_DeckCardCount > 0)
		{
			int deckCardCount = m_DeckCardCount;
			CPlayerData.AddCard(m_CardData, deckCardCount);
			m_DeckEditScreen.UpdateDeckCompactData(-deckCardCount);
			m_SameMonsterTypeCardCount = 0;
			m_AlbumCount += deckCardCount;
			m_DeckCardCount = 0;
			m_TotalDeckCardCount -= deckCardCount;
			m_InAlbumCountText.text = LocalizationManager.GetTranslation("In Album") + " : " + m_AlbumCount;
			m_DeckCardCountText.text = m_DeckCardCount.ToString();
			OnPressBack();
			m_DeckEditScreen.OnCloseDeckCardPlusMinusScreen(m_DeckCardCount);
			SoundManager.GenericConfirm();
		}
	}

	public void OnInputChanged(string text)
	{
		int num = Mathf.FloorToInt(GameInstance.GetInvariantCultureDecimal(text));
		m_DeckCardAmountInputDisplay.text = num.ToString();
		m_DeckCardAmountInputDisplay.gameObject.SetActive(value: true);
		m_DeckCardCountText.gameObject.SetActive(value: false);
	}

	public void OnInputTextSelected(string text)
	{
		m_DeckCardAmountInputDisplay.gameObject.SetActive(value: true);
		m_DeckCardAmountInput.text = m_DeckCardCount.ToString();
		m_DeckCardCountText.gameObject.SetActive(value: false);
	}

	public void OnInputTextUpdated(string text)
	{
		int deckCardCount = m_DeckCardCount;
		int num = Mathf.FloorToInt(GameInstance.GetInvariantCultureDecimal(text));
		if (num <= 0)
		{
			num = 0;
		}
		if (num >= 4)
		{
			num = 4;
		}
		if (num <= 0)
		{
			OnPressRemoveAllBtn();
			return;
		}
		int num2 = num - deckCardCount;
		if (num2 > 0)
		{
			int num3 = 4 - m_SameMonsterTypeCardCount;
			if (num2 > num3)
			{
				num2 = num3;
			}
			num3 = GameInstance.GetMaxDeckCardCount() - m_TotalDeckCardCount;
			if (num2 > num3)
			{
				num2 = num3;
			}
			if (num2 > m_AlbumCount)
			{
				num2 = m_AlbumCount;
			}
			if (num2 > 0)
			{
				CPlayerData.ReduceCard(m_CardData, num2);
				m_DeckEditScreen.UpdateDeckCompactData(num2);
				m_SameMonsterTypeCardCount += num2;
				m_AlbumCount -= num2;
				m_DeckCardCount += num2;
				m_TotalDeckCardCount += num2;
				m_InAlbumCountText.text = LocalizationManager.GetTranslation("In Album") + " : " + m_AlbumCount;
				m_DeckCardCountText.text = m_DeckCardCount.ToString();
				m_IsUpdateDeckEditUI = true;
			}
		}
		else if (num2 < 0)
		{
			int num4 = Mathf.Abs(num2);
			CPlayerData.AddCard(m_CardData, num4);
			m_DeckEditScreen.UpdateDeckCompactData(-num4);
			m_SameMonsterTypeCardCount -= num4;
			m_AlbumCount += num4;
			m_DeckCardCount -= num4;
			m_TotalDeckCardCount -= num4;
			m_InAlbumCountText.text = LocalizationManager.GetTranslation("In Album") + " : " + m_AlbumCount;
			m_DeckCardCountText.text = m_DeckCardCount.ToString();
			m_IsUpdateDeckEditUI = true;
		}
		m_DeckCardAmountInputDisplay.text = m_DeckCardCount.ToString();
		m_DeckCardCountText.text = m_DeckCardCount.ToString();
		m_DeckCardAmountInputDisplay.gameObject.SetActive(value: false);
		m_DeckCardCountText.gameObject.SetActive(value: true);
	}
}
