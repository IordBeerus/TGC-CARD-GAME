using System;

[Serializable]
public class CardDrawQueueData
{
	public InteractableCard3d card = null;

	public ECardDrawQueueType queueType;

	public float delayTime;

	public int index;
}
