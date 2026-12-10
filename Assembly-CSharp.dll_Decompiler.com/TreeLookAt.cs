using UnityEngine;

public class TreeLookAt : MonoBehaviour
{
	private void Update()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = new Vector3(((Component)PlayerController.instance).transform.position.x, ((Component)this).transform.position.y, ((Component)PlayerController.instance).transform.position.z);
		((Component)this).transform.LookAt(val);
	}
}
