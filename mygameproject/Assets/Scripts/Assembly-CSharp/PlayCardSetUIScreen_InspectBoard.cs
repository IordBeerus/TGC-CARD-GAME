public class PlayCardSetUIScreen_InspectBoard : UIScreenBase
{
	private PlayTableGame m_PlayTableGame;

	public void Init(PlayTableGame playTableGame)
	{
		m_PlayTableGame = playTableGame;
	}

	public void OnPressBackButton()
	{
		m_PlayTableGame.CloseInspectBoardScreen();
		SoundManager.GenericConfirm();
	}
}
