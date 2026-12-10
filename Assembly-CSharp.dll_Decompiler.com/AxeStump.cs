using System.Collections;
using UnityEngine;

public class AxeStump : MonoBehaviour
{
	public Animator anim;

	public float timeBetweenAttacks = 2f;

	private bool activated;

	private void OnTriggerEnter(Collider col)
	{
		if (!activated && (Object)(object)((Component)col).GetComponent<PlayerController>() != (Object)null)
		{
			activated = true;
			anim.SetBool("activated", true);
			((MonoBehaviour)this).StartCoroutine(DoAttacks());
		}
	}

	private IEnumerator DoAttacks()
	{
		while (true)
		{
			yield return (object)new WaitForSeconds(timeBetweenAttacks);
			anim.SetTrigger("swing");
		}
	}
}
