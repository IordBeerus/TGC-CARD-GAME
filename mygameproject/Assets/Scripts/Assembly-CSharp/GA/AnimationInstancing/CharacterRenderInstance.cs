using System;
using System.Collections.Generic;
using CC;
using UnityEngine;

namespace GA.AnimationInstancing
{
	[AddComponentMenu("GA/Animation Instancing/Character Render Instance")]
	public class CharacterRenderInstance : MonoBehaviour
	{
		private struct LiveBone
		{
			public Transform t;

			public int boneIndex;

			public int depth;

			public Transform[] attachmentCandidates;

			public int candidateCount;

			public int lastChildCount;

			public bool alwaysUpdate;
		}

		private class PieceMirror
		{
			public SkinnedMeshRenderer smr;

			public int pieceIndex;

			public Material[] cachedMaterials;

			public bool cachedEnabled;
		}

		[Tooltip("Which archetype's pieces and skeleton this instance renders.")]
		public BakedCharacterArchetype archetype;

		[Tooltip("Bone-texture + clip metadata for the same archetype.")]
		public BakedAnimationSet animSet;

		public int aniIndex;

		public float curFrame;

		public int preAniIndex = -1;

		public float preAniFrame;

		public float transitionProgress = 1f;

		public float playSpeed = 1f;

		public bool playing = true;

		[Tooltip("Live A/B toggle. When false, the instanced render is suppressed and bone-update LateUpdate is skipped so the Animator (which the bootstrap will re-enable) can drive the original SMR pipeline. Toggled by PerformanceOverlay's 'Animation instancing' switch.")]
		public bool instancingPathActive = true;

		public Vector4 pieceTextureIndices = new Vector4(1f, -1f, -1f, -1f);

		public Color hairTint = new Color(0.058f, 0.033f, 0.017f, 1f);

		[NonSerialized]
		public bool isVisibleThisFrame = true;

		private bool[] m_PieceActive;

		private Material[][] m_PieceMaterials;

		private CharacterRenderMgr.ArchetypeData m_ArchetypeData;

		private readonly List<LiveBone> m_LiveBones = new List<LiveBone>(4);

		private Dictionary<string, Transform> m_BoneTransformCache;

		private bool m_LiveBoneOrderDirty;

		private HashSet<Transform> m_RigBoneTransforms;

		private bool[] m_LiveBoneNeedsUpdate;

		private List<PieceMirror> m_PieceMirrors;

		private readonly List<Material> m_MaterialScratch = new List<Material>(8);

		private float m_TransitionDuration;

		public bool IsRenderable
		{
			get
			{
				if (archetype != null && animSet != null && m_ArchetypeData != null)
				{
					return instancingPathActive;
				}
				return false;
			}
		}

		public CharacterRenderMgr.ArchetypeData ArchetypeData => m_ArchetypeData;

		public float GlobalFrameIndex
		{
			get
			{
				if (m_ArchetypeData == null)
				{
					return 0f;
				}
				return (float)animSet.clips[aniIndex].animationIndex + curFrame;
			}
		}

		public float GlobalPreFrameIndex
		{
			get
			{
				if (m_ArchetypeData == null || preAniIndex < 0)
				{
					return -1f;
				}
				return (float)animSet.clips[preAniIndex].animationIndex + preAniFrame;
			}
		}

		private void OnEnable()
		{
			EnsureBuffersAllocated();
			isVisibleThisFrame = true;
			if (pieceTextureIndices.x <= 0f)
			{
				pieceTextureIndices.x = 1f;
			}
			if (pieceTextureIndices.y == 0f)
			{
				pieceTextureIndices.y = -1f;
			}
			if (pieceTextureIndices.z == 0f)
			{
				pieceTextureIndices.z = -1f;
			}
			if (pieceTextureIndices.w == 0f)
			{
				pieceTextureIndices.w = -1f;
			}
			if (archetype != null)
			{
				m_ArchetypeData = CSingleton<CharacterRenderMgr>.Instance.FindArchetype(archetype);
			}
			CSingleton<CharacterRenderMgr>.Instance.AddInstance(this);
		}

