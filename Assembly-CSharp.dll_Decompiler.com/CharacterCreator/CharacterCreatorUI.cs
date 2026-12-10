using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace CharacterCreator;

public class CharacterCreatorUI : MonoBehaviour
{
	public CreatedCharacter chara;

	public float rotateSpeed = 50f;

	public Color selectedBtnColor;

	public Color unselectedBtnColor;

	public AudioClip music;

	[Header("Prefabs")]
	public CharacterOptionButton optionButton;

	public CharacterOptionTypeButton optionTypeButton;

	public MaterialOptionButton materialButton;

	public MaterialOptionButton bigMaterialButton;

	[Header("References")]
	public RectTransform optionTypeMenu;

	public RectTransform optionMenu;

	public RectTransform bigMaterialsMenu;

	public RectTransform materialsMenu;

	public RectTransform materialsMenu2;

	public RectTransform materialsMenu3;

	public Transform platform;

	public CharacterOptionTypeButton skinBtn;

	public GameObject eyeColorSection;

	private float characterScale = 1f;

	private int chosenMouth = -1;

	public Slider eyeHue;

	public Slider eyeSat;

	public Slider eyeVal;

	public UnityEvent onOptionSelected;

	private CharacterMeshOptionType currentOptionType;

	private CharacterMeshOption currentOption;

	private bool skinMode;

	private InputSystem_Actions playerActions;

	private List<CharacterOptionTypeButton> optionTypeButtons = new List<CharacterOptionTypeButton>();

	private List<CharacterOptionButton> optionBtns = new List<CharacterOptionButton>();

	private List<MaterialOptionButton> matBtns = new List<MaterialOptionButton>();

	private List<MaterialOptionButton> matBtns2 = new List<MaterialOptionButton>();

	private List<MaterialOptionButton> matBtns3 = new List<MaterialOptionButton>();

	private void Awake()
	{
		playerActions = new InputSystem_Actions();
		playerActions.Player.Enable();
		chara.ChooseFirstOption();
		foreach (KeyValuePair<CharacterMeshOptionType, CharacterMeshOption[]> option in chara.options.options)
		{
			CharacterOptionTypeButton characterOptionTypeButton = Object.Instantiate<CharacterOptionTypeButton>(optionTypeButton, (Transform)(object)optionTypeMenu);
			characterOptionTypeButton.Set(this, option.Key);
			optionTypeButtons.Add(characterOptionTypeButton);
		}
		LoadSkinOptions();
		((Selectable)skinBtn.btn).Select();
		GameManager.instance.StartMusic(music);
	}

	private void OnDestroy()
	{
		GameManager.instance.StopMusic(music);
	}

