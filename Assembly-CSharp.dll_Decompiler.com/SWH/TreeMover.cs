using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace SWH;

public class TreeMover : MonoBehaviour
{
	[SerializeField]
	private MurderTree tree;

	public float distAway = 1f;

	public float moveTime = 0.5f;

	public float idleTime = 2f;

	public AudioSource moveSound;

	private Transform target;

	private void OnTriggerEnter(Collider other)
	{
		if ((Object)(object)target == (Object)null && (Object)(object)tree != (Object)null)
		{
			PlayerController component = ((Component)other).GetComponent<PlayerController>();
			if (Object.op_Implicit((Object)(object)component) && !tree.attacking)
			{
				target = ((Component)component).transform;
				((MonoBehaviour)this).StartCoroutine(Move());
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if ((Object)(object)((Component)other).transform == (Object)(object)target)
		{
			target = null;
		}
	}

	private IEnumerator Move()
	{
		while ((Object)(object)target != (Object)null && (Object)(object)tree != (Object)null)
		{
			yield return (object)new WaitForSeconds(idleTime);
			if ((Object)(object)target == (Object)null || (Object)(object)tree == (Object)null)
			{
				break;
			}
			Vector3 val = target.position - ((Component)tree).transform.position;
			val.y = 0f;
			Vector3 val2 = ((Component)tree).transform.position + val.normalized * Mathf.Clamp(val.magnitude - distAway, 0f, 10f);
			ShortcutExtensions.DOMove(((Component)tree).transform, val2, moveTime, false);
			if ((Object)(object)moveSound != (Object)null)
			{
				moveSound.Play();
			}
			Quaternion val3 = Quaternion.LookRotation(val.normalized) * Quaternion.Euler(Vector3.down * 90f);
			ShortcutExtensions.DORotateQuaternion(((Component)tree).transform, val3, moveTime);
			yield return (object)new WaitForSeconds(moveTime);
		}
	}
}
