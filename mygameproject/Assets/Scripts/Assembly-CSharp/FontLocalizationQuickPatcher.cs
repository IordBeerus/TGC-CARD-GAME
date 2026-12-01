using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;

public class FontLocalizationQuickPatcher : CSingleton<FontLocalizationQuickPatcher>
{
	public static FontLocalizationQuickPatcher m_Instance;

	public TMP_FontAsset m_MainFont;

	public Material m_MainFontMat;

	public Material m_MainFontMatTopLayer;

	public List<TMP_FontAsset> m_MainFallbackFontAssetTable;

	public FontMaterialData m_DefaultFontMaterialData;

	public List<FontMaterialData> m_FontMaterialDataList;

	private List<TMP_FontAsset> m_FallbackFontAssetTable = new List<TMP_FontAsset>();

	private void Awake()
	{
		if (m_Instance == null)
		{
			m_Instance = this;
		}
		else if (m_Instance != this)
		{
			Object.Destroy(base.gameObject);
		}
		RipFixUtil.DontDestroyOnLoadSafe(this);
	}

	private void Start()
	{
		UpdateFontMaterial();
	}

	private void UpdateFontMaterial()
	{
		FontMaterialData fontMaterialData = null;
		for (int i = 0; i < m_FontMaterialDataList.Count; i++)
		{
			if (m_FontMaterialDataList[i].languageName == LocalizationManager.CurrentLanguageCode)
			{
				fontMaterialData = m_FontMaterialDataList[i];
				break;
			}
		}
		if (fontMaterialData != null)
		{
			m_FallbackFontAssetTable.Clear();
			if (fontMaterialData.m_FallbackFont != null)
			{
				m_FallbackFontAssetTable.Add(fontMaterialData.m_FallbackFont);
			}
			for (int j = 0; j < m_MainFallbackFontAssetTable.Count; j++)
			{
				m_FallbackFontAssetTable.Add(m_MainFallbackFontAssetTable[j]);
			}
			m_MainFont.fallbackFontAssetTable = m_FallbackFontAssetTable;
			m_MainFontMat.SetFloat("_FaceDilate", fontMaterialData.faceDilate);
			m_MainFontMat.SetFloat("_OutlineWidth", fontMaterialData.outlineWidth);
			m_MainFontMatTopLayer.SetFloat("_FaceDilate", fontMaterialData.faceDilate);
			m_MainFontMatTopLayer.SetFloat("_OutlineWidth", fontMaterialData.outlineWidth);
		}
		else
		{
			m_MainFont.fallbackFontAssetTable = m_MainFallbackFontAssetTable;
			m_MainFontMat.SetFloat("_FaceDilate", m_DefaultFontMaterialData.faceDilate);
			m_MainFontMat.SetFloat("_OutlineWidth", m_DefaultFontMaterialData.outlineWidth);
			m_MainFontMatTopLayer.SetFloat("_FaceDilate", m_DefaultFontMaterialData.faceDilate);
			m_MainFontMatTopLayer.SetFloat("_OutlineWidth", m_DefaultFontMaterialData.outlineWidth);
		}
		TMP_ResourceManager.ClearFontAssetGlyphCache();
		RefreshAllText();
	}

	private void RefreshAllText()
	{
		TMP_Text[] array = Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].UpdateMeshPadding();
			array[i].SetAllDirty();
		}
	}

	private void OnEnable()
	{
		if (Application.isPlaying || Application.isMobilePlatform)
		{
			CEventManager.AddListener<CEventPlayer_OnLanguageChanged>(OnLanguageChanged);
		}
	}

	private void OnDisable()
	{
		if (Application.isPlaying || Application.isMobilePlatform)
		{
			CEventManager.RemoveListener<CEventPlayer_OnLanguageChanged>(OnLanguageChanged);
		}
	}

	protected void OnLanguageChanged(CEventPlayer_OnLanguageChanged evt)
	{
		UpdateFontMaterial();
	}
}
