using UnityEngine;

namespace ProceduralSpider.Raycasting;

public abstract class Cast
{
	public Vector3 origin;

	public Vector3 end;

	public Cast(Vector3 origin, Vector3 end)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		this.origin = origin;
		this.end = end;
	}

	public Cast(Vector3 origin, Vector3 direction, float distance)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		this.origin = origin;
		end = origin + direction.normalized * distance;
	}

	public Vector3 GetDirection()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = end - origin;
		return val.normalized;
	}

	public float GetDistance()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = end - origin;
		return val.magnitude;
	}

	public abstract bool CastRay(out RaycastHit hitInfo, LayerMask layerMask, QueryTriggerInteraction q = (QueryTriggerInteraction)1);

	public abstract RaycastHit[] CastRayAll(LayerMask layerMask, QueryTriggerInteraction q = (QueryTriggerInteraction)1);

	public abstract int CastRayAllNonAlloc(LayerMask layerMask, RaycastHit[] hitInfo, QueryTriggerInteraction q = (QueryTriggerInteraction)1);

	public abstract void Draw(Color col);
}
