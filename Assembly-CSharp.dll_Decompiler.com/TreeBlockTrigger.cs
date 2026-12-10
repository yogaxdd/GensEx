using UnityEngine;

public class TreeBlockTrigger : MonoBehaviour
{
	public TreeBlocker tree;

	public string blockName;

	private void OnTriggerEnter(Collider other)
	{
		if (((Behaviour)this).enabled && Object.op_Implicit((Object)(object)((Component)other).GetComponent<PlayerController>()))
		{
			tree.SetBlock(blockName, blocked: true);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (((Behaviour)this).enabled && Object.op_Implicit((Object)(object)((Component)other).GetComponent<PlayerController>()))
		{
			tree.SetBlock(blockName, blocked: false);
		}
	}
}
