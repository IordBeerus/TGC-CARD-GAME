using System.Collections;
using System.Collections.Generic;
using GA;
using UnityEngine;

public class SaveLoadGameSlotSelectScreen : CSingleton<SaveLoadGameSlotSelectScreen>
{
	public ControllerScreenUIExtension m_ControllerScreenUIExtension;

	public ControllerScreenUIExtension m_ControllerScreenUIExtension_OverwriteSaveFileScreen;

	public ControllerScreenUIExtension m_ControllerScreenUIExtension_OverwriteLoadGameAutoSaveFileScreen;

	public ControllerScreenUIExtension m_ControllerScreenUIExtension_DlcRevokedScreen;

	public GameObject m_ScreenGrp;

	public GameObject m_OverwriteSaveFileScreenGrp;

	public GameObject m_OverwriteLoadGameAutoSaveFileScreenGrp;

	public GameObject m_DlcRevokedScreenGrp;

	public GameObject m_LoadGameText;

	public GameObject m_SaveGameText;

	public GameObject m_SavingGameScreen;

	public List<SaveLoadSlotPanelUI> m_SaveLoadSlotPanelUIList;

	private static List<LoadSavedSlotData> m_SavedDataList = new List<LoadSavedSlotData>();

	private bool m_IsOpeningLevel;

	private bool m_IsSavingGame;

	private bool m_IsSaveState;

	private static bool m_IsDataLoaded = false;

	private int m_CurrentSaveSlotIndex;

	private void Start()
	{
		UILayer.Apply(this, 250);
		CSingleton<SaveLoadGameSlotSelectScreen>.Instance.LoadAllSlotsIfNeeded();
	}

	public static void OpenScreen(bool isSaveState)
	{
		if (!CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_IsSavingGame)
		{
			CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_IsSaveState = isSaveState;
			CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_LoadGameText.SetActive(!isSaveState);
			CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_SaveGameText.SetActive(isSaveState);
			CSingleton<SaveLoadGameSlotSelectScreen>.Instance.LoadAllSlotsIfNeeded();
			for (int i = 0; i < m_SavedDataList.Count; i++)
			{
				CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_SaveLoadSlotPanelUIList[i].LoadSlotData(m_SavedDataList[i]);
				CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_SaveLoadSlotPanelUIList[i].SetSaveOrLoadState(isSaveState);
			}
			CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_ScreenGrp.SetActive(value: true);
			SoundManager.GenericMenuOpen();
			ControllerScreenUIExtManager.OnOpenScreen(CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_ControllerScreenUIExtension);
		}
	}

	public static void CloseScreen()
	{
		if (!CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_IsSavingGame)
		{
			if (CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_DlcRevokedScreenGrp != null && CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_DlcRevokedScreenGrp.activeSelf)
			{
				CSingleton<SaveLoadGameSlotSelectScreen>.Instance.CloseDlcRevokedScreen();
				return;
			}
			if (CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_OverwriteSaveFileScreenGrp.activeSelf)
			{
				CSingleton<SaveLoadGameSlotSelectScreen>.Instance.CloseConfirmOverwriteSaveScreen();
				return;
			}
			if (CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_OverwriteLoadGameAutoSaveFileScreenGrp.activeSelf)
			{
				CSingleton<SaveLoadGameSlotSelectScreen>.Instance.CloseConfirmOverwriteLoadGameAutoSaveScreen();
				return;
			}
			CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_ScreenGrp.SetActive(value: false);
			SoundManager.GenericMenuClose();
			ControllerScreenUIExtManager.OnCloseScreen(CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_ControllerScreenUIExtension);
		}
	}

	public void OnPressLoadGame(int slotIndex)
	{
		if (!m_IsSavingGame && !m_IsOpeningLevel)
		{
			if (IsSlotBlockedByRevokedEntitlement(slotIndex))
			{
				OpenDlcRevokedScreen();
			}
			else if (slotIndex != 0 && m_SavedDataList.Count > 0 && m_SavedDataList[0].hasSaveData)
			{
				SoundManager.GenericMenuOpen();
				m_CurrentSaveSlotIndex = slotIndex;
				CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_OverwriteLoadGameAutoSaveFileScreenGrp.SetActive(value: true);
				ControllerScreenUIExtManager.OnOpenScreen(CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_ControllerScreenUIExtension_OverwriteLoadGameAutoSaveFileScreen);
			}
			else
			{
				SoundManager.GenericLightTap();
				m_IsOpeningLevel = true;
				CSingleton<CGameManager>.Instance.m_CurrentSaveLoadSlotSelectedIndex = slotIndex;
				CSingleton<CGameManager>.Instance.m_IsManualSaveLoad = true;
				CSingleton<CGameManager>.Instance.LoadMainLevelAsync("StartOptimized", 0);
			}
		}
	}

