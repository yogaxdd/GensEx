using UnityEngine;

namespace ProceduralSpider;

public class IKChain : MonoBehaviour
{
	public JointHinge[] joints = new JointHinge[0];

	public float[] weights = new float[0];

	public Transform endEffector;

	public bool useFoot = true;

	public float footAngle = 20f;

	public Transform debugTarget;

	public bool physicsBasedEndEffectorVelocity = true;

	private float chainLength;

	private IKTargetInfo currentTarget;

	private float scale = -1f;

	private float errorSqr;

	private bool isSolveEnabled = true;

	private Vector3 endEffectorVelocity;

	private Vector3 lastEndEffectorPos;

	private int physicsUpdateCounter;

	private void Awake()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (joints.Length != weights.Length)
		{
			Debug.LogWarning((object)"There has to be the same amount of joints as weights.");
		}
		if ((Object)(object)endEffector != (Object)null)
		{
			lastEndEffectorPos = endEffector.position;
		}
		if ((Object)(object)debugTarget != (Object)null)
		{
			currentTarget = GetDebugTarget();
		}
		CalculateChainLength();
	}

	private void OnEnable()
	{
		Reset();
		JointHinge[] array = joints;
		for (int i = 0; i < array.Length; i++)
		{
			((Behaviour)array[i]).enabled = true;
		}
	}

	private void OnDisable()
	{
		Reset();
		JointHinge[] array = joints;
		for (int i = 0; i < array.Length; i++)
		{
			((Behaviour)array[i]).enabled = false;
		}
	}

	public void Reset()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		endEffectorVelocity = Vector3.zero;
		lastEndEffectorPos = endEffector.position;
		errorSqr = 0f;
	}

	private void LateUpdate()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)debugTarget))
		{
			currentTarget = GetDebugTarget();
		}
		if (isSolveEnabled)
		{
			errorSqr = IKSolver.SolveIKChainCCD(ref joints, endEffector, ref currentTarget, ref weights, useFoot, footAngle, GetScale());
		}
		else
		{
			errorSqr = Vector3.SqrMagnitude(endEffector.position - currentTarget.position);
		}
		if (physicsBasedEndEffectorVelocity)
		{
			if (physicsUpdateCounter > 0)
			{
				float num = (float)physicsUpdateCounter * Time.fixedDeltaTime;
				endEffectorVelocity = (endEffector.position - lastEndEffectorPos) / num;
				lastEndEffectorPos = endEffector.position;
				physicsUpdateCounter = 0;
			}
		}
		else
		{
			endEffectorVelocity = (endEffector.position - lastEndEffectorPos) / Time.deltaTime;
			lastEndEffectorPos = endEffector.position;
		}
	}

	private void FixedUpdate()
	{
		if (physicsBasedEndEffectorVelocity)
		{
			physicsUpdateCounter++;
		}
	}

	public void CalculateChainLength()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		chainLength = 0f;
		for (int i = 0; i < joints.Length; i++)
		{
			Vector3 position = ((Component)joints[i]).transform.position;
			Vector3 val = ((i != joints.Length - 1) ? ((Component)joints[i + 1]).transform.position : endEffector.position);
			chainLength += Vector3.Distance(position, val);
		}
	}

	public float GetChainLength()
	{
		if (chainLength == 0f)
		{
			CalculateChainLength();
		}
		return chainLength;
	}

	private IKTargetInfo GetDebugTarget()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return new IKTargetInfo(debugTarget.position, debugTarget.up);
	}

	public void SetTarget(IKTargetInfo target)
	{
		if (IsIKTargetSetAllowed())
		{
			currentTarget = target;
		}
	}

	public JointHinge GetFirstJoint()
	{
		return joints[0];
	}

	public JointHinge GetLastJoint()
	{
		return joints[joints.Length - 1];
	}

	public Transform GetEndEffector()
	{
		return endEffector;
	}

	public IKTargetInfo GetTarget()
	{
		return currentTarget;
	}

	public bool IsIKTargetSetAllowed()
	{
		return (Object)(object)debugTarget == (Object)null;
	}

	public void SetSolveEnabled(bool value)
	{
		isSolveEnabled = value;
	}

	public float GetErrorSqr()
	{
		return errorSqr;
	}

	public float GetScale()
	{
		if (scale < 0f)
		{
			scale = UtilityFunctions.GetParentColliderScale(((Component)this).transform);
		}
		return scale;
	}

	public float GetTolerance()
	{
		return 0.0001f * GetScale();
	}

	public float GetSingularityRadius()
	{
		return 0.05f * GetScale();
	}

	public Vector3 GetEndEffectorVelocity()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return endEffectorVelocity;
	}

	public void DrawDebug()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < joints.Length - 1; i++)
		{
			GizmosDrawer.DrawLine(((Component)joints[i]).transform.position, ((Component)joints[i + 1]).transform.position, Color.green);
		}
		if (joints.Length > 1)
		{
			GizmosDrawer.DrawLine(((Component)joints[joints.Length - 1]).transform.position, endEffector.position, Color.green);
		}
		GizmosDrawer.DrawSphere(endEffector.position, GetTolerance(), Color.red);
		for (int j = 0; j < joints.Length; j++)
		{
			GizmosDrawer.DrawWireSphere(((Component)joints[j]).transform.position, GetSingularityRadius(), Color.red);
		}
	}
}
