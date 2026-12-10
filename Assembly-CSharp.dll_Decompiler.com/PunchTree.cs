using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class PunchTree : MonoBehaviour
{
	public Vector3 punchForce;

	public Animator anim;

	public UnityEvent onHit;

	public Collider trigger;

	public GameObject effect;

	public void DoPunchDelayed(float delay)
	{
		((MonoBehaviour)this).StartCoroutine(DelayedPunch(delay));
	}

	private IEnumerator DelayedPunch(float delay)
	{
		yield return (object)new WaitForSeconds(delay);
		DoPunch();
	}

	public void DoPunch()
	{
		trigger.enabled = true;
		anim.SetTrigger("punch");
	}

	public void DoGroundPunch()
	{
		anim.SetTrigger("groundPunch");
	}

	private void OnTriggerEnter(Collider other)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		PlayerController component = ((Component)other).GetComponent<PlayerController>();
		if ((Object)(object)component != (Object)null && !component.dead)
		{
			onHit.Invoke();
			component.Kill();
			((MonoBehaviour)this).StartCoroutine(delayForce(component));
			effect.transform.SetParent((Transform)null);
			effect.transform.position = ((Component)component).transform.position + new Vector3(0f, 1.2f, 0f);
			effect.SetActive(true);
		}
	}

	private IEnumerator delayForce(PlayerController chara)
	{
		yield return null;
		chara.ragdoll.AddForce(punchForce);
	}
}
