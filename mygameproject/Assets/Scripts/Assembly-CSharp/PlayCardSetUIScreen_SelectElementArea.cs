using I2.Loc;
using TMPro;

public class PlayCardSetUIScreen_SelectElementArea : UIScreenBase
{
	public TextMeshProUGUI m_DescriptionText;

	private PlayTableGame m_PlayTableGame;

	private bool m_CanActionResolve;

	public void Init(PlayTableGame playTableGame)
	{
		m_PlayTableGame = playTableGame;
	}

	public void ShowActionResolve(bool canSelectPlayerArea, bool canSelectEnemyArea, EActionResolveCardCondition condition)
	{
		m_CanActionResolve = false;
		string term = "Select your target";
		term = LocalizationManager.GetTranslation(term);
		m_DescriptionText.text = term;
		OpenScreen();
	}

	protected override void RunUpdate()
	{
		base.RunUpdate();
		if (InputManager.GetKeyUpAction(EGameAction.Jump))
		{
			OnPressConfirmButton();
		}
	}

	public void OnPressConfirmButton()
	{
		if (m_PlayTableGame.CanConfirmSelectElementArea())
		{
			m_PlayTableGame.OnPressConfirmSelectElementArea();
			SoundManager.GenericConfirm();
		}
	}
}
