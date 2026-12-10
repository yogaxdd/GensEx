using System;
using UnityEngine;

namespace ProceduralSpider;

[RequireComponent(typeof(Spider))]
[DefaultExecutionOrder(-1)]
public class SpiderNPCController : MonoBehaviour
{
	[Header("Speed")]
	[Tooltip("The speed at which we will move.")]
	[Range(0f, 20f)]
	public float speed = 4f;

	[Header("Movement Random")]
	[Tooltip("Describes how often the movement direction will change. A higher value corresponds to changing direction more often. A lower value corresponds to committing to a direction for longer.")]
	[Range(0f, 1f)]
	public float randomMovementFrequency = 0.25f;

	[Header("Movement Follow")]
	[Tooltip("Blend value between the random movement direction and the follow direction. A Value of 0 corresponds to full random movement. A value of 1 corresponds to full target follow.")]
	[Range(0f, 1f)]
	public float followWeight;

	[Tooltip("If this target is set and a non-zero follow weight is set, this controller will move towards this transform. Leave unassigned if you want to set target position manually by calling SetTargetPosition.")]
	public Transform followTarget;

	[Header("Stop And Go")]
	[Tooltip("Weight that describes how much we will move and how much we will stop. A value of 0 corresponds to always moving. A value of 1 corresponds to always stopping. A value of 0.8 corresponds to 80% moving and 20% stopping.")]
	[Range(0f, 1f)]
	public float stopAndGoWeight = 0.4f;

	[Tooltip("Describes how frequent the movement will stop. A higher value corresponds to switching between stop and go more often. A lower value corresponds to committing to either stop or go for longer.")]
	[Range(0f, 1f)]
	public float stopAndGoFrequency = 0.6f;

	[Header("Debug")]
	[Tooltip("If enabled, will draw debug drawings to viewport.")]
	public bool showDebug;

	private Spider spider;

	private float[] perlinOffsets;

	private Vector3 x;

	private Vector3 y;

	private Vector3 z;

	private Vector3 velocity;

	private Vector3 velocitySmooth;

	private Vector3 targetPosition;

	private void Awake()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		spider = ((Component)this).GetComponent<Spider>();
		Random.InitState(DateTime.Now.Millisecond + ((Object)this).GetInstanceID());
		perlinOffsets = new float[3];
		for (int i = 0; i < perlinOffsets.Length; i++)
		{
			perlinOffsets[i] = (1f + Random.value) * 100000f;
		}
		z = ((Component)this).transform.forward;
		x = ((Component)this).transform.right;
		y = ((Component)this).transform.up;
	}

	private void Update()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)followTarget != (Object)null)
		{
			targetPosition = followTarget.position;
		}
		UpdateCoordinateSystem();
		UpdateVelocity();
	}

	private void UpdateCoordinateSystem()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Vector3 normal = spider.GetGroundInfo().normal;
		Quaternion val = Quaternion.FromToRotation(y, normal);
		y = normal;
		x = val * x;
		z = val * z;
	}

	private void UpdateVelocity()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = Vector3.zero;
		if (SamplePerlinNoiseAsBinary(0, stopAndGoFrequency, 1f - stopAndGoWeight))
		{
			if (targetPosition != Vector3.zero)
			{
				float num = ((followWeight < 0.5f) ? Mathf.Clamp(followWeight, 0f, 0.4f) : Mathf.Clamp(followWeight, 0.6f, 1f));
				val = Vector3.Slerp(GetRandomDirection(), GetToTargetDirection(), num);
			}
			else
			{
				val = GetRandomDirection();
			}
		}
		velocity = val * speed;
		velocitySmooth = Vector3.RotateTowards(velocitySmooth, velocity, MathF.PI * Time.deltaTime, float.PositiveInfinity);
		spider.SetVelocity(velocitySmooth);
	}

	private Vector3 GetRandomDirection()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		float tScale = randomMovementFrequency / 5f;
		float num = 2f * (SamplePerlinNoise(1, tScale) - 0.5f);
		float num2 = 2f * (SamplePerlinNoise(2, tScale) - 0.5f);
		Vector3 val = x * num2 + z * num;
		return val.normalized;
	}

	private Vector3 GetToTargetDirection()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = Vector3.ProjectOnPlane(targetPosition - ((Component)this).transform.position, y);
		return val.normalized;
	}

	private float SamplePerlinNoise(int offsetIdx, float tScale)
	{
		return Mathf.PerlinNoise1D(perlinOffsets[offsetIdx] + Time.time * tScale);
	}

	private bool SamplePerlinNoiseAsBinary(int offsetIdx, float tScale, float threshold)
	{
		return SamplePerlinNoise(offsetIdx, tScale) < threshold;
	}

	public void SetTargetPosition(Vector3 position)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		targetPosition = position;
	}

	public void SetTargetFollowWeight(float weight)
	{
		followWeight = weight;
	}

	private void DrawDebug()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)spider).transform.position;
		GizmosDrawer.DrawLine(position, position + 2f * spider.GetColliderLength() * velocity.normalized, Color.black);
		GizmosDrawer.DrawLine(position, position + 2f * spider.GetColliderLength() * velocitySmooth.normalized, Color.magenta);
		GizmosDrawer.DrawLine(position, position + 2f * spider.GetColliderLength() * GetRandomDirection(), Color.cyan);
		GizmosDrawer.DrawLine(position, position + 2f * spider.GetColliderLength() * GetToTargetDirection(), Color.yellow);
		GizmosDrawer.DrawLine(position, position + 2f * spider.GetColliderHeight() * x, Color.red);
		GizmosDrawer.DrawLine(position, position + 2f * spider.GetColliderHeight() * z, Color.blue);
	}
}
