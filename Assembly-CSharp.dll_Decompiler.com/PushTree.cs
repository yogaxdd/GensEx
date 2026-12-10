using UnityEngine;

public class PushTree : MonoBehaviour
{
	public Rigidbody rb;

	public Transform moveGoal;

	public float toSpeed = 17f;

	public float returnSpeed = 8f;

	public Collider pushCollider;

	public float cooldownTime = 1f;

	private bool inRange;

	private Vector3 startPos;

	private float timer;

	private void Awake()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		startPos = ((Component)rb).transform.position;
	}

	private void OnTriggerEnter(Collider other)
	{
		PlayerController component = ((Component)other).GetComponent<PlayerController>();
		if ((Object)(object)component != (Object)null && !component.dead)
		{
			inRange = true;
			pushCollider.enabled = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		PlayerController component = ((Component)other).GetComponent<PlayerController>();
		if ((Object)(object)component != (Object)null && !component.dead)
		{
			inRange = false;
			pushCollider.enabled = false;
		}
	}

	private void FixedUpdate()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		Vector3 val;
		if (inRange)
		{
			val = moveGoal.position - ((Component)rb).transform.position;
			timer = 0f;
		}
		else if (timer >= cooldownTime)
		{
			val = startPos - ((Component)rb).transform.position;
			flag = true;
		}
		else
		{
			val = Vector3.zero;
		}
		if ((double)val.magnitude > 0.2)
		{
			rb.linearVelocity = val.normalized * (flag ? returnSpeed : toSpeed);
		}
		else
		{
			rb.linearVelocity = Vector3.zero;
		}
	}

	private void Update()
	{
		if (timer < cooldownTime)
		{
			timer += Time.deltaTime;
		}
	}
}
