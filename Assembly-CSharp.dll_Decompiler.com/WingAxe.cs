using System.Collections;
using DG.Tweening;
using UnityEngine;

public class WingAxe : HeldAxe
{
	[SerializeField]
	private GameObject wings;

	[SerializeField]
	private Animator anim;

	public override bool Swing()
	{
		((MonoBehaviour)this).StartCoroutine(FlyAway());
		PlayerController.instance.StopHoldingAxe(destroy: false);
		return false;
	}

	private IEnumerator FlyAway()
	{
		PlayerData.activeFile.RecordAxeBreak(AxeType.Wings);
		((Component)this).transform.SetParent((Transform)null);
		wings.SetActive(true);
		anim.speed = 4f;
		anim.SetBool("fly", true);
		ShortcutExtensions.DOScale(wings.transform, 1f, 0.4f);
		ShortcutExtensions.DORotate(((Component)this).transform, Vector3.zero, 0.3f, (RotateMode)0);
		Vector3 val = ((Component)PlayerController.instance).transform.position + ((Component)PlayerController.instance).transform.forward * 0.5f + Vector3.up;
		ShortcutExtensions.DOMove(((Component)this).transform, val, 0.3f, false);
		yield return (object)new WaitForSeconds(0.6f);
		ShortcutExtensions.DOMoveY(((Component)this).transform, 100f, 50f, false);
		yield return (object)new WaitForSeconds(50f);
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}
}
