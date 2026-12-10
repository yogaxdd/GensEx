using UnityEngine;

namespace ProceduralSpider;

public class IKSolver
{
	public const int maxIterations = 5;

	public const float tolerance = 0.0001f;

	public const float singularityRadius = 0.05f;

	public const float epsilonError = 1E-06f;

	public static float SolveIKChainCCD(ref JointHinge[] joints, Transform endEffector, ref IKTargetInfo target, ref float[] weights, bool hasFoot = false, float footAngle = 20f, float scale = 1f)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		float num2 = Vector3.SqrMagnitude(endEffector.position - target.position);
		float num3 = 9.999999E-09f * scale * scale;
		float singularityRadiusSqr = 0.0025000002f * scale * scale;
		float num4 = 1E-12f * scale * scale;
		int num5 = (hasFoot ? (joints.Length - 1) : joints.Length);
		while (num < 5 && num2 > num3)
		{
			num++;
			if (hasFoot)
			{
				SolveFoot(joints[num5], endEffector, target.normal, footAngle);
			}
			for (int i = 0; i < num5; i++)
			{
				SolveJointHinge(joints[i], endEffector, ref target, weights[i], singularityRadiusSqr);
			}
			float num6 = num2;
			num2 = Vector3.SqrMagnitude(endEffector.position - target.position);
			if (Mathf.Abs(num2 - num6) < num4)
			{
				break;
			}
		}
		return num2;
	}

	private static void SolveJointHinge(JointHinge joint, Transform endEffector, ref IKTargetInfo target, float weight, float singularityRadiusSqr)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)joint).transform.position;
		Vector3 rotationAxisWorld = joint.GetRotationAxisWorld();
		Vector3 val = Vector3.ProjectOnPlane(target.position - position, rotationAxisWorld);
		Vector3 val2 = Vector3.ProjectOnPlane(endEffector.position - position, rotationAxisWorld);
		if (!(val.sqrMagnitude < singularityRadiusSqr) && !(val == Vector3.zero) && !(val2 == Vector3.zero))
		{
			float angle = weight * Vector3.SignedAngle(val2, val, rotationAxisWorld);
			joint.Rotate(angle);
		}
	}

	private static void SolveFoot(JointHinge joint, Transform endEffector, Vector3 normal, float footAngle)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)joint).transform.position;
		Vector3 rotationAxisWorld = joint.GetRotationAxisWorld();
		Vector3 val = Vector3.ProjectOnPlane(endEffector.position - position, rotationAxisWorld);
		float num = footAngle + 90f - Vector3.SignedAngle(Vector3.ProjectOnPlane(normal, rotationAxisWorld), val, rotationAxisWorld);
		if (num > 180f)
		{
			num -= 360f;
		}
		joint.Rotate(num);
	}
}
