using GA;
using TMPro;
using UnityEngine;

public class CameraPhoneModeUIScreen : MonoBehaviour
{
	public GameObject m_ScreenGrp;

	public GameObject m_Flash;

	public Animation m_Anim;

	public GameObject m_Grid;

	public Transform m_TiltIndicatorCenterGrp;

	public Transform m_ZoomIndicator;

	public Transform m_ZoomIndicatorStartPos;

	public Transform m_ZoomIndicatorEndPos;

	private Quaternion m_TiltIndicatorRot;

	private Vector3 m_TiltIndicatorRotEuler;

	public TextMeshProUGUI m_PhotoCounterText;

	public void Awake()
	{
		m_Flash.SetActive(value: false);
	}

	public void OpenScreen()
	{
		UpdatePhotoCounter();
		m_ScreenGrp.SetActive(value: true);
		m_Anim.Play("CameraPhotoOpenScreen");
	}

	public void FadeToBlack()
	{
		m_Anim.Play("CameraPhotoCloseScreen");
	}

	public void CloseScreen()
	{
		if (PlatformManager.Instance.UseNativeSaves() && !PlatformManager.Instance.UseNativeGallery())
		{
			PlatformManager.Instance.ScreenshotStorage.Flush();
		}
		m_ScreenGrp.SetActive(value: false);
	}

	public void ShowFlash()
	{
		m_Flash.SetActive(value: false);
		m_Flash.SetActive(value: true);
		UpdatePhotoCounter();
		SoundManager.PlayAudio("SFX_TakePhoto");
	}

	public void ToggleGridVisibility()
	{
		m_Grid.SetActive(!m_Grid.activeSelf);
	}

	public void UpdateZoomValue(float value)
	{
		float t = (value - 5f) / 115f;
		m_ZoomIndicator.transform.localPosition = Vector3.Lerp(m_ZoomIndicatorStartPos.localPosition, m_ZoomIndicatorEndPos.localPosition, t);
	}

	public void UpdateTwistValue(float value)
	{
		float t = (value + 30f) / 60f;
		m_TiltIndicatorRot = m_TiltIndicatorCenterGrp.localRotation;
		m_TiltIndicatorRotEuler = m_TiltIndicatorRot.eulerAngles;
		m_TiltIndicatorRotEuler.z = Mathf.Lerp(-86f, 86f, t);
		m_TiltIndicatorRot.eulerAngles = m_TiltIndicatorRotEuler;
		m_TiltIndicatorCenterGrp.localRotation = m_TiltIndicatorRot;
	}

	private void UpdatePhotoCounter()
	{
		if (PlatformManager.Instance.UseNativeSaves() && !PlatformManager.Instance.UseNativeGallery())
		{
			int count = PlatformManager.Instance.ScreenshotStorage.Count;
			int num = 100;
			m_PhotoCounterText.text = count + "/" + num;
			float num2 = (float)count / (float)num;
			if (num2 >= 0.95f)
			{
				m_PhotoCounterText.color = Color.red;
			}
			else if (num2 >= 0.85f)
			{
				m_PhotoCounterText.color = Color.yellow;
			}
			else
			{
				m_PhotoCounterText.color = Color.white;
			}
		}
		else
		{
			m_PhotoCounterText.text = string.Empty;
		}
	}
}
