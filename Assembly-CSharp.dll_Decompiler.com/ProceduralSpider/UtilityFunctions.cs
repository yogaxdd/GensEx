using UnityEngine;

namespace ProceduralSpider;

internal class UtilityFunctions
{
	public static float GetParentColliderScale(Transform transform)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Collider componentInParent = ((Component)transform).GetComponentInParent<Collider>();
		if ((Object)(object)componentInParent != (Object)null)
		{
			Bounds bounds = componentInParent.bounds;
			Vector3 size = bounds.size;
			return Mathf.Max(size.x, Mathf.Max(size.y, size.z));
		}
		return 1f;
	}
}
