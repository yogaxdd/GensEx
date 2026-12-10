using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DG.Tweening;
using DG.Tweening.Core;
using MoreMountains.Feedbacks;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Yarn.Unity;

public class GameManager : MonoBehaviour
{
	public GameSettings settings;

	public static GameManager instance;

	public InteractPrompt interactPrompt;

	public DialogueRunner dialogueRunner;

	public AudioMixer audioMixer;

	public AudioSource musicSource;

	public CinemachineCamera cineCam;

	public CinemachineBrain cineBrain;

	public CinemachineCamera closeCam;

	public Volume closeUpVolume;

	public GetItemUI getItemUI;

	public PauseMenu pauseMenu;

	public GameObject impactEffect;

	public AudioSource jingleSource;

	public AudioSource menuNavSound;

	public MMF_Player fadeOutFeedbacks;

	public float postDeathTime = 1f;

	public int currentLevel;

	public CanvasGroup fadeout;

	public GameObject initOnceObject;

	public bool replayMode;

	public UnityEvent onSavesLoaded;

	[NonSerialized]
	public int nextAvailableFileId;

	[NonSerialized]
	public InteractionTrigger lastInteraction;

	private List<AudioClip> musicSources = new List<AudioClip>();

	private bool receivedInteract;

	private bool transitioning;

