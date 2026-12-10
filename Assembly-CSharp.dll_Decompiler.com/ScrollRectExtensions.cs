using UnityEngine;
using UnityEngine.UI;

public static class ScrollRectExtensions
{
	public static Vector2 GetSnapToPositionToBringChildIntoView(this ScrollRect instance, RectTransform child)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Canvas.ForceUpdateCanvases();
		Vector2 val = Vector2.op_Implicit(((Transform)instance.viewport).localPosition);
		Vector2 val2 = Vector2.op_Implicit(((Transform)child).localPosition);
		return new Vector2(0f - (val.x + val2.x), 0f - (val.y + val2.y));
	}
}
