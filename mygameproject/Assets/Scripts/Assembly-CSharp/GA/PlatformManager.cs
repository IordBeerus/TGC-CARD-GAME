using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

namespace GA
{
	public class PlatformManager : MonoBehaviour, IPlatformManager
	{
		private class DefaultPlatformManager : IPlatformManager
		{
			public bool IsInitialized => true;

			public bool HasAnySaves => false;

			public void Initialize()
			{
			}

			public void Update()
			{
			}

			public void SaveAsync(string fileName, byte[] data, Action<bool> onComplete = null)
			{
				onComplete?.Invoke(obj: true);
			}

			public bool Load(string fileName, out byte[] data)
			{
				data = null;
				return true;
			}

			public void UnlockAchievement(string achievementId)
			{
			}

			public void OnSceneLoaded(string sceneName)
			{
			}

			public void OnQuit()
			{
			}

			public string GetWishlistUrl()
			{
				return string.Empty;
			}

			public string GetFeedbackUrl()
			{
				return string.Empty;
			}

			public string GetLanguage()
			{
				return "English";
			}

			public void SetPresence(string presence)
			{
			}

			public void TakeScreenshot(Action<bool> onComplete = null)
			{
				onComplete?.Invoke(obj: true);
			}

			void IPlatformManager.OnShopLevelChanged(int newShopLevel)
			{
			}

			public void SetLightbarColor(Color C)
			{
			}

			public bool PlayControllerSound(string eventName)
			{
				return false;
			}

			public void PlayVibration(string eventName)
			{
			}

			public void StopControllerFeedback(string eventName)
			{
			}

			public void SetControllerSettings(bool sound, bool vibration, bool lightbar, bool adaptiveTrigger)
			{
			}

			public void StartTriggerEffect(IPlatformManager.TriggerEvent e)
			{
			}

			public bool HasEntitlement(EntitlementKey key)
			{
				return false;
			}
		}

		public const string GAME_DATA_FILE_NAME = "GameData";

		public const string SETTINGS_FILE_NAME = "Settings";

		public const string PLAYERPREFS_FILE_NAME = "PlayerPrefs";

		public const string SCREENSHOTS_FILE_NAME = "Screenshots";

		public const int MAX_SAVE_SLOTS = 3;

		public const string DEFAULT_LANGUAGE = "English";

		private const float PHYSICS_FPS = 50f;

		private const float GRANT_MESSAGES_WAIT_TIME = 2.1f;

		public static bool TEST_IN_EDITOR;

		[SerializeField]
		private PlatformPrefabSet m_prefabSet;

		private IPlatformManager m_platformImpl;

		[SerializeField]
		private HapticDataSet m_HapticData;

		private PlatformPlayerPrefsStorage m_playerPrefs;

		private ScreenshotStorage m_screenshotStorage;

		private int m_MaxConcurrentPushablePackagingBoxes = 8;

		private float m_PackagingBoxSpawnIntervalSeconds = 0.05f;

		private float m_PackagingBoxSpawnScatterRadius = 1f;

		private readonly Dictionary<string, byte[]> m_cachedFiles = new Dictionary<string, byte[]>();

		private readonly HashSet<string> m_savesInProgress = new HashSet<string>();

		private DeluxeEditionManager m_deluxeEdition = new DeluxeEditionManager();

		private PreOrderManager m_preOrder = new PreOrderManager();

		private readonly List<ENotEnoughResourceText> m_pendingGrantMessages = new List<ENotEnoughResourceText>();

		private Coroutine m_grantMessagesRoutine;

		public static PlatformManager Instance { get; private set; }

		public HapticDataSet HapticData => m_HapticData;

		public PlatformPlayerPrefsStorage PlayerPrefsStorage => m_playerPrefs;

		public ScreenshotStorage ScreenshotStorage => m_screenshotStorage;

		public bool IsInitialized
		{
			get
			{
				if (m_platformImpl != null && m_platformImpl.IsInitialized)
				{
					return IsPlayerPrefsLoaded();
				}
				return false;
			}
		}

		public float PackagingBoxSpawnIntervalSeconds => 0.02f;

