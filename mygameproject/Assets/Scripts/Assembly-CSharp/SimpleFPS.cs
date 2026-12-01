using UnityEngine;

public class SimpleFPS : MonoBehaviour
{
	private float deltaTime;

	private GUIStyle style;

	private void Awake()
	{
		RipFixUtil.DontDestroyOnLoadSafe(base.gameObject);
	}

	private void Start()
	{
		Object.Destroy(this);
		style = new GUIStyle();
		style.fontSize = 40;
		style.normal.textColor = Color.green;
	}

	private void Update()
	{
		deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
	}

	private string FormatMB(long bytes)
	{
		return $"{(float)bytes / 1048576f:F1} MB";
	}
}