	public void OnPressSaveGame(int slotIndex)
	{
		if (!m_IsSavingGame)
		{
			if (m_SavedDataList[slotIndex].hasSaveData && m_SavedDataList[slotIndex].name != CPlayerData.PlayerName)
			{
				SoundManager.GenericMenuOpen();
				m_CurrentSaveSlotIndex = slotIndex;
				CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_OverwriteSaveFileScreenGrp.SetActive(value: true);
				ControllerScreenUIExtManager.OnOpenScreen(CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_ControllerScreenUIExtension_OverwriteSaveFileScreen);
				return;
			}
			m_CurrentSaveSlotIndex = slotIndex;
			SoundManager.GenericLightTap();
			CSingleton<CGameManager>.Instance.m_CurrentSaveLoadSlotSelectedIndex = slotIndex;
			CSingleton<CGameManager>.Instance.m_IsManualSaveLoad = true;
			CSingleton<ShelfManager>.Instance.SaveInteractableObjectData();
			CSingleton<CGameManager>.Instance.SaveGameData(slotIndex);
			m_IsSavingGame = true;
			m_SavingGameScreen.gameObject.SetActive(value: true);
			StartCoroutine(DelaySavingGame());
		}
	}

	public void OnPressConfirmOverwriteSave()
	{
		if (!m_IsSavingGame)
		{
			SoundManager.GenericLightTap();
			CSingleton<CGameManager>.Instance.m_CurrentSaveLoadSlotSelectedIndex = m_CurrentSaveSlotIndex;
			CSingleton<CGameManager>.Instance.m_IsManualSaveLoad = true;
			CSingleton<ShelfManager>.Instance.SaveInteractableObjectData();
			CSingleton<CGameManager>.Instance.SaveGameData(m_CurrentSaveSlotIndex);
			m_IsSavingGame = true;
			m_SavingGameScreen.gameObject.SetActive(value: true);
			StartCoroutine(DelaySavingGame());
			CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_OverwriteSaveFileScreenGrp.SetActive(value: false);
			ControllerScreenUIExtManager.OnCloseScreen(CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_ControllerScreenUIExtension_OverwriteSaveFileScreen);
		}
	}

	public void CloseConfirmOverwriteSaveScreen()
	{
		if (!CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_IsSavingGame)
		{
			CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_OverwriteSaveFileScreenGrp.SetActive(value: false);
			SoundManager.GenericMenuClose();
			ControllerScreenUIExtManager.OnCloseScreen(CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_ControllerScreenUIExtension_OverwriteSaveFileScreen);
		}
	}

	public void OnPressConfirmLoadGameOverwriteAutoSave()
	{
		if (!CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_IsSavingGame && !CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_IsOpeningLevel)
		{
			if (IsSlotBlockedByRevokedEntitlement(m_CurrentSaveSlotIndex))
			{
				CloseConfirmOverwriteLoadGameAutoSaveScreen();
				OpenDlcRevokedScreen();
				return;
			}
			CSaveLoad.AutoSaveMoveToEmptySaveSlot();
			SoundManager.GenericLightTap();
			m_IsOpeningLevel = true;
			CSingleton<CGameManager>.Instance.m_CurrentSaveLoadSlotSelectedIndex = m_CurrentSaveSlotIndex;
			CSingleton<CGameManager>.Instance.m_IsManualSaveLoad = true;
			CSingleton<CGameManager>.Instance.LoadMainLevelAsync("StartOptimized", 0);
			CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_OverwriteLoadGameAutoSaveFileScreenGrp.SetActive(value: false);
			ControllerScreenUIExtManager.OnCloseScreen(CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_ControllerScreenUIExtension_OverwriteLoadGameAutoSaveFileScreen);
		}
	}

