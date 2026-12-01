using UnityEngine;

public class UI_PriceTag : MonoBehaviour
{
	public Transform m_UIGrp;

	public Color m_BGColor;

	public Color m_IconBGColor;

	public Color m_PriceBGColor;

	public Color m_BrightnessColor;

	public MeshRenderer m_InstancedRenderer;

	public PriceTagAtlasMap m_AtlasMap;

	public bool m_InstancedShowsBarcode = true;

	public bool m_ShowPrice = true;

	public bool m_ShowIcon = true;

	public bool m_ShowAmount = true;

	[Tooltip("Amount text anchor offset from the UIGrp centre, in legacy parent-local units (50×25). Main/Card used (10, 5); ItemBox/Warehouse used (10, 0).")]
	public Vector2 m_AmountAnchorOffset = new Vector2(10f, 5f);

	public Vector2 m_PriceAnchorOffset = new Vector2(10f, -5f);

	public Vector2 m_PriceHalfSize = new Vector2(12.5f, 5f);

	public Vector2 m_BGAnchorOffset = Vector2.zero;

	public Vector2 m_BGHalfSize = new Vector2(25f, 12.5f);

	private static readonly int ID_BGColor = Shader.PropertyToID("_BGColor");

	private static readonly int ID_IconBGColor = Shader.PropertyToID("_IconBGColor");

	private static readonly int ID_PriceBGColor = Shader.PropertyToID("_PriceBGColor");

	private static readonly int ID_Alphas = Shader.PropertyToID("_Alphas");

	private static readonly int ID_IconIndex = Shader.PropertyToID("_IconIndex");

	private static readonly int ID_PriceSlots0 = Shader.PropertyToID("_PriceSlots0");

	private static readonly int ID_PriceSlots1 = Shader.PropertyToID("_PriceSlots1");

	private static readonly int ID_PriceSlots2 = Shader.PropertyToID("_PriceSlots2");

	private static readonly int ID_PriceWidths0 = Shader.PropertyToID("_PriceWidths0");

	private static readonly int ID_PriceWidths1 = Shader.PropertyToID("_PriceWidths1");

	private static readonly int ID_PriceWidths2 = Shader.PropertyToID("_PriceWidths2");

	private static readonly int ID_PriceLength = Shader.PropertyToID("_PriceLength");

	private static readonly int ID_AmountSlots = Shader.PropertyToID("_AmountSlots");

	private static readonly int ID_AmountWidths = Shader.PropertyToID("_AmountWidths");

	private static readonly int ID_AmountLength = Shader.PropertyToID("_AmountLength");

	private static readonly int ID_AmtRect = Shader.PropertyToID("_AmtRect");

	private static readonly int ID_PriceRect = Shader.PropertyToID("_PriceRect");

	private static readonly int ID_BGRect = Shader.PropertyToID("_BGRect");

	private static readonly int ID_Flags = Shader.PropertyToID("_Flags");

	private static readonly int ID_Brightness = Shader.PropertyToID("_Brightness");

	[SerializeField]
	[HideInInspector]
	private int m_IconIndexCell = -1;

	[SerializeField]
	[HideInInspector]
	private string m_PriceStringCached = "";

	[SerializeField]
	[HideInInspector]
	private int m_AmountValueCached;

	[SerializeField]
	[HideInInspector]
	private bool m_ShowBarcode;

	[SerializeField]
	[HideInInspector]
	private float m_BrightnessMul = 1f;

	private readonly float[] m_PriceSlotsBuf = new float[12];

	private readonly float[] m_AmountSlotsBuf = new float[4];

	private readonly float[] m_PriceWidthsBuf = new float[12];

	private readonly float[] m_AmountWidthsBuf = new float[4];

	private static MaterialPropertyBlock s_InstancedMpb;

	private EItemType m_ItemType = EItemType.None;

	private EObjectType m_ObjectType = EObjectType.None;

	public bool m_IsPriceZero;

	public bool m_IgnoreCull;

	public GameObject m_PriceZeroWarningIndicator;

	private CardData m_CardData;

	private float m_CurrentPrice;

	private InteractablePriceTag m_InteractablePriceTag;

	private InteractableCardPriceTag m_InteractableCardPriceTag;

	private const float MIN_BRIGHTNESS = 0.024999976f;

	private bool m_Visible;

