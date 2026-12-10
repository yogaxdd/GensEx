using UnityEngine;

public class ForceEvent : MonoBehaviour
{
	public Rigidbody rb;

	public Vector3 linearForce;

	public Vector3 torque;

	public void ApplyForce()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		rb.AddForce(linearForce);
		rb.AddTorque(torque);
	}
}
