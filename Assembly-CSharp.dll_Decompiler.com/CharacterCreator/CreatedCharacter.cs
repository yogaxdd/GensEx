using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace CharacterCreator;

public class CreatedCharacter : MonoBehaviour
{
	[Serializable]
	public class SerializedCharaOption
	{
		public CharacterMeshOptionType optionType;

		public int meshIndex;

		public int matIndex;
	}

	public class ChosenOption
	{
		public CharacterMeshOption meshOption;

		[NonSerialized]
		public SkinnedMeshRenderer meshObject;

		[NonSerialized]
		public MeshRenderer unskinnedMeshObject;

		private List<ChosenOption> dependentObjects;

		public int chosenMat = -1;

		public int chosenMat2 = -1;

		public int chosenMat3 = -1;

		public int chosenMesh = -1;

		public ChosenOption(CreatedCharacter chara, CharacterMeshOption option, bool forceHat = false)
		{
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			if (chara.options.options.ContainsKey(option.optionType))
			{
				chosenMesh = Array.IndexOf(chara.options.options[option.optionType], option);
			}
			meshOption = option;
			if ((Object)(object)option.mesh != (Object)null)
			{
				meshObject = Object.Instantiate<SkinnedMeshRenderer>(option.mesh, ((Component)chara).transform);
				((Renderer)meshObject).renderingLayerMask = RenderingLayerMask.op_Implicit(chara.layerMask);
				chara.renderers.Add((Renderer)(object)meshObject);
				((Renderer)meshObject).shadowCastingMode = (ShadowCastingMode)(option.castShadows ? 1 : 0);
				meshObject.updateWhenOffscreen = true;
				chara.MapBones(meshObject);
				if ((Object)(object)option.secondMaterial != (Object)null && ((Renderer)meshObject).materials.Length > 1)
				{
					Material[] materials = ((Renderer)meshObject).materials;
					materials[1] = option.secondMaterial;
					((Renderer)meshObject).materials = materials;
				}
				if (option.optionType == CharacterMeshOptionType.Eyes)
				{
					chara.eyeRenderer = meshObject;
				}
			}
			else
			{
				meshObject = null;
			}
			bool useHatDefault = false;
			if ((Object)(object)option.unskinnedMesh != (Object)null)
			{
				Transform val = chara.referenceBones[(int)option.unskinnedBoneOption];
				MeshRenderer unskinnedMesh;
				if ((Object)(object)option.hatDefault != (Object)null && (forceHat || (chara.hairCutter != null && (Object)(object)chara.hairCutter.unskinnedMeshObject != (Object)null)))
				{
					unskinnedMesh = option.hatDefault.unskinnedMesh;
					useHatDefault = true;
				}
				else
				{
					unskinnedMesh = option.unskinnedMesh;
				}
				unskinnedMeshObject = Object.Instantiate<MeshRenderer>(unskinnedMesh, val);
				((Renderer)unskinnedMeshObject).renderingLayerMask = RenderingLayerMask.op_Implicit(chara.layerMask);
				chara.renderers.Add((Renderer)(object)unskinnedMeshObject);
				((Component)unskinnedMeshObject).transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
				((Component)unskinnedMeshObject).transform.position = ((Component)chara).transform.position;
				Vector3 defaultPosOfBone = GetDefaultPosOfBone(chara, val);
				((Component)unskinnedMeshObject).transform.localPosition = -defaultPosOfBone;
				if (option.cutHair)
				{
					chara.hairCutter = this;
					chara.FixHairCutoff();
				}
			}
			else
			{
				unskinnedMeshObject = null;
			}
			dependentObjects = new List<ChosenOption>();
			for (int i = 0; i < option.requiredOtherMeshes.Length; i++)
			{
				CharacterMeshOptionType optionType = option.requiredOtherMeshes[i].optionType;
				int matIndex = 0;
				if (chara.chosenOptions.ContainsKey(optionType) && option.materialOptions.Length > chara.chosenOptions[optionType].chosenMat)
				{
					matIndex = chara.chosenOptions[optionType].chosenMat;
				}
				ChosenOption chosenOption = new ChosenOption(chara, option.requiredOtherMeshes[i]);
				dependentObjects.Add(chosenOption);
				if (chosenOption.meshOption.materialOptions.Length != 0)
				{
					chosenOption.ChooseMat(0, matIndex, useHatDefault);
				}
			}
		}

