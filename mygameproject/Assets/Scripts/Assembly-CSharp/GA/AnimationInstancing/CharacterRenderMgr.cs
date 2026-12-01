using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GA.AnimationInstancing
{
	[AddComponentMenu("GA/Animation Instancing/Character Render Mgr")]
	[DefaultExecutionOrder(100)]
	public class CharacterRenderMgr : CSingleton<CharacterRenderMgr>
	{
		public class ArchetypeData
		{
			public BakedCharacterArchetype archetype;

			public BakedAnimationSet anim;

			public Texture2D boneTexture;

			public int blockWidth;

			public int blockHeight;

			public int textureWidth;

			public int textureHeight;

			public Dictionary<string, int> clipIndexByName;

			public int[] cachedMeshIds;

			public int archetypeInstanceId;
		}

		private readonly struct CloneKey : IEquatable<CloneKey>
		{
			public readonly int sourceId;

			public readonly int archetypeId;

			public CloneKey(Material src, BakedCharacterArchetype arch)
			{
				sourceId = src.GetInstanceID();
				archetypeId = ((arch != null) ? arch.GetInstanceID() : 0);
			}

			public CloneKey(int srcInstanceId, int archetypeInstanceId)
			{
				sourceId = srcInstanceId;
				archetypeId = archetypeInstanceId;
			}

			public bool Equals(CloneKey other)
			{
				if (sourceId == other.sourceId)
				{
					return archetypeId == other.archetypeId;
				}
				return false;
			}

			public override bool Equals(object o)
			{
				if (o is CloneKey other)
				{
					return Equals(other);
				}
				return false;
			}

			public override int GetHashCode()
			{
				return (sourceId * 397) ^ archetypeId;
			}
		}

		private struct BatchKey : IEquatable<BatchKey>
		{
			public int meshId;

			public int subMesh;

			public int materialId;

			public Mesh mesh;

			public Material material;

			public bool Equals(BatchKey other)
			{
				if (meshId == other.meshId && subMesh == other.subMesh)
				{
					return materialId == other.materialId;
				}
				return false;
			}

			public override bool Equals(object o)
			{
				if (o is BatchKey other)
				{
					return Equals(other);
				}
				return false;
			}

			public override int GetHashCode()
			{
				return (((meshId * 397) ^ subMesh) * 397) ^ materialId;
			}
		}

		private class BatchBuffers
		{
			public List<Matrix4x4> worldMatrices = new List<Matrix4x4>(128);

			public List<float> frameIndices = new List<float>(128);

			public List<float> preFrameIndices = new List<float>(128);

			public List<float> transitionProgresses = new List<float>(128);

			public List<float> skinIdx = new List<float>(128);

			public List<float> beardIdx = new List<float>(128);

			public List<float> eyebrowIdx = new List<float>(128);

			public List<float> hairShadowIdx = new List<float>(128);

			public List<float> hairTintR = new List<float>(128);

			public List<float> hairTintG = new List<float>(128);

			public List<float> hairTintB = new List<float>(128);

			public MaterialPropertyBlock mpb = new MaterialPropertyBlock();
		}

		private readonly Dictionary<BakedCharacterArchetype, ArchetypeData> m_Archetypes = new Dictionary<BakedCharacterArchetype, ArchetypeData>();

		private readonly List<CharacterRenderInstance> m_Instances = new List<CharacterRenderInstance>(128);

		private readonly Dictionary<CloneKey, Material> m_InstancedMaterialCache = new Dictionary<CloneKey, Material>();

		private const string KW_BoneTextureInstancing = "_USE_BONE_TEXTURE_INSTANCING";

		[Header("Frustum culling")]
		[Tooltip("Skip BinInstance + LiveBones for customers outside the main camera's frustum. Disable for split-screen / multi-camera.")]
		public bool enableFrustumCulling = true;

		[Tooltip("Half-extents of each customer's cull AABB. Increase if customers pop in/out with arms above their head at screen edges.")]
		public Vector3 cullBoundsExtents = new Vector3(1f, 1f, 1f);

		[Tooltip("Offset from transform.position to AABB center. Customer transforms sit at the feet; lift ~1 m to center on the body.")]
		public Vector3 cullBoundsOffset = new Vector3(0f, 1f, 0f);

		[Tooltip("Explicit camera to cull against. Empty = auto-resolve via InteractionPlayerController.m_Cam, falling back to Camera.main.")]
		public Camera cullCameraOverride;

		public static ShadowCastingMode s_ShadowCastingMode = ShadowCastingMode.On;

		private Plane[] m_CullPlanes = new Plane[6];

		private Camera m_CullCamera;

		private static readonly int ID_frameIndex = Shader.PropertyToID("frameIndex");

		private static readonly int ID_preFrameIndex = Shader.PropertyToID("preFrameIndex");

		private static readonly int ID_transitionProgress = Shader.PropertyToID("transitionProgress");

		private static readonly int ID_SkinIdx = Shader.PropertyToID("_SkinIdx");

		private static readonly int ID_BeardIdx = Shader.PropertyToID("_BeardIdx");

		private static readonly int ID_EyebrowIdx = Shader.PropertyToID("_EyebrowIdx");

		private static readonly int ID_HairShadowIdx = Shader.PropertyToID("_HairShadowIdx");

		private static readonly int ID_HairTintR = Shader.PropertyToID("_HairTintR");

		private static readonly int ID_HairTintG = Shader.PropertyToID("_HairTintG");

		private static readonly int ID_HairTintB = Shader.PropertyToID("_HairTintB");

		private readonly Dictionary<int, bool> m_GASkinningCache = new Dictionary<int, bool>();

		private readonly Dictionary<CloneKey, int> m_ClonedMaterialIdCache = new Dictionary<CloneKey, int>();

		private static Texture2DArray s_FallbackArray;

		private readonly Dictionary<BatchKey, BatchBuffers> m_Batches = new Dictionary<BatchKey, BatchBuffers>();

		private readonly Stack<BatchBuffers> m_BufferPool = new Stack<BatchBuffers>();

		private const int MaxInstancesPerBatch = 511;

		private float[] m_FrameScratch = new float[511];

		private float[] m_PreFrameScratch = new float[511];

		private float[] m_TransScratch = new float[511];

		private Matrix4x4[] m_MatrixScratch = new Matrix4x4[511];

		private float[] m_SkinIdxScratch = new float[511];

		private float[] m_BeardIdxScratch = new float[511];

		private float[] m_EyebrowIdxScratch = new float[511];

		private float[] m_HairShadowIdxScratch = new float[511];

		private float[] m_HairTintRScratch = new float[511];

		private float[] m_HairTintGScratch = new float[511];

		private float[] m_HairTintBScratch = new float[511];

		private static Texture2DArray FallbackArray
		{
			get
			{
				if (s_FallbackArray == null)
				{
					s_FallbackArray = new Texture2DArray(1, 1, 16, TextureFormat.RGBA32, mipChain: false, linear: false)
					{
						name = "_GA_FallbackArray",
						wrapMode = TextureWrapMode.Clamp,
						filterMode = FilterMode.Bilinear
					};
					Color32[] colors = new Color32[1]
					{
						new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue)
					};
					for (int i = 0; i < 16; i++)
					{
						s_FallbackArray.SetPixels32(colors, i, 0);
					}
					s_FallbackArray.Apply(updateMipmaps: false, makeNoLongerReadable: true);
				}
				return s_FallbackArray;
			}
		}

		private Material GetOrCreateInstancedMaterial(Material src, ArchetypeData arch)
		{
			if (src == null)
			{
				return null;
			}
			CloneKey key = new CloneKey(src, arch?.archetype);
			if (m_InstancedMaterialCache.TryGetValue(key, out var value) && value != null)
			{
				return value;
			}
			value = new Material(src)
			{
				name = src.name + " (BoneTex / " + ((arch != null) ? arch.archetype.name : "noArch") + ")"
			};
			value.EnableKeyword("_USE_BONE_TEXTURE_INSTANCING");
			value.enableInstancing = true;
			if (arch != null)
			{
				if (arch.boneTexture != null)
				{
					value.SetTexture("_boneTexture", arch.boneTexture);
				}
				value.SetInt("_boneTextureWidth", arch.textureWidth);
				value.SetInt("_boneTextureHeight", arch.textureHeight);
				value.SetInt("_boneTextureBlockWidth", arch.blockWidth);
				value.SetInt("_boneTextureBlockHeight", arch.blockHeight);
				CharacterTextureAtlas characterTextureAtlas = ((arch.archetype != null) ? arch.archetype.textureAtlas : null);
				Texture2DArray value2 = ((characterTextureAtlas != null && characterTextureAtlas.skinArray != null) ? characterTextureAtlas.skinArray : FallbackArray);
				Texture2DArray value3 = ((characterTextureAtlas != null && characterTextureAtlas.beardArray != null) ? characterTextureAtlas.beardArray : FallbackArray);
				Texture2DArray value4 = ((characterTextureAtlas != null && characterTextureAtlas.eyebrowArray != null) ? characterTextureAtlas.eyebrowArray : FallbackArray);
				Texture2DArray value5 = ((characterTextureAtlas != null && characterTextureAtlas.hairArray != null) ? characterTextureAtlas.hairArray : FallbackArray);
				value.SetTexture("_Skin_TexArray", value2);
				value.SetTexture("_Beard_TexArray", value3);
				value.SetTexture("_Eyebrow_TexArray", value4);
				value.SetTexture("_Hair_TexArray", value5);
			}
			m_InstancedMaterialCache[key] = value;
			m_ClonedMaterialIdCache[key] = value.GetInstanceID();
			return value;
		}

		public ArchetypeData RegisterArchetype(BakedCharacterArchetype archetype, BakedAnimationSet anim)
		{
			if (m_Archetypes.TryGetValue(archetype, out var value))
			{
				return value;
			}
			ArchetypeData archetypeData = new ArchetypeData
			{
				archetype = archetype,
				anim = anim,
				boneTexture = anim.boneTexture,
				blockWidth = anim.blockWidth,
				blockHeight = anim.blockHeight,
				textureWidth = anim.textureWidth,
				textureHeight = anim.textureHeight,
				clipIndexByName = new Dictionary<string, int>(anim.clips.Length),
				archetypeInstanceId = archetype.GetInstanceID()
			};
			for (int i = 0; i < anim.clips.Length; i++)
			{
				archetypeData.clipIndexByName[anim.clips[i].name] = i;
			}
			CharacterPiece[] pieces = archetype.pieces;
			archetypeData.cachedMeshIds = new int[(pieces != null) ? pieces.Length : 0];
			for (int j = 0; j < archetypeData.cachedMeshIds.Length; j++)
			{
				archetypeData.cachedMeshIds[j] = ((pieces[j].mesh != null) ? pieces[j].mesh.GetInstanceID() : 0);
			}
			m_Archetypes.Add(archetype, archetypeData);
			return archetypeData;
		}

		public ArchetypeData FindArchetype(BakedCharacterArchetype archetype)
		{
			if (!m_Archetypes.TryGetValue(archetype, out var value))
			{
				return null;
			}
			return value;
		}

		public void AddInstance(CharacterRenderInstance instance)
		{
			m_Instances.Add(instance);
		}

		public void RemoveInstance(CharacterRenderInstance instance)
		{
			int num = m_Instances.IndexOf(instance);
			if (num >= 0)
			{
				int num2 = m_Instances.Count - 1;
				if (num != num2)
				{
					m_Instances[num] = m_Instances[num2];
				}
				m_Instances.RemoveAt(num2);
			}
		}

		private void Update()
		{
			float deltaTime = Time.deltaTime;
			for (int i = 0; i < m_Instances.Count; i++)
			{
				m_Instances[i].AdvanceTime(deltaTime);
			}
			foreach (KeyValuePair<BakedCharacterArchetype, ArchetypeData> archetype in m_Archetypes)
			{
				CharacterTextureAtlas textureAtlas = archetype.Key.textureAtlas;
				if (!(textureAtlas == null))
				{
					if (textureAtlas.skinArray != null)
					{
						Shader.SetGlobalTexture("_Skin_TexArray", textureAtlas.skinArray);
					}
					if (textureAtlas.beardArray != null)
					{
						Shader.SetGlobalTexture("_Beard_TexArray", textureAtlas.beardArray);
					}
					if (textureAtlas.eyebrowArray != null)
					{
						Shader.SetGlobalTexture("_Eyebrow_TexArray", textureAtlas.eyebrowArray);
					}
					if (textureAtlas.hairArray != null)
					{
						Shader.SetGlobalTexture("_Hair_TexArray", textureAtlas.hairArray);
					}
				}
			}
			DoFrustumCull();
			ReleaseBatches();
			for (int j = 0; j < m_Instances.Count; j++)
			{
				BinInstance(m_Instances[j]);
			}
			FlushBatches();
		}

		private void DoFrustumCull()
		{
			if (!enableFrustumCulling)
			{
				for (int i = 0; i < m_Instances.Count; i++)
				{
					if (m_Instances[i] != null)
					{
						m_Instances[i].isVisibleThisFrame = true;
					}
				}
				return;
			}
			Camera camera = cullCameraOverride;
			if (camera == null && CSingleton<InteractionPlayerController>.IsSet)
			{
				InteractionPlayerController interactionPlayerController = CSingleton<InteractionPlayerController>.Instance;
				if (interactionPlayerController != null)
				{
					camera = interactionPlayerController.m_Cam;
				}
			}
			if (camera == null)
			{
				camera = Camera.main;
			}
			m_CullCamera = camera;
			if (m_CullCamera == null)
			{
				for (int j = 0; j < m_Instances.Count; j++)
				{
					if (m_Instances[j] != null)
					{
						m_Instances[j].isVisibleThisFrame = true;
					}
				}
				return;
			}
			GeometryUtility.CalculateFrustumPlanes(m_CullCamera, m_CullPlanes);
			Vector3 size = cullBoundsExtents * 2f;
			for (int k = 0; k < m_Instances.Count; k++)
			{
				CharacterRenderInstance characterRenderInstance = m_Instances[k];
				if (!(characterRenderInstance == null))
				{
					Vector3 center = characterRenderInstance.transform.position + cullBoundsOffset;
					characterRenderInstance.isVisibleThisFrame = GeometryUtility.TestPlanesAABB(bounds: new Bounds(center, size), planes: m_CullPlanes);
				}
			}
		}

		private void BinInstance(CharacterRenderInstance instance)
		{
			if (!instance.IsRenderable || !instance.isVisibleThisFrame)
			{
				return;
			}
			ArchetypeData archetypeData = instance.ArchetypeData;
			if (archetypeData == null)
			{
				return;
			}
			float globalFrameIndex = instance.GlobalFrameIndex;
			float globalPreFrameIndex = instance.GlobalPreFrameIndex;
			float transitionProgress = instance.transitionProgress;
			Matrix4x4 localToWorldMatrix = instance.transform.localToWorldMatrix;
			Vector4 pieceTextureIndices = instance.pieceTextureIndices;
			Color hairTint = instance.hairTint;
			Material material = null;
			bool flag = false;
			int num = 0;
			Material material2 = null;
			int num2 = 0;
			CharacterPiece[] pieces = archetypeData.archetype.pieces;
			for (int i = 0; i < pieces.Length; i++)
			{
				if (!instance.IsPieceActive(i))
				{
					continue;
				}
				Mesh mesh = pieces[i].mesh;
				if (mesh == null)
				{
					continue;
				}
				int subMeshCount = mesh.subMeshCount;
				int meshId = archetypeData.cachedMeshIds[i];
				for (int j = 0; j < subMeshCount; j++)
				{
					Material pieceMaterial = instance.GetPieceMaterial(i, j);
					if (pieceMaterial == null)
					{
						continue;
					}
					bool value;
					Material material3;
					int value2;
					if ((object)pieceMaterial == material)
					{
						value = flag;
						int num3 = num;
						material3 = material2;
						value2 = num2;
					}
					else
					{
						int num3 = pieceMaterial.GetInstanceID();
						if (!m_GASkinningCache.TryGetValue(num3, out value))
						{
							value = pieceMaterial.GetTag("GASkinning", searchFallbacks: false) == "BoneTexture";
							m_GASkinningCache[num3] = value;
						}
						if (value)
						{
							material3 = GetOrCreateInstancedMaterial(pieceMaterial, archetypeData);
							CloneKey key = new CloneKey(num3, archetypeData.archetypeInstanceId);
							m_ClonedMaterialIdCache.TryGetValue(key, out value2);
						}
						else
						{
							material3 = null;
							value2 = 0;
						}
						material = pieceMaterial;
						flag = value;
						num = num3;
						material2 = material3;
						num2 = value2;
					}
					if (value)
					{
						BatchKey key2 = new BatchKey
						{
							meshId = meshId,
							subMesh = j,
							materialId = value2,
							mesh = mesh,
							material = material3
						};
						if (!m_Batches.TryGetValue(key2, out var value3))
						{
							value3 = AcquireBuffer();
							m_Batches.Add(key2, value3);
						}
						value3.worldMatrices.Add(localToWorldMatrix);
						value3.frameIndices.Add(globalFrameIndex);
						value3.preFrameIndices.Add(globalPreFrameIndex);
						value3.transitionProgresses.Add(transitionProgress);
						value3.skinIdx.Add(pieceTextureIndices.x);
						value3.beardIdx.Add(pieceTextureIndices.y);
						value3.eyebrowIdx.Add(pieceTextureIndices.z);
						value3.hairShadowIdx.Add(pieceTextureIndices.w);
						value3.hairTintR.Add(hairTint.r);
						value3.hairTintG.Add(hairTint.g);
						value3.hairTintB.Add(hairTint.b);
					}
				}
			}
		}

		private void FlushBatches()
		{
			foreach (KeyValuePair<BatchKey, BatchBuffers> batch in m_Batches)
			{
				BatchKey key = batch.Key;
				BatchBuffers value = batch.Value;
				int count = value.worldMatrices.Count;
				if (count == 0)
				{
					continue;
				}
				if (!key.material.enableInstancing)
				{
					Debug.LogWarning("[CharacterRenderMgr] Material '" + key.material.name + "' has enableInstancing=false. Forcing it on. Consider fixing the material asset.");
					key.material.enableInstancing = true;
				}
				if (count > 511)
				{
					FlushBatchChunked(key, value, count);
					continue;
				}
				MaterialPropertyBlock mpb = value.mpb;
				mpb.Clear();
				mpb.SetFloatArray(ID_frameIndex, value.frameIndices);
				mpb.SetFloatArray(ID_preFrameIndex, value.preFrameIndices);
				mpb.SetFloatArray(ID_transitionProgress, value.transitionProgresses);
				mpb.SetFloatArray(ID_SkinIdx, value.skinIdx);
				mpb.SetFloatArray(ID_BeardIdx, value.beardIdx);
				mpb.SetFloatArray(ID_EyebrowIdx, value.eyebrowIdx);
				mpb.SetFloatArray(ID_HairShadowIdx, value.hairShadowIdx);
				mpb.SetFloatArray(ID_HairTintR, value.hairTintR);
				mpb.SetFloatArray(ID_HairTintG, value.hairTintG);
				mpb.SetFloatArray(ID_HairTintB, value.hairTintB);
				List<Matrix4x4> worldMatrices = value.worldMatrices;
				Vector3 vector = worldMatrices[0].GetColumn(3);
				Vector3 vector2 = vector;
				for (int i = 1; i < count; i++)
				{
					Vector3 rhs = worldMatrices[i].GetColumn(3);
					vector = Vector3.Min(vector, rhs);
					vector2 = Vector3.Max(vector2, rhs);
				}
				Vector3 vector3 = new Vector3(3f, 3f, 3f);
				Bounds worldBounds = new Bounds((vector + vector2) * 0.5f, vector2 - vector + vector3 * 2f);
				RenderParams renderParams = new RenderParams(key.material);
				renderParams.matProps = mpb;
				renderParams.shadowCastingMode = s_ShadowCastingMode;
				renderParams.receiveShadows = true;
				renderParams.worldBounds = worldBounds;
				renderParams.lightProbeUsage = LightProbeUsage.BlendProbes;
				renderParams.reflectionProbeUsage = ReflectionProbeUsage.BlendProbes;
				RenderParams rparams = renderParams;
				Graphics.RenderMeshInstanced(in rparams, key.mesh, key.subMesh, value.worldMatrices);
			}
		}

		private void FlushBatchChunked(BatchKey key, BatchBuffers buf, int count)
		{
			int num;
			for (int i = 0; i < count; i += num)
			{
				num = Mathf.Min(511, count - i);
				for (int j = 0; j < num; j++)
				{
					m_MatrixScratch[j] = buf.worldMatrices[i + j];
					m_FrameScratch[j] = buf.frameIndices[i + j];
					m_PreFrameScratch[j] = buf.preFrameIndices[i + j];
					m_TransScratch[j] = buf.transitionProgresses[i + j];
					m_SkinIdxScratch[j] = buf.skinIdx[i + j];
					m_BeardIdxScratch[j] = buf.beardIdx[i + j];
					m_EyebrowIdxScratch[j] = buf.eyebrowIdx[i + j];
					m_HairShadowIdxScratch[j] = buf.hairShadowIdx[i + j];
					m_HairTintRScratch[j] = buf.hairTintR[i + j];
					m_HairTintGScratch[j] = buf.hairTintG[i + j];
					m_HairTintBScratch[j] = buf.hairTintB[i + j];
				}
				MaterialPropertyBlock mpb = buf.mpb;
				mpb.Clear();
				mpb.SetFloatArray(ID_frameIndex, m_FrameScratch);
				mpb.SetFloatArray(ID_preFrameIndex, m_PreFrameScratch);
				mpb.SetFloatArray(ID_transitionProgress, m_TransScratch);
				mpb.SetFloatArray(ID_SkinIdx, m_SkinIdxScratch);
				mpb.SetFloatArray(ID_BeardIdx, m_BeardIdxScratch);
				mpb.SetFloatArray(ID_EyebrowIdx, m_EyebrowIdxScratch);
				mpb.SetFloatArray(ID_HairShadowIdx, m_HairShadowIdxScratch);
				mpb.SetFloatArray(ID_HairTintR, m_HairTintRScratch);
				mpb.SetFloatArray(ID_HairTintG, m_HairTintGScratch);
				mpb.SetFloatArray(ID_HairTintB, m_HairTintBScratch);
				Vector3 vector = m_MatrixScratch[0].GetColumn(3);
				Vector3 vector2 = vector;
				for (int k = 1; k < num; k++)
				{
					Vector3 rhs = m_MatrixScratch[k].GetColumn(3);
					vector = Vector3.Min(vector, rhs);
					vector2 = Vector3.Max(vector2, rhs);
				}
				Vector3 vector3 = new Vector3(3f, 3f, 3f);
				Bounds worldBounds = new Bounds((vector + vector2) * 0.5f, vector2 - vector + vector3 * 2f);
				RenderParams renderParams = new RenderParams(key.material);
				renderParams.matProps = mpb;
				renderParams.shadowCastingMode = s_ShadowCastingMode;
				renderParams.receiveShadows = true;
				renderParams.worldBounds = worldBounds;
				renderParams.lightProbeUsage = LightProbeUsage.BlendProbes;
				renderParams.reflectionProbeUsage = ReflectionProbeUsage.BlendProbes;
				RenderParams rparams = renderParams;
				Graphics.RenderMeshInstanced(in rparams, key.mesh, key.subMesh, m_MatrixScratch, num);
			}
		}

		private BatchBuffers AcquireBuffer()
		{
			if (m_BufferPool.Count <= 0)
			{
				return new BatchBuffers();
			}
			return m_BufferPool.Pop();
		}

		private void ReleaseBatches()
		{
			foreach (KeyValuePair<BatchKey, BatchBuffers> batch in m_Batches)
			{
				BatchBuffers value = batch.Value;
				value.worldMatrices.Clear();
				value.frameIndices.Clear();
				value.preFrameIndices.Clear();
				value.transitionProgresses.Clear();
				value.skinIdx.Clear();
				value.beardIdx.Clear();
				value.eyebrowIdx.Clear();
				value.hairShadowIdx.Clear();
				value.hairTintR.Clear();
				value.hairTintG.Clear();
				value.hairTintB.Clear();
				m_BufferPool.Push(value);
			}
			m_Batches.Clear();
		}
	}
}
