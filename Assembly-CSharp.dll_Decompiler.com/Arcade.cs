using System;
using System.Collections;
using DG.Tweening;
using DG.Tweening.Core;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;

public class Arcade : MonoBehaviour
{
	public CinemachineCamera cineCam;

	public Volume gameVolume;

	public ArcadePlayer arcadePlayer;

	public ArcadeTree[] trees;

	public Transform title;

	public Transform gameOver;

	public AudioSource deathSound;

	public TMP_Text scoreboard;

	public GameObject finalScoreScreen;

	public TMP_Text finalScoreDisplay;

	public GameObject realTreeCircle;

	public InteractionTrigger interaction;

	public AudioClip music;

	private float timeSurvived;

	[NonSerialized]
	public bool stopped;

	public void StartPlaying()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		PlayerData.activeFile.coinCount--;
		stopped = false;
		((Component)arcadePlayer).transform.localPosition = Vector2.op_Implicit(Vector2.zero);
		((CinemachineVirtualCameraBase)cineCam).Priority.Enabled = true;
		DOTween.To((DOGetter<float>)(() => gameVolume.weight), (DOSetter<float>)((float x) =>
		{
			gameVolume.weight = x;
		}), 1f, 0.5f);
		PlayerController.instance.blockers.Add((Object)(object)this);
		stopped = false;
		((MonoBehaviour)this).StartCoroutine(IntroSequence());
	}

	public void Replay()
	{
		stopped = false;
		((MonoBehaviour)this).StartCoroutine(IntroSequence());
	}

	public void StopPlaying()
	{
		((Behaviour)interaction).enabled = false;
		realTreeCircle.SetActive(true);
		((CinemachineVirtualCameraBase)cineCam).Priority.Enabled = false;
		DOTween.To((DOGetter<float>)(() => gameVolume.weight), (DOSetter<float>)((float x) =>
		{
			gameVolume.weight = x;
		}), 0f, 0.5f);
		PlayerController.instance.blockers.Remove((Object)(object)this);
		((Component)arcadePlayer).gameObject.SetActive(false);
		ArcadeTree[] array = trees;
		for (int num = 0; num < array.Length; num++)
		{
			((Component)array[num]).gameObject.SetActive(false);
		}
		((MonoBehaviour)this).StartCoroutine(KillAfterTime());
	}

	private void FixedUpdate()
	{
		if (((Component)arcadePlayer).gameObject.activeInHierarchy && !stopped)
		{
			timeSurvived += Time.fixedDeltaTime;
			scoreboard.SetText($"SCORE {(int)timeSurvived}");
		}
	}

	private IEnumerator IntroSequence()
	{
		finalScoreScreen.SetActive(false);
		((Component)scoreboard).gameObject.SetActive(false);
		timeSurvived = 0f;
		((Component)gameOver).gameObject.SetActive(false);
		yield return (object)new WaitForSeconds(1f);
		GameManager.instance.StartMusic(music);
		((Component)title).gameObject.SetActive(true);
		((Component)title).transform.localPosition = Vector3.up * 4f;
		ShortcutExtensions.DOLocalMove(((Component)title).transform, Vector3.zero, 2f, false);
		yield return (object)new WaitForSeconds(3f);
		((Component)scoreboard).gameObject.SetActive(true);
		((Component)title).gameObject.SetActive(false);
		arcadePlayer.dead = false;
		((Component)arcadePlayer).transform.localPosition = Vector3.zero;
		((Component)arcadePlayer).gameObject.SetActive(true);
		ArcadeTree[] array = trees;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Activate();
		}
	}

	public void DoDeath()
	{
		((MonoBehaviour)this).StartCoroutine(DeathSequence());
	}

	private IEnumerator DeathSequence()
	{
		GameManager.instance.StopMusic(music);
		stopped = true;
		deathSound.Play();
		ShortcutExtensions.DOLocalRotate(((Component)arcadePlayer).transform, new Vector3(0f, 0f, 360f), 0.5f, (RotateMode)1);
		yield return (object)new WaitForSeconds(0.5f);
		((Component)arcadePlayer).gameObject.SetActive(false);
		yield return (object)new WaitForSeconds(0.2f);
		ArcadeTree[] array = trees;
		for (int i = 0; i < array.Length; i++)
		{
			((Component)array[i]).gameObject.SetActive(false);
		}
		((Component)gameOver).gameObject.SetActive(true);
		yield return (object)new WaitForSeconds(1f);
		((Component)gameOver).gameObject.SetActive(false);
		finalScoreDisplay.text = ((int)timeSurvived).ToString();
		finalScoreScreen.SetActive(true);
		yield return (object)new WaitForSeconds(2f);
		GameManager.instance.RunDialogue("replayArcade");
	}

	private IEnumerator KillAfterTime()
	{
		yield return (object)new WaitForSeconds(3.5f);
		PlayerController.instance.Kill();
	}
}
