using UnityEngine;

public class BallTree : MonoBehaviour
{
	public Rigidbody rb;

	public float chaseAcceleration = 5f;

	public void StartRolling()
	{
		rb.isKinematic = false;
	}

	private void FixedUpdate()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (!rb.isKinematic)
		{
			Vector3 val = ((Component)PlayerController.instance).transform.position - ((Component)this).transform.position;
			rb.AddForce(val * chaseAcceleration, (ForceMode)5);
		}
	}
}
