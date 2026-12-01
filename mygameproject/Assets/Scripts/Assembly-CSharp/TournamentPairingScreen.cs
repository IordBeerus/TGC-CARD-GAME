using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;

public class TournamentPairingScreen : MonoBehaviour
{
	public List<TournamentPairingUIGrp> m_TournamentPairingUIGrpList;

	public TextMeshProUGUI m_CurrentRound;

	private int m_MaxRound = 3;

	public Camera m_RenderTextureCamera;

	private int m_PendingRenderFrames;

	private const int kRenderFramesAfterChange = 2;

	private void Awake()
	{
		ShowPairingScreen(isShow: false, 0);
		for (int i = 0; i < m_TournamentPairingUIGrpList.Count; i++)
		{
			m_TournamentPairingUIGrpList[i].SetActive(isActive: false);
		}
	}

	private void OnEnable()
	{
		if (m_RenderTextureCamera != null)
		{
			m_RenderTextureCamera.backgroundColor = Color.black;
		}
		ClearRTBlack();
		MarkDirty();
	}

	private void OnDisable()
	{
		ClearRTBlack();
	}

	public void ClearRTBlack()
	{
		if (!(m_RenderTextureCamera == null) && !(m_RenderTextureCamera.targetTexture == null))
		{
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = m_RenderTextureCamera.targetTexture;
			GL.Clear(clearDepth: true, clearColor: true, Color.black);
			RenderTexture.active = active;
		}
	}

	private void LateUpdate()
	{
		if (!(m_RenderTextureCamera == null))
		{
			bool flag = m_PendingRenderFrames > 0;
			m_RenderTextureCamera.enabled = flag;
			if (flag)
			{
				m_PendingRenderFrames--;
			}
		}
	}

	private void MarkDirty()
	{
		m_PendingRenderFrames = 2;
	}

	public void ShowPairingScreen(bool isShow, int maxPlayerCount)
	{
		if (m_CurrentRound != null)
		{
			m_CurrentRound.gameObject.SetActive(isShow);
		}
		if (isShow)
		{
			for (int i = 0; i < maxPlayerCount; i++)
			{
				m_TournamentPairingUIGrpList[i / 2].ResetUI();
				m_TournamentPairingUIGrpList[i / 2].UpdateTableNumber(i / 2);
				m_TournamentPairingUIGrpList[i / 2].SetActive(isActive: true);
			}
		}
		else
		{
			for (int j = 0; j < m_TournamentPairingUIGrpList.Count; j++)
			{
				m_TournamentPairingUIGrpList[j].SetActive(isActive: false);
			}
		}
		MarkDirty();
	}

	public void OnCustomerRegisterStart(int tournamentCustomerIndex, int modelIndex, bool isFemale)
	{
		m_TournamentPairingUIGrpList[tournamentCustomerIndex / 2].UpdateCustomerPic(tournamentCustomerIndex, modelIndex, isFemale);
		m_TournamentPairingUIGrpList[tournamentCustomerIndex / 2].SetActive(isActive: true);
		MarkDirty();
	}

	public void OnCustomerFinishRound(CustomerTournamentData customerTournamentData)
	{
		m_TournamentPairingUIGrpList[customerTournamentData.m_TournamentCustomerSortedIndex / 2].UpdateCustomerWinLose(customerTournamentData);
		MarkDirty();
	}

	public void UpdateCurrentRound(int roundCount, int maxRound)
	{
		string translation = LocalizationManager.GetTranslation("Round XXX");
		translation = translation.Replace("XXX", (roundCount + 1).ToString());
		m_CurrentRound.text = translation;
		m_MaxRound = maxRound;
		for (int i = 0; i < m_TournamentPairingUIGrpList.Count; i++)
		{
			m_TournamentPairingUIGrpList[i].UpdateCurrentRound(roundCount);
		}
		MarkDirty();
	}

	public void RefreshAllCustomerData(List<Customer> tournamentSortedCustomerList)
	{
		for (int i = 0; i < tournamentSortedCustomerList.Count; i++)
		{
			int num = 0;
			if (tournamentSortedCustomerList[i] == null)
			{
				num = CPlayerData.m_PlayerTournamentData.m_TournamentCustomerSortedIndex / 2;
				m_TournamentPairingUIGrpList[num].UpdateCustomerPic(i, -1, isFemale: false);
				m_TournamentPairingUIGrpList[num].UpdateCustomerData(CPlayerData.m_PlayerTournamentData);
			}
			else
			{
				num = tournamentSortedCustomerList[i].GetCustomerTournamentData().m_TournamentCustomerSortedIndex / 2;
				m_TournamentPairingUIGrpList[num].UpdateCustomerPic(i, tournamentSortedCustomerList[i].GetCustomerModelIndex(), tournamentSortedCustomerList[i].m_IsFemale);
				m_TournamentPairingUIGrpList[num].UpdateCustomerData(tournamentSortedCustomerList[i].GetCustomerTournamentData());
			}
		}
		MarkDirty();
	}

	public void OnTournamentEnded()
	{
		string translation = LocalizationManager.GetTranslation("Round XXX");
		translation = translation.Replace("XXX", m_MaxRound.ToString());
		m_CurrentRound.text = translation;
		MarkDirty();
	}
}
