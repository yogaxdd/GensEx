using System;
using UnityEngine;
using UnityEngine.Events;

public class Checkpoint : MonoBehaviour
{
	public Transform respawnPt;

	public UnityEvent onCheckpointReached;

	public UnityEvent onCheckpointUnreached;

	private void Start()
	{
		int num = Array.IndexOf(SceneStuff.inst.checkpoints, this);
		if (num != -1 && PlayerData.activeFile.checkpoint == num)
		{
			onCheckpointReached.Invoke();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!((Object)(object)((Component)other).gameObject == (Object)(object)((Component)PlayerController.instance).gameObject))
		{
			return;
		}
		int num = Array.IndexOf(SceneStuff.inst.checkpoints, this);
		if (num < 0 || num == PlayerData.activeFile.checkpoint)
		{
			return;
		}
		int checkpoint = PlayerData.activeFile.checkpoint;
		if (checkpoint >= 0 && SceneStuff.inst.checkpoints.Length > checkpoint)
		{
			SceneStuff.inst.checkpoints[checkpoint].onCheckpointUnreached.Invoke();
		}
		onCheckpointReached.Invoke();
		PlayerData.activeFile.checkpoint = num;
		if (GameManager.instance.replayMode)
		{
			if (GameManager.instance.currentLevel >= PlayerData.activeFile.levelReached && num >= PlayerData.activeFile.checkpoint)
			{
				GameManager.instance.replayMode = false;
				GameManager.instance.Save();
			}
		}
		else
		{
			GameManager.instance.Save();
		}
	}
}
