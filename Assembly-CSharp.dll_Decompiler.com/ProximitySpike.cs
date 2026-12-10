using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ProximitySpike : MonoBehaviour
{
	public Transform spike;

	public float height = 3f;

	public float upSpeed = 15f;

	public float downSpeed = 3f;

	public AudioSource aud;

	public bool returnAfter = true;

	public float launchForce = 1000f;

	public UnityEvent onSpike;

	private bool activated;

	private List<Collider> inRange = new List<Collider>();

	private Vector3 downPos;

	private Vector3 upPos;

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		downPos = spike.position;
		upPos = spike.position + Vector3.up * height;
	}

	private void FixedUpdate()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (activated)
		{
			spike.position = Vector3.MoveTowards(spike.position, upPos, upSpeed * Time.fixedDeltaTime);
		}
		else
		{
			spike.position = Vector3.MoveTowards(spike.position, downPos, downSpeed * Time.fixedDeltaTime);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (other.isTrigger || inRange.Contains(other))
		{
			return;
		}
		inRange.Add(other);
		if (!activated)
		{
			PlayerController component = ((Component)other).GetComponent<PlayerController>();
			if (Object.op_Implicit((Object)(object)component))
			{
				onSpike.Invoke();
				component.Kill();
				component.ragdoll.AddExplosionForce(((Component)this).transform.position, launchForce, 5f);
				activated = true;
				aud.Play();
			}
		}
	}

	public void OnTriggerExit(Collider other)
	{
		if (inRange.Contains(other))
		{
			inRange.Remove(other);
			if (activated && inRange.Count == 0 && returnAfter)
			{
				activated = false;
			}
		}
	}
}
