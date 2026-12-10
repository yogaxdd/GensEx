using MoreMountains.Tools;
using UnityEngine;

public class SpiderCoordinator : MonoBehaviour
{
	public SpiderPlant[] spiders;

	public Transform[] destinations;

	public GameObject[] triggers;

	public void Shuffle(GameObject sourceTrigger)
	{
		GameObject[] array = triggers;
		foreach (GameObject obj in array)
		{
			obj.SetActive((Object)(object)obj != (Object)(object)sourceTrigger);
		}
		Transform[] array2 = MMArrayExtensions.MMShuffle<Transform>(destinations);
		for (int j = 0; j < spiders.Length; j++)
		{
			spiders[j].controller.followTarget = array2[j];
			spiders[j].Activate();
		}
	}
}
