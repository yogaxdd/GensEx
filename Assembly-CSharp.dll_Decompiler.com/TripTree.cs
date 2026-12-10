using UnityEngine;

public class TripTree : MonoBehaviour
{
	[SerializeField]
	private Animator anim;

	[SerializeField]
	private Tripper tripper;

	private void OnTriggerEnter(Collider other)
	{
		if (Object.op_Implicit((Object)(object)((Component)other).GetComponent<PlayerController>()))
		{
			anim.SetBool("trip", true);
			((Component)tripper).gameObject.SetActive(true);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if ((Object)(object)((Component)other).GetComponent<PlayerController>() != (Object)null)
		{
			anim.SetBool("trip", false);
			((Component)tripper).gameObject.SetActive(false);
		}
	}
}
