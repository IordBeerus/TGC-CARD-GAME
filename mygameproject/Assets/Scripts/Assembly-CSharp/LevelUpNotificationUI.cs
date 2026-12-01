using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;

public class LevelUpNotificationUI : MonoBehaviour
{
	public GameObject m_ScreenGrp;

	public GameObject m_LevelUpGrp;

	public GameObject m_UnlockedTextGrp;

	public Transform m_LevelUpArrrowOffsetL;

	public Transform m_LevelUpArrrowOffsetR;

	public TextMeshProUGUI m_UnlockedText;

	public TextMeshProUGUI m_ShopLevelText;

	public Animation m_LevelUpAnim;

	public Animation m_ShowStringAnim;

	private float m_Timer;

	private bool m_CanShowString;

	private bool m_HasLeveledUp;

	private List<string> m_ShowStringList = new List<string>();

	private List<LevelUpUnlockableNotificationData> m_UnlockableItem = new List<LevelUpUnlockableNotificationData>();

	private List<LevelUpUnlockableNotificationData> m_UnlockableFurniture = new List<LevelUpUnlockableNotificationData>();

	private List<LevelUpUnlockableNotificationData> m_UnlockableShopLotA = new List<LevelUpUnlockableNotificationData>();

	private List<LevelUpUnlockableNotificationData> m_UnlockableShopLotB = new List<LevelUpUnlockableNotificationData>();

	private List<LevelUpUnlockableNotificationData> m_UnlockableWorker = new List<LevelUpUnlockableNotificationData>();

	private void Start()
	{
		m_LevelUpGrp.SetActive(value: false);
		m_UnlockedTextGrp.SetActive(value: false);
		RefreshUnlockableTextData();
	}

	private void Update()
	{
		if (m_HasLeveledUp)
		{
			m_Timer += Time.deltaTime;
			if (m_Timer >= 3f)
			{
				m_Timer = 0f;
				m_HasLeveledUp = false;
				m_CanShowString = m_ShowStringList.Count > 0;
				m_UnlockedTextGrp.SetActive(m_CanShowString);
				if (m_CanShowString)
				{
					m_UnlockedText.text = m_ShowStringList[0];
					m_ShowStringList.RemoveAt(0);
					m_ShowStringAnim.Rewind();
					m_ShowStringAnim.Play();
				}
			}
		}
		if (!m_CanShowString)
		{
			return;
		}
		m_Timer += Time.deltaTime;
		if (m_Timer >= 2f)
		{
			m_Timer = 0f;
			m_CanShowString = m_ShowStringList.Count > 0;
			m_UnlockedTextGrp.SetActive(m_CanShowString);
			if (m_CanShowString)
			{
				m_UnlockedText.text = m_ShowStringList[0];
				m_ShowStringList.RemoveAt(0);
				m_ShowStringAnim.Rewind();
				m_ShowStringAnim.Play();
			}
		}
	}