		public void Setup(BakedCharacterArchetype arch, BakedAnimationSet anim)
		{
			archetype = arch;
			animSet = anim;
			EnsureBuffersAllocated();
			if (archetype != null)
			{
				m_ArchetypeData = CSingleton<CharacterRenderMgr>.Instance.FindArchetype(archetype);
			}
			RebuildPieceMirrors();
		}

		public void RebuildPieceMirrors()
		{
			if (archetype == null)
			{
				return;
			}
			EnsureBuffersAllocated();
			SkinnedMeshRenderer[] componentsInChildren = GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
			if (m_PieceMirrors == null)
			{
				m_PieceMirrors = new List<PieceMirror>(componentsInChildren.Length);
			}
			for (int num = m_PieceMirrors.Count - 1; num >= 0; num--)
			{
				PieceMirror pieceMirror = m_PieceMirrors[num];
				if (pieceMirror == null || pieceMirror.smr == null)
				{
					if (pieceMirror != null)
					{
						SetPieceActive(pieceMirror.pieceIndex, active: false);
					}
					m_PieceMirrors.RemoveAt(num);
				}
			}
			HashSet<SkinnedMeshRenderer> hashSet = new HashSet<SkinnedMeshRenderer>();
			for (int i = 0; i < m_PieceMirrors.Count; i++)
			{
				if (m_PieceMirrors[i] != null && m_PieceMirrors[i].smr != null)
				{
					hashSet.Add(m_PieceMirrors[i].smr);
				}
			}
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
			{
				if (skinnedMeshRenderer == null || hashSet.Contains(skinnedMeshRenderer))
				{
					continue;
				}
				int num2 = FindPieceIndex(skinnedMeshRenderer.name);
				if (num2 >= 0)
				{
					bool flag = skinnedMeshRenderer.enabled;
					SetPieceActive(num2, flag);
					if (instancingPathActive)
					{
						skinnedMeshRenderer.forceRenderingOff = true;
					}
					CopyPose component = skinnedMeshRenderer.GetComponent<CopyPose>();
					if (component != null)
					{
						UnityEngine.Object.Destroy(component);
					}
					m_PieceMirrors.Add(new PieceMirror
					{
						smr = skinnedMeshRenderer,
						pieceIndex = num2,
						cachedMaterials = null,
						cachedEnabled = flag
					});
				}
			}
		}

		private void OnDisable()
		{
			if (CSingleton<CharacterRenderMgr>.IsSet && !CSingleton<CharacterRenderMgr>.IsQuitting)
			{
				CSingleton<CharacterRenderMgr>.Instance.RemoveInstance(this);
			}
		}

		private void EnsureBuffersAllocated()
		{
			if (archetype == null)
			{
				return;
			}
			int num = archetype.pieces.Length;
			if (m_PieceActive == null || m_PieceActive.Length != num)
			{
				m_PieceActive = new bool[num];
				CharacterPiece[] pieces = archetype.pieces;
				for (int i = 0; i < num; i++)
				{
					m_PieceActive[i] = pieces[i].sourceKind == PieceKind.Body;
				}
			}
			if (m_PieceMaterials == null || m_PieceMaterials.Length != num)
			{
				m_PieceMaterials = new Material[num][];
			}
		}

		public bool IsPieceActive(int pieceIndex)
		{
			if (m_PieceActive != null && (uint)pieceIndex < (uint)m_PieceActive.Length)
			{
				return m_PieceActive[pieceIndex];
			}
			return false;
		}

		public void SetPieceActive(int pieceIndex, bool active)
		{
			EnsureBuffersAllocated();
			if ((uint)pieceIndex < (uint)m_PieceActive.Length)
			{
				m_PieceActive[pieceIndex] = active;
			}
		}

