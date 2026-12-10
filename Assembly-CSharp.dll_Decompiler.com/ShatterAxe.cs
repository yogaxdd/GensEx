using System.Collections;
using UnityEngine;

public class ShatterAxe : HeldAxe
{
	public GameObject[] axePieces;

	public GameObject attachedAxeHead;

	public bool breakOnHit;

	public LayerMask layerMask;

	private bool broken;

	private bool swinging;

	public override bool Swing()
	{
		if (!broken)
		{
			((MonoBehaviour)this).StartCoroutine(ResetAfterTime());
		}
		return true;
	}

	private IEnumerator ResetAfterTime()
	{
		yield return (object)new WaitForSeconds(0.1f);
		swinging = true;
		yield return (object)new WaitForSeconds(0.2f);
		swinging = false;
	}

	private void OnTriggerEnter(Collider other)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (swinging && InLayerMask(((Component)other).gameObject.layer, layerMask))
		{
			PlayerData.activeFile.RecordAxeBreak(AxeType.Shatter);
			broken = true;
			attachedAxeHead.SetActive(false);
			GameObject[] array = axePieces;
			foreach (GameObject obj in array)
			{
				obj.SetActive(true);
				obj.transform.SetParent((Transform)null);
			}
		}
	}

	private bool InLayerMask(int layer, LayerMask mask)
	{
		return (mask.value & (1 << layer)) != 0;
	}
}
