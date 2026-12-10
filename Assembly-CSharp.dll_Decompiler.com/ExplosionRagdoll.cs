using UnityEngine;

public class ExplosionRagdoll : MonoBehaviour
{
	[SerializeField]
	private float radius = 4f;

	[SerializeField]
	private float force = 1000f;

	private void Awake()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (Vector3.Distance(((Component)this).transform.position, ((Component)PlayerController.instance).transform.position) <= radius)
		{
			PlayerController.instance.Kill();
			PlayerController.instance.ragdoll.AddExplosionForce(((Component)this).transform.position, force, radius * 2f);
		}
	}
}
