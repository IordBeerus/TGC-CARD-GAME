using System.Collections;
using System.Collections.Generic;
using GA;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CameraPhotoGalleryScreen : UIScreenBase
{
	public PhotoGalleryFullScreen m_PhotoGalleryFullScreen;

	public TextMeshProUGUI m_PageText;

	public TextMeshProUGUI m_FileNameText;

	public Button m_NextPageBtn;

	public Button m_PreviousPageBtn;

	public Button m_NextTenPageBtn;

	public Button m_PreviousTenPageBtn;

	public RawImage m_RawImage;

	public RawImage m_FullSizeImage;

	public Animation m_FullSizeImageAnim;

	public Animation m_FullSizeBlackBGAnim;

	public RectTransform m_RectTransform;

	public RectTransform m_FullSizeRectTransform;

	public Texture2D m_DefaultTexture;

	public GameObject m_NoPhotoText;

	private bool m_IsLoadingImage;

	public List<string> m_FilePathList = new List<string>();

	private int m_PageIndex;

	private int m_PageMaxIndex;

	private int m_LastLoadedTexturesListCount;

	private Texture2D m_CurrentTexture;

	private Vector2 m_CurrentDimension;

	private string m_CurrentFileName;

	private Coroutine m_LoadRoutine;

	protected override void OnOpenScreen()
	{
		base.OnOpenScreen();
		m_FullSizeImage.gameObject.SetActive(value: false);
		m_FullSizeBlackBGAnim.gameObject.SetActive(value: false);
		RefreshScreenshotFileList();
		if (m_FilePathList.Count != m_LastLoadedTexturesListCount)
		{
			m_FileNameText.text = "";
			DestroyCurrentTexture();
		}
		if (m_PageIndex < 0)
		{
			m_PageIndex = 0;
		}
		if (m_PageIndex > m_PageMaxIndex)
		{
			m_PageIndex = m_PageMaxIndex;
		}
		StartLoad();
		EvaluateUI();
	}

	protected override void OnCloseScreen()
	{
		if (PlatformManager.Instance.UseNativeSaves() && !PlatformManager.Instance.UseNativeGallery())
		{
			PlatformManager.Instance.ScreenshotStorage.Flush();
		}
		if (m_LoadRoutine != null)
		{
			StopCoroutine(m_LoadRoutine);
		}
		DestroyCurrentTexture();
		m_LastLoadedTexturesListCount = m_FilePathList.Count;
		base.OnCloseScreen();
	}

	private void SetPage(int newIndex)
	{
		m_PageIndex = Mathf.Clamp(newIndex, 0, m_PageMaxIndex);
		StartLoad();
		EvaluateUI();
	}

	public void OnPressNextPage()
	{
		SetPage(m_PageIndex + 1);
	}

	public void OnPressPreviousPage()
	{
		SetPage(m_PageIndex - 1);
	}

	public void OnPressNextTenPage()
	{
		SetPage(m_PageIndex + 10);
	}

	public void OnPressPreviousTenPage()
	{
		SetPage(m_PageIndex - 10);
	}

	public void OnPressFullScreen()
	{
		if (!(m_CurrentTexture == null))
		{
			OpenChildScreen(m_PhotoGalleryFullScreen);
			m_FullSizeImage.texture = m_RawImage.texture;
			m_FullSizeRectTransform.sizeDelta = m_RectTransform.sizeDelta;
			m_FullSizeImage.gameObject.SetActive(value: true);
			m_FullSizeBlackBGAnim.gameObject.SetActive(value: true);
			m_FullSizeImageAnim.Stop();
			m_FullSizeImageAnim.Play("PhotoGalleryImageFullScreenEnter");
			m_FullSizeBlackBGAnim.Stop();
			m_FullSizeBlackBGAnim.Play("PhotoGalleryImageFullScreenEnter");
		}
	}

	public void ExitFullScreenMode()
	{
		m_FullSizeImageAnim.Stop();
		m_FullSizeImageAnim.Play("PhotoGalleryImageFullScreenExit");
		m_FullSizeBlackBGAnim.Stop();
		m_FullSizeBlackBGAnim.Play("PhotoGalleryImageFullScreenExit");
	}

	public void OnPressDelete()
	{
		if (m_FilePathList.Count != 0)
		{
			ScreenshotController.DeleteScreenshot(m_FilePathList[m_PageIndex]);
			DestroyCurrentTexture();
			m_FilePathList = ScreenshotController.GetScreenshotPaths();
			m_PageMaxIndex = m_FilePathList.Count - 1;
			if (m_PageMaxIndex < 0)
			{
				m_PageMaxIndex = 0;
			}
			if (m_PageIndex > m_PageMaxIndex)
			{
				m_PageIndex = m_PageMaxIndex;
			}
			StartLoad();
			EvaluateUI();
		}
	}

	private void StartLoad()
	{
		if (m_LoadRoutine != null)
		{
			StopCoroutine(m_LoadRoutine);
		}
		m_LoadRoutine = StartCoroutine(LoadNextImageScreenshot());
	}

	private void DestroyCurrentTexture()
	{
		if (m_CurrentTexture != null)
		{
			Object.Destroy(m_CurrentTexture);
			m_CurrentTexture = null;
		}
	}

	private void EvaluateUI()
	{
		m_PageText.text = m_PageIndex + 1 + " / " + (m_PageMaxIndex + 1);
		if (m_FilePathList.Count == 0)
		{
			m_NoPhotoText.SetActive(value: true);
			m_RawImage.texture = m_DefaultTexture;
			m_FileNameText.text = "-";
			m_PageText.text = "0/0";
			m_PreviousPageBtn.interactable = false;
			m_PreviousTenPageBtn.interactable = false;
			m_NextPageBtn.interactable = false;
			m_NextTenPageBtn.interactable = false;
		}
		else
		{
			m_NoPhotoText.SetActive(value: false);
			m_PreviousPageBtn.interactable = m_PageIndex > 0;
			m_PreviousTenPageBtn.interactable = m_PageIndex > 0;
			m_NextPageBtn.interactable = m_PageIndex < m_PageMaxIndex;
			m_NextTenPageBtn.interactable = m_PageIndex < m_PageMaxIndex;
		}
	}

	private void UpdateImage()
	{
		if (!(m_CurrentTexture == null))
		{
			m_RawImage.texture = m_CurrentTexture;
			m_RectTransform.sizeDelta = m_CurrentDimension;
			m_FileNameText.text = m_CurrentFileName;
		}
	}

	private void RefreshScreenshotFileList()
	{
		m_FilePathList = ScreenshotController.GetScreenshotPaths();
		m_PageMaxIndex = m_FilePathList.Count - 1;
		if (m_PageMaxIndex < 0)
		{
			m_PageMaxIndex = 0;
		}
		if (m_PageIndex < 0)
		{
			m_PageIndex = 0;
		}
		if (m_PageIndex > m_PageMaxIndex)
		{
			m_PageIndex = m_PageMaxIndex;
		}
	}

	private IEnumerator LoadNextImageScreenshot()
	{
		m_IsLoadingImage = true;
		int requestedPage = m_PageIndex;
		if (requestedPage < m_FilePathList.Count)
		{
			ScreenshotData result = null;
			yield return ScreenshotController.LoadScreenshotAtIndex(m_FilePathList, requestedPage, (ScreenshotData data) =>
			{
				result = data;
			});
			if (requestedPage != m_PageIndex)
			{
				yield break;
			}
			if (result != null)
			{
				Texture2D currentTexture = m_CurrentTexture;
				m_CurrentTexture = result.Texture;
				m_CurrentDimension = result.DisplaySize;
				m_CurrentFileName = result.FileName;
				UpdateImage();
				if (currentTexture != null)
				{
					Object.Destroy(currentTexture);
				}
			}
		}
		m_IsLoadingImage = false;
	}
}
