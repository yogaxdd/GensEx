using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class HatThief : MonoBehaviour
{
	public UnityEvent onSteal;

	public ThiefTree tree;

	private void OnTriggerEnter(Collider other)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Hat componentInParent = ((Component)other).GetComponentInParent<Hat>();
		if ((Object)(object)componentInParent != (Object)null)
		{
			PlayerData.activeFile.SetHatState(componentInParent.hatSO, HatState.Lost);
			((Component)componentInParent).transform.SetParent(((Component)this).transform, true);
			ShortcutExtensions.DOLocalMove(((Component)componentInParent).transform, Vector3.zero, 0.3f, false);
			ShortcutExtensions.DOLocalRotate(((Component)componentInParent).transform, Vector3.zero, 0.3f, (RotateMode)0);
			tree.hat = componentInParent;
			onSteal.Invoke();
			PlayerController.instance.SetHat(-1);
		}
	}
}
