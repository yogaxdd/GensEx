using UnityEngine;

public class SimpleFollow : MonoBehaviour
{
	public Transform target;

	public float speed = 0.2f;

	private void FixedUpdate()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = new Vector3(target.position.x, ((Component)this).transform.position.y, target.position.z);
		((Component)this).transform.position = Vector3.MoveTowards(((Component)this).transform.position, val, speed * Time.fixedDeltaTime);
	}
}
