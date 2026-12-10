using System.Collections;
using UnityEngine;

public class FlyingHeadAxe : HeldAxe
{
	public GameObject flyingAxeHead;

	public GameObject attachedAxeHead;

	private bool broken;

	public override bool Swing()
	{
		if (!broken)
		{
			((MonoBehaviour)this).StartCoroutine(BreakOnDelay());
			broken = true;
		}
		return true;
	}

	private IEnumerator BreakOnDelay()
	{
		yield return (object)new WaitForSeconds(0.2f);
		attachedAxeHead.SetActive(false);
		flyingAxeHead.SetActive(true);
		flyingAxeHead.transform.SetParent((Transform)null, true);
		PlayerData.activeFile.RecordAxeBreak(AxeType.FlyingHead);
	}
}
