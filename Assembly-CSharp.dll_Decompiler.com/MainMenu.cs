using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
	[Header("Buttons")]
	[SerializeField]
	private Selectable continueBtn;

	[SerializeField]
	private Selectable startBtn;

	[SerializeField]
	private Selectable creditsBackBtn;

	[SerializeField]
	private Selectable settingsStartBtn;

	[SerializeField]
	private Selectable charaChoiceDefaultBtn;

	[SerializeField]
	private Selectable fileConfirmContinueBtn;

	[SerializeField]
	private Selectable kaizoOption;

	[Header("Menus")]
	[SerializeField]
	private GameObject firstMenu;

	[SerializeField]
	private GameObject saveSelectMenu;

	[SerializeField]
	private GameObject creditsScreen;

	[SerializeField]
	private GameObject charaChoiceScreen;

	[SerializeField]
	private GameObject fileConfirmScreen;

	[SerializeField]
	private LevelSelect levelSelectScreen;

	[SerializeField]
	private SettingsMenu settingsMenu;

	[Header("Other Refs")]
	public ScrollRect saveScrollView;

	public RectTransform saveList;

	public TMP_Text fileConfirmText;

	public GameObject kaizoInfo;

	[Header("Prefabs")]
	[SerializeField]
	private SaveSelectSlot saveSelectSlotPrefab;

	private Dictionary<int, PlayerData> saves = new Dictionary<int, PlayerData>();

	private int lastChosenSave;

	private bool kaizoSelected;

	private void Start()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		LoadSaves();
		ShowFirstMenu();
		GameManager.instance.onSavesLoaded.AddListener((UnityAction)OnSavesLoaded);
	}

	private void OnSavesLoaded()
	{
		((Component)kaizoOption).gameObject.SetActive(PlayerData.sharedData.kaizoModeUnlocked);
	}

	public void ShowFirstMenu()
	{
		saveSelectMenu.SetActive(false);
		creditsScreen.SetActive(false);
		charaChoiceScreen.SetActive(false);
		fileConfirmScreen.SetActive(false);
		((Component)settingsMenu).gameObject.SetActive(false);
		((Component)levelSelectScreen).gameObject.SetActive(false);
		firstMenu.SetActive(true);
		bool flag = saves.Count > 0;
		((Component)continueBtn).gameObject.SetActive(flag);
		if (flag)
		{
			continueBtn.Select();
		}
		else
		{
			startBtn.Select();
		}
		kaizoSelected = false;
		if (saves.Count >= 100)
		{
			((Component)startBtn).gameObject.SetActive(false);
		}
	}

	public void ShowSavesList()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		firstMenu.SetActive(false);
		fileConfirmScreen.SetActive(false);
		saveSelectMenu.SetActive(true);
		((Component)levelSelectScreen).gameObject.SetActive(false);
		foreach (Transform item in (Transform)saveList)
		{
			Object.Destroy((Object)(object)((Component)item).gameObject);
		}
		SaveSelectSlot saveSelectSlot = null;
		foreach (KeyValuePair<int, PlayerData> safe in saves)
		{
			SaveSelectSlot saveSelectSlot2 = Object.Instantiate<SaveSelectSlot>(saveSelectSlotPrefab, (Transform)(object)saveList);
			saveSelectSlot2.Set(this, safe.Value);
			if ((Object)(object)saveSelectSlot == (Object)null)
			{
				saveSelectSlot = saveSelectSlot2;
			}
		}
		if ((Object)(object)saveSelectSlot != (Object)null)
		{
			((Selectable)saveSelectSlot.button).Select();
		}
	}

	public void StartNewGame(bool kaizo = false)
	{
		kaizoSelected = kaizo;
		kaizoInfo.SetActive(kaizo);
		firstMenu.SetActive(false);
		charaChoiceScreen.SetActive(true);
		charaChoiceDefaultBtn.Select();
	}

	public void ShowCredits()
	{
		firstMenu.SetActive(false);
		creditsScreen.SetActive(true);
		creditsBackBtn.Select();
		((Component)levelSelectScreen).gameObject.SetActive(false);
	}

	public void WishlistLink()
	{
		Application.OpenURL("https://store.steampowered.com/app/4171850/Trees_Hate_You");
	}

	public void DiscordLink()
	{
		Application.OpenURL("https://discord.gg/zteGwprHT5");
	}

	public void ToLevelSelect()
	{
		fileConfirmScreen.SetActive(false);
		((Component)levelSelectScreen).gameObject.SetActive(true);
		levelSelectScreen.Set(saves[lastChosenSave].levelReached, lastChosenSave);
	}

	public void ConfirmSave(int fileId)
	{
		lastChosenSave = fileId;
		saveSelectMenu.SetActive(false);
		fileConfirmScreen.SetActive(true);
		((Component)levelSelectScreen).gameObject.SetActive(false);
		PlayerData playerData = saves[fileId];
		string displayName = GameManager.instance.settings.levels[playerData.levelReached].displayName;
		fileConfirmText.SetText(displayName);
		fileConfirmContinueBtn.Select();
	}

	public void ToSettings()
	{
		firstMenu.SetActive(false);
		((Component)settingsMenu).gameObject.SetActive(true);
		settingsStartBtn.Select();
	}

	public void DeleteSave()
	{
		GameManager.instance.DeleteFile(lastChosenSave);
		LoadSaves();
		if (saves.Count > 0)
		{
			ShowSavesList();
		}
		else
		{
			ShowFirstMenu();
		}
	}

	public void ChooseSave()
	{
		LevelInfo levelInfo = GameManager.instance.settings.levels[saves[lastChosenSave].levelReached];
		GameManager.instance.Load(lastChosenSave);
		GameManager.instance.JumpToLevel(levelInfo.loadName);
	}

	public void Quit()
	{
		Application.Quit();
	}

	public void ChooseDefaultChara()
	{
		PlayerData.activeFile = new PlayerData
		{
			fileId = GameManager.instance.nextAvailableFileId,
			appearance = GameManager.instance.settings.defaultChara,
			kaizo = kaizoSelected
		};
		GameManager.instance.Save();
		GameManager.instance.JumpToLevel(GameManager.instance.settings.levels[0].loadName);
	}

	public void ChooseCustomChara()
	{
		PlayerData.activeFile = new PlayerData
		{
			fileId = GameManager.instance.nextAvailableFileId,
			appearance = GameManager.instance.settings.defaultChara,
			kaizo = kaizoSelected
		};
		GameManager.instance.Save();
		GameManager.instance.JumpToLevel("characterCreator");
	}

	private void LoadSaves()
	{
		saves.Clear();
		string persistentDataPath = Application.persistentDataPath;
		if (!Directory.Exists(persistentDataPath))
		{
			Directory.CreateDirectory(persistentDataPath);
		}
		string[] files = Directory.GetFiles(persistentDataPath, "*.json");
		for (int i = 0; i < files.Length; i++)
		{
			PlayerData playerData = JsonUtility.FromJson<PlayerData>(File.ReadAllText(files[i]));
			if (playerData != null)
			{
				saves.Add(playerData.fileId, playerData);
			}
		}
		GameManager.instance.nextAvailableFileId = ((saves.Count != 0) ? (saves.Keys.Max() + 1) : 0);
		OnSavesLoaded();
	}
}
