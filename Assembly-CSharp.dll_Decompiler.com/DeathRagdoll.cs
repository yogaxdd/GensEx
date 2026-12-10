using RootMotion.Dynamics;
using UnityEngine;

public class DeathRagdoll : MonoBehaviour
{
	public PuppetMaster puppet;

	public Rigidbody[] rigidbodies;

	public void RagdollIn()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		puppet.state = (State)1;
	}

	public void AddForce(Vector3 force)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Rigidbody[] array = rigidbodies;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].AddForce(force, (ForceMode)2);
		}
	}

	public void AddExplosionForce(Vector3 source, float force, float radius)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Rigidbody[] array = rigidbodies;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].AddExplosionForce(force, source, radius, 1f);
		}
	}
}
