using TMPro;
using UnityEngine;

public class SetPlayerTableNumberScreen : UIScreenBase
{
	public TMP_InputField m_TableNumberInput;

	public TextMeshProUGUI m_TableNumberInputDisplay;

	public TextMeshProUGUI m_TableNumber;

	private int m_LastPlayTableNumber;

	private int m_PlayTableNumber;

	private int m_PlayTableHighestNumber;

	private InteractablePlayTable m_CurrentPlayTable;

	protected override void OnOpenScreen()
	{
		SoundManager.GenericMenuOpen();
		CSingleton<InteractionPlayerController>.Instance.m_WalkerCtrl.SetStopMovement(isStop: true);
		CSingleton<InteractionPlayerController>.Instance.EnterUIMode();
		base.OnOpenScreen();
	}

	protected override void OnCloseScreen()
	{
		SoundManager.GenericConfirm();
		CSingleton<InteractionPlayerController>.Instance.m_WalkerCtrl.SetStopMovement(isStop: false);
		CSingleton<InteractionPlayerController>.Instance.ExitUIMode();
		base.OnCloseScreen();
	}

	public void OpenSetPlayTableNumberScreen(InteractablePlayTable playTable)
	{
		m_CurrentPlayTable = playTable;
		m_PlayTableNumber = playTable.GetTournamentPlayTableNumber();
		m_LastPlayTableNumber = m_PlayTableNumber;
		m_PlayTableHighestNumber = ShelfManager.GetTournamentPlayTableHighestNumber();
		if (m_PlayTableNumber == 0)
		{
			m_PlayTableHighestNumber++;
		}
		string tableNumberString = GetTableNumberString(m_PlayTableNumber);
		m_TableNumberInput.text = tableNumberString;
		m_TableNumber.text = tableNumberString;
		m_TableNumberInputDisplay.text = tableNumberString;
		m_TableNumberInputDisplay.gameObject.SetActive(value: false);
		m_TableNumber.gameObject.SetActive(value: true);
		OpenScreen();
	}

	public void OnPressConfirm()
	{
		if (CPlayerData.m_TournamentData.m_IsTournamentDay && m_LastPlayTableNumber == m_PlayTableNumber)
		{
			CloseScreen();
			return;
		}
		if (CPlayerData.m_TournamentData.m_IsTournamentDay && m_LastPlayTableNumber > 0)
		{
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.CannotRemoveTableNumberDuringTournament);
			CloseScreen();
			return;
		}
		InteractablePlayTable tournamentPlayTableWithNumber = ShelfManager.GetTournamentPlayTableWithNumber(m_PlayTableNumber);
		if ((bool)tournamentPlayTableWithNumber)
		{
			int tournamentPlayTableNumber = m_CurrentPlayTable.GetTournamentPlayTableNumber();
			tournamentPlayTableWithNumber.SetTournamentPlayTableNumber(tournamentPlayTableNumber);
		}
		m_CurrentPlayTable.SetTournamentPlayTableNumber(m_PlayTableNumber);
		if (m_PlayTableNumber > 0)
		{
			m_CurrentPlayTable.ExitPlayerCardGame(isPlayerWin: false, isDraw: false);
		}
		CloseScreen();
	}

	public void OnPressSetNextNumber()
	{
		if (m_LastPlayTableNumber == 0)
		{
			m_PlayTableNumber = m_PlayTableHighestNumber;
			OnPressConfirm();
		}
		else
		{
			CloseScreen();
		}
	}

	public void OnPressClear()
	{
		if (CPlayerData.m_TournamentData.m_IsTournamentDay && m_LastPlayTableNumber > 0)
		{
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.CannotRemoveTableNumberDuringTournament);
			CloseScreen();
			return;
		}
		if (m_PlayTableNumber > 0)
		{
			for (int i = 0; i < CSingleton<ShelfManager>.Instance.m_PlayTableList.Count; i++)
			{
				if (CSingleton<ShelfManager>.Instance.m_PlayTableList[i].GetTournamentPlayTableNumber() > m_PlayTableNumber)
				{
					int tournamentPlayTableNumber = CSingleton<ShelfManager>.Instance.m_PlayTableList[i].GetTournamentPlayTableNumber() - 1;
					CSingleton<ShelfManager>.Instance.m_PlayTableList[i].SetTournamentPlayTableNumber(tournamentPlayTableNumber);
				}
			}
		}
		m_PlayTableNumber = 0;
		m_CurrentPlayTable.SetTournamentPlayTableNumber(m_PlayTableNumber);
		CloseScreen();
		SoundManager.GenericConfirm();
	}

	public void OnInputChanged(string text)
	{
		m_PlayTableNumber = Mathf.FloorToInt(GameInstance.GetInvariantCultureDecimal(text));
		if (m_PlayTableNumber < 0)
		{
			m_PlayTableNumber = 0;
		}
		if (m_PlayTableNumber > m_PlayTableHighestNumber)
		{
			m_PlayTableNumber = m_PlayTableHighestNumber;
		}
		m_TableNumberInputDisplay.text = GetTableNumberString(m_PlayTableNumber);
		m_TableNumberInputDisplay.gameObject.SetActive(value: true);
		m_TableNumber.gameObject.SetActive(value: false);
	}

	public void OnInputTextSelected(string text)
	{
		m_TableNumberInputDisplay.gameObject.SetActive(value: true);
		m_TableNumberInputDisplay.text = GetTableNumberString(m_PlayTableNumber);
		m_TableNumber.gameObject.SetActive(value: false);
	}

	public void OnInputTextUpdated(string text)
	{
		m_PlayTableNumber = Mathf.FloorToInt(GameInstance.GetInvariantCultureDecimal(text));
		if (m_PlayTableNumber < 0)
		{
			m_PlayTableNumber = 0;
		}
		if (m_PlayTableNumber > m_PlayTableHighestNumber)
		{
			m_PlayTableNumber = m_PlayTableHighestNumber;
		}
		string tableNumberString = GetTableNumberString(m_PlayTableNumber);
		m_TableNumberInput.text = tableNumberString;
		m_TableNumberInputDisplay.text = tableNumberString;
		m_TableNumber.text = tableNumberString;
		m_TableNumberInputDisplay.gameObject.SetActive(value: false);
		m_TableNumber.gameObject.SetActive(value: true);
	}

	private string GetTableNumberString(int number)
	{
		if (number > 0)
		{
			return number.ToString();
		}
		return "-";
	}
}
