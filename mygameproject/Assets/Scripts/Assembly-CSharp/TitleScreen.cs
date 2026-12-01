using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TitleScreen : MonoBehaviour
{
	public ControllerScreenUIExtension m_ControllerScreenUIExtension;

	public ControllerScreenUIExtension m_ControllerScreenUIExtension_OverwriteSaveScreen;

	public GameObject m_ConfirmOverwriteSaveScreen;

	public Button m_ContinueButton;

	public Button m_LoadGameButton;

	public TextMeshProUGUI m_VersionText;

	private bool m_IsOpeningLevel;

	private void Start()
	{
		if (CSaveLoad.HasSaveFile(0))
		{
			m_ContinueButton.interactable = true;
		}
		else
		{
			m_ContinueButton.interactable = false;
		}
		if (!CSaveLoad.HasSaveFile(0) && !CSaveLoad.HasSaveFile(1) && !CSaveLoad.HasSaveFile(2))
		{
			CSaveLoad.HasSaveFile(3);
		}
		m_VersionText.text = "v" + Application.version;
		ControllerScreenUIExtManager.OnOpenScreen(m_ControllerScreenUIExtension);
	}

	public void OnPressStartGame()
	{
		if (!m_IsOpeningLevel)
		{
			SoundManager.GenericLightTap();
			if (CSaveLoad.HasSaveFile(0) && m_ConfirmOverwriteSaveScreen != null)
			{
				m_ConfirmOverwriteSaveScreen.SetActive(value: true);
				ControllerScreenUIExtManager.OnOpenScreen(m_ControllerScreenUIExtension_OverwriteSaveScreen);
				Debug.Log("Has save file, prompt if want to overwrite");
			}
			else
			{
				m_IsOpeningLevel = true;
				CSingleton<CGameManager>.Instance.LoadMainLevelAsync("StartOptimized");
				ControllerScreenUIExtManager.OnCloseScreen(m_ControllerScreenUIExtension);
			}
		}
	}

	public void OnPressConfirmOverwrite()
	{
		if (!m_IsOpeningLevel)
		{
			CSaveLoad.AutoSaveMoveToEmptySaveSlot();
			SoundManager.GenericLightTap();
			m_IsOpeningLevel = true;
			CSingleton<CGameManager>.Instance.LoadMainLevelAsync("StartOptimized");
			ControllerScreenUIExtManager.OnCloseScreen(m_ControllerScreenUIExtension);
			ControllerScreenUIExtManager.OnCloseScreen(m_ControllerScreenUIExtension_OverwriteSaveScreen);
		}
	}

	public void OnPressCloseOverwrite()
	{
		SoundManager.GenericLightTap();
		if (m_ConfirmOverwriteSaveScreen != null)
		{
			m_ConfirmOverwriteSaveScreen.SetActive(value: false);
			ControllerScreenUIExtManager.OnCloseScreen(m_ControllerScreenUIExtension_OverwriteSaveScreen);
		}
	}

	public void OnPressLoadGame()
	{
		if (!m_IsOpeningLevel)
		{
			if (SaveLoadGameSlotSelectScreen.IsSlotBlockedByRevokedEntitlement(0))
			{
				SaveLoadGameSlotSelectScreen.OpenDlcRevokedScreen();
				return;
			}
			SoundManager.GenericLightTap();
			m_IsOpeningLevel = true;
			CSingleton<CGameManager>.Instance.LoadMainLevelAsync("StartOptimized", 0);
			ControllerScreenUIExtManager.OnCloseScreen(m_ControllerScreenUIExtension);
		}
	}

	public void OpenLoadGameSlotScreen()
	{
		if (!m_IsOpeningLevel)
		{
			SoundManager.GenericLightTap();
			SaveLoadGameSlotSelectScreen.OpenScreen(isSaveState: false);
		}
	}

	public void OnPressSetting()
	{
		SoundManager.GenericLightTap();
		SettingScreen.OpenScreen(isTitleScreen: true);
	}

	public void OnPressQuit()
	{
		SoundManager.GenericLightTap();
		Application.Quit();
	}

	public void OnPressWishlistOnSteam()
	{
		Application.OpenURL("https://store.steampowered.com/app/3070070?utm_source=prologue&utm_campaign=prologue1&utm_medium=game");
	}

	public void OnPressFeedbackBtn()
	{
		Application.OpenURL("https://steamcommunity.com/app/3070070/discussions/");
	}

	public void OnPressDiscordBtn()
	{
		Application.OpenURL("https://discord.gg/2YaaUZzrRY");
	}

	public void OnPressPlushieBtn()
	{
		Application.OpenURL("https://www.makeship.com/shop/creator/opneon-games");
	}
}