	public void Init(InteractablePriceTag interactablePriceTag)
	{
		m_InteractablePriceTag = interactablePriceTag;
		m_ShowBarcode = m_InstancedShowsBarcode && CPlayerData.m_IsScannerRestockUnlocked;
		m_BrightnessMul = 1f;
		FlushInstancedProperties();
	}

	public void InitCard(InteractableCardPriceTag interactableCardPriceTag)
	{
		m_InteractableCardPriceTag = interactableCardPriceTag;
	}

	public void SetItemImage(EItemType itemType)
	{
		m_ItemType = itemType;
		m_IconIndexCell = ((itemType == EItemType.None || m_AtlasMap == null) ? (-1) : m_AtlasMap.GetItemIconIndex((int)itemType));
		FlushInstancedProperties();
	}

	public void SetObjectImage(EObjectType objectType)
	{
		m_ObjectType = objectType;
		m_IconIndexCell = ((objectType == EObjectType.None || m_AtlasMap == null) ? (-1) : m_AtlasMap.GetObjectIconIndex((int)objectType));
		FlushInstancedProperties();
	}

	public void SetAmountText(int amount)
	{
		m_AmountValueCached = amount;
		FlushInstancedProperties();
	}

	public void SetPriceText(float price)
	{
		m_CurrentPrice = price;
		m_PriceStringCached = GameInstance.GetPriceString(price, useDashAsZero: true);
		m_IsPriceZero = price <= 0f;
		if ((bool)m_PriceZeroWarningIndicator)
		{
			m_PriceZeroWarningIndicator.SetActive(m_IsPriceZero);
		}
		FlushInstancedProperties();
	}

	public void RefreshPriceText()
	{
		SetPriceText(m_CurrentPrice);
	}

	public void SetBrightness(float brightness)
	{
		m_BrightnessMul = Mathf.Lerp(0.024999976f, 1f, brightness);
		FlushInstancedProperties();
	}

	public void SetVisible(bool visible)
	{
		if (m_Visible != visible)
		{
			m_Visible = visible;
			if ((bool)m_InstancedRenderer)
			{
				m_InstancedRenderer.enabled = visible;
			}
			if ((bool)m_PriceZeroWarningIndicator)
			{
				m_PriceZeroWarningIndicator.SetActive(visible && m_IsPriceZero);
			}
		}
	}

	public EItemType GetItemType()
	{
		return m_ItemType;
	}

	public void SetCardData(CardData cardData)
	{
		m_CardData = cardData;
	}

	public CardData GetCardData()
	{
		return m_CardData;
	}

	private void OnEnable()
	{
		if (Application.isPlaying || Application.isMobilePlatform)
		{
			CEventManager.AddListener<CEventPlayer_ItemPriceChanged>(CPlayer_OnItemPriceChanged);
			CEventManager.AddListener<CEventPlayer_CardPriceChanged>(CPlayer_OnCardPriceChanged);
			CEventManager.AddListener<CEventPlayer_OnDayStarted>(OnDayStarted);
			CEventManager.AddListener<CEventPlayer_ScannerRestockUnlocked>(OnScannerRestockUnlocked);
		}
		if ((bool)m_InstancedRenderer)
		{
			m_InstancedRenderer.enabled = m_Visible;
		}
		if ((bool)m_PriceZeroWarningIndicator)
		{
			m_PriceZeroWarningIndicator.SetActive(m_Visible && m_IsPriceZero);
		}
		FlushInstancedProperties();
	}

	private void OnDisable()
	{
		if (Application.isPlaying || Application.isMobilePlatform)
		{
			CEventManager.RemoveListener<CEventPlayer_ItemPriceChanged>(CPlayer_OnItemPriceChanged);
			CEventManager.RemoveListener<CEventPlayer_CardPriceChanged>(CPlayer_OnCardPriceChanged);
			CEventManager.RemoveListener<CEventPlayer_OnDayStarted>(OnDayStarted);
			CEventManager.RemoveListener<CEventPlayer_ScannerRestockUnlocked>(OnScannerRestockUnlocked);
		}
	}

	private void CPlayer_OnItemPriceChanged(CEventPlayer_ItemPriceChanged evt)
	{
		if (m_ItemType == evt.m_ItemType)
		{
			SetPriceText(evt.m_Price);
			SetPriceChecked(isPriceSet: true);
		}
	}

