using System;
using System.Collections.Generic;
using ProceduralSpider.Raycasting;
using UnityEngine;

namespace ProceduralSpider;

[Serializable]
public class IKStepper
{
	private enum CastType
	{
		PredictionFrontal,
		PredictionOut,
		PredictionDown,
		PredictionInFar,
		PredictionInMid,
		PredictionInClose,
		AnchorFrontal,
		AnchorOut,
		AnchorDown,
		AnchorInFar,
		AnchorInMid,
		AnchorInClose
	}

	[SerializeField]
	public IKChain[] asyncChains = new IKChain[0];

	[SerializeField]
	private float anchorReach = 0.1f;

	[SerializeField]
	private float anchorStride;

	[SerializeField]
	private float anchorMultiplier = 1.3f;

	private const float stepTolerance = 0.02f;

	private const float rayFrontalHeight = 0.6f;

	private const float rayFrontalLength = 0.75f;

	private const float rayFrontalOriginOffset = 0.5f;

	private Vector3 rayTopFocalPoint = new Vector3(0f, 0.2f, 0f);

	private const float rayOutwardsEndOffset = 1.25f;

	private const float downRayHeight = 3f;

	private const float downRayDepth = 3f;

	private const float rayInwardsEndOffset = 0.6f;

	private IKChain ikChain;

	private Spider spider;

	private float minTargetDistance;

	private float minOutRayDistance;

	private Dictionary<CastType, RayCast> casts;

	private RaycastHit hitInfo;

	private Vector3 anchorPositionLocal;

	private Vector3 frontalStartPositionLocal;

	private Vector3 prediction;

	private Vector3 surfaceTarget;

	private Vector3 zeroTangentLocal;

	private CastType lastHitRay;

