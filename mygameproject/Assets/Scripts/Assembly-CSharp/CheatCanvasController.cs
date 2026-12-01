using System;
using System.Collections.Generic;
using GA;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CheatCanvasController : MonoBehaviour
{
	private class ItemDef
	{
		public Func<string> value;

		public Func<bool> toggleState;

		public Action action;

		public Action reverseAction;
	}

	private struct AchDef
	{
		public string id;

		public string label;

		public Func<string> progress;
	}

	private class AchRow
	{
		public int idx;

		public GameObject go;

		public TextMeshProUGUI name;

		public TextMeshProUGUI value;
	}

	[HideInInspector]
	public GameObject canvasPrefab;

	private static readonly Color TabNormal = new Color(0.22f, 0.22f, 0.25f, 1f);

	private static readonly Color TabSelect = new Color(0.18f, 0.55f, 0.72f, 1f);

	private static readonly Color ToggleOn = new Color(0.4f, 0.85f, 0.4f, 1f);

	private static readonly Color ToggleOff = new Color(0.55f, 0.55f, 0.55f, 1f);

	private static readonly Color AchLocked = new Color(1f, 0.5f, 0.2f, 1f);

	private static readonly Color AchDone = new Color(0.4f, 0.8f, 0.4f, 1f);

	private static readonly Color AchDim = new Color(0.5f, 0.5f, 0.5f, 1f);

	private static readonly Color RowDark = new Color(0.13f, 0.13f, 0.16f, 0.95f);

	private static readonly Color RowLight = new Color(0.2f, 0.2f, 0.24f, 0.95f);

	private static readonly Color HoverCol = new Color(1f, 0.75f, 0.2f, 1f);

	private static readonly Color PressCol = new Color(1f, 0.45f, 0f, 1f);

	private GameObject m_Root;

	private Transform m_Tabs;

	private Transform m_Items;

	private Transform m_Ach;

	private ScrollRect m_AchScroll;

	private GameObject m_RowTemplate;

	private Dictionary<string, ItemDef> m_Defs;

	private AchDef[] m_Achievements;

	private readonly List<GameObject> m_Sections = new List<GameObject>();

	private readonly List<GameObject> m_ItemRows = new List<GameObject>();

	private readonly List<GameObject> m_TabGOs = new List<GameObject>();

	private readonly List<AchRow> m_AchRows = new List<AchRow>();

	private GameObject m_AchSeparator;

	private bool[] m_WasUnlocked;

	private int m_Section;

	private int m_Hover;

	private int m_PressRow = -1;

	private float m_PressUntil;

	private readonly List<GameObject> m_ActiveRows = new List<GameObject>();

	private readonly List<(TextMeshProUGUI name, Func<bool> state)> m_ToggleWatchers = new List<(TextMeshProUGUI, Func<bool>)>();

	private static readonly float[] SellMults = new float[5] { 1f, 2f, 5f, 10f, 100f };

	private static readonly float[] SpeedMults = new float[5] { 1f, 2f, 3f, 5f, 10f };

	private static readonly float[] SpawnMults = new float[4] { 1f, 2f, 5f, 10f };

	private static readonly float[] CustMoneyMults = new float[5] { 1f, 2f, 5f, 10f, 100f };

	private static readonly float[] PadVolumeSteps = new float[14]
	{
		0f, 0.05f, 0.1f, 0.15f, 0.2f, 0.25f, 0.3f, 0.4f, 0.5f, 0.6f,
		0.7f, 0.8f, 0.9f, 1f
	};

	private int m_PadSoundIndex;

	private int m_PadVolumeIndex;

	private const float AchRowHeight = 36f;

	private const float AchRowFont = 14f;

	private const float AchSepHeight = 48f;

	private const float AchSepFont = 16f;

	public static bool IsOpen { get; private set; }

	private static List<HapticDataSet.Entry> PadEvents
	{
		get
		{
			HapticDataSet hapticData = PlatformManager.Instance.HapticData;
			if (!(hapticData != null))
			{
				return new List<HapticDataSet.Entry>();
			}
			return hapticData.Entries;
		}
	}

	public void Toggle()
	{
		if (m_Root == null)
		{
			BuildUI();
		}
		bool flag = !m_Root.activeSelf;
		m_Root.SetActive(flag);
		IsOpen = flag;
		if (flag)
		{
			Refresh();
		}
	}

	private void LateUpdate()
	{
		if (m_Root == null || !m_Root.activeSelf)
		{
			return;
		}
		for (int i = 0; i < m_ToggleWatchers.Count; i++)
		{
			(TextMeshProUGUI, Func<bool>) tuple = m_ToggleWatchers[i];
			if (!(tuple.Item1 == null))
			{
				tuple.Item1.color = (SafeCall(tuple.Item2, fallback: false) ? ToggleOn : ToggleOff);
			}
		}
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnAchUnlocked(string id)
	{
		if (m_Root != null && m_Root.activeSelf)
		{
			UpdateAchievementRows();
		}
	}

	private void Refresh()
	{
		if (m_AchRows.Count == 0)
		{
			UpdateAchievementRows();
		}
		else
		{
			UpdateAchProgress();
			UpdateAchievementRows();
		}
		foreach (GameObject itemRow in m_ItemRows)
		{
			if (m_Defs.TryGetValue(CleanName(itemRow.name), out var value))
			{
				PaintRow(itemRow, value);
			}
		}
	}

	private void BuildUI()
	{
		GameObject gameObject = GameObject.Find("CheatUI_Root");
		if (gameObject != null)
		{
			m_Root = gameObject;
		}
		else
		{
			if (canvasPrefab == null)
			{
				canvasPrefab = Resources.Load<GameObject>("CheatUI_Root");
			}
			if (canvasPrefab == null)
			{
				Debug.LogError("[cheats] CheatUI_Root prefab not found in Resources.");
				return;
			}
			m_Root = UnityEngine.Object.Instantiate(canvasPrefab);
			m_Root.name = "CheatUI_Root";
			RipFixUtil.DontDestroyOnLoadSafe(m_Root);
		}
		Transform parent = m_Root.transform;
		m_Tabs = FindDeep(parent, "Tabs") ?? FindDeep(parent, "TabsContainer");
		m_Items = FindDeep(FindDeep(parent, "ItemsScroll"), "Content");
		Transform transform = FindDeep(parent, "AchScroll");
		m_Ach = FindDeep(transform, "Content");
		if (transform != null)
		{
			m_AchScroll = transform.GetComponent<ScrollRect>();
		}
		Transform transform2 = FindDeep(parent, "RowTemplate");
		if (transform2 != null)
		{
			m_RowTemplate = transform2.gameObject;
			m_RowTemplate.SetActive(value: false);
		}
		BuildDefs();
		BuildAchievements();
		DiscoverSections();
		WireAllRows();
		WireTabs();
		m_Root.SetActive(value: false);
	}

	private void DiscoverSections()
	{
		m_Sections.Clear();
		if (m_Items == null)
		{
			return;
		}
		for (int i = 0; i < m_Items.childCount; i++)
		{
			Transform child = m_Items.GetChild(i);
			if (!(child.name.Trim() == "RowTemplate"))
			{
				m_Sections.Add(child.gameObject);
			}
		}
	}

	private void WireAllRows()
	{
		foreach (GameObject section in m_Sections)
		{
			for (int i = 0; i < section.transform.childCount; i++)
			{
				WireRow(section.transform.GetChild(i).gameObject);
			}
		}
	}

	private void WireRow(GameObject row)
	{
		string text = CleanName(row.name);
		if (!m_Defs.TryGetValue(text, out var value))
		{
			Debug.LogWarning("[cheats] no behavior for '" + text + "'");
			return;
		}
		TextMeshProUGUI textMeshProUGUI = FindChildTMP(row, "Name");
		if (textMeshProUGUI != null)
		{
			textMeshProUGUI.text = text;
		}
		Button button = row.GetComponent<Button>() ?? row.GetComponentInChildren<Button>(includeInactive: true);
		if (button != null)
		{
			button.onClick.RemoveAllListeners();
			button.interactable = value.action != null;
			if (value.action != null)
			{
				ItemDef d = value;
				GameObject r = row;
				button.onClick.AddListener(() =>
				{
					d.action();
					PaintRow(r, d);
				});
			}
			Image image = row.GetComponent<Image>();
			if (image == null)
			{
				image = row.AddComponent<Image>();
				image.color = new Color(0f, 0f, 0f, 0f);
			}
			button.targetGraphic = image;
			image.raycastTarget = true;
		}
		PaintRow(row, value);
		if (value.toggleState != null)
		{
			TextMeshProUGUI textMeshProUGUI2 = FindChildTMP(row, "Name");
			if (textMeshProUGUI2 != null)
			{
				m_ToggleWatchers.Add((textMeshProUGUI2, value.toggleState));
			}
		}
		m_ItemRows.Add(row);
	}

	private void PaintRow(GameObject row, ItemDef def)
	{
		TextMeshProUGUI textMeshProUGUI = FindChildTMP(row, "Value");
		if (textMeshProUGUI != null)
		{
			bool flag = def.toggleState == null && def.value != null;
			textMeshProUGUI.gameObject.SetActive(flag);
			if (flag)
			{
				textMeshProUGUI.text = SafeCall(def.value, "");
			}
		}
		if (def.toggleState != null)
		{
			TextMeshProUGUI textMeshProUGUI2 = FindChildTMP(row, "Name");
			if (textMeshProUGUI2 != null)
			{
				textMeshProUGUI2.color = (SafeCall(def.toggleState, fallback: false) ? ToggleOn : ToggleOff);
			}
		}
	}

	private static string CleanName(string name)
	{
		string text = name.Trim();
		if (!text.StartsWith("Row_"))
		{
			return text;
		}
		return text.Substring(4).Trim();
	}

	private static TextMeshProUGUI FindChildTMP(GameObject go, string childName)
	{
		Transform transform = FindDeep(go.transform, childName);
		if (!(transform != null))
		{
			return null;
		}
		return transform.GetComponent<TextMeshProUGUI>();
	}

	private static Transform FindDeep(Transform parent, string name)
	{
		if (parent == null)
		{
			return null;
		}
		name = ((name != null) ? name.Trim() : "");
		return FindDeepInternal(parent, name);
	}

	private static Transform FindDeepInternal(Transform parent, string trimmedName)
	{
		if (parent.name.Trim() == trimmedName)
		{
			return parent;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform transform = FindDeepInternal(parent.GetChild(i), trimmedName);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	private GameObject SpawnRow(Transform parent, string nameStr, string valueStr, float height, float fontSize, bool centerName = false)
	{
		if (m_RowTemplate == null)
		{
			return null;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(m_RowTemplate, parent, worldPositionStays: false);
		gameObject.SetActive(value: true);
		gameObject.name = "Row_" + nameStr;
		LayoutElement obj = gameObject.GetComponent<LayoutElement>() ?? gameObject.AddComponent<LayoutElement>();
		float minHeight = (obj.preferredHeight = height);
		obj.minHeight = minHeight;
		RectTransform component = gameObject.GetComponent<RectTransform>();
		if (component != null)
		{
			component.sizeDelta = new Vector2(component.sizeDelta.x, height);
		}
		TextMeshProUGUI textMeshProUGUI = FindChildTMP(gameObject, "Name");
		TextMeshProUGUI textMeshProUGUI2 = FindChildTMP(gameObject, "Value");
		if (textMeshProUGUI != null)
		{
			textMeshProUGUI.text = nameStr ?? "";
			textMeshProUGUI.fontSize = fontSize;
			textMeshProUGUI.alignment = (centerName ? TextAlignmentOptions.Center : TextAlignmentOptions.MidlineLeft);
			textMeshProUGUI.enableWordWrapping = false;
			textMeshProUGUI.overflowMode = TextOverflowModes.Ellipsis;
			RectTransform rectTransform = textMeshProUGUI.rectTransform;
			if (string.IsNullOrEmpty(valueStr))
			{
				rectTransform.anchorMin = Vector2.zero;
				rectTransform.anchorMax = Vector2.one;
				rectTransform.offsetMin = new Vector2(8f, 0f);
				rectTransform.offsetMax = new Vector2(-8f, 0f);
			}
			else
			{
				rectTransform.anchorMin = new Vector2(0f, 0f);
				rectTransform.anchorMax = new Vector2(0.7f, 1f);
				rectTransform.offsetMin = new Vector2(8f, 0f);
				rectTransform.offsetMax = new Vector2(-4f, 0f);
			}
		}
		if (textMeshProUGUI2 != null)
		{
			if (string.IsNullOrEmpty(valueStr))
			{
				textMeshProUGUI2.gameObject.SetActive(value: false);
			}
			else
			{
				textMeshProUGUI2.gameObject.SetActive(value: true);
				textMeshProUGUI2.text = valueStr;
				textMeshProUGUI2.fontSize = fontSize;
				textMeshProUGUI2.alignment = TextAlignmentOptions.MidlineRight;
				textMeshProUGUI2.enableWordWrapping = false;
				textMeshProUGUI2.overflowMode = TextOverflowModes.Ellipsis;
				RectTransform rectTransform2 = textMeshProUGUI2.rectTransform;
				rectTransform2.anchorMin = new Vector2(0.7f, 0f);
				rectTransform2.anchorMax = Vector2.one;
				rectTransform2.offsetMin = Vector2.zero;
				rectTransform2.offsetMax = new Vector2(-8f, 0f);
			}
		}
		Button component2 = gameObject.GetComponent<Button>();
		if (component2 != null)
		{
			component2.onClick.RemoveAllListeners();
			component2.interactable = false;
		}
		return gameObject;
	}

	private static float PadEventVolume(HapticDataSet.Entry entry)
	{
		if (PlatformManager.GetPlatform() != EPlatform.PS4)
		{
			return entry.speaker.ps5Volume;
		}
		return entry.speaker.ps4Volume;
	}

	private void ApplyVibrationStrengthCheat()
	{
		if (m_PadVolumeIndex != 0)
		{
			_ = PadVolumeSteps[m_PadVolumeIndex];
		}
	}

	private void BuildDefs()
	{
		m_Defs = new Dictionary<string, ItemDef>(StringComparer.OrdinalIgnoreCase);
		Toggle("Force Foil", () => CheatState.ForceFoil, (bool v) =>
		{
			CheatState.ForceFoil = v;
		});
		Toggle("Force FullArt", () => CheatState.ForceFullArt, (bool v) =>
		{
			CheatState.ForceFullArt = v;
		});
		Toggle("Force Ghost Destiny", () => CheatState.ForceGhostDestiny, (bool v) =>
		{
			CheatState.ForceGhostDestiny = v;
		});
		IntCycle("Forced Grade", 0, 11, () => CheatState.ForcedCardGrade, (int v) =>
		{
			CheatState.ForcedCardGrade = v;
		}, (int v) => (v != 0) ? v.ToString() : "off");
		Mult("Sell Price", SellMults, () => CheatState.SellPriceMultiplier, (float v) =>
		{
			CheatState.SellPriceMultiplier = v;
		});
		Act("Add coins", () => "+9999", () =>
		{
			CEventManager.QueueEvent(new CEventPlayer_AddCoin(9999f));
		});
		Act("Add sho level_1", () => "Lv " + (CPlayerData.m_ShopLevel + 1), () =>
		{
			CEventManager.QueueEvent(new CEventPlayer_AddShopExp(CPlayerData.GetExpRequiredToLevelUp()));
		});
		Act("Add sho level_5", () => "Lv " + (CPlayerData.m_ShopLevel + 1), () =>
		{
			for (int i = 0; i < 5; i++)
			{
				CEventManager.QueueEvent(new CEventPlayer_AddShopExp(CPlayerData.GetExpRequiredToLevelUp()));
			}
		});
		Mult("Game Speed", SpeedMults, () => CheatState.GameSpeed, (float v) =>
		{
			CheatState.GameSpeed = v;
		});
		Mult("Customer Spawn", SpawnMults, () => CheatState.CustomerSpawnMultiplier, (float v) =>
		{
			CheatState.CustomerSpawnMultiplier = v;
		});
		Mult("Customer Money", CustMoneyMults, () => CheatState.CustomerMoneyMultiplier, (float v) =>
		{
			CheatState.CustomerMoneyMultiplier = v;
		});
		Toggle("Force Smelly", () => CheatState.ForceSmelly, (bool v) =>
		{
			CheatState.ForceSmelly = v;
		});
		Toggle("Exact Change", () => CheatState.ExactChange, (bool v) =>
		{
			CheatState.ExactChange = v;
		});
		Toggle("Instant Grading", () => CheatState.InstantGrading, (bool v) =>
		{
			CheatState.InstantGrading = v;
		});
		Toggle("Instant Checkout", () => CheatState.InstantCheckout, (bool v) =>
		{
			CheatState.InstantCheckout = v;
		});
		Act("Hire ALL Workers", () => WorkersHired() + "/8", () =>
		{
			List<bool> isWorkerHired = CPlayerData.m_IsWorkerHired;
			if (isWorkerHired != null)
			{
				for (int i = 0; i < Mathf.Min(8, isWorkerHired.Count); i++)
				{
					isWorkerHired[i] = true;
				}
			}
			try
			{
				AchievementManager.OnStaffHired(8);
			}
			catch
			{
			}
		});
		Act("Unlock Room", () => CPlayerData.m_UnlockRoomCount.ToString(), () =>
		{
			CPlayerData.m_UnlockRoomCount++;
			try
			{
				AchievementManager.OnUnlockShopExpansion(CPlayerData.m_UnlockRoomCount);
			}
			catch
			{
			}
		});
		Act("Skip Day", () => "Day " + (CPlayerData.m_CurrentDay + 1), () =>
		{
			try
			{
				LightManager.GoNextDay();
			}
			catch
			{
			}
		});
		IntCycle("Pad Event", 0, Mathf.Max(PadEvents.Count, 1), () => m_PadSoundIndex, (int v) =>
		{
			m_PadSoundIndex = v;
		}, (int v) => (v >= PadEvents.Count) ? "-" : $"{PadEvents[v].eventName} ({PadEventVolume(PadEvents[v]):0.##})");
		IntCycle("Pad Volume", 0, PadVolumeSteps.Length, () => m_PadVolumeIndex, (int v) =>
		{
			m_PadVolumeIndex = v;
			ApplyVibrationStrengthCheat();
		}, (int v) => (v != 0) ? PadVolumeSteps[v].ToString("0.##") : "prod");
		Act("Play Pad Event", null, () =>
		{
			if (m_PadSoundIndex >= PadEvents.Count)
			{
				return;
			}
			string eventName = PadEvents[m_PadSoundIndex].eventName;
			if (m_PadVolumeIndex != 0)
			{
				_ = PadVolumeSteps[m_PadVolumeIndex];
			}
			try
			{
				PlatformManager.Instance.StopControllerFeedback(null);
			}
			catch
			{
			}
			try
			{
				PlatformManager.Instance.PlayControllerSound(eventName);
			}
			catch
			{
			}
			try
			{
				PlatformManager.Instance.PlayVibration(eventName);
			}
			catch
			{
			}
		});
		Act("Stop Pad Event", null, () =>
		{
			try
			{
				PlatformManager.Instance.StopControllerFeedback(null);
			}
			catch
			{
			}
		});
		Act("Give ALL Cards", null, () =>
		{
			try
			{
				UnityEngine.Object.FindObjectOfType<CheatManager>().GiveAllCards();
			}
			catch
			{
			}
		});
		Act("Skip Tutorial", () => "Step " + CPlayerData.m_TutorialIndex, () =>
		{
			CPlayerData.m_TutorialIndex = 999;
		});
		Act("Add Fame", () => SafeCall(() => CPlayerData.m_FamePoint.ToString(), "?"), () =>
		{
			try
			{
				CEventManager.QueueEvent(new CEventPlayer_AddFame(9999));
			}
			catch
			{
			}
		});
	}

	private void Toggle(string name, Func<bool> get, Action<bool> set)
	{
		m_Defs[name] = new ItemDef
		{
			toggleState = get,
			action = () =>
			{
				set(!get());
			}
		};
	}

	private void Act(string name, Func<string> value, Action action)
	{
		m_Defs[name] = new ItemDef
		{
			value = value,
			action = action
		};
	}

	private void Mult(string name, float[] values, Func<float> get, Action<float> set)
	{
		m_Defs[name] = new ItemDef
		{
			value = () => "x" + get().ToString("0.#"),
			action = () =>
			{
				set(values[(Array.IndexOf(values, get()) + 1) % values.Length]);
			},
			reverseAction = () =>
			{
				set(values[(Array.IndexOf(values, get()) - 1 + values.Length) % values.Length]);
			}
		};
	}

	private void IntCycle(string name, int min, int maxEx, Func<int> get, Action<int> set, Func<int, string> fmt)
	{
		int range = maxEx - min;
		m_Defs[name] = new ItemDef
		{
			value = () => fmt(get()),
			action = () =>
			{
				set((get() - min + 1) % range + min);
			},
			reverseAction = () =>
			{
				set((get() - min - 1 + range) % range + min);
			}
		};
	}

	private void WireTabs()
	{
		m_TabGOs.Clear();
		if (m_Tabs == null)
		{
			return;
		}
		for (int i = 0; i < m_Sections.Count; i++)
		{
			int idx = i;
			string text = NormalizeTabName(m_Sections[i].name);
			Transform transform = null;
			for (int j = 0; j < m_Tabs.childCount; j++)
			{
				if (NormalizeTabName(m_Tabs.GetChild(j).name) == text)
				{
					transform = m_Tabs.GetChild(j);
					break;
				}
			}
			if (transform == null)
			{
				continue;
			}
			Button component = transform.GetComponent<Button>();
			if (component != null)
			{
				component.onClick.RemoveAllListeners();
				component.interactable = true;
				component.onClick.AddListener(() =>
				{
					SelectSection(idx);
				});
			}
			m_TabGOs.Add(transform.gameObject);
		}
		if (m_Section >= m_Sections.Count)
		{
			m_Section = 0;
		}
		SelectSection(m_Section);
	}

	private static string NormalizeTabName(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		s = s.Trim();
		if (s.StartsWith("Tab_"))
		{
			s = s.Substring(4).Trim();
		}
		if (s.StartsWith("Row_"))
		{
			s = s.Substring(4).Trim();
		}
		return s.ToLowerInvariant();
	}

	private void SelectSection(int index)
	{
		m_Section = index;
		for (int i = 0; i < m_Sections.Count; i++)
		{
			m_Sections[i].SetActive(i == index);
		}
		CacheActiveRows();
		RefreshHover();
		for (int j = 0; j < m_TabGOs.Count; j++)
		{
			Button component = m_TabGOs[j].GetComponent<Button>();
			if (component != null)
			{
				ColorBlock colors = component.colors;
				colors.normalColor = ((j == index) ? TabSelect : TabNormal);
				component.colors = colors;
			}
			Image component2 = m_TabGOs[j].GetComponent<Image>();
			if (component2 != null)
			{
				component2.color = ((j == index) ? TabSelect : TabNormal);
			}
		}
	}

	private void BuildAchievements()
	{
		m_Achievements = new AchDef[45]
		{
			Ach("ACH_ShopLevel1", "Shop Lv 1", () => CPlayerData.m_ShopLevel + 1 + "/5"),
			Ach("ACH_ShopLevel2", "Shop Lv 2", () => CPlayerData.m_ShopLevel + 1 + "/20"),
			Ach("ACH_ShopLevel3", "Shop Lv 3", () => CPlayerData.m_ShopLevel + 1 + "/50"),
			Ach("ACH_ShopLevel4", "Shop Lv 4", () => CPlayerData.m_ShopLevel + 1 + "/100"),
			Ach("ACH_OpenPack1", "Open Pack 1", () => CPlayerData.m_GameReportDataCollectPermanent.cardPackOpened + "/100"),
			Ach("ACH_OpenPack2", "Open Pack 2", () => CPlayerData.m_GameReportDataCollectPermanent.cardPackOpened + "/1000"),
			Ach("ACH_OpenPack3", "Open Pack 3", () => CPlayerData.m_GameReportDataCollectPermanent.cardPackOpened + "/10000"),
			Ach("ACH_CustomerPlay1", "Cust Play 1", () => CPlayerData.m_GameReportDataCollectPermanent.customerPlayed + "/100"),
			Ach("ACH_CustomerPlay2", "Cust Play 2", () => CPlayerData.m_GameReportDataCollectPermanent.customerPlayed + "/1500"),
			Ach("ACH_CustomerPlay3", "Cust Play 3", () => CPlayerData.m_GameReportDataCollectPermanent.customerPlayed + "/5000"),
			Ach("ACH_Checkout", "Checkout", () => CPlayerData.m_GameReportDataCollectPermanent.manualCheckoutCount + "/1000"),
			Ach("ACH_SellCard1", "Sell Card 1", () => "sold:" + CPlayerData.m_GameReportDataCollectPermanent.cardAmountSold + " >=200"),
			Ach("ACH_SellCard2", "Sell Card 2", () => "sold:" + CPlayerData.m_GameReportDataCollectPermanent.cardAmountSold + " >=5k"),
			Ach("ACH_SellCard3", "Sell Card 3", () => "sold:" + CPlayerData.m_GameReportDataCollectPermanent.cardAmountSold + " >=10k"),
			Ach("ACH_Profit1", "Profit 1", () => "day>=1000"),
			Ach("ACH_Profit2", "Profit 2", () => "day>=10000"),
			Ach("ACH_Profit3", "Profit 3", () => "day>=30000"),
			Ach("ACH_CardCollector1", "Cards 1", () => CPlayerData.GetTotalCardCollectedAmount() + "/100"),
			Ach("ACH_CardCollector2", "Cards 2", () => CPlayerData.GetTotalCardCollectedAmount() + "/500"),
			Ach("ACH_CardCollector3", "Cards 3", () => CPlayerData.GetTotalCardCollectedAmount() + "/1500"),
			Ach("ACH_CardCollector4", "Cards 4", () => CPlayerData.GetTotalCardCollectedAmount() + "/2500"),
			Ach("ACH_Worker1", "Worker 1", () => WorkersHired() + "/1"),
			Ach("ACH_Worker2", "Worker 2", () => WorkersHired() + "/4"),
			Ach("ACH_Worker3", "Worker 3", () => WorkersHired() + "/8"),
			Ach("ACH_ShopExpansion1", "Expand 1", () => CPlayerData.m_UnlockRoomCount + "/4"),
			Ach("ACH_ShopExpansion2", "Expand 2", () => CPlayerData.m_UnlockRoomCount + "/10"),
			Ach("ACH_ShopExpansion3", "Expand 3", () => CPlayerData.m_UnlockRoomCount + "/20"),
			Ach("ACH_SmellyClean1", "Smelly 1", () => CPlayerData.m_GameReportDataCollectPermanent.smellyCustomerCleaned + "/20"),
			Ach("ACH_SmellyClean2", "Smelly 2", () => CPlayerData.m_GameReportDataCollectPermanent.smellyCustomerCleaned + "/200"),
			Ach("ACH_GradingGem1", "Gem 1", () => CPlayerData.m_GameReportDataCollectPermanent.gemMintCardObtained + "/10"),
			Ach("ACH_GradingGem2", "Gem 2", () => CPlayerData.m_GameReportDataCollectPermanent.gemMintCardObtained + "/100"),
			Ach("ACH_GradingGem3", "Gem 3", () => CPlayerData.m_GameReportDataCollectPermanent.gemMintCardObtained + "/500"),
			Ach("ACH_GradingGold", "Grading Gold", () => "graded >=100k"),
			Ach("ACH_GradingCollector", "Grade Collect", () => "1-10 set"),
			Ach("ACH_FullArtFoil", "FullArt Foil", () => "get 1"),
			Ach("ACH_GhostFoil", "Ghost Foil", () => "get 1"),
			Ach("ACH_UnlockBasicCardBox", "Unlock Basic", () => ""),
			Ach("ACH_UnlockRareCardPack", "Unlock Rare", () => ""),
			Ach("ACH_UnlockEpicCardPack", "Unlock Epic", () => ""),
			Ach("ACH_UnlockLegendCardPack", "Unlock Legend", () => ""),
			Ach("ACH_UnlockDestinyBasicPack", "Unlock D.Basic", () => ""),
			Ach("ACH_UnlockDestinyRarePack", "Unlock D.Rare", () => ""),
			Ach("ACH_UnlockDestinyEpicPack", "Unlock D.Epic", () => ""),
			Ach("ACH_UnlockDestinyLegendPack", "Unlock D.Legend", () => ""),
			Ach("ACH_UnlockShopLotB", "Unlock Shop B", () => "")
		};
	}

	private static AchDef Ach(string id, string label, Func<string> progress)
	{
		return new AchDef
		{
			id = id,
			label = label,
			progress = () => SafeCall(progress, "?")
		};
	}

	private void BuildAchRowsOnce()
	{
		if (m_AchRows.Count > 0)
		{
			return;
		}
		if (m_Ach != null)
		{
			for (int num = m_Ach.childCount - 1; num >= 0; num--)
			{
				UnityEngine.Object.Destroy(m_Ach.GetChild(num).gameObject);
			}
		}
		for (int i = 0; i < m_Achievements.Length; i++)
		{
			AchDef achDef = m_Achievements[i];
			string text = achDef.progress();
			GameObject gameObject = SpawnRow(m_Ach, achDef.label, string.IsNullOrEmpty(text) ? null : text, 36f, 14f);
			Image obj = gameObject.GetComponent<Image>() ?? gameObject.AddComponent<Image>();
			obj.color = (((i & 1) == 0) ? RowDark : RowLight);
			obj.raycastTarget = false;
			m_AchRows.Add(new AchRow
			{
				idx = i,
				go = gameObject,
				name = FindChildTMP(gameObject, "Name"),
				value = FindChildTMP(gameObject, "Value")
			});
		}
		m_AchSeparator = SpawnRow(m_Ach, "UNLOCKED", null, 48f, 16f, centerName: true);
		Image component = m_AchSeparator.GetComponent<Image>();
		if (component != null)
		{
			component.color = new Color(0f, 0f, 0f, 0f);
		}
		TextMeshProUGUI textMeshProUGUI = FindChildTMP(m_AchSeparator, "Name");
		if (textMeshProUGUI != null)
		{
			textMeshProUGUI.color = AchDone;
			textMeshProUGUI.fontStyle = FontStyles.Bold;
			textMeshProUGUI.characterSpacing = 6f;
		}
	}

	private void UpdateAchievementRows()
	{
		if (m_AchRows.Count == 0)
		{
			BuildAchRowsOnce();
			m_WasUnlocked = new bool[m_Achievements.Length];
		}
		bool flag = false;
		foreach (AchRow achRow in m_AchRows)
		{
			AchDef achDef = m_Achievements[achRow.idx];
			bool flag2 = IsUnlocked(achDef.id);
			if (flag2 != m_WasUnlocked[achRow.idx])
			{
				flag = true;
				m_WasUnlocked[achRow.idx] = flag2;
				if (achRow.name != null)
				{
					achRow.name.text = achDef.label;
					achRow.name.color = (flag2 ? AchDim : Color.white);
				}
				if (achRow.value != null)
				{
					achRow.value.color = (flag2 ? AchDone : AchLocked);
					achRow.value.gameObject.SetActive(!flag2);
				}
			}
			if (achRow.value != null && !flag2)
			{
				string text = achDef.progress();
				if (achRow.value.text != text)
				{
					achRow.value.text = text;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		int num = 0;
		foreach (AchRow achRow2 in m_AchRows)
		{
			if (!m_WasUnlocked[achRow2.idx])
			{
				achRow2.go.transform.SetSiblingIndex(num++);
			}
		}
		if (m_AchSeparator != null)
		{
			m_AchSeparator.transform.SetSiblingIndex(num++);
		}
		foreach (AchRow achRow3 in m_AchRows)
		{
			if (m_WasUnlocked[achRow3.idx])
			{
				achRow3.go.transform.SetSiblingIndex(num++);
			}
		}
	}

	private void UpdateAchProgress()
	{
		foreach (AchRow achRow in m_AchRows)
		{
			if (!(achRow.value == null))
			{
				string text = m_Achievements[achRow.idx].progress();
				if (achRow.value.text != text)
				{
					achRow.value.text = text;
				}
			}
		}
	}

	private static bool IsUnlocked(string id)
	{
		try
		{
			if (AchievementManager.m_Instance == null)
			{
				return false;
			}
			int num = AchievementManager.m_Instance.m_AchievementSringList.IndexOf(id);
			return num >= 0 && num < CPlayerData.m_IsAchievementUnlocked.Count && CPlayerData.m_IsAchievementUnlocked[num];
		}
		catch
		{
			return false;
		}
	}

	private void Update()
	{
		if (m_Root == null || !m_Root.activeSelf)
		{
			return;
		}
		if (m_PressRow >= 0 && Time.unscaledTime >= m_PressUntil)
		{
			m_PressRow = -1;
			RefreshHover();
		}
		if (m_AchScroll != null && Gamepad.current != null)
		{
			float y = Gamepad.current.rightStick.ReadValue().y;
			if (Mathf.Abs(y) > 0.15f)
			{
				m_AchScroll.verticalNormalizedPosition = Mathf.Clamp01(m_AchScroll.verticalNormalizedPosition + y * Time.unscaledDeltaTime * 2f);
			}
		}
		if (!CSingleton<InputManager>.InstanceExist())
		{
			return;
		}
		if (InputManager.GetKeyDown(EGameBaseKey.JStick_L1))
		{
			SelectSection((m_Section - 1 + m_Sections.Count) % m_Sections.Count);
		}
		else if (InputManager.GetKeyDown(EGameBaseKey.JStick_R1))
		{
			SelectSection((m_Section + 1) % m_Sections.Count);
		}
		if (InputManager.GetKeyDown(EGameBaseKey.JStick_DPad_Up))
		{
			MoveHover(-1);
		}
		else if (InputManager.GetKeyDown(EGameBaseKey.JStick_DPad_Down))
		{
			MoveHover(1);
		}
		if (InputManager.GetKeyDown(EGameBaseKey.JStick_DPad_L))
		{
			InvokeHoveredDir(-1);
		}
		else if (InputManager.GetKeyDown(EGameBaseKey.JStick_DPad_R))
		{
			InvokeHoveredDir(1);
		}
		if (InputManager.GetKeyDown(EGameBaseKey.JStick_Confirm))
		{
			ClickHovered();
		}
		if (InputManager.GetKeyDown(EGameBaseKey.JStick_Cancel))
		{
			CheatManager cheatManager = UnityEngine.Object.FindObjectOfType<CheatManager>();
			if (cheatManager != null)
			{
				cheatManager.CloseMenu();
			}
			else
			{
				Toggle();
			}
		}
	}

	private void CacheActiveRows()
	{
		m_ActiveRows.Clear();
		if (m_Section < 0 || m_Section >= m_Sections.Count)
		{
			return;
		}
		Transform transform = m_Sections[m_Section].transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			GameObject gameObject = transform.GetChild(i).gameObject;
			if (gameObject.activeSelf)
			{
				m_ActiveRows.Add(gameObject);
			}
		}
		m_Hover = 0;
	}

	private void MoveHover(int dir)
	{
		int count = m_ActiveRows.Count;
		if (count != 0)
		{
			m_Hover = (m_Hover + dir + count) % count;
			RefreshHover();
		}
	}

	private void RefreshHover()
	{
		for (int i = 0; i < m_ActiveRows.Count; i++)
		{
			Image component = m_ActiveRows[i].GetComponent<Image>();
			if (!(component == null))
			{
				component.color = ((i == m_PressRow) ? PressCol : ((i == m_Hover) ? HoverCol : (((i & 1) == 0) ? RowDark : RowLight)));
				RectTransform component2 = m_ActiveRows[i].GetComponent<RectTransform>();
				if (component2 != null)
				{
					component2.localScale = ((i == m_Hover || i == m_PressRow) ? new Vector3(1.02f, 1.06f, 1f) : Vector3.one);
				}
			}
		}
	}

	private void InvokeHoveredDir(int dir)
	{
		if (m_Hover < 0 || m_Hover >= m_ActiveRows.Count)
		{
			return;
		}
		GameObject gameObject = m_ActiveRows[m_Hover];
		if (m_Defs.TryGetValue(CleanName(gameObject.name), out var value))
		{
			if (dir < 0 && value.reverseAction != null)
			{
				value.reverseAction();
			}
			else if (value.action != null)
			{
				value.action();
			}
			PaintRow(gameObject, value);
			FlashPress();
		}
	}

	private void ClickHovered()
	{
		if (m_Hover >= 0 && m_Hover < m_ActiveRows.Count)
		{
			GameObject gameObject = m_ActiveRows[m_Hover];
			Button button = gameObject.GetComponent<Button>() ?? gameObject.GetComponentInChildren<Button>(includeInactive: true);
			if (!(button == null) && button.interactable)
			{
				button.onClick.Invoke();
				FlashPress();
			}
		}
	}

	private void FlashPress()
	{
		m_PressRow = m_Hover;
		m_PressUntil = Time.unscaledTime + 0.12f;
		RefreshHover();
	}

	private static int WorkersHired()
	{
		List<bool> isWorkerHired = CPlayerData.m_IsWorkerHired;
		if (isWorkerHired == null)
		{
			return 0;
		}
		int num = 0;
		int num2 = Mathf.Min(8, isWorkerHired.Count);
		for (int i = 0; i < num2; i++)
		{
			if (isWorkerHired[i])
			{
				num++;
			}
		}
		return num;
	}

	private static T SafeCall<T>(Func<T> fn, T fallback)
	{
		try
		{
			return fn();
		}
		catch
		{
			return fallback;
		}
	}
}