	public static bool IsSlotBlockedByRevokedEntitlement(int slotIndex)
	{
		if (PlatformManager.Instance == null)
		{
			return false;
		}
		if (slotIndex < 0 || slotIndex >= m_SavedDataList.Count || !m_SavedDataList[slotIndex].hasSaveData)
		{
			return false;
		}
		return PlatformManager.Instance.IsSaveBlockedByRevokedEntitlement(m_SavedDataList[slotIndex]);
	}

	public static void OpenDlcRevokedScreen()
	{
		if (CSingleton<SaveLoadGameSlotSelectScreen>.IsSet && !(CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_DlcRevokedScreenGrp == null))
		{
			SoundManager.GenericMenuOpen();
			CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_DlcRevokedScreenGrp.SetActive(value: true);
			ControllerScreenUIExtManager.OnOpenScreen(CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_ControllerScreenUIExtension_DlcRevokedScreen);
		}
	}

	public void CloseDlcRevokedScreen()
	{
		m_DlcRevokedScreenGrp.SetActive(value: false);
		SoundManager.GenericMenuClose();
		ControllerScreenUIExtManager.OnCloseScreen(m_ControllerScreenUIExtension_DlcRevokedScreen);
	}

	public void CloseConfirmOverwriteLoadGameAutoSaveScreen()
	{
		if (!CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_IsSavingGame)
		{
			CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_OverwriteLoadGameAutoSaveFileScreenGrp.SetActive(value: false);
			SoundManager.GenericMenuClose();
			ControllerScreenUIExtManager.OnCloseScreen(CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_ControllerScreenUIExtension_OverwriteLoadGameAutoSaveFileScreen);
		}
	}

	private IEnumerator DelaySavingGame()
	{
		if (PlatformManager.Instance != null && PlatformManager.Instance.UseNativeSaves())
		{
			int currentSaveSlotIndex = m_CurrentSaveSlotIndex;
			float elapsed = 0f;
			string fileName = string.Format("{0}_{1}", "GameData", currentSaveSlotIndex);
			while (PlatformManager.Instance.IsSaving(fileName))
			{
				yield return null;
				elapsed += Time.unscaledDeltaTime;
			}
			float num = Mathf.Max(0f, 1f - elapsed);
			if (num > 0f)
			{
				yield return new WaitForSecondsRealtime(num);
			}
		}
		else
		{
			yield return new WaitForSecondsRealtime(2f);
		}
		m_SavingGameScreen.gameObject.SetActive(value: false);
		m_IsSavingGame = false;
		if (CSaveLoad.LoadSavedSlotData(m_CurrentSaveSlotIndex))
		{
			m_SavedDataList[m_CurrentSaveSlotIndex] = CGameData.instance.GetLoadSavedSlotData(CSaveLoad.m_SavedGameBackup);
		}
		else
		{
			m_SavedDataList[m_CurrentSaveSlotIndex] = default;
		}
		for (int i = 0; i < m_SavedDataList.Count; i++)
		{
			CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_SaveLoadSlotPanelUIList[i].LoadSlotData(m_SavedDataList[i]);
		}
	}

	private void LoadAllSlotsIfNeeded()
	{
		if (m_IsDataLoaded)
		{
			return;
		}
		m_SavedDataList.Clear();
		for (int i = 0; i < 4; i++)
		{
			if (CSaveLoad.LoadSavedSlotData(i))
			{
				m_SavedDataList.Add(CGameData.instance.GetLoadSavedSlotData(CSaveLoad.m_SavedGameBackup));
			}
			else
			{
				m_SavedDataList.Add(default);
			}
		}
		m_IsDataLoaded = true;
	}

	public static void InvalidateCache()
	{
		m_IsDataLoaded = false;
	}

	public static void UpdateSlot(int slot)
	{
		m_IsDataLoaded = false;
		if (CSingleton<SaveLoadGameSlotSelectScreen>.IsSet && CSingleton<SaveLoadGameSlotSelectScreen>.Instance != null)
		{
			SaveLoadSlotPanelUI saveLoadSlotPanelUI = CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_SaveLoadSlotPanelUIList[slot];
			if (saveLoadSlotPanelUI != null)
			{
				LoadSavedSlotData loadSavedSlotData = CGameData.instance.GetLoadSavedSlotData(CSaveLoad.m_SavedGame);
				m_SavedDataList[slot] = loadSavedSlotData;
				saveLoadSlotPanelUI.LoadSlotData(loadSavedSlotData);
			}
		}
	}
}
