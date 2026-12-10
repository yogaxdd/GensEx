using System.Collections;
using BigRookGames.Weapons;
using DG.Tweening;
using UnityEngine;

public class BazookaTree : MonoBehaviour
{
	public Transform revealPos;

	public float revealTime = 0.4f;

	public float afterShootTime = 1f;

	public GunfireController bazooka;

	private bool onCooldown;

	private Vector3 startPos;

	private Vector3 startScale;

	private void Start()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		startPos = ((Component)bazooka).transform.position;
		startScale = ((Component)bazooka).transform.localScale;
	}

	private void OnTriggerEnter(Collider other)
	{
		if ((Object)(object)((Component)other).GetComponent<PlayerController>() != (Object)null && !onCooldown)
		{
			((MonoBehaviour)this).StartCoroutine(Shoot());
		}
	}

	private IEnumerator Shoot()
	{
		onCooldown = true;
		ShortcutExtensions.DOScale(((Component)bazooka).transform, revealPos.localScale, revealTime);
		ShortcutExtensions.DOMove(((Component)bazooka).transform, revealPos.position, revealTime, false);
		for (float t = 0f; t < revealTime; t += Time.deltaTime)
		{
			((Component)bazooka).transform.LookAt(((Component)PlayerController.instance).transform.TransformPoint(Vector3.up));
			yield return null;
		}
		bazooka.FireWeapon();
		yield return (object)new WaitForSeconds(afterShootTime);
		ShortcutExtensions.DOScale(((Component)bazooka).transform, startScale, revealTime);
		ShortcutExtensions.DOMove(((Component)bazooka).transform, startPos, revealTime, false);
		yield return (object)new WaitForSeconds(revealTime);
		onCooldown = false;
	}
}
