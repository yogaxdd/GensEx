using UnityEngine;

public class Tripper : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		PlayerController component = ((Component)other).GetComponent<PlayerController>();
		if (Object.op_Implicit((Object)(object)component))
		{
			component.Trip();
		}
	}
}
