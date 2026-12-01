using System.Collections;
using UnityEngine;

namespace I2.Loc
{
	public class CoroutineManager : MonoBehaviour
	{
		private static CoroutineManager mInstance;

		private static CoroutineManager pInstance
		{
			get
			{
				if (mInstance == null)
				{
					GameObject gameObject = new GameObject("_Coroutiner");
					gameObject.hideFlags = HideFlags.HideAndDontSave;
					mInstance = gameObject.AddComponent<CoroutineManager>();
					if (Application.isPlaying)
					{
						RipFixUtil.DontDestroyOnLoadSafe(gameObject);
					}
				}
				return mInstance;
			}
		}

		private void Awake()
		{
			if (Application.isPlaying)
			{
				RipFixUtil.DontDestroyOnLoadSafe(base.gameObject);
			}
		}

		public static Coroutine Start(IEnumerator coroutine)
		{
			return pInstance.StartCoroutine(coroutine);
		}
	}
}
