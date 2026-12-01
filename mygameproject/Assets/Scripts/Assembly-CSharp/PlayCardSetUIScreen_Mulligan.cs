public class PlayCardSetUIScreen_Mulligan : UIScreenBase
{
	private PlayTableGame m_PlayTableGame;

	public void Init(PlayTableGame playTableGame)
	{
		m_PlayTableGame = playTableGame;
	}

	protected override void RunUpdate()
	{
		base.RunUpdate();
		if (InputManager.GetKeyUpAction(EGameAction.Jump))
		{
			OnPressKeepButton();
		}
	}

	public void OnPressKeepButton()
	{
		m_PlayTableGame.SelectionMulliganOrKeep(isMulligan: false, isPlayer: true);
		OnPressBack();
		SoundManager.GenericConfirm();
	}

	public void OnPressMulliganButton()
	{
		m_PlayTableGame.SelectionMulliganOrKeep(isMulligan: true, isPlayer: true);
		OnPressBack();
		SoundManager.GenericConfirm();
	}
}
