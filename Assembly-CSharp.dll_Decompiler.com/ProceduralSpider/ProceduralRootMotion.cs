using System;
using UnityEngine;

namespace ProceduralSpider;

[RequireComponent(typeof(Spider))]
public class ProceduralRootMotion : MonoBehaviour
{
	[Header("Root Bone")]
	[Tooltip("The height we will set the root bone to be at runtime.")]
	public float rootHeight = 0.1f;

	[Header("Root Movement")]
	[Tooltip("If enabled, will translate the root bone according to legs.")]
	public bool useRootMovement = true;

	[Tooltip("How fast the root bone will move.")]
	[Range(0f, 100f)]
	public float rootMovementSpeed = 20f;

	[Tooltip("The higher the vertical weight, the more the root bone will move upwards.")]
	[Range(0f, 1f)]
	public float rootMovementVerticalWeight = 0.3f;

	[Tooltip("The higher the horizontal weight, the more the root bone will move sideways.")]
	[Range(0f, 1f)]
	public float rootMovementHorizontalWeight = 0.1f;

	[Header("Root Rotation")]
	[Tooltip("If enabled, will rotate the root bone according to legs.")]
	public bool useRootRotation = true;

	[Tooltip("How fast the root bone will rotate.")]
	[Range(0f, 100f)]
	public float rootRotationSpeed = 20f;

	[Tooltip("The higher the value, the more the root bone will rotate according to legs.")]
	[Range(0f, 1f)]
	public float rootRotationWeight = 0.1f;

	[Header("Breathing")]
	[Tooltip("If enabled, will periodically move root bone up and down like breathing.")]
	public bool useBreathing = true;

	[Tooltip("The time in seconds to finish one breath. Higher values will make it move slower.")]
	[Range(0.01f, 20f)]
	public float breathePeriod = 10f;

	[Tooltip("The magnitude of how much the root bone should move up/down.")]
	[Range(0f, 1f)]
	public float breatheMagnitude = 0.1f;

	[Header("Debug")]
	[Tooltip("Enable this to draw debug drawings in the viewport.")]
	public bool showDebug;

	private Transform rootBone;

	private Spider spider;

	private IKChain[] legs;

	private Vector3 rootYLocal;

	private Vector3 rootZLocal;

	private Vector3 rootDefaultPositionLocal;

	private Quaternion rootDefaultRotationLocal;

	private Vector3 rootPosition;

