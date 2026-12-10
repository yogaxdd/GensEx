using UnityEngine;

namespace ProceduralSpider.Raycasting;

public class RayCast : Cast
{
	public RayCast(Vector3 origin, Vector3 end)
		: base(origin, end)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	public RayCast(Vector3 origin, Vector3 direction, float distance)
		: base(origin, direction, distance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	public override bool CastRay(out RaycastHit hitInfo, LayerMask layerMask, QueryTriggerInteraction q = (QueryTriggerInteraction)1)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		return Physics.Raycast(origin, GetDirection(), ref hitInfo, GetDistance(), LayerMask.op_Implicit(layerMask), q);
	}

	public override RaycastHit[] CastRayAll(LayerMask layerMask, QueryTriggerInteraction q = (QueryTriggerInteraction)1)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		return Physics.RaycastAll(origin, GetDirection(), GetDistance(), LayerMask.op_Implicit(layerMask), q);
	}

	public override int CastRayAllNonAlloc(LayerMask layerMask, RaycastHit[] hitInfo, QueryTriggerInteraction q = (QueryTriggerInteraction)1)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		return Physics.RaycastNonAlloc(origin, GetDirection(), hitInfo, GetDistance(), LayerMask.op_Implicit(layerMask), q);
	}

	public override void Draw(Color col)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		GizmosDrawer.DrawLine(origin, end, col);
	}
}
