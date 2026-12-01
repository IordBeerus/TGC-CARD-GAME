using UnityEngine;

public class AspectRatioPositionOffset : MonoBehaviour
{
	public Vector3 m_OffsetAmount;

	public Vector3 m_OffsetLimitMin;

	public Vector3 m_OffsetLimitMax;

	public bool m_IsAlwaysOffset;

	private Vector3 m_OriginalPos;

	private Vector3 m_StartLerpPos;

	private Vector3 m_TargetLerpPos;

	private float m_CompareRatio = -1f;

	private float m_BaseRatio = -1f;

	private float m_OffsetLerpAmount;

	private bool m_IsEnableOffset;

	private void Start()
	{
		m_OriginalPos = base.transform.localPosition;
		m_BaseRatio = 1.7777778f;
	}

	private void Update()
	{
		if (m_IsEnableOffset || m_IsAlwaysOffset)
		{
			float num = (float)Screen.width / (float)Screen.height;
			if (m_CompareRatio != num)
			{
				m_TargetLerpPos = m_OriginalPos + m_OffsetAmount * (m_BaseRatio - num);
				m_TargetLerpPos.x = Mathf.Clamp(m_TargetLerpPos.x, m_OffsetLimitMin.x, m_OffsetLimitMax.x);
				m_TargetLerpPos.y = Mathf.Clamp(m_TargetLerpPos.y, m_OffsetLimitMin.y, m_OffsetLimitMax.y);
				m_TargetLerpPos.z = Mathf.Clamp(m_TargetLerpPos.z, m_OffsetLimitMin.z, m_OffsetLimitMax.z);
				m_CompareRatio = num;
				if (m_IsAlwaysOffset)
				{
					base.transform.localPosition = m_TargetLerpPos;
				}
			}
		}
		else
		{
			m_TargetLerpPos = Vector3.zero;
		}
		if (m_OffsetLerpAmount < 1f)
		{
			m_OffsetLerpAmount += Time.deltaTime * 10f;
			base.transform.localPosition = Vector3.Lerp(m_StartLerpPos, m_TargetLerpPos, m_OffsetLerpAmount);
		}
	}

	public void SetEnableOffset(bool enableOffset)
	{
		m_CompareRatio = 0f;
		m_OffsetLerpAmount = 0f;
		m_IsEnableOffset = enableOffset;
		m_StartLerpPos = base.transform.localPosition;
	}
}
