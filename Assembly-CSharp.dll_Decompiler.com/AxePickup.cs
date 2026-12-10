using UnityEngine;

public class AxePickup : MonoBehaviour
{
	public AxeType axeType;

	private void Start()
	{
		if (PlayerData.activeFile.axesBroken.Contains(axeType))
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}

	public void PickUp()
	{
		PlayerController.instance.HoldAxe((int)axeType);
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}
}
