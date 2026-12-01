using System;

[Serializable]
public class TournamentPrizeData
{
	public CardData m_CardData;

	public EItemType m_ItemType;

	public int m_Count;

	public bool IsItem()
	{
		return m_ItemType != EItemType.None;
	}

	public bool IsCard()
	{
		if (m_CardData != null)
		{
			return m_CardData.monsterType != EMonsterType.None;
		}
		return false;
	}
}
