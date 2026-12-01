using System.Collections.Generic;
using I2.Loc;
using TMPro;

public class PlayCardSetUIScreen_ActionResolve : UIScreenBase
{
	public TextMeshProUGUI m_DescriptionText;

	private PlayTableGame m_PlayTableGame;

	private bool m_CanActionResolve;

	public void Init(PlayTableGame playTableGame)
	{
		m_PlayTableGame = playTableGame;
	}

	protected override void RunUpdate()
	{
		base.RunUpdate();
		if (InputManager.GetKeyUpAction(EGameAction.Jump))
		{
			OnPressConfirmButton();
		}
	}

	public void ShowActionResolve(int cardAmount, EActionResolveCardCondition condition, bool mustFufillCount, List<EMonsterType> specificMonsterTypeList = null, bool isInstantEvo = false)
	{
		m_CanActionResolve = false;
		string text = "";
		text = ((cardAmount <= 1) ? (condition switch
		{
			EActionResolveCardCondition.BasicOnly => "Select XXX Basic card to discard.", 
			EActionResolveCardCondition.EvoOnly => "Select XXX Evolution card to discard.", 
			_ => (!isInstantEvo) ? ((!mustFufillCount) ? "Select up to XXX card to discard." : "Select XXX card to discard.") : "Select Evolution card", 
		}) : (condition switch
		{
			EActionResolveCardCondition.BasicOnly => "Select XXX Basic cards to discard.", 
			EActionResolveCardCondition.EvoOnly => "Select XXX Evolution cards to discard.", 
			_ => (!isInstantEvo) ? ((!mustFufillCount) ? "Select up to XXX cards to discard." : "Select XXX cards to discard.") : "Select Evolution card", 
		}));
		text = LocalizationManager.GetTranslation(text);
		m_DescriptionText.text = text.Replace("XXX", cardAmount.ToString());
		OpenScreen();
	}

	public void OnPressConfirmButton()
	{
		if (m_CanActionResolve)
		{
			m_PlayTableGame.OnPressConfirmActionResolve();
			SoundManager.GenericConfirm();
		}
	}

	public void UpdateActionResolveReadiness(bool canActionResolve)
	{
		m_CanActionResolve = canActionResolve;
	}
}
