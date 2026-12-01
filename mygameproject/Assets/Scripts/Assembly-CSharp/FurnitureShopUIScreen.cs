using System.Collections;
using System.Collections.Generic;
using GA;
using UnityEngine;

public class FurnitureShopUIScreen : GenericSliderScreen
{
	public List<FurnitureShopPanelUI> m_FurnitureShopPanelUIList;

	public FurnitureShopConfirmPurchaseScreen m_ConfirmPurchaseScreen;

	protected override void Init()
	{
		for (int i = 0; i < m_FurnitureShopPanelUIList.Count; i++)
		{
			m_FurnitureShopPanelUIList[i].SetActive(isActive: false);
		}
		int count = CSingleton<InventoryBase>.Instance.m_ObjectData_SO.m_FurniturePurchaseDataList.Count;
		int num = 0;
		for (int j = 0; j < count; j++)
		{
			FurniturePurchaseData furniturePurchaseData = InventoryBase.GetFurniturePurchaseData(j);
			if (PlatformManager.Instance.IsFurnitureAvailable(furniturePurchaseData.objectType))
			{
				m_FurnitureShopPanelUIList[num].Init(this, j);
				m_FurnitureShopPanelUIList[num].SetActive(isActive: true);
				m_ScrollEndPosParent = m_FurnitureShopPanelUIList[num].gameObject;
				num++;
			}
		}
		base.Init();
	}

	protected override void OnOpenScreen()
	{
		Init();
		base.OnOpenScreen();
	}

	public void OnPressPanelUIButton(int index)
	{
		m_ConfirmPurchaseScreen.UpdateData(this, index);
		OpenChildScreen(m_ConfirmPurchaseScreen);
	}

	private void SpawnPackageItemBox(EObjectType objectType)
	{
		Transform randomPackageSpawnPos = RestockManager.GetRandomPackageSpawnPos();
		ShelfManager.SpawnInteractableObjectInPackageBox(objectType, randomPackageSpawnPos.position, randomPackageSpawnPos.rotation);
	}

	public void EvaluateCartCheckout(float totalCost, int index)
	{
		CEventManager.QueueEvent(new CEventPlayer_ReduceCoin(totalCost));
		FurniturePurchaseData furniturePurchaseData = InventoryBase.GetFurniturePurchaseData(index);
		SpawnPackageItemBox(furniturePurchaseData.objectType);
		PriceChangeManager.AddTransaction(0f - totalCost, ETransactionType.BuyFurniture, (int)furniturePurchaseData.objectType);
		StartCoroutine(DelaySaveShelfData());
		CEventManager.QueueEvent(new CEventPlayer_AddShopExp(Mathf.Clamp(Mathf.RoundToInt(totalCost / 100f), 5, 100)));
		CPlayerData.m_GameReportDataCollect.upgradeCost -= totalCost;
		CPlayerData.m_GameReportDataCollectPermanent.upgradeCost -= totalCost;
		SoundManager.PlayAudio("SFX_CustomerBuy", 0.6f);
	}

	private IEnumerator DelaySaveShelfData()
	{
		yield return new WaitForSeconds(1f);
		CSingleton<ShelfManager>.Instance.SaveInteractableObjectData();
	}
}
