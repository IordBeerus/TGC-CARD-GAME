public class CEventPlayer_GrantEntitlementsBonus : CEvent
{
	public bool m_IsAfterShopNaming { get; private set; }

	public CEventPlayer_GrantEntitlementsBonus(bool isAfterShopNaming)
	{
		m_IsAfterShopNaming = isAfterShopNaming;
	}
}