	private void RefreshUnlockableTextData()
	{
		m_UnlockableItem.Clear();
		m_UnlockableFurniture.Clear();
		m_UnlockableShopLotA.Clear();
		m_UnlockableShopLotB.Clear();
		m_UnlockableWorker.Clear();
		RestockData restockData = null;
		ItemData itemData = null;
		int num = 0;
		int num2 = 0;
		string text = "";
		for (int i = 0; i < CSingleton<InventoryBase>.Instance.m_StockItemData_SO.m_RestockDataList.Count; i++)
		{
			restockData = CSingleton<InventoryBase>.Instance.m_StockItemData_SO.m_RestockDataList[i];
			itemData = InventoryBase.GetItemData(restockData.itemType);
			num2 = restockData.licenseShopLevelRequired;
			if (restockData.isHideItemUntilUnlocked)
			{
				text = "???";
			}
			else
			{
				num = restockData.amount;
				text = itemData.GetName() + " (" + num + ")";
			}
			if (CPlayerData.m_ShopLevel + 1 < num2)
			{
				LevelUpUnlockableNotificationData levelUpUnlockableNotificationData = new LevelUpUnlockableNotificationData();
				levelUpUnlockableNotificationData.level = num2;
				levelUpUnlockableNotificationData.name = text;
				m_UnlockableItem.Add(levelUpUnlockableNotificationData);
			}
		}
		for (int j = 0; j < CSingleton<InventoryBase>.Instance.m_ObjectData_SO.m_FurniturePurchaseDataList.Count; j++)
		{
			FurniturePurchaseData furniturePurchaseData = CSingleton<InventoryBase>.Instance.m_ObjectData_SO.m_FurniturePurchaseDataList[j];
			num2 = furniturePurchaseData.levelRequirement;
			text = furniturePurchaseData.GetName();
			if (CPlayerData.m_ShopLevel + 1 < num2)
			{
				LevelUpUnlockableNotificationData levelUpUnlockableNotificationData2 = new LevelUpUnlockableNotificationData();
				levelUpUnlockableNotificationData2.level = num2;
				levelUpUnlockableNotificationData2.name = text;
				m_UnlockableFurniture.Add(levelUpUnlockableNotificationData2);
			}
		}
		for (int k = 0; k < CSingleton<UnlockRoomManager>.Instance.m_LockedRoomBlockerList.Count; k++)
		{
			num2 = InventoryBase.GetUnlockRoomExpansionLevelRequirement(k, isShopB: false);
			if (CPlayerData.m_ShopLevel + 1 < num2)
			{
				LevelUpUnlockableNotificationData levelUpUnlockableNotificationData3 = new LevelUpUnlockableNotificationData();
				levelUpUnlockableNotificationData3.level = num2;
				levelUpUnlockableNotificationData3.name = LocalizationManager.GetTranslation("Shop Lot A");
				m_UnlockableShopLotA.Add(levelUpUnlockableNotificationData3);
			}
		}
		int shopB_UnlockLevelRequired = CSingleton<UnlockRoomManager>.Instance.m_ShopB_UnlockLevelRequired;
		if (CPlayerData.m_ShopLevel + 1 < shopB_UnlockLevelRequired)
		{
			LevelUpUnlockableNotificationData levelUpUnlockableNotificationData4 = new LevelUpUnlockableNotificationData();
			levelUpUnlockableNotificationData4.level = shopB_UnlockLevelRequired;
			levelUpUnlockableNotificationData4.name = LocalizationManager.GetTranslation("Shop Lot B");
			m_UnlockableShopLotB.Add(levelUpUnlockableNotificationData4);
		}
		for (int l = 0; l < CSingleton<UnlockRoomManager>.Instance.m_LockedWarehouseRoomBlockerList.Count; l++)
		{
			num2 = InventoryBase.GetUnlockRoomExpansionLevelRequirement(l, isShopB: true);
			if (CPlayerData.m_ShopLevel + 1 < num2)
			{
				LevelUpUnlockableNotificationData levelUpUnlockableNotificationData5 = new LevelUpUnlockableNotificationData();
				levelUpUnlockableNotificationData5.level = num2;
				levelUpUnlockableNotificationData5.name = LocalizationManager.GetTranslation("Shop Lot B");
				m_UnlockableShopLotB.Add(levelUpUnlockableNotificationData5);
			}
		}
		for (int m = 0; m < CSingleton<WorkerManager>.Instance.m_WorkerDataList.Count; m++)
		{
			num2 = CSingleton<WorkerManager>.Instance.m_WorkerDataList[m].shopLevelRequired;
			if (CPlayerData.m_ShopLevel + 1 < num2)
			{
				LevelUpUnlockableNotificationData levelUpUnlockableNotificationData6 = new LevelUpUnlockableNotificationData();
				levelUpUnlockableNotificationData6.level = num2;
				levelUpUnlockableNotificationData6.name = CSingleton<WorkerManager>.Instance.m_WorkerDataList[m].GetName();
				m_UnlockableWorker.Add(levelUpUnlockableNotificationData6);
			}
		}
	}

