using UnityEngine;
using UnityEngine.Events;

public class Damager : MonoBehaviour
{
	public UnityEvent onDamage;

	private bool hasHit;

	private void OnTriggerEnter(Collider other)
	{
		PlayerController component = ((Component)other).GetComponent<PlayerController>();
		if ((Object)(object)component != (Object)null && !hasHit)
		{
			onDamage.Invoke();
			component.Kill();
			hasHit = true;
		}
	}
}
