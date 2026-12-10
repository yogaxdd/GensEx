using DG.Tweening;
using UnityEngine;

public class TweenedPos : MonoBehaviour
{
	public Vector3 posChange;

	public float time;

	private bool tweened;

	private Vector3 startPos;

	private void Awake()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		startPos = ((Component)this).transform.position;
	}

	public void Tween()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (!tweened)
		{
			tweened = true;
			ShortcutExtensions.DOMove(((Component)this).transform, startPos + posChange, time, false);
		}
	}

	public void UnTween()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (tweened)
		{
			tweened = false;
			ShortcutExtensions.DOMove(((Component)this).transform, startPos, time, false);
		}
	}
}
