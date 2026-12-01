using UnityEngine;
using UnityEngine.EventSystems;

public class ConsoleNoPointerInput : BaseInput
{
	public override bool mousePresent => false;

	public override Vector2 mousePosition => Vector2.zero;

	public override Vector2 mouseScrollDelta => Vector2.zero;

	public override bool touchSupported => false;

	public override int touchCount => 0;

	public override bool GetMouseButton(int button)
	{
		return false;
	}

	public override bool GetMouseButtonDown(int button)
	{
		return false;
	}

	public override bool GetMouseButtonUp(int button)
	{
		return false;
	}

	public override Touch GetTouch(int index)
	{
		return default;
	}
}
