using System;
using System.Collections.Generic;

[Serializable]
public class PlayEffectQueueData
{
	public PlayEffectType playEffectType;

	public PlayEffectTypeSecondary playEffectTypeSecondary;

	public bool isOptional;

	public bool failIfNotEnoughCard;

	public bool onlyRunIfPreviousQueueSuccess;

	public bool onlyRunIfPreviousQueueFailed;

	public bool isTargetEnemy;

	public bool isTargetBoth;

	public bool skipPlayEffectIfSecondaryFufill;

	public List<int> countList;

	public float delayStartTime;
}
