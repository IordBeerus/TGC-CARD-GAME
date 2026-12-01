using UnityEngine;

public class PlayCardSetUIScreen_WinLoseScreen : UIScreenBase
{
	public GameObject m_WinText;

	public GameObject m_LoseText;

	public GameObject m_DrawText;

	private PlayTableGame m_PlayTableGame;

	private bool m_IsPlayerWin;

	private bool m_IsDraw;

	public void Init(PlayTableGame playTableGame)
	{
		m_PlayTableGame = playTableGame;
	}

	public void OpenWinLoseScreen(bool isPlayerWin, bool isDraw)
	{
		m_IsPlayerWin = isPlayerWin;
		m_IsDraw = isDraw;
		m_WinText.SetActive(isPlayerWin);
		m_LoseText.SetActive(!isPlayerWin);
		m_DrawText.SetActive(value: false);
		if (m_IsDraw)
		{
			m_DrawText.SetActive(value: true);
			m_WinText.SetActive(value: false);
			m_LoseText.SetActive(value: false);
		}
		else if (m_IsPlayerWin)
		{
			SoundManager.PlayAudio("PlayCard_BattleWin", 0.05f);
		}
		else
		{
			SoundManager.PlayAudio("PlayCard_BattleLose", 0.05f);
		}
		OpenScreen();
	}

	public void OnPressLeaveButton()
	{
		m_PlayTableGame.FinishLeaveGame(m_IsPlayerWin);
		OnPressBack();
		SoundManager.GenericConfirm();
	}

	public void OnPressRematchButton()
	{
		if (CPlayerData.m_TournamentData.m_IsTournamentDay && !CPlayerData.m_TournamentData.m_IsTournamentDayOver && CPlayerData.m_IsPlayerRegisteredForTournament)
		{
			OnPressLeaveButton();
			return;
		}
		m_PlayTableGame.Rematch(m_IsPlayerWin);
		OnPressBack();
		SoundManager.GenericConfirm();
	}
}
