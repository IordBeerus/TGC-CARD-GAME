using System;
using System.Collections.Generic;
using System.IO;
using GA;
using UnityEngine;
using UnityEngine.Rendering;

namespace CC
{
	public class CharacterCustomization : MonoBehaviour
	{
		public SkinnedMeshRenderer MainMesh;

		public GameObject UI;

		public string CharacterName;

		public bool Autoload;

		public List<scrObj_Hair> HairTables = new List<scrObj_Hair>();

		private List<GameObject> HairObjects = new List<GameObject>();

		public List<scrObj_Apparel> ApparelTables = new List<scrObj_Apparel>();

		private List<GameObject> ApparelObjects = new List<GameObject>();

		public scrObj_Presets Presets;

		public CC_CharacterData StoredCharacterData;

		private string SavePath;

		public bool m_HasInit;

		private List<SkinParts> PartsToDisable = new List<SkinParts>();

		private List<SkinFemaleParts> PartsFemaleToDisable = new List<SkinFemaleParts>();

		public SkinType TypeOfSkin;

		public List<SkinnedMeshRenderer> CharacterMeshes;

		public Transform CharacterRootBone;

		public SharedMaterials MaterialsStorage;

		private void Start()
		{
			SavePath = Application.dataPath + "/CharacterCustomizer.json";
			if (MaterialsStorage == null)
			{
				try
				{
					SharedMaterials[] array = UnityEngine.Object.FindObjectsByType<SharedMaterials>(FindObjectsSortMode.None);
					MaterialsStorage = array[0];
				}
				catch (Exception)
				{
				}
			}
			if (Autoload)
			{
				Initialize();
			}
		}

