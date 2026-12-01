public class CameraPhoneScreen : UIScreenBase
{
	protected override void OnOpenScreen()
	{
		base.OnOpenScreen();
		CSingleton<InteractionPlayerController>.Instance.ExitUIMode();
		CSingleton<InteractionPlayerController>.Instance.ExitLockMoveMode();
		CSingleton<InteractionPlayerController>.Instance.OnEnterCameraPhotoMode();
		GameUIScreen.SetGameUIVisible(isVisible: false);
	}

	protected override void OnCloseScreen()
	{
		base.OnCloseScreen();
	}
}
