using System.Collections;
using UnityEngine;

public class BounceAxe : HeldAxe
{
	public Rigidbody rb;

	public Collider[] colliders;

	public LayerMask layerMask;

	public float upwardSpeed = 10f;

	public float backwardSpeed = 8f;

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
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (swinging && InLayerMask(((Component)other).gameObject.layer, layerMask))
		{
			broken = true;
			rb.isKinematic = false;
			((Component)this).transform.SetParent((Transform)null);
			PlayerController.instance.StopHoldingAxe(destroy: false);
			Collider[] array = colliders;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = true;
			}
			rb.linearVelocity = Vector3.up * upwardSpeed - ((Component)PlayerController.instance).transform.forward * backwardSpeed;
			PlayerData.activeFile.RecordAxeBreak(AxeType.Bounce);
			Object.Destroy((Object)(object)((Component)this).gameObject, 0.7f);
		}
	}

	private bool InLayerMask(int layer, LayerMask mask)
	{
		return (mask.value & (1 << layer)) != 0;
	}
}
