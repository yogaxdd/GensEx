using System.Collections;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

public class GrowAxe : HeldAxe
{
	public float growTime = 6f;

	public float growScale = 10f;

	public ConfigurableJoint joint;

	private void Awake()
	{
		((Joint)joint).connectedBody = ((Component)PlayerController.instance.puppetHand).GetComponent<Rigidbody>();
		((MonoBehaviour)this).StartCoroutine(DoGrow());
	}

	public override bool Swing()
	{
		return true;
	}

	private IEnumerator DoGrow()
	{
		TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(((Component)this).transform, growScale, growTime), (Ease)5);
		yield return (object)new WaitForSeconds(growTime);
		PlayerData.activeFile.RecordAxeBreak(AxeType.Shrink);
		PlayerController.instance.StopHoldingAxe();
	}
}
