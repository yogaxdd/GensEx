using UnityEngine;

public class Stickerbush : MonoBehaviour
{
	[SerializeField]
	private float speedMult = 0.5f;

	[SerializeField]
	private float maxLimbOffset = 0.2f;

	public void Attach()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Rigidbody[] rigidbodies = PlayerController.instance.ragdoll.rigidbodies;
		Rigidbody val = rigidbodies[Random.Range(0, rigidbodies.Length)];
		((Component)this).transform.SetParent(((Component)val).transform, true);
		((Component)this).transform.localPosition = new Vector3(Random.Range(0f - maxLimbOffset, maxLimbOffset), Random.Range(0f - maxLimbOffset, maxLimbOffset), Random.Range(0f - maxLimbOffset, maxLimbOffset));
		((Component)this).transform.rotation = Random.rotation;
		PlayerController.instance.speedMult *= speedMult;
	}
}
