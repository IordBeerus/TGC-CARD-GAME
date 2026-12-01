using System;
using System.Collections.Generic;

[Serializable]
public class PlayCardSearchData
{
	public EActionResolveCardCondition resolveCardCondition;

	public int searchPickCount;

	public int searchLookAtCount;

	public bool mustFufillCount;

	public bool isRevealCard;

	public bool shuffleDeckFirst;

	public bool shuffleDeckAfterRemaining;

	public bool shuffleDeckEnd;

	public bool isSearchingDiscardPile;

	public ECardDrawQueueType selectedCardQueueType;

	public ECardDrawQueueType remainingCardQueueType;

	public List<EMonsterType> specificMonsterTypeList;
}
