using System;
using System.Collections.Generic;

[Serializable]
public class TournamentData
{
	public bool m_IsHostingTournament;

	public bool m_IsTournamentDay;

	public bool m_IsTournamentDayOver;

	public int m_TournamentMaxPlayerCount;

	public int m_TournamentSignedUpCustomerCount;

	public int m_TournamentFinishedCurrentRoundCustomerCount;

	public int m_TournamentCurrentRound;

	public int m_TournamentMaxRound;

	public float m_TournamentFee;

	public float m_TournamentTotalValue;

	public List<TournamentPrizeDataList> m_PrizeDataList = new List<TournamentPrizeDataList>();
}
