using MoreMountains.Feedbacks;
using UnityEngine;

public class LinearFlyTree : MonoBehaviour
{
	public Vector3 totalChange;

	public float speed = 6f;

	public MMF_Player feedbacks;

	private bool moving = true;

	private Vector3 startPos;

	private void Awake()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		startPos = ((Component)this).transform.position;
	}

	private void OnCollisionEnter(Collision collision)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		PlayerController component = ((Component)collision.collider).GetComponent<PlayerController>();
		if ((Object)(object)component != (Object)null && !component.dead && moving)
		{
			((Component)feedbacks).transform.SetParent((Transform)null);
			((Component)feedbacks).transform.position = collision.contacts[0].point;
			((MMFeedbacks)feedbacks).PlayFeedbacks();
			component.Kill();
		}
	}

	private void FixedUpdate()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (moving)
		{
			((Component)this).transform.position = Vector3.MoveTowards(((Component)this).transform.position, startPos + totalChange, speed * Time.fixedDeltaTime);
			if (((Component)this).transform.position == startPos + totalChange)
			{
				moving = false;
			}
		}
	}
}
