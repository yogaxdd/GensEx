using System.Collections;
using UnityEngine;

public class ExplodingPresent : MonoBehaviour
{
	[SerializeField]
	private GameObject explosion;

	[SerializeField]
	private Material flashMaterial;

	[SerializeField]
	private AnimationCurve velocityOverTime;

	[SerializeField]
	private float maxVelocity;

	[SerializeField]
	private float lifetime = 3f;

	[SerializeField]
	private float timeBetweenFlashes = 0.75f;

	[SerializeField]
	private float flashTime = 0.2f;

	[SerializeField]
	private Rigidbody rb;

	[SerializeField]
	private Renderer[] flashRends;

	[SerializeField]
	private AudioSource aud;

	private bool detonated;

	public void Detonate()
	{
		if (!detonated)
		{
			detonated = true;
			((MonoBehaviour)this).StartCoroutine(DoDetonation());
		}
	}

	private IEnumerator DoDetonation()
	{
		rb.isKinematic = false;
		Material baseMat = flashRends[0].sharedMaterial;
		float flashTimer = 0f;
		bool flashing = false;
		for (float t = 0f; t < lifetime; t += Time.fixedDeltaTime)
		{
			Vector3 val = ((Component)PlayerController.instance).transform.position - ((Component)this).transform.position;
			val.y = 0f;
			val.Normalize();
			Vector3 val2 = val * velocityOverTime.Evaluate(t / lifetime) * maxVelocity;
			rb.linearVelocity = new Vector3(val2.x, rb.linearVelocity.y, val2.z);
			yield return (object)new WaitForFixedUpdate();
			flashTimer += Time.fixedDeltaTime;
			if (flashing)
			{
				if (flashTimer >= flashTime)
				{
					flashing = false;
					flashTimer -= flashTime;
					Renderer[] array = flashRends;
					for (int i = 0; i < array.Length; i++)
					{
						array[i].sharedMaterial = baseMat;
					}
				}
			}
			else if (flashTimer >= timeBetweenFlashes)
			{
				flashing = true;
				flashTimer -= timeBetweenFlashes;
				aud.Play();
				Renderer[] array = flashRends;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].sharedMaterial = flashMaterial;
				}
			}
		}
		Object.Instantiate<GameObject>(explosion, ((Component)this).transform.position + Vector3.up, Quaternion.identity);
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}
}
