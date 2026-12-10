using UnityEngine;

namespace ProceduralSpider;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class Spider : MonoBehaviour
{
	[Header("Movement")]
	[Tooltip("The turn speed of the spider. Determines how fast the spider will turn.")]
	[Range(1f, 5f)]
	public float turnSpeed = 2f;

	[Header("Grounding")]
	[Tooltip("If enabled, the spider can walk on walls and ceilings and will rotate to match the ground normal. If disabled, it can't climb them and will not rotate to match the ground.")]
	public bool isWallWalking = true;

	[Tooltip("The layer on which the spider can walk. Will stick to colliders in this layer.")]
	public LayerMask walkableLayer = LayerMask.op_Implicit(1);

	[Tooltip("The spider uses fake gravity to either stick it to surfaces or make it fall. This is a multiplier on it.")]
	[Range(1f, 10f)]
	public float gravityMultiplier = 2f;

	[Tooltip("Determines how fast the spider will rotate to match the ground surface it sticks to.")]
	[Range(1f, 10f)]
	public float groundAdjustRotationSpeed = 6f;

	[Tooltip("Determines how fast the spider will rotate to match the ground surface it climbs onto.")]
	[Range(1f, 10f)]
	public float wallAdjustRotationSpeed = 2f;

	[Tooltip("How long the forwards sphere ray is. Higher value will make spider notice walls to climb earlier.")]
	[Range(0f, 1f)]
	public float forwardRayLength = 0.4f;

	[Tooltip("How long the downwards sphere ray is. Higher value will make it notice ground underneath more aggressively.")]
	[Range(0f, 1f)]
	public float downRayLength = 0.99f;

	[Header("Debug")]
	[Tooltip("Enable this to draw debug drawings in the viewport.")]
	public bool showDebug;

	private CapsuleCollider col;

	private Rigidbody rb;

	private float downRayRadius;

	private Vector3 goalVelocity;

	private Vector3 currentVelocity;

	private int lastJumpFrame;

	private RaycastHit hitInfo;

	private GroundInfo groundInfo;

	private float timeStandingStill;

	private void Awake()
	{
		col = ((Component)this).GetComponent<CapsuleCollider>();
		rb = ((Component)this).GetComponent<Rigidbody>();
		downRayRadius = 0.99f * GetColliderHeight() / 2f;
	}

