using UnityEngine;

public class InteractableStorageCompartment : InteractableObject
{
	private WarehouseShelf m_WarehouseShelf;

	private ShelfCompartment m_ShelfCompartment;

	public void InitWarehouseShelf(WarehouseShelf warehouseShelf, ShelfCompartment shelfCompartment, int index)
	{
		m_WarehouseShelf = warehouseShelf;
		m_ShelfCompartment = shelfCompartment;
		m_ShelfCompartment.SetIndex(index);
		m_ShelfCompartment.SetWarehouseShelf(m_WarehouseShelf);
	}

	public override void OnMouseButtonUp()
	{
		if (m_ShelfCompartment.GetStoredBoxRecordCount() > 0)
		{
			int index = m_ShelfCompartment.GetStoredBoxRecordCount() - 1;
			Transform slotTransform = m_ShelfCompartment.GetSlotTransform(index);
			if (!(slotTransform == null) && m_ShelfCompartment.TryPopLastStoredBoxRecord(out var record))
			{
				StoredBoxVisualBatcher.RebuildImmediate(m_ShelfCompartment);
				InteractablePackagingBox_Item interactablePackagingBox_Item = RestockManager.SpawnPackageBoxItemAtTransform(record.itemType, record.amount, record.isBigBox, slotTransform.position, slotTransform.rotation);
				interactablePackagingBox_Item.m_IsStored = true;
				interactablePackagingBox_Item.SetBoxStoredCompartment(m_ShelfCompartment);
				interactablePackagingBox_Item.StartHoldBox(isPlayer: true, CSingleton<InteractionPlayerController>.Instance.m_HoldItemPos);
			}
		}
	}

	public void DisableAllItem()
	{
		for (int i = 0; i < m_ShelfCompartment.GetInteractablePackagingBoxList().Count; i++)
		{
			if ((bool)m_ShelfCompartment.GetInteractablePackagingBoxList()[i])
			{
				m_ShelfCompartment.GetInteractablePackagingBoxList()[i].m_ItemCompartment.DisableAllItem();
			}
			RestockManager.RemoveItemPackageBox(m_ShelfCompartment.GetInteractablePackagingBoxList()[i]);
		}
	}

	public ShelfCompartment GetShelfCompartment()
	{
		return m_ShelfCompartment;
	}
}
