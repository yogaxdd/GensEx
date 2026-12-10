using UnityEngine;

namespace ProceduralSpider;

public struct IKTargetInfo(Vector3 position, Vector3 normal, bool isGround = true)
{
	public Vector3 position = position;

	public Vector3 normal = normal;

	public bool isGround = isGround;
}
