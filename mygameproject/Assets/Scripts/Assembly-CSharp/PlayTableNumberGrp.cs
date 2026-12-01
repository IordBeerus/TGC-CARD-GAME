using UnityEngine;

public class PlayTableNumberGrp : MonoBehaviour
{
	public MeshRenderer m_SingleDigit;

	public MeshRenderer m_TwoDigitA;

	public MeshRenderer m_TwoDigitB;

	public MeshRenderer m_SingleDigit_Opposite;

	public MeshRenderer m_TwoDigitA_Opposite;

	public MeshRenderer m_TwoDigitB_Opposite;

	private Material m_MatDigitA;

	private Material m_MatDigitB;

	private bool m_HasInit;

	private void Init()
	{
		if (!m_HasInit)
		{
			m_HasInit = true;
			m_MatDigitA = m_TwoDigitA.material;
			m_MatDigitB = m_TwoDigitB.material;
			m_SingleDigit.material = m_MatDigitA;
			m_SingleDigit_Opposite.material = m_MatDigitA;
			m_TwoDigitA.material = m_MatDigitA;
			m_TwoDigitB.material = m_MatDigitB;
			m_TwoDigitA_Opposite.material = m_MatDigitA;
			m_TwoDigitB_Opposite.material = m_MatDigitB;
		}
	}

	public void UpdateDigit(int digit)
	{
		Init();
		if (digit < 0)
		{
			digit = 0;
		}
		else if (digit > 99)
		{
			digit = 99;
		}
		if (digit < 10)
		{
			m_SingleDigit.enabled = true;
			m_SingleDigit_Opposite.enabled = true;
			m_TwoDigitA.enabled = false;
			m_TwoDigitB.enabled = false;
			m_TwoDigitA_Opposite.enabled = false;
			m_TwoDigitB_Opposite.enabled = false;
			m_MatDigitA.mainTextureOffset = GetSingleDigitMatOffset(digit);
		}
		else
		{
			m_SingleDigit.enabled = false;
			m_SingleDigit_Opposite.enabled = false;
			m_TwoDigitA.enabled = true;
			m_TwoDigitB.enabled = true;
			m_TwoDigitA_Opposite.enabled = true;
			m_TwoDigitB_Opposite.enabled = true;
			int num = digit / 10;
			int singleDigit = digit - num * 10;
			m_MatDigitA.mainTextureOffset = GetSingleDigitMatOffset(singleDigit);
			m_MatDigitB.mainTextureOffset = GetSingleDigitMatOffset(num);
		}
	}

	private Vector2 GetSingleDigitMatOffset(int singleDigit)
	{
		float num = 0f;
		float num2 = 0f;
		if (singleDigit > 9)
		{
			singleDigit = 9;
		}
		if (singleDigit > 4)
		{
			num = (float)((singleDigit - 5) % 5) / 5f;
			num2 = 0.5f;
		}
		else
		{
			num = (float)(singleDigit % 5) / 5f;
			num2 = 0f;
		}
		return new Vector2(num, num2);
	}
}