	private void Awake()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		spider = ((Component)this).GetComponent<Spider>();
		Animator[] componentsInChildren = ((Component)this).GetComponentsInChildren<Animator>();
		if (componentsInChildren.Length == 0)
		{
			Debug.LogError((object)"Can not apply Procedural Root Motion because an Animator Component could not be found. Make sure Spider Component has some child with an Animator Component.");
			return;
		}
		if (legs == null || legs.Length == 0)
		{
			legs = ((Component)((Component)this).transform).GetComponentsInChildren<IKChain>();
		}
		rootBone = componentsInChildren[0].avatarRoot;
		rootYLocal = ((Component)rootBone).transform.InverseTransformDirection(((Component)this).transform.up);
		rootZLocal = ((Component)rootBone).transform.InverseTransformDirection(((Component)this).transform.forward);
		rootPosition = ((Component)rootBone).transform.position + spider.GetColliderHeight() * rootHeight * ((Component)this).transform.up;
		rootDefaultPositionLocal = ((Component)this).transform.InverseTransformPoint(rootPosition);
		rootDefaultRotationLocal = ((Component)rootBone).transform.localRotation;
	}

	private void OnEnable()
	{
		Reset();
	}

	private void OnDisable()
	{
		Reset();
	}

	public void Reset()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		rootPosition = GetRootDefaultPosition();
		((Component)rootBone).transform.position = rootPosition;
		((Component)rootBone).transform.localRotation = rootDefaultRotationLocal;
	}

	private void FixedUpdate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		rootPosition = (useRootMovement ? Vector3.Lerp(rootPosition, GetLegsCentroid(), Time.fixedDeltaTime * rootMovementSpeed) : GetRootDefaultPosition());
		((Component)rootBone).transform.position = rootPosition;
		if (useRootRotation)
		{
			Vector3 val = rootBone.TransformDirection(rootYLocal);
			Vector3 legsPlaneNormal = GetLegsPlaneNormal();
			Vector3 right = ((Component)this).transform.right;
			float num = Vector3.SignedAngle(Vector3.ProjectOnPlane(val, right), Vector3.ProjectOnPlane(legsPlaneNormal, right), right);
			num = Mathf.LerpAngle(0f, num, Time.fixedDeltaTime * rootRotationSpeed);
			((Component)rootBone).transform.rotation = Quaternion.AngleAxis(num, right) * ((Component)rootBone).transform.rotation;
			Vector3 val2 = rootBone.TransformDirection(rootZLocal);
			float num2 = Vector3.SignedAngle(val, Vector3.ProjectOnPlane(legsPlaneNormal, val2), val2);
			num2 = Mathf.LerpAngle(0f, num2, Time.fixedDeltaTime * rootRotationSpeed);
			((Component)rootBone).transform.rotation = Quaternion.AngleAxis(num2, val2) * ((Component)rootBone).transform.rotation;
		}
		if (useBreathing)
		{
			float num3 = Time.time * 2f * MathF.PI / breathePeriod % (MathF.PI * 2f);
			float num4 = breatheMagnitude * spider.GetColliderHeight() / 2f;
			Vector3 val3 = rootBone.TransformDirection(rootYLocal);
			((Component)rootBone).transform.position = rootPosition + num4 * (Mathf.Sin(num3) + 1f) * val3;
		}
	}

	private Vector3 GetLegsCentroid()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		if (legs == null || legs.Length == 0)
		{
			return GetRootDefaultPosition();
		}
		Vector3 rootDefaultPosition = GetRootDefaultPosition();
		Vector3 val = Vector3.zero;
		float num = 0f;
		for (int i = 0; i < legs.Length; i++)
		{
			val += legs[i].GetEndEffector().position;
			num++;
		}
		val /= num;
		Vector3 val2 = Vector3.Project(rootDefaultPosition - spider.GetColliderBottomPoint(), ((Component)this).transform.up);
		val += val2;
		Vector3 val3 = val - rootDefaultPosition;
		Vector3 val4 = Vector3.Project(val3, ((Component)this).transform.up);
		Vector3 val5 = Vector3.ProjectOnPlane(val3, ((Component)this).transform.up);
		float num2 = spider.GetColliderHeight() / 2f;
		float magnitude = val4.magnitude;
		float magnitude2 = val5.magnitude;
		if (magnitude > num2)
		{
			val4 = num2 * (val4 / magnitude);
		}
		if (magnitude2 > num2)
		{
			val5 = num2 * (val5 / magnitude2);
		}
		Vector3 val6 = Vector3.Lerp(Vector3.zero, val4, rootMovementVerticalWeight) + Vector3.Lerp(Vector3.zero, val5, rootMovementHorizontalWeight);
		return rootDefaultPosition + val6;
	}

	private Vector3 GetLegsPlaneNormal()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (legs == null)
		{
			return ((Component)this).transform.up;
		}
		if (rootRotationWeight <= 0f)
		{
			return ((Component)this).transform.up;
		}
		Vector3 val = ((Component)this).transform.up;
		for (int i = 0; i < legs.Length; i++)
		{
			Vector3 val2 = legs[i].GetEndEffector().position - ((Component)this).transform.position;
			Vector3 val3 = Vector3.ProjectOnPlane(val2, ((Component)this).transform.up);
			if (!(val3 == Vector3.zero))
			{
				val = Quaternion.Lerp(Quaternion.identity, Quaternion.FromToRotation(val3, val2), rootRotationWeight) * val;
			}
		}
		return val;
	}

	public Vector3 GetRootDefaultPosition()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)this).transform.TransformPoint(rootDefaultPositionLocal);
	}

	private void DrawDebug()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.blue;
		Debug.DrawLine(((Component)this).transform.position, ((Component)this).transform.position + spider.GetColliderHeight() * rootBone.TransformDirection(rootYLocal), Color.blue);
		Gizmos.color = Color.magenta;
		Gizmos.DrawCube(GetRootDefaultPosition(), Vector3.one * 0.1f);
		Gizmos.color = Color.red;
		Gizmos.DrawCube(GetLegsCentroid(), Vector3.one * 0.1f);
	}
}