		public float PackagingBoxSpawnScatterRadius => 0f;

		public int MaxConcurrentPushablePackagingBoxes => int.MaxValue;

		public bool HasAnySaves
		{
			get
			{
				if (m_platformImpl != null)
				{
					return m_platformImpl.HasAnySaves;
				}
				return false;
			}
		}

		public PlatformPrefabSet GetPrefabSet()
		{
			return m_prefabSet;
		}

		public bool ShouldSettlePackagingBoxes()
		{
			return false;
		}

		public bool UseAnimationInstancing()
		{
			return !IsHighEndConsole();
		}

		public static bool IsHighEndConsole()
		{
			EPlatform platform = GetPlatform();
			if (platform != EPlatform.PS5 && platform != EPlatform.XboxScarlett && platform != EPlatform.MSStore)
			{
				return platform == EPlatform.Unknown;
			}
			return true;
		}

		private void OnEnable()
		{
			CEventManager.AddListener<CEventPlayer_GrantEntitlementsBonus>(OnGrantEntitlementsBonuses);
		}

		private void OnDisable()
		{
			CEventManager.RemoveListener<CEventPlayer_GrantEntitlementsBonus>(OnGrantEntitlementsBonuses);
		}

		public void Initialize()
		{
			JsonSerialization.Init();
			Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
			m_platformImpl = CreatePlatformManager();
			m_playerPrefs = new PlatformPlayerPrefsStorage("PlayerPrefs", () => m_platformImpl.Load("PlayerPrefs", out var data) ? data : null, (byte[] bytes) =>
			{
				m_platformImpl.SaveAsync("PlayerPrefs", bytes, (bool result) =>
				{
					Debug.Log(string.Format("[PlayerPrefsStorage] Save '{0}' completed: {1}", "PlayerPrefs", result));
				});
			});
			PlatformPlayerPrefs.Init(m_playerPrefs);
			PlatformPlayerPrefsWrapper.Impl = new PlatformPlayerPrefsImpl();
			m_platformImpl.Initialize();
			m_screenshotStorage = new ScreenshotStorage((string fileName) => m_platformImpl.Load(fileName, out var data) ? data : null, (string fileName, byte[] bytes, Action<bool> onComplete) =>
			{
				m_platformImpl.SaveAsync(fileName, bytes, (bool result) =>
				{
					Debug.Log($"[ScreenshotStorage] Save '{fileName}' completed: {result}");
					onComplete?.Invoke(result);
				});
			});
			RipFixUtil.DontDestroyOnLoadSafe(base.gameObject);
		}

		public void Update()
		{
			m_platformImpl.Update();
		}

		public void SaveAsync(string fileName, byte[] data, Action<bool> onComplete = null)
		{
			AddSaveInProgress(fileName);
			m_platformImpl.SaveAsync(fileName, data, (bool success) =>
			{
				RemoveSaveInProgress(fileName);
				onComplete?.Invoke(success);
			});
		}

		public bool Load(string fileName, out byte[] data)
		{
			return m_platformImpl.Load(fileName, out data);
		}

		public void UnlockAchievement(string achievementId)
		{
			m_platformImpl.UnlockAchievement(achievementId);
		}

		public void OnSceneLoaded(string sceneName)
		{
			if (IsHighEndConsole())
			{
				SetupHighEndGameCamera();
			}
			SuppressPointerInputOnConsole();
			if (GetPlatform() != EPlatform.Unknown)
			{
				if (sceneName == "Title")
				{
					PlatformPrefabLoader.ReplaceIfNeeded("TitleScreen");
					PlatformPrefabLoader.ReplaceIfNeeded("SettingScreen");
				}
				else if (sceneName == "StartOptimized")
				{
					PlatformPrefabLoader.ReplaceIfNeeded("PauseScreen");
					PauseScreen.CloseScreen();
					PlatformPrefabLoader.ReplaceIfNeeded("SettingScreen");
					EndOfDayReportScreen.IsActive();
				}
				m_platformImpl?.OnSceneLoaded(sceneName);
			}
		}

		private void SuppressPointerInputOnConsole()
		{
		}

