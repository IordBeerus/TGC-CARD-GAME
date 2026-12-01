using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TournamentPairingUIGrp : UIElementBase
{
	public List<Color> m_RankingIconColorList;

	public TextMeshProUGUI m_TableNumber;

	public Image m_CustomerPic_A;

	public Image m_RankingIcon_A;

	public TextMeshProUGUI m_Win_A;

	public TextMeshProUGUI m_Lose_A;

	public TextMeshProUGUI m_Draw_A;

	public TextMeshProUGUI m_Ranking_A;

	public TextMeshProUGUI m_MatchWin_A;

	public TextMeshProUGUI m_GamePoint_A;

	public TextMeshProUGUI m_OMW_A;

	public TextMeshProUGUI m_OOMW_A;

	public Image m_CustomerPic_B;

	public Image m_RankingIcon_B;

	public TextMeshProUGUI m_Win_B;

	public TextMeshProUGUI m_Lose_B;

	public TextMeshProUGUI m_Draw_B;

	public TextMeshProUGUI m_Ranking_B;

	public TextMeshProUGUI m_MatchWin_B;

	public TextMeshProUGUI m_GamePoint_B;

	public TextMeshProUGUI m_OMW_B;

	public TextMeshProUGUI m_OOMW_B;

	private int m_CurrentRound;

	public void ResetUI()
	{
		m_Win_A.enabled = false;
		m_Lose_A.enabled = false;
		m_Draw_A.enabled = false;
		m_Win_B.enabled = false;
		m_Lose_B.enabled = false;
		m_Draw_B.enabled = false;
		m_CustomerPic_A.enabled = false;
		m_CustomerPic_B.enabled = false;
		m_RankingIcon_A.enabled = false;
		m_RankingIcon_B.enabled = false;
		m_RankingIcon_A.color = m_RankingIconColorList[3];
		m_RankingIcon_B.color = m_RankingIconColorList[3];
		m_Ranking_A.text = "";
		m_MatchWin_A.text = "";
		m_GamePoint_A.text = "";
		m_OMW_A.text = "";
		m_OOMW_A.text = "";
		m_Ranking_B.text = "";
		m_MatchWin_B.text = "";
		m_GamePoint_B.text = "";
		m_OMW_B.text = "";
		m_OOMW_B.text = "";
		m_CurrentRound = 0;
	}

	public void UpdateTableNumber(int tableNumber)
	{
		m_TableNumber.text = (tableNumber + 1).ToString();
	}

	public void UpdateCurrentRound(int currentRound)
	{
		m_CurrentRound = currentRound;
	}

	public void UpdateCustomerPic(int tournamentCustomerIndex, int modelIndex, bool isFemale)
	{
		bool flag = false;
		if (tournamentCustomerIndex % 2 == 0)
		{
			flag = true;
		}
		if (flag)
		{
			if (modelIndex == -1)
			{
				m_CustomerPic_A.sprite = CSingleton<CustomerManager>.Instance.GetPlayerIconSprite();
			}
			else
			{
				m_CustomerPic_A.sprite = CSingleton<CustomerManager>.Instance.GetCustomerIconSprite(modelIndex, isFemale);
			}
			m_CustomerPic_A.enabled = true;
			if (m_CustomerPic_A.sprite == null)
			{
				m_CustomerPic_A.enabled = false;
			}
		}
		else
		{
			if (modelIndex == -1)
			{
				m_CustomerPic_B.sprite = CSingleton<CustomerManager>.Instance.GetPlayerIconSprite();
			}
			else
			{
				m_CustomerPic_B.sprite = CSingleton<CustomerManager>.Instance.GetCustomerIconSprite(modelIndex, isFemale);
			}
			m_CustomerPic_B.enabled = true;
			if (m_CustomerPic_B.sprite == null)
			{
				m_CustomerPic_B.enabled = false;
			}
		}
	}

	public void UpdateCustomerWinLose(CustomerTournamentData customerTournamentData)
	{
		bool flag = false;
		if (customerTournamentData.m_TournamentCustomerSortedIndex % 2 == 0)
		{
			flag = true;
		}
		bool isTournamentWin = customerTournamentData.m_IsTournamentWin;
		bool hasRegisteredTournamentResult = customerTournamentData.m_HasRegisteredTournamentResult;
		if (flag)
		{
			if (hasRegisteredTournamentResult)
			{
				if (isTournamentWin)
				{
					m_Win_A.enabled = true;
					m_Lose_A.enabled = false;
					m_Draw_A.enabled = false;
				}
				else
				{
					m_Win_A.enabled = false;
					m_Lose_A.enabled = true;
					m_Draw_A.enabled = false;
				}
				m_MatchWin_A.text = LocalizationManager.GetTranslation("Match Win") + " : " + customerTournamentData.m_TournamentWinCount + "/" + (m_CurrentRound + 1);
				m_GamePoint_A.text = LocalizationManager.GetTranslation("Game Points") + " : " + customerTournamentData.m_TournamentWinPoints;
			}
		}
		else if (hasRegisteredTournamentResult)
		{
			if (isTournamentWin)
			{
				m_Win_B.enabled = true;
				m_Lose_B.enabled = false;
				m_Draw_B.enabled = false;
			}
			else
			{
				m_Win_B.enabled = false;
				m_Lose_B.enabled = true;
				m_Draw_B.enabled = false;
			}
			m_MatchWin_B.text = LocalizationManager.GetTranslation("Match Win") + " : " + customerTournamentData.m_TournamentWinCount + "/" + (m_CurrentRound + 1);
			m_GamePoint_B.text = LocalizationManager.GetTranslation("Game Points") + " : " + customerTournamentData.m_TournamentWinPoints;
		}
	}

	public void UpdateCustomerData(CustomerTournamentData customerTournamentData)
	{
		bool flag = false;
		if (customerTournamentData.m_TournamentCustomerSortedIndex % 2 == 0)
		{
			flag = true;
		}
		int tournamentCustomerSortedIndex = customerTournamentData.m_TournamentCustomerSortedIndex;
		bool isTournamentWin = customerTournamentData.m_IsTournamentWin;
		bool hasRegisteredTournamentResult = customerTournamentData.m_HasRegisteredTournamentResult;
		if (flag)
		{
			if (hasRegisteredTournamentResult)
			{
				if (isTournamentWin)
				{
					m_Win_A.enabled = true;
					m_Lose_A.enabled = false;
					m_Draw_A.enabled = false;
				}
				else
				{
					m_Win_A.enabled = false;
					m_Lose_A.enabled = true;
					m_Draw_A.enabled = false;
				}
			}
			else
			{
				m_Win_A.enabled = false;
				m_Lose_A.enabled = false;
				m_Draw_A.enabled = false;
			}
			m_Ranking_A.text = (tournamentCustomerSortedIndex + 1).ToString();
			if (tournamentCustomerSortedIndex < 3)
			{
				m_RankingIcon_A.color = m_RankingIconColorList[tournamentCustomerSortedIndex];
			}
			else
			{
				m_RankingIcon_A.color = m_RankingIconColorList[3];
			}
			m_RankingIcon_A.enabled = true;
			m_MatchWin_A.text = LocalizationManager.GetTranslation("Match Win") + " : " + customerTournamentData.m_TournamentWinCount + "/" + (m_CurrentRound + 1);
			m_GamePoint_A.text = LocalizationManager.GetTranslation("Game Points") + " : " + customerTournamentData.m_TournamentWinPoints;
			m_OMW_A.text = LocalizationManager.GetTranslation("OMW") + " : " + customerTournamentData.m_TournamentOMW + "%";
			m_OOMW_A.text = LocalizationManager.GetTranslation("OOMW") + " : " + customerTournamentData.m_TournamentOOMW + "%";
			return;
		}
		if (hasRegisteredTournamentResult)
		{
			if (isTournamentWin)
			{
				m_Win_B.enabled = true;
				m_Lose_B.enabled = false;
				m_Draw_B.enabled = false;
			}
			else
			{
				m_Win_B.enabled = false;
				m_Lose_B.enabled = true;
				m_Draw_B.enabled = false;
			}
		}
		else
		{
			m_Win_B.enabled = false;
			m_Lose_B.enabled = false;
			m_Draw_B.enabled = false;
		}
		m_Ranking_B.text = (tournamentCustomerSortedIndex + 1).ToString();
		if (tournamentCustomerSortedIndex < 3)
		{
			m_RankingIcon_B.color = m_RankingIconColorList[tournamentCustomerSortedIndex];
		}
		else
		{
			m_RankingIcon_B.color = m_RankingIconColorList[3];
		}
		m_RankingIcon_B.enabled = true;
		m_MatchWin_B.text = LocalizationManager.GetTranslation("Match Win") + " : " + customerTournamentData.m_TournamentWinCount + "/" + (m_CurrentRound + 1);
		m_GamePoint_B.text = LocalizationManager.GetTranslation("Game Points") + " : " + customerTournamentData.m_TournamentWinPoints;
		m_OMW_B.text = LocalizationManager.GetTranslation("OMW") + " : " + customerTournamentData.m_TournamentOMW + "%";
		m_OOMW_B.text = LocalizationManager.GetTranslation("OOMW") + " : " + customerTournamentData.m_TournamentOOMW + "%";
	}
}
