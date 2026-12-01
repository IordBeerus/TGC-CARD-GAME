using UnityEngine;

namespace GA
{
	public class InteractableInfiniteCleanser : InteractableAutoCleanser
	{
		[Header("Deluxe - Infinite Scent Machine")]
		[SerializeField]
		private bool m_ClearSmellInOneSpray = true;

		[SerializeField]
		private int m_ClearSmellPotency = 100;

		protected override void Awake()
		{
			base.Awake();
			m_IsNeedRefill = false;
			if (m_ClearSmellInOneSpray)
			{
				m_Potency = m_ClearSmellPotency;
			}
		}

		protected override bool HasEnoughSprayMeter(bool depleteItemContent)
		{
			return true;
		}
	}
}
