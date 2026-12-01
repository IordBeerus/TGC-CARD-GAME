using System;
using System.Collections.Generic;

[Serializable]
public class PlayEffectData
{
	public string name;

	public EMonsterType monsterType;

	public List<PlayEffectQueueData> playEffectQueueDataList;

	public List<EMonsterType> effectMonsterTypeList;

	public PlayCardSearchData searchData;
}