	public void Initialize(Spider spider, IKChain ikChain)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		this.ikChain = ikChain;
		this.spider = spider;
		ikChain.CalculateChainLength();
		minTargetDistance = 0.1f * ikChain.GetChainLength();
		anchorPositionLocal = CalculateAnchor();
		frontalStartPositionLocal = new Vector3(0f, 1.2f * spider.GetColliderHeight(), 0f);
		prediction = GetAnchorPosition();
		surfaceTarget = GetAnchorPosition();
		casts = new Dictionary<CastType, RayCast>();
		UpdateCasts();
		ikChain.SetTarget(GetDefaultTarget());
	}

	private Vector3 CalculateAnchor()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		JointHinge firstJoint = ikChain.GetFirstJoint();
		Vector3 up = ((Component)spider).transform.up;
		Vector3 val = Vector3.ProjectOnPlane(ikChain.GetEndEffector().position - ((Component)firstJoint).transform.position, up);
		Vector3 normalized = val.normalized;
		zeroTangentLocal = ((Component)spider).transform.InverseTransformDirection(normalized);
		Vector3 val2 = Quaternion.AngleAxis(firstJoint.minAngle, up) * normalized;
		Vector3 val3 = Quaternion.AngleAxis(firstJoint.maxAngle, up) * normalized;
		Vector3 val4 = spider.GetColliderBottomPoint() + Vector3.ProjectOnPlane(((Component)firstJoint).transform.position - ((Component)spider).transform.position, up);
		Vector3 val5 = Vector3.Slerp(val2, val3, (anchorStride + 1f) / 2f);
		float num = Mathf.Lerp(minTargetDistance, ikChain.GetChainLength(), (anchorReach + 1f) / 2f);
		return ((Component)spider).transform.InverseTransformPoint(val4 + num * val5);
	}

	private void UpdateCasts()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		Vector3 anchorPosition = GetAnchorPosition();
		Vector3 up = ((Component)spider).transform.up;
		float colliderHeight = spider.GetColliderHeight();
		float chainLength = ikChain.GetChainLength();
		Vector3 frontalStartPosition = GetFrontalStartPosition();
		float num = chainLength * 0.75f;
		Vector3 val = Vector3.ProjectOnPlane(prediction - frontalStartPosition, up);
		Vector3 val2 = frontalStartPosition + num * val.normalized;
		float num2 = chainLength * 0.75f;
		val = Vector3.ProjectOnPlane(anchorPosition - frontalStartPosition, up);
		Vector3 val3 = frontalStartPosition + num2 * val.normalized;
		Vector3 origin = Vector3.Lerp(frontalStartPosition, val2, 0.5f);
		Vector3 origin2 = Vector3.Lerp(frontalStartPosition, val3, 0.5f);
		Vector3 topFocalPoint = GetTopFocalPoint();
		Vector3 end = Vector3.LerpUnclamped(topFocalPoint, prediction, 1.25f);
		Vector3 end2 = Vector3.LerpUnclamped(topFocalPoint, anchorPosition, 1.25f);
		val = anchorPosition - topFocalPoint;
		minOutRayDistance = 0.75f * val.magnitude;
		float num3 = 3f * colliderHeight / 2f;
		float num4 = 3f * colliderHeight / 2f;
		Vector3 origin3 = prediction + up * num3;
		Vector3 end3 = prediction - up * num4;
		Vector3 origin4 = anchorPosition + up * num3;
		Vector3 end4 = anchorPosition - up * num4;
		Vector3 end5 = ((Component)spider).transform.position - 0.75f * colliderHeight * up;
		Vector3 end6 = ((Component)spider).transform.position - 2f * colliderHeight * up;
		Vector3 val4 = ((Component)spider).transform.position - 3f * colliderHeight * up;
		Vector3 end7 = Vector3.Lerp(prediction, val4, 0.6f);
		Vector3 end8 = Vector3.Lerp(anchorPosition, val4, 0.6f);
		casts.Clear();
		casts = new Dictionary<CastType, RayCast>
		{
			{
				CastType.PredictionFrontal,
				new RayCast(origin, val2)
			},
			{
				CastType.PredictionOut,
				new RayCast(topFocalPoint, end)
			},
			{
				CastType.PredictionDown,
				new RayCast(origin3, end3)
			},
			{
				CastType.PredictionInFar,
				new RayCast(prediction, end7)
			},
			{
				CastType.PredictionInMid,
				new RayCast(prediction, end6)
			},
			{
				CastType.PredictionInClose,
				new RayCast(prediction, end5)
			},
			{
				CastType.AnchorFrontal,
				new RayCast(origin2, val3)
			},
			{
				CastType.AnchorOut,
				new RayCast(topFocalPoint, end2)
			},
			{
				CastType.AnchorDown,
				new RayCast(origin4, end4)
			},
			{
				CastType.AnchorInFar,
				new RayCast(anchorPosition, end8)
			},
			{
				CastType.AnchorInMid,
				new RayCast(anchorPosition, end6)
			},
			{
				CastType.AnchorInClose,
				new RayCast(anchorPosition, end5)
			}
		};
	}

	public bool IsStepNeeded()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (!ikChain.IsIKTargetSetAllowed())
		{
			return false;
		}
		if (!ikChain.GetTarget().isGround)
		{
			return true;
		}
		if (ikChain.GetErrorSqr() > GetStepToleranceSqr())
		{
			return true;
		}
		if (Vector3.SqrMagnitude(((Component)ikChain.GetFirstJoint()).transform.position - ikChain.GetTarget().position) < minTargetDistance * minTargetDistance)
		{
			return true;
		}
		return false;
	}

	public StepAnimation CreateStep(float duration, float height, AnimationCurve curve, LayerMask layer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = CalculateDesiredPosition();
		Vector3 val2 = Vector3.ProjectOnPlane(ikChain.GetEndEffectorVelocity(), ((Component)spider).transform.up);
		prediction = val + val2 * duration;
		IKTargetInfo target = ikChain.GetTarget();
		IKTargetInfo to = FindTargetOnSurface(layer);
		if (!target.isGround || !to.isGround)
		{
			height = 0f;
		}
		return new StepAnimation(target, to, duration, height, curve, ((Component)spider).transform);
	}

	private Vector3 CalculateDesiredPosition()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ikChain.GetEndEffector().position;
		Vector3 anchorPosition = GetAnchorPosition();
		Vector3 up = ((Component)spider).transform.up;
		Vector3 val = Vector3.ProjectOnPlane(position, up);
		val = ((Component)spider).transform.InverseTransformPoint(val);
		val.y = anchorPositionLocal.y;
		val = ((Component)spider).transform.TransformPoint(val);
		return val + (anchorPosition - val) * anchorMultiplier;
	}

	private IKTargetInfo FindTargetOnSurface(LayerMask layer)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		if (Physics.OverlapSphere(((Component)ikChain.GetFirstJoint()).transform.position, ikChain.GetChainLength(), LayerMask.op_Implicit(layer), (QueryTriggerInteraction)1) == null)
		{
			return GetDefaultTarget();
		}
		UpdateCasts();
		foreach (KeyValuePair<CastType, RayCast> cast in casts)
		{
			if (cast.Value.CastRay(out hitInfo, layer, (QueryTriggerInteraction)1) && (cast.Key != CastType.PredictionFrontal || !(Vector3.Angle(cast.Value.GetDirection(), -hitInfo.normal) > 65f)) && ((cast.Key != CastType.AnchorOut && cast.Key != CastType.PredictionOut) || !(hitInfo.distance < minOutRayDistance)))
			{
				lastHitRay = cast.Key;
				surfaceTarget = hitInfo.point;
				return new IKTargetInfo(hitInfo.point, hitInfo.normal);
			}
		}
		return GetDefaultTarget();
	}

	public float GetStepToleranceSqr()
	{
		float num = 0.02f * ikChain.GetScale();
		return num * num;
	}

	private Vector3 GetAnchorPosition()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)spider).transform.TransformPoint(anchorPositionLocal);
	}

	public IKTargetInfo GetDefaultTarget()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return new IKTargetInfo(GetAnchorPosition(), ((Component)spider).transform.up, isGround: false);
	}

	private Vector3 GetTopFocalPoint()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)spider).transform.TransformPoint(rayTopFocalPoint);
	}

	private Vector3 GetFrontalStartPosition()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)spider).transform.TransformPoint(frontalStartPositionLocal);
	}

	public void DrawDebug()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)spider == (Object)null)
		{
			return;
		}
		float scale = spider.GetColliderHeight() * 0.05f;
		GizmosDrawer.DrawCube(GetAnchorPosition(), scale, Color.magenta);
		GizmosDrawer.DrawCube(GetTopFocalPoint(), scale, Color.green);
		GizmosDrawer.DrawCube(ikChain.GetTarget().position, scale, Color.cyan);
		GizmosDrawer.DrawCube(prediction, scale, Color.yellow);
		GizmosDrawer.DrawCube(surfaceTarget, scale, Color.red);
		GizmosDrawer.DrawWireSphere(ikChain.endEffector.position, Mathf.Sqrt(GetStepToleranceSqr()), Color.cyan);
		foreach (KeyValuePair<CastType, RayCast> cast in casts)
		{
			Color val = ((cast.Key >= CastType.AnchorFrontal) ? Color.magenta : Color.yellow);
			if (cast.Key != lastHitRay)
			{
				val = Color.Lerp(val, Color.white, 0.5f);
			}
			cast.Value.Draw(val);
		}
		JointHinge firstJoint = ikChain.GetFirstJoint();
		if (!firstJoint.IsInitialized())
		{
			firstJoint.Initialize();
		}
		Vector3 rotationAxisWorld = firstJoint.GetRotationAxisWorld();
		Vector3 val2 = Quaternion.AngleAxis(firstJoint.minAngle, firstJoint.GetRotationAxisWorld()) * zeroTangentLocal;
		Vector3 val3 = Quaternion.AngleAxis(firstJoint.maxAngle, firstJoint.GetRotationAxisWorld()) * zeroTangentLocal;
		Vector3 min = ((Component)spider).transform.TransformDirection(val2);
		Vector3 max = ((Component)spider).transform.TransformDirection(val3);
		Vector3 val4 = ((Component)spider).transform.InverseTransformPoint(((Component)firstJoint).transform.position);
		GizmosDrawer.DrawCircleSection(((Component)spider).transform.TransformPoint(new Vector3(val4.x, anchorPositionLocal.y, val4.z)), min, max, rotationAxisWorld, minTargetDistance, ikChain.GetChainLength(), Color.red);
	}

	public IKStepper()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
	}
}
