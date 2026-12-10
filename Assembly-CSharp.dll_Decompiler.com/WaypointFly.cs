using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.Events;

public class WaypointFly : MonoBehaviour
{
	public Transform[] waypoints;

	public float maxSpeed;

	public AnimationCurve speedCurve;

	public MMF_Player feedbacks;

	public bool damage = true;

	public bool resetAfter;

	public UnityEvent onReset;

	private int nextWaypoint;

	private bool moving = true;

	private float totalDist;

	private float distTraveled;

	private Vector3 startPos;

	private void Awake()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		startPos = ((Component)this).transform.position;
		totalDist = Vector3.Distance(((Component)this).transform.position, waypoints[0].position);
		for (int i = 0; i < waypoints.Length - 1; i++)
		{
			totalDist += Vector3.Distance(waypoints[i].position, waypoints[i + 1].position);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (damage)
		{
			PlayerController component = ((Component)collision.collider).GetComponent<PlayerController>();
			if ((Object)(object)component != (Object)null && !component.dead && moving)
			{
				((Component)feedbacks).transform.SetParent((Transform)null);
				((Component)feedbacks).transform.position = collision.contacts[0].point;
				((MMFeedbacks)feedbacks).PlayFeedbacks();
				component.Kill();
			}
		}
	}

	private void FixedUpdate()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		if (!moving)
		{
			return;
		}
		float num = speedCurve.Evaluate(distTraveled / totalDist) * maxSpeed;
		Vector3 val = Vector3.MoveTowards(((Component)this).transform.position, waypoints[nextWaypoint].position, num * Time.fixedDeltaTime);
		float num2 = Vector3.Distance(val, ((Component)this).transform.position);
		distTraveled += num2;
		if (num2 < num * Time.fixedDeltaTime - 0.001f)
		{
			nextWaypoint++;
			if (nextWaypoint >= waypoints.Length)
			{
				moving = false;
				if (resetAfter)
				{
					Restart();
					return;
				}
			}
			else
			{
				val = Vector3.MoveTowards(val, waypoints[nextWaypoint].position, num * Time.fixedDeltaTime - num2);
				float num3 = Vector3.Distance(val, ((Component)this).transform.position);
				distTraveled += num3;
			}
		}
		((Component)this).transform.position = val;
	}

	public void Restart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.position = startPos;
		nextWaypoint = 0;
		distTraveled = 0f;
		moving = true;
		((Component)this).gameObject.SetActive(false);
		onReset.Invoke();
	}
}