		public void Remove(CreatedCharacter chara)
		{
			CharacterMeshOption[] disallowedOtherMeshes = meshOption.disallowedOtherMeshes;
			foreach (CharacterMeshOption option in disallowedOtherMeshes)
			{
				chara.ReturnMissing(option);
			}
			for (int j = 0; j < dependentObjects.Count; j++)
			{
				dependentObjects[j].Remove(chara);
			}
			if ((Object)(object)meshObject != (Object)null)
			{
				chara.renderers.Remove((Renderer)(object)meshObject);
				Object.Destroy((Object)(object)((Component)meshObject).gameObject);
			}
			if ((Object)(object)unskinnedMeshObject != (Object)null)
			{
				chara.renderers.Remove((Renderer)(object)unskinnedMeshObject);
				Object.Destroy((Object)(object)((Component)unskinnedMeshObject).gameObject);
				if (chara.hairCutter == this)
				{
					chara.hairCutter = null;
					chara.FixHairCutoff();
				}
			}
		}

		public bool RemoveOptionFromTree(CreatedCharacter chara, CharacterMeshOption option)
		{
			if ((Object)(object)option == (Object)(object)meshOption)
			{
				Remove(chara);
				return true;
			}
			for (int i = 0; i < dependentObjects.Count; i++)
			{
				if (dependentObjects[i].RemoveOptionFromTree(chara, option))
				{
					dependentObjects.RemoveAt(i);
					i--;
				}
			}
			return false;
		}

		public void ChooseMat(int matNum, int matIndex, bool useHatDefault)
		{
			if (meshOption.skin)
			{
				return;
			}
			if ((Object)(object)meshObject != (Object)null && ((Renderer)meshObject).sharedMaterials.Length > matNum)
			{
				switch (matNum)
				{
				case 0:
					chosenMat = matIndex;
					break;
				case 1:
					chosenMat2 = matIndex;
					break;
				case 2:
					chosenMat3 = matIndex;
					break;
				}
				MaterialOption[] array = matNum switch
				{
					1 => meshOption.materialOptions2, 
					0 => meshOption.materialOptions, 
					_ => meshOption.materialOptions3, 
				};
				List<Material> list = new List<Material>();
				((Renderer)meshObject).GetSharedMaterials(list);
				list[matNum] = array[matIndex].material;
				((Renderer)meshObject).SetSharedMaterials(list);
				if (dependentObjects.Count > 0)
				{
					foreach (ChosenOption dependentObject in dependentObjects)
					{
						if (dependentObject.meshOption.copyMatOption)
						{
							dependentObject.ChooseMat(matNum, matIndex, useHatDefault);
						}
					}
				}
			}
			if ((Object)(object)unskinnedMeshObject != (Object)null && ((Renderer)unskinnedMeshObject).sharedMaterials.Length > matNum)
			{
				chosenMat = matIndex;
				MaterialOption[] array2 = (useHatDefault ? meshOption.hatDefault.materialOptions : (matNum switch
				{
					1 => meshOption.materialOptions2, 
					0 => meshOption.materialOptions, 
					_ => meshOption.materialOptions3, 
				}));
				List<Material> list2 = new List<Material>();
				((Renderer)unskinnedMeshObject).GetSharedMaterials(list2);
				list2[matNum] = array2[matIndex].material;
				((Renderer)unskinnedMeshObject).SetSharedMaterials(list2);
			}
		}

		public void ApplySkin(Material newSkin)
		{
			if (meshOption.skin)
			{
				if ((Object)(object)meshObject != (Object)null)
				{
					((Renderer)meshObject).material = newSkin;
				}
				if ((Object)(object)unskinnedMeshObject != (Object)null)
				{
					((Renderer)unskinnedMeshObject).material = newSkin;
				}
			}
			foreach (ChosenOption dependentObject in dependentObjects)
			{
				dependentObject.ApplySkin(newSkin);
			}
		}

