using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayCardGameManager : CSingleton<PlayCardGameManager>
{
	public PlayTableGame m_PlayTableGame;

	public DeckListScreen m_DeckListScreen;

	public DeckEditScreen m_DeckEditScreen;

	public WorkbenchUIScreen m_WorkbenchUIScreen;

	public PlayCardRulebookScreen m_PlayCardRulebookScreen;

	public List<string> m_DeckCopyStringList;

	public string m_DeckCopyStringTest;

	public List<string> m_DeckPasteStringList;

	public List<CompactCardDataAmount> m_PasteCardDataListTest;

	public static void OpenDeckListScreen()
	{
		CSingleton<PlayCardGameManager>.Instance.m_WorkbenchUIScreen.m_ScreenGrp.SetActive(value: false);
		CSingleton<PlayCardGameManager>.Instance.m_DeckListScreen.OpenScreen();
	}

	public static void OnCloseDeckListScreen()
	{
		CSingleton<PlayCardGameManager>.Instance.m_WorkbenchUIScreen.OnCloseEditDeckScreen();
		CSingleton<PlayCardGameManager>.Instance.m_WorkbenchUIScreen.m_ScreenGrp.SetActive(value: true);
	}

	public static void OpenRulebookScreen()
	{
		CSingleton<PlayCardGameManager>.Instance.m_WorkbenchUIScreen.m_ScreenGrp.SetActive(value: false);
		CSingleton<PlayCardGameManager>.Instance.m_PlayCardRulebookScreen.OpenScreen();
	}

	public static void OnCloseRulebookScreen()
	{
		CSingleton<PlayCardGameManager>.Instance.m_WorkbenchUIScreen.OnCloseRulebookScreen();
		CSingleton<PlayCardGameManager>.Instance.m_WorkbenchUIScreen.m_ScreenGrp.SetActive(value: true);
	}

	public static void DeckEditScreenSetGameUIVisible(bool isVisible)
	{
		CSingleton<PlayCardGameManager>.Instance.m_DeckEditScreen.SetGameUIVisible(isVisible);
	}

	public static void UpdateSelectedCardData(CardData cardData)
	{
		CSingleton<PlayCardGameManager>.Instance.m_DeckEditScreen.UpdateSelectedCardData(cardData);
	}

	public static void SetPlayTable(InteractablePlayTable playTable, bool isSideA)
	{
		CSingleton<PlayCardGameManager>.Instance.m_PlayTableGame.SetPlayTable(playTable, isSideA);
	}

	public void CopyDeckDataToClipboard(List<CompactCardDataAmount> compactCardDataAmountList)
	{
		string text = "";
		m_DeckCopyStringList.Clear();
		EMonsterType eMonsterType = EMonsterType.None;
		for (int i = 0; i < compactCardDataAmountList.Count; i++)
		{
			eMonsterType = CPlayerData.GetMonsterTypeFromCardSaveIndex(compactCardDataAmountList[i].cardSaveIndex, compactCardDataAmountList[i].expansionType);
			string text2 = "N";
			if (compactCardDataAmountList[i].isDestiny)
			{
				text2 = "B";
			}
			string text3 = "";
			int num = compactCardDataAmountList[i].cardSaveIndex + 1;
			text3 = ((num >= 10) ? ((num >= 100) ? num.ToString() : ("0" + num)) : ("00" + num));
			text = compactCardDataAmountList[i].amount + "X " + InventoryBase.GetMonsterData(eMonsterType).GetName() + " " + compactCardDataAmountList[i].expansionType.ToString() + " " + text2 + " " + text3;
			m_DeckCopyStringList.Add(text);
		}
		m_DeckCopyStringTest = "";
		for (int j = 0; j < m_DeckCopyStringList.Count; j++)
		{
			m_DeckCopyStringTest += m_DeckCopyStringList[j];
			if (j >= m_DeckCopyStringList.Count - 1)
			{
				break;
			}
			m_DeckCopyStringTest += "\n";
		}
		GUIUtility.systemCopyBuffer = m_DeckCopyStringTest;
	}

	public List<CompactCardDataAmount> PasteDeckDataFromClipboard(string deckCopyString)
	{
		if (string.IsNullOrWhiteSpace(deckCopyString))
		{
			return null;
		}
		try
		{
			string[] source = deckCopyString.Split(new string[2] { "\r\n", "\n" }, StringSplitOptions.None);
			string[] array = string.Join("\n", source.Where((string line) => !string.IsNullOrWhiteSpace(line)).ToArray()).Split('\n');
			m_DeckPasteStringList.Clear();
			new List<string>();
			string[] array2 = array;
			foreach (string item in array2)
			{
				m_DeckPasteStringList.Add(item);
			}
			List<CompactCardDataAmount> list = new List<CompactCardDataAmount>();
			for (int num2 = 0; num2 < m_DeckPasteStringList.Count; num2++)
			{
				list.Add(GetCompactCardDataAmountFromCardDataString(m_DeckPasteStringList[num2]));
			}
			int num3 = 0;
			for (int num4 = 0; num4 < list.Count; num4++)
			{
				num3 += list[num4].amount;
			}
			if (num3 > 50)
			{
				return null;
			}
			if (CheckValidDeckSameMonsterTypeCardCount(list))
			{
				return list;
			}
		}
		catch
		{
		}
		return null;
	}

	public bool CheckValidDeckSameMonsterTypeCardCount(List<CompactCardDataAmount> compactCardDataAmountList)
	{
		CardData cardData = null;
		CompactCardDataAmount compactCardDataAmount = null;
		List<EMonsterType> list = new List<EMonsterType>();
		for (int i = 0; i < compactCardDataAmountList.Count; i++)
		{
			compactCardDataAmount = compactCardDataAmountList[i];
			cardData = CPlayerData.GetCardData(compactCardDataAmount.cardSaveIndex, compactCardDataAmount.expansionType, compactCardDataAmount.isDestiny);
			if (!list.Contains(cardData.monsterType))
			{
				list.Add(cardData.monsterType);
			}
		}
		int num = 0;
		for (int j = 0; j < list.Count; j++)
		{
			EMonsterType eMonsterType = list[j];
			num = 0;
			for (int k = 0; k < compactCardDataAmountList.Count; k++)
			{
				cardData = CPlayerData.GetCardData(compactCardDataAmountList[k].cardSaveIndex, compactCardDataAmountList[k].expansionType, compactCardDataAmountList[k].isDestiny);
				if (cardData.monsterType == eMonsterType)
				{
					num += compactCardDataAmountList[k].amount;
				}
			}
			if (num > 4)
			{
				return false;
			}
		}
		return true;
	}

	private CompactCardDataAmount GetCompactCardDataAmountFromCardDataString(string deckPasteString)
	{
		CompactCardDataAmount compactCardDataAmount = new CompactCardDataAmount();
		char[] separator = new char[1] { ' ' };
		string[] array = deckPasteString.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length < 5)
		{
			throw new FormatException("Invalid deck data line");
		}
		int amount = int.Parse(array[0].Replace("X", ""));
		compactCardDataAmount.amount = amount;
		ECardExpansionType expansionType = (ECardExpansionType)Enum.Parse(value: array[2], enumType: typeof(ECardExpansionType));
		compactCardDataAmount.expansionType = expansionType;
		if (array[3] == "N")
		{
			compactCardDataAmount.isDestiny = false;
		}
		else
		{
			compactCardDataAmount.isDestiny = true;
		}
		int cardSaveIndex = int.Parse(array[4]) - 1;
		compactCardDataAmount.cardSaveIndex = cardSaveIndex;
		return compactCardDataAmount;
	}
}
