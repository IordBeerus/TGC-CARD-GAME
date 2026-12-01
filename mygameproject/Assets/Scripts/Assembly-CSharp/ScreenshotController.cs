using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GA;
using UnityEngine;
using UnityEngine.Networking;

public static class ScreenshotController
{
	private static Vector2 m_BaseDimension = new Vector2(1920f, 1080f);

	private static string folderPath => Application.persistentDataPath + "/Screenshots/";

	public static IEnumerator TakePhoto(Action<bool> onComplete = null)
	{
		if (PlatformManager.Instance.UseNativeGallery())
		{
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			bool done = false;
			bool success = false;
			PlatformManager.Instance.TakeScreenshot((bool result) =>
			{
				success = result;
				done = true;
			});
			float timer = 0f;
			float timeout = 3f;
			while (!done && timer < timeout)
			{
				timer += Time.deltaTime;
				yield return null;
			}
			if (!done)
			{
				Debug.LogWarning("[ScreenshotController] TakeScreenshot timeout");
				success = false;
			}
			onComplete?.Invoke(success);
			yield break;
		}
		string text = DateTime.Now.ToString("yyyyMMdd-HHmmss");
		string timeString = CSingleton<LightManager>.Instance.m_TimeString;
		string fileName = text + "-D" + (CPlayerData.m_CurrentDay + 1) + "-" + timeString.Replace(":", "") + ".png";
		if (PlatformManager.Instance.UseNativeSaves())
		{
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			Texture2D texture2D = ScreenCapture.CaptureScreenshotAsTexture();
			byte[] jpgData = texture2D.EncodeToJPG(75);
			UnityEngine.Object.Destroy(texture2D);
			PlatformManager.Instance.ScreenshotStorage.Add(jpgData, fileName);
			onComplete?.Invoke(obj: true);
		}
		else
		{
			if (!Directory.Exists(folderPath))
			{
				Directory.CreateDirectory(folderPath);
			}
			ScreenCapture.CaptureScreenshot(folderPath + fileName, 1);
			yield return new WaitForSeconds(0.1f);
			onComplete?.Invoke(obj: true);
		}
	}

	public static List<string> GetScreenshotPaths()
	{
		if (PlatformManager.Instance.UseNativeGallery())
		{
			return new List<string>();
		}
		if (PlatformManager.Instance.UseNativeSaves())
		{
			ScreenshotStorage screenshotStorage = PlatformManager.Instance.ScreenshotStorage;
			List<string> list = new List<string>();
			for (int i = 0; i < screenshotStorage.Count; i++)
			{
				list.Add(screenshotStorage.GetName(i));
			}
			return list;
		}
		if (!Directory.Exists(folderPath))
		{
			return new List<string>();
		}
		string[] files = Directory.GetFiles(folderPath, "*.png");
		string[] files2 = Directory.GetFiles(folderPath, "*.jpg");
		List<string> list2 = new List<string>(files);
		list2.AddRange(files2);
		return list2;
	}

	public static IEnumerator LoadScreenshot(string path, Action<ScreenshotData> onLoaded)
	{
		if (string.IsNullOrEmpty(path))
		{
			Debug.LogError("[ScreenshotController] Screenshot path is empty");
			onLoaded?.Invoke(null);
			yield break;
		}
		if (PlatformManager.Instance.UseNativeGallery())
		{
			onLoaded?.Invoke(null);
			yield break;
		}
		if (PlatformManager.Instance.UseNativeSaves())
		{
			ScreenshotStorage screenshotStorage = PlatformManager.Instance.ScreenshotStorage;
			int num = screenshotStorage.FindIndexByName(path);
			if (num < 0)
			{
				Debug.LogError("[ScreenshotController] Screenshot not found: " + path);
				onLoaded?.Invoke(null);
				yield break;
			}
			Texture2D texture = screenshotStorage.GetTexture(num);
			if (texture == null)
			{
				onLoaded?.Invoke(null);
				yield break;
			}
			float num2 = Mathf.Min(m_BaseDimension.y / (float)texture.height, 1f);
			ScreenshotData obj = new ScreenshotData
			{
				FilePath = null,
				FileName = screenshotStorage.GetName(num),
				Texture = texture,
				DisplaySize = new Vector2((float)texture.width * num2, (float)texture.height * num2)
			};
			onLoaded?.Invoke(obj);
			yield break;
		}
		using UnityWebRequest uwr = UnityWebRequestTexture.GetTexture("file://" + path);
		yield return uwr.SendWebRequest();
		if (uwr.result != UnityWebRequest.Result.Success)
		{
			onLoaded?.Invoke(null);
			yield break;
		}
		Texture2D content = DownloadHandlerTexture.GetContent(uwr);
		float num3 = Mathf.Min(m_BaseDimension.y / (float)content.height, 1f);
		ScreenshotData obj2 = new ScreenshotData
		{
			FilePath = path,
			FileName = Path.GetFileName(path),
			Texture = content,
			DisplaySize = new Vector2((float)content.width * num3, (float)content.height * num3)
		};
		onLoaded?.Invoke(obj2);
	}

	public static IEnumerator LoadScreenshotAtIndex(List<string> paths, int index, Action<ScreenshotData> onLoaded)
	{
		if (index < 0 || index >= paths.Count)
		{
			onLoaded?.Invoke(null);
			yield break;
		}
		string path = paths[index];
		yield return LoadScreenshot(path, onLoaded);
	}

	public static void DeleteScreenshot(string path)
	{
		if (PlatformManager.Instance.UseNativeGallery())
		{
			return;
		}
		if (PlatformManager.Instance.UseNativeSaves())
		{
			if (string.IsNullOrEmpty(path))
			{
				Debug.LogError("[ScreenshotController] DeleteScreenshot called with empty path");
				return;
			}
			ScreenshotStorage screenshotStorage = PlatformManager.Instance.ScreenshotStorage;
			int num = screenshotStorage.FindIndexByName(path);
			if (num < 0)
			{
				Debug.LogError("[ScreenshotController] Screenshot not found: " + path);
			}
			else
			{
				screenshotStorage.RemoveAt(num);
			}
		}
		else if (File.Exists(path))
		{
			File.Delete(path);
		}
	}
}
