using UnityEngine;

namespace ProceduralSpider;

public class JointHinge : MonoBehaviour
{
	public enum RotationAxis
	{
		RootX,
		RootY,
		RootZ,
		LocalX,
		LocalY,
		LocalZ
	}

	public RotationAxis rotationAxis = RotationAxis.LocalX;

	public float minAngle = -20f;

	public float maxAngle = 20f;

	private Transform root;

	private Vector3 rotationAxisLocal;

	private Vector3 zeroTangentLocal;

	private Vector3 minTangentLocal;

	private Vector3 maxTangentLocal;

	private float currentAngle;

	private void Awake()
	{
		Initialize();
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
		if (currentAngle != 0f)
		{
			Rotate(0f - currentAngle);
		}
	}

	public void Initialize()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		root = GetRoot();
		if ((Object)(object)root == (Object)null && (rotationAxis == RotationAxis.RootX || rotationAxis == RotationAxis.RootY || rotationAxis == RotationAxis.RootZ))
		{
			Debug.LogWarning((object)"JointHinge selected root rotation axis but can not retrieve Root Bone because an Animator Component could not be found. Falling back to LocalX");
			rotationAxis = RotationAxis.LocalX;
		}
		if (minAngle > maxAngle)
		{
			Debug.LogWarning((object)("The minimum hinge angle on " + ((Object)((Component)this).gameObject).name + " is larger than the maximum hinge angle. Adjusted maximum angle."));
			maxAngle = minAngle;
		}
		Vector3 val = Vector3.zero;
		Vector3 val2 = Vector3.zero;
		switch (rotationAxis)
		{
		case RotationAxis.RootX:
			val = root.right;
			val2 = root.forward;
			break;
		case RotationAxis.RootY:
			val = root.up;
			val2 = root.right;
			break;
		case RotationAxis.RootZ:
			val = root.forward;
			val2 = root.up;
			break;
		case RotationAxis.LocalX:
			val = ((Component)this).transform.right;
			val2 = ((Component)this).transform.forward;
			break;
		case RotationAxis.LocalY:
			val = ((Component)this).transform.up;
			val2 = ((Component)this).transform.right;
			break;
		case RotationAxis.LocalZ:
			val = ((Component)this).transform.forward;
			val2 = ((Component)this).transform.right;
			break;
		}
		rotationAxisLocal = ((Component)this).transform.InverseTransformDirection(val);
		zeroTangentLocal = ((Component)this).transform.InverseTransformDirection(val2);
		if (((Component)this).transform.childCount > 0)
		{
			Vector3 val3 = Vector3.ProjectOnPlane(((Component)this).transform.InverseTransformDirection(((Component)this).transform.GetChild(0).position - ((Component)this).transform.position), rotationAxisLocal);
			if (val3 != Vector3.zero)
			{
				zeroTangentLocal = val3.normalized;
			}
		}
		rotationAxisLocal.Normalize();
		zeroTangentLocal.Normalize();
		minTangentLocal = Quaternion.AngleAxis(minAngle, rotationAxisLocal) * zeroTangentLocal;
		maxTangentLocal = Quaternion.AngleAxis(maxAngle, rotationAxisLocal) * zeroTangentLocal;
	}

	public void Rotate(float angle)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		angle = Mathf.Clamp(currentAngle + angle, minAngle, maxAngle) - currentAngle;
		((Component)this).transform.localRotation = ((Component)this).transform.localRotation * Quaternion.AngleAxis(angle, rotationAxisLocal);
		currentAngle += angle;
	}

	public bool IsInitialized()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return rotationAxisLocal != Vector3.zero;
	}

	private Transform GetRoot()
	{
		Animator componentInParent = ((Component)this).GetComponentInParent<Animator>();
		if (!((Object)(object)componentInParent != (Object)null))
		{
			return null;
		}
		return componentInParent.avatarRoot;
	}

	public Vector3 GetRotationAxisWorld()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)this).transform.TransformDirection(rotationAxisLocal);
	}

	public Vector3 GetZeroTangentWorld()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)this).transform.TransformDirection(Quaternion.AngleAxis(0f - currentAngle, rotationAxisLocal) * zeroTangentLocal);
	}

	public Vector3 GetMinTangentWorld()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)this).transform.TransformDirection(Quaternion.AngleAxis(0f - currentAngle, rotationAxisLocal) * minTangentLocal);
	}

	public Vector3 GetMaxTangentWorld()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)this).transform.TransformDirection(Quaternion.AngleAxis(0f - currentAngle, rotationAxisLocal) * maxTangentLocal);
	}

	public Vector3 GetCurrentTangentWorld()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)this).transform.TransformDirection(zeroTangentLocal);
	}

	public float GetAngleRange()
	{
		return maxAngle - minAngle;
	}

	public void DrawDebug()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		float num = 0.4f * UtilityFunctions.GetParentColliderScale(((Component)this).transform);
		Vector3 position = ((Component)this).transform.position;
		Vector3 rotationAxisWorld = GetRotationAxisWorld();
		Vector3 minTangentWorld = GetMinTangentWorld();
		Vector3 zeroTangentWorld = GetZeroTangentWorld();
		Vector3 currentTangentWorld = GetCurrentTangentWorld();
		GizmosDrawer.DrawLine(position, position + num * rotationAxisWorld, Color.blue);
		GizmosDrawer.DrawSphere(position, 0.05f * num, Color.green);
		GizmosDrawer.DrawSolidArc(position, rotationAxisWorld, minTangentWorld, GetAngleRange(), 0.2f * num, Color.yellow);
		GizmosDrawer.DrawSolidArc(position, rotationAxisWorld, zeroTangentWorld, currentAngle, 0.1f * num, Color.red);
		GizmosDrawer.DrawLine(position, position + 0.2f * num * currentTangentWorld, Color.red);
		GizmosDrawer.DrawLine(position, position + 0.2f * num * zeroTangentWorld, Color.magenta);
	}
}
