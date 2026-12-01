using System;
using System.Collections.Generic;
using UnityEngine;

public class CheatManager : MonoBehaviour
{
	[Header("Canvas UI")]
	public GameObject m_CheatCanvasPrefab;

	protected int m_eventManagerId;

	protected CheatSequence m_IncreaseMoney;

	protected CheatSequence m_IncreaseShopLevel;

	protected CheatSequence m_OpenMenu;

	private CheatCanvasController m_CanvasController;

	private bool m_MenuOpen;

	private bool m_StateCached;

	private CursorLockMode m_PrevLockMode;

	private bool m_PrevCursorVisible;

	private float m_PrevTimeScale = 1f;

	private static CheatManager s_Instance;

	public void CloseMenu()
	{
		SetMenuOpen(open: false);
	}

	private void SetMenuOpen(bool open)
	{
		if (open != m_MenuOpen)
		{
			m_MenuOpen = open;
			if (m_CanvasController == null)
			{
				m_CanvasController = base.gameObject.AddComponent<CheatCanvasController>();
				m_CanvasController.canvasPrefab = m_CheatCanvasPrefab;
			}
			m_CanvasController.Toggle();
			if (open)
			{
				m_PrevLockMode = Cursor.lockState;
				m_PrevCursorVisible = Cursor.visible;
				m_PrevTimeScale = Time.timeScale;
				m_StateCached = true;
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
				Time.timeScale = 0f;
			}
			else if (m_StateCached)
			{
				Cursor.lockState = m_PrevLockMode;
				Cursor.visible = m_PrevCursorVisible;
				Time.timeScale = CheatState.GameSpeed;
				m_StateCached = false;
			}
		}
	}

	protected void ApplyCheat(CCheatEvent evt)
	{
		if (evt != null && CSingleton<CEventManager>.InstanceExist())
		{
			if (evt.m_cheatType == CCheatEvent.ECheatType.IncreaseMoney)
			{
				CEventManager.QueueEvent(new CEventPlayer_AddCoin(9999f));
			}
			else if (evt.m_cheatType == CCheatEvent.ECheatType.IncreaseShopLevel)
			{
				CEventManager.QueueEvent(new CEventPlayer_AddShopExp(CPlayerData.GetExpRequiredToLevelUp()));
			}
		}
	}

	private void Awake()
	{
		if (s_Instance != null && s_Instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		s_Instance = this;
		m_IncreaseMoney = new CheatSequence(new List<EGameBaseKey>
		{
			EGameBaseKey.JStick_L1,
			EGameBaseKey.JStick_DPad_L,
			EGameBaseKey.JStick_DPad_R
		});
		m_IncreaseShopLevel = new CheatSequence(new List<EGameBaseKey>
		{
			EGameBaseKey.JStick_L1,
			EGameBaseKey.JStick_DPad_R,
			EGameBaseKey.JStick_DPad_L
		});
		m_OpenMenu = new CheatSequence(new List<EGameBaseKey>
		{
			EGameBaseKey.JStick_L1,
			EGameBaseKey.JStick_R1,
			EGameBaseKey.JStick_L1,
			EGameBaseKey.JStick_R1
		});
		RipFixUtil.DontDestroyOnLoadSafe(this);
	}

	private void Start()
	{
		UnityEngine.Object.Destroy(this);
	}

	public void GiveAllCards()
	{
		for (ECardExpansionType eCardExpansionType = ECardExpansionType.Tetramon; eCardExpansionType < ECardExpansionType.MAX; eCardExpansionType++)
		{
			if (eCardExpansionType == ECardExpansionType.None || eCardExpansionType == ECardExpansionType.FoodieGO || eCardExpansionType == ECardExpansionType.FantasyRPG || eCardExpansionType == ECardExpansionType.CatJob || eCardExpansionType == ECardExpansionType.Megabot || eCardExpansionType == ECardExpansionType.MAX)
			{
				continue;
			}
			foreach (EMonsterType shownMonster in InventoryBase.GetShownMonsterList(eCardExpansionType))
			{
				bool[] array = new bool[2] { false, true };
				foreach (ECardBorderType value in Enum.GetValues(typeof(ECardBorderType)))
				{
					bool[] array2 = array;
					foreach (bool isFoil in array2)
					{
						CardData cardData = new CardData();
						cardData.expansionType = eCardExpansionType;
						cardData.monsterType = shownMonster;
						cardData.borderType = value;
						cardData.isFoil = isFoil;
						cardData.isDestiny = false;
						cardData.cardGrade = 0;
						CPlayerData.AddCard(cardData, 1);
						if (eCardExpansionType == ECardExpansionType.Ghost)
						{
							CardData cardData2 = new CardData();
							cardData2.CopyData(cardData);
							cardData2.isDestiny = true;
							CPlayerData.AddCard(cardData2, 1);
						}
					}
				}
				CardData cardData3 = new CardData();
				cardData3.expansionType = eCardExpansionType;
				cardData3.monsterType = shownMonster;
				cardData3.borderType = ECardBorderType.Base;
				cardData3.isFoil = false;
				cardData3.isDestiny = false;
				cardData3.cardGrade = 10;
				CPlayerData.AddCard(cardData3, 1);
				if (eCardExpansionType == ECardExpansionType.Ghost)
				{
					CardData cardData4 = new CardData();
					cardData4.CopyData(cardData3);
					cardData4.isDestiny = true;
					CPlayerData.AddCard(cardData4, 1);
				}
			}
		}
		Debug.Log("[ga] All cards granted");
	}

	private void Update()
	{
		bool flag = CSingleton<CEventManager>.InstanceExist();
		bool num = CSingleton<InputManager>.InstanceExist();
		if (flag)
		{
			if (m_eventManagerId == 0)
			{
				CEventManager.AddListener<CCheatEvent>(ApplyCheat);
			}
			m_eventManagerId = CSingleton<CEventManager>.InstanceID();
		}
		else
		{
			if (m_eventManagerId != 0)
			{
				CEventManager.RemoveListener<CCheatEvent>(ApplyCheat);
			}
			m_eventManagerId = 0;
		}
		if (!m_MenuOpen && Time.timeScale > 0f)
		{
			Time.timeScale = CheatState.GameSpeed;
		}
		if (Input.GetKeyDown(KeyCode.F1))
		{
			SetMenuOpen(!m_MenuOpen);
		}
		if (!(num & flag))
		{
			return;
		}
		for (int i = 27; i < 39; i++)
		{
			if (InputManager.GetKeyDown((EGameBaseKey)i))
			{
				EGameBaseKey key = (EGameBaseKey)i;
				if (m_IncreaseMoney.Update(key))
				{
					CEventManager.QueueEvent(new CCheatEvent(CCheatEvent.ECheatType.IncreaseMoney));
				}
				if (m_IncreaseShopLevel.Update(key))
				{
					CEventManager.QueueEvent(new CCheatEvent(CCheatEvent.ECheatType.IncreaseShopLevel));
				}
				if (m_OpenMenu.Update(key))
				{
					SetMenuOpen(!m_MenuOpen);
				}
			}
		}
	}
}
