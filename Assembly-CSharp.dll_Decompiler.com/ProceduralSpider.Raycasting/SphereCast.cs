using UnityEngine;

namespace ProceduralSpider.Raycasting;

public class SphereCast : Cast
{
	public float radius;

	public SphereCast(Vector3 origin, Vector3 end, float radius)
		: base(origin, end)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		this.radius = radius;
	}

	public SphereCast(Vector3 origin, Vector3 direction, float distance, float radius)
		: base(origin, direction, distance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		this.radius = radius;
	}

	public override bool CastRay(out RaycastHit hitInfo, LayerMask layerMask, QueryTriggerInteraction q = (QueryTriggerInteraction)1)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		return Physics.SphereCast(origin, radius, GetDirection(), ref hitInfo, GetDistance(), LayerMask.op_Implicit(layerMask), q);
	}

	public override RaycastHit[] CastRayAll(LayerMask layerMask, QueryTriggerInteraction q = (QueryTriggerInteraction)1)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return Physics.SphereCastAll(origin, radius, GetDirection(), GetDistance(), LayerMask.op_Implicit(layerMask), q);
	}

	public override int CastRayAllNonAlloc(LayerMask layerMask, RaycastHit[] hitInfo, QueryTriggerInteraction q = (QueryTriggerInteraction)1)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		return Physics.SphereCastNonAlloc(origin, radius, GetDirection(), hitInfo, GetDistance(), LayerMask.op_Implicit(layerMask), q);
	}

	public override void Draw(Color col)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		GizmosDrawer.DrawSphereRay(origin, end, radius, 5, col);
	}
}
