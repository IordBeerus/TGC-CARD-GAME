using System;
using System.Collections.Generic;
using UnityEngine;

public class PriceTagUISpawner : CSingleton<PriceTagUISpawner>
{
	public static PriceTagUISpawner m_Instance;

	public Transform m_Shelf_WorldUIGrpPrefab;

	public UI_PriceTag m_UIPriceTagPrefab;

	public UI_PriceTag m_UIPriceTagItemBoxPrefab;

	public UI_PriceTag m_UIPriceTagPackageBoxPrefab;

	public UI_PriceTag m_UIPriceTagWarehouseRackPrefab;

	public UI_PriceTag m_UIPriceTagCardPrefab;

	private List<Transform> m_WorldUIGrpList = new List<Transform>();

	private List<UI_PriceTag> m_UI_PriceTagList = new List<UI_PriceTag>();

	private int m_CullIndex;

	private int m_CullLoopCount;

	private int m_CullLoopCountMaxPerFrame = 100;

	private float m_DotCullLimit = 0.65f;

	private float m_AngleCullLimit = 110f;

	private float m_CullTimer;

	private Vector3 m_LastCamPos;

	private Vector3 m_LastCamFwd;

	private bool m_HasLastCamState;

	private void Awake()
	{
		if (m_Instance == null)
		{
			m_Instance = this;
		}
		else if (m_Instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		RipFixUtil.DontDestroyOnLoadSafe(this);
	}

	private void Update()
	{
		List<UI_PriceTag> uI_PriceTagList = m_UI_PriceTagList;
		int count = uI_PriceTagList.Count;
		if (count == 0 || !CSingleton<InteractionPlayerController>.IsSet)
		{
			return;
		}
		InteractionPlayerController interactionPlayerController = CSingleton<InteractionPlayerController>.Instance;
		if (interactionPlayerController == null)
		{
			return;
		}
		Transform obj = interactionPlayerController.m_Cam.transform;
		Vector3 position = obj.position;
		Vector3 forward = obj.forward;
		if (m_HasLastCamState && (position - m_LastCamPos).sqrMagnitude < 2.5E-05f && Vector3.Dot(forward, m_LastCamFwd) > 0.9999f)
		{
			return;
		}
		m_LastCamPos = position;
		m_LastCamFwd = forward;
		m_HasLastCamState = true;
		Vector3 position2 = interactionPlayerController.m_WalkerCtrl.transform.position;
		float num = Mathf.Cos(m_AngleCullLimit * (MathF.PI / 180f));
		for (int i = 0; i < count; i++)
		{
			UI_PriceTag uI_PriceTag = uI_PriceTagList[i];
			if (uI_PriceTag == null || uI_PriceTag.m_IgnoreCull)
			{
				continue;
			}
			Transform uIGrp = uI_PriceTag.m_UIGrp;
			if (uIGrp == null)
			{
				continue;
			}
			Vector3 position3 = uIGrp.position;
			float num2 = position3.x - position2.x;
			float num3 = position3.y - position2.y;
			float num4 = position3.z - position2.z;
			float num5 = num2 * num2 + num3 * num3 + num4 * num4;
			if (num5 > 36f)
			{
				uI_PriceTag.SetVisible(visible: false);
				continue;
			}
			Vector3 forward2 = uIGrp.forward;
			if (forward2.x * forward.x + forward2.y * forward.y + forward2.z * forward.z < num)
			{
				uI_PriceTag.SetVisible(visible: false);
				continue;
			}
			if (num5 > 1f)
			{
				float num6 = position3.x - position.x;
				float num7 = position3.y - position.y;
				float num8 = position3.z - position.z;
				float num9 = num6 * num6 + num7 * num7 + num8 * num8;
				if (num9 > 0.0001f)
				{
					float num10 = 1f / Mathf.Sqrt(num9);
					if ((num6 * forward.x + num7 * forward.y + num8 * forward.z) * num10 < m_DotCullLimit)
					{
						uI_PriceTag.SetVisible(visible: false);
						continue;
					}
				}
			}
			uI_PriceTag.SetVisible(visible: true);
		}
	}

	public static Transform SpawnShelfWorldUIGrp(Transform shelf)
	{
		Transform transform = UnityEngine.Object.Instantiate(CSingleton<PriceTagUISpawner>.Instance.m_Shelf_WorldUIGrpPrefab, shelf.position, shelf.rotation, CSingleton<PriceTagUISpawner>.Instance.transform);
		CSingleton<PriceTagUISpawner>.Instance.m_WorldUIGrpList.Add(transform);
		return transform;
	}

	private static UI_PriceTag SpawnAndRegister(UI_PriceTag prefab, Transform parent, Transform priceTagLoc)
	{
		UI_PriceTag uI_PriceTag = UnityEngine.Object.Instantiate(prefab, priceTagLoc.position, priceTagLoc.rotation, parent);
		uI_PriceTag.SetBrightness(CSingleton<LightManager>.Instance.GetBrightness());
		CSingleton<PriceTagUISpawner>.Instance.m_UI_PriceTagList.Add(uI_PriceTag);
		return uI_PriceTag;
	}

	public static UI_PriceTag SpawnPriceTagWorldUIGrp(Transform parent, Transform priceTagLoc)
	{
		return SpawnAndRegister(CSingleton<PriceTagUISpawner>.Instance.m_UIPriceTagPrefab, parent, priceTagLoc);
	}

	public static UI_PriceTag SpawnPriceTagItemBoxWorldUIGrp(Transform parent, Transform priceTagLoc)
	{
		return SpawnAndRegister(CSingleton<PriceTagUISpawner>.Instance.m_UIPriceTagItemBoxPrefab, parent, priceTagLoc);
	}

	public static UI_PriceTag SpawnPriceTagPackageBoxWorldUIGrp(Transform parent, Transform priceTagLoc)
	{
		return SpawnAndRegister(CSingleton<PriceTagUISpawner>.Instance.m_UIPriceTagPackageBoxPrefab, parent, priceTagLoc);
	}

	public static UI_PriceTag SpawnPriceTagWarehouseRakWorldUIGrp(Transform parent, Transform priceTagLoc)
	{
		return SpawnAndRegister(CSingleton<PriceTagUISpawner>.Instance.m_UIPriceTagWarehouseRackPrefab, parent, priceTagLoc);
	}

	public static UI_PriceTag SpawnPriceTagCardWorldUIGrp(Transform parent, Transform priceTagLoc)
	{
		return SpawnAndRegister(CSingleton<PriceTagUISpawner>.Instance.m_UIPriceTagCardPrefab, parent, priceTagLoc);
	}

	public static void SetAllPriceTagUIBrightness(float brightness)
	{
		List<UI_PriceTag> uI_PriceTagList = CSingleton<PriceTagUISpawner>.Instance.m_UI_PriceTagList;
		for (int i = 0; i < uI_PriceTagList.Count; i++)
		{
			if ((bool)uI_PriceTagList[i])
			{
				uI_PriceTagList[i].SetBrightness(brightness);
			}
		}
	}

	protected virtual void OnEnable()
	{
		if (Application.isPlaying || Application.isMobilePlatform)
		{
			CEventManager.AddListener<CEventPlayer_OnSettingUpdated>(OnSettingUpdated);
		}
	}

	protected virtual void OnDisable()
	{
		if (Application.isPlaying || Application.isMobilePlatform)
		{
			CEventManager.RemoveListener<CEventPlayer_OnSettingUpdated>(OnSettingUpdated);
		}
	}

	protected void OnSettingUpdated(CEventPlayer_OnSettingUpdated evt)
	{
		m_DotCullLimit = Mathf.Lerp(0.75f, 0.35f, CSingleton<CGameManager>.Instance.m_CameraFOVSlider);
		m_AngleCullLimit = 110f + CSingleton<CGameManager>.Instance.m_CameraFOVSlider * 40f;
	}
}
