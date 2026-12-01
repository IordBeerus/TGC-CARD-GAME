using System;
using System.Collections.Generic;

[Serializable]
public class CustomerTournamentData
{
	public bool m_IsTournamentCustomer;

	public bool m_IsTournamentWin;

	public bool m_HasFinishCurrentTournamentRound;

	public bool m_HasRegisteredTournamentStart;

	public bool m_HasRegisteredTournamentResult;

	public int m_TournamentCustomerIndex;

	public int m_TournamentCustomerSortedIndex;

	public int m_TournamentCustomerPlayTableIndex;

	public int m_TournamentWinCount;

	public int m_TournamentWinPoints;

	public int m_TournamentOMW;

	public int m_TournamentOOMW;

	public int m_CurrentPrizeDataIndex;

	public int m_TournamentPlacementIndex;

	public int m_CharacterModelIndex;

	public bool m_IsFemale;

	public TournamentPrizeData m_TargetPrizeData;

	public List<int> m_TournamentOpponentIndexList = new List<int>();

	public List<TournamentPrizeData> m_PrizeDataList = new List<TournamentPrizeData>();
}
