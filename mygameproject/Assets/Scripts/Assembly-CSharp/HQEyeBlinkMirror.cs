using GA;
using UnityEngine;

[DefaultExecutionOrder(150)]
public class HQEyeBlinkMirror : MonoBehaviour
{
	public SkinnedMeshRenderer source;

	public SkinnedMeshRenderer target;

	private int m_LeftSrc = -1;

	private int m_RightSrc = -1;

	private int m_LeftDst = -1;

	private int m_RightDst = -1;

	private bool m_Resolved;

	private void Awake()
	{
		if (!PlatformManager.IsHighEndConsole())
		{
			Object.Destroy(this);
		}
	}

	private void Resolve()
	{
		m_Resolved = true;
		if (source != null && source.sharedMesh != null)
		{
			m_LeftSrc = source.sharedMesh.GetBlendShapeIndex("eyeBlinkLeft");
			m_RightSrc = source.sharedMesh.GetBlendShapeIndex("eyeBlinkRight");
		}
		if (target != null && target.sharedMesh != null)
		{
			m_LeftDst = target.sharedMesh.GetBlendShapeIndex("eyeBlinkLeft");
			m_RightDst = target.sharedMesh.GetBlendShapeIndex("eyeBlinkRight");
		}
	}

	private void LateUpdate()
	{
		if (!m_Resolved)
		{
			Resolve();
		}
		if (!(source == null) && !(target == null))
		{
			if (m_LeftSrc >= 0 && m_LeftDst >= 0)
			{
				target.SetBlendShapeWeight(m_LeftDst, source.GetBlendShapeWeight(m_LeftSrc));
			}
			if (m_RightSrc >= 0 && m_RightDst >= 0)
			{
				target.SetBlendShapeWeight(m_RightDst, source.GetBlendShapeWeight(m_RightSrc));
			}
		}
	}
}
