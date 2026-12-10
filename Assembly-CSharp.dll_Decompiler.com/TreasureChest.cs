using DG.Tweening;
using UnityEngine;

public class TreasureChest : MonoBehaviour
{
	[SerializeField]
	private ItemSO item;

	[SerializeField]
	private Transform lid;

	[SerializeField]
	private InteractionTrigger interactionTrigger;

	public void Open()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		((Behaviour)interactionTrigger).enabled = false;
		ShortcutExtensions.DOLocalRotate(lid, Vector3.left * 110f + Vector3.down * 180f, 1f, (RotateMode)0);
		GameManager.instance.GetItem(item);
	}
}
