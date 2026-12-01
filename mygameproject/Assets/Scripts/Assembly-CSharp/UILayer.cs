using UnityEngine;
using UnityEngine.UI;

public static class UILayer
{
	public const int InGameUI = 0;

	public const int HUD = 100;

	public const int InGameModal = 150;

	public const int InGameModalOverlay = 175;

	public const int InGameNestedOverlay = 185;

	public const int FullscreenMenu = 200;

	public const int MenuOverlay = 250;

	public const int VirtualKeyboard = 275;

	public const int SystemOverlay = 300;

	public static void Apply(Component self, int order)
	{
		Canvas canvas = self.GetComponent<Canvas>();
		if (canvas == null)
		{
			canvas = self.gameObject.AddComponent<Canvas>();
			self.gameObject.AddComponent<GraphicRaycaster>();
		}
		canvas.overrideSorting = true;
		canvas.sortingOrder = order;
	}
}