		private Vector3 GetDefaultPosOfBone(CreatedCharacter chara, Transform bone)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			Vector3 val = Vector3.zero;
			while ((Object)(object)bone != (Object)(object)((Component)chara).transform)
			{
				if (chara.animator.avatar.humanDescription.skeleton.Any((SkeletonBone x) =>
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					return x.name == ((Object)bone).name;
				}))
				{
					SkeletonBone val2 = chara.animator.avatar.humanDescription.skeleton.First((SkeletonBone x) =>
					{
						//IL_0000: Unknown result type (might be due to invalid IL or missing references)
						return x.name == ((Object)bone).name;
					});
					val = val2.rotation * val;
					val += val2.position;
					bone = bone.parent;
				}
			}
			return val;
		}

		public ChosenOption FindOptionByTypeInTree(CharacterMeshOptionType type)
		{
			if (!meshOption.symbolic && meshOption.optionType == type)
			{
				return this;
			}
			foreach (ChosenOption dependentObject in dependentObjects)
			{
				if (dependentObject.FindOptionByTypeInTree(type) != null)
				{
					return dependentObject;
				}
			}
			return null;
		}

		public void RebuildMissing(CreatedCharacter chara, CharacterMeshOption option)
		{
			if (Enumerable.Contains(meshOption.requiredOtherMeshes, option) && dependentObjects.Where((ChosenOption x) => (Object)(object)x.meshOption == (Object)(object)option).Count() == 0)
			{
				bool useHatDefault = (Object)(object)option.hatDefault != (Object)null && chara.hairCutter != null && (Object)(object)chara.hairCutter.unskinnedMeshObject != (Object)null;
				ChosenOption chosenOption = new ChosenOption(chara, option);
				CharacterMeshOptionType optionType = option.optionType;
				int matIndex = 0;
				if (chara.chosenOptions.ContainsKey(optionType) && option.materialOptions.Length > chara.chosenOptions[optionType].chosenMat)
				{
					matIndex = chara.chosenOptions[optionType].chosenMat;
				}
				dependentObjects.Add(chosenOption);
				if (chosenOption.meshOption.materialOptions.Length != 0)
				{
					chosenOption.ChooseMat(0, matIndex, useHatDefault);
				}
			}
			foreach (ChosenOption dependentObject in dependentObjects)
			{
				dependentObject.RebuildMissing(chara, option);
			}
		}
	}

	public CharacterOptions options;

	public Animator animator;

	private GenericDictionary<CharacterMeshOptionType, ChosenOption> chosenOptions;

	[Header("References")]
	public Transform rootBone;

	public Transform[] referenceBones;

	public RenderingLayerMask layerMask = RenderingLayerMask.defaultRenderingLayerMask;

	private int skinIndex;

	private Color eyeColor = Color.blue;

	private Material skin;

	private ChosenOption hairCutter;

	public List<Renderer> renderers = new List<Renderer>();

	[NonSerialized]
	public SkinnedMeshRenderer eyeRenderer;

	private bool generated;

	private float lastEyeOffset;

	private float eyeSpeed = 1f;

	private void Awake()
	{
		if (PlayerData.activeFile != null && PlayerData.activeFile.appearance != null && PlayerData.activeFile.appearance.meshOptions.Count > 0)
		{
			Generate(PlayerData.activeFile.appearance);
			generated = true;
		}
	}

	private void Start()
	{
		if (!generated)
		{
			PlayerData.activeFile.appearance = GameManager.instance.settings.defaultChara;
			Generate(GameManager.instance.settings.defaultChara);
		}
	}

	public ChosenOption GetChosenOption(CharacterMeshOptionType optionType)
	{
		return chosenOptions[optionType];
	}

	public int GetSkin()
	{
		return skinIndex;
	}

	public Color GetEyeColor()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return eyeColor;
	}

	public SerializeableChosenOptions GetChosenOptions()
	{
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		List<SerializeableChosenOption> list = new List<SerializeableChosenOption>();
		foreach (KeyValuePair<CharacterMeshOptionType, CharacterMeshOption[]> option in options.options)
		{
			int chosenMat;
			int chosenMat2;
			int chosenMat3;
			CharacterMeshOption characterMeshOption;
			if (option.Value[0].symbolic)
			{
				ChosenOption chosenOption = FindOptionByType(option.Key);
				chosenMat = chosenOption.chosenMat;
				chosenMat2 = chosenOption.chosenMat2;
				chosenMat3 = chosenOption.chosenMat3;
				characterMeshOption = options.options[option.Key][0];
			}
			else
			{
				chosenMat = chosenOptions[option.Key].chosenMat;
				chosenMat2 = chosenOptions[option.Key].chosenMat2;
				chosenMat3 = chosenOptions[option.Key].chosenMat3;
				characterMeshOption = chosenOptions[option.Key].meshOption;
			}
			int meshIndex = Array.IndexOf(options.options[characterMeshOption.optionType], characterMeshOption);
			list.Add(new SerializeableChosenOption(meshIndex, chosenMat, chosenMat2, chosenMat3, characterMeshOption.optionType));
		}
		return new SerializeableChosenOptions(list, skinIndex, eyeColor);
	}

	public void Generate(SerializeableChosenOptions newOptions)
	{
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		generated = true;
		chosenOptions = new GenericDictionary<CharacterMeshOptionType, ChosenOption>();
		hairCutter = null;
		SkinnedMeshRenderer[] componentsInChildren = ((Component)this).gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer val in componentsInChildren)
		{
			if (Application.isPlaying)
			{
				Object.Destroy((Object)(object)((Component)val).gameObject);
			}
			else
			{
				Object.DestroyImmediate((Object)(object)((Component)val).gameObject);
			}
		}
		Transform[] array = referenceBones;
		for (int i = 0; i < array.Length; i++)
		{
			MeshRenderer[] componentsInChildren2 = ((Component)array[i]).GetComponentsInChildren<MeshRenderer>();
			foreach (MeshRenderer val2 in componentsInChildren2)
			{
				if (Application.isPlaying)
				{
					Object.Destroy((Object)(object)((Component)val2).gameObject);
				}
				else
				{
					Object.DestroyImmediate((Object)(object)((Component)val2).gameObject);
				}
			}
		}
		renderers.Clear();
		foreach (SerializeableChosenOption meshOption in newOptions.meshOptions)
		{
			CharacterMeshOption characterMeshOption = options.options[meshOption.optionType][meshOption.meshIndex];
			if (!characterMeshOption.symbolic)
			{
				ChooseOption(characterMeshOption.optionType, characterMeshOption);
			}
			if (meshOption.materialIndex >= 0)
			{
				ApplyMat(characterMeshOption, 0, meshOption.materialIndex);
			}
			if (meshOption.materialIndex2 >= 0)
			{
				ApplyMat(characterMeshOption, 1, meshOption.materialIndex2);
			}
			if (meshOption.materialIndex3 >= 0)
			{
				ApplyMat(characterMeshOption, 2, meshOption.materialIndex3);
			}
		}
		ApplySkin(newOptions.skinIndex);
		SerializeableChosenOption serializeableChosenOption = newOptions.meshOptions.FirstOrDefault((SerializeableChosenOption x) => x.optionType == CharacterMeshOptionType.Mouth);
		if (serializeableChosenOption != null)
		{
			ForceMouthMat(serializeableChosenOption.materialIndex);
		}
		SetIrisColor(newOptions.eyeColor);
		animator.Rebind();
	}

	public void ReturnMissing(CharacterMeshOption option)
	{
		foreach (KeyValuePair<CharacterMeshOptionType, ChosenOption> chosenOption in chosenOptions)
		{
			if (chosenOption.Value != null)
			{
				chosenOption.Value.RebuildMissing(this, option);
			}
		}
	}

	public void ChooseFirstOption()
	{
		chosenOptions = new GenericDictionary<CharacterMeshOptionType, ChosenOption>();
		foreach (KeyValuePair<CharacterMeshOptionType, CharacterMeshOption[]> option in options.options)
		{
			if (option.Value.Length != 0 && !option.Value[0].symbolic)
			{
				ChooseOption(option.Key, option.Value[0]);
			}
		}
		FixHairCutoff();
		ApplySkin(0);
	}

	public void ChooseOption(CharacterMeshOptionType optionType, CharacterMeshOption option)
	{
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		CharacterMeshOption[] disallowedOtherMeshes = option.disallowedOtherMeshes;
		foreach (CharacterMeshOption option2 in disallowedOtherMeshes)
		{
			CharacterMeshOptionType[] array = chosenOptions.Keys.ToArray();
			foreach (CharacterMeshOptionType key in array)
			{
				if (chosenOptions.ContainsKey(key) && chosenOptions[key] != null && chosenOptions[key].RemoveOptionFromTree(this, option2))
				{
					chosenOptions[key] = null;
				}
			}
		}
		if (chosenOptions.ContainsKey(optionType) && chosenOptions[optionType] != null)
		{
			if (!option.skin && option.materialOptions != null && option.materialOptions.Length > 1)
			{
				Material oldMat = ((chosenOptions[optionType].chosenMat == -1) ? null : chosenOptions[optionType].meshOption.materialOptions[chosenOptions[optionType].chosenMat].material);
				if ((Object)(object)oldMat != (Object)null)
				{
					IEnumerable<(int, MaterialOption)> source = from x in option.materialOptions.Select((MaterialOption v, int item) => (i: item, v: v))
						where (Object)(object)x.v.material == (Object)(object)oldMat
						select x;
					if (source.Count() > 0)
					{
						num = source.First().Item1;
					}
				}
			}
			if (!option.skin && option.materialOptions2 != null && option.materialOptions2.Length > 1)
			{
				Material oldMat2 = ((chosenOptions[optionType].chosenMat2 == -1) ? null : chosenOptions[optionType].meshOption.materialOptions2[chosenOptions[optionType].chosenMat2].material);
				if ((Object)(object)oldMat2 != (Object)null)
				{
					IEnumerable<(int, MaterialOption)> source2 = from x in option.materialOptions2.Select((MaterialOption v, int item) => (i: item, v: v))
						where (Object)(object)x.v.material == (Object)(object)oldMat2
						select x;
					if (source2.Count() > 0)
					{
						num2 = source2.First().Item1;
					}
				}
			}
			if (!option.skin && option.materialOptions3 != null && option.materialOptions3.Length > 1)
			{
				Material oldMat3 = ((chosenOptions[optionType].chosenMat3 == -1) ? null : chosenOptions[optionType].meshOption.materialOptions3[chosenOptions[optionType].chosenMat3].material);
				if ((Object)(object)oldMat3 != (Object)null)
				{
					IEnumerable<(int, MaterialOption)> source3 = from x in option.materialOptions3.Select((MaterialOption v, int item) => (i: item, v: v))
						where (Object)(object)x.v.material == (Object)(object)oldMat3
						select x;
					if (source3.Count() > 0)
					{
						num3 = source3.First().Item1;
					}
				}
			}
			chosenOptions[optionType].Remove(this);
		}
		ChosenOption chosenOption = new ChosenOption(this, option);
		chosenOption.ApplySkin(skin);
		if (option.materialOptions.Length != 0)
		{
			bool useHatDefault = (Object)(object)option.hatDefault != (Object)null && hairCutter != null && (Object)(object)hairCutter.unskinnedMeshObject != (Object)null;
			if (num >= 0)
			{
				chosenOption.ChooseMat(0, num, useHatDefault);
			}
			else
			{
				chosenOption.ChooseMat(0, 0, useHatDefault);
			}
			if (num2 >= 0)
			{
				chosenOption.ChooseMat(1, num2, useHatDefault);
			}
			else
			{
				chosenOption.ChooseMat(1, 0, useHatDefault);
			}
			if (num3 >= 0)
			{
				chosenOption.ChooseMat(2, num3, useHatDefault);
			}
			else
			{
				chosenOption.ChooseMat(2, 0, useHatDefault);
			}
		}
		if (chosenOptions.ContainsKey(optionType))
		{
			chosenOptions[optionType] = chosenOption;
		}
		else
		{
			chosenOptions.Add(optionType, chosenOption);
		}
		if (option.optionType == CharacterMeshOptionType.Hair)
		{
			FixHairCutoff();
		}
		if (option.optionType == CharacterMeshOptionType.Eyes)
		{
			UpdateIrisColor();
		}
	}

	public void SetIrisColor(Color color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		eyeColor = color;
		UpdateIrisColor();
	}

	private void UpdateIrisColor()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ChosenOption chosenOption = FindOptionByType(CharacterMeshOptionType.Iris);
		if (chosenOption != null)
		{
			((Renderer)chosenOption.meshObject).material.SetColor("_IrisColor", eyeColor);
		}
	}

	public void ApplySkin(int skinIndex)
	{
		this.skinIndex = skinIndex;
		skin = options.skinMaterialOptions[skinIndex].material;
		foreach (KeyValuePair<CharacterMeshOptionType, ChosenOption> chosenOption in chosenOptions)
		{
			chosenOption.Value.ApplySkin(skin);
		}
	}

	public void ApplyMat(CharacterMeshOption option, int matNum, int matIndex)
	{
		ChosenOption chosenOption = null;
		if (option.symbolic)
		{
			chosenOption = FindOptionByType(option.optionType);
		}
		else
		{
			foreach (KeyValuePair<CharacterMeshOptionType, ChosenOption> chosenOption2 in chosenOptions)
			{
				if (chosenOption2.Value != null && (Object)(object)chosenOption2.Value.meshOption == (Object)(object)option)
				{
					chosenOption = chosenOption2.Value;
				}
			}
		}
		if (chosenOption != null)
		{
			bool useHatDefault = (Object)(object)option.hatDefault != (Object)null && hairCutter != null && (Object)(object)hairCutter.unskinnedMeshObject != (Object)null;
			chosenOption.ChooseMat(matNum, matIndex, useHatDefault);
			if (option.optionType == CharacterMeshOptionType.Hair)
			{
				FixHairCutoff();
			}
			if (option.optionType == CharacterMeshOptionType.Eyes)
			{
				UpdateIrisColor();
			}
		}
	}

	public ChosenOption FindOptionByType(CharacterMeshOptionType type)
	{
		foreach (KeyValuePair<CharacterMeshOptionType, ChosenOption> chosenOption2 in chosenOptions)
		{
			if (chosenOption2.Value != null)
			{
				ChosenOption chosenOption = chosenOption2.Value.FindOptionByTypeInTree(type);
				if (chosenOption != null)
				{
					return chosenOption;
				}
			}
		}
		return null;
	}

	private void MapBones(SkinnedMeshRenderer renderer)
	{
		Transform[] array = new Transform[renderer.bones.Length];
		for (int i = 0; i < renderer.bones.Length; i++)
		{
			Transform[] componentsInChildren = ((Component)rootBone).GetComponentsInChildren<Transform>();
			foreach (Transform val in componentsInChildren)
			{
				if (((Object)val).name == ((Object)renderer.bones[i]).name)
				{
					array[i] = val;
				}
			}
		}
		renderer.bones = array;
	}

	public void FixHairCutoff()
	{
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		if (!chosenOptions.ContainsKey(CharacterMeshOptionType.Hair))
		{
			return;
		}
		ChosenOption chosenOption = chosenOptions[CharacterMeshOptionType.Hair];
		if (chosenOption != null && (Object)(object)chosenOption.unskinnedMeshObject != (Object)null)
		{
			int chosenMat = chosenOption.chosenMat;
			ChosenOption chosenOption2 = new ChosenOption(this, chosenOptions[CharacterMeshOptionType.Hair].meshOption);
			bool useHatDefault = (Object)(object)chosenOption2.meshOption.hatDefault != (Object)null && hairCutter != null && (Object)(object)hairCutter.unskinnedMeshObject != (Object)null;
			if (chosenOption2.meshOption.materialOptions.Length != 0)
			{
				chosenOption2.ChooseMat(0, chosenMat, useHatDefault);
			}
			if (renderers.Contains((Renderer)(object)chosenOptions[CharacterMeshOptionType.Hair].unskinnedMeshObject))
			{
				renderers.Remove((Renderer)(object)chosenOptions[CharacterMeshOptionType.Hair].unskinnedMeshObject);
			}
			Object.Destroy((Object)(object)((Component)chosenOptions[CharacterMeshOptionType.Hair].unskinnedMeshObject).gameObject);
			chosenOptions[CharacterMeshOptionType.Hair] = chosenOption2;
			chosenOption = chosenOption2;
			if (hairCutter != null && (Object)(object)hairCutter.unskinnedMeshObject != (Object)null)
			{
				Vector3 val = ((Component)chosenOption.unskinnedMeshObject).transform.InverseTransformPoint(((Component)hairCutter.unskinnedMeshObject).transform.TransformPoint(hairCutter.meshOption.cutoffPoint));
				Vector3 val2 = ((Component)chosenOption.unskinnedMeshObject).transform.InverseTransformDirection(((Component)hairCutter.unskinnedMeshObject).transform.TransformDirection(hairCutter.meshOption.cutoffNormal));
				((Renderer)chosenOption.unskinnedMeshObject).material.SetVector("_PlanePosition", Vector4.op_Implicit(val));
				((Renderer)chosenOption.unskinnedMeshObject).material.SetVector("_PlaneNormal", Vector4.op_Implicit(val2));
			}
			else
			{
				((Renderer)chosenOption.unskinnedMeshObject).material.SetVector("_PlanePosition", Vector4.op_Implicit(Vector3.up * 100f));
				((Renderer)chosenOption.unskinnedMeshObject).material.SetVector("_PlaneNormal", Vector4.op_Implicit(Vector3.up));
			}
		}
	}

	public void FixHairCutoff(Hat hat)
	{
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		if (!chosenOptions.ContainsKey(CharacterMeshOptionType.Hair))
		{
			return;
		}
		ChosenOption chosenOption = chosenOptions[CharacterMeshOptionType.Hair];
		if (chosenOption != null && (Object)(object)chosenOption.unskinnedMeshObject != (Object)null)
		{
			int chosenMat = chosenOption.chosenMat;
			ChosenOption chosenOption2 = new ChosenOption(this, chosenOptions[CharacterMeshOptionType.Hair].meshOption, (Object)(object)hat != (Object)null);
			bool useHatDefault = (Object)(object)chosenOption2.meshOption.hatDefault != (Object)null && (Object)(object)hat != (Object)null;
			if (chosenOption2.meshOption.materialOptions.Length != 0)
			{
				chosenOption2.ChooseMat(0, chosenMat, useHatDefault);
			}
			if (renderers.Contains((Renderer)(object)chosenOptions[CharacterMeshOptionType.Hair].unskinnedMeshObject))
			{
				renderers.Remove((Renderer)(object)chosenOptions[CharacterMeshOptionType.Hair].unskinnedMeshObject);
			}
			Object.Destroy((Object)(object)((Component)chosenOptions[CharacterMeshOptionType.Hair].unskinnedMeshObject).gameObject);
			chosenOptions[CharacterMeshOptionType.Hair] = chosenOption2;
			chosenOption = chosenOption2;
			if ((Object)(object)hat != (Object)null)
			{
				Vector3 val = ((Component)chosenOption.unskinnedMeshObject).transform.InverseTransformPoint(((Component)hat).transform.TransformPoint(hat.hatSO.hairCutoffPoint));
				Vector3 val2 = ((Component)chosenOption.unskinnedMeshObject).transform.InverseTransformDirection(((Component)hat).transform.TransformDirection(hat.hatSO.hairCutoffNormal));
				((Renderer)chosenOption.unskinnedMeshObject).material.SetVector("_PlanePosition", Vector4.op_Implicit(val));
				((Renderer)chosenOption.unskinnedMeshObject).material.SetVector("_PlaneNormal", Vector4.op_Implicit(val2));
			}
			else
			{
				((Renderer)chosenOption.unskinnedMeshObject).material.SetVector("_PlanePosition", Vector4.op_Implicit(Vector3.up * 100f));
				((Renderer)chosenOption.unskinnedMeshObject).material.SetVector("_PlaneNormal", Vector4.op_Implicit(Vector3.up));
			}
			SkinnedMeshRenderer meshObject = chosenOptions[CharacterMeshOptionType.Nose].meshObject;
			if ((Object)(object)meshObject != (Object)null)
			{
				((Component)meshObject).gameObject.SetActive((Object)(object)hat == (Object)null || !hat.hatSO.hideNose);
			}
		}
	}

	public void LookAt(Vector3 target)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		ChosenOption chosenOption = FindOptionByType(CharacterMeshOptionType.Iris);
		if (chosenOption != null)
		{
			Vector3 val = ((Component)this).transform.InverseTransformPoint(target);
			float num = Mathf.MoveTowards(lastEyeOffset, val.normalized.x * 0.15f, eyeSpeed * Time.fixedDeltaTime);
			((Renderer)chosenOption.meshObject).material.SetVector("_Offset", Vector4.op_Implicit(new Vector2(num, 0f)));
			lastEyeOffset = num;
		}
	}

	public void ForceMouthMat(int mat)
	{
		FindOptionByType(CharacterMeshOptionType.Mouth)?.ChooseMat(0, mat, useHatDefault: false);
	}

	public CreatedCharacter()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
	}
}
