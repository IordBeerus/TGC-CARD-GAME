using System;
using System.Collections.Generic;

namespace GA
{
	public class PreOrderManager
	{
		private bool m_Granted;

		private float m_AdditionalFunds = 5000f;

		private static readonly ENotEnoughResourceText[] m_Notifications = new ENotEnoughResourceText[1] { ENotEnoughResourceText.PreOrderFundsGranted };

		private bool m_BonusJustGranted;

		public void Grant()
		{
			CEventManager.QueueEvent(new CEventPlayer_AddCoin(m_AdditionalFunds));
			m_Granted = true;
			m_BonusJustGranted = true;
			CPlayerData.m_EntitlementsBonus.isPreOrderGranted = true;
		}

		public bool HasGrantedInCurrentSave()
		{
			return CPlayerData.m_EntitlementsBonus.isPreOrderGranted;
		}

		public bool BonusJustGranted()
		{
			bool bonusJustGranted = m_BonusJustGranted;
			m_BonusJustGranted = false;
			return bonusJustGranted;
		}

		public bool IsFurnitureForCurrentPlatform(EObjectType type)
		{
			return false;
		}

		public bool IsPreOrderFurniture(EObjectType type)
		{
			if (type != EObjectType.PSPreOrderCardTable && type != EObjectType.PSPreOrderPlaytable && type != EObjectType.PSPreOrderPackOpener && type != EObjectType.XboxPreOrderCardTable && type != EObjectType.XboxPreOrderPlaytable)
			{
				return type == EObjectType.XboxPreOrderPackOpener;
			}
			return true;
		}

		public IReadOnlyList<ENotEnoughResourceText> GetNotifications()
		{
			if (!m_Granted)
			{
				return Array.Empty<ENotEnoughResourceText>();
			}
			m_Granted = false;
			return m_Notifications;
		}
	}
}
