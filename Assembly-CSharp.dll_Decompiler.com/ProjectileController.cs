using UnityEngine;

public class ProjectileController : MonoBehaviour
{
	public float speed = 100f;

	public LayerMask collisionLayerMask;

	public GameObject rocketExplosion;

	public MeshRenderer projectileMesh;

	private bool targetHit;

	public AudioSource inFlightAudioSource;

	public ParticleSystem disableOnHit;

	private void Update()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (!targetHit)
		{
			Transform transform = ((Component)this).transform;
			transform.position += ((Component)this).transform.forward * (speed * Time.deltaTime);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (((Behaviour)this).enabled)
		{
			Explode();
			((Renderer)projectileMesh).enabled = false;
			targetHit = true;
			inFlightAudioSource.Stop();
			Collider[] components = ((Component)this).GetComponents<Collider>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].enabled = false;
			}
			disableOnHit.Stop();
			Object.Destroy((Object)(object)((Component)this).gameObject, 5f);
		}
	}

	private void Explode()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		Object.Instantiate<GameObject>(rocketExplosion, ((Component)this).transform.position, rocketExplosion.transform.rotation, (Transform)null);
		Collider[] array = Physics.OverlapSphere(((Component)this).transform.position, 5f);
		for (int i = 0; i < array.Length; i++)
		{
			PlayerController componentInParent = ((Component)array[i]).GetComponentInParent<PlayerController>();
			if ((Object)(object)componentInParent != (Object)null)
			{
				componentInParent.Kill();
				componentInParent.ragdoll.AddExplosionForce(((Component)this).transform.position, 10000f, 5f);
			}
		}
	}
}
