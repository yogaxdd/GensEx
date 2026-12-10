using DG.Tweening;
using UnityEngine;

public class TweenRot : MonoBehaviour
{
	public Vector3 rotChange;

	public float time;

	private bool tweened;

	private Vector3 startRot;

	private void Awake()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Quaternion rotation = ((Component)this).transform.rotation;
		startRot = rotation.eulerAngles;
	}

	public void Tween()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (!tweened)
		{
			tweened = true;
			ShortcutExtensions.DOLocalRotate(((Component)this).transform, startRot + rotChange, time, (RotateMode)0);
		}
	}

	public void UnTween()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (tweened)
		{
			tweened = false;
			ShortcutExtensions.DOLocalRotate(((Component)this).transform, startRot, time, (RotateMode)0);
		}
	}
}
