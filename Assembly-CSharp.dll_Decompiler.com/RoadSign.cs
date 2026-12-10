using UnityEngine;

public class RoadSign : MonoBehaviour
{
	[SerializeField]
	private string dialogueNode;

	public void ReadSign()
	{
		GameManager.instance.RunDialogue(dialogueNode);
	}
}
