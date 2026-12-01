using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "Inventory/List", order = 10)]
public class PlayCardEffect_ScriptableObject : ScriptableObject
{
	public List<PlayEffectData> m_PlayEffectDataList;

	public List<PlayCardDeckData> m_PlayCardDeckDataList;

	public PlayEffectData GetPlayEffectData(EMonsterType monsterType)
	{
		for (int i = 0; i < m_PlayEffectDataList.Count; i++)
		{
			if (m_PlayEffectDataList[i].monsterType == monsterType)
			{
				return m_PlayEffectDataList[i];
			}
		}
		return null;
	}
}
