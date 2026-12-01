public class QuitBattleScreen : UIScreenBase
{
	private PlayTableGame m_PlayTableGame;

	public void Init(PlayTableGame playTableGame)
	{
		m_PlayTableGame = playTableGame;
	}

	public void OnPressConfirmBtn()
	{
		SoundManager.GenericConfirm();
		CSingleton<LightManager>.Instance.SetCanChangeBGM(canChange: true);
		CSingleton<LightManager>.Instance.RefreshBGM();
		m_PlayTableGame.FinishLeaveGame(isPlayerWin: false);
		OnPressBack();
	}

	public void OnPressCancelBtn()
	{
		SoundManager.GenericCancel();
		CloseScreen();
	}
}
