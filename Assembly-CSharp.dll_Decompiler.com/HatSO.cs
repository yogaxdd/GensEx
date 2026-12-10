using System;
using UnityEngine;

[CreateAssetMenu(fileName = "HatSO", menuName = "Scriptable Objects/HatSO")]
public class HatSO : ItemSO
{
	public Hat prefab;

	public Vector3 hairCutoffPoint;

	public Vector3 hairCutoffNormal;

	public bool hideNose;

	public override void GetItem()
	{
		int hat = Array.IndexOf(GameManager.instance.settings.hats, this);
		PlayerData.activeFile.SetHatState(this, HatState.Found);
		PlayerController.instance.SetHat(hat);
	}

	public override bool HasItem()
	{
		int num = Array.IndexOf(GameManager.instance.settings.hats, this);
		return PlayerData.activeFile.hatStates[num] != HatState.NotFound;
	}
}
