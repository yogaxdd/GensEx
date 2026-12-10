using UnityEngine;
using UnityEngine.Events;

namespace SWH;

public class TreeMoverFollow : MonoBehaviour
{
	public Rigidbody tree;

	public float maxSpeed = 5f;

	public float timeToMaxSpeed = 8f;

	public float turnSpeed = 180f;

	public AnimationCurve speedCurve;

	private PlayerController target;

	public UnityEvent onStartFollow;

	private float timer;

	private void OnTriggerEnter(Collider other)
	{
		if ((Object)(object)target == (Object)null && (Object)(object)tree != (Object)null)
		{
			PlayerController component = ((Component)other).GetComponent<PlayerController>();
			if (Object.op_Implicit((Object)(object)component))
			{
				target = component;
				onStartFollow.Invoke();
			}
		}
	}

	private void FixedUpdate()
	{
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)target != (Object)null && (Object)(object)tree != (Object)null && !target.dead && Mathf.Abs(((Component)target).transform.position.y - ((Component)tree).transform.position.y) < 0.1f)
		{
			Vector3 position = ((Component)target).transform.position;
			position.y = tree.position.y;
			Vector3 val = position - tree.position;
			Vector3 normalized = val.normalized;
			tree.linearVelocity = normalized * maxSpeed * speedCurve.Evaluate(timer / timeToMaxSpeed);
			timer += Time.fixedDeltaTime;
			Quaternion val2 = Quaternion.LookRotation(normalized) * Quaternion.Euler(Vector3.down * 90f);
			((Component)tree).transform.rotation = Quaternion.RotateTowards(((Component)tree).transform.rotation, val2, turnSpeed * Time.fixedDeltaTime);
		}
		else
		{
			tree.linearVelocity = new Vector3(0f, tree.linearVelocity.y, 0f);
		}
	}
}
