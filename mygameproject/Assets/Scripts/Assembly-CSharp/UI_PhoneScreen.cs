using System.Collections;
using System.Collections.Generic;
using GA;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_PhoneScreen : UIScreenBase
{
	public TextMeshProUGUI m_TimeText;

	public TextMeshProUGUI m_DayText;

	public Image m_BatteryFill;

	public List<Button> m_PhoneButtonList;

	public GameObject m_RentBillNotification;

	public Camera m_FixedFOVCamera;

	private Coroutine m_DisableFOVCameraCoroutine;

	protected override void Awake()
	{
		base.Awake();
		if (m_FixedFOVCamera != null)
		{
			m_FixedFOVCamera.enabled = false;
		}
		if (!PlatformManager.Instance.UseNativeGallery())
		{
			return;
		}
		Transform[] componentsInChildren = GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.name.Contains("PhotoGallery"))
			{
				transform.gameObject.SetActive(value: false);
				break;
			}
		}
	}

	protected override void RunUpdate()
	{
		base.RunUpdate();
		m_TimeText.text = CSingleton<LightManager>.Instance.m_TimeString;
		m_BatteryFill.fillAmount = 1f - CSingleton<LightManager>.Instance.GetPercentTillDayEnd();
	}

	protected override void OnOpenScreen()
	{
		if (m_DisableFOVCameraCoroutine != null)
		{
			StopCoroutine(m_DisableFOVCameraCoroutine);
		}
		if (m_FixedFOVCamera != null)
		{
			m_FixedFOVCamera.enabled = true;
		}
		base.OnOpenScreen();
		SetPhoneButtonRaycastEnable(isEnable: true);
		m_DayText.text = CSingleton<GameUIScreen>.Instance.m_DayText.text;
	}

	protected override void OnCloseScreen()
	{
		if (m_DisableFOVCameraCoroutine != null)
		{
			StopCoroutine(m_DisableFOVCameraCoroutine);
		}
		m_DisableFOVCameraCoroutine = StartCoroutine(DelayDisableFOVCamera());
		base.OnCloseScreen();
		SetPhoneButtonRaycastEnable(isEnable: false);
	}

	private IEnumerator DelayDisableFOVCamera()
	{
		yield return new WaitForSeconds(0.3f);
		if (m_FixedFOVCamera != null)
		{
			m_FixedFOVCamera.enabled = false;
		}
	}

	public void OnPressExitPhoneMode()
	{
		PhoneManager.ExitPhoneMode();
	}

	public void OnPressBuyProductBtn()
	{
		SoundManager.PlayAudio("SFX_ButtonLightTap", 0.15f);
		OpenChildScreen(CSingleton<PhoneManager>.Instance.m_RestockItemScreen);
		PhoneManager.SetCanClosePhone(canClose: false);
		SetPhoneButtonRaycastEnable(isEnable: false);
	}

	public void OnPressBuyBoardGameProductBtn()
	{
		SoundManager.PlayAudio("SFX_ButtonLightTap", 0.15f);
		OpenChildScreen(CSingleton<PhoneManager>.Instance.m_RestockItemBoardGameScreen);
		PhoneManager.SetCanClosePhone(canClose: false);
		SetPhoneButtonRaycastEnable(isEnable: false);
	}

	public void OnPressBuyFurnitureBtn()
	{
		SoundManager.PlayAudio("SFX_ButtonLightTap", 0.15f);
		OpenChildScreen(CSingleton<PhoneManager>.Instance.m_FurnitureShopUIScreen);
		PhoneManager.SetCanClosePhone(canClose: false);
		SetPhoneButtonRaycastEnable(isEnable: false);
	}

	public void OnPressExpandShopBtn()
	{
		SoundManager.PlayAudio("SFX_ButtonLightTap", 0.15f);
		OpenChildScreen(CSingleton<PhoneManager>.Instance.m_ExpandShopUIScreen);
		PhoneManager.SetCanClosePhone(canClose: false);
		SetPhoneButtonRaycastEnable(isEnable: false);
	}

	public void OnPressSettingBtn()
	{
		SoundManager.PlayAudio("SFX_ButtonLightTap", 0.15f);
		SettingScreen.OpenScreen(isTitleScreen: false);
	}

	public void OnPressManageEventBtn()
	{
		SoundManager.PlayAudio("SFX_ButtonLightTap", 0.15f);
		OpenChildScreen(CSingleton<PhoneManager>.Instance.m_SetGameEventUIScreen);
		PhoneManager.SetCanClosePhone(canClose: false);
		SetPhoneButtonRaycastEnable(isEnable: false);
	}

	public void OnPressHireWorkerBtn()
	{
		SoundManager.PlayAudio("SFX_ButtonLightTap", 0.15f);
		OpenChildScreen(CSingleton<PhoneManager>.Instance.m_HireWorkerScreen);
		PhoneManager.SetCanClosePhone(canClose: false);
		SetPhoneButtonRaycastEnable(isEnable: false);
	}

	public void OnPressCustomerReviewBtn()
	{
		SoundManager.PlayAudio("SFX_ButtonLightTap", 0.15f);
		OpenChildScreen(CSingleton<PhoneManager>.Instance.m_CustomerReviewScreen);
		PhoneManager.SetCanClosePhone(canClose: false);
		SetPhoneButtonRaycastEnable(isEnable: false);
	}

	public void OnPressCheckPriceScreenBtn()
	{
		SoundManager.PlayAudio("SFX_ButtonLightTap", 0.15f);
		OpenChildScreen(CSingleton<PhoneManager>.Instance.m_CheckPriceScreen);
		PhoneManager.SetCanClosePhone(canClose: false);
		SetPhoneButtonRaycastEnable(isEnable: false);
	}

	public void OnPressRentBillBtn()
	{
		SoundManager.PlayAudio("SFX_ButtonLightTap", 0.15f);
		OpenChildScreen(CSingleton<PhoneManager>.Instance.m_RentBillScreen);
		PhoneManager.SetCanClosePhone(canClose: false);
		SetPhoneButtonRaycastEnable(isEnable: false);
	}

	public void OnPressBuyDecorationBtn()
	{
		SoundManager.PlayAudio("SFX_ButtonLightTap", 0.15f);
		OpenChildScreen(CSingleton<PhoneManager>.Instance.m_ShopBuyDecoUIScreen);
		PhoneManager.SetCanClosePhone(canClose: false);
		SetPhoneButtonRaycastEnable(isEnable: false);
	}

	public void OnPressGradingCardBtn()
	{
		SoundManager.PlayAudio("SFX_ButtonLightTap", 0.15f);
		OpenChildScreen(CSingleton<PhoneManager>.Instance.m_GradeCardWebsiteUIScreen);
		PhoneManager.SetCanClosePhone(canClose: false);
		SetPhoneButtonRaycastEnable(isEnable: false);
	}

	public void OnPressHostTournamentBtn()
	{
		SoundManager.PlayAudio("SFX_ButtonLightTap", 0.15f);
		OpenChildScreen(CSingleton<PhoneManager>.Instance.m_HostTournamentScreen);
		PhoneManager.SetCanClosePhone(canClose: false);
		SetPhoneButtonRaycastEnable(isEnable: false);
	}

	public void OnPressCameraBtn()
	{
		SoundManager.PlayAudio("SFX_ButtonLightTap", 0.15f);
		OpenChildScreen(CSingleton<PhoneManager>.Instance.m_CameraPhoneScreen);
		PhoneManager.SetCanClosePhone(canClose: false);
		SetPhoneButtonRaycastEnable(isEnable: false);
	}

	public void OnPressScannerBtn()
	{
		SoundManager.PlayAudio("SFX_ButtonLightTap", 0.15f);
		OpenChildScreen(CSingleton<PhoneManager>.Instance.m_ScannerRestockScreen);
		PhoneManager.SetCanClosePhone(canClose: false);
		SetPhoneButtonRaycastEnable(isEnable: false);
	}

	public void OnPressPhotoGalleryBtn()
	{
		SoundManager.PlayAudio("SFX_ButtonLightTap", 0.15f);
		OpenChildScreen(CSingleton<PhoneManager>.Instance.m_CameraPhotoGalleryScreen);
		PhoneManager.SetCanClosePhone(canClose: false);
		SetPhoneButtonRaycastEnable(isEnable: false);
	}

	public void SetBillNotificationVisible(bool isVisible)
	{
		m_RentBillNotification.SetActive(isVisible);
	}

	protected override void OnChildScreenClosed(UIScreenBase childScreen)
	{
		PhoneManager.SetCanClosePhone(canClose: true);
		SetPhoneButtonRaycastEnable(isEnable: true);
	}

	private void SetPhoneButtonRaycastEnable(bool isEnable)
	{
		for (int i = 0; i < m_PhoneButtonList.Count; i++)
		{
			m_PhoneButtonList[i].interactable = isEnable;
		}
	}
}
