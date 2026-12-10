using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class PalmTreeCycle : MonoBehaviour
{
	[SerializeField]
	private Animator anim;

	[SerializeField]
	private float startDelay = 0.1f;

	[SerializeField]
	private float fallenTime = 0.7f;

	[SerializeField]
	private float raisedTime = 1.2f;

	[SerializeField]
	private float inRangeFallenTime = 0.7f;

	[SerializeField]
	private float inRangeRaisedTime = 1.2f;

	[SerializeField]
	public UnityEvent onHitGround;

	private bool inRange;

	private void Start()
	{
		((MonoBehaviour)this).StartCoroutine(DoCycle());
	}

	private IEnumerator DoCycle()
	{
		yield return (object)new WaitForSeconds(startDelay);
		while (true)
		{
			anim.SetBool("fallen", true);
			yield return (object)new WaitForSeconds(0.1f);
			onHitGround.Invoke();
			yield return (object)new WaitForSeconds((inRange ? inRangeFallenTime : fallenTime) - 0.1f);
			anim.SetBool("fallen", false);
			yield return (object)new WaitForSeconds(inRange ? inRangeRaisedTime : raisedTime);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (Object.op_Implicit((Object)(object)((Component)other).GetComponent<PlayerController>()))
		{
			inRange = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (Object.op_Implicit((Object)(object)((Component)other).GetComponent<PlayerController>()))
		{
			inRange = false;
		}
	}
}
