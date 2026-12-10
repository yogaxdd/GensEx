using UnityEngine;

public class RespawnSwitcher : MonoBehaviour
{
	[SerializeField]
	private Checkpoint checkpoint;

	[SerializeField]
	private GameObject[] options;

	private void Start()
	{
		int num = PlayerData.activeFile.DeathCount(checkpoint);
		int num2 = (PlayerData.activeFile.Kaizo ? (options.Length - 1) : (num % options.Length));
		for (int i = 0; i < options.Length; i++)
		{
			options[i].SetActive(i == num2);
		}
	}
}