	private void Update()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = playerActions.Player.CharacterCreatorTurn.ReadValue<Vector2>();
		platform.Rotate(Vector3.down * rotateSpeed * val.x * Time.deltaTime);
		((Component)chara).transform.localScale = Vector3.one * characterScale;
	}

	public void SetSize(float size)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		characterScale = size;
		((Component)chara).transform.localScale = Vector3.one * size;
	}

	private void SetOptionBtns()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		foreach (Transform item in ((Component)optionMenu).transform)
		{
			Object.Destroy((Object)(object)((Component)item).gameObject);
		}
		optionBtns.Clear();
		if (chara.options.options[currentOptionType].Length == 1)
		{
			CharacterMeshOption characterMeshOption = chara.options.options[currentOptionType][0];
			if (characterMeshOption.symbolic)
			{
				currentOption = characterMeshOption;
				SetMatBtns();
			}
			else
			{
				ChooseOption(characterMeshOption);
			}
			return;
		}
		CharacterMeshOption[] array = chara.options.options[currentOptionType];
		foreach (CharacterMeshOption characterMeshOption2 in array)
		{
			if (characterMeshOption2.showInCreator)
			{
				CharacterOptionButton characterOptionButton = Object.Instantiate<CharacterOptionButton>(optionButton, (Transform)(object)optionMenu);
				characterOptionButton.Set(this, characterMeshOption2);
				bool flag = (Object)(object)characterMeshOption2 == (Object)(object)chara.GetChosenOption(currentOptionType).meshOption;
				((Graphic)characterOptionButton.background).color = (flag ? selectedBtnColor : unselectedBtnColor);
				if ((Object)(object)characterOptionButton.selectedGlow != (Object)null)
				{
					characterOptionButton.selectedGlow.SetActive(flag);
				}
				optionBtns.Add(characterOptionButton);
			}
		}
	}

	private void SetMatBtns()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		foreach (Transform item in ((Component)bigMaterialsMenu).transform)
		{
			Object.Destroy((Object)(object)((Component)item).gameObject);
		}
		foreach (Transform item2 in ((Component)materialsMenu).transform)
		{
			Object.Destroy((Object)(object)((Component)item2).gameObject);
		}
		foreach (Transform item3 in ((Component)materialsMenu2).transform)
		{
			Object.Destroy((Object)(object)((Component)item3).gameObject);
		}
		foreach (Transform item4 in ((Component)materialsMenu3).transform)
		{
			Object.Destroy((Object)(object)((Component)item4).gameObject);
		}
		matBtns.Clear();
		matBtns2.Clear();
		matBtns3.Clear();
		CharacterMeshOption characterMeshOption = currentOption;
		CreatedCharacter.ChosenOption chosenOption = chara.FindOptionByType(currentOptionType);
		if ((Object)(object)currentOption != (Object)null && currentOption.symbolic)
		{
			characterMeshOption = chosenOption?.meshOption;
		}
		if (!((Object)(object)characterMeshOption != (Object)null) || characterMeshOption.materialOptions == null || characterMeshOption.materialOptions.Length <= 1)
		{
			return;
		}
		if (characterMeshOption.materialOptions2 != null && characterMeshOption.materialOptions2.Length != 0)
		{
			for (int i = 0; i < characterMeshOption.materialOptions.Length; i++)
			{
				MaterialOptionButton materialOptionButton = Object.Instantiate<MaterialOptionButton>(materialButton, (Transform)(object)materialsMenu);
				materialOptionButton.Set(this, characterMeshOption.materialOptions[i].icon, i, characterMeshOption.materialOptions[i].allowed);
				matBtns.Add(materialOptionButton);
				((Graphic)materialOptionButton.background).color = ((i == chosenOption.chosenMat) ? selectedBtnColor : unselectedBtnColor);
				if ((Object)(object)materialOptionButton.selectedGlow != (Object)null)
				{
					materialOptionButton.selectedGlow.SetActive(i == chosenOption.chosenMat);
				}
			}
			for (int j = 0; j < characterMeshOption.materialOptions2.Length; j++)
			{
				MaterialOptionButton materialOptionButton2 = Object.Instantiate<MaterialOptionButton>(materialButton, (Transform)(object)materialsMenu2);
				materialOptionButton2.Set(this, characterMeshOption.materialOptions2[j].icon, j, characterMeshOption.materialOptions2[j].allowed, 1);
				matBtns2.Add(materialOptionButton2);
				((Graphic)materialOptionButton2.background).color = ((j == chosenOption.chosenMat2) ? selectedBtnColor : unselectedBtnColor);
				if ((Object)(object)materialOptionButton2.selectedGlow != (Object)null)
				{
					materialOptionButton2.selectedGlow.SetActive(j == chosenOption.chosenMat);
				}
			}
			for (int k = 0; k < characterMeshOption.materialOptions3.Length; k++)
			{
				MaterialOptionButton materialOptionButton3 = Object.Instantiate<MaterialOptionButton>(materialButton, (Transform)(object)materialsMenu3);
				materialOptionButton3.Set(this, characterMeshOption.materialOptions3[k].icon, k, characterMeshOption.materialOptions3[k].allowed, 2);
				matBtns3.Add(materialOptionButton3);
				((Graphic)materialOptionButton3.background).color = ((k == chosenOption.chosenMat3) ? selectedBtnColor : unselectedBtnColor);
				if ((Object)(object)materialOptionButton3.selectedGlow != (Object)null)
				{
					materialOptionButton3.selectedGlow.SetActive(k == chosenOption.chosenMat);
				}
			}
			return;
		}
		for (int l = 0; l < characterMeshOption.materialOptions.Length; l++)
		{
			MaterialOptionButton materialOptionButton4 = Object.Instantiate<MaterialOptionButton>(bigMaterialButton, (Transform)(object)bigMaterialsMenu);
			materialOptionButton4.Set(this, characterMeshOption.materialOptions[l].icon, l, characterMeshOption.materialOptions[l].allowed);
			matBtns.Add(materialOptionButton4);
			((Graphic)materialOptionButton4.background).color = ((l == chosenOption.chosenMat) ? selectedBtnColor : unselectedBtnColor);
			if ((Object)(object)materialOptionButton4.selectedGlow != (Object)null)
			{
				materialOptionButton4.selectedGlow.SetActive(l == chosenOption.chosenMat);
			}
		}
	}

	public void LoadSkinOptions()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		matBtns.Clear();
		((Graphic)skinBtn.image).color = selectedBtnColor;
		foreach (CharacterOptionTypeButton optionTypeButton in optionTypeButtons)
		{
			((Graphic)optionTypeButton.image).color = unselectedBtnColor;
		}
		skinMode = true;
		foreach (Transform item in ((Component)optionMenu).transform)
		{
			Object.Destroy((Object)(object)((Component)item).gameObject);
		}
		foreach (Transform item2 in ((Component)materialsMenu).transform)
		{
			Object.Destroy((Object)(object)((Component)item2).gameObject);
		}
		foreach (Transform item3 in ((Component)materialsMenu2).transform)
		{
			Object.Destroy((Object)(object)((Component)item3).gameObject);
		}
		foreach (Transform item4 in ((Component)materialsMenu3).transform)
		{
			Object.Destroy((Object)(object)((Component)item4).gameObject);
		}
		foreach (Transform item5 in ((Component)bigMaterialsMenu).transform)
		{
			Object.Destroy((Object)(object)((Component)item5).gameObject);
		}
		for (int i = 0; i < chara.options.skinMaterialOptions.Length; i++)
		{
			if (chara.options.skinMaterialOptions[i].showInCreator)
			{
				MaterialOptionButton materialOptionButton = Object.Instantiate<MaterialOptionButton>(bigMaterialButton, (Transform)(object)bigMaterialsMenu);
				materialOptionButton.Set(this, chara.options.skinMaterialOptions[i].icon, i, allowed: true);
				matBtns.Add(materialOptionButton);
				bool flag = i == chara.GetSkin();
				((Graphic)materialOptionButton.background).color = (flag ? selectedBtnColor : unselectedBtnColor);
				if ((Object)(object)materialOptionButton.selectedGlow != (Object)null)
				{
					materialOptionButton.selectedGlow.SetActive(flag);
				}
			}
		}
	}

	public void ChooseOptionType(CharacterMeshOptionType type)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		((Graphic)skinBtn.image).color = unselectedBtnColor;
		foreach (CharacterOptionTypeButton optionTypeButton in optionTypeButtons)
		{
			((Graphic)optionTypeButton.image).color = ((type == optionTypeButton.optionType) ? selectedBtnColor : unselectedBtnColor);
		}
		skinMode = false;
		currentOptionType = type;
		currentOption = chara.FindOptionByType(currentOptionType)?.meshOption;
		SetOptionBtns();
		SetMatBtns();
		if (type == CharacterMeshOptionType.Eyes)
		{
			float value = default;
			float value2 = default;
			float value3 = default;
			Color.RGBToHSV(chara.GetEyeColor(), ref value, ref value2, ref value3);
			eyeHue.value = value;
			eyeSat.value = value2;
			eyeVal.value = value3;
			eyeColorSection.SetActive(true);
		}
		else
		{
			eyeColorSection.SetActive(false);
		}
	}

	public void ChooseOption(CharacterMeshOption option)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		foreach (CharacterOptionButton optionBtn in optionBtns)
		{
			((Graphic)optionBtn.background).color = (((Object)(object)option == (Object)(object)optionBtn.option) ? selectedBtnColor : unselectedBtnColor);
			if ((Object)(object)optionBtn.selectedGlow != (Object)null)
			{
				optionBtn.selectedGlow.SetActive((Object)(object)option == (Object)(object)optionBtn.option);
			}
		}
		currentOption = option;
		chara.ChooseOption(currentOptionType, option);
		SetMatBtns();
		if (option.optionType == CharacterMeshOptionType.Hair)
		{
			chara.FixHairCutoff();
		}
		if (chosenMouth >= 0)
		{
			chara.ForceMouthMat(chosenMouth);
		}
		PlayerData.activeFile.appearance = chara.GetChosenOptions();
		onOptionSelected.Invoke();
	}

	public void ChooseMaterial(int matNum, int matIndex)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (skinMode)
		{
			chara.ApplySkin(matIndex);
		}
		else
		{
			chara.ApplyMat(currentOption, matNum, matIndex);
		}
		List<MaterialOptionButton> list = matNum switch
		{
			1 => matBtns2, 
			0 => matBtns, 
			_ => matBtns3, 
		};
		for (int i = 0; i < list.Count; i++)
		{
			((Graphic)list[i].background).color = ((i == matIndex) ? selectedBtnColor : unselectedBtnColor);
			if ((Object)(object)list[i].selectedGlow != (Object)null)
			{
				list[i].selectedGlow.SetActive(i == matIndex);
			}
		}
		if ((Object)(object)currentOption != (Object)null && currentOption.optionType == CharacterMeshOptionType.Mouth)
		{
			chosenMouth = matIndex;
		}
		PlayerData.activeFile.appearance = chara.GetChosenOptions();
		onOptionSelected.Invoke();
	}

	public void StartGame()
	{
		if (PlayerData.activeFile == null)
		{
			PlayerData.activeFile = new PlayerData();
		}
		PlayerData.activeFile.appearance = chara.GetChosenOptions();
		PlayerData.activeFile.fileId = GameManager.instance.nextAvailableFileId;
		GameManager.instance.Save();
		playerActions.Player.Disable();
		GameManager.instance.JumpToLevel(GameManager.instance.settings.levels[0].loadName);
	}

	public void UpdateEyeColor()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Color irisColor = Color.HSVToRGB(eyeHue.value, eyeSat.value, eyeVal.value);
		chara.SetIrisColor(irisColor);
	}
}
