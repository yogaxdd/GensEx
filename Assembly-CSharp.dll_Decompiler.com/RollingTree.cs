using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.Events;

public class RollingTree : MonoBehaviour
{
	public Rigidbody rb;

	public MMF_Player feedbacks;

	public MMF_Player groundFeedback;

	public Vector3 startVelocity;

	public UnityEvent onCollide;

	public float deadThreshold = 1.5f;

	public float minLiveTime = 1f;

	public bool limitSpeedCheckToY = true;

	public bool freezeAfter;

	public float freezeHeight = 1f;

	private bool started;

	private bool dead;

	private bool touchedGround;

	private float liveTime;

	private void Awake()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		rb.linearVelocity = startVelocity;
	}

	private void OnCollisionEnter(Collision collision)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if (dead)
		{
			return;
		}
		Vector3 val = rb.linearVelocity;
		if (!(val.magnitude > 1.5f))
		{
			return;
		}
		PlayerController component = ((Component)collision.collider).GetComponent<PlayerController>();
		if ((Object)(object)component != (Object)null)
		{
			if (!component.dead)
			{
				((Component)feedbacks).transform.SetParent((Transform)null);
				((Component)feedbacks).transform.position = collision.contacts[0].point;
				((MMFeedbacks)feedbacks).PlayFeedbacks();
				component.Kill();
			}
		}
		else if (!touchedGround && (Object)(object)groundFeedback != (Object)null)
		{
			val = collision.relativeVelocity;
			if (val.magnitude > 3f)
			{
				onCollide.Invoke();
				((Component)groundFeedback).transform.position = collision.contacts[0].point;
				((MMFeedbacks)groundFeedback).PlayFeedbacks();
				touchedGround = true;
			}
		}
	}

	private void FixedUpdate()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		float num;
		if (!limitSpeedCheckToY)
		{
			Vector3 linearVelocity = rb.linearVelocity;
			num = linearVelocity.magnitude;
		}
		else
		{
			num = Mathf.Abs(rb.linearVelocity.y);
		}
		float num2 = num;
		if (!started && num2 > deadThreshold)
		{
			started = true;
		}
		if (started && !dead)
		{
			if (liveTime < minLiveTime)
			{
				liveTime += Time.fixedDeltaTime;
			}
			else if (num2 < deadThreshold)
			{
				dead = true;
			}
		}
		if (freezeAfter && ((Component)this).transform.position.y <= freezeHeight)
		{
			rb.isKinematic = true;
		}
	}
}