		private void SetupHighEndGameCamera()
		{
			Camera camera = FindGameCamera();
			if (camera == null)
			{
				return;
			}
			camera.cullingMask = LayerMask.GetMask("Default", "TransparentFX", "Ignore Raycast", "Character", "Physics", "Obstacles", "ShopModel", "Customer", "Environment");
			camera.useOcclusionCulling = true;
			camera.renderingPath = RenderingPath.DeferredShading;
			if (!(camera.GetComponent<PostProcessLayer>() != null))
			{
				PostProcessResources[] array = Resources.FindObjectsOfTypeAll<PostProcessResources>();
				if (array == null || array.Length == 0)
				{
					StartCoroutine(RetrySetupHighEndGameCamera(1f));
					return;
				}
				PostProcessLayer postProcessLayer = camera.gameObject.AddComponent<PostProcessLayer>();
				postProcessLayer.Init(array[0]);
				postProcessLayer.volumeTrigger = camera.transform;
				postProcessLayer.volumeLayer = LayerMask.GetMask("Physics", "Glass", "ShopModel", "Customer", "Environment");
				postProcessLayer.antialiasingMode = PostProcessLayer.Antialiasing.FastApproximateAntialiasing;
			}
		}

		private IEnumerator RetrySetupHighEndGameCamera(float wait)
		{
			yield return new WaitForSeconds(wait);
			SetupHighEndGameCamera();
		}

		private static Camera FindGameCamera()
		{
			Camera main = Camera.main;
			if (main != null && main.gameObject.name == "Camera")
			{
				return main;
			}
			Camera[] array = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			foreach (Camera camera in array)
			{
				if (camera != null && camera.gameObject.name == "Camera")
				{
					return camera;
				}
			}
			return main;
		}

		public void OnQuit()
		{
			m_platformImpl?.OnQuit();
		}

		public string GetWishlistUrl()
		{
			return m_platformImpl?.GetWishlistUrl();
		}

		public string GetFeedbackUrl()
		{
			return m_platformImpl?.GetFeedbackUrl();
		}

		public string GetLanguage()
		{
			return m_platformImpl?.GetLanguage();
		}

		public void SetPresence(string presence)
		{
			m_platformImpl?.SetPresence(presence);
		}

		public void TakeScreenshot(Action<bool> onComplete = null)
		{
			m_platformImpl?.TakeScreenshot(onComplete);
		}

		public bool HasEntitlement(EntitlementKey key)
		{
			if (m_platformImpl != null)
			{
				return m_platformImpl.HasEntitlement(key);
			}
			return false;
		}

		public bool IsSaveBlockedByRevokedEntitlement(LoadSavedSlotData slotData)
		{
			return false;
		}

		public void OnApplicationQuit()
		{
			OnQuit();
		}

		private void OnApplicationFocus(bool hasFocus)
		{
		}

		private static IPlatformManager CreatePlatformManager()
		{
			return new DefaultPlatformManager();
		}

		public static EPlatform GetPlatform()
		{
			return EPlatform.Unknown;
		}

		public bool UseNativeSaves()
		{
			return GetPlatform() != EPlatform.Unknown;
		}

		public bool UseNativeGallery()
		{
			return GetPlatform() != EPlatform.Unknown;
		}

		private bool IsPlayerPrefsLoaded()
		{
			if (GetPlatform() == EPlatform.Unknown)
			{
				return true;
			}
			return m_playerPrefs.IsLoaded;
		}

		[RuntimeInitializeOnLoadMethod]
		private static void InitializeInPlayer()
		{
			Instance.Initialize();
			Instance.OnSceneLoaded(SceneManager.GetActiveScene().name);
		}

		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			StopPendingGrantMessages();
			OnSceneLoaded(scene.name);
			if (scene.name == "Title")
			{
				SetPresence("RP_IN_MENU");
			}
			else if (scene.name == "StartOptimized")
			{
				SetPresence("RP_IN_GAME");
			}
		}

