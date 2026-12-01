public class ConfirmCancelTournamentScreen : UIScreenBase
{
	public HostTournamentScreen m_HostTournamentScreen;

	protected override void OnOpenScreen()
	{
		base.OnOpenScreen();
	}

	protected override void OnCloseScreen()
	{
		base.OnCloseScreen();
	}

	public void OnPressConfirmBtn()
	{
		m_HostTournamentScreen.ConfirmCancelTournament();
		CloseScreen();
	}

	public void OnPressCancelBtn()
	{
		CloseScreen();
	}
}
