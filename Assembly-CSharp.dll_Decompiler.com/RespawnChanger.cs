using System;
using UnityEngine;

public class RespawnChanger : MonoBehaviour
{
	[Serializable]
	public struct RespawnChange
	{
		public int deathNumber;

		public GameObject ob;

		public Checkpoint checkpoint;
	}

	public RespawnChange[] respawnChanges;

	private void Start()
	{
		MakeChanges();
	}

	private void MakeChanges()
	{
		RespawnChange[] array = respawnChanges;
		for (int i = 0; i < array.Length; i++)
		{
			RespawnChange respawnChange = array[i];
			respawnChange.ob.SetActive(PlayerData.activeFile.Kaizo || respawnChange.deathNumber <= PlayerData.activeFile.DeathCount(respawnChange.checkpoint));
		}
	}
}