	protected void OnEnable()
	{
		if (Application.isPlaying || Application.isMobilePlatform)
		{
			CEventManager.AddListener<CEventPlayer_GameDataFinishLoaded>(OnGameDataFinishLoaded);
			CEventManager.AddListener<CEventPlayer_ShopLeveledUp>(OnShopLeveledUp);
			CEventManager.AddListener<CEventPlayer_OnLanguageChanged>(OnLanguageChanged);
		}
	}

	protected void OnDisable()
	{
		if (Application.isPlaying || Application.isMobilePlatform)
		{
			CEventManager.RemoveListener<CEventPlayer_GameDataFinishLoaded>(OnGameDataFinishLoaded);
			CEventManager.RemoveListener<CEventPlayer_ShopLeveledUp>(OnShopLeveledUp);
			CEventManager.RemoveListener<CEventPlayer_OnLanguageChanged>(OnLanguageChanged);
		}
	}

	protected void OnGameDataFinishLoaded(CEventPlayer_GameDataFinishLoaded evt)
	{
	}

	protected void OnShopLeveledUp(CEventPlayer_ShopLeveledUp evt)
	{
		m_LevelUpGrp.SetActive(value: true);
		m_ShopLevelText.text = LocalizationManager.GetTranslation("Shop Leveled Up");
		m_ShopLevelText.ForceMeshUpdate();
		TMP_TextInfo textInfo = m_ShopLevelText.textInfo;
		if (textInfo.characterCount > 0)
		{
			m_LevelUpArrrowOffsetL.transform.position = m_ShopLevelText.transform.TransformPoint(textInfo.characterInfo[0].bottomLeft);
			m_LevelUpArrrowOffsetR.transform.position = m_ShopLevelText.transform.TransformPoint(textInfo.characterInfo[textInfo.characterCount - 1].bottomRight);
		}
		m_LevelUpAnim.Rewind();
		m_LevelUpAnim.Play();
		m_HasLeveledUp = true;
		m_ShowStringList.Clear();
		string text = "";
		for (int i = 0; i < m_UnlockableItem.Count; i++)
		{
			if (CPlayerData.m_ShopLevel + 1 == m_UnlockableItem[i].level)
			{
				text = LocalizationManager.GetTranslation("New License Available") + " : ";
				m_ShowStringList.Add(text + m_UnlockableItem[i].name);
			}
		}
		for (int j = 0; j < m_UnlockableFurniture.Count; j++)
		{
			if (CPlayerData.m_ShopLevel + 1 == m_UnlockableFurniture[j].level)
			{
				text = LocalizationManager.GetTranslation("New Furniture Available") + " : ";
				m_ShowStringList.Add(text + m_UnlockableFurniture[j].name);
			}
		}
		for (int k = 0; k < m_UnlockableShopLotA.Count; k++)
		{
			if (CPlayerData.m_ShopLevel + 1 == m_UnlockableShopLotA[k].level)
			{
				text = LocalizationManager.GetTranslation("New Room Available") + " : ";
				m_ShowStringList.Add(text + m_UnlockableShopLotA[k].name);
			}
		}
		for (int l = 0; l < m_UnlockableShopLotB.Count; l++)
		{
			if (CPlayerData.m_ShopLevel + 1 == m_UnlockableShopLotB[l].level)
			{
				text = LocalizationManager.GetTranslation("New Room Available") + " : ";
				m_ShowStringList.Add(text + m_UnlockableShopLotB[l].name);
			}
		}
		for (int m = 0; m < m_UnlockableWorker.Count; m++)
		{
			if (CPlayerData.m_ShopLevel + 1 == m_UnlockableWorker[m].level)
			{
				text = LocalizationManager.GetTranslation("New Worker Available") + " : ";
				m_ShowStringList.Add(text + m_UnlockableWorker[m].name);
			}
		}
	}

	protected void OnLanguageChanged(CEventPlayer_OnLanguageChanged evt)
	{
		RefreshUnlockableTextData();
	}
}
