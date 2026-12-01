using System.Linq;
using GA;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;

public class GameTransitionManager : MonoBehaviour
{
	private const float ERROR_INTERVAL = 5f;

	private bool waitingForPlatform = true;

	private float waitTimer;

	private bool splashStarted;

	private bool splashFinished;

	private float fadeDuration = 1f;

	private float splashVisibleDuration = 5f;

	private bool fadeOutStarted;

	private float fadeOutTimer;

	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private Canvas splashCanvas;

	[SerializeField]
	private TextMeshProUGUI splashText;

	private float splashTimer;

	public const string HEALTHY_GAMING_ADVICE_TEXT = "<size=120%>健康游戏忠告</size>\n抵制不良游戏，拒绝盗版游戏。\n注意自我保护，谨防受骗上当。\n适度游戏益脑，沉迷游戏伤身。\n合理安排时间，享受健康生活。\n\n<size=120%>Healthy Gaming Advice</size>\nResist bad games, refuse pirated games.\nProtect yourself, beware of being deceived.\nModerate gaming benefits the brain, addiction to games hurts it.\nArrange your time reasonably, and enjoy a healthy life.";

	private void Update()
	{
		if (waitingForPlatform && PlatformManager.Instance.IsInitialized)
		{
			waitingForPlatform = false;
			SceneManager.LoadScene(1);
			base.enabled = false;
		}
		if (waitingForPlatform && !PlatformManager.Instance.IsInitialized)
		{
			waitTimer += Time.deltaTime;
			if (waitTimer >= 5f)
			{
				Debug.LogError("[GameTransitionManager] Platform initialization is taking too long...");
				waitTimer = 0f;
			}
		}
	}

	private void StartSplash()
	{
		splashStarted = true;
		splashTimer = 0f;
		canvasGroup.alpha = 0f;
		if (!PlatformManager.Instance.HasAnySaves)
		{
			LocalizationManager.CurrentLanguage = PlatformManager.Instance.GetLanguage();
		}
		splashText.gameObject.AddComponent<Localize>().Term = "EarlyAccessWarning";
		Debug.Log("[GameTransitionManager] Showing Early Access splash for language " + LocalizationManager.CurrentLanguage);
	}

	private void RunSplash()
	{
		if (!fadeOutStarted && splashTimer >= fadeDuration && WasAnyKeyPressed())
		{
			canvasGroup.alpha = 0f;
			fadeOutStarted = true;
			fadeOutTimer = 0f;
		}
		if (fadeOutStarted)
		{
			fadeOutTimer += Time.deltaTime;
			float t = fadeOutTimer / fadeDuration;
			canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, 0f, t);
			if (canvasGroup.alpha <= 0.01f)
			{
				canvasGroup.alpha = 0f;
				splashFinished = true;
			}
			return;
		}
		splashTimer += Time.deltaTime;
		if (splashTimer <= fadeDuration)
		{
			canvasGroup.alpha = Mathf.Clamp01(splashTimer / fadeDuration);
		}
		else if (!(splashTimer <= fadeDuration + splashVisibleDuration))
		{
			float num = splashTimer - (fadeDuration + splashVisibleDuration);
			canvasGroup.alpha = 1f - Mathf.Clamp01(num / fadeDuration);
			if (canvasGroup.alpha <= 0.01f)
			{
				canvasGroup.alpha = 0f;
				splashFinished = true;
			}
		}
	}

	private bool WasAnyKeyPressed()
	{
		if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
		{
			return true;
		}
		if (Mouse.current != null && (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame || Mouse.current.middleButton.wasPressedThisFrame))
		{
			return true;
		}
		foreach (Gamepad item in Gamepad.all)
		{
			if (item != null && item.allControls.Any((InputControl c) => c is ButtonControl buttonControl && buttonControl.wasPressedThisFrame))
			{
				return true;
			}
		}
		return false;
	}
}
