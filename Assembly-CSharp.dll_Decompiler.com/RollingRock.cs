using UnityEngine;

public class RollingRock : MonoBehaviour
{
	private PlayerController playerInRange;

	private void OnTriggerEnter(Collider other)
	{
		PlayerController component = ((Component)other).GetComponent<PlayerController>();
		if ((Object)(object)component != (Object)null)
		{
			playerInRange = component;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		PlayerController component = ((Component)other).GetComponent<PlayerController>();
		if ((Object)(object)component != (Object)null)
		{
			component.anim.SetBool("handsUp", false);
			playerInRange = null;
		}
	}

	private void Update()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)playerInRange))
		{
			Vector3 val = new Vector3(((Component)this).transform.position.x - ((Component)playerInRange).transform.position.x, 0f, ((Component)this).transform.position.z - ((Component)playerInRange).transform.position.z);
			float num = Vector3.Dot(((Component)playerInRange).transform.forward, val);
			playerInRange.anim.SetBool("handsUp", num > 0.3f);
		}
	}
}
