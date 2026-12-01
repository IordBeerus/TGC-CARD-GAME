public class CCheatEvent : CEvent
{
	public enum ECheatType
	{
		IncreaseShopLevel = 0,
		IncreaseMoney = 1
	}

	public ECheatType m_cheatType;

	public CCheatEvent(ECheatType type)
	{
		m_cheatType = type;
	}
}
