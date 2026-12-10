using UnityEngine;
using UnityEngine.Events;

public class SimpleTriggerEvent : MonoBehaviour
{
	public UnityEvent onTrigger;

	public bool triggeredByNonPlayer;

	public bool disableAfter = true;

	private void OnTriggerEnter(Collider other)
	{
		if (((Behaviour)this).enabled && (triggeredByNonPlayer || Object.op_Implicit((Object)(object)((Component)other).GetComponent<PlayerController>())))
		{
			onTrigger.Invoke();
			if (disableAfter)
			{
				((Behaviour)this).enabled = false;
			}
		}
	}
}
