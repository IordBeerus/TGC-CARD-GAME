using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Transform))]
[ExecuteAlways]
public class VertexLightProbes : MonoBehaviour
{
	private readonly int lightsMaxAmount = 32;

	private Vector4[] positions = new Vector4[32];

	private Vector4[] colors = new Vector4[32];

	private Color shopLight = Color.white;

	private int currentLightsAmount;

	public List<VertexLightProbe> Probes = new List<VertexLightProbe>();

	public bool IsLightEnabled;

	private void OnDrawGizmos()
	{
		foreach (VertexLightProbe probe in Probes)
		{
			Gizmos.color = probe.LightColor;
			Gizmos.DrawSphere(probe.LightPosition, 0.15f);
			Gizmos.DrawWireSphere(probe.LightPosition, probe.LightRadius);
		}
	}
}
