using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TournamentPrizeShelf : CardItemCombiShelf
{
	public List<Transform> m_CustomerStandLocList;

	public List<Transform> m_WinnerStandLocList;

	public GameObject m_ScreenMesh;

	protected override void Awake()
	{
		ShelfManager.InitTournamentPrizeShelf(this);
		base.Awake();
		CSingleton<CustomerManager>.Instance.m_TournamentPairingScreen.gameObject.SetActive(CPlayerData.m_TournamentData.m_IsTournamentDay || CPlayerData.m_TournamentData.m_IsTournamentDayOver);
		if ((bool)m_ScreenMesh)
		{
			m_ScreenMesh.SetActive(CPlayerData.m_TournamentData.m_IsTournamentDay || CPlayerData.m_TournamentData.m_IsTournamentDayOver);
		}
	}

	public override void OnDestroyed()
	{
		if (Application.isPlaying || Application.isMobilePlatform)
		{
			CEventManager.RemoveListener<CEventPlayer_GameDataFinishLoaded>(OnGameDataFinishLoaded);
			CEventManager.RemoveListener<CEventPlayer_OnDayStarted>(OnDayStarted);
		}
		ShelfManager.RemoveTournamentPrizeShelf(this);
		base.OnDestroyed();
	}

	protected void OnEnable()
	{
		if (!(this == null) && (Application.isPlaying || Application.isMobilePlatform))
		{
			CEventManager.AddListener<CEventPlayer_GameDataFinishLoaded>(OnGameDataFinishLoaded);
			CEventManager.AddListener<CEventPlayer_OnDayStarted>(OnDayStarted);
		}
	}

	protected void OnGameDataFinishLoaded(CEventPlayer_GameDataFinishLoaded evt)
	{
		CSingleton<CustomerManager>.Instance.m_TournamentPairingScreen.gameObject.SetActive(CPlayerData.m_TournamentData.m_IsTournamentDay || CPlayerData.m_TournamentData.m_IsTournamentDayOver);
		if ((bool)m_ScreenMesh)
		{
			m_ScreenMesh.gameObject.SetActive(CPlayerData.m_TournamentData.m_IsTournamentDay || CPlayerData.m_TournamentData.m_IsTournamentDayOver);
		}
	}

	protected void OnDayStarted(CEventPlayer_OnDayStarted evt)
	{
		if (!(this == null))
		{
			StartCoroutine(CheckTournamentScreenVisibility());
		}
	}

	private IEnumerator CheckTournamentScreenVisibility()
	{
		yield return new WaitForSeconds(0.05f);
		CSingleton<CustomerManager>.Instance.m_TournamentPairingScreen.gameObject.SetActive(CPlayerData.m_TournamentData.m_IsTournamentDay);
		if ((bool)m_ScreenMesh)
		{
			m_ScreenMesh.gameObject.SetActive(CPlayerData.m_TournamentData.m_IsTournamentDay);
		}
	}
}