		public Material GetPieceMaterial(int pieceIndex, int submeshIndex)
		{
			if (m_PieceMaterials != null && (uint)pieceIndex < (uint)m_PieceMaterials.Length)
			{
				Material[] array = m_PieceMaterials[pieceIndex];
				if (array != null && submeshIndex < array.Length && array[submeshIndex] != null)
				{
					return array[submeshIndex];
				}
			}
			Material[] materials = archetype.pieces[pieceIndex].materials;
			if (submeshIndex >= materials.Length)
			{
				return null;
			}
			return materials[submeshIndex];
		}

		public void SetPieceMaterials(int pieceIndex, Material[] perSubmeshOverride)
		{
			EnsureBuffersAllocated();
			if ((uint)pieceIndex < (uint)m_PieceMaterials.Length)
			{
				m_PieceMaterials[pieceIndex] = perSubmeshOverride;
			}
		}

		public bool HasClip(string clipName)
		{
			if (animSet == null || animSet.clips == null || string.IsNullOrEmpty(clipName))
			{
				return false;
			}
			BakedClip[] clips = animSet.clips;
			for (int i = 0; i < clips.Length; i++)
			{
				if (clips[i].name == clipName)
				{
					return true;
				}
			}
			return false;
		}

		public int FindPieceIndex(string sourceRendererName)
		{
			CharacterPiece[] pieces = archetype.pieces;
			for (int i = 0; i < pieces.Length; i++)
			{
				if (pieces[i].sourceRendererName == sourceRendererName)
				{
					return i;
				}
			}
			return -1;
		}

		private int ComputeActiveLiveBones()
		{
			int count = m_LiveBones.Count;
			if (count == 0)
			{
				return 0;
			}
			if (m_LiveBoneNeedsUpdate == null || m_LiveBoneNeedsUpdate.Length < count)
			{
				m_LiveBoneNeedsUpdate = new bool[Mathf.Max(count, 8)];
			}
			EnsureRigBoneSet();
			HashSet<Transform> rigBoneTransforms = m_RigBoneTransforms;
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				LiveBone lb = m_LiveBones[i];
				bool flag = false;
				Transform t = lb.t;
				if (t != null)
				{
					if (lb.alwaysUpdate)
					{
						flag = true;
					}
					else
					{
						int childCount = t.childCount;
						if (childCount != lb.lastChildCount)
						{
							RescanCandidates(ref lb, rigBoneTransforms, childCount);
							m_LiveBones[i] = lb;
						}
						Transform[] attachmentCandidates = lb.attachmentCandidates;
						int candidateCount = lb.candidateCount;
						for (int j = 0; j < candidateCount; j++)
						{
							Transform transform = attachmentCandidates[j];
							if (!(transform == null) && transform.gameObject.activeInHierarchy)
							{
								flag = true;
								break;
							}
						}
					}
				}
				m_LiveBoneNeedsUpdate[i] = flag;
				if (flag)
				{
					num++;
				}
			}
			return num;
		}

