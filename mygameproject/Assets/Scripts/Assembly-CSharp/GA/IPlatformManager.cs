using System;
using UnityEngine;

namespace GA
{
	public interface IPlatformManager
	{
		public enum TriggerEvent
		{
			CARD_OPENING = 0,
			CARD_OPENING_FINISHED = 1,
			DEFAULT = 2
		}

		bool IsInitialized { get; }

		bool HasAnySaves { get; }

		void Initialize();

		void Update();

		void SaveAsync(string fileName, byte[] data, Action<bool> onComplete = null);

		bool Load(string fileName, out byte[] data);

		void UnlockAchievement(string achievementId);

		void OnSceneLoaded(string sceneName);

		void OnQuit();

		string GetWishlistUrl();

		string GetFeedbackUrl();

		string GetLanguage();

		void SetPresence(string presence);

		void TakeScreenshot(Action<bool> onComplete = null);

		void OnShopLevelChanged(int newShopLevel);

		void SetLightbarColor(Color C);

		bool PlayControllerSound(string eventName);

		void PlayVibration(string eventName);

		void StopControllerFeedback(string eventName);

		void SetControllerSettings(bool sound, bool vibration, bool lightbar, bool adaptiveTrigger);

		void StartTriggerEffect(TriggerEvent e);

		bool HasEntitlement(EntitlementKey key);
	}
}
