using System;
using System.Collections.Generic;

[Serializable]
public class PlayTableSaveData
{
	public Vector3Serializer pos;

	public QuaternionSerializer rot;

	public bool isBoxed;

	public Vector3Serializer boxedPackagePos;

	public QuaternionSerializer boxedPackageRot;

	public EObjectType objectType;

	public bool hasStartPlay;

	public bool isTournamentPlayTable;

	public List<bool> isSeatOccupied;

	public List<bool> isPlayerSeat;

	public List<bool> isCustomerSmelly;

	public List<CustomerTournamentData> customerTournamentDataList;

	public int currentPlayerCount;

	public int tournamentTableNumber;

	public float currentPlayTime;

	public float currentPlayTimeMax;

	public List<float> playTableFee;

	public List<TableGameItemSetData> tableGameItemSetDataList;
}