		private static void RescanCandidates(ref LiveBone lb, HashSet<Transform> rigSet, int childCount)
		{
			Transform t = lb.t;
			Transform[] array = lb.attachmentCandidates;
			if (array == null || array.Length < childCount)
			{
				array = new Transform[Mathf.Max(childCount, 2)];
			}
			int num = 0;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = t.GetChild(i);
				if (rigSet == null || !rigSet.Contains(child))
				{
					array[num++] = child;
				}
			}
			for (int j = num; j < array.Length; j++)
			{
				array[j] = null;
			}
			lb.attachmentCandidates = array;
			lb.candidateCount = num;
			lb.lastChildCount = childCount;
		}

		private void EnsureRigBoneSet()
		{
			if (m_RigBoneTransforms != null)
			{
				return;
			}
			m_RigBoneTransforms = new HashSet<Transform>();
			if (archetype == null || archetype.boneNames == null)
			{
				return;
			}
			string[] boneNames = archetype.boneNames;
			for (int i = 0; i < boneNames.Length; i++)
			{
				Transform transform = ResolveBoneTransform(boneNames[i]);
				if (transform != null)
				{
					m_RigBoneTransforms.Add(transform);
				}
			}
		}

		public int FindBoneIndex(string boneName)
		{
			if (archetype == null || archetype.boneNames == null)
			{
				return -1;
			}
			string[] boneNames = archetype.boneNames;
			for (int i = 0; i < boneNames.Length; i++)
			{
				if (boneNames[i] == boneName)
				{
					return i;
				}
			}
			return -1;
		}

		public bool EnableCpuBoneUpdate(string boneName, bool alwaysUpdate = false)
		{
			bool flag = animSet != null && animSet.cpuBoneTRS != null && animSet.cpuBoneTRS.Length != 0;
			bool flag2 = animSet != null && animSet.cpuBoneMatrices != null && animSet.cpuBoneMatrices.Length != 0;
			if (animSet == null || (!flag && !flag2))
			{
				Debug.LogWarning("[CharacterRenderInstance:" + base.name + "] EnableCpuBoneUpdate('" + boneName + "') ignored — animSet has no CPU bone data baked. Re-bake with 'Include CPU bones' enabled.", this);
				return false;
			}
			int num = FindBoneIndex(boneName);
			if (num < 0)
			{
				return false;
			}
			for (int i = 0; i < m_LiveBones.Count; i++)
			{
				if (m_LiveBones[i].boneIndex == num)
				{
					return true;
				}
			}
			Transform transform = ResolveBoneTransform(boneName);
			if (transform == null)
			{
				return false;
			}
			m_LiveBones.Add(new LiveBone
			{
				t = transform,
				boneIndex = num,
				depth = ComputeDepth(transform),
				lastChildCount = -1,
				attachmentCandidates = null,
				candidateCount = 0,
				alwaysUpdate = alwaysUpdate
			});
			m_LiveBoneOrderDirty = true;
			return true;
		}

		private static int ComputeDepth(Transform t)
		{
			int num = 0;
			while (t != null && t.parent != null)
			{
				num++;
				t = t.parent;
			}
			return num;
		}

		public void DisableCpuBoneUpdate(string boneName)
		{
			int num = FindBoneIndex(boneName);
			if (num < 0)
			{
				return;
			}
			for (int num2 = m_LiveBones.Count - 1; num2 >= 0; num2--)
			{
				if (m_LiveBones[num2].boneIndex == num)
				{
					m_LiveBones.RemoveAt(num2);
				}
			}
		}

		private Transform ResolveBoneTransform(string boneName)
		{
			if (m_BoneTransformCache == null)
			{
				m_BoneTransformCache = new Dictionary<string, Transform>(128);
				Transform[] componentsInChildren = GetComponentsInChildren<Transform>(includeInactive: true);
				foreach (Transform transform in componentsInChildren)
				{
					if (!m_BoneTransformCache.ContainsKey(transform.name))
					{
						m_BoneTransformCache[transform.name] = transform;
					}
				}
			}
			if (!m_BoneTransformCache.TryGetValue(boneName, out var value))
			{
				return null;
			}
			return value;
		}

		public bool GetBoneLocalPose(int boneIndex, out Vector3 pos, out Quaternion rot)
		{
			if (animSet == null || (uint)boneIndex >= (uint)archetype.boneNames.Length)
			{
				pos = default;
				rot = Quaternion.identity;
				return false;
			}
			BakedBoneTRS[] cpuBoneTRS = animSet.cpuBoneTRS;
			if (cpuBoneTRS != null && cpuBoneTRS.Length != 0)
			{
				SampleClipBoneFractionalTRS(aniIndex, curFrame, boneIndex, out var pos2, out var rot2);
				if (preAniIndex >= 0 && transitionProgress < 1f)
				{
					int frameInt = Mathf.Max(0, Mathf.FloorToInt(preAniFrame));
					SampleClipBoneAtIntTRS(preAniIndex, frameInt, boneIndex, out var pos3, out var rot3);
					float t = 1f - transitionProgress;
					pos = Vector3.LerpUnclamped(pos2, pos3, t);
					rot = Quaternion.Lerp(rot2, rot3, t);
					return true;
				}
				pos = pos2;
				rot = rot2;
				return true;
			}
			if (animSet.cpuBoneMatrices == null || animSet.cpuBoneMatrices.Length == 0)
			{
				pos = default;
				rot = Quaternion.identity;
				return false;
			}
			Matrix4x4 boneLocalMatrix = GetBoneLocalMatrix(boneIndex);
			pos = boneLocalMatrix.GetColumn(3);
			rot = boneLocalMatrix.rotation;
			return true;
		}

		public Matrix4x4 GetBoneLocalMatrix(int boneIndex)
		{
			if (animSet == null)
			{
				return Matrix4x4.identity;
			}
			if ((uint)boneIndex >= (uint)archetype.boneNames.Length)
			{
				return Matrix4x4.identity;
			}
			BakedBoneTRS[] cpuBoneTRS = animSet.cpuBoneTRS;
			if (cpuBoneTRS != null && cpuBoneTRS.Length != 0)
			{
				SampleClipBoneFractionalTRS(aniIndex, curFrame, boneIndex, out var pos, out var rot);
				if (preAniIndex >= 0 && transitionProgress < 1f)
				{
					int frameInt = Mathf.Max(0, Mathf.FloorToInt(preAniFrame));
					SampleClipBoneAtIntTRS(preAniIndex, frameInt, boneIndex, out var pos2, out var rot2);
					float t = 1f - transitionProgress;
					Vector3 pos3 = Vector3.LerpUnclamped(pos, pos2, t);
					Quaternion q = Quaternion.Lerp(rot, rot2, t);
					return Matrix4x4.TRS(pos3, q, Vector3.one);
				}
				return Matrix4x4.TRS(pos, rot, Vector3.one);
			}
			if (animSet.cpuBoneMatrices == null || animSet.cpuBoneMatrices.Length == 0)
			{
				return Matrix4x4.identity;
			}
			Matrix4x4 matrix4x = SampleClipBoneFractional(aniIndex, curFrame, boneIndex);
			if (preAniIndex >= 0 && transitionProgress < 1f)
			{
				int frameInt2 = Mathf.Max(0, Mathf.FloorToInt(preAniFrame));
				Matrix4x4 b = SampleClipBoneAtInt(preAniIndex, frameInt2, boneIndex);
				return LerpTRSMatrix(matrix4x, b, 1f - transitionProgress);
			}
			return matrix4x;
		}

		private void SampleClipBoneFractionalTRS(int clipIdx, float frameFloat, int boneIndex, out Vector3 pos, out Quaternion rot)
		{
			BakedClip bakedClip = animSet.clips[clipIdx];
			int num = archetype.boneNames.Length;
			int num2 = Mathf.FloorToInt(frameFloat);
			if (num2 < 0)
			{
				num2 = 0;
			}
			if (num2 >= bakedClip.totalFrame - 1)
			{
				num2 = bakedClip.totalFrame - 2;
			}
			if (num2 < 0)
			{
				num2 = 0;
			}
			int num3 = Mathf.Min(num2 + 1, bakedClip.totalFrame - 1);
			float t = Mathf.Clamp01(frameFloat - (float)num2);
			int num4 = (bakedClip.animationIndex + num2) * num + boneIndex;
			int num5 = (bakedClip.animationIndex + num3) * num + boneIndex;
			BakedBoneTRS[] cpuBoneTRS = animSet.cpuBoneTRS;
			ref BakedBoneTRS reference = ref cpuBoneTRS[num4];
			ref BakedBoneTRS reference2 = ref cpuBoneTRS[num5];
			pos = Vector3.LerpUnclamped(reference.position, reference2.position, t);
			rot = Quaternion.Lerp(reference.rotation, reference2.rotation, t);
		}

		private void SampleClipBoneAtIntTRS(int clipIdx, int frameInt, int boneIndex, out Vector3 pos, out Quaternion rot)
		{
			BakedClip bakedClip = animSet.clips[clipIdx];
			int num = archetype.boneNames.Length;
			if (frameInt < 0)
			{
				frameInt = 0;
			}
			if (frameInt >= bakedClip.totalFrame)
			{
				frameInt = bakedClip.totalFrame - 1;
			}
			int num2 = (bakedClip.animationIndex + frameInt) * num + boneIndex;
			ref BakedBoneTRS reference = ref animSet.cpuBoneTRS[num2];
			pos = reference.position;
			rot = reference.rotation;
		}

		private Matrix4x4 SampleClipBoneFractional(int clipIdx, float frameFloat, int boneIndex)
		{
			BakedClip bakedClip = animSet.clips[clipIdx];
			int num = archetype.boneNames.Length;
			int num2 = Mathf.FloorToInt(frameFloat);
			if (num2 < 0)
			{
				num2 = 0;
			}
			if (num2 >= bakedClip.totalFrame - 1)
			{
				num2 = bakedClip.totalFrame - 2;
			}
			if (num2 < 0)
			{
				num2 = 0;
			}
			int num3 = Mathf.Min(num2 + 1, bakedClip.totalFrame - 1);
			float t = Mathf.Clamp01(frameFloat - (float)num2);
			int num4 = (bakedClip.animationIndex + num2) * num + boneIndex;
			int num5 = (bakedClip.animationIndex + num3) * num + boneIndex;
			return LerpTRSMatrix(animSet.cpuBoneMatrices[num4], animSet.cpuBoneMatrices[num5], t);
		}

		private Matrix4x4 SampleClipBoneAtInt(int clipIdx, int frameInt, int boneIndex)
		{
			BakedClip bakedClip = animSet.clips[clipIdx];
			int num = archetype.boneNames.Length;
			if (frameInt < 0)
			{
				frameInt = 0;
			}
			if (frameInt >= bakedClip.totalFrame)
			{
				frameInt = bakedClip.totalFrame - 1;
			}
			int num2 = (bakedClip.animationIndex + frameInt) * num + boneIndex;
			return animSet.cpuBoneMatrices[num2];
		}

		public Matrix4x4 GetBoneWorldMatrix(int boneIndex)
		{
			return base.transform.localToWorldMatrix * GetBoneLocalMatrix(boneIndex);
		}

		private static Matrix4x4 LerpTRSMatrix(Matrix4x4 a, Matrix4x4 b, float t)
		{
			Vector3 a2 = a.GetColumn(3);
			Vector3 b2 = b.GetColumn(3);
			return Matrix4x4.TRS(Vector3.Lerp(a2, b2, t), Quaternion.Slerp(a.rotation, b.rotation, t), Vector3.one);
		}

		private void LateUpdate()
		{
			if (!instancingPathActive)
			{
				return;
			}
			int count = m_LiveBones.Count;
			bool flag = animSet != null && ((animSet.cpuBoneTRS != null && animSet.cpuBoneTRS.Length != 0) || (animSet.cpuBoneMatrices != null && animSet.cpuBoneMatrices.Length != 0));
			if (((count > 0) & flag) && isVisibleThisFrame)
			{
				if (m_LiveBoneOrderDirty)
				{
					m_LiveBones.Sort((LiveBone a, LiveBone b) => a.depth.CompareTo(b.depth));
					m_LiveBoneOrderDirty = false;
				}
				if (ComputeActiveLiveBones() > 0)
				{
					Transform obj = base.transform;
					Vector3 position = obj.position;
					Quaternion rotation = obj.rotation;
					Vector3 lossyScale = obj.lossyScale;
					bool flag2 = lossyScale.x == 1f && lossyScale.y == 1f && lossyScale.z == 1f;
					bool[] liveBoneNeedsUpdate = m_LiveBoneNeedsUpdate;
					for (int num = 0; num < count; num++)
					{
						if (liveBoneNeedsUpdate[num])
						{
							LiveBone liveBone = m_LiveBones[num];
							if (!(liveBone.t == null) && GetBoneLocalPose(liveBone.boneIndex, out var pos, out var rot))
							{
								Vector3 position2 = (flag2 ? (position + rotation * pos) : (position + rotation * Vector3.Scale(pos, lossyScale)));
								Quaternion rotation2 = rotation * rot;
								liveBone.t.SetPositionAndRotation(position2, rotation2);
							}
						}
					}
				}
			}
			if (m_PieceMirrors == null)
			{
				return;
			}
			for (int num2 = 0; num2 < m_PieceMirrors.Count; num2++)
			{
				PieceMirror pieceMirror = m_PieceMirrors[num2];
				if (!(pieceMirror.smr == null))
				{
					bool flag3 = pieceMirror.smr.enabled;
					if (flag3 != pieceMirror.cachedEnabled)
					{
						SetPieceActive(pieceMirror.pieceIndex, flag3);
						pieceMirror.cachedEnabled = flag3;
					}
				}
			}
		}

		private static bool MaterialArrayMatches(Material[] cached, List<Material> current)
		{
			if (cached == null)
			{
				return false;
			}
			if (cached.Length != current.Count)
			{
				return false;
			}
			for (int i = 0; i < cached.Length; i++)
			{
				if (cached[i] != current[i])
				{
					return false;
				}
			}
			return true;
		}

		public bool PlayClip(string clipName)
		{
			int num = ResolveClipIndex(clipName);
			if (num < 0)
			{
				return false;
			}
			aniIndex = num;
			curFrame = 0f;
			preAniIndex = -1;
			transitionProgress = 1f;
			playing = true;
			return true;
		}

		public bool CrossFadeClip(string clipName, float duration, float entryFrame = 0f)
		{
			int num = ResolveClipIndex(clipName);
			if (num < 0)
			{
				return false;
			}
			if (num == aniIndex && transitionProgress >= 1f && animSet.clips[num].looping)
			{
				return true;
			}
			preAniIndex = aniIndex;
			preAniFrame = curFrame;
			aniIndex = num;
			BakedClip bakedClip = animSet.clips[num];
			float max = Mathf.Max(0f, (float)bakedClip.totalFrame - 1.0001f);
			curFrame = Mathf.Clamp(entryFrame, 0f, max);
			transitionProgress = ((duration > 0f) ? 0f : 1f);
			m_TransitionDuration = Mathf.Max(0f, duration);
			playing = true;
			return true;
		}

		private int ResolveClipIndex(string clipName)
		{
			if (m_ArchetypeData == null)
			{
				return -1;
			}
			if (!m_ArchetypeData.clipIndexByName.TryGetValue(clipName, out var value))
			{
				return -1;
			}
			return value;
		}

		public void AdvanceTime(float dt)
		{
			if (!playing || m_ArchetypeData == null)
			{
				return;
			}
			BakedClip[] clips = animSet.clips;
			if ((uint)aniIndex >= (uint)clips.Length)
			{
				return;
			}
			BakedClip bakedClip = clips[aniIndex];
			curFrame += dt * (float)bakedClip.fps * playSpeed;
			float num = (float)bakedClip.totalFrame - 1.0001f;
			if (curFrame >= num)
			{
				if (bakedClip.looping)
				{
					curFrame -= num;
				}
				else
				{
					curFrame = num;
				}
			}
			if (transitionProgress < 1f)
			{
				transitionProgress = ((m_TransitionDuration > 0f) ? (transitionProgress + dt / m_TransitionDuration) : 1f);
				if (transitionProgress >= 1f)
				{
					transitionProgress = 1f;
					preAniIndex = -1;
				}
			}
		}
	}
}
