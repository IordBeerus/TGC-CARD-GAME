using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GA.AnimationInstancing
{
	[AddComponentMenu("GA/Animation Instancing/Character Instancing Bootstrap")]
	[DefaultExecutionOrder(-50)]
	public class CharacterInstancingBootstrap : MonoBehaviour
	{
		public enum Mode
		{
			Auto = 0,
			ForceOn = 1,
			ForceOff = 2
		}

		[Tooltip("BakedCharacterArchetype produced by Bake Character Pieces. Determines which pieces this customer renders.")]
		public BakedCharacterArchetype archetype;

		[Tooltip("BakedAnimationSet produced by Bake Animations. Provides the bone texture and clip metadata.")]
		public BakedAnimationSet animSet;

		[Tooltip("Initial clip to play on spawn. Should be a looping clip name from animSet.clips.")]
		public string initialClip = "PlayGameIdle";

		[Tooltip("If true, every bone in the unified bone list is CPU-updated each frame (~70 ops × N customers — ~10 ms / frame at 47 customers on Switch). Recommended OFF: cpuAutoDetectAttachPoints typically registers ~10-15 attach bones instead of 70.")]
		public bool cpuUpdateAllBones = true;

		[Tooltip("When cpuUpdateAllBones=false, scan at Awake and register any bone that has at least one non-bone child (CashModelOutline / ShoppingBagGrp / Pos* / etc.).")]
		public bool cpuAutoDetectAttachPoints = true;

		[Tooltip("When cpuUpdateAllBones=false, these humanoid bones are ALWAYS CPU-updated so runtime parenting (customer grabs an item mid-game) finds the bone already driven.")]
		public HumanBodyBones[] cpuUpdatedHumanBones = new HumanBodyBones[3]
		{
			HumanBodyBones.LeftHand,
			HumanBodyBones.RightHand,
			HumanBodyBones.Head
		};

		[Tooltip("Additional bones to CPU-update by name — for non-humanoid extras. Usually empty.")]
		public string[] cpuUpdatedExtraBones = new string[0];

		[Tooltip("Editor-only: dump every CPU-registered bone + attach-point candidate at end of Setup.")]
		public bool verboseAttachLog;

		private static readonly Vector3 s_PrizeSlotRotationFixEuler = new Vector3(-90f, -180f, 180f);

		private static readonly Vector3 s_PrizeSlotPositionFixOffset = new Vector3(-0.06f, 0f, -0.06f);

		private static readonly Vector3 s_PrizeSlotRightHandExtraEuler = new Vector3(180f, 30f, 0f);

		private static readonly Vector3 s_PrizeSlotRightHandExtraOffset = new Vector3(0.01f, -0.03f, 0.1f);

		[Tooltip("Force-on, force-off, or follow PlatformManager. \"Auto\" uses PlatformManager.UseAnimationInstancing().")]
		public Mode mode;

		private bool m_DidApply;

		private Animator m_Animator;

		private Transform m_ShadowMeshRoot;

		private MeshRenderer[] m_ShadowMeshRenderers;

		private bool m_InstancingCurrentlyActive = true;

		public static bool s_CapsuleShadowMode = false;

		[Tooltip("Log per-customer atlas slot resolution. Diagnostic only.")]
		public bool logAtlasResolutions;

		public bool IsInstancingActive => m_InstancingCurrentlyActive;

		private void Awake()
		{
			if (m_DidApply)
			{
				return;
			}
			bool flag = PlatformManager.Instance != null && PlatformManager.Instance.UseAnimationInstancing();
			if (mode switch
			{
				Mode.ForceOn => 1, 
				Mode.ForceOff => 0, 
				_ => flag ? 1 : 0, 
			} == 0)
			{
				return;
			}
			if (archetype == null || animSet == null)
			{
				Debug.LogError("[CharacterInstancingBootstrap] '" + base.gameObject.name + "' has missing archetype/animSet — falling back to SMR path.", this);
				return;
			}
			if (animSet.archetype != archetype)
			{
				Debug.LogError("[CharacterInstancingBootstrap] '" + base.gameObject.name + "' archetype/animSet mismatch (animSet was baked against '" + animSet.archetype?.name + "') — falling back to SMR path.", this);
				return;
			}
			CSingleton<CharacterRenderMgr>.Instance.RegisterArchetype(archetype, animSet);
			Animator componentInChildren = GetComponentInChildren<Animator>(includeInactive: true);
			if (componentInChildren != null)
			{
				componentInChildren.enabled = false;
			}
			HashSet<string> hashSet = new HashSet<string>();
			CharacterPiece[] pieces = archetype.pieces;
			for (int i = 0; i < pieces.Length; i++)
			{
				CharacterPiece characterPiece = pieces[i];
				hashSet.Add(characterPiece.sourceRendererName);
			}
			SkinnedMeshRenderer[] componentsInChildren = GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
			{
				if (skinnedMeshRenderer == null)
				{
					continue;
				}
				if (hashSet.Contains(skinnedMeshRenderer.name))
				{
					skinnedMeshRenderer.forceRenderingOff = true;
					continue;
				}
				bool flag2 = false;
				Material[] sharedMaterials = skinnedMeshRenderer.sharedMaterials;
				foreach (Material material in sharedMaterials)
				{
					if (!(material == null) && !(material.shader == null))
					{
						string text = material.shader.name;
						if (text == "GeneralArcade/StandardSkin" || text == "GeneralArcade/StandardHead")
						{
							flag2 = true;
							break;
						}
					}
				}
				if (flag2)
				{
					skinnedMeshRenderer.forceRenderingOff = true;
				}
			}
			CharacterRenderInstance characterRenderInstance = GetComponent<CharacterRenderInstance>();
			if (characterRenderInstance == null)
			{
				characterRenderInstance = base.gameObject.AddComponent<CharacterRenderInstance>();
			}
			characterRenderInstance.Setup(archetype, animSet);
			if (archetype.textureAtlas != null && archetype.textureAtlas.skinArray != null)
			{
				StartCoroutine(WatchForTextureChoicesFromCC(characterRenderInstance));
			}
			StartCoroutine(WatchForApparelChanges(characterRenderInstance));
			CharacterAnimDriver characterAnimDriver = GetComponent<CharacterAnimDriver>();
			if (characterAnimDriver == null)
			{
				characterAnimDriver = base.gameObject.AddComponent<CharacterAnimDriver>();
			}
			characterAnimDriver.renderInstance = characterRenderInstance;
			characterAnimDriver.paramSource = componentInChildren;
			if (!string.IsNullOrEmpty(initialClip))
			{
				characterAnimDriver.defaultIdleClip = initialClip;
				characterRenderInstance.PlayClip(initialClip);
			}
			int num = 0;
			if (cpuUpdateAllBones)
			{
				string[] boneNames = archetype.boneNames;
				for (int l = 0; l < boneNames.Length; l++)
				{
					if (characterRenderInstance.EnableCpuBoneUpdate(boneNames[l]))
					{
						num++;
					}
				}
			}
			else
			{
				if (componentInChildren != null && componentInChildren.isHuman && cpuUpdatedHumanBones != null)
				{
					for (int m = 0; m < cpuUpdatedHumanBones.Length; m++)
					{
						Transform boneTransform = componentInChildren.GetBoneTransform(cpuUpdatedHumanBones[m]);
						if (boneTransform != null && characterRenderInstance.EnableCpuBoneUpdate(boneTransform.name, alwaysUpdate: true))
						{
							num++;
						}
					}
				}
				if (cpuUpdatedExtraBones != null)
				{
					for (int n = 0; n < cpuUpdatedExtraBones.Length; n++)
					{
						string text2 = cpuUpdatedExtraBones[n];
						if (!string.IsNullOrEmpty(text2) && characterRenderInstance.EnableCpuBoneUpdate(text2, alwaysUpdate: true))
						{
							num++;
						}
					}
				}
				if (cpuAutoDetectAttachPoints)
				{
					HashSet<string> hashSet2 = new HashSet<string>(archetype.boneNames);
					Transform[] componentsInChildren2 = GetComponentsInChildren<Transform>(includeInactive: true);
					foreach (Transform transform in componentsInChildren2)
					{
						if (!hashSet2.Contains(transform.name))
						{
							continue;
						}
						bool flag3 = false;
						int childCount = transform.childCount;
						for (int num3 = 0; num3 < childCount; num3++)
						{
							string item = transform.GetChild(num3).name;
							if (!hashSet2.Contains(item))
							{
								flag3 = true;
								break;
							}
						}
						if (flag3 && characterRenderInstance.EnableCpuBoneUpdate(transform.name))
						{
							num++;
						}
					}
					int num4 = 0;
					foreach (Transform transform2 in componentsInChildren2)
					{
						if (transform2 == null || hashSet2.Contains(transform2.name))
						{
							continue;
						}
						Vector3 localPosition = transform2.localPosition;
						if (localPosition.x * localPosition.x + localPosition.y * localPosition.y + localPosition.z * localPosition.z < 1f)
						{
							continue;
						}
						Transform parent = transform2.parent;
						while (parent != null && !hashSet2.Contains(parent.name))
						{
							parent = parent.parent;
						}
						if (parent == null)
						{
							continue;
						}
						transform2.localPosition = Vector3.zero;
						transform2.localRotation = Quaternion.identity;
						num4++;
						Queue<Transform> queue = new Queue<Transform>();
						queue.Enqueue(transform2);
						while (queue.Count > 0)
						{
							Transform transform3 = queue.Dequeue();
							int childCount2 = transform3.childCount;
							for (int num6 = 0; num6 < childCount2; num6++)
							{
								Transform child = transform3.GetChild(num6);
								if (hashSet2.Contains(child.name))
								{
									continue;
								}
								string text3 = child.name;
								bool flag4 = text3 == "Ctrl" || text3.EndsWith("_Ctrl", StringComparison.Ordinal) || text3.EndsWith("_Grp", StringComparison.Ordinal) || text3.EndsWith("Grp", StringComparison.Ordinal);
								bool flag5 = text3.StartsWith("Pos", StringComparison.Ordinal) || text3.StartsWith("CardPos", StringComparison.Ordinal);
								bool flag6 = false;
								if (flag5)
								{
									Transform parent2 = child.parent;
									while (parent2 != null)
									{
										if (parent2.name == "hand_r")
										{
											flag6 = true;
											break;
										}
										if (parent2.name == "hand_l")
										{
											break;
										}
										parent2 = parent2.parent;
									}
								}
								if (flag4 && child.localPosition != Vector3.zero)
								{
									child.localPosition = Vector3.zero;
								}
								Quaternion quaternion2;
								if (flag5)
								{
									Quaternion quaternion = Quaternion.Euler(s_PrizeSlotRotationFixEuler);
									if (flag6)
									{
										quaternion = new Quaternion(quaternion.x, 0f - quaternion.y, 0f - quaternion.z, quaternion.w);
										quaternion *= Quaternion.Euler(s_PrizeSlotRightHandExtraEuler);
									}
									quaternion2 = quaternion;
								}
								else
								{
									quaternion2 = Quaternion.identity;
								}
								if (child.localRotation != quaternion2)
								{
									child.localRotation = quaternion2;
								}
								if (flag5)
								{
									Vector3 vector = s_PrizeSlotPositionFixOffset;
									if (flag6)
									{
										vector.x = 0f - vector.x;
										vector += s_PrizeSlotRightHandExtraOffset;
									}
									if (vector != Vector3.zero)
									{
										child.localPosition += vector;
									}
								}
								queue.Enqueue(child);
							}
						}
					}
					if (num4 > 0)
					{
						Debug.Log($"[CpuAttach:{base.transform.root.name}/{base.gameObject.name}] Snapped {num4} control-rig transform(s) with broken bind-pose localPos.", this);
					}
				}
				if (num == 0)
				{
					HumanBodyBones[] array = cpuUpdatedHumanBones;
					if (array == null || array.Length == 0)
					{
						string[] array2 = cpuUpdatedExtraBones;
						if (array2 == null || array2.Length == 0)
						{
							goto IL_07f8;
						}
					}
					Debug.LogWarning("[CharacterInstancingBootstrap:" + base.gameObject.name + "] No CPU-updated bones were enabled — attachments will not follow the animation. Check that the prefab has a humanoid Animator with a valid avatar.", this);
				}
			}
			goto IL_07f8;
			IL_07f8:
			m_DidApply = true;
			m_Animator = componentInChildren;
			base.gameObject.SendMessage("OnAnimInstancingActivated", SendMessageOptions.DontRequireReceiver);
			m_ShadowMeshRoot = base.transform.Find("ShadowMesh");
			if (m_ShadowMeshRoot != null)
			{
				m_ShadowMeshRenderers = m_ShadowMeshRoot.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
				SetShadowMeshRenderersEnabled(s_CapsuleShadowMode);
			}
		}

		private void SetShadowMeshRenderersEnabled(bool enabled)
		{
			if (m_ShadowMeshRenderers == null)
			{
				return;
			}
			for (int i = 0; i < m_ShadowMeshRenderers.Length; i++)
			{
				if (m_ShadowMeshRenderers[i] != null)
				{
					m_ShadowMeshRenderers[i].enabled = enabled;
				}
			}
		}

		public static void SetCapsuleShadowMode(bool useCapsule)
		{
			s_CapsuleShadowMode = useCapsule;
			CharacterRenderMgr.s_ShadowCastingMode = ((!useCapsule) ? ShadowCastingMode.On : ShadowCastingMode.Off);
			CharacterInstancingBootstrap[] array = UnityEngine.Object.FindObjectsByType<CharacterInstancingBootstrap>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			foreach (CharacterInstancingBootstrap characterInstancingBootstrap in array)
			{
				if (!(characterInstancingBootstrap == null))
				{
					characterInstancingBootstrap.SetShadowMeshRenderersEnabled(useCapsule);
				}
			}
		}

		public void SetInstancingActive(bool active)
		{
			if (m_DidApply && active != m_InstancingCurrentlyActive)
			{
				m_InstancingCurrentlyActive = active;
				if (m_Animator != null)
				{
					m_Animator.enabled = !active;
				}
				ApplyForceRenderingOffToHideableSmrs(active);
				CharacterRenderInstance component = GetComponent<CharacterRenderInstance>();
				if (component != null)
				{
					component.instancingPathActive = active;
				}
			}
		}

		private void ApplyForceRenderingOffToHideableSmrs(bool hide)
		{
			if (archetype == null)
			{
				return;
			}
			HashSet<string> hashSet = new HashSet<string>();
			CharacterPiece[] pieces = archetype.pieces;
			for (int i = 0; i < pieces.Length; i++)
			{
				CharacterPiece characterPiece = pieces[i];
				hashSet.Add(characterPiece.sourceRendererName);
			}
			SkinnedMeshRenderer[] componentsInChildren = GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
			{
				if (skinnedMeshRenderer == null)
				{
					continue;
				}
				bool flag = hashSet.Contains(skinnedMeshRenderer.name);
				if (!flag)
				{
					Material[] sharedMaterials = skinnedMeshRenderer.sharedMaterials;
					foreach (Material material in sharedMaterials)
					{
						if (!(material == null) && !(material.shader == null))
						{
							string text = material.shader.name;
							if (text == "GeneralArcade/StandardSkin" || text == "GeneralArcade/StandardHead")
							{
								flag = true;
								break;
							}
						}
					}
				}
				if (flag)
				{
					skinnedMeshRenderer.forceRenderingOff = hide;
				}
			}
		}

		private IEnumerator WatchForApparelChanges(CharacterRenderInstance ri)
		{
			float deadline = Time.time + 5f;
			int lastCount = GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true).Length;
			while (Time.time < deadline)
			{
				yield return null;
				if (ri == null)
				{
					break;
				}
				int num = GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true).Length;
				if (num != lastCount)
				{
					ri.RebuildPieceMirrors();
					lastCount = num;
				}
			}
		}

		private IEnumerator WatchForTextureChoicesFromCC(CharacterRenderInstance ri)
		{
			float deadline = Time.time + 5f;
			CharacterTextureAtlas atlas = archetype.textureAtlas;
			Vector4 pieceTextureIndices = ri.pieceTextureIndices;
			pieceTextureIndices.y = -1f;
			pieceTextureIndices.z = -1f;
			pieceTextureIndices.w = -1f;
			ri.pieceTextureIndices = pieceTextureIndices;
			bool slotPresent_skin = atlas.skinSourceTextures != null && atlas.skinSourceTextures.Length != 0;
			bool slotPresent_beard = atlas.beardSourceTextures != null && atlas.beardSourceTextures.Length != 0;
			bool slotPresent_eyebrow = atlas.eyebrowSourceTextures != null && atlas.eyebrowSourceTextures.Length != 0;
			bool slotPresent_hair = atlas.hairSourceTextures != null && atlas.hairSourceTextures.Length != 0;
			bool resolvedHairTint = false;
			if (logAtlasResolutions)
			{
				string[] obj = new string[9]
				{
					"[AtlasWatch:",
					base.name,
					"] atlas='",
					(atlas != null) ? atlas.name : "null",
					"' ",
					null,
					null,
					null,
					null
				};
				Texture2D[] skinSourceTextures = atlas.skinSourceTextures;
				obj[5] = $"skinSlots={((skinSourceTextures != null) ? skinSourceTextures.Length : 0)} ";
				Texture2D[] beardSourceTextures = atlas.beardSourceTextures;
				obj[6] = $"beardSlots={((beardSourceTextures != null) ? beardSourceTextures.Length : 0)} ";
				Texture2D[] eyebrowSourceTextures = atlas.eyebrowSourceTextures;
				obj[7] = $"eyebrowSlots={((eyebrowSourceTextures != null) ? eyebrowSourceTextures.Length : 0)} ";
				Texture2D[] hairSourceTextures = atlas.hairSourceTextures;
				obj[8] = $"hairSlots={((hairSourceTextures != null) ? hairSourceTextures.Length : 0)}";
				Debug.Log(string.Concat(obj), this);
			}
			bool resolvedSkin = !slotPresent_skin;
			bool resolvedBeard = !slotPresent_beard;
			bool resolvedEyebrow = !slotPresent_eyebrow;
			bool resolvedHair = !slotPresent_hair;
			while (Time.time < deadline)
			{
				yield return null;
				if (ri == null)
				{
					yield break;
				}
				SkinnedMeshRenderer[] componentsInChildren = GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
				Vector4 pieceTextureIndices2 = ri.pieceTextureIndices;
				foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
				{
					if (skinnedMeshRenderer == null || ri.FindPieceIndex(skinnedMeshRenderer.name) < 0)
					{
						continue;
					}
					Material[] sharedMaterials = skinnedMeshRenderer.sharedMaterials;
					Material material = null;
					Material material2 = null;
					foreach (Material material3 in sharedMaterials)
					{
						if (!(material3 == null) && !(material3.shader == null))
						{
							string text = material3.shader.name;
							if (material == null && text == "GeneralArcade/StandardHead")
							{
								material = material3;
							}
							if (material2 == null && text == "GeneralArcade/StandardSkin")
							{
								material2 = material3;
							}
						}
					}
					if (slotPresent_skin && !resolvedSkin && material2 != null && material2.HasProperty("_Skin_Texture"))
					{
						Texture texture = material2.GetTexture("_Skin_Texture");
						if (texture != null)
						{
							int skinIndex = atlas.GetSkinIndex(texture);
							if (skinIndex >= 0)
							{
								pieceTextureIndices2.x = skinIndex;
								resolvedSkin = true;
							}
						}
					}
					if (slotPresent_beard && !resolvedBeard && material != null)
					{
						Texture texture2 = material.GetTexture("_Beard_Shadow_Map");
						if (texture2 != null)
						{
							pieceTextureIndices2.y = atlas.GetBeardIndex(texture2);
							resolvedBeard = true;
							if (logAtlasResolutions)
							{
								Debug.Log($"[AtlasWatch:{base.name}] beard: smr='{skinnedMeshRenderer.name}' mat='{material.name}' tex='{texture2.name}' idx={pieceTextureIndices2.y}", this);
							}
						}
					}
					if (slotPresent_eyebrow && !resolvedEyebrow && material != null)
					{
						Texture texture3 = material.GetTexture("_Eyebrow_Shadow_Map");
						if (texture3 != null)
						{
							pieceTextureIndices2.z = atlas.GetEyebrowIndex(texture3);
							resolvedEyebrow = true;
							if (logAtlasResolutions)
							{
								Debug.Log($"[AtlasWatch:{base.name}] eyebrow: smr='{skinnedMeshRenderer.name}' mat='{material.name}' tex='{texture3.name}' idx={pieceTextureIndices2.z}", this);
							}
						}
					}
					if (slotPresent_hair && !resolvedHair && material != null)
					{
						Texture texture4 = material.GetTexture("_Hair_Shadow_Map");
						if (texture4 != null)
						{
							pieceTextureIndices2.w = atlas.GetHairIndex(texture4);
							resolvedHair = true;
							if (logAtlasResolutions)
							{
								Debug.Log($"[AtlasWatch:{base.name}] hair: smr='{skinnedMeshRenderer.name}' mat='{material.name}' tex='{texture4.name}' idx={pieceTextureIndices2.w}", this);
							}
						}
					}
					if (resolvedHairTint || !(material != null) || !material.HasProperty("_Hair_Tint"))
					{
						continue;
					}
					Color color = material.GetColor("_Hair_Tint");
					if (Mathf.Abs(color.r - 29f / 106f) > 0.001f || Mathf.Abs(color.g - 0.1995469f) > 0.001f || Mathf.Abs(color.b - 0.138083f) > 0.001f)
					{
						ri.hairTint = ((QualitySettings.activeColorSpace == ColorSpace.Linear) ? color.linear : color);
						resolvedHairTint = true;
						if (logAtlasResolutions)
						{
							Debug.Log($"[AtlasWatch:{base.name}] hairTint: srgb=({color.r:F3},{color.g:F3},{color.b:F3}) → linear=({ri.hairTint.r:F3},{ri.hairTint.g:F3},{ri.hairTint.b:F3})", this);
						}
					}
				}
				ri.pieceTextureIndices = pieceTextureIndices2;
				if (resolvedSkin & resolvedBeard & resolvedEyebrow & resolvedHair & resolvedHairTint)
				{
					yield break;
				}
			}
			if (logAtlasResolutions)
			{
				Debug.Log($"[AtlasWatch:{base.name}] timeout — resolved skin={resolvedSkin} beard={resolvedBeard} eyebrow={resolvedEyebrow} hair={resolvedHair} hairTint={resolvedHairTint}", this);
			}
		}
	}
}
