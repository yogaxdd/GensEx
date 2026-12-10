using UnityEngine;

public class LevelEnd : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if ((Object)(object)((Component)((Component)other).transform.root).gameObject == (Object)(object)((Component)((Component)PlayerController.instance).transform.root).gameObject)
		{
			GameManager.instance.NextLevel();
		}
	}
}
