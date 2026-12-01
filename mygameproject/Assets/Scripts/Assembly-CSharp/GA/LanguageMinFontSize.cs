using System;
using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace GA
{
	[RequireComponent(typeof(TMP_Text))]
	public class LanguageMinFontSize : MonoBehaviour
	{
		[Serializable]
		public class LanguageOverride
		{
			public string languageCode = "ja";

			public float minFontSize = 12f;
		}

		[Tooltip("Autosize floor used by every language without an override. Set to the design size so those languages never shrink.")]
		[SerializeField]
		private float m_DefaultMinFontSize = 14f;

		[Tooltip("Languages allowed to shrink further, and how far.")]
		[SerializeField]
		private List<LanguageOverride> m_Overrides = new List<LanguageOverride>
		{
			new LanguageOverride
			{
				languageCode = "ja",
				minFontSize = 12f
			}
		};

		private TMP_Text m_Label;

		private void Awake()
		{
			m_Label = GetComponent<TMP_Text>();
		}

		private void OnEnable()
		{
			CEventManager.AddListener<CEventPlayer_OnLanguageChanged>(OnLanguageChanged);
			Apply();
		}

		private void OnDisable()
		{
			CEventManager.RemoveListener<CEventPlayer_OnLanguageChanged>(OnLanguageChanged);
		}

		private void OnLanguageChanged(CEventPlayer_OnLanguageChanged evt)
		{
			Apply();
		}

		private void Apply()
		{
			if (m_Label == null)
			{
				return;
			}
			string currentLanguageCode = LocalizationManager.CurrentLanguageCode;
			float fontSizeMin = m_DefaultMinFontSize;
			if (m_Overrides != null)
			{
				for (int i = 0; i < m_Overrides.Count; i++)
				{
					if (m_Overrides[i] != null && m_Overrides[i].languageCode == currentLanguageCode)
					{
						fontSizeMin = m_Overrides[i].minFontSize;
						break;
					}
				}
			}
			m_Label.enableAutoSizing = true;
			m_Label.fontSizeMin = fontSizeMin;
		}
	}
}