	private void Awake()
	{
		if ((Object)(object)instance == (Object)null)
		{
			instance = this;
			InputSystem.actions.FindAction("Pause", false).started += PauseMenuToggle;
			initOnceObject.SetActive(true);
			if (PlayerData.activeFile == null)
			{
				PlayerData.activeFile = new PlayerData();
			}
			string text = PlayerPrefs.GetString("rebinds");
			if (!string.IsNullOrEmpty(text))
			{
				InputActionRebindingExtensions.LoadBindingOverridesFromJson((IInputActionCollection2)(object)InputSystem.actions, text, true);
			}
			Object.DontDestroyOnLoad((Object)(object)((Component)this).gameObject);
			InputSystem.onDeviceChange += (InputDevice device, InputDeviceChange change) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Invalid comparison between Unknown and I4
				if ((int)change == 2 && (Object)(object)SceneStuff.inst != (Object)null && !pauseMenu.showing)
				{
					pauseMenu.Toggle();
				}
			};
			PlayerData.sharedData = new SharedData();
		}
		else
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}

	private void Start()
	{
		pauseMenu.settingsMenu.LoadSettings();
	}

	private void PauseMenuToggle(CallbackContext context)
	{
		if ((Object)(object)SceneStuff.inst != (Object)null)
		{
			pauseMenu.Toggle();
		}
	}

	public void RunDialogue(string node)
	{
		((MonoBehaviour)this).StartCoroutine(DoDialogue(node));
	}

	private IEnumerator DoDialogue(string node)
	{
		PlayerController.instance.blockers.Add((Object)(object)dialogueRunner);
		yield return null;
		dialogueRunner.StartDialogue(node);
		while (dialogueRunner.IsDialogueRunning)
		{
			if (PlayerController.instance.dead)
			{
				yield break;
			}
			yield return null;
		}
		PlayerController.instance.blockers.Remove((Object)(object)dialogueRunner);
	}

	public void GetItem(ItemSO item)
	{
		((MonoBehaviour)this).StartCoroutine(DoItemGet(item));
	}

	private IEnumerator DoItemGet(ItemSO item)
	{
		if (!item.HasItem())
		{
			PlayerController.instance.blockers.Add((Object)(object)item);
			((CinemachineVirtualCameraBase)closeCam).Priority = PrioritySettings.op_Implicit(10);
			DOTween.To((DOGetter<float>)(() => closeUpVolume.weight), (DOSetter<float>)((float x) =>
			{
				closeUpVolume.weight = x;
			}), 1f, 0.5f);
			yield return (object)new WaitForSeconds(1f);
			getItemUI.Set(item.itemName);
			musicSource.Pause();
			jingleSource.Play();
			PlayerController.instance.DoGetItemPose();
			GameObject itemInst = Object.Instantiate<GameObject>(item.getPrefab, ((Component)PlayerController.instance).transform.position + new Vector3(0f, 3f, -1f), Quaternion.Euler(0f, 180f, 0f));
			yield return (object)new WaitForSeconds(1f);
			receivedInteract = false;
			while (!receivedInteract)
			{
				yield return null;
			}
			DOTween.To((DOGetter<float>)(() => closeUpVolume.weight), (DOSetter<float>)((float x) =>
			{
				closeUpVolume.weight = x;
			}), 0f, 0.5f);
			musicSource.UnPause();
			((CinemachineVirtualCameraBase)closeCam).Priority = PrioritySettings.op_Implicit(0);
			Object.Destroy((Object)(object)itemInst.gameObject);
			PlayerController.instance.CancelItemPose();
			getItemUI.Hide();
			item.GetItem();
			PlayerController.instance.blockers.Remove((Object)(object)item);
		}
	}

	public void SetInteractAction()
	{
		receivedInteract = true;
	}

	public void NextLevel()
	{
		if (!transitioning)
		{
			currentLevel++;
			PlayerData.activeFile.checkpoint = -1;
			((MonoBehaviour)this).StartCoroutine(TransitionLevel(settings.levels[currentLevel].loadName));
		}
	}

	public void JumpToLevel(string level)
	{
		if (!transitioning)
		{
			((MonoBehaviour)this).StartCoroutine(TransitionLevel(level));
		}
	}

	public void StartMusic(AudioClip clip)
	{
		if (!musicSources.Contains(clip))
		{
			musicSources.Add(clip);
			musicSource.clip = clip;
			musicSource.time = 0f;
			musicSource.Play();
		}
	}

	public void StopMusic(AudioClip clip)
	{
		if ((Object)(object)musicSource != (Object)null && musicSources.Contains(clip))
		{
			musicSources.Remove(clip);
			if (musicSources.Count > 0)
			{
				AudioClip clip2 = musicSources.Last();
				musicSource.clip = clip2;
				musicSource.time = 0f;
				musicSource.Play();
			}
			else
			{
				musicSource.Stop();
			}
		}
	}

	private IEnumerator TransitionLevel(string level)
	{
		DOTweenModuleUI.DOFade(fadeout, 1f, 0.2f);
		transitioning = true;
		if (currentLevel > PlayerData.activeFile.levelReached)
		{
			PlayerData.activeFile.levelReached = currentLevel;
		}
		dialogueRunner.Stop();
		if (replayMode)
		{
			if (currentLevel > PlayerData.activeFile.levelReached || (currentLevel == PlayerData.activeFile.levelReached && PlayerData.activeFile.checkpoint == -1))
			{
				replayMode = false;
				Save();
			}
		}
		else
		{
			Save();
		}
		yield return (object)new WaitForSeconds(0.2f);
		yield return SceneManager.LoadSceneAsync(level);
		yield return null;
		musicSource.pitch = 1f;
		DOTweenModuleUI.DOFade(fadeout, 0f, 0.5f);
		transitioning = false;
	}

	public void Respawn()
	{
		((MonoBehaviour)this).StartCoroutine(DoRespawn());
	}

	private IEnumerator DoRespawn()
	{
		yield return (object)new WaitForSeconds(postDeathTime);
		((MMFeedbacks)fadeOutFeedbacks).PlayFeedbacks();
		yield return (object)new WaitForSeconds(1f);
		dialogueRunner.Stop();
		PlayerData.activeFile.RecordDeath(currentLevel);
		Scene activeScene = SceneManager.GetActiveScene();
		yield return SceneManager.LoadSceneAsync(activeScene.name);
		yield return null;
		musicSource.pitch = 1f;
		DOTweenModuleUI.DOFade(fadeout, 0f, 0.3f);
	}

	public void SaveShared()
	{
		string contents = JsonUtility.ToJson((object)PlayerData.activeFile, true);
		File.WriteAllText(Application.persistentDataPath + "/sharedData.json", contents);
	}

	public void Save()
	{
		string contents = JsonUtility.ToJson((object)PlayerData.activeFile, true);
		File.WriteAllText($"{Application.persistentDataPath}/save_{PlayerData.activeFile.fileId}.json", contents);
	}

	public void Load(int fileId)
	{
		string path = $"{Application.persistentDataPath}/save_{fileId}.json";
		if (File.Exists(path))
		{
			PlayerData.activeFile = JsonUtility.FromJson<PlayerData>(File.ReadAllText(path));
		}
	}

	public void DeleteFile(int fileId)
	{
		string path = $"{Application.persistentDataPath}/save_{fileId}.json";
		if (File.Exists(path))
		{
			File.Delete(path);
		}
	}

	[YarnCommand("specialAction")]
	public static void DoSpecialAction(string key)
	{
		if ((Object)(object)instance.lastInteraction != (Object)null)
		{
			instance.lastInteraction.DoSpecialAction(key);
		}
	}

	[YarnFunction("hasCoin")]
	public static bool HasCoin()
	{
		return PlayerData.activeFile.coinCount > 0;
	}
}
