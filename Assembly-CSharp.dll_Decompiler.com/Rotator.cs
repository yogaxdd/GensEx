using UnityEngine;

public class Rotator : MonoBehaviour
{
	[SerializeField]
	private Vector3 axis;

	[SerializeField]
	private float speed;

	private void Update()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.Rotate(axis * speed * Time.deltaTime);
	}
}
