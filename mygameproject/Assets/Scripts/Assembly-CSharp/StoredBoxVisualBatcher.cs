using System.Collections.Generic;
using UnityEngine;

public class StoredBoxVisualBatcher : MonoBehaviour
{
	private struct RendererSnapshot
	{
		public Mesh mesh;

		public int subMeshIndex;

		public Material material;

		public Matrix4x4 localMatrix;
	}

	private List<RendererSnapshot> m_BigBoxSnapshots = new List<RendererSnapshot>();

	private List<RendererSnapshot> m_SmallBoxSnapshots = new List<RendererSnapshot>();

	private HashSet<ShelfCompartment> m_DirtyCompartments = new HashSet<ShelfCompartment>();

	private HashSet<ShelfCompartment> m_MovingCompartments = new HashSet<ShelfCompartment>();

	private Dictionary<ShelfCompartment, Matrix4x4[]> m_BigMatrices = new Dictionary<ShelfCompartment, Matrix4x4[]>();

	private Dictionary<ShelfCompartment, Matrix4x4[]> m_SmallMatrices = new Dictionary<ShelfCompartment, Matrix4x4[]>();

	private static readonly Matrix4x4[] s_DrawBuffer = new Matrix4x4[1023];

	private bool m_SnapshotBuilt;

	public static StoredBoxVisualBatcher Instance { get; private set; }

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			Instance = this;
		}
	}

	private void OnDestroy()
	{
		if (Instance == this)
		{
			Instance = null;
		}
	}

	public static void MarkDirty(ShelfCompartment compartment)
	{
		if (!(Instance == null) && !(compartment == null))
		{
			Instance.m_DirtyCompartments.Add(compartment);
		}
	}

	public static void RebuildImmediate(ShelfCompartment compartment)
	{
		if (!(Instance == null) && !(compartment == null))
		{
			Instance.EnsureSnapshots();
			Instance.RebuildCompartmentMatrices(compartment);
			Instance.m_DirtyCompartments.Remove(compartment);
		}
	}

	public static void OnCompartmentDestroyed(ShelfCompartment compartment)
	{
		if (!(Instance == null) && !(compartment == null))
		{
			Instance.m_BigMatrices.Remove(compartment);
			Instance.m_SmallMatrices.Remove(compartment);
			Instance.m_DirtyCompartments.Remove(compartment);
			Instance.m_MovingCompartments.Remove(compartment);
		}
	}

	public static void SetShelfMoving(ShelfCompartment compartment, bool moving)
	{
		if (!(Instance == null) && !(compartment == null))
		{
			if (moving)
			{
				Instance.m_MovingCompartments.Add(compartment);
				Instance.m_DirtyCompartments.Remove(compartment);
			}
			else
			{
				Instance.m_MovingCompartments.Remove(compartment);
				Instance.m_DirtyCompartments.Add(compartment);
			}
		}
	}

	private void EnsureSnapshots()
	{
		if (!m_SnapshotBuilt && !(CSingleton<RestockManager>.Instance == null))
		{
			InteractablePackagingBox_Item packageBoxPrefab = RestockManager.GetPackageBoxPrefab(isBigBox: true);
			InteractablePackagingBox_Item packageBoxPrefab2 = RestockManager.GetPackageBoxPrefab(isBigBox: false);
			if (!(packageBoxPrefab == null) && !(packageBoxPrefab2 == null))
			{
				CaptureClosedBoxSnapshots(packageBoxPrefab, m_BigBoxSnapshots);
				CaptureClosedBoxSnapshots(packageBoxPrefab2, m_SmallBoxSnapshots);
				m_SnapshotBuilt = true;
			}
		}
	}

	private static void CaptureClosedBoxSnapshots(InteractablePackagingBox_Item prefab, List<RendererSnapshot> outList)
	{
		outList.Clear();
		if (prefab == null || prefab.m_ClosedBox == null)
		{
			return;
		}
		Transform transform = prefab.transform;
		MeshRenderer[] componentsInChildren = prefab.m_ClosedBox.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			MeshFilter component = componentsInChildren[i].GetComponent<MeshFilter>();
			if (component == null || component.sharedMesh == null)
			{
				continue;
			}
			Matrix4x4 localMatrix = transform.worldToLocalMatrix * componentsInChildren[i].transform.localToWorldMatrix;
			Material[] sharedMaterials = componentsInChildren[i].sharedMaterials;
			int num = Mathf.Min(component.sharedMesh.subMeshCount, (sharedMaterials != null) ? sharedMaterials.Length : 0);
			for (int j = 0; j < num; j++)
			{
				if (!(sharedMaterials[j] == null))
				{
					outList.Add(new RendererSnapshot
					{
						mesh = component.sharedMesh,
						subMeshIndex = j,
						material = sharedMaterials[j],
						localMatrix = localMatrix
					});
				}
			}
		}
	}

	private void LateUpdate()
	{
		EnsureSnapshots();
		if (!m_SnapshotBuilt)
		{
			return;
		}
		if (m_DirtyCompartments.Count > 0)
		{
			foreach (ShelfCompartment dirtyCompartment in m_DirtyCompartments)
			{
				RebuildCompartmentMatrices(dirtyCompartment);
			}
			m_DirtyCompartments.Clear();
		}
		if (m_MovingCompartments.Count > 0)
		{
			foreach (ShelfCompartment movingCompartment in m_MovingCompartments)
			{
				RebuildCompartmentMatrices(movingCompartment);
			}
		}
		if (m_BigBoxSnapshots.Count > 0)
		{
			DrawVariant(m_BigMatrices, m_BigBoxSnapshots);
		}
		if (m_SmallBoxSnapshots.Count > 0)
		{
			DrawVariant(m_SmallMatrices, m_SmallBoxSnapshots);
		}
	}

	private void RebuildCompartmentMatrices(ShelfCompartment comp)
	{
		if (comp == null)
		{
			return;
		}
		int storedBoxRecordCount = comp.GetStoredBoxRecordCount();
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < storedBoxRecordCount; i++)
		{
			if (comp.PeekStoredBoxRecord(i).isBigBox)
			{
				num++;
			}
			else
			{
				num2++;
			}
		}
		Matrix4x4[] array = null;
		Matrix4x4[] array2 = null;
		if (num > 0)
		{
			array = new Matrix4x4[num];
		}
		if (num2 > 0)
		{
			array2 = new Matrix4x4[num2];
		}
		int num3 = 0;
		int num4 = 0;
		for (int j = 0; j < storedBoxRecordCount; j++)
		{
			Transform slotTransform = comp.GetSlotTransform(j);
			if (slotTransform == null)
			{
				continue;
			}
			Matrix4x4 matrix4x = Matrix4x4.TRS(slotTransform.position, slotTransform.rotation, slotTransform.lossyScale);
			if (comp.PeekStoredBoxRecord(j).isBigBox)
			{
				if (num3 < num)
				{
					array[num3++] = matrix4x;
				}
			}
			else if (num4 < num2)
			{
				array2[num4++] = matrix4x;
			}
		}
		if (num > 0)
		{
			m_BigMatrices[comp] = array;
		}
		else
		{
			m_BigMatrices.Remove(comp);
		}
		if (num2 > 0)
		{
			m_SmallMatrices[comp] = array2;
		}
		else
		{
			m_SmallMatrices.Remove(comp);
		}
	}

	private void DrawVariant(Dictionary<ShelfCompartment, Matrix4x4[]> matrixMap, List<RendererSnapshot> snapshots)
	{
		for (int i = 0; i < snapshots.Count; i++)
		{
			RendererSnapshot rendererSnapshot = snapshots[i];
			int num = 0;
			foreach (KeyValuePair<ShelfCompartment, Matrix4x4[]> item in matrixMap)
			{
				Matrix4x4[] value = item.Value;
				if (value == null)
				{
					continue;
				}
				for (int j = 0; j < value.Length; j++)
				{
					s_DrawBuffer[num++] = value[j] * rendererSnapshot.localMatrix;
					if (num == s_DrawBuffer.Length)
					{
						Graphics.DrawMeshInstanced(rendererSnapshot.mesh, rendererSnapshot.subMeshIndex, rendererSnapshot.material, s_DrawBuffer, num);
						num = 0;
					}
				}
			}
			if (num > 0)
			{
				Graphics.DrawMeshInstanced(rendererSnapshot.mesh, rendererSnapshot.subMeshIndex, rendererSnapshot.material, s_DrawBuffer, num);
			}
		}
	}
}
