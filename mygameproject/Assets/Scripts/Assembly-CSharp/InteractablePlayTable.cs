using System.Collections.Generic;
using UnityEngine;

public class InteractablePlayTable : InteractableObject
{
	public List<Transform> m_StandLocList;

	public List<Transform> m_StandLocBList;

	public List<Transform> m_SitLocList;

	public List<GameObject> m_LinkerStartList;

	public List<GameObject> m_LinkerEndList;

	public List<TableGameItemSet> m_TableGameItemSetList;

	public PlayTableNumberGrp m_PlayTableNumberGrp;

	public int m_MaxSeatCount = 2;

	public bool m_HasStartPlay;

	private bool m_HasStartPlayerPlayCard;

	private bool m_IsPlayerOccupied;

	private bool m_IsTournamentPlayTable;

	private bool m_IsPlayerWin;

	private bool m_IsDraw;

	public List<bool> m_IsSeatBooked = new List<bool>();

	public List<bool> m_IsSeatOccupied = new List<bool>();

	public List<bool> m_IsPlayerSeat = new List<bool>();

	public List<bool> m_IsQueueOccupied = new List<bool>();

	public List<bool> m_IsCustomerSmelly = new List<bool>();

	public List<CustomerTournamentData> m_CustomerTournamentDataList = new List<CustomerTournamentData>();

	public List<bool> m_IsStandLocValid = new List<bool>();

	public List<bool> m_IsStandLocBValid = new List<bool>();

	private List<int> m_EmptySeatIndex = new List<int>();

	private List<int> m_OccupiedSeatIndex = new List<int>();

	public List<float> m_PlayTableFee = new List<float>();

	public List<Customer> m_OccupiedCustomer = new List<Customer>();

	public List<TableGameItemSetData> m_TableGameItemSetDataList = new List<TableGameItemSetData>();

	private int m_Index;

	private int m_TournamentPlayTableNumber;

	public int m_CurrentPlayerCount;

	public float m_CurrentPlayTime;

	public float m_CurrentPlayTimeMax;

	public bool IsLookingForPlayer(bool findTableWithPlayerWaiting)
	{
		if (m_HasStartPlay || m_HasStartPlayerPlayCard || m_IsPlayerOccupied)
		{
			return false;
		}
		if (!findTableWithPlayerWaiting && m_CurrentPlayerCount == 0 && HasSeatBooking() && HasEmptySeatBooking())
		{
			return true;
		}
		if (m_CurrentPlayerCount > 0 && m_CurrentPlayerCount < m_MaxSeatCount && HasEmptySeatBooking())
		{
			return true;
		}
		return false;
	}

	protected override void Awake()
	{
		base.Awake();
		ShelfManager.InitPlayTable(this);
		for (int i = 0; i < m_MaxSeatCount; i++)
		{
			m_IsSeatBooked.Add(item: false);
			m_IsSeatOccupied.Add(item: false);
			m_IsPlayerSeat.Add(item: false);
			m_IsQueueOccupied.Add(item: false);
			m_IsCustomerSmelly.Add(item: false);
			m_CustomerTournamentDataList.Add(null);
			m_IsStandLocValid.Add(item: true);
			m_IsStandLocBValid.Add(item: true);
			m_OccupiedCustomer.Add(null);
			m_TableGameItemSetDataList.Add(null);
			m_PlayTableFee.Add(0f);
		}
		for (int j = 0; j < m_OccupiedCustomer.Count; j++)
		{
			m_TableGameItemSetList[j].gameObject.SetActive(value: false);
		}
		SetIsTournamentPlayTable(isTournamentPlayTable: false);
		SetTournamentPlayTableNumber(0);
	}

