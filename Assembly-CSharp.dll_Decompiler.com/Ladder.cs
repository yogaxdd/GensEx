using System.Collections;
using DG.Tweening;
using UnityEngine;

public class Ladder : MonoBehaviour
{
	public Transform top;

	public Transform bottom;

	public Vector3 topStandOffset = new Vector3(0f, 1f, 1f);

	public InteractionTrigger trigger;

	private bool climbing;

	public void StartClimbing()
	{
		climbing = true;
		PlayerController.instance.StartLaddering(this);
		((Behaviour)trigger).enabled = false;
	}

	public void StopClimbing()
	{
		climbing = false;
		PlayerController.instance.StopLaddering();
		((Behaviour)trigger).enabled = true;
	}

	private IEnumerator ReachTop()
	{
		climbing = false;
		PlayerController.instance.anim.SetBool("onLadder", false);
		ShortcutExtensions.DOMove(((Component)PlayerController.instance).transform, ((Component)this).transform.TransformPoint(top.localPosition + topStandOffset), 0.4f, false);
		PlayerController.instance.blockers.Add((Object)(object)this);
		yield return (object)new WaitForSeconds(0.25f);
		PlayerController.instance.blockers.Remove((Object)(object)this);
		StopClimbing();
	}

	private void Update()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (climbing)
		{
			if (((Component)PlayerController.instance).transform.position.y < bottom.position.y)
			{
				StopClimbing();
			}
			else if (((Component)PlayerController.instance).transform.position.y > top.position.y)
			{
				((MonoBehaviour)this).StartCoroutine(ReachTop());
			}
		}
	}

	public Ladder()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
	}
}
