using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using GA.AnimationInstancing;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PerformanceOverlay : MonoBehaviour
{
	private enum DisableMode
	{
		RenderersInChildren = 0,
		SetActive = 1,
		PhysicsOff = 2,
		RigidbodiesKinematic = 3,
		CollidersOff = 4
	}

	private class Toggle
	{
		private struct RendererEntry
		{
			public Renderer Renderer;

			public bool PrevEnabled;
		}

		private struct TmpEntry
		{
			public TMP_Text Text;

			public bool PrevEnabled;
		}

		private struct ActiveEntry
		{
			public GameObject Go;

			public bool PrevActive;
		}

		private struct RbEntry
		{
			public Rigidbody Rb;

			public bool PrevKinematic;
		}

		private struct ColEntry
		{
			public Collider Col;

			public bool PrevEnabled;
		}

		public string Name;

		public Func<List<GameObject>> GetRoots;

		public DisableMode Mode;

		public bool IsDisabled;

		public int CachedCount = -1;

		public Action CustomApply;

		public Action CustomRestore;

		public Func<int> CustomCount;

		public Action OnCycle;

		public Func<string> CustomLabel;

		private readonly List<RendererEntry> m_RendererCache = new List<RendererEntry>();

		private readonly List<TmpEntry> m_TmpCache = new List<TmpEntry>();

		private readonly List<ActiveEntry> m_ActiveCache = new List<ActiveEntry>();

		private readonly List<RbEntry> m_RbCache = new List<RbEntry>();

		private readonly List<ColEntry> m_ColCache = new List<ColEntry>();

		public void RefreshCount()
		{
			try
			{
				if (CustomCount != null)
				{
					CachedCount = CustomCount();
				}
				else
				{
					CachedCount = (GetRoots?.Invoke())?.Count ?? 0;
				}
			}
			catch
			{
				CachedCount = 0;
			}
		}

		public void SetDisabled(bool disabled)
		{
			if (disabled != IsDisabled)
			{
				if (disabled)
				{
					Apply();
				}
				else
				{
					Restore();
				}
				IsDisabled = disabled;
			}
		}

		private void Apply()
		{
			if (CustomApply != null)
			{
				CustomApply();
				return;
			}
			m_RendererCache.Clear();
			m_TmpCache.Clear();
			m_ActiveCache.Clear();
			m_RbCache.Clear();
			m_ColCache.Clear();
			List<GameObject> list = GetRoots?.Invoke();
			if (list == null)
			{
				return;
			}
			foreach (GameObject item in list)
			{
				if (item == null)
				{
					continue;
				}
				switch (Mode)
				{
				case DisableMode.SetActive:
					m_ActiveCache.Add(new ActiveEntry
					{
						Go = item,
						PrevActive = item.activeSelf
					});
					item.SetActive(value: false);
					continue;
				case DisableMode.PhysicsOff:
				{
					Rigidbody[] componentsInChildren = item.GetComponentsInChildren<Rigidbody>(includeInactive: true);
					foreach (Rigidbody rigidbody in componentsInChildren)
					{
						if (!(rigidbody == null))
						{
							m_RbCache.Add(new RbEntry
							{
								Rb = rigidbody,
								PrevKinematic = rigidbody.isKinematic
							});
							rigidbody.isKinematic = true;
						}
					}
					Collider[] componentsInChildren2 = item.GetComponentsInChildren<Collider>(includeInactive: true);
					foreach (Collider collider in componentsInChildren2)
					{
						if (!(collider == null))
						{
							m_ColCache.Add(new ColEntry
							{
								Col = collider,
								PrevEnabled = collider.enabled
							});
							collider.enabled = false;
						}
					}
					continue;
				}
				case DisableMode.RigidbodiesKinematic:
				{
					Rigidbody[] componentsInChildren = item.GetComponentsInChildren<Rigidbody>(includeInactive: true);
					foreach (Rigidbody rigidbody2 in componentsInChildren)
					{
						if (!(rigidbody2 == null))
						{
							m_RbCache.Add(new RbEntry
							{
								Rb = rigidbody2,
								PrevKinematic = rigidbody2.isKinematic
							});
							rigidbody2.isKinematic = true;
						}
					}
					continue;
				}
				case DisableMode.CollidersOff:
				{
					Collider[] componentsInChildren2 = item.GetComponentsInChildren<Collider>(includeInactive: true);
					foreach (Collider collider2 in componentsInChildren2)
					{
						if (!(collider2 == null))
						{
							m_ColCache.Add(new ColEntry
							{
								Col = collider2,
								PrevEnabled = collider2.enabled
							});
							collider2.enabled = false;
						}
					}
					continue;
				}
				}
				Renderer[] componentsInChildren3 = item.GetComponentsInChildren<Renderer>(includeInactive: true);
				foreach (Renderer renderer in componentsInChildren3)
				{
					if (!(renderer == null))
					{
						m_RendererCache.Add(new RendererEntry
						{
							Renderer = renderer,
							PrevEnabled = renderer.enabled
						});
						renderer.enabled = false;
					}
				}
				TMP_Text[] componentsInChildren4 = item.GetComponentsInChildren<TMP_Text>(includeInactive: true);
				foreach (TMP_Text tMP_Text in componentsInChildren4)
				{
					if (!(tMP_Text == null))
					{
						m_TmpCache.Add(new TmpEntry
						{
							Text = tMP_Text,
							PrevEnabled = tMP_Text.enabled
						});
						tMP_Text.enabled = false;
					}
				}
			}
		}

		private void Restore()
		{
			if (CustomRestore != null)
			{
				CustomRestore();
				return;
			}
			foreach (ActiveEntry item in m_ActiveCache)
			{
				if ((bool)item.Go)
				{
					item.Go.SetActive(item.PrevActive);
				}
			}
			foreach (RendererEntry item2 in m_RendererCache)
			{
				if ((bool)item2.Renderer)
				{
					item2.Renderer.enabled = item2.PrevEnabled;
				}
			}
			foreach (TmpEntry item3 in m_TmpCache)
			{
				if ((bool)item3.Text)
				{
					item3.Text.enabled = item3.PrevEnabled;
				}
			}
			foreach (RbEntry item4 in m_RbCache)
			{
				if ((bool)item4.Rb)
				{
					item4.Rb.isKinematic = item4.PrevKinematic;
				}
			}
			foreach (ColEntry item5 in m_ColCache)
			{
				if ((bool)item5.Col)
				{
					item5.Col.enabled = item5.PrevEnabled;
				}
			}
			m_ActiveCache.Clear();
			m_RendererCache.Clear();
			m_TmpCache.Clear();
			m_RbCache.Clear();
			m_ColCache.Clear();
		}
	}

	private const KeyCode KeyToggleOpen = KeyCode.F9;

	private const KeyCode KeyNavUp = KeyCode.UpArrow;

	private const KeyCode KeyNavDown = KeyCode.DownArrow;

	private const KeyCode KeyActivate = KeyCode.Space;

	private const KeyCode KeyClose = KeyCode.Escape;

	private const KeyCode KeyRestoreAll = KeyCode.R;

	private const KeyCode KeyRefresh = KeyCode.F5;

	private bool m_Open;

	private int m_SelectedIndex;

	private Vector2 m_ScrollPos = Vector2.zero;

	private float m_FrameTimeAvg;

	private float m_FrameTimeMax;

	private int m_FrameCount;

	private float m_FrameTimeWindow;

	private float m_DisplayedAvg;

	private float m_DisplayedMax;

	private bool m_NeedsRefresh;

	private List<Toggle> m_Toggles;

	private GUIStyle m_LabelStyle;

	private GUIStyle m_HeaderStyle;

	private GUIStyle m_SmallLabelStyle;

	private GUIStyle m_SelectedRowStyle;

	private Texture2D m_PanelBgTex;

	private Texture2D m_RowHighlightTex;

	private int m_FontSizeBase = 18;

	private int m_FontSizeHeader = 22;

	private int m_FontSizeSmall = 14;

	private static readonly string[] s_ShelfGroupPrefixes = new string[6] { "CardDisplayWall", "AutoCleanser", "PlayTable", "Poster", "VPlant", "Shelf" };

	private bool m_ShelfSubsExpanded;

	private static Transform s_ShelfParentCache;

	private bool m_SceneRootSubsExpanded;

	private static readonly HashSet<string> s_SceneRootsToSkip = new HashSet<string> { "Level_Environment_Grp", "Card3dUISpawner", "PriceTagUISpawner", "ShelfManager", "RestockManager", "CustomerManager", "WorkerManager", "UnlockRoomManager", "MoveStateBlockedAreaGrp", "FirstPersonController" };

	private static float s_SavedTimeScale = 1f;

	private static bool s_TimeFrozen = false;

	private static List<Canvas> s_BisectCanvases;

	private static int s_BisectIndex = -1;

	private static string s_BisectLastDisabledName = "";

	private static bool s_Card3dUIForceHidden = false;

	private static bool s_Card3dUIAnimDisabled = false;

	private static readonly string[] s_StreetRootNames = new string[2] { "Level_Environment_Grp", "Street" };

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Bootstrap()
	{
		if ((Application.isEditor || Debug.isDebugBuild) && UnityEngine.Object.FindObjectsByType<PerformanceOverlay>(FindObjectsSortMode.None).Length == 0)
		{
			GameObject obj = new GameObject("~PerformanceOverlay");
			RipFixUtil.DontDestroyOnLoadSafe(obj);
			obj.AddComponent<PerformanceOverlay>();
		}
	}

	private void OnEnable()
	{
		m_Toggles = BuildToggles();
	}

	private static bool PadButtonDown(Func<Gamepad, ButtonControl> pick)
	{
		Gamepad current = Gamepad.current;
		if (current == null)
		{
			return false;
		}
		return pick(current)?.wasPressedThisFrame ?? false;
	}

	private static bool PadButtonHeld(Func<Gamepad, ButtonControl> pick)
	{
		Gamepad current = Gamepad.current;
		if (current == null)
		{
			return false;
		}
		return pick(current)?.isPressed ?? false;
	}

	private void Update()
	{
		TrackFrameTime();
		HandleInput();
		if (m_NeedsRefresh)
		{
			m_NeedsRefresh = false;
			RefreshCounts();
		}
	}

	private void RefreshCounts()
	{
		if (m_Toggles == null)
		{
			return;
		}
		EnsureShelfSubToggles();
		EnsureSceneRootSubToggles();
		foreach (Toggle toggle in m_Toggles)
		{
			toggle.RefreshCount();
		}
	}

	private void EnsureShelfSubToggles()
	{
		if (m_ShelfSubsExpanded || ResolveShelfParent() == null)
		{
			return;
		}
		m_ShelfSubsExpanded = true;
		int num = m_Toggles.FindIndex((Toggle t) => t.Name == "Shop shelves (all)") + 1;
		if (num <= 0)
		{
			num = m_Toggles.Count;
		}
		for (int num2 = 0; num2 < s_ShelfGroupPrefixes.Length; num2++)
		{
			string capturedPrefix;
			string text = (capturedPrefix = s_ShelfGroupPrefixes[num2]);
			m_Toggles.Insert(num + num2, new Toggle
			{
				Name = "  ↳ " + text,
				GetRoots = () => GetShelfChildrenByPrefix(capturedPrefix),
				Mode = DisableMode.SetActive
			});
		}
	}

	private static Transform ResolveShelfParent()
	{
		if (s_ShelfParentCache != null)
		{
			return s_ShelfParentCache;
		}
		List<GameObject> list = FindFirstNamedDescendant("ShelfParentGroup");
		if (list.Count == 0)
		{
			return null;
		}
		s_ShelfParentCache = list[0].transform;
		return s_ShelfParentCache;
	}

	private static List<GameObject> GetShelfChildrenByPrefix(string prefix)
	{
		List<GameObject> list = new List<GameObject>();
		Transform transform = ResolveShelfParent();
		if (transform == null)
		{
			return list;
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (!(child == null) && ClassifyShelfChild(child.name) == prefix)
			{
				list.Add(child.gameObject);
			}
		}
		return list;
	}

	private static string ClassifyShelfChild(string name)
	{
		for (int i = 0; i < s_ShelfGroupPrefixes.Length; i++)
		{
			if (name.IndexOf(s_ShelfGroupPrefixes[i], StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return s_ShelfGroupPrefixes[i];
			}
		}
		return null;
	}

	private static bool ShouldSkipSceneRoot(GameObject root)
	{
		if (root == null)
		{
			return true;
		}
		string text = root.name;
		if (string.IsNullOrEmpty(text))
		{
			return true;
		}
		if (s_SceneRootsToSkip.Contains(text))
		{
			return true;
		}
		if (text.IndexOf("Canvas", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return false;
	}

	private void EnsureSceneRootSubToggles()
	{
		if (m_SceneRootSubsExpanded)
		{
			return;
		}
		GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
		if (rootGameObjects.Length == 0)
		{
			return;
		}
		List<(GameObject, int)> list = new List<(GameObject, int)>();
		GameObject[] array = rootGameObjects;
		foreach (GameObject gameObject in array)
		{
			if (ShouldSkipSceneRoot(gameObject))
			{
				continue;
			}
			int num = 0;
			Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				if (componentsInChildren[j] != null && componentsInChildren[j].enabled && componentsInChildren[j].gameObject.activeInHierarchy)
				{
					num++;
				}
			}
			if (num != 0)
			{
				list.Add((gameObject, num));
			}
		}
		list.Sort(((GameObject Go, int RendererCount) a, (GameObject Go, int RendererCount) b) => b.RendererCount.CompareTo(a.RendererCount));
		int count = m_Toggles.Count;
		foreach (var item in list)
		{
			var (captured, _) = item;
			m_Toggles.Insert(count++, new Toggle
			{
				Name = $"  ↳ Root: {item.Item1.name} ({item.Item2}r)",
				GetRoots = () => (!(captured != null)) ? new List<GameObject>() : new List<GameObject> { captured },
				Mode = DisableMode.SetActive
			});
		}
		m_SceneRootSubsExpanded = true;
	}

	private void TrackFrameTime()
	{
		float num = Time.unscaledDeltaTime * 1000f;
		m_FrameTimeAvg += num;
		if (num > m_FrameTimeMax)
		{
			m_FrameTimeMax = num;
		}
		m_FrameCount++;
		m_FrameTimeWindow += Time.unscaledDeltaTime;
		if (m_FrameTimeWindow >= 0.5f)
		{
			m_DisplayedAvg = m_FrameTimeAvg / (float)Mathf.Max(1, m_FrameCount);
			m_DisplayedMax = m_FrameTimeMax;
			m_FrameTimeAvg = 0f;
			m_FrameTimeMax = 0f;
			m_FrameCount = 0;
			m_FrameTimeWindow = 0f;
		}
	}

	private void HandleInput()
	{
		bool open = m_Open;
		if (Input.GetKeyDown(KeyCode.F9))
		{
			m_Open = !m_Open;
		}
		Gamepad current = Gamepad.current;
		if (current != null)
		{
			bool isPressed = current.leftStickButton.isPressed;
			bool isPressed2 = current.rightStickButton.isPressed;
			bool wasPressedThisFrame = current.leftStickButton.wasPressedThisFrame;
			bool wasPressedThisFrame2 = current.rightStickButton.wasPressedThisFrame;
			if ((isPressed & wasPressedThisFrame2) || (isPressed2 & wasPressedThisFrame))
			{
				m_Open = !m_Open;
			}
		}
		if (!open && m_Open)
		{
			m_NeedsRefresh = true;
		}
		if (!m_Open)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.Escape) || PadButtonDown((Gamepad p) => p.buttonEast))
		{
			m_Open = false;
			return;
		}
		if (Input.GetKeyDown(KeyCode.UpArrow) || PadButtonDown((Gamepad p) => p.dpad.up))
		{
			MoveSelection(-1);
		}
		else if (Input.GetKeyDown(KeyCode.DownArrow) || PadButtonDown((Gamepad p) => p.dpad.down))
		{
			MoveSelection(1);
		}
		if (Input.GetKeyDown(KeyCode.Space) || PadButtonDown((Gamepad p) => p.buttonSouth))
		{
			if (m_SelectedIndex >= 0 && m_SelectedIndex < m_Toggles.Count)
			{
				Toggle toggle = m_Toggles[m_SelectedIndex];
				if (toggle.OnCycle != null)
				{
					toggle.OnCycle();
				}
				else
				{
					toggle.SetDisabled(!toggle.IsDisabled);
				}
			}
			else if (m_SelectedIndex == m_Toggles.Count)
			{
				RestoreAll();
			}
		}
		if (Input.GetKeyDown(KeyCode.R) || PadButtonDown((Gamepad p) => p.buttonWest))
		{
			RestoreAll();
		}
		if (Input.GetKeyDown(KeyCode.F5) || PadButtonDown((Gamepad p) => p.buttonNorth))
		{
			m_NeedsRefresh = true;
		}
	}

	private void MoveSelection(int delta)
	{
		int num = m_Toggles.Count + 1;
		m_SelectedIndex = ((m_SelectedIndex + delta) % num + num) % num;
	}

	private void RestoreAll()
	{
		foreach (Toggle toggle in m_Toggles)
		{
			toggle.SetDisabled(disabled: false);
		}
	}

	private void OnGUI()
	{
		EnsureStyles();
		DrawFrameHud();
		if (!m_Open)
		{
			return;
		}
		float num = (float)m_FontSizeBase + 10f;
		float width = 640f;
		float num2 = 10f;
		float num3 = num + 4f;
		float num4 = num2 + num3 + num + num;
		float num5 = num + 10f;
		float num6 = (float)(m_Toggles.Count + 1) * num;
		float b = (float)Screen.height - 40f;
		float height = Mathf.Min(num4 + num6 + num5, b);
		Rect position = new Rect(20f, 20f, width, height);
		GUI.DrawTexture(position, m_PanelBgTex);
		Rect position2 = new Rect(position.x + 12f, position.y + num2, position.width - 24f, num);
		GUI.Label(position2, "Performance Toggles", m_HeaderStyle);
		position2.y += num3;
		GUI.Label(position2, $"Avg: {m_DisplayedAvg:F1} ms   Max: {m_DisplayedMax:F1} ms   FPS: {1000f / Mathf.Max(0.001f, m_DisplayedAvg):F0}", m_LabelStyle);
		position2.y += num;
		GUI.Label(position2, new string('─', 48), m_LabelStyle);
		position2.y += num;
		float y = position2.y;
		float num7 = position.yMax - y - num5;
		Rect position3 = new Rect(position.x + 4f, y, position.width - 8f, num7);
		Rect viewRect = new Rect(0f, 0f, position3.width - 18f, num6);
		float num8 = (float)m_SelectedIndex * num;
		float y2 = m_ScrollPos.y;
		float num9 = m_ScrollPos.y + num7;
		if (num8 - num < y2)
		{
			m_ScrollPos.y = Mathf.Max(0f, num8 - num);
		}
		else if (num8 + num * 2f > num9)
		{
			m_ScrollPos.y = Mathf.Max(0f, num8 + num * 2f - num7);
		}
		m_ScrollPos = GUI.BeginScrollView(position3, m_ScrollPos, viewRect);
		Rect position4 = new Rect(2f, 0f, viewRect.width - 4f, num);
		for (int i = 0; i < m_Toggles.Count; i++)
		{
			Toggle toggle = m_Toggles[i];
			if (i == m_SelectedIndex)
			{
				GUI.DrawTexture(new Rect(0f, position4.y - 2f, viewRect.width, num), m_RowHighlightTex);
			}
			string text;
			if (toggle.OnCycle != null && toggle.CustomLabel != null)
			{
				text = "▶ " + toggle.CustomLabel();
			}
			else
			{
				string text2 = (toggle.IsDisabled ? "[x]" : "[ ]");
				string text3 = ((toggle.CachedCount >= 0) ? toggle.CachedCount.ToString() : "--");
				text = text2 + " " + toggle.Name + "  (" + text3 + ")";
			}
			GUI.Label(position4, text, m_LabelStyle);
			position4.y += num;
		}
		if (m_SelectedIndex == m_Toggles.Count)
		{
			GUI.DrawTexture(new Rect(0f, position4.y - 2f, viewRect.width, num), m_RowHighlightTex);
		}
		GUI.Label(position4, "→ Restore all", m_LabelStyle);
		GUI.EndScrollView();
		GUI.Label(new Rect(position.x + 12f, position.yMax - num5, position.width - 24f, num), "F9/L3+R3: open   Up/Down or D-Pad: nav   Space/South: toggle   Esc/East: close   R/West: restore   F5/North: refresh", m_SmallLabelStyle);
	}

	private void DrawFrameHud()
	{
		float num = 260f;
		float num2 = 54f;
		Rect position = new Rect((float)Screen.width - num - 8f, 4f, num, num2);
		GUI.DrawTexture(position, m_PanelBgTex);
		GUI.Label(new Rect(position.x + 8f, position.y + 4f, position.width - 16f, num2 / 2f - 2f), $"{m_DisplayedAvg:F1} ms / {1000f / Mathf.Max(0.001f, m_DisplayedAvg):F0} fps", m_LabelStyle);
		GUI.Label(new Rect(position.x + 8f, position.y + num2 / 2f, position.width - 16f, num2 / 2f - 2f), $"max {m_DisplayedMax:F1}  F9=menu", m_SmallLabelStyle);
	}

	private void EnsureStyles()
	{
		if (m_PanelBgTex == null)
		{
			m_PanelBgTex = MakeSolidTex(new Color(0f, 0f, 0f, 0.82f));
			m_RowHighlightTex = MakeSolidTex(new Color(0.25f, 0.55f, 0.95f, 0.6f));
		}
		int num = (m_FontSizeBase = Mathf.Max(16, Mathf.RoundToInt((float)Screen.height * 0.022f)));
		m_FontSizeHeader = Mathf.RoundToInt((float)num * 1.4f);
		m_FontSizeSmall = Mathf.RoundToInt((float)num * 0.8f);
		if (m_LabelStyle == null || m_LabelStyle.fontSize != m_FontSizeBase)
		{
			m_LabelStyle = new GUIStyle(GUI.skin.label)
			{
				fontSize = m_FontSizeBase,
				normal = 
				{
					textColor = Color.white
				},
				richText = false
			};
			m_HeaderStyle = new GUIStyle(m_LabelStyle)
			{
				fontSize = m_FontSizeHeader,
				fontStyle = FontStyle.Bold
			};
			m_SmallLabelStyle = new GUIStyle(m_LabelStyle)
			{
				fontSize = m_FontSizeSmall,
				normal = 
				{
					textColor = new Color(0.85f, 0.85f, 0.85f)
				}
			};
		}
	}

	private static Texture2D MakeSolidTex(Color c)
	{
		Texture2D texture2D = new Texture2D(1, 1, TextureFormat.RGBA32, mipChain: false);
		texture2D.hideFlags = HideFlags.HideAndDontSave;
		texture2D.SetPixel(0, 0, c);
		texture2D.Apply();
		return texture2D;
	}

	private List<Toggle> BuildToggles()
	{
		return new List<Toggle>
		{
			new Toggle
			{
				Name = "3D cards (all active)",
				GetRoots = GetActiveCardAnimGrpRoots,
				Mode = DisableMode.SetActive
			},
			new Toggle
			{
				Name = "Shelf items / card packs",
				GetRoots = GetShelfItemRoots,
				Mode = DisableMode.RenderersInChildren
			},
			new Toggle
			{
				Name = "Packaging boxes",
				GetRoots = GetPackagingBoxRoots,
				Mode = DisableMode.RenderersInChildren
			},
			new Toggle
			{
				Name = "Packaging boxes physics",
				GetRoots = GetPackagingBoxRoots,
				Mode = DisableMode.PhysicsOff,
				CustomCount = () => CountInSubtrees<Rigidbody>(GetPackagingBoxRoots())
			},
			new Toggle
			{
				Name = "Customers",
				GetRoots = () => FindActiveOfType("Customer"),
				Mode = DisableMode.RenderersInChildren
			},
			new Toggle
			{
				Name = "Workers",
				GetRoots = GetWorkerRoots,
				Mode = DisableMode.RenderersInChildren
			},
			new Toggle
			{
				Name = "Animation instancing (toggle off → SMR+Animator path)",
				CustomApply = () =>
				{
					SetAllInstancingActive(active: false);
				},
				CustomRestore = () =>
				{
					SetAllInstancingActive(active: true);
				},
				CustomCount = () => CountInstancingBootstraps()
			},
			new Toggle
			{
				Name = "Freeze Time (silent pause)",
				OnCycle = ToggleFreezeTime,
				CustomLabel = () => FreezeTimeLabel()
			},
			new Toggle
			{
				Name = "CHEAT: skip tournament to prize-collection",
				OnCycle = ForceSkipTournamentToPrizeCollection,
				CustomLabel = () => "CHEAT: skip tournament to prize-collection (press)"
			},
			new Toggle
			{
				Name = "Shadow mode",
				OnCycle = ToggleShadowMode,
				CustomLabel = ShadowModeLabel
			},
			new Toggle
			{
				Name = "Bisect: disable next worldspace canvas",
				OnCycle = BisectNextWorldspaceCanvas,
				CustomLabel = BisectWorldspaceCanvasLabel
			},
			new Toggle
			{
				Name = "Card3dUI: force-hide all",
				OnCycle = ToggleCard3dUIForceHide,
				CustomLabel = Card3dUILabel
			},
			new Toggle
			{
				Name = "Card3dUI cull: root-cull A/B",
				OnCycle = ToggleCard3dUIRootCull,
				CustomLabel = Card3dUIRootCullLabel
			},
			new Toggle
			{
				Name = "Card3dUI: disable all Animation components",
				OnCycle = ToggleCard3dUIAnimations,
				CustomLabel = Card3dUIAnimationsLabel
			},
			new Toggle
			{
				Name = "Street environment",
				GetRoots = GetStreetEnvironmentRoots,
				Mode = DisableMode.SetActive
			},
			new Toggle
			{
				Name = "Price tags",
				GetRoots = () => FindActiveOfType("PriceTagUISpawner"),
				Mode = DisableMode.SetActive
			},
			new Toggle
			{
				Name = "Shop shelves (all)",
				GetRoots = () => FindFirstNamedDescendant("ShelfParentGroup"),
				Mode = DisableMode.SetActive
			},
			new Toggle
			{
				Name = "Trees",
				GetRoots = () => FindFirstNamedDescendant("Trees"),
				Mode = DisableMode.SetActive
			},
			new Toggle
			{
				Name = "Shadow casters",
				GetRoots = () => FindFirstNamedDescendant("ShadowCaster"),
				Mode = DisableMode.SetActive
			},
			new Toggle
			{
				Name = "UI: InputTooltipListDisplay",
				GetRoots = () => FindActiveOfType("InputTooltipListDisplay"),
				Mode = DisableMode.SetActive
			},
			new Toggle
			{
				Name = "UI: TutorialManager",
				GetRoots = () => FindActiveOfType("TutorialManager"),
				Mode = DisableMode.SetActive
			},
			new Toggle
			{
				Name = "UI: GameUIScreen",
				GetRoots = () => FindActiveOfType("GameUIScreen"),
				Mode = DisableMode.SetActive
			},
			new Toggle
			{
				Name = "Physics auto-simulate",
				CustomApply = () =>
				{
					Physics.simulationMode = SimulationMode.Script;
				},
				CustomRestore = () =>
				{
					Physics.simulationMode = SimulationMode.FixedUpdate;
				},
				CustomCount = () => 1
			},
			new Toggle
			{
				Name = "All scene rigidbodies kinematic + colliders off",
				GetRoots = GetAllSceneRoots,
				Mode = DisableMode.PhysicsOff,
				CustomCount = () => CountInSubtrees<Rigidbody>(GetAllSceneRoots())
			},
			new Toggle
			{
				Name = "Customers physics",
				GetRoots = () => FindActiveOfType("Customer"),
				Mode = DisableMode.PhysicsOff,
				CustomCount = () => CountInSubtrees<Rigidbody>(FindActiveOfType("Customer"))
			},
			new Toggle
			{
				Name = "Workers physics",
				GetRoots = GetWorkerRoots,
				Mode = DisableMode.PhysicsOff,
				CustomCount = () => CountInSubtrees<Rigidbody>(GetWorkerRoots())
			},
			new Toggle
			{
				Name = "Shelf items physics",
				GetRoots = GetShelfItemRoots,
				Mode = DisableMode.PhysicsOff,
				CustomCount = () => CountInSubtrees<Rigidbody>(GetShelfItemRoots())
			},
			new Toggle
			{
				Name = "Shop shelves physics",
				GetRoots = () => FindFirstNamedDescendant("ShelfParentGroup"),
				Mode = DisableMode.PhysicsOff,
				CustomCount = () => CountInSubtrees<Collider>(FindFirstNamedDescendant("ShelfParentGroup"))
			},
			new Toggle
			{
				Name = "Environment physics",
				GetRoots = GetStreetEnvironmentRoots,
				Mode = DisableMode.PhysicsOff,
				CustomCount = () => CountInSubtrees<Collider>(GetStreetEnvironmentRoots())
			},
			new Toggle
			{
				Name = "Player physics",
				GetRoots = () => FindFirstNamedDescendant("FirstPersonController"),
				Mode = DisableMode.PhysicsOff,
				CustomCount = () => CountInSubtrees<Collider>(FindFirstNamedDescendant("FirstPersonController"))
			},
			new Toggle
			{
				Name = "  ↳ Cashier counter",
				GetRoots = () => FindActiveOfType("InteractableCashierCounter"),
				Mode = DisableMode.SetActive
			},
			new Toggle
			{
				Name = "  ↳ Trash bin",
				GetRoots = () => FindActiveOfType("InteractableTrashBin"),
				Mode = DisableMode.SetActive
			},
			new Toggle
			{
				Name = "  ↳ Light switch",
				GetRoots = () => FindActiveOfType("InteractableLightSwitch"),
				Mode = DisableMode.SetActive
			},
			new Toggle
			{
				Name = "  ↳ Open/close sign",
				GetRoots = () => FindActiveOfType("InteractableOpenCloseSign"),
				Mode = DisableMode.SetActive
			},
			new Toggle
			{
				Name = "  ↳ WarehouseAllowEnterSign",
				GetRoots = () => FindActiveOfType("InteractableWarehouseAllowEnterSign"),
				Mode = DisableMode.SetActive
			},
			new Toggle
			{
				Name = "  ↳ Shop billboard (rename)",
				GetRoots = () => FindActiveOfType("InteractableShopBillboard"),
				Mode = DisableMode.SetActive
			},
			new Toggle
			{
				Name = "  ↳ Player Rigidbodies kinematic only",
				GetRoots = () => FindFirstNamedDescendant("FirstPersonController"),
				Mode = DisableMode.RigidbodiesKinematic,
				CustomCount = () => CountInSubtrees<Rigidbody>(FindFirstNamedDescendant("FirstPersonController"))
			},
			new Toggle
			{
				Name = "  ↳ Player colliders off only",
				GetRoots = () => FindFirstNamedDescendant("FirstPersonController"),
				Mode = DisableMode.CollidersOff,
				CustomCount = () => CountInSubtrees<Collider>(FindFirstNamedDescendant("FirstPersonController"))
			}
		};
	}

	private static void SetAllInstancingActive(bool active)
	{
		CharacterInstancingBootstrap[] array = UnityEngine.Object.FindObjectsByType<CharacterInstancingBootstrap>(FindObjectsSortMode.None);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetInstancingActive(active);
		}
	}

	private static int CountInstancingBootstraps()
	{
		return UnityEngine.Object.FindObjectsByType<CharacterInstancingBootstrap>(FindObjectsSortMode.None).Length;
	}

	private static void ToggleFreezeTime()
	{
		if (!s_TimeFrozen)
		{
			s_SavedTimeScale = ((Time.timeScale > 0f) ? Time.timeScale : 1f);
			Time.timeScale = 0f;
			s_TimeFrozen = true;
		}
		else
		{
			Time.timeScale = s_SavedTimeScale;
			s_TimeFrozen = false;
		}
	}

	private static string FreezeTimeLabel()
	{
		if (!s_TimeFrozen)
		{
			return "Freeze Time: running";
		}
		return "Freeze Time: FROZEN";
	}

	private static void ForceSkipTournamentToPrizeCollection()
	{
		CustomerManager instance = CSingleton<CustomerManager>.Instance;
		if (instance == null)
		{
			Debug.LogWarning("[Cheat] CustomerManager.Instance is null — can't skip tournament.");
			return;
		}
		if (instance.m_TournamentCustomerList == null || instance.m_TournamentCustomerList.Count == 0)
		{
			Debug.LogWarning("[Cheat] No tournament customers active — start a tournament first.");
			return;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < instance.m_TournamentCustomerList.Count; i++)
		{
			Customer customer = instance.m_TournamentCustomerList[i];
			if (customer == null)
			{
				num2++;
				continue;
			}
			if (customer.m_Anim != null)
			{
				customer.m_Anim.SetBool("IsSitting", value: false);
				customer.m_Anim.SetBool("IsPlaying", value: false);
				customer.m_Anim.SetInteger("RandomPlayIndex", 0);
			}
			CustomerTournamentData customerTournamentData = customer.GetCustomerTournamentData();
			if (customerTournamentData != null)
			{
				if (customerTournamentData.m_PrizeDataList != null)
				{
					customerTournamentData.m_PrizeDataList.Clear();
				}
				customerTournamentData.m_CurrentPrizeDataIndex = 0;
				customerTournamentData.m_HasFinishCurrentTournamentRound = true;
				customerTournamentData.m_IsTournamentWin = true;
			}
			customer.OnTournamentEnded(i);
			customer.m_CurrentState = ECustomerState.Idle;
			num++;
		}
		Debug.Log($"[Cheat] Force-skipped tournament for {num} customer(s) ({num2} null).");
	}

	private static void ToggleShadowMode()
	{
		CharacterInstancingBootstrap.SetCapsuleShadowMode(!CharacterInstancingBootstrap.s_CapsuleShadowMode);
	}

	private static string ShadowModeLabel()
	{
		if (!CharacterInstancingBootstrap.s_CapsuleShadowMode)
		{
			return "Shadow mode: REAL (animated)";
		}
		return "Shadow mode: CAPSULE (cheap)";
	}

	private static void BisectNextWorldspaceCanvas()
	{
		if (s_BisectCanvases == null || s_BisectCanvases.Count == 0)
		{
			s_BisectCanvases = new List<Canvas>();
			Canvas[] array = Resources.FindObjectsOfTypeAll<Canvas>();
			foreach (Canvas canvas in array)
			{
				if (!(canvas == null) && canvas.gameObject.scene.name != null && canvas.name.StartsWith("CanvasWorldspace_GA_"))
				{
					s_BisectCanvases.Add(canvas);
				}
			}
			s_BisectCanvases.Sort((Canvas a, Canvas b) => string.CompareOrdinal(a.name, b.name));
		}
		s_BisectIndex++;
		if (s_BisectIndex >= s_BisectCanvases.Count)
		{
			for (int num = 0; num < s_BisectCanvases.Count; num++)
			{
				if (s_BisectCanvases[num] != null)
				{
					s_BisectCanvases[num].enabled = true;
				}
			}
			s_BisectIndex = -1;
			s_BisectLastDisabledName = "(all enabled)";
			return;
		}
		for (int num2 = 0; num2 < s_BisectCanvases.Count; num2++)
		{
			if (s_BisectCanvases[num2] != null)
			{
				s_BisectCanvases[num2].enabled = true;
			}
		}
		Canvas canvas2 = s_BisectCanvases[s_BisectIndex];
		if (canvas2 != null)
		{
			canvas2.enabled = false;
			s_BisectLastDisabledName = canvas2.name;
		}
	}

	private static string BisectWorldspaceCanvasLabel()
	{
		if (s_BisectIndex < 0)
		{
			return "Bisect worldspace canvases (press to start)";
		}
		int num = ((s_BisectCanvases != null) ? s_BisectCanvases.Count : 0);
		return $"Disabled [{s_BisectIndex + 1}/{num}]: {s_BisectLastDisabledName}";
	}

	private static List<GameObject> CollectCard3dUIRoots()
	{
		List<GameObject> list = new List<GameObject>();
		Type type = FindType("Card3dUISpawner");
		if (type == null)
		{
			return list;
		}
		UnityEngine.Object obj = type.GetField("m_Instance", BindingFlags.Static | BindingFlags.Public)?.GetValue(null) as UnityEngine.Object;
		if (obj == null)
		{
			UnityEngine.Object[] array = UnityEngine.Object.FindObjectsByType(type, FindObjectsSortMode.None);
			if (array.Length != 0)
			{
				obj = array[0];
			}
		}
		MonoBehaviour monoBehaviour = obj as MonoBehaviour;
		if (monoBehaviour == null)
		{
			return list;
		}
		Transform transform = monoBehaviour.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			list.Add(transform.GetChild(i).gameObject);
		}
		return list;
	}

	private static void ToggleCard3dUIForceHide()
	{
		s_Card3dUIForceHidden = !s_Card3dUIForceHidden;
		List<GameObject> list = CollectCard3dUIRoots();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] != null)
			{
				list[i].SetActive(!s_Card3dUIForceHidden);
			}
		}
	}

	private static string Card3dUILabel()
	{
		List<GameObject> list = CollectCard3dUIRoots();
		int count = list.Count;
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = list[i];
			if (!(gameObject == null))
			{
				if (gameObject.activeInHierarchy)
				{
					num++;
				}
				Graphic[] componentsInChildren = gameObject.GetComponentsInChildren<Graphic>(includeInactive: false);
				num2 += componentsInChildren.Length;
			}
		}
		string text = (s_Card3dUIForceHidden ? " [FORCE-HIDDEN]" : "");
		return $"Card3dUI: {num}/{count} active, {num2} active graphics{text}";
	}

	private static void ToggleCard3dUIAnimations()
	{
		s_Card3dUIAnimDisabled = !s_Card3dUIAnimDisabled;
		List<GameObject> list = CollectCard3dUIRoots();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] == null)
			{
				continue;
			}
			Animation[] componentsInChildren = list[i].GetComponentsInChildren<Animation>(includeInactive: true);
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				if (componentsInChildren[j] != null)
				{
					componentsInChildren[j].enabled = !s_Card3dUIAnimDisabled;
				}
			}
		}
	}

	private static string Card3dUIAnimationsLabel()
	{
		if (!s_Card3dUIAnimDisabled)
		{
			return "Card3dUI Animations: enabled (press to disable)";
		}
		return "Card3dUI Animations: DISABLED (A/B test)";
	}

	private static void ToggleCard3dUIRootCull()
	{
		Card3dUISpawner.SetUseRootCullForFarHidden(!Card3dUISpawner.s_UseRootCullForFarHidden);
	}

	private static string Card3dUIRootCullLabel()
	{
		if (!Card3dUISpawner.s_UseRootCullForFarHidden)
		{
			return "Card3dUI cull: OLD (partial AnimGrp only)";
		}
		return "Card3dUI cull: NEW (root cull for far+hidden)";
	}

	private static int CountInSubtrees<T>(List<GameObject> roots) where T : Component
	{
		if (roots == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < roots.Count; i++)
		{
			GameObject gameObject = roots[i];
			if (!(gameObject == null))
			{
				num += gameObject.GetComponentsInChildren<T>(includeInactive: true).Length;
			}
		}
		return num;
	}

	private static List<GameObject> GetAllSceneRoots()
	{
		List<GameObject> list = new List<GameObject>();
		GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			if (rootGameObjects[i] != null)
			{
				list.Add(rootGameObjects[i]);
			}
		}
		return list;
	}

	private static List<GameObject> GetActiveCardAnimGrpRoots()
	{
		List<GameObject> list = new List<GameObject>();
		Type type = FindType("Card3dUIGroup");
		if (type == null || !typeof(UnityEngine.Object).IsAssignableFrom(type))
		{
			return list;
		}
		FieldInfo field = type.GetField("m_CardUIAnimGrp", BindingFlags.Instance | BindingFlags.Public);
		if (field == null)
		{
			return list;
		}
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsByType(type, FindObjectsInactive.Exclude, FindObjectsSortMode.None);
		for (int i = 0; i < array.Length; i++)
		{
			MonoBehaviour monoBehaviour = array[i] as MonoBehaviour;
			if (!monoBehaviour || !monoBehaviour.gameObject.activeInHierarchy)
			{
				continue;
			}
			MonoBehaviour monoBehaviour2 = field.GetValue(monoBehaviour) as MonoBehaviour;
			if (monoBehaviour2 == null)
			{
				if (field.GetValue(monoBehaviour) is Transform transform)
				{
					list.Add(transform.gameObject);
				}
				else if (field.GetValue(monoBehaviour) is GameObject item)
				{
					list.Add(item);
				}
				else
				{
					list.Add(monoBehaviour.gameObject);
				}
			}
			else
			{
				list.Add(monoBehaviour2.gameObject);
			}
		}
		return list;
	}

	private static List<GameObject> GetShelfItemRoots()
	{
		List<GameObject> result = new List<GameObject>();
		Type type = FindType("ShelfManager");
		if (type == null)
		{
			return result;
		}
		UnityEngine.Object obj = type.GetField("Instance", BindingFlags.Static | BindingFlags.Public)?.GetValue(null) as UnityEngine.Object;
		if (obj == null)
		{
			UnityEngine.Object[] array = UnityEngine.Object.FindObjectsByType(type, FindObjectsSortMode.None);
			if (array.Length != 0)
			{
				obj = array[0];
			}
		}
		if (obj == null)
		{
			return result;
		}
		if (!(type.GetField("m_ShelfList", BindingFlags.Instance | BindingFlags.Public)?.GetValue(obj) is IList list))
		{
			return result;
		}
		foreach (object item in list)
		{
			MonoBehaviour monoBehaviour = item as MonoBehaviour;
			if ((bool)monoBehaviour)
			{
				FindByNameRecursive(monoBehaviour.transform, "StoredItemListGrp", result);
			}
		}
		return result;
	}

	private static void FindByNameRecursive(Transform t, string name, List<GameObject> result)
	{
		int childCount = t.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = t.GetChild(i);
			if (child.name == name)
			{
				result.Add(child.gameObject);
			}
			else
			{
				FindByNameRecursive(child, name, result);
			}
		}
	}

	private static List<GameObject> GetPackagingBoxRoots()
	{
		List<GameObject> list = new List<GameObject>();
		Type type = FindType("RestockManager");
		if (type == null)
		{
			return list;
		}
		UnityEngine.Object obj = type.GetField("m_Instance", BindingFlags.Static | BindingFlags.Public)?.GetValue(null) as UnityEngine.Object;
		if (obj == null)
		{
			UnityEngine.Object[] array = UnityEngine.Object.FindObjectsByType(type, FindObjectsSortMode.None);
			if (array.Length != 0)
			{
				obj = array[0];
			}
		}
		MonoBehaviour monoBehaviour = obj as MonoBehaviour;
		if (monoBehaviour == null)
		{
			return list;
		}
		Transform transform = monoBehaviour.transform.Find("BoxParentGroup");
		if (transform != null)
		{
			list.Add(transform.gameObject);
		}
		return list;
	}

	private static List<GameObject> GetWorkerRoots()
	{
		List<GameObject> list = new List<GameObject>();
		Type type = FindType("Worker");
		if (type != null && typeof(UnityEngine.Object).IsAssignableFrom(type))
		{
			UnityEngine.Object[] array = UnityEngine.Object.FindObjectsByType(type, FindObjectsInactive.Include, FindObjectsSortMode.None);
			for (int i = 0; i < array.Length; i++)
			{
				MonoBehaviour monoBehaviour = array[i] as MonoBehaviour;
				if ((bool)monoBehaviour && monoBehaviour.gameObject.activeInHierarchy)
				{
					list.Add(monoBehaviour.gameObject);
				}
			}
			return list;
		}
		Type type2 = FindType("WorkerManager");
		if (type2 == null || !typeof(UnityEngine.Object).IsAssignableFrom(type2))
		{
			return list;
		}
		UnityEngine.Object[] array2 = UnityEngine.Object.FindObjectsByType(type2, FindObjectsSortMode.None);
		if (array2.Length == 0)
		{
			return list;
		}
		MonoBehaviour obj = array2[0] as MonoBehaviour;
		Transform transform = type2.GetField("m_WorkerParentGrp", BindingFlags.Instance | BindingFlags.Public)?.GetValue(obj) as Transform;
		if (transform == null)
		{
			return list;
		}
		for (int j = 0; j < transform.childCount; j++)
		{
			GameObject gameObject = transform.GetChild(j).gameObject;
			if (gameObject.activeInHierarchy)
			{
				list.Add(gameObject);
			}
		}
		return list;
	}

	private static List<GameObject> GetStreetEnvironmentRoots()
	{
		List<GameObject> list = new List<GameObject>();
		GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			for (int j = 0; j < s_StreetRootNames.Length; j++)
			{
				if (gameObject.name == s_StreetRootNames[j])
				{
					list.Add(gameObject);
					break;
				}
			}
		}
		return list;
	}

	private static List<GameObject> FindFirstNamedDescendant(string name)
	{
		List<GameObject> list = new List<GameObject>();
		GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (!(gameObject == null))
			{
				if (gameObject.name == name)
				{
					list.Add(gameObject);
					return list;
				}
				GameObject gameObject2 = FindNamedDescendantRecursive(gameObject.transform, name);
				if (gameObject2 != null)
				{
					list.Add(gameObject2);
					return list;
				}
			}
		}
		return list;
	}

	private static GameObject FindNamedDescendantRecursive(Transform t, string name)
	{
		for (int i = 0; i < t.childCount; i++)
		{
			Transform child = t.GetChild(i);
			if (child.name == name)
			{
				return child.gameObject;
			}
			GameObject gameObject = FindNamedDescendantRecursive(child, name);
			if (gameObject != null)
			{
				return gameObject;
			}
		}
		return null;
	}

	private static List<GameObject> FindActiveOfType(string typeName)
	{
		List<GameObject> list = new List<GameObject>();
		Type type = FindType(typeName);
		if (type == null || !typeof(UnityEngine.Object).IsAssignableFrom(type))
		{
			return list;
		}
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsByType(type, FindObjectsInactive.Include, FindObjectsSortMode.None);
		for (int i = 0; i < array.Length; i++)
		{
			MonoBehaviour monoBehaviour = array[i] as MonoBehaviour;
			if (monoBehaviour != null)
			{
				list.Add(monoBehaviour.gameObject);
			}
		}
		return list;
	}

	private static Type FindType(string name)
	{
		Type type = null;
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			try
			{
				Type[] types = assembly.GetTypes();
				foreach (Type type2 in types)
				{
					if (!(type2.Name != name))
					{
						if (typeof(UnityEngine.Object).IsAssignableFrom(type2))
						{
							return type2;
						}
						if (type == null)
						{
							type = type2;
						}
					}
				}
			}
			catch
			{
			}
		}
		return type;
	}
}