	private void CPlayer_OnCardPriceChanged(CEventPlayer_CardPriceChanged evt)
	{
		if (m_CardData == null || m_CardData.monsterType == EMonsterType.None || CPlayerData.GetCardSaveIndex(m_CardData) != CPlayerData.GetCardSaveIndex(evt.m_CardData) || evt.m_CardData.expansionType != m_CardData.expansionType || evt.m_CardData.cardGrade != m_CardData.cardGrade)
		{
			return;
		}
		if (evt.m_CardData.expansionType == ECardExpansionType.Ghost)
		{
			if (m_CardData.isDestiny == evt.m_CardData.isDestiny)
			{
				SetPriceText(evt.m_Price);
				SetPriceChecked(isPriceSet: true);
			}
		}
		else
		{
			SetPriceText(evt.m_Price);
			SetPriceChecked(isPriceSet: true);
		}
	}

	private void SetPriceChecked(bool isPriceSet)
	{
		if ((bool)m_InteractableCardPriceTag)
		{
			m_InteractableCardPriceTag.SetPriceChecked(isPriceSet);
		}
		else if ((bool)m_InteractablePriceTag)
		{
			m_InteractablePriceTag.SetPriceChecked(isPriceSet);
		}
	}

	private void OnDayStarted(CEventPlayer_OnDayStarted evt)
	{
		SetPriceChecked(isPriceSet: false);
	}

	private void OnScannerRestockUnlocked(CEventPlayer_ScannerRestockUnlocked evt)
	{
		m_ShowBarcode = m_InstancedShowsBarcode && CPlayerData.m_IsScannerRestockUnlocked;
		FlushInstancedProperties();
	}

	private void FlushInstancedProperties()
	{
		if (!(m_InstancedRenderer == null) && !(m_AtlasMap == null))
		{
			if (s_InstancedMpb == null)
			{
				s_InstancedMpb = new MaterialPropertyBlock();
			}
			m_InstancedRenderer.GetPropertyBlock(s_InstancedMpb);
			s_InstancedMpb.SetColor(ID_BGColor, m_BGColor);
			s_InstancedMpb.SetColor(ID_IconBGColor, m_IconBGColor);
			s_InstancedMpb.SetColor(ID_PriceBGColor, m_PriceBGColor);
			float y = (m_ShowIcon ? m_IconBGColor.a : 0f);
			float z = (m_ShowPrice ? m_PriceBGColor.a : 0f);
			s_InstancedMpb.SetVector(ID_Alphas, new Vector4(m_BGColor.a, y, z, 0f));
			s_InstancedMpb.SetFloat(ID_IconIndex, m_IconIndexCell);
			PackPriceSlots(m_PriceStringCached);
			s_InstancedMpb.SetVector(ID_PriceSlots0, new Vector4(m_PriceSlotsBuf[0], m_PriceSlotsBuf[1], m_PriceSlotsBuf[2], m_PriceSlotsBuf[3]));
			s_InstancedMpb.SetVector(ID_PriceSlots1, new Vector4(m_PriceSlotsBuf[4], m_PriceSlotsBuf[5], m_PriceSlotsBuf[6], m_PriceSlotsBuf[7]));
			s_InstancedMpb.SetVector(ID_PriceSlots2, new Vector4(m_PriceSlotsBuf[8], m_PriceSlotsBuf[9], m_PriceSlotsBuf[10], m_PriceSlotsBuf[11]));
			s_InstancedMpb.SetVector(ID_PriceWidths0, new Vector4(m_PriceWidthsBuf[0], m_PriceWidthsBuf[1], m_PriceWidthsBuf[2], m_PriceWidthsBuf[3]));
			s_InstancedMpb.SetVector(ID_PriceWidths1, new Vector4(m_PriceWidthsBuf[4], m_PriceWidthsBuf[5], m_PriceWidthsBuf[6], m_PriceWidthsBuf[7]));
			s_InstancedMpb.SetVector(ID_PriceWidths2, new Vector4(m_PriceWidthsBuf[8], m_PriceWidthsBuf[9], m_PriceWidthsBuf[10], m_PriceWidthsBuf[11]));
			s_InstancedMpb.SetFloat(ID_PriceLength, Mathf.Min(12, (m_PriceStringCached != null) ? m_PriceStringCached.Length : 0));
			PackAmountSlots(m_AmountValueCached);
			s_InstancedMpb.SetVector(ID_AmountSlots, new Vector4(m_AmountSlotsBuf[0], m_AmountSlotsBuf[1], m_AmountSlotsBuf[2], m_AmountSlotsBuf[3]));
			s_InstancedMpb.SetVector(ID_AmountWidths, new Vector4(m_AmountWidthsBuf[0], m_AmountWidthsBuf[1], m_AmountWidthsBuf[2], m_AmountWidthsBuf[3]));
			s_InstancedMpb.SetFloat(ID_AmountLength, Mathf.Min(4, (m_AmountValueCached > 0) ? CountDigits(m_AmountValueCached) : 0));
			float num = 0.5f + m_AmountAnchorOffset.x / 50f;
			float num2 = 0.5f + m_AmountAnchorOffset.y / 25f;
			s_InstancedMpb.SetVector(ID_AmtRect, new Vector4(num - 0.23f, num2 - 0.23f, num + 0.23f, num2 + 0.23f));
			float num3 = 0.5f + m_PriceAnchorOffset.x / 50f;
			float num4 = 0.5f + m_PriceAnchorOffset.y / 25f;
			float num5 = m_PriceHalfSize.x / 50f;
			float num6 = m_PriceHalfSize.y / 25f;
			s_InstancedMpb.SetVector(ID_PriceRect, new Vector4(num3 - num5, num4 - num6, num3 + num5, num4 + num6));
			float num7 = 0.5f + m_BGAnchorOffset.x / 50f;
			float num8 = 0.5f + m_BGAnchorOffset.y / 25f;
			float num9 = m_BGHalfSize.x / 50f;
			float num10 = m_BGHalfSize.y / 25f;
			s_InstancedMpb.SetVector(ID_BGRect, new Vector4(num7 - num9, num8 - num10, num7 + num9, num8 + num10));
			s_InstancedMpb.SetVector(ID_Flags, new Vector4(m_ShowBarcode ? 1f : 0f, m_ShowAmount ? 1f : 0f, m_IsPriceZero ? 1f : 0f, 0f));
			s_InstancedMpb.SetFloat(ID_Brightness, m_BrightnessMul);
			m_InstancedRenderer.SetPropertyBlock(s_InstancedMpb);
		}
	}

