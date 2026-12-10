using UnityEngine;
using UnityEngine.Events;

public class OnCollideEvent : MonoBehaviour
{
	[SerializeField]
	private Rigidbody rb;

	[SerializeField]
	private float minRelativeVelocity;

	[SerializeField]
	private UnityEvent onCollide;

	[SerializeField]
	private bool onlyOnce = true;

	private bool hit;

	private void OnCollisionEnter(Collision collision)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (onlyOnce && hit)
		{
			return;
		}
		Vector3 relativeVelocity = collision.relativeVelocity;
		if (relativeVelocity.magnitude >= minRelativeVelocity)
		{
			onCollide.Invoke();
			if (onlyOnce)
			{
				((Behaviour)this).enabled = false;
			}
		}
	}
}
