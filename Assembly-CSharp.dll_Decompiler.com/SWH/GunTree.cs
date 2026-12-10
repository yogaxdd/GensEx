using System.Collections;
using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace SWH;

public class GunTree : MonoBehaviour
{
	public Animator anim;

	public LineRenderer lr;

	public Transform gunpoint;

	public float falloffTime = 0.1f;

	public float maxLineWidth = 0.1f;

	public float spherecastRadius = 0.2f;

	public LayerMask layermask;

	private bool onCooldown;

	public float scaleHeight = 2f;

	public MMF_Player feedbacks;

	private void OnTriggerEnter(Collider other)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (!onCooldown && Object.op_Implicit((Object)(object)((Component)other).GetComponent<PlayerController>()))
		{
			((MonoBehaviour)this).StartCoroutine(Shoot(((Component)other).transform.position.y > ((Component)this).transform.position.y + 1f));
		}
	}

	private IEnumerator Shoot(bool scaleUp)
	{
		onCooldown = true;
		if (scaleUp)
		{
			ShortcutExtensions.DOScaleY(((Component)this).transform, scaleHeight, 0.3f);
		}
		anim.SetTrigger("shoot");
		yield return (object)new WaitForSeconds(0.3f);
		((MMFeedbacks)feedbacks).PlayFeedbacks();
		((Renderer)lr).enabled = true;
		lr.SetPosition(0, gunpoint.position);
		RaycastHit val = default;
		if (Physics.SphereCast(gunpoint.TransformPoint(Vector3.back * 0.5f), spherecastRadius, gunpoint.forward, ref val, 50f, LayerMask.op_Implicit(layermask), (QueryTriggerInteraction)1))
		{
			((Component)val.collider).GetComponent<PlayerController>()?.Kill();
			lr.SetPosition(1, val.point);
		}
		else
		{
			lr.SetPosition(1, gunpoint.TransformPoint(Vector3.forward * 50f));
		}
		for (float time = 0f; time < falloffTime; time += Time.deltaTime)
		{
			float num = maxLineWidth * (falloffTime - time);
			lr.startWidth = num;
			lr.endWidth = num;
			yield return (object)new WaitForEndOfFrame();
		}
		if (scaleUp)
		{
			ShortcutExtensions.DOScaleY(((Component)this).transform, 1f, 0.3f);
		}
		((Renderer)lr).enabled = false;
		yield return (object)new WaitForSeconds(1.2f);
		onCooldown = false;
	}
}
