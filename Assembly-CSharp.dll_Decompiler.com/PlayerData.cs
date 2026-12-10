using System;
using System.Collections.Generic;
using System.Linq;
using CharacterCreator;
using UnityEngine;

public class PlayerData
{
	public static PlayerData activeFile;

	public static SharedData sharedData;

	public SerializeableChosenOptions appearance;

	public int fileId;

	public int levelReached;

	public int checkpoint = -1;

	public int currentHat = -1;

	public HatState[] hatStates;

	public List<List<int>> deaths = new List<List<int>>();

	public List<string> coinsCollected = new List<string>();

	public List<AxeType> axesBroken = new List<AxeType>();

	public int coinCount;

	public bool kaizo;

	public bool Kaizo
	{
		get
		{
			if (!kaizo)
			{
				if ((Object)(object)SceneStuff.inst != (Object)null)
				{
					return SceneStuff.inst.forceKaizo;
				}
				return false;
			}
			return true;
		}
	}

	public PlayerData()
	{
		hatStates = new HatState[GameManager.instance.settings.hats.Length];
		for (int i = 0; i < hatStates.Length; i++)
		{
			hatStates[i] = HatState.NotFound;
		}
	}

	public void RecordDeath(int level)
	{
		while (deaths.Count < level + 1)
		{
			deaths.Add(new List<int>());
			deaths.Last().Add(0);
			for (int i = 0; i < SceneStuff.inst.checkpoints.Length; i++)
			{
				deaths.Last().Add(0);
			}
		}
		deaths[level][checkpoint + 1]++;
	}

	public void RecordAxeBreak(AxeType axeType)
	{
		if (!axesBroken.Contains(axeType))
		{
			axesBroken.Add(axeType);
			if ((Object)(object)SceneStuff.inst != (Object)null && (Object)(object)SceneStuff.inst.allAxesCheck != (Object)null)
			{
				SceneStuff.inst.allAxesCheck.Check();
			}
		}
	}

	public int DeathCount(Checkpoint checkpoint)
	{
		int currentLevel = GameManager.instance.currentLevel;
		while (deaths.Count < currentLevel + 1)
		{
			deaths.Add(new List<int>());
			deaths.Last().Add(0);
			for (int i = 0; i < SceneStuff.inst.checkpoints.Length; i++)
			{
				deaths.Last().Add(0);
			}
		}
		if ((Object)(object)checkpoint == (Object)null)
		{
			return deaths[currentLevel].Sum();
		}
		int num = (((Object)(object)SceneStuff.inst != (Object)null) ? Array.IndexOf(SceneStuff.inst.checkpoints, checkpoint) : (-1));
		return deaths[currentLevel][num + 1];
	}

	public void SetHatState(HatSO hat, HatState state)
	{
		int num = Array.IndexOf(GameManager.instance.settings.hats, hat);
		if (num >= 0)
		{
			hatStates[num] = state;
		}
	}
}
