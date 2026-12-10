using System.Collections.Generic;
using UnityEngine;

namespace ProceduralSpider;

[RequireComponent(typeof(Spider))]
public class IKStepManager : MonoBehaviour
{
	public LayerMask stepLayer = LayerMask.op_Implicit(1);

	public float stepHeight = 0.5f;

	public AnimationCurve stepCurve = new AnimationCurve(new Keyframe[3]
	{
		new Keyframe(0f, 0f, 0f, 3f),
		new Keyframe(0.5f, 1f),
		new Keyframe(1f, 0f, -3f, 0f)
	});

	public float stepTimeMultiplier = 0.6f;

	public float stepTimeMax = 0.2f;

	public bool showDebug;

	public IKStepper[] ikSteppers = new IKStepper[0];

	public IKChain[] ikChains = new IKChain[0];

	private const float waitTimeout = 0.1f;

	private const float disallowSteppingAfterSecondsStill = 0.1f;

	private int n;

	private Dictionary<IKChain, int> ikChainToIndexMap;

	private StepAnimation[] stepAnimation;

	private bool[] waitForStep;

	private float[] waitForStepTime;

	private Spider spider;

	private void Awake()
	{
		n = ikChains.Length;
		spider = ((Component)this).GetComponent<Spider>();
		ikChainToIndexMap = new Dictionary<IKChain, int>();
		waitForStep = new bool[n];
		stepAnimation = new StepAnimation[n];
		waitForStepTime = new float[n];
		for (int i = 0; i < n; i++)
		{
			ikSteppers[i].Initialize(spider, ikChains[i]);
			ikChainToIndexMap[ikChains[i]] = i;
		}
	}

	private void OnEnable()
	{
		EnableAll();
	}

	private void OnDisable()
	{
		DisableAll();
	}

	private void EnableAll()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < n; i++)
		{
			ikChains[i].SetTarget(new IKTargetInfo(ikChains[i].GetEndEffector().position, ((Component)spider).transform.up, isGround: false));
			((Behaviour)ikChains[i]).enabled = true;
			waitForStep[i] = false;
			waitForStepTime[i] = 0f;
			stepAnimation[i] = ikSteppers[i].CreateStep(0f, 0f, stepCurve, stepLayer);
		}
	}

	private void DisableAll()
	{
		for (int i = 0; i < n; i++)
		{
			((Behaviour)ikChains[i]).enabled = false;
			waitForStep[i] = false;
			waitForStepTime[i] = 0f;
			stepAnimation[i] = null;
		}
	}

	private void Update()
	{
		for (int i = 0; i < n; i++)
		{
			UpdateStep(i, Time.deltaTime);
			EnqueueForStepIfNeeded(i);
		}
		for (int j = 0; j < n; j++)
		{
			if (IsWaiting(j))
			{
				if (IsAllowedToStep(j))
				{
					StartStep(j);
				}
				else
				{
					WaitStep(j);
				}
			}
		}
	}

	private void EnqueueForStepIfNeeded(int i)
	{
		if (!IsWaiting(i) && !IsStepping(i) && !(spider.GetTimeStandingStill() > 0.1f) && ikSteppers[i].IsStepNeeded())
		{
			waitForStep[i] = true;
		}
	}

	private bool IsAllowedToStep(int i)
	{
		if (GetWaitTime(i) > 0.1f)
		{
			return true;
		}
		if (!ikChains[i].GetTarget().isGround)
		{
			return true;
		}
		IKChain[] asyncChains = ikSteppers[i].asyncChains;
		foreach (IKChain key in asyncChains)
		{
			if (ikChainToIndexMap.TryGetValue(key, out var value) && IsStepping(value))
			{
				return false;
			}
		}
		return true;
	}

	private void StartStep(int i)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		ikChains[i].SetSolveEnabled(value: true);
		float duration = CalculateStepDuration(i);
		float height = stepHeight * spider.GetColliderHeight();
		stepAnimation[i] = ikSteppers[i].CreateStep(duration, height, stepCurve, stepLayer);
		waitForStep[i] = false;
		waitForStepTime[i] = 0f;
	}

	private void UpdateStep(int i, float dt)
	{
		if (IsStepping(i))
		{
			IKTargetInfo target = stepAnimation[i].Update(dt, out var isDone);
			ikChains[i].SetTarget(target);
			if (isDone)
			{
				EndStep(i);
			}
		}
	}

	private void EndStep(int i)
	{
		stepAnimation[i] = null;
	}

	private void WaitStep(int i)
	{
		ikChains[i].SetSolveEnabled(value: false);
		waitForStepTime[i] += Time.deltaTime;
	}

	private bool IsStepping(int i)
	{
		return stepAnimation[i] != null;
	}

	private bool IsWaiting(int i)
	{
		return waitForStep[i];
	}

	private float GetWaitTime(int i)
	{
		return waitForStepTime[i];
	}

	private float CalculateStepDuration(int i)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		float num = stepTimeMultiplier * spider.GetColliderHeight();
		Vector3 endEffectorVelocity = ikChains[i].GetEndEffectorVelocity();
		float magnitude = endEffectorVelocity.magnitude;
		if (magnitude != 0f)
		{
			return Mathf.Clamp(num / magnitude, 0f, stepTimeMax);
		}
		return stepTimeMax;
	}

	private void DebugLogQueue()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < n; i++)
		{
			list.Add(IsWaiting(i) ? ((Object)ikChains[i]).name : "");
		}
		Debug.Log((object)("Queue: [" + string.Join<string>(", ", (IEnumerable<string>)list) + "]"));
	}

	public IKStepManager()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
	}
}
