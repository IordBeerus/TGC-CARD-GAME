using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WorkerSetPackOpenerTypeOptionScreen : MonoBehaviour
{
	public List<WorkerPackTypeOptionPanelUI> m_WorkerPackTypeOptionPanelUIList;

	public ControllerScreenUIExtension m_ControllerScreenUIExtension;

	public GameObject m_ScreenGrp;

	public Button m_NextPageBtn;

	public Button m_PreviousPageBtn;

	private Worker m_Worker;

	private List<bool> m_IsPackTypeEnabled = new List<bool>();

	private List<EItemType> m_CardPackItemTypeList = new List<EItemType>();

	private List<ItemData> m_CardPackItemDataList = new List<ItemData>();

	private List<bool> m_CardPackItemUnlockedList = new List<bool>();

	private int m_PageIndex;

	private int m_PageMaxIndex;

	private int m_PackPerPage = 8;

	private void Awake()
	{
		for (int i = 0; i < CSingleton<InventoryBase>.Instance.m_StockItemData_SO.m_CardPackItemTypeList.Count; i++)
		{
			m_CardPackItemTypeList.Add(CSingleton<InventoryBase>.Instance.m_StockItemData_SO.m_CardPackItemTypeList[i]);
			m_CardPackItemDataList.Add(InventoryBase.GetItemData(CSingleton<InventoryBase>.Instance.m_StockItemData_SO.m_CardPackItemTypeList[i]));
		}
		m_PageMaxIndex = (m_CardPackItemTypeList.Count - 1) / m_PackPerPage;
	}

	public void OpenScreen(Worker worker)
	{
		m_Worker = worker;
		m_ScreenGrp.SetActive(value: true);
		SoundManager.GenericMenuOpen();
		ControllerScreenUIExtManager.OnOpenScreen(m_ControllerScreenUIExtension);
		bool flag = false;
		m_CardPackItemUnlockedList.Clear();
		for (int i = 0; i < m_CardPackItemTypeList.Count; i++)
		{
			List<RestockData> restockDataUsingItemType = InventoryBase.GetRestockDataUsingItemType(m_CardPackItemTypeList[i]);
			flag = false;
			for (int j = 0; j < restockDataUsingItemType.Count; j++)
			{
				if (CPlayerData.GetIsItemLicenseUnlocked(restockDataUsingItemType[j].index))
				{
					flag = true;
					break;
				}
			}
			m_CardPackItemUnlockedList.Add(flag);
		}
		bool flag2 = false;
		m_IsPackTypeEnabled.Clear();
		for (int k = 0; k < m_Worker.GetCardPackItemTypeEnabledList().Count; k++)
		{
			flag2 = m_Worker.GetCardPackItemTypeEnabledList()[k];
			m_IsPackTypeEnabled.Add(flag2);
		}
		EvaluatePanelUIPage(m_PageIndex);
	}

	public void CloseScreen()
	{
		m_ScreenGrp.SetActive(value: false);
		SoundManager.GenericMenuClose();
		ControllerScreenUIExtManager.OnCloseScreen(m_ControllerScreenUIExtension);
	}

	public void OnPressWorkerPackTypeToggle(int index)
	{
		m_IsPackTypeEnabled[index] = !m_IsPackTypeEnabled[index];
		m_WorkerPackTypeOptionPanelUIList[index % m_PackPerPage].SetPackTypeEnabled(m_IsPackTypeEnabled[index]);
	}

	public void OnPressConfirm()
	{
		for (int i = 0; i < m_IsPackTypeEnabled.Count; i++)
		{
			m_Worker.SetCardPackItemTypeEnabled(i, m_IsPackTypeEnabled[i]);
		}
		if (m_Worker.GetIsSetTaskSettingPrimarySecondary())
		{
			m_Worker.SetTask(EWorkerTask.RefillCardOpener);
			m_Worker.SetLastTask(EWorkerTask.RefillCardOpener);
		}
		else
		{
			m_Worker.SetSecondaryTask(EWorkerTask.RefillCardOpener);
		}
		SoundManager.GenericConfirm();
		m_Worker.OnPressStopInteract();
		CloseScreen();
	}

	public void OnPressNextPage()
	{
		if (m_PageIndex < m_PageMaxIndex)
		{
			m_PageIndex++;
			EvaluatePanelUIPage(m_PageIndex);
			SoundManager.GenericConfirm();
		}
		else if (m_PageIndex >= m_PageMaxIndex)
		{
			m_PageIndex = 0;
			EvaluatePanelUIPage(m_PageIndex);
			SoundManager.GenericConfirm();
		}
	}

	public void OnPressPreviousPage()
	{
		if (m_PageIndex > 0)
		{
			m_PageIndex--;
			EvaluatePanelUIPage(m_PageIndex);
			SoundManager.GenericConfirm();
		}
		else if (m_PageIndex <= 0)
		{
			m_PageIndex = m_PageMaxIndex;
			EvaluatePanelUIPage(m_PageIndex);
			SoundManager.GenericConfirm();
		}
	}

	private void EvaluatePanelUIPage(int pageIndex)
	{
		for (int i = 0; i < m_WorkerPackTypeOptionPanelUIList.Count; i++)
		{
			m_WorkerPackTypeOptionPanelUIList[i].SetActive(isActive: false);
		}
		for (int j = 0; j < m_WorkerPackTypeOptionPanelUIList.Count; j++)
		{
			int num = j + m_PageIndex * m_PackPerPage;
			if (num >= m_CardPackItemDataList.Count)
			{
				break;
			}
			m_WorkerPackTypeOptionPanelUIList[j].Init(this, num);
			m_WorkerPackTypeOptionPanelUIList[j].UpdatePackType(m_CardPackItemDataList[num].icon, m_CardPackItemDataList[num].GetName(), m_CardPackItemUnlockedList[num]);
			m_WorkerPackTypeOptionPanelUIList[j].SetActive(isActive: true);
		}
		for (int k = 0; k < m_WorkerPackTypeOptionPanelUIList.Count; k++)
		{
			int num2 = k + m_PageIndex * m_PackPerPage;
			if (num2 < m_CardPackItemDataList.Count)
			{
				m_WorkerPackTypeOptionPanelUIList[k].SetPackTypeEnabled(m_IsPackTypeEnabled[num2]);
				continue;
			}
			break;
		}
	}
}
