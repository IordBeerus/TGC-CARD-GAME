using System;
using System.Collections.Generic;
using UnityEngine;

namespace GA
{
	public class DeluxeEditionManager
	{
		private bool m_Granted;

		private float m_AdditionalFunds = 20000f;

		private EObjectType m_Workbench = EObjectType.Workbench;

		private EItemType m_AscensionPack = EItemType.AscensionCardPack;

		private static readonly ENotEnoughResourceText[] m_Notifications = new ENotEnoughResourceText[3]
		{
			ENotEnoughResourceText.DeluxeEditionFundsGranted,
			ENotEnoughResourceText.DeluxeWorkbenchGranted,
			ENotEnoughResourceText.DeluxeAscensionBoxGranted
		};

		private bool m_BonusJustGranted;

		public void Grant()
		{
			CEventManager.QueueEvent(new CEventPlayer_AddCoin(m_AdditionalFunds));
			Transform randomPackageSpawnPos = RestockManager.GetRandomPackageSpawnPos();
			ShelfManager.SpawnInteractableObjectInPackageBox(m_Workbench, randomPackageSpawnPos.position, randomPackageSpawnPos.rotation);
			RestockManager.SpawnPackageBoxItem(m_AscensionPack, 64, isBigBox: true);
			m_Granted = true;
			m_BonusJustGranted = true;
			CPlayerData.m_EntitlementsBonus.isDeluxeGranted = true;
		}

		public bool HasGrantedInCurrentSave()
		{
			return CPlayerData.m_EntitlementsBonus.isDeluxeGranted;
		}

		public bool BonusJustGranted()
		{
			bool bonusJustGranted = m_BonusJustGranted;
			m_BonusJustGranted = false;
			return bonusJustGranted;
		}

		public bool IsDeluxeFurniture(EObjectType type)
		{
			return type == EObjectType.DeluxeInfiniteScentMachine;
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