	private void FixedUpdate()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		groundInfo = GroundCheck();
		if (isWallWalking)
		{
			float num = ((groundInfo.groundType == GroundType.Wall) ? wallAdjustRotationSpeed : groundAdjustRotationSpeed);
			Vector3 val = Vector3.Slerp(((Component)this).transform.up, groundInfo.normal, Time.fixedDeltaTime * num);
			((Component)this).transform.rotation = GetLookRotation(Vector3.ProjectOnPlane(((Component)this).transform.right, val), val);
		}
		if (groundInfo.distance > GetGravityOffDistance())
		{
			rb.AddForce(-groundInfo.normal * gravityMultiplier * 9.81f);
		}
		Vector3 val2 = Vector3.ProjectOnPlane(currentVelocity, ((Component)this).transform.up);
		if (val2 != Vector3.zero)
		{
			Transform transform = ((Component)this).transform;
			transform.position += val2 * Time.fixedDeltaTime;
		}
		Vector3 val3 = Vector3.ProjectOnPlane(goalVelocity, ((Component)this).transform.up);
		if (val3 != Vector3.zero)
		{
			((Component)this).transform.rotation = Quaternion.RotateTowards(((Component)this).transform.rotation, Quaternion.LookRotation(val3.normalized, ((Component)this).transform.up), turnSpeed);
		}
		if (((Component)this).transform.hasChanged)
		{
			timeStandingStill = 0f;
			((Component)this).transform.hasChanged = false;
		}
		else
		{
			timeStandingStill += Time.fixedDeltaTime;
		}
	}

	public void SetVelocity(Vector3 v)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		goalVelocity = v;
		float magnitude = v.magnitude;
		if (magnitude > 0f)
		{
			Vector3 val = v / magnitude;
			float num = Mathf.Pow(Mathf.Clamp(Vector3.Dot(val, ((Component)this).transform.forward), 0f, 1f), 2f);
			float colliderHeight = GetColliderHeight();
			float num2 = downRayRadius / Time.fixedDeltaTime;
			v = Mathf.Clamp(magnitude * num * colliderHeight, 0f, num2) * val;
		}
		currentVelocity = v;
	}

	public void Jump(float height)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		int num = 60;
		if (lastJumpFrame + num < Time.frameCount && groundInfo.IsGrounded())
		{
			rb.AddForce(groundInfo.normal * 100f * height * GetColliderHeight());
			lastJumpFrame = Time.frameCount;
		}
	}

	private GroundInfo GroundCheck()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		GroundInfo result = GroundInfo.CreateEmpty();
		Vector3 colliderCenter = GetColliderCenter();
		QueryTriggerInteraction val = (QueryTriggerInteraction)1;
		if (isWallWalking)
		{
			Vector3 normal;
			if (Physics.SphereCast(((Component)this).transform.position, GetForwardRayRadius(), ((Component)this).transform.forward, ref hitInfo, GetForwardRayLength(), LayerMask.op_Implicit(walkableLayer), val))
			{
				normal = hitInfo.normal;
				result = new GroundInfo(GroundType.Wall, normal.normalized, Vector3.Distance(colliderCenter, hitInfo.point) - GetColliderLength() / 2f);
			}
			else if (Physics.SphereCast(((Component)this).transform.position, GetDownRayRadius(), -((Component)this).transform.up, ref hitInfo, GetDownRayLength(), LayerMask.op_Implicit(walkableLayer), val))
			{
				normal = hitInfo.normal;
				result = new GroundInfo(GroundType.Ground, normal.normalized, Vector3.Distance(colliderCenter, hitInfo.point) - GetColliderHeight() / 2f);
			}
		}
		else
		{
			result.normal = Vector3.up;
		}
		return result;
	}

	private Quaternion GetLookRotation(Vector3 right, Vector3 up)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (up == Vector3.zero || right == Vector3.zero)
		{
			return Quaternion.identity;
		}
		right.Normalize();
		up.Normalize();
		if (Mathf.Abs(Vector3.Dot(up, right)) == 1f)
		{
			return Quaternion.identity;
		}
		return Quaternion.LookRotation(Vector3.Cross(right, up), up);
	}

	public GroundInfo GetGroundInfo()
	{
		return groundInfo;
	}

	public float GetColliderHeight()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)col == (Object)null)
		{
			col = ((Component)this).GetComponent<CapsuleCollider>();
		}
		return 2f * col.radius * ((Component)this).transform.lossyScale.y;
	}

	public float GetColliderLength()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)col == (Object)null)
		{
			col = ((Component)this).GetComponent<CapsuleCollider>();
		}
		return col.height * ((Component)this).transform.lossyScale.z;
	}

	public Vector3 GetColliderCenter()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)col == (Object)null)
		{
			col = ((Component)this).GetComponent<CapsuleCollider>();
		}
		Bounds bounds = ((Collider)col).bounds;
		return bounds.center;
	}

	public Vector3 GetColliderBottomPoint()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)col == (Object)null)
		{
			col = ((Component)this).GetComponent<CapsuleCollider>();
		}
		Bounds bounds = ((Collider)col).bounds;
		return bounds.center - new Vector3(0f, GetColliderHeight() / 2f, 0f);
	}

	public float GetGravityOffDistance()
	{
		return 0.1f * GetColliderHeight();
	}

	public float GetTimeStandingStill()
	{
		return timeStandingStill;
	}

	public float GetDownRayLength()
	{
		return downRayLength * GetColliderHeight() * 2.5f;
	}

	public float GetForwardRayLength()
	{
		return forwardRayLength * GetColliderLength() * 2.5f;
	}

	public float GetDownRayRadius()
	{
		return downRayRadius;
	}

	public float GetForwardRayRadius()
	{
		return 0.49f * GetColliderHeight();
	}

	private void DrawDebug()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)this).transform.position;
		GizmosDrawer.DrawSphereRay(position, -((Component)this).transform.up, GetDownRayLength(), GetDownRayRadius(), 5, Color.green);
		GizmosDrawer.DrawSphereRay(position, ((Component)this).transform.forward, GetForwardRayLength(), GetForwardRayRadius(), 5, Color.blue);
		Gizmos.color = new Color(1f, 0.5f, 0f, 1f);
		Gizmos.DrawLine(((Component)this).transform.position, ((Component)this).transform.position + GetColliderHeight() * ((Component)this).transform.up);
		Vector3 colliderBottomPoint = GetColliderBottomPoint();
		Gizmos.color = Color.cyan;
		Gizmos.DrawCube(GetColliderBottomPoint(), Vector3.one * 0.1f);
		Gizmos.color = Color.magenta;
		Gizmos.DrawLine(colliderBottomPoint, colliderBottomPoint + GetGravityOffDistance() * -((Component)this).transform.up);
	}

	public Spider()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
