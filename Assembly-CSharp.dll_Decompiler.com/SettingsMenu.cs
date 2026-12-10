using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
	[Header("Audio")]
	[SerializeField]
	private GameObject audioSubmenu;

	[SerializeField]
	private GameObject audioBtnHighlight;

	[SerializeField]
	private AudioMixer audioMixer;

	[SerializeField]
	private Slider masterVolumeSlider;

	[SerializeField]
	private Slider musicVolumeSlider;

	[SerializeField]
	private Slider sfxVolumeSlider;

	[SerializeField]
	private Slider ambianceVolumeSlider;

	[SerializeField]
	private Slider menuVolumeSlider;

	[SerializeField]
	private TMP_Text masterVolumeNumber;

	[SerializeField]
	private TMP_Text musicVolumeNumber;

	[SerializeField]
	private TMP_Text sfxVolumeNumber;

	[SerializeField]
	private TMP_Text ambianceVolumeNumber;

	[SerializeField]
	private TMP_Text menuVolumeNumber;

	[SerializeField]
	private float saveDelay = 1f;

	[Header("Visuals")]
	[SerializeField]
	private GameObject visualsSubmenu;

	[SerializeField]
	private GameObject visualsBtnHighlight;

	[SerializeField]
	private Toggle fullScreen;

	[SerializeField]
	private TMP_Dropdown quality;

	[SerializeField]
	private TMP_Dropdown resolutionsDropdown;

	[Header("Controls")]
	[SerializeField]
	private GameObject controlsSubmenu;

	[SerializeField]
	private GameObject controlsBtnHighlight;

	private float saveTime = float.MaxValue;

	private Resolution[] resolutions;

	private GameObject storedSelection;

	public void ToAudioSubmenu()
	{
		audioSubmenu.SetActive(true);
		controlsSubmenu.SetActive(false);
		visualsSubmenu.SetActive(false);
		audioBtnHighlight.SetActive(true);
		visualsBtnHighlight.SetActive(false);
		controlsBtnHighlight.SetActive(false);
	}

	public void ToVisualsSubmenu()
	{
		audioSubmenu.SetActive(false);
		controlsSubmenu.SetActive(false);
		visualsSubmenu.SetActive(true);
		audioBtnHighlight.SetActive(false);
		visualsBtnHighlight.SetActive(true);
		controlsBtnHighlight.SetActive(false);
	}

	public void ToControlsSubmenu()
	{
		audioSubmenu.SetActive(false);
		controlsSubmenu.SetActive(true);
		visualsSubmenu.SetActive(false);
		audioBtnHighlight.SetActive(false);
		visualsBtnHighlight.SetActive(false);
		controlsBtnHighlight.SetActive(true);
	}

	public void LoadSettings()
	{
		int num = PlayerPrefs.GetInt("volume_master", 50);
		masterVolumeSlider.value = num;
		masterVolumeNumber.text = num.ToString();
		audioMixer.SetFloat("MasterVolume", SliderToMixerVolume(num));
		int num2 = PlayerPrefs.GetInt("volume_music", 50);
		musicVolumeSlider.value = num2;
		musicVolumeNumber.text = num2.ToString();
		audioMixer.SetFloat("MusicVolume", SliderToMixerVolume(num2));
		int num3 = PlayerPrefs.GetInt("volume_sfx", 50);
		sfxVolumeSlider.value = num3;
		sfxVolumeNumber.text = num3.ToString();
		audioMixer.SetFloat("SfxVolume", SliderToMixerVolume(num3));
		int num4 = PlayerPrefs.GetInt("volume_ambiance", 50);
		ambianceVolumeSlider.value = num4;
		ambianceVolumeNumber.text = num4.ToString();
		audioMixer.SetFloat("AmbianceVolume", SliderToMixerVolume(num4));
		int num5 = PlayerPrefs.GetInt("volume_menu", 50);
		menuVolumeSlider.value = num5;
		menuVolumeNumber.text = num5.ToString();
		audioMixer.SetFloat("UiVolume", SliderToMixerVolume(num5));
	}

	private void Awake()
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		LoadSettings();
		((UnityEvent<float>)(object)masterVolumeSlider.onValueChanged).AddListener((UnityAction<float>)MasterVolumeChanged);
		((UnityEvent<float>)(object)musicVolumeSlider.onValueChanged).AddListener((UnityAction<float>)MusicVolumeChanged);
		((UnityEvent<float>)(object)sfxVolumeSlider.onValueChanged).AddListener((UnityAction<float>)SfxVolumeChanged);
		((UnityEvent<float>)(object)ambianceVolumeSlider.onValueChanged).AddListener((UnityAction<float>)AmbianceVolumeChanged);
		((UnityEvent<float>)(object)menuVolumeSlider.onValueChanged).AddListener((UnityAction<float>)MenuVolumeChanged);
		fullScreen.isOn = Screen.fullScreen;
		((UnityEvent<bool>)(object)fullScreen.onValueChanged).AddListener((UnityAction<bool>)FullScreenChanged);
		quality.value = QualitySettings.GetQualityLevel();
		quality.RefreshShownValue();
		((UnityEvent<int>)(object)quality.onValueChanged).AddListener((UnityAction<int>)QualityChanged);
		GetDistinctResolutions();
		resolutionsDropdown.ClearOptions();
		int value = 0;
		List<string> list = new List<string>();
		for (int i = 0; i < resolutions.Length; i++)
		{
			string item = $"{resolutions[i].width} x {resolutions[i].height}";
			list.Add(item);
			int width = resolutions[i].width;
			Resolution currentResolution = Screen.currentResolution;
			if (width == currentResolution.width)
			{
				int height = resolutions[i].height;
				currentResolution = Screen.currentResolution;
				if (height == currentResolution.height)
				{
					value = i;
				}
			}
		}
		resolutionsDropdown.AddOptions(list);
		resolutionsDropdown.value = value;
		resolutionsDropdown.RefreshShownValue();
		((UnityEvent<int>)(object)resolutionsDropdown.onValueChanged).AddListener((UnityAction<int>)ChangeResolution);
	}

	private void ChangeResolution(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Resolution val = resolutions[index];
		Screen.SetResolution(val.width, val.height, Screen.fullScreen);
	}

	private void QualityChanged(int val)
	{
		QualitySettings.SetQualityLevel(val);
	}

	private void FullScreenChanged(bool val)
	{
		Screen.fullScreen = val;
	}

	private void Update()
	{
		if (saveTime < saveDelay)
		{
			saveTime += Time.deltaTime;
			if (saveTime >= saveDelay)
			{
				PlayerPrefs.Save();
			}
		}
	}

	private void MasterVolumeChanged(float val)
	{
		audioMixer.SetFloat("MasterVolume", SliderToMixerVolume(val));
		masterVolumeNumber.text = Mathf.RoundToInt(val).ToString();
		PlayerPrefs.SetInt("volume_master", Mathf.RoundToInt(val));
		saveTime = 0f;
	}

	private void MusicVolumeChanged(float val)
	{
		audioMixer.SetFloat("MusicVolume", SliderToMixerVolume(val));
		musicVolumeNumber.text = Mathf.RoundToInt(val).ToString();
		PlayerPrefs.SetInt("volume_music", Mathf.RoundToInt(val));
		saveTime = 0f;
	}

	private void SfxVolumeChanged(float val)
	{
		audioMixer.SetFloat("SfxVolume", SliderToMixerVolume(val));
		sfxVolumeNumber.text = Mathf.RoundToInt(val).ToString();
		PlayerPrefs.SetInt("volume_sfx", Mathf.RoundToInt(val));
		saveTime = 0f;
	}

	private void AmbianceVolumeChanged(float val)
	{
		audioMixer.SetFloat("AmbianceVolume", SliderToMixerVolume(val));
		ambianceVolumeNumber.text = Mathf.RoundToInt(val).ToString();
		PlayerPrefs.SetInt("volume_ambiance", Mathf.RoundToInt(val));
		saveTime = 0f;
	}

	private void MenuVolumeChanged(float val)
	{
		audioMixer.SetFloat("UiVolume", SliderToMixerVolume(val));
		menuVolumeNumber.text = Mathf.RoundToInt(val).ToString();
		PlayerPrefs.SetInt("volume_menu", Mathf.RoundToInt(val));
		saveTime = 0f;
	}

	private float SliderToMixerVolume(float val)
	{
		return Mathf.Log10(val / 50f + 0.001f) * 20f;
	}

	private void GetDistinctResolutions()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		List<Resolution> list = new List<Resolution>();
		Resolution[] array = Screen.resolutions;
		for (int i = 0; i < array.Length; i++)
		{
			Resolution item = array[i];
			bool flag = false;
			foreach (Resolution item2 in list)
			{
				Resolution current = item2;
				if (item.width == current.width && item.height == current.height)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(item);
			}
		}
		resolutions = list.ToArray();
	}

	public void StoreSelection()
	{
		storedSelection = EventSystem.current.currentSelectedGameObject;
		EventSystem.current.SetSelectedGameObject((GameObject)null);
	}

	public void ReturnStoredSelection()
	{
		EventSystem.current.SetSelectedGameObject(storedSelection);
	}
}
