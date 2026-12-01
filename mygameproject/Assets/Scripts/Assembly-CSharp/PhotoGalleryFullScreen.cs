public class PhotoGalleryFullScreen : UIScreenBase
{
	protected override void OnCloseScreen()
	{
		CSingleton<PhoneManager>.Instance.m_CameraPhotoGalleryScreen.ExitFullScreenMode();
		base.OnCloseScreen();
	}
}
