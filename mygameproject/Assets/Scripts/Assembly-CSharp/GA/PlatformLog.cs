using UnityEngine;

namespace GA
{
	public static class PlatformLog
	{
		public static void Info(string tag, string msg)
		{
			Debug.Log("<b><color=#8fa>[" + tag + "]</color></b> " + msg);
		}

		public static void Warn(string tag, string msg)
		{
			Debug.LogWarning("<b><color=#8fa>[" + tag + "]</color></b> <color=yellow>" + msg + "</color>");
		}

		public static void Error(string tag, string msg)
		{
			Debug.LogError("<b><color=#8fa>[" + tag + "]</color></b> <color=red>" + msg + "</color>");
		}

		public static void Success(string tag, string msg)
		{
			Debug.Log("<b><color=#8fa>[" + tag + "]</color></b> <color=#4f4>" + msg + "</color>");
		}
	}
}