	public override void BoxUpObject(bool holdBox)
	{
		if (m_TournamentPlayTableNumber > 0)
		{
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.RemovePlayTableNumberFirst);
		}
		else
		{
			base.BoxUpObject(holdBox);
		}
	}

	public override void StartMoveObject()
	{
		if (m_CurrentPlayerCount > 0 && !m_IsTournamentPlayTable)
		{
			StopTableGame();
		}
		else if (!m_IsTournamentPlayTable || m_CurrentPlayerCount <= 0)
		{
			base.StartMoveObject();
		}
	}

	protected override void OnPlacedMovedObject()
	{
		base.OnPlacedMovedObject();
		if (m_ObjectType == EObjectType.PlayTable || m_ObjectType == EObjectType.BlackPlayTable || m_ObjectType == EObjectType.WhitePlayTable)
		{
			TutorialManager.AddTaskValue(ETutorialTaskCondition.BuyPlayTable, 1f);
		}
		EvaluateValidStandLoc();
	}

	public override void OnRightMouseButtonUp()
	{
		base.OnRightMouseButtonUp();
		if (CPlayerData.m_TournamentData.m_IsTournamentDay && !CPlayerData.m_TournamentData.m_IsTournamentDayOver)
		{
			if (!CPlayerData.m_IsPlayerRegisteredForTournament)
			{
				NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.TournamentInProgress);
				return;
			}
			if (CPlayerData.m_IsPlayerRegisteredForTournament && CPlayerData.m_PlayerTournamentData.m_HasRegisteredTournamentResult)
			{
				NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.WaitNextRoundTournament);
				return;
			}
			if (CPlayerData.m_PlayerTournamentData.m_TournamentCustomerPlayTableIndex != m_TournamentPlayTableNumber)
			{
				NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.PlayAtWrongTableNumber);
				return;
			}
		}
		if (CPlayerData.m_CurrentSelectedDeckIndex >= CPlayerData.m_DeckCompactCardDataList.Count || CPlayerData.m_DeckCompactCardDataList[CPlayerData.m_CurrentSelectedDeckIndex].GetTotalCardCount() < GameInstance.GetMaxDeckCardCount())
		{
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.DeckIncomplete);
			return;
		}
		Vector3 vector = base.transform.position - CSingleton<InteractionPlayerController>.Instance.m_PlayerCollider.transform.position;
		vector.y = 0f;
		if (Vector3.Dot(vector.normalized, base.transform.right) > 0f)
		{
			if (m_IsSeatOccupied[0] && m_IsSeatOccupied[1])
			{
				NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.SitPlaytableAlreadyPlaying);
			}
			else if (!m_IsSeatOccupied[0] && !m_IsSeatOccupied[1])
			{
				NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.SitPlaytableNoOtherPlayer);
			}
			else if (m_IsSeatOccupied[0])
			{
				NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.SitPlaytableWrongSide);
			}
			else if (m_IsSeatOccupied[1])
			{
				m_IsPlayerOccupied = true;
				m_IsSeatOccupied[0] = true;
				m_IsSeatBooked[0] = true;
				m_IsQueueOccupied[0] = true;
				m_IsPlayerSeat[0] = true;
				PlayCardGameManager.SetPlayTable(this, isSideA: true);
				CSingleton<ShelfManager>.Instance.UpdatePlayTableSaveData(this);
			}
		}
		else if (m_IsSeatOccupied[0] && m_IsSeatOccupied[1])
		{
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.SitPlaytableAlreadyPlaying);
		}
		else if (!m_IsSeatOccupied[0] && !m_IsSeatOccupied[1])
		{
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.SitPlaytableNoOtherPlayer);
		}
		else if (m_IsSeatOccupied[1])
		{
			NotEnoughResourceTextPopup.ShowText(ENotEnoughResourceText.SitPlaytableWrongSide);
		}
		else if (m_IsSeatOccupied[0])
		{
			m_IsPlayerOccupied = true;
			m_IsSeatOccupied[1] = true;
			m_IsSeatBooked[1] = true;
			m_IsQueueOccupied[1] = true;
			m_IsPlayerSeat[1] = true;
			PlayCardGameManager.SetPlayTable(this, isSideA: false);
			CSingleton<ShelfManager>.Instance.UpdatePlayTableSaveData(this);
		}
	}

	public void StartPlayerCardGame()
	{
		m_HasStartPlayerPlayCard = true;
		for (int i = 0; i < m_OccupiedCustomer.Count; i++)
		{
			if ((bool)m_OccupiedCustomer[i])
			{
				m_OccupiedCustomer[i].PlayTableGameStarted();
			}
		}
	}

	public void ExitPlayerCardGame(bool isPlayerWin, bool isDraw)
	{
		m_IsPlayerWin = isPlayerWin;
		m_IsDraw = isDraw;
		StopTableGame();
	}

	private void EvaluateValidStandLoc()
	{
		for (int i = 0; i < m_StandLocList.Count; i++)
		{
			int mask = LayerMask.GetMask("PlayTableStandLocBlockedArea", "Glass");
			Collider[] array = Physics.OverlapBox(m_StandLocList[i].position + Vector3.up, Vector3.one * 0.1f, m_StandLocList[i].rotation, mask);
			m_IsStandLocValid[i] = array.Length == 0;
		}
		for (int j = 0; j < m_StandLocBList.Count; j++)
		{
			int mask2 = LayerMask.GetMask("PlayTableStandLocBlockedArea", "Glass");
			Collider[] array2 = Physics.OverlapBox(m_StandLocBList[j].position + Vector3.up, Vector3.one * 0.1f, Quaternion.identity, mask2);
			m_IsStandLocBValid[j] = array2.Length == 0;
		}
		for (int k = 0; k < m_LinkerEndList.Count; k++)
		{
			if (m_LinkerEndList[k].transform.position.x > 3.75f)
			{
				m_LinkerEndList[k].SetActive(value: false);
				m_LinkerStartList[k].SetActive(value: false);
			}
			else
			{
				m_LinkerEndList[k].SetActive(value: true);
				m_LinkerStartList[k].SetActive(value: true);
			}
		}
	}

	protected override void Update()
	{
		base.Update();
		if (m_HasStartPlay)
		{
			m_CurrentPlayTime += Time.deltaTime;
			if (m_CurrentPlayTime >= m_CurrentPlayTimeMax)
			{
				StopTableGame();
			}
		}
		else if (m_HasStartPlayerPlayCard)
		{
			m_CurrentPlayTime += Time.deltaTime;
		}
	}

	private void StopTableGame()
	{
		if (!m_HasStartPlay && !m_HasStartPlayerPlayCard)
		{
			m_CurrentPlayTime = 0f;
		}
		bool flag = true;
		bool flag2 = false;
		bool flag3 = false;
		int num = -1;
		int num2 = -1;
		if ((bool)m_OccupiedCustomer[0])
		{
			num = m_OccupiedCustomer[0].GetCustomerTournamentData().m_TournamentCustomerIndex;
		}
		else if (m_OccupiedCustomer[0] == null && m_IsTournamentPlayTable && CPlayerData.m_IsPlayerRegisteredForTournament && CPlayerData.m_PlayerTournamentData.m_TournamentCustomerPlayTableIndex == m_TournamentPlayTableNumber)
		{
			num = CPlayerData.m_PlayerTournamentData.m_TournamentCustomerIndex;
			flag2 = true;
			flag3 = true;
		}
		if ((bool)m_OccupiedCustomer[1])
		{
			num2 = m_OccupiedCustomer[1].GetCustomerTournamentData().m_TournamentCustomerIndex;
		}
		else if (m_OccupiedCustomer[1] == null && m_IsTournamentPlayTable && CPlayerData.m_IsPlayerRegisteredForTournament && CPlayerData.m_PlayerTournamentData.m_TournamentCustomerPlayTableIndex == m_TournamentPlayTableNumber)
		{
			num2 = CPlayerData.m_PlayerTournamentData.m_TournamentCustomerIndex;
			flag3 = true;
		}
		if (Random.Range(0, 100) < 50)
		{
			flag = false;
		}
		if (flag3)
		{
			flag = ((!flag2) ? (!m_IsPlayerWin) : m_IsPlayerWin);
		}
		for (int i = 0; i < m_OccupiedCustomer.Count; i++)
		{
			if ((bool)m_OccupiedCustomer[i])
			{
				if (m_IsTournamentPlayTable)
				{
					if (i == 0)
					{
						m_OccupiedCustomer[i].SetTournamentWinLose(flag, num2);
					}
					else
					{
						m_OccupiedCustomer[i].SetTournamentWinLose(!flag, num);
					}
				}
				m_OccupiedCustomer[i].PlayTableGameEnded(m_CurrentPlayTime, m_PlayTableFee[i]);
				if (!m_IsTournamentPlayTable)
				{
					CSingleton<CustomerManager>.Instance.OnCustomerExitPlaytable();
				}
			}
			else if (((m_OccupiedCustomer[i] == null) & flag3) && !CPlayerData.m_PlayerTournamentData.m_HasFinishCurrentTournamentRound)
			{
				bool flag4 = false;
				if (i == 0)
				{
					flag4 = flag;
					CPlayerData.m_PlayerTournamentData.m_TournamentOpponentIndexList.Add(num2);
				}
				else
				{
					flag4 = !flag;
					CPlayerData.m_PlayerTournamentData.m_TournamentOpponentIndexList.Add(num);
				}
				CPlayerData.m_PlayerTournamentData.m_IsTournamentWin = flag4;
				if (flag4)
				{
					CPlayerData.m_PlayerTournamentData.m_TournamentWinCount++;
					CPlayerData.m_PlayerTournamentData.m_TournamentWinPoints += 3;
				}
				CPlayerData.m_PlayerTournamentData.m_HasFinishCurrentTournamentRound = true;
				CPlayerData.m_PlayerTournamentData.m_HasRegisteredTournamentResult = true;
				CSingleton<CustomerManager>.Instance.OnCustomerFinishTournamentRound(null, flag4);
				CSingleton<CustomerManager>.Instance.m_TournamentPairingScreen.OnCustomerFinishRound(CPlayerData.m_PlayerTournamentData);
			}
		}
		for (int j = 0; j < m_OccupiedCustomer.Count; j++)
		{
			m_TableGameItemSetList[j].gameObject.SetActive(value: false);
		}
		m_HasStartPlay = false;
		m_HasStartPlayerPlayCard = false;
		m_IsPlayerOccupied = false;
		m_CurrentPlayTime = 0f;
		m_CurrentPlayerCount = 0;
		for (int k = 0; k < m_IsSeatOccupied.Count; k++)
		{
			m_IsSeatOccupied[k] = false;
			m_IsPlayerSeat[k] = false;
			m_IsSeatBooked[k] = false;
			m_IsCustomerSmelly[k] = false;
			m_CustomerTournamentDataList[k] = null;
			m_IsQueueOccupied[k] = false;
			m_OccupiedCustomer[k] = null;
			m_TableGameItemSetDataList[k] = null;
			m_PlayTableFee[k] = 0f;
		}
		m_EmptySeatIndex.Clear();
		m_OccupiedSeatIndex.Clear();
		CSingleton<ShelfManager>.Instance.UpdatePlayTableSaveData(this);
		CSingleton<CustomerManager>.Instance.SaveCustomerData();
	}

	public void LoadData(PlayTableSaveData playTableSaveData)
	{
		m_HasStartPlay = playTableSaveData.hasStartPlay;
		m_IsSeatOccupied = playTableSaveData.isSeatOccupied;
		if (playTableSaveData.isPlayerSeat != null && playTableSaveData.isPlayerSeat.Count >= m_MaxSeatCount)
		{
			m_IsPlayerSeat = playTableSaveData.isPlayerSeat;
		}
		m_CurrentPlayerCount = playTableSaveData.currentPlayerCount;
		m_CurrentPlayTime = playTableSaveData.currentPlayTime;
		m_CurrentPlayTimeMax = playTableSaveData.currentPlayTimeMax;
		SetIsTournamentPlayTable(playTableSaveData.isTournamentPlayTable);
		SetTournamentPlayTableNumber(playTableSaveData.tournamentTableNumber);
		if (playTableSaveData.isCustomerSmelly != null)
		{
			m_IsCustomerSmelly = playTableSaveData.isCustomerSmelly;
		}
		if (playTableSaveData.tableGameItemSetDataList != null)
		{
			m_TableGameItemSetDataList = playTableSaveData.tableGameItemSetDataList;
			if (m_TableGameItemSetDataList.Count < m_MaxSeatCount)
			{
				m_TableGameItemSetDataList.Add(null);
				m_TableGameItemSetDataList.Add(null);
			}
		}
		if (playTableSaveData.customerTournamentDataList != null)
		{
			m_CustomerTournamentDataList = playTableSaveData.customerTournamentDataList;
			if (m_CustomerTournamentDataList.Count < m_MaxSeatCount)
			{
				m_CustomerTournamentDataList.Add(null);
				m_CustomerTournamentDataList.Add(null);
			}
		}
		if (playTableSaveData.playTableFee == null || playTableSaveData.playTableFee.Count < m_MaxSeatCount)
		{
			playTableSaveData.playTableFee = new List<float>();
			playTableSaveData.playTableFee.Clear();
			for (int i = 0; i < m_MaxSeatCount; i++)
			{
				playTableSaveData.playTableFee.Add(0f);
			}
		}
		m_PlayTableFee = playTableSaveData.playTableFee;
		int num = 0;
		for (int j = 0; j < m_IsSeatOccupied.Count; j++)
		{
			if (m_IsPlayerSeat[j])
			{
				m_IsSeatOccupied[j] = false;
				m_IsPlayerSeat[j] = false;
			}
			else
			{
				if (!m_IsSeatOccupied[j])
				{
					continue;
				}
				Customer customer = null;
				bool flag = false;
				if (m_CustomerTournamentDataList[j] != null && m_IsTournamentPlayTable)
				{
					flag = m_CustomerTournamentDataList[j].m_IsFemale;
					customer = CSingleton<CustomerManager>.Instance.GetNewCustomerWithSpecificGender(canSpawnSmelly: false, flag);
				}
				else
				{
					CSingleton<CustomerManager>.Instance.OnLoadPlayTableCustomer();
					customer = CSingleton<CustomerManager>.Instance.GetNewCustomer(canSpawnSmelly: false);
				}
				if ((bool)customer)
				{
					customer.InstantSnapToPlayTable(this, j, m_HasStartPlay);
					m_OccupiedCustomer[j] = customer;
					if (m_IsCustomerSmelly[j])
					{
						customer.SetSmelly();
					}
					if (m_TableGameItemSetDataList[j] != null)
					{
						customer.SetTableGameItemSetData(m_TableGameItemSetDataList[j]);
					}
					if (m_CustomerTournamentDataList[j] != null)
					{
						customer.SetCustomerTournamentData(m_CustomerTournamentDataList[j]);
					}
					num++;
				}
			}
		}
		if (m_HasStartPlay)
		{
			for (int k = 0; k < m_OccupiedCustomer.Count; k++)
			{
				if (m_TableGameItemSetDataList[k] != null && m_TableGameItemSetDataList[k].playMatType != EItemType.BasicCardPack)
				{
					m_TableGameItemSetList[k].SpecificSetup(m_TableGameItemSetDataList[k]);
					m_TableGameItemSetList[k].gameObject.SetActive(value: true);
					continue;
				}
				m_TableGameItemSetList[k].RandomizeSetup();
				m_TableGameItemSetDataList[k] = m_TableGameItemSetList[k].m_TableGameItemSetData;
				if ((bool)m_OccupiedCustomer[k])
				{
					m_OccupiedCustomer[k].SetTableGameItemSetData(m_TableGameItemSetList[k].m_TableGameItemSetData);
				}
				m_TableGameItemSetList[k].gameObject.SetActive(value: true);
			}
		}
		else if (num >= m_MaxSeatCount)
		{
			m_CurrentPlayerCount = 0;
			for (int l = 0; l < m_MaxSeatCount; l++)
			{
				CustomerHasReached(m_OccupiedCustomer[l], l);
			}
		}
		EvaluateValidStandLoc();
	}

	public Transform GetStandLoc(int index, bool canReturnNull = false)
	{
		if (index < 0 || index >= m_IsStandLocBValid.Count)
		{
			Debug.Log("Invalid stand loc index " + index);
			return null;
		}
		if (m_IsStandLocValid[index])
		{
			return m_StandLocList[index];
		}
		if (canReturnNull)
		{
			return null;
		}
		return GetStandLocB(index, canReturnNull: true);
	}

	public Transform GetStandLocB(int index, bool canReturnNull = false)
	{
		if (index < 0 || index >= m_IsStandLocBValid.Count)
		{
			Debug.Log("Invalid stand loc index " + index);
			return null;
		}
		if (m_IsStandLocBValid[index])
		{
			return m_StandLocBList[index];
		}
		if (canReturnNull)
		{
			return null;
		}
		return GetStandLoc(index, canReturnNull: true);
	}

	public Transform GetSitLoc(int index)
	{
		return m_SitLocList[index];
	}

	public void CustomerBookSeatIndex(int bookedSeatIndex)
	{
	}

	public void CustomerUnbookSeatIndex(int bookedSeatIndex)
	{
		m_IsSeatBooked[bookedSeatIndex] = false;
	}

	public void CustomerBookQueueIndex(int bookedSeatIndex)
	{
		m_IsQueueOccupied[bookedSeatIndex] = true;
	}

	public void CustomerUnbookQueueIndex(int bookedSeatIndex)
	{
		m_IsQueueOccupied[bookedSeatIndex] = false;
	}

	public void CustomerHasReached(Customer customer, int seatIndex)
	{
		m_OccupiedCustomer[seatIndex] = customer;
		m_TableGameItemSetDataList[seatIndex] = customer.GetTableGameItemSetData();
		m_IsSeatBooked[seatIndex] = false;
		m_IsSeatOccupied[seatIndex] = true;
		m_IsPlayerSeat[seatIndex] = false;
		m_PlayTableFee[seatIndex] = customer.GetCurrentPlayTableFee();
		m_IsCustomerSmelly[seatIndex] = customer.IsSmelly();
		m_CustomerTournamentDataList[seatIndex] = customer.GetCustomerTournamentData();
		m_CurrentPlayerCount++;
		if (m_CurrentPlayerCount >= m_MaxSeatCount)
		{
			CSingleton<CustomerManager>.Instance.OnCustomerSitDownAtPlaytable(isWaitingForAnotherPlayer: false, customer);
			m_HasStartPlay = true;
			m_CurrentPlayTime = 0f;
			if (m_IsTournamentPlayTable)
			{
				m_CurrentPlayTimeMax = Random.Range(30, 150);
			}
			else
			{
				m_CurrentPlayTimeMax = Random.Range(15, 180);
			}
			for (int i = 0; i < m_OccupiedCustomer.Count; i++)
			{
				if ((bool)m_OccupiedCustomer[i])
				{
					m_OccupiedCustomer[i].PlayTableGameStarted();
				}
			}
			for (int j = 0; j < m_OccupiedCustomer.Count; j++)
			{
				if (m_TableGameItemSetDataList[j] != null && m_TableGameItemSetDataList[j].playMatType != EItemType.BasicCardPack)
				{
					m_TableGameItemSetList[j].SpecificSetup(m_TableGameItemSetDataList[j]);
					m_TableGameItemSetList[j].gameObject.SetActive(value: true);
					continue;
				}
				m_TableGameItemSetList[j].RandomizeSetup();
				m_TableGameItemSetDataList[j] = m_TableGameItemSetList[j].m_TableGameItemSetData;
				m_OccupiedCustomer[j].SetTableGameItemSetData(m_TableGameItemSetList[j].m_TableGameItemSetData);
				m_TableGameItemSetList[j].gameObject.SetActive(value: true);
			}
		}
		else
		{
			CSingleton<CustomerManager>.Instance.OnCustomerSitDownAtPlaytable(isWaitingForAnotherPlayer: true, customer);
		}
		CSingleton<ShelfManager>.Instance.UpdatePlayTableSaveData(this);
		CSingleton<CustomerManager>.Instance.SaveCustomerData();
	}

	public bool HasSeatBooking()
	{
		for (int i = 0; i < m_IsSeatBooked.Count; i++)
		{
			if (m_IsSeatBooked[i])
			{
				return true;
			}
		}
		return false;
	}

	public bool HasEmptySeatBooking()
	{
		for (int i = 0; i < m_IsSeatBooked.Count; i++)
		{
			if (!m_IsSeatBooked[i])
			{
				return true;
			}
		}
		return false;
	}

	public bool HasEmptyQueue()
	{
		for (int i = 0; i < m_IsQueueOccupied.Count; i++)
		{
			if (!m_IsQueueOccupied[i])
			{
				return true;
			}
		}
		return false;
	}

	public bool IsSeatEmpty(int index)
	{
		return !m_IsSeatOccupied[index];
	}

	public bool IsQueueEmpty(int index)
	{
		return !m_IsQueueOccupied[index];
	}

	public int GetEmptySeatBookingIndex()
	{
		m_EmptySeatIndex.Clear();
		m_OccupiedSeatIndex.Clear();
		for (int i = 0; i < m_IsSeatBooked.Count; i++)
		{
			if (!m_IsSeatBooked[i] && !m_IsSeatOccupied[i])
			{
				m_EmptySeatIndex.Add(i);
			}
			else
			{
				m_OccupiedSeatIndex.Add(i);
			}
		}
		if (m_EmptySeatIndex.Count <= 0)
		{
			return -1;
		}
		return m_EmptySeatIndex[Random.Range(0, m_EmptySeatIndex.Count)];
	}

	public int GetEmptySeatIndex()
	{
		if (m_CurrentPlayerCount >= m_MaxSeatCount || m_HasStartPlayerPlayCard || m_IsPlayerOccupied)
		{
			return -1;
		}
		m_EmptySeatIndex.Clear();
		m_OccupiedSeatIndex.Clear();
		for (int i = 0; i < m_IsSeatOccupied.Count; i++)
		{
			if (!m_IsSeatOccupied[i])
			{
				m_EmptySeatIndex.Add(i);
			}
			else
			{
				m_OccupiedSeatIndex.Add(i);
			}
		}
		if (m_EmptySeatIndex.Count <= 0)
		{
			return -1;
		}
		return m_EmptySeatIndex[Random.Range(0, m_EmptySeatIndex.Count)];
	}

	public override void OnDestroyed()
	{
		ShelfManager.RemovePlayTable(this);
		base.OnDestroyed();
	}

	public void SetIndex(int index)
	{
		m_Index = index;
	}

	public int GetIndex()
	{
		return m_Index;
	}

	public bool GetHasStartPlay()
	{
		return m_HasStartPlay;
	}

	public bool GetHasStartPlayerPlayCard()
	{
		if (!m_HasStartPlayerPlayCard)
		{
			return m_IsPlayerOccupied;
		}
		return true;
	}

	public List<bool> GetIsSeatOccupied()
	{
		return m_IsSeatOccupied;
	}

	public List<bool> GetIsPlayerSeat()
	{
		return m_IsPlayerSeat;
	}

	public List<Customer> GetOccupiedCustomerList()
	{
		return m_OccupiedCustomer;
	}

	public List<bool> GetIsCustomerSmelly()
	{
		if (m_IsCustomerSmelly != null && m_OccupiedCustomer != null)
		{
			for (int i = 0; i < m_OccupiedCustomer.Count; i++)
			{
				if ((bool)m_OccupiedCustomer[i] && i < m_IsCustomerSmelly.Count)
				{
					m_IsCustomerSmelly[i] = m_OccupiedCustomer[i].IsSmelly();
				}
			}
		}
		return m_IsCustomerSmelly;
	}

	public List<CustomerTournamentData> GetCustomerTournamentDataList()
	{
		return m_CustomerTournamentDataList;
	}

	public List<float> GetPlayTableFee()
	{
		return m_PlayTableFee;
	}

	public int GetCurrentPlayerCount()
	{
		return m_CurrentPlayerCount;
	}

	public float GetCurrentPlayTime()
	{
		return m_CurrentPlayTime;
	}

	public float GetCurrentPlayTimeMax()
	{
		return m_CurrentPlayTimeMax;
	}

	public void OnPressGoNextDay()
	{
		StopTableGame();
	}

	public void SetIsTournamentPlayTable(bool isTournamentPlayTable)
	{
		m_IsTournamentPlayTable = isTournamentPlayTable;
	}

	public void SetTournamentPlayTableNumber(int tableNumber)
	{
		m_TournamentPlayTableNumber = tableNumber;
		if (m_TournamentPlayTableNumber > 0)
		{
			SetIsTournamentPlayTable(CPlayerData.m_TournamentData.m_IsTournamentDay);
			m_PlayTableNumberGrp.UpdateDigit(m_TournamentPlayTableNumber);
			m_PlayTableNumberGrp.gameObject.SetActive(value: true);
		}
		else
		{
			SetIsTournamentPlayTable(isTournamentPlayTable: false);
			m_PlayTableNumberGrp.gameObject.SetActive(value: false);
		}
	}

	public bool GetIsTournamentPlayTable()
	{
		return m_IsTournamentPlayTable;
	}

	public int GetTournamentPlayTableNumber()
	{
		return m_TournamentPlayTableNumber;
	}

	public List<TableGameItemSetData> GetTableGameItemSetDataList()
	{
		return m_TableGameItemSetDataList;
	}

	protected void OnEnable()
	{
		if (Application.isPlaying || Application.isMobilePlatform)
		{
			CEventManager.AddListener<CEventPlayer_OnDayStarted>(OnDayStarted);
			CEventManager.AddListener<CEventPlayer_OnDayEnded>(OnDayEnded);
			CEventManager.AddListener<CEventPlayer_GameDataFinishLoaded>(OnGameDataFinishLoaded);
		}
	}

	protected new void OnDisable()
	{
		if (Application.isPlaying || Application.isMobilePlatform)
		{
			CEventManager.RemoveListener<CEventPlayer_OnDayStarted>(OnDayStarted);
			CEventManager.RemoveListener<CEventPlayer_OnDayEnded>(OnDayEnded);
			CEventManager.RemoveListener<CEventPlayer_GameDataFinishLoaded>(OnGameDataFinishLoaded);
		}
	}

	protected void OnDayStarted(CEventPlayer_OnDayStarted evt)
	{
		for (int i = 0; i < m_OccupiedCustomer.Count; i++)
		{
			if ((bool)m_OccupiedCustomer[i])
			{
				m_OccupiedCustomer[i].DeactivateCustomer();
			}
			m_OccupiedCustomer[i] = null;
		}
		StopTableGame();
	}

	protected void OnDayEnded(CEventPlayer_OnDayEnded evt)
	{
		m_CurrentPlayTimeMax -= Random.Range(0f, m_CurrentPlayTimeMax - m_CurrentPlayTime);
	}

	protected void OnGameDataFinishLoaded(CEventPlayer_GameDataFinishLoaded evt)
	{
		EvaluateValidStandLoc();
	}
}
