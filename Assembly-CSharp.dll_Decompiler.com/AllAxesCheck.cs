using UnityEngine;
using UnityEngine.Events;

public class AllAxesCheck : MonoBehaviour
{
	public UnityEvent onAllAxesBroken;

	private bool inRange;

	private bool activated;

	private void Start()
	{
		Check();
		if ((Object)(object)SceneStuff.inst != (Object)null)
		{
			SceneStuff.inst.allAxesCheck = this;
		}
	}

	public void Check()
	{
		if (!activated && !inRange && PlayerData.activeFile.axesBroken.Count >= PlayerController.instance.axes.Length)
		{
			onAllAxesBroken.Invoke();
			activated = true;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (Object.op_Implicit((Object)(object)((Component)other).GetComponent<PlayerController>()))
		{
			inRange = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (Object.op_Implicit((Object)(object)((Component)other).GetComponent<PlayerController>()))
		{
			inRange = false;
			Check();
		}
	}
}
