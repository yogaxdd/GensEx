using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SWH;

public class MurderTree : MonoBehaviour
{
	public Animator anim;

	public SphereCollider hitCollider;

	public UnityEvent onHit;

	public float slamTime = 0.1f;

	public float cooldown = 1f;

	public float attackWindow = 0.5f;

	public Collider damageCollider;

	private List<PlayerController> charasInRange = new List<PlayerController>();

	[NonSerialized]
	public bool attacking;

	private void OnTriggerEnter(Collider other)
	{
		PlayerController component = ((Component)other).GetComponent<PlayerController>();
		if (Object.op_Implicit((Object)(object)component))
		{
			if (!attacking && ((Behaviour)this).enabled)
			{
				anim.SetTrigger("attack");
				((MonoBehaviour)this).StartCoroutine(DoHit());
			}
			if (!charasInRange.Contains(component))
			{
				charasInRange.Add(component);
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		PlayerController component = ((Component)other).GetComponent<PlayerController>();
		if ((Object)(object)component != (Object)null && charasInRange.Contains(component))
		{
			charasInRange.Remove(component);
		}
	}

	private IEnumerator DoHit()
	{
		attacking = true;
		yield return (object)new WaitForSeconds(slamTime);
		((Component)this).transform.TransformPoint(hitCollider.center);
		bool flag = false;
		if (damageCollider.enabled)
		{
			foreach (PlayerController item in charasInRange)
			{
				if ((Object)(object)item != (Object)null)
				{
					item.Kill();
					flag = true;
				}
			}
		}
		if (flag)
		{
			onHit.Invoke();
		}
		yield return (object)new WaitForSeconds(cooldown);
		attacking = false;
	}
}
