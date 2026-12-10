using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class InteractionTrigger : MonoBehaviour
{
	public UnityEvent onInteract;

	public string promptLabel = "Interact";

	public float promptHeight = 2f;

	public GenericDictionary<string, UnityEvent> specialActions;

	public void Interact()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = new Vector3(((Component)this).transform.position.x, ((Component)PlayerController.instance).transform.position.y, ((Component)this).transform.position.z);
		ShortcutExtensions.DOLookAt(((Component)PlayerController.instance).transform, val, 0.2f, (AxisConstraint)0, (Nullable)null);
		GameManager.instance.lastInteraction = this;
		onInteract.Invoke();
	}

	public void DoSpecialAction(string key)
	{
		specialActions[key].Invoke();
	}
}