		private void Awake()
		{
			if (Instance != null && Instance != this)
			{
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			Instance = this;
			RipFixUtil.DontDestroyOnLoadSafe(base.gameObject);
			SceneManager.sceneLoaded += OnSceneLoaded;
		}

		private void OnDestroy()
		{
			SceneManager.sceneLoaded -= OnSceneLoaded;
		}

		public void CacheFile(string fileName, byte[] data)
		{
			m_cachedFiles[fileName] = data;
		}

		public bool TryGetCachedFile(string fileName, out byte[] data)
		{
			return m_cachedFiles.TryGetValue(fileName, out data);
		}

		public void AddSaveInProgress(string fileName)
		{
			m_savesInProgress.Add(fileName);
		}

		public void RemoveSaveInProgress(string fileName)
		{
			m_savesInProgress.Remove(fileName);
		}

		public bool IsSaving(string fileName)
		{
			return m_savesInProgress.Contains(fileName);
		}

		public bool IsFurnitureAvailable(EObjectType type)
		{
			if (m_preOrder.IsPreOrderFurniture(type))
			{
				if (m_preOrder.IsFurnitureForCurrentPlatform(type))
				{
					return HasEntitlement(EntitlementKey.PreOrder);
				}
				return false;
			}
			if (m_deluxeEdition.IsDeluxeFurniture(type))
			{
				return HasEntitlement(EntitlementKey.DeluxeEdition);
			}
			return true;
		}

		public void OnShopLevelChanged(int newShopLevel)
		{
			m_platformImpl.OnShopLevelChanged(newShopLevel);
		}

		public void SetLightbarColor(Color C)
		{
			m_platformImpl.SetLightbarColor(C);
		}

		public bool PlayControllerSound(string eventName)
		{
			return m_platformImpl.PlayControllerSound(eventName);
		}

		public void PlayVibration(string eventName)
		{
			m_platformImpl.PlayVibration(eventName);
		}

		public void StopControllerFeedback(string eventName)
		{
			m_platformImpl.StopControllerFeedback(eventName);
		}

		public void SetControllerSettings(bool sound, bool vibration, bool lightbar, bool adaptiveTrigger)
		{
			m_platformImpl.SetControllerSettings(sound, vibration, lightbar, adaptiveTrigger);
		}

		public void StartTriggerEffect(IPlatformManager.TriggerEvent e)
		{
			m_platformImpl.StartTriggerEffect(e);
		}

		private void OnGrantEntitlementsBonuses(CEventPlayer_GrantEntitlementsBonus evt)
		{
			if (evt.m_IsAfterShopNaming || CPlayerData.m_TutorialIndex != 0)
			{
				if (HasEntitlement(EntitlementKey.PreOrder) && !m_preOrder.HasGrantedInCurrentSave())
				{
					m_preOrder.Grant();
				}
				if (HasEntitlement(EntitlementKey.DeluxeEdition) && !m_deluxeEdition.HasGrantedInCurrentSave())
				{
					m_deluxeEdition.Grant();
				}
				bool num = m_preOrder.BonusJustGranted();
				bool flag = m_deluxeEdition.BonusJustGranted();
				if (num || flag)
				{
					m_pendingGrantMessages.AddRange(m_preOrder.GetNotifications());
					m_pendingGrantMessages.AddRange(m_deluxeEdition.GetNotifications());
					m_grantMessagesRoutine = StartCoroutine(PlayPendingGrantMessages());
				}
			}
		}

		private void StopPendingGrantMessages()
		{
			if (m_grantMessagesRoutine != null)
			{
				StopCoroutine(m_grantMessagesRoutine);
				m_grantMessagesRoutine = null;
			}
			m_pendingGrantMessages.Clear();
		}

		private IEnumerator PlayPendingGrantMessages()
		{
			List<ENotEnoughResourceText> list = new List<ENotEnoughResourceText>(m_pendingGrantMessages);
			m_pendingGrantMessages.Clear();
			NotEnoughResourceTextPopup popup = CSingleton<NotEnoughResourceTextPopup>.Instance;
			foreach (ENotEnoughResourceText item in list)
			{
				if (popup == null)
				{
					break;
				}
				NotEnoughResourceTextPopup.ShowText(item);
				yield return new WaitForSeconds(2.1f);
			}
			m_grantMessagesRoutine = null;
		}
	}
}
