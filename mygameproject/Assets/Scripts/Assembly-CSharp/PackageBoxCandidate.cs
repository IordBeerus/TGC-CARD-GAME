using UnityEngine;

public struct PackageBoxCandidate
{
	public InteractablePackagingBox_Item liveBox;

	public ShelfCompartment storedCompartment;

	public int storedRecordIndex;

	public bool IsStored => storedCompartment != null;

	public EItemType GetItemType()
	{
		if (IsStored)
		{
			return storedCompartment.PeekStoredBoxRecord(storedRecordIndex).itemType;
		}
		return liveBox.m_ItemCompartment.GetItemType();
	}

	public int GetItemCount()
	{
		if (IsStored)
		{
			return storedCompartment.PeekStoredBoxRecord(storedRecordIndex).amount;
		}
		return liveBox.m_ItemCompartment.GetItemCount();
	}

	public int GetMaxItemCount()
	{
		if (IsStored)
		{
			InteractablePackagingBox_Item packageBoxPrefab = RestockManager.GetPackageBoxPrefab(storedCompartment.PeekStoredBoxRecord(storedRecordIndex).isBigBox);
			if (!(packageBoxPrefab != null))
			{
				return 0;
			}
			return packageBoxPrefab.m_ItemCompartment.GetMaxItemCount();
		}
		return liveBox.m_ItemCompartment.GetMaxItemCount();
	}

	public bool GetIsBigBox()
	{
		if (IsStored)
		{
			return storedCompartment.PeekStoredBoxRecord(storedRecordIndex).isBigBox;
		}
		return liveBox.m_IsBigBox;
	}

	public bool IsValidObject()
	{
		if (IsStored)
		{
			if (storedCompartment == null)
			{
				return false;
			}
			WarehouseShelf warehouseShelf = storedCompartment.GetWarehouseShelf();
			if (warehouseShelf != null)
			{
				return warehouseShelf.IsValidObject();
			}
			return false;
		}
		if (liveBox != null)
		{
			return liveBox.IsValidObject();
		}
		return false;
	}

	public bool CanWorkerTakeBox()
	{
		if (IsStored)
		{
			return true;
		}
		if (liveBox != null)
		{
			return liveBox.CanWorkerTakeBox();
		}
		return false;
	}

	public bool CanPickup()
	{
		if (IsStored)
		{
			return true;
		}
		if (liveBox != null)
		{
			return liveBox.CanPickup();
		}
		return false;
	}

	public bool GetIsStored()
	{
		if (IsStored)
		{
			return true;
		}
		if (liveBox != null)
		{
			return liveBox.m_IsStored;
		}
		return false;
	}

	public Vector3 GetPosition()
	{
		if (IsStored)
		{
			Transform slotTransform = storedCompartment.GetSlotTransform(storedRecordIndex);
			if (slotTransform != null)
			{
				return slotTransform.position;
			}
			return storedCompartment.transform.position;
		}
		return liveBox.transform.position;
	}

	public ShelfCompartment GetBoxStoredCompartment()
	{
		if (IsStored)
		{
			return storedCompartment;
		}
		return liveBox.GetBoxStoredCompartment();
	}

	public bool RefersToSameBox(InteractablePackagingBox_Item other)
	{
		if (IsStored)
		{
			return false;
		}
		return liveBox == other;
	}
}
