using UnityEngine;

namespace ProceduralSpider;

public struct GroundInfo(GroundType groundType, Vector3 normal, float distance)
{
	public GroundType groundType = groundType;

	public Vector3 normal = normal;

	public float distance = distance;

	public static GroundInfo CreateEmpty()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return new GroundInfo(GroundType.None, Vector3.up, float.PositiveInfinity);
	}

	public bool IsGrounded()
	{
		return groundType != GroundType.None;
	}
}
