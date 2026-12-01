using System;
using System.Collections.Generic;
using UnityEngine;

public class DevMultiItemScreenshot : MonoBehaviour
{
	public bool m_StartScreenshot;

	public List<GameObject> m_ObjectList;

	public int m_Index;

	public float m_Timer;

	public float m_Delay = 3f;

	private void Update()
	{
		if (!m_StartScreenshot)
		{
			return;
		}
		m_Timer += Time.deltaTime;
		if (m_Timer > m_Delay)
		{
			for (int i = 0; i < m_ObjectList.Count; i++)
			{
				m_ObjectList[i].SetActive(value: false);
			}
			m_ObjectList[m_Index].SetActive(value: true);
			m_Timer = 0f;
			ScreenCapture.CaptureScreenshot(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/Screenshots/" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + ".png", 2);
			m_Index++;
			if (m_Index >= m_ObjectList.Count)
			{
				m_Index = 0;
				m_StartScreenshot = false;
			}
		}
	}
}
