using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayCardElementDamageDisplay : MonoBehaviour
{
	public Transform m_AnimGrp;

	public Image m_ColorBG;

	public Image m_Icon;

	public TextMeshProUGUI m_PowerText;

	public List<Color> m_ElementBGColorList;

	public List<Sprite> m_ElementIconSpriteList;

	public Vector3 m_PosOffset = Vector3.zero;

	public Vector3 m_RotOffset = Vector3.zero;

	public Transform m_FollowRotation;

	private Transform m_FollowTransform;

	private void Update()
	{
		if ((bool)m_FollowTransform)
		{
			base.transform.position = m_FollowTransform.position;
		}
	}

	public void ShowElementPower(int elementIndex, int power, int boostedPower, Transform followTarget, bool isEnemy = false)
	{
		m_Icon.sprite = m_ElementIconSpriteList[elementIndex];
		m_ColorBG.color = m_ElementBGColorList[elementIndex];
		if ((bool)followTarget)
		{
			if (boostedPower > 0)
			{
				m_PowerText.text = power + "<color=#FFE800>+" + boostedPower + "</color>";
			}
			else
			{
				m_PowerText.text = power.ToString();
			}
			m_FollowTransform = followTarget;
			base.transform.position = m_FollowTransform.position;
			base.transform.rotation = m_FollowRotation.rotation;
			Quaternion localRotation = base.transform.localRotation;
			Vector3 eulerAngles = localRotation.eulerAngles;
			eulerAngles += m_RotOffset;
			localRotation.eulerAngles = eulerAngles;
			base.transform.localRotation = localRotation;
			m_AnimGrp.transform.localPosition = m_PosOffset;
			if (isEnemy)
			{
				m_AnimGrp.transform.localPosition = m_PosOffset * -1f;
			}
		}
		base.gameObject.SetActive(value: true);
	}

	public void HideUI()
	{
		m_FollowTransform = null;
		base.gameObject.SetActive(value: false);
	}
}
