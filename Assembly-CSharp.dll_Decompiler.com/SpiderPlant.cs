using System.Collections;
using DG.Tweening;
using ProceduralSpider;
using UnityEngine;

public class SpiderPlant : MonoBehaviour
{
	[SerializeField]
	private MonoBehaviour[] scriptsToActivate;

	[SerializeField]
	private Collider col;

	[SerializeField]
	private Collider inactiveCol;

	[SerializeField]
	private Rigidbody rb;

	[SerializeField]
	private Transform[] legs;

	[SerializeField]
	private float legEndScale = 1f;

	[SerializeField]
	private float raiseHeight = 0.5f;

	[SerializeField]
	private float startTime = 0.5f;

	public SpiderNPCController controller;

	private bool activated;

	private void Start()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Transform[] array = legs;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].localScale = Vector3.one * 0.01f;
		}
	}

	public void Activate()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (!activated && ((Object)(object)controller.followTarget == (Object)null || Vector3.Distance(((Component)this).transform.position, controller.followTarget.position) >= 0.5f))
		{
			activated = true;
			((MonoBehaviour)this).StartCoroutine(DoActivation());
		}
	}

	private IEnumerator DoActivation()
	{
		inactiveCol.enabled = false;
		col.enabled = true;
		rb.isKinematic = false;
		Transform[] array = legs;
		for (int i = 0; i < array.Length; i++)
		{
			ShortcutExtensions.DOScale(array[i], legEndScale, startTime);
		}
		float num = ((Component)this).transform.position.y + raiseHeight;
		ShortcutExtensions.DOMoveY(((Component)this).transform, num, startTime, false);
		yield return (object)new WaitForSeconds(startTime);
		MonoBehaviour[] array2 = scriptsToActivate;
		for (int i = 0; i < array2.Length; i++)
		{
			((Behaviour)array2[i]).enabled = true;
		}
	}

	private void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (activated && Vector3.Distance(((Component)this).transform.position, controller.followTarget.position) < 0.5f)
		{
			Deactivate();
		}
	}

	public void Deactivate()
	{
		if (activated)
		{
			activated = false;
			((MonoBehaviour)this).StartCoroutine(DoDeactivation());
		}
	}

	private IEnumerator DoDeactivation()
	{
		col.enabled = false;
		rb.isKinematic = true;
		Transform[] array = legs;
		for (int i = 0; i < array.Length; i++)
		{
			ShortcutExtensions.DOScale(array[i], 0.01f, startTime);
		}
		if ((Object)(object)controller.followTarget != (Object)null)
		{
			ShortcutExtensions.DOMove(((Component)this).transform, controller.followTarget.position, startTime, false);
		}
		else
		{
			float num = ((Component)this).transform.position.y - raiseHeight;
			ShortcutExtensions.DOMoveY(((Component)this).transform, num, startTime, false);
		}
		ShortcutExtensions.DORotateQuaternion(((Component)this).transform, Quaternion.identity, startTime);
		yield return (object)new WaitForSeconds(startTime);
		MonoBehaviour[] array2 = scriptsToActivate;
		for (int i = 0; i < array2.Length; i++)
		{
			((Behaviour)array2[i]).enabled = false;
		}
		inactiveCol.enabled = true;
	}
}
