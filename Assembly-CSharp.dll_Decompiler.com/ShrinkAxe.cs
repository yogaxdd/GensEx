using System.Collections;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

public class ShrinkAxe : HeldAxe
{
	public float shrinkTime = 6f;

	private void Awake()
	{
		((MonoBehaviour)this).StartCoroutine(DoShrink());
	}

	public override bool Swing()
	{
		return true;
	}

	private IEnumerator DoShrink()
	{
		TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(((Component)this).transform, 0.1f, shrinkTime), (Ease)5);
		yield return (object)new WaitForSeconds(shrinkTime);
		PlayerData.activeFile.RecordAxeBreak(AxeType.Shrink);
		PlayerController.instance.StopHoldingAxe();
	}
}