		public void Initialize()
		{
			if (m_HasInit)
			{
				ResetParts();
				LoadFromJSON();
				return;
			}
			m_HasInit = true;
			SavePath = Application.dataPath + "/CharacterCustomizer.json";
			if (PlatformManager.IsHighEndConsole())
			{
				SkinnedMeshRenderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].gameObject.AddComponent<BlendshapeManager>().parseBlendshapes();
				}
			}
			else
			{
				foreach (SkinnedMeshRenderer characterMesh in CharacterMeshes)
				{
					characterMesh.gameObject.AddComponent<BlendshapeManager>().parseBlendshapes();
				}
			}
			for (int j = 0; j < HairTables.Count; j++)
			{
				GameObject gameObject = new GameObject();
				HairObjects.Add(gameObject);
				UnityEngine.Object.Destroy(gameObject);
			}
			for (int k = 0; k < ApparelTables.Count; k++)
			{
				GameObject gameObject2 = new GameObject();
				ApparelObjects.Add(gameObject2);
				UnityEngine.Object.Destroy(gameObject2);
			}
			LoadFromJSON();
			if (UI != null)
			{
				UI.GetComponent<CC_UI_Util>().Initialize(this);
			}
		}

		public void SaveToJSON()
		{
			if (File.Exists(SavePath))
			{
				if (CharacterName != "")
				{
					CC_SaveData cC_SaveData = JsonUtility.FromJson<CC_SaveData>(File.ReadAllText(SavePath));
					StoredCharacterData.CharacterPrefab = base.gameObject.name;
					int num = cC_SaveData.SavedCharacters.FindIndex((CC_CharacterData t) => t.CharacterName == CharacterName);
					if (num != -1)
					{
						cC_SaveData.SavedCharacters[num] = StoredCharacterData;
					}
					else
					{
						cC_SaveData.SavedCharacters.Add(StoredCharacterData);
					}
					string contents = JsonUtility.ToJson(cC_SaveData, prettyPrint: true);
					File.WriteAllText(SavePath, contents);
				}
			}
			else
			{
				createSaveFile();
				SaveToJSON();
			}
		}

		public void InstantiateCharacter(string name, Transform _transform)
		{
			if (File.Exists(SavePath))
			{
				CC_SaveData cC_SaveData = JsonUtility.FromJson<CC_SaveData>(File.ReadAllText(SavePath));
				int num = cC_SaveData.SavedCharacters.FindIndex((CC_CharacterData t) => t.CharacterName == name);
				if (num != -1)
				{
					GameObject obj = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(cC_SaveData.SavedCharacters[num].CharacterPrefab), _transform);
					obj.GetComponent<CharacterCustomization>().CharacterName = name;
					obj.GetComponent<CharacterCustomization>().Initialize();
				}
			}
		}

		public void LoadFromJSON()
		{
			if (CharacterName.Length <= 1)
			{
				return;
			}
			if (Presets.Presets.Find((CC_CharacterData t) => t.CharacterName == CharacterName) != null)
			{
				StoredCharacterData = JsonUtility.FromJson<CC_CharacterData>(JsonUtility.ToJson(Presets.Presets.Find((CC_CharacterData t) => t.CharacterName == CharacterName)));
			}
			else
			{
				StoredCharacterData = JsonUtility.FromJson<CC_CharacterData>(JsonUtility.ToJson(Presets.Presets[0]));
				StoredCharacterData.CharacterName = CharacterName;
			}
			while (StoredCharacterData.HairNames.Count < HairObjects.Count)
			{
				StoredCharacterData.HairNames.Add("");
			}
			while (StoredCharacterData.HairColor.Count < HairObjects.Count)
			{
				StoredCharacterData.HairColor.Add(new CC_Property());
			}
			while (StoredCharacterData.ApparelNames.Count < ApparelObjects.Count)
			{
				StoredCharacterData.ApparelNames.Add("");
			}
			while (StoredCharacterData.ApparelMaterials.Count < ApparelObjects.Count)
			{
				StoredCharacterData.ApparelMaterials.Add(0);
			}
			ApplyCharacterVars(StoredCharacterData);
		}

		public void ApplyCharacterVars(CC_CharacterData characterData)
		{
			for (int i = 0; i < characterData.Blendshapes.Count; i++)
			{
				setBlendshapeByName(characterData.Blendshapes[i].propertyName, characterData.Blendshapes[i].floatValue, save: false);
			}
			for (int j = 0; j < characterData.HairNames.Count; j++)
			{
				setHairByName(characterData.HairNames[j], j);
			}
			for (int k = 0; k < characterData.ApparelNames.Count; k++)
			{
				setApparelByName(characterData.ApparelNames[k], k, characterData.ApparelMaterials[k]);
			}
			foreach (CC_Property textureProperty in characterData.TextureProperties)
			{
				setTextureProperty(textureProperty);
			}
			foreach (CC_Property floatProperty in characterData.FloatProperties)
			{
				setFloatProperty(floatProperty);
			}
			foreach (CC_Property colorProperty in characterData.ColorProperties)
			{
				if (ColorUtility.TryParseHtmlString("#" + colorProperty.stringValue, out var color))
				{
					setColorProperty(colorProperty, color);
				}
			}
		}

		public void createSaveFile()
		{
			string contents = JsonUtility.ToJson(new CC_SaveData(), prettyPrint: true);
			File.WriteAllText(SavePath, contents);
		}

		public void setCharacterName(string newName)
		{
			CharacterName = newName;
			StoredCharacterData.CharacterName = newName;
		}

		public void setHair(int selection, int slot)
		{
			if (HairTables[slot].Hairstyles.Count <= selection)
			{
				return;
			}
			scrObj_Hair.Hairstyle hairstyle = HairTables[slot].Hairstyles[selection];
			if (HairObjects[slot] != null)
			{
				UnityEngine.Object.Destroy(HairObjects[slot]);
			}
			if (HairTables[slot].Hairstyles[selection].Mesh != null)
			{
				HairObjects[slot] = UnityEngine.Object.Instantiate(hairstyle.Mesh, base.gameObject.transform);
				LODGroup component = HairObjects[slot].GetComponent<LODGroup>();
				if (component != null)
				{
					UnityEngine.Object.Destroy(component);
				}
				SkinnedMeshRenderer[] componentsInChildren = HairObjects[slot].GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
				foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
				{
					if (!(skinnedMeshRenderer == null))
					{
						bool flag = skinnedMeshRenderer.name.EndsWith("_Shadow") || skinnedMeshRenderer.name.EndsWith("_LOD0") || ((!skinnedMeshRenderer.name.EndsWith("_LOD1") && !skinnedMeshRenderer.name.EndsWith("_LOD2") && !skinnedMeshRenderer.name.EndsWith("_LOD3")) ? true : false);
						if (skinnedMeshRenderer.gameObject.activeSelf != flag)
						{
							skinnedMeshRenderer.gameObject.SetActive(flag);
						}
						skinnedMeshRenderer.enabled = flag;
						if (flag)
						{
							skinnedMeshRenderer.updateWhenOffscreen = true;
						}
					}
				}
				GameObject gameObject = HairObjects[slot];
				componentsInChildren = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
				foreach (SkinnedMeshRenderer skinnedMeshRenderer2 in componentsInChildren)
				{
					BlendshapeManager blendshapeManager = skinnedMeshRenderer2.gameObject.AddComponent<BlendshapeManager>();
					blendshapeManager.parseBlendshapes();
					foreach (CC_Property blendshape in StoredCharacterData.Blendshapes)
					{
						blendshapeManager.setBlendshape(blendshape.propertyName, blendshape.floatValue);
					}
					skinnedMeshRenderer2.gameObject.layer = LayerMask.NameToLayer("Customer");
					if (!PlatformManager.IsHighEndConsole())
					{
						skinnedMeshRenderer2.allowOcclusionWhenDynamic = false;
						skinnedMeshRenderer2.quality = SkinQuality.Bone2;
						skinnedMeshRenderer2.shadowCastingMode = (skinnedMeshRenderer2.gameObject.name.EndsWith("_Shadow") ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.Off);
						skinnedMeshRenderer2.lightProbeUsage = LightProbeUsage.Off;
						skinnedMeshRenderer2.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
						skinnedMeshRenderer2.reflectionProbeUsage = ReflectionProbeUsage.Off;
						skinnedMeshRenderer2.skinnedMotionVectors = false;
					}
				}
				if (hairstyle.AddCopyPoseScript)
				{
					gameObject.AddComponent<CopyPose>();
				}
				else
				{
					componentsInChildren = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
					foreach (SkinnedMeshRenderer skinnedMeshRenderer3 in componentsInChildren)
					{
						Transform[] array = new Transform[skinnedMeshRenderer3.bones.Length];
						for (int j = 0; j < skinnedMeshRenderer3.bones.Length; j++)
						{
							if (!(skinnedMeshRenderer3.bones[j] == null))
							{
								Transform transform = ((CharacterRootBone != null) ? CharacterRootBone : ((MainMesh != null) ? MainMesh.rootBone : null));
								if (transform != null)
								{
									array[j] = FindChildByName(skinnedMeshRenderer3.bones[j].name, transform);
								}
							}
						}
						skinnedMeshRenderer3.bones = array;
						skinnedMeshRenderer3.gameObject.layer = LayerMask.NameToLayer("Customer");
					}
				}
			}
			setTextureProperty(new CC_Property
			{
				propertyName = HairTables[slot].ShadowMapProperty
			}, save: false, hairstyle.ShadowMap);
			CC_Property cC_Property = StoredCharacterData.HairColor[slot];
			if (ColorUtility.TryParseHtmlString("#" + cC_Property.stringValue, out var color))
			{
				setHairColor(cC_Property, color, slot);
			}
			StoredCharacterData.HairNames[slot] = hairstyle.Name;
		}

		public void setHairByName(string name, int slot)
		{
			int num = HairTables[slot].Hairstyles.FindIndex((scrObj_Hair.Hairstyle t) => t.Name == name);
			if (num != -1)
			{
				setHair(num, slot);
			}
		}

		private void DisableParts()
		{
			if (PlatformManager.IsHighEndConsole())
			{
				PartsToDisable.Clear();
				PartsFemaleToDisable.Clear();
				return;
			}
			switch (TypeOfSkin)
			{
			case SkinType.Male:
				foreach (SkinParts item in PartsToDisable)
				{
					if (CharacterMeshes != null && (int)item >= 0 && (int)item < CharacterMeshes.Count && CharacterMeshes[(int)item] != null)
					{
						CharacterMeshes[(int)item].enabled = false;
					}
				}
				break;
			case SkinType.Female:
				foreach (SkinFemaleParts item2 in PartsFemaleToDisable)
				{
					if (CharacterMeshes != null && (int)item2 >= 0 && (int)item2 < CharacterMeshes.Count && CharacterMeshes[(int)item2] != null)
					{
						CharacterMeshes[(int)item2].enabled = false;
					}
				}
				break;
			}
			PartsToDisable.Clear();
			PartsFemaleToDisable.Clear();
		}

		private void SetMaterialForAsset(in SkinnedMeshRenderer mesh_renderer, in Material shared_material)
		{
			if (!PlatformManager.IsHighEndConsole())
			{
				mesh_renderer.sharedMaterial = shared_material;
			}
		}

		private void ResetParts()
		{
			if (CharacterMeshes == null)
			{
				return;
			}
			foreach (SkinnedMeshRenderer characterMesh in CharacterMeshes)
			{
				if (characterMesh != null)
				{
					characterMesh.enabled = true;
				}
			}
		}

		private static void ForceLOD0HQApparel(GameObject root)
		{
			if (root == null)
			{
				return;
			}
			LODGroup component = root.GetComponent<LODGroup>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
			SkinnedMeshRenderer[] componentsInChildren = root.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
			{
				if (!(skinnedMeshRenderer == null))
				{
					bool flag = skinnedMeshRenderer.name.EndsWith("_Shadow") || skinnedMeshRenderer.name.EndsWith("_LOD0") || ((!skinnedMeshRenderer.name.EndsWith("_LOD1") && !skinnedMeshRenderer.name.EndsWith("_LOD2") && !skinnedMeshRenderer.name.EndsWith("_LOD3")) ? true : false);
					if (skinnedMeshRenderer.gameObject.activeSelf != flag)
					{
						skinnedMeshRenderer.gameObject.SetActive(flag);
					}
					skinnedMeshRenderer.enabled = flag;
					if (flag)
					{
						skinnedMeshRenderer.updateWhenOffscreen = true;
					}
				}
			}
		}

		private void AddDisableParts_ByApparelName(string apparelName)
		{
			if (CharacterMeshes == null || CharacterMeshes.Count == 0)
			{
				return;
			}
			switch (apparelName)
			{
			case "Shorts_01":
				break;
			case "Sleeveless_01":
				break;
			case "Casual_Shirt_01":
				PartsToDisable.Add(SkinParts.Body);
				PartsToDisable.Add(SkinParts.Arm2);
				PartsToDisable.Add(SkinParts.Back);
				break;
			case "Jacket_01":
				PartsToDisable.Add(SkinParts.Body);
				PartsToDisable.Add(SkinParts.Arm1);
				PartsToDisable.Add(SkinParts.Arm2);
				PartsToDisable.Add(SkinParts.Back);
				PartsToDisable.Add(SkinParts.Chest);
				break;
			case "Hoodie_01":
				if (TypeOfSkin == SkinType.Female)
				{
					PartsFemaleToDisable.Add(SkinFemaleParts.Arms1);
					PartsFemaleToDisable.Add(SkinFemaleParts.Arms2);
					PartsFemaleToDisable.Add(SkinFemaleParts.Breast);
					PartsFemaleToDisable.Add(SkinFemaleParts.Breast2);
					PartsFemaleToDisable.Add(SkinFemaleParts.Breast3);
					PartsFemaleToDisable.Add(SkinFemaleParts.StomachUpper);
					PartsFemaleToDisable.Add(SkinFemaleParts.StomachLower);
				}
				else
				{
					PartsToDisable.Add(SkinParts.Body);
					PartsToDisable.Add(SkinParts.Arm1);
					PartsToDisable.Add(SkinParts.Arm2);
					PartsToDisable.Add(SkinParts.Back);
					PartsToDisable.Add(SkinParts.Chest);
				}
				break;
			case "Shirt_01":
				if (TypeOfSkin == SkinType.Female)
				{
					PartsFemaleToDisable.Add(SkinFemaleParts.Arms2);
					PartsFemaleToDisable.Add(SkinFemaleParts.Breast);
					PartsFemaleToDisable.Add(SkinFemaleParts.Breast2);
					PartsFemaleToDisable.Add(SkinFemaleParts.Breast3);
					PartsFemaleToDisable.Add(SkinFemaleParts.StomachUpper);
					PartsFemaleToDisable.Add(SkinFemaleParts.StomachLower);
				}
				else
				{
					PartsToDisable.Add(SkinParts.Body);
					PartsToDisable.Add(SkinParts.Arm1);
					PartsToDisable.Add(SkinParts.Arm2);
					PartsToDisable.Add(SkinParts.Back);
					PartsToDisable.Add(SkinParts.Chest);
				}
				break;
			case "TShirt_01":
				if (TypeOfSkin == SkinType.Female)
				{
					PartsFemaleToDisable.Add(SkinFemaleParts.Breast);
					PartsFemaleToDisable.Add(SkinFemaleParts.Breast2);
					PartsFemaleToDisable.Add(SkinFemaleParts.Breast3);
					PartsFemaleToDisable.Add(SkinFemaleParts.StomachUpper);
					PartsFemaleToDisable.Add(SkinFemaleParts.StomachLower);
				}
				else
				{
					PartsToDisable.Add(SkinParts.Body);
					PartsToDisable.Add(SkinParts.Chest);
				}
				break;
			case "Polo_Shirt_01":
				PartsToDisable.Add(SkinParts.Body);
				PartsToDisable.Add(SkinParts.Back);
				PartsToDisable.Add(SkinParts.Chest);
				break;
			case "Suit_Jacket_01":
				PartsToDisable.Add(SkinParts.Body);
				PartsToDisable.Add(SkinParts.Arm1);
				PartsToDisable.Add(SkinParts.Arm2);
				PartsToDisable.Add(SkinParts.Back);
				PartsToDisable.Add(SkinParts.Chest);
				break;
			case "Cargo_Pants":
			case "Jeans_01":
			case "Jeans_Blue_01":
			case "Suit_Pants_01":
				if (TypeOfSkin == SkinType.Female)
				{
					PartsFemaleToDisable.Add(SkinFemaleParts.LegsUpper);
				}
				else
				{
					PartsToDisable.Add(SkinParts.Leg);
				}
				break;
			case "Ankle_Boots_01":
				PartsFemaleToDisable.Add(SkinFemaleParts.FootLower);
				PartsFemaleToDisable.Add(SkinFemaleParts.FootUpper);
				break;
			case "Dress_Shoes_01":
				PartsToDisable.Add(SkinParts.Foot);
				break;
			case "High_Heels_01":
				PartsFemaleToDisable.Add(SkinFemaleParts.FootLower);
				break;
			case "Boots_01":
				if (TypeOfSkin == SkinType.Female)
				{
					PartsFemaleToDisable.Add(SkinFemaleParts.FootLower);
					PartsFemaleToDisable.Add(SkinFemaleParts.FootUpper);
					PartsFemaleToDisable.Add(SkinFemaleParts.LegsLower);
				}
				else
				{
					PartsToDisable.Add(SkinParts.Foot);
				}
				break;
			case "Sandals_01":
				if (TypeOfSkin == SkinType.Female)
				{
					PartsFemaleToDisable.Add(SkinFemaleParts.FootLower);
				}
				break;
			case "Sneaker_01":
			case "Sneaker_02":
				if (TypeOfSkin == SkinType.Female)
				{
					PartsFemaleToDisable.Add(SkinFemaleParts.FootLower);
					PartsFemaleToDisable.Add(SkinFemaleParts.FootUpper);
				}
				else
				{
					PartsToDisable.Add(SkinParts.Foot);
				}
				break;
			case "Crop_Top_01":
				PartsFemaleToDisable.Add(SkinFemaleParts.Arms1);
				PartsFemaleToDisable.Add(SkinFemaleParts.Arms2);
				PartsFemaleToDisable.Add(SkinFemaleParts.Breast);
				PartsFemaleToDisable.Add(SkinFemaleParts.Breast2);
				PartsFemaleToDisable.Add(SkinFemaleParts.Breast3);
				PartsFemaleToDisable.Add(SkinFemaleParts.StomachUpper);
				break;
			case "Crop_Top_02":
				PartsFemaleToDisable.Add(SkinFemaleParts.Breast);
				break;
			case "Denim_Jacket_Blue":
			case "Corduroy_Jacket_Brown":
			case "Corduroy_Jacket_Navy":
				PartsFemaleToDisable.Add(SkinFemaleParts.Arms1);
				PartsFemaleToDisable.Add(SkinFemaleParts.Arms2);
				PartsFemaleToDisable.Add(SkinFemaleParts.Breast);
				PartsFemaleToDisable.Add(SkinFemaleParts.Breast2);
				PartsFemaleToDisable.Add(SkinFemaleParts.Breast3);
				PartsFemaleToDisable.Add(SkinFemaleParts.StomachUpper);
				PartsFemaleToDisable.Add(SkinFemaleParts.StomachLower);
				break;
			case "Leather_Jacket":
				PartsFemaleToDisable.Add(SkinFemaleParts.Arms1);
				PartsFemaleToDisable.Add(SkinFemaleParts.Arms2);
				PartsFemaleToDisable.Add(SkinFemaleParts.Breast);
				PartsFemaleToDisable.Add(SkinFemaleParts.Breast2);
				PartsFemaleToDisable.Add(SkinFemaleParts.StomachUpper);
				PartsFemaleToDisable.Add(SkinFemaleParts.StomachLower);
				break;
			case "Vest":
				PartsFemaleToDisable.Add(SkinFemaleParts.Breast);
				PartsFemaleToDisable.Add(SkinFemaleParts.StomachUpper);
				PartsFemaleToDisable.Add(SkinFemaleParts.StomachLower);
				break;
			case "Sweater_01":
				PartsFemaleToDisable.Add(SkinFemaleParts.Breast);
				PartsFemaleToDisable.Add(SkinFemaleParts.Breast2);
				PartsFemaleToDisable.Add(SkinFemaleParts.Breast3);
				PartsFemaleToDisable.Add(SkinFemaleParts.StomachUpper);
				PartsFemaleToDisable.Add(SkinFemaleParts.StomachLower);
				break;
			case "Jeans_Baggy_Blue":
			case "Jeans_Baggy_Black":
			case "Jogging_Pants_01":
			case "Jeans_Black_01":
				PartsFemaleToDisable.Add(SkinFemaleParts.LegsUpper);
				break;
			case "Skirt_Navy":
			case "Skirt_Gray":
				PartsFemaleToDisable.Add(SkinFemaleParts.LegsUpper);
				PartsFemaleToDisable.Add(SkinFemaleParts.LegsLower);
				PartsFemaleToDisable.Add(SkinFemaleParts.FootUpper);
				PartsFemaleToDisable.Add(SkinFemaleParts.FootLower);
				break;
			}
		}

		public void setApparel(int selection, int slot, int materialSelection)
		{
			if (ApparelTables[slot].Items.Count > selection)
			{
				scrObj_Apparel.Apparel apparel = ApparelTables[slot].Items[selection];
				if (ApparelObjects[slot] != null)
				{
					UnityEngine.Object.Destroy(ApparelObjects[slot]);
				}
				if (ApparelTables[slot].Items[selection].Mesh != null)
				{
					ApparelObjects[slot] = UnityEngine.Object.Instantiate(apparel.Mesh, base.gameObject.transform);
					SkinnedMeshRenderer[] componentsInChildren;
					if (PlatformManager.IsHighEndConsole())
					{
						ForceLOD0HQApparel(ApparelObjects[slot]);
					}
					else
					{
						LODGroup component = ApparelObjects[slot].GetComponent<LODGroup>();
						if (component != null)
						{
							UnityEngine.Object.Destroy(component);
						}
						componentsInChildren = ApparelObjects[slot].GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
						foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
						{
							if (!(skinnedMeshRenderer == null))
							{
								bool flag = skinnedMeshRenderer.name.EndsWith("_Shadow") || skinnedMeshRenderer.name.EndsWith("_LOD0") || ((!skinnedMeshRenderer.name.EndsWith("_LOD1") && !skinnedMeshRenderer.name.EndsWith("_LOD2") && !skinnedMeshRenderer.name.EndsWith("_LOD3")) ? true : false);
								if (skinnedMeshRenderer.gameObject.activeSelf != flag)
								{
									skinnedMeshRenderer.gameObject.SetActive(flag);
								}
								skinnedMeshRenderer.enabled = flag;
								if (flag)
								{
									skinnedMeshRenderer.updateWhenOffscreen = true;
								}
							}
						}
					}
					GameObject gameObject = ApparelObjects[slot];
					componentsInChildren = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
					foreach (SkinnedMeshRenderer skinnedMeshRenderer2 in componentsInChildren)
					{
						BlendshapeManager blendshapeManager = skinnedMeshRenderer2.gameObject.AddComponent<BlendshapeManager>();
						blendshapeManager.parseBlendshapes();
						foreach (CC_Property blendshape in StoredCharacterData.Blendshapes)
						{
							blendshapeManager.setBlendshape(blendshape.propertyName, blendshape.floatValue);
						}
						skinnedMeshRenderer2.gameObject.layer = LayerMask.NameToLayer("Customer");
						if (!PlatformManager.IsHighEndConsole())
						{
							skinnedMeshRenderer2.allowOcclusionWhenDynamic = false;
							skinnedMeshRenderer2.quality = SkinQuality.Bone2;
							skinnedMeshRenderer2.shadowCastingMode = ShadowCastingMode.Off;
							skinnedMeshRenderer2.lightProbeUsage = LightProbeUsage.Off;
							skinnedMeshRenderer2.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
							skinnedMeshRenderer2.reflectionProbeUsage = ReflectionProbeUsage.Off;
							skinnedMeshRenderer2.skinnedMotionVectors = false;
						}
					}
					AddDisableParts_ByApparelName(apparel.Name);
					componentsInChildren = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						SkinnedMeshRenderer mesh_renderer = componentsInChildren[i];
						if (!PlatformManager.IsHighEndConsole())
						{
							mesh_renderer.shadowCastingMode = ShadowCastingMode.Off;
						}
						switch (mesh_renderer.gameObject.name)
						{
						case "CasualShirt":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.MaleUpper[MaterialsStorage.GetLastIndexMaleUpper()]);
							PartsToDisable.Add(SkinParts.Body);
							PartsToDisable.Add(SkinParts.Arm2);
							PartsToDisable.Add(SkinParts.Back);
							break;
						case "Jacket":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.MaleUpper[MaterialsStorage.GetLastIndexMaleUpper()]);
							PartsToDisable.Add(SkinParts.Body);
							PartsToDisable.Add(SkinParts.Arm1);
							PartsToDisable.Add(SkinParts.Arm2);
							PartsToDisable.Add(SkinParts.Back);
							PartsToDisable.Add(SkinParts.Chest);
							break;
						case "Hoodie":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.MaleUpper[MaterialsStorage.GetLastIndexMaleUpper()]);
							PartsToDisable.Add(SkinParts.Body);
							PartsToDisable.Add(SkinParts.Arm1);
							PartsToDisable.Add(SkinParts.Arm2);
							PartsToDisable.Add(SkinParts.Back);
							PartsToDisable.Add(SkinParts.Chest);
							break;
						case "MaleShirt":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.MaleUpper[MaterialsStorage.GetLastIndexMaleUpper()]);
							PartsToDisable.Add(SkinParts.Body);
							PartsToDisable.Add(SkinParts.Arm1);
							PartsToDisable.Add(SkinParts.Arm2);
							PartsToDisable.Add(SkinParts.Back);
							PartsToDisable.Add(SkinParts.Chest);
							break;
						case "MaleTShirt":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.MaleUpper[MaterialsStorage.GetLastIndexMaleUpper()]);
							PartsToDisable.Add(SkinParts.Body);
							PartsToDisable.Add(SkinParts.Chest);
							break;
						case "PoloShirt":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.MaleUpper[MaterialsStorage.GetLastIndexMaleUpper()]);
							PartsToDisable.Add(SkinParts.Body);
							PartsToDisable.Add(SkinParts.Back);
							PartsToDisable.Add(SkinParts.Chest);
							break;
						case "SuitJacket":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.MaleUpper[MaterialsStorage.GetLastIndexMaleUpper()]);
							PartsToDisable.Add(SkinParts.Body);
							PartsToDisable.Add(SkinParts.Arm1);
							PartsToDisable.Add(SkinParts.Arm2);
							PartsToDisable.Add(SkinParts.Back);
							PartsToDisable.Add(SkinParts.Chest);
							break;
						case "CargoPants":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.MaleLower[MaterialsStorage.GetLastIndexMaleLower()]);
							PartsToDisable.Add(SkinParts.Leg);
							break;
						case "MaleJeans":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.MaleLower[MaterialsStorage.GetLastIndexMaleLower()]);
							PartsToDisable.Add(SkinParts.Leg);
							break;
						case "Shorts":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.MaleLower[MaterialsStorage.GetLastIndexMaleLower()]);
							break;
						case "SuitPants":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.MaleLower[MaterialsStorage.GetLastIndexMaleLower()]);
							PartsToDisable.Add(SkinParts.Leg);
							break;
						case "AnkleBoots":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.Shoes[MaterialsStorage.GetLastIndexShoes()]);
							PartsFemaleToDisable.Add(SkinFemaleParts.FootLower);
							PartsFemaleToDisable.Add(SkinFemaleParts.FootUpper);
							break;
						case "DressShoes":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.Shoes[MaterialsStorage.GetLastIndexShoes()]);
							PartsToDisable.Add(SkinParts.Foot);
							break;
						case "FemaleSneaker02":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.Shoes[MaterialsStorage.GetLastIndexShoes()]);
							PartsFemaleToDisable.Add(SkinFemaleParts.FootLower);
							PartsFemaleToDisable.Add(SkinFemaleParts.FootUpper);
							break;
						case "HighHeels":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.Shoes[MaterialsStorage.GetLastIndexShoes()]);
							PartsFemaleToDisable.Add(SkinFemaleParts.FootLower);
							break;
						case "MaleBoots":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.Shoes[MaterialsStorage.GetLastIndexShoes()]);
							if (TypeOfSkin == SkinType.Female)
							{
								PartsFemaleToDisable.Add(SkinFemaleParts.FootLower);
								PartsFemaleToDisable.Add(SkinFemaleParts.FootUpper);
								PartsFemaleToDisable.Add(SkinFemaleParts.LegsLower);
							}
							else
							{
								PartsToDisable.Add(SkinParts.Foot);
							}
							break;
						case "MaleSandals":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.Shoes[MaterialsStorage.GetLastIndexShoes()]);
							break;
						case "MaleSneaker02":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.Shoes[MaterialsStorage.GetLastIndexShoes()]);
							PartsToDisable.Add(SkinParts.Foot);
							break;
						case "Sandals":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.Shoes[MaterialsStorage.GetLastIndexShoes()]);
							break;
						case "Sneaker01":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.Shoes[MaterialsStorage.GetLastIndexShoes()]);
							PartsToDisable.Add(SkinParts.Foot);
							break;
						case "Sneaker01F":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.Shoes[MaterialsStorage.GetLastIndexShoes()]);
							PartsFemaleToDisable.Add(SkinFemaleParts.FootLower);
							PartsFemaleToDisable.Add(SkinFemaleParts.FootUpper);
							break;
						case "CropTop01":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.FemaleUpper[MaterialsStorage.GetLastIndexFemaleUpper()]);
							PartsFemaleToDisable.Add(SkinFemaleParts.Arms1);
							PartsFemaleToDisable.Add(SkinFemaleParts.Arms2);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast2);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast3);
							PartsFemaleToDisable.Add(SkinFemaleParts.StomachUpper);
							break;
						case "CropTop02":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.FemaleUpper[MaterialsStorage.GetLastIndexFemaleUpper()]);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast);
							break;
						case "DenimJacket":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.FemaleUpper[MaterialsStorage.GetLastIndexFemaleUpper()]);
							PartsFemaleToDisable.Add(SkinFemaleParts.Arms1);
							PartsFemaleToDisable.Add(SkinFemaleParts.Arms2);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast2);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast3);
							PartsFemaleToDisable.Add(SkinFemaleParts.StomachUpper);
							PartsFemaleToDisable.Add(SkinFemaleParts.StomachLower);
							break;
						case "HoodieFemale":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.FemaleUpper[MaterialsStorage.GetLastIndexFemaleUpper()]);
							PartsFemaleToDisable.Add(SkinFemaleParts.Arms1);
							PartsFemaleToDisable.Add(SkinFemaleParts.Arms2);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast2);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast3);
							PartsFemaleToDisable.Add(SkinFemaleParts.StomachUpper);
							PartsFemaleToDisable.Add(SkinFemaleParts.StomachLower);
							break;
						case "LeatherJacket":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.FemaleUpper[MaterialsStorage.GetLastIndexFemaleUpper()]);
							PartsFemaleToDisable.Add(SkinFemaleParts.Arms1);
							PartsFemaleToDisable.Add(SkinFemaleParts.Arms2);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast2);
							PartsFemaleToDisable.Add(SkinFemaleParts.StomachUpper);
							PartsFemaleToDisable.Add(SkinFemaleParts.StomachLower);
							break;
						case "Shirt":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.FemaleUpper[MaterialsStorage.GetLastIndexFemaleUpper()]);
							PartsFemaleToDisable.Add(SkinFemaleParts.Arms2);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast2);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast3);
							PartsFemaleToDisable.Add(SkinFemaleParts.StomachUpper);
							PartsFemaleToDisable.Add(SkinFemaleParts.StomachLower);
							break;
						case "TShirtFemale":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.FemaleUpper[MaterialsStorage.GetLastIndexFemaleUpper()]);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast2);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast3);
							PartsFemaleToDisable.Add(SkinFemaleParts.StomachUpper);
							PartsFemaleToDisable.Add(SkinFemaleParts.StomachLower);
							break;
						case "Vest":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.FemaleUpper[MaterialsStorage.GetLastIndexFemaleUpper()]);
							PartsFemaleToDisable.Add(SkinFemaleParts.Arms1);
							PartsFemaleToDisable.Add(SkinFemaleParts.Arms2);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast2);
							PartsFemaleToDisable.Add(SkinFemaleParts.Breast3);
							PartsFemaleToDisable.Add(SkinFemaleParts.StomachUpper);
							PartsFemaleToDisable.Add(SkinFemaleParts.StomachLower);
							break;
						case "Jeans":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.FemaleLower[MaterialsStorage.GetLastIndexFemaleLower()]);
							PartsFemaleToDisable.Add(SkinFemaleParts.LegsUpper);
							break;
						case "JeansBaggy":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.FemaleLower[MaterialsStorage.GetLastIndexFemaleLower()]);
							PartsFemaleToDisable.Add(SkinFemaleParts.LegsUpper);
							break;
						case "JoggingPants":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.FemaleLower[MaterialsStorage.GetLastIndexFemaleLower()]);
							PartsFemaleToDisable.Add(SkinFemaleParts.LegsUpper);
							break;
						case "Skirt":
							SetMaterialForAsset(in mesh_renderer, in MaterialsStorage.FemaleLower[MaterialsStorage.GetLastIndexFemaleLower()]);
							PartsFemaleToDisable.Add(SkinFemaleParts.LegsUpper);
							PartsFemaleToDisable.Add(SkinFemaleParts.LegsLower);
							PartsFemaleToDisable.Add(SkinFemaleParts.FootUpper);
							PartsFemaleToDisable.Add(SkinFemaleParts.FootLower);
							break;
						}
						for (int j = 0; j < mesh_renderer.materials.Length; j++)
						{
							if (apparel.Materials.Count != 0 && apparel.Materials[0].MaterialDefinitions.Count - 1 >= j)
							{
								List<CC_Apparel_Material_Definition> materialDefinitions = apparel.Materials[materialSelection].MaterialDefinitions;
								mesh_renderer.materials[j].SetColor("_Tint", materialDefinitions[j].MainTint);
								mesh_renderer.materials[j].SetColor("_Tint_R", materialDefinitions[j].TintR);
								mesh_renderer.materials[j].SetColor("_Tint_G", materialDefinitions[j].TintG);
								mesh_renderer.materials[j].SetColor("_Tint_B", materialDefinitions[j].TintB);
								if ((bool)materialDefinitions[j].Print)
								{
									mesh_renderer.materials[j].SetTexture("_Print", materialDefinitions[j].Print);
								}
								else
								{
									mesh_renderer.materials[j].SetTexture("_Print", Resources.Load<Texture2D>("T_Transparent"));
								}
							}
						}
					}
					if (apparel.AddCopyPoseScript)
					{
						gameObject.AddComponent<CopyPose>();
					}
					else
					{
						componentsInChildren = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
						foreach (SkinnedMeshRenderer skinnedMeshRenderer3 in componentsInChildren)
						{
							if (skinnedMeshRenderer3 == null)
							{
								Debug.LogError($"[CC.setApparel] null SMR while binding bones on apparel '{apparel.Name}' slot {slot}");
								continue;
							}
							Transform[] array = new Transform[skinnedMeshRenderer3.bones.Length];
							for (int k = 0; k < skinnedMeshRenderer3.bones.Length; k++)
							{
								if (!(skinnedMeshRenderer3.bones[k] == null))
								{
									Transform transform = ((CharacterRootBone != null) ? CharacterRootBone : ((MainMesh != null) ? MainMesh.rootBone : null));
									if (transform != null)
									{
										array[k] = FindChildByName(skinnedMeshRenderer3.bones[k].name, transform);
									}
								}
							}
							skinnedMeshRenderer3.bones = array;
							skinnedMeshRenderer3.gameObject.layer = LayerMask.NameToLayer("Customer");
						}
					}
				}
				if (apparel.FootOffset.HeightOffset >= 0f)
				{
					TransformBone[] componentsInChildren2 = base.gameObject.GetComponentsInChildren<TransformBone>();
					for (int i = 0; i < componentsInChildren2.Length; i++)
					{
						componentsInChildren2[i].SetOffset(apparel.FootOffset);
					}
				}
				setTextureProperty(new CC_Property
				{
					propertyName = ApparelTables[slot].MaskProperty
				}, save: false, apparel.Mask);
				StoredCharacterData.ApparelNames[slot] = apparel.Name;
				StoredCharacterData.ApparelMaterials[slot] = materialSelection;
			}
			DisableParts();
		}

		public void setApparelByName(string name, int slot, int materialSelection)
		{
			int num = ApparelTables[slot].Items.FindIndex((scrObj_Apparel.Apparel t) => t.Name == name);
			if (num != -1)
			{
				setApparel(num, slot, materialSelection);
			}
		}

		private Transform FindChildByName(string name, Transform parentObj)
		{
			if (parentObj.name == name)
			{
				return parentObj.transform;
			}
			foreach (Transform item in parentObj)
			{
				Transform transform = FindChildByName(name, item);
				if ((bool)transform)
				{
					return transform;
				}
			}
			return null;
		}

		public void setBlendshapeByName(string name, float value, bool save = true)
		{
			if (name != "")
			{
				BlendshapeManager[] componentsInChildren = base.gameObject.GetComponentsInChildren<BlendshapeManager>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].setBlendshape(name, value);
				}
				if (save)
				{
					saveProperty(ref StoredCharacterData.Blendshapes, new CC_Property
					{
						propertyName = name,
						floatValue = value
					});
				}
			}
		}

		public List<Material> getRelevantMaterials(int materialIndex, string meshTag)
		{
			List<Material> list = new List<Material>();
			if (materialIndex != -1)
			{
				if (meshTag != "")
				{
					foreach (SkinnedMeshRenderer item3 in getMeshByTag(meshTag))
					{
						if (item3.materials.Length > materialIndex)
						{
							list.Add(item3.materials[materialIndex]);
						}
					}
				}
				else
				{
					SkinnedMeshRenderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
					foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
					{
						if (skinnedMeshRenderer.materials.Length > materialIndex)
						{
							list.Add(skinnedMeshRenderer.materials[materialIndex]);
						}
					}
				}
			}
			else if (meshTag != "")
			{
				foreach (SkinnedMeshRenderer item4 in getMeshByTag(meshTag))
				{
					Material[] materials = item4.materials;
					foreach (Material item in materials)
					{
						list.Add(item);
					}
				}
			}
			else
			{
				SkinnedMeshRenderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					Material[] materials = componentsInChildren[i].materials;
					foreach (Material item2 in materials)
					{
						list.Add(item2);
					}
				}
			}
			return list;
		}

		public List<SkinnedMeshRenderer> getMeshByTag(string tag)
		{
			List<SkinnedMeshRenderer> list = new List<SkinnedMeshRenderer>();
			Transform[] componentsInChildren = base.transform.GetComponentsInChildren<Transform>();
			foreach (Transform transform in componentsInChildren)
			{
				if (transform.tag == tag)
				{
					SkinnedMeshRenderer[] componentsInChildren2 = transform.GetComponentsInChildren<SkinnedMeshRenderer>();
					foreach (SkinnedMeshRenderer item in componentsInChildren2)
					{
						list.Add(item);
					}
				}
			}
			return list;
		}

		public void setTextureProperty(CC_Property p, bool save = false, Texture2D t = null)
		{
			foreach (Material relevantMaterial in getRelevantMaterials(p.materialIndex, p.meshTag))
			{
				relevantMaterial.SetTexture(p.propertyName, (t != null) ? t : ((Texture2D)Resources.Load(p.stringValue)));
			}
			if (save)
			{
				saveProperty(ref StoredCharacterData.TextureProperties, p);
			}
		}

		public void setFloatProperty(CC_Property p, bool save = false)
		{
			foreach (Material relevantMaterial in getRelevantMaterials(p.materialIndex, p.meshTag))
			{
				relevantMaterial.SetFloat(p.propertyName, p.floatValue);
			}
			if (p.propertyName == "Height")
			{
				ScaleCharacter[] componentsInChildren = base.gameObject.GetComponentsInChildren<ScaleCharacter>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].SetHeight(p.floatValue);
				}
			}
			if (p.propertyName == "Width")
			{
				ScaleCharacter[] componentsInChildren = base.gameObject.GetComponentsInChildren<ScaleCharacter>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].SetWidth(p.floatValue);
				}
			}
			if (save)
			{
				saveProperty(ref StoredCharacterData.FloatProperties, p);
			}
		}

		public void setColorProperty(CC_Property p, Color c, bool save = false)
		{
			foreach (Material relevantMaterial in getRelevantMaterials(p.materialIndex, p.meshTag))
			{
				string text = ((relevantMaterial.name != null) ? relevantMaterial.name : "");
				if (p.propertyName == "_Hair_Color")
				{
					if (text.StartsWith("M_Hair") || text.StartsWith("Hair_"))
					{
						relevantMaterial.SetColor("_BaseColor", c);
					}
				}
				else if (p.propertyName == "_Eye_Color" && ((relevantMaterial.shader != null) ? relevantMaterial.shader.name : "") == "Shader Graphs/Shader_Eyes")
				{
					relevantMaterial.SetColor("_BaseColor", c);
				}
				relevantMaterial.SetColor(p.propertyName, c);
			}
			p.stringValue = ColorUtility.ToHtmlStringRGBA(c);
			if (save)
			{
				saveProperty(ref StoredCharacterData.ColorProperties, p);
			}
		}

		public void setHairColor(CC_Property p, Color color, int slot, bool save = false)
		{
			setColorProperty(p, color);
			setColorProperty(new CC_Property
			{
				propertyName = HairTables[(slot != -1) ? slot : 0].TintProperty
			}, color);
			if (!save)
			{
				return;
			}
			if (slot == -1)
			{
				for (int i = 0; i < StoredCharacterData.HairColor.Count; i++)
				{
					StoredCharacterData.HairColor[i] = p;
				}
			}
			else
			{
				StoredCharacterData.HairColor[slot] = p;
			}
		}

		public void saveProperty(ref List<CC_Property> properties, CC_Property p)
		{
			int num = properties.FindIndex((CC_Property t) => t.materialIndex == p.materialIndex && t.propertyName == p.propertyName && t.meshTag == p.meshTag);
			if (num == -1)
			{
				properties.Add(p);
			}
			else
			{
				properties[num] = p;
			}
		}
	}
}
