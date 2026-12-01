using TMPro;
using UnityEngine;

public class PauseScreen : CSingleton<PauseScreen>
{
	public ControllerScreenUIExtension m_ControllerScreenUIExtension;

	public GameObject m_ScreenGrp;

	public TextMeshProUGUI m_VersionText;

	private bool m_IsCursorVisible;

	private bool m_IsCameraEnabled;

	private CursorLockMode m_CursorLockMode;

	private void Awake()
	{
		UILayer.Apply(this, 200);
	}

	public static void OpenScreen()
	{
		if (CSingleton<PauseScreen>.Instance.m_ScreenGrp.activeSelf)
		{
			CloseScreen();
			return;
		}
		CSingleton<ShelfManager>.Instance.SaveInteractableObjectData();
		CSingleton<PauseScreen>.Instance.m_IsCursorVisible = Cursor.visible;
		CSingleton<PauseScreen>.Instance.m_CursorLockMode = InputManager.GetCursorLockMode();
		CSingleton<PauseScreen>.Instance.m_IsCameraEnabled = CSingleton<InteractionPlayerController>.Instance.m_CameraController.enabled;
		CSingleton<InteractionPlayerController>.Instance.ShowCursor();
		CSingleton<PauseScreen>.Instance.m_VersionText.text = "v" + Application.version;
		CSingleton<PauseScreen>.Instance.m_ScreenGrp.SetActive(value: true);
		SoundManager.MuteAllSound();
		ControllerScreenUIExtManager.OnOpenScreen(CSingleton<PauseScreen>.Instance.m_ControllerScreenUIExtension);
		Time.timeScale = 0f;
	}

	public static void CloseScreen()
	{
		if (CSingleton<SaveLoadGameSlotSelectScreen>.Instance.m_ScreenGrp.activeSelf)
		{
			SaveLoadGameSlotSelectScreen.CloseScreen();
			return;
		}
		if (CSingleton<SettingScreen>.Instance.m_ScreenGrp.activeSelf)
		{
			SettingScreen.CloseScreen();
			return;
		}
		Time.timeScale = 1f;
		SoundManager.UnMuteAllSound();
		CSingleton<PauseScreen>.Instance.m_ScreenGrp.SetActive(value: false);
		if (InputManager.GetCursorLockMode() == CursorLockMode.Confined && !CSingleton<InputManager>.Instance.m_IsControllerActive)
		{
			Cursor.visible = true;
		}
		else
		{
			Cursor.visible = false;
		}
		if (CSingleton<PauseScreen>.Instance.m_CursorLockMode == CursorLockMode.Locked)
		{
			CenterDot.SetVisibility(isVisible: true);
		}
		InputManager.SetCursorLockMode(CSingleton<PauseScreen>.Instance.m_CursorLockMode);
		CSingleton<InteractionPlayerController>.Instance.m_CameraController.enabled = CSingleton<PauseScreen>.Instance.m_IsCameraEnabled;
		SoundManager.GenericLightTap();
		ControllerScreenUIExtManager.OnCloseScreen(CSingleton<PauseScreen>.Instance.m_ControllerScreenUIExtension);
		CSingleton<InteractionPlayerController>.Instance.ResetMousePress();
	}

	public void OnPressSetting()
	{
		SoundManager.GenericLightTap();
		SettingScreen.OpenScreen(isTitleScreen: false);
	}

	public void OpenLoadGameSlotScreen()
	{
		SoundManager.GenericLightTap();
		SaveLoadGameSlotSelectScreen.OpenScreen(isSaveState: false);
	}

	public void OpenSaveGameSlotScreen()
	{
		SoundManager.GenericLightTap();
		SaveLoadGameSlotSelectScreen.OpenScreen(isSaveState: true);
	}

	public void OnPressBackMenu()
	{
		Time.timeScale = 1f;
		SoundManager.GenericLightTap();
		CSingleton<ShelfManager>.Instance.SaveInteractableObjectData();
		CSingleton<CGameManager>.Instance.SaveGameData(0);
		CSingleton<CGameManager>.Instance.LoadMainLevelAsync("Title");
		CloseScreen();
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
