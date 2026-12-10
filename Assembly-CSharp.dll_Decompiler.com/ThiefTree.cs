using System;
using System.Collections;
using UnityEngine;

public class ThiefTree : MonoBehaviour
{
	public GameObject[] phaseColliders;

	public Animator anim;

	private int state = -1;

	public Transform leftBranch;

	public Transform rightBranch;

	private bool canAdvance;

	[NonSerialized]
	public Hat hat;

	public void AdvanceState()
	{
		if (canAdvance)
		{
			if (state >= 0)
			{
				anim.SetTrigger("advance");
			}
			if (state >= 0 && state < phaseColliders.Length)
			{
				phaseColliders[state].SetActive(false);
			}
			state++;
			if (state >= 0 && state < phaseColliders.Length)
			{
				phaseColliders[state].SetActive(true);
			}
		}
	}

	public void AdvanceStateDelay(float time)
	{
		((MonoBehaviour)this).StartCoroutine(AdvanceDelayed(time));
	}

	private IEnumerator AdvanceDelayed(float time)
	{
		yield return (object)new WaitForSeconds(time);
		canAdvance = true;
		AdvanceState();
	}

	private void OnTriggerEnter(Collider other)
	{
		AdvanceState();
	}

	public void BreakHat()
	{
		hat.Break(leftBranch, rightBranch);
	}
}
