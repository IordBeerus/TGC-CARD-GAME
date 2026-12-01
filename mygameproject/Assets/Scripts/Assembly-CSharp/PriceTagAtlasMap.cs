using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PriceTagAtlasMap", menuName = "GA/PriceTag/Atlas Map")]
public class PriceTagAtlasMap : ScriptableObject
{
	[Header("Digits")]
	public int[] digitIndex = new int[10];

	[Header("Punctuation / control")]
	public int periodIndex = -1;

	public int commaIndex = -1;

	public int minusIndex = -1;

	public int spaceIndex = -1;

	[Header("Currency symbols")]
	public int dollarIndex = -1;

	public int euroIndex = -1;

	public int yenIndex = -1;

	public int poundIndex = -1;

	public int centIndex = -1;

	[Header("Currency letter parts (RM / sen / p)")]
	public int pIndex = -1;

	public int rIndex = -1;

	public int mIndex = -1;

	public int sIndex = -1;

	public int eIndex = -1;

	public int nIndex = -1;

	[Header("Misc")]
	public int barcodeIndex = -1;

	public int priceZeroIndex = -1;

	public float[] cellAdvance;

	public int[] itemTypeValues;

	public int[] itemCellIndices;

	public int[] objectTypeValues;

	public int[] objectCellIndices;

	[NonSerialized]
	private Dictionary<int, int> m_ItemCache;

	[NonSerialized]
	private Dictionary<int, int> m_ObjectCache;

	public int GetCharIndex(char c)
	{
		if (c >= '0' && c <= '9')
		{
			return digitIndex[c - 48];
		}
		return c switch
		{
			'.' => periodIndex, 
			',' => commaIndex, 
			'-' => minusIndex, 
			' ' => spaceIndex, 
			'$' => dollarIndex, 
			'€' => euroIndex, 
			'¥' => yenIndex, 
			'£' => poundIndex, 
			'¢' => centIndex, 
			'p' => pIndex, 
			'R' => rIndex, 
			'M' => mIndex, 
			's' => sIndex, 
			'e' => eIndex, 
			'n' => nIndex, 
			_ => -1, 
		};
	}

	public int GetItemIconIndex(int itemTypeValue)
	{
		EnsureCache();
		if (m_ItemCache == null || !m_ItemCache.TryGetValue(itemTypeValue, out var value))
		{
			return -1;
		}
		return value;
	}

	public int GetObjectIconIndex(int objectTypeValue)
	{
		EnsureCache();
		if (m_ObjectCache == null || !m_ObjectCache.TryGetValue(objectTypeValue, out var value))
		{
			return -1;
		}
		return value;
	}

	private void EnsureCache()
	{
		if (m_ItemCache == null && itemTypeValues != null && itemCellIndices != null)
		{
			m_ItemCache = new Dictionary<int, int>(itemTypeValues.Length);
			int num = Mathf.Min(itemTypeValues.Length, itemCellIndices.Length);
			for (int i = 0; i < num; i++)
			{
				m_ItemCache[itemTypeValues[i]] = itemCellIndices[i];
			}
		}
		if (m_ObjectCache == null && objectTypeValues != null && objectCellIndices != null)
		{
			m_ObjectCache = new Dictionary<int, int>(objectTypeValues.Length);
			int num2 = Mathf.Min(objectTypeValues.Length, objectCellIndices.Length);
			for (int j = 0; j < num2; j++)
			{
				m_ObjectCache[objectTypeValues[j]] = objectCellIndices[j];
			}
		}
	}
}