	private void PackPriceSlots(string s)
	{
		for (int i = 0; i < m_PriceSlotsBuf.Length; i++)
		{
			m_PriceSlotsBuf[i] = -1f;
		}
		for (int j = 0; j < m_PriceWidthsBuf.Length; j++)
		{
			m_PriceWidthsBuf[j] = 1f;
		}
		if (!string.IsNullOrEmpty(s) && !(m_AtlasMap == null))
		{
			int num = Mathf.Min(s.Length, m_PriceSlotsBuf.Length);
			for (int k = 0; k < num; k++)
			{
				int charIndex = m_AtlasMap.GetCharIndex(s[k]);
				m_PriceSlotsBuf[k] = charIndex;
				m_PriceWidthsBuf[k] = GetCellAdvance(charIndex);
			}
		}
	}

	private void PackAmountSlots(int amount)
	{
		for (int i = 0; i < m_AmountSlotsBuf.Length; i++)
		{
			m_AmountSlotsBuf[i] = -1f;
		}
		for (int j = 0; j < m_AmountWidthsBuf.Length; j++)
		{
			m_AmountWidthsBuf[j] = 1f;
		}
		if (amount > 0 && !(m_AtlasMap == null))
		{
			string text = amount.ToString();
			int num = Mathf.Min(text.Length, m_AmountSlotsBuf.Length);
			for (int k = 0; k < num; k++)
			{
				int charIndex = m_AtlasMap.GetCharIndex(text[k]);
				m_AmountSlotsBuf[k] = charIndex;
				m_AmountWidthsBuf[k] = GetCellAdvance(charIndex);
			}
		}
	}

	private float GetCellAdvance(int cellIdx)
	{
		if (cellIdx < 0 || m_AtlasMap == null || m_AtlasMap.cellAdvance == null || cellIdx >= m_AtlasMap.cellAdvance.Length)
		{
			return 1f;
		}
		float num = m_AtlasMap.cellAdvance[cellIdx];
		if (!(num > 0.01f))
		{
			return 1f;
		}
		return num;
	}

	private static int CountDigits(int n)
	{
		if (n <= 0)
		{
			return 0;
		}
		int num = 0;
		while (n > 0)
		{
			num++;
			n /= 10;
		}
		return num;
	}
}
