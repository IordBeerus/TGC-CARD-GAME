using System;
using System.Collections.Generic;

[Serializable]
public class PlayCardDeckData
{
	public string deckName;

	public List<EMonsterType> monsterTypeList;

	public List<CardData> cardDataList;

	public List<EMonsterType> mainWinConMonsterTypeList;

	public List<EMonsterType> earlyWinConMonsterTypeList;

	public List<EMonsterType> lateWinConMonsterTypeList;

	public List<EMonsterType> searcherMonsterTypeList;

	public List<EMonsterType> waitGuardianCardMonsterTypeList;

	public List<EMonsterType> waitFreezeCounterCardMonsterTypeList;

	public List<EMonsterType> freezeCounterCardMonsterTypeList;

	public List<EMonsterType> lastPlayCardMonsterTypeList;

	public List<EMonsterType> disruptionMonsterTypeList;
}
