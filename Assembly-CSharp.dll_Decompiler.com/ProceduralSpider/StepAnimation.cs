using UnityEngine;

namespace ProceduralSpider;

public class StepAnimation
{
	private IKTargetInfo from;

	private IKTargetInfo to;

	private float duration;

	private float height;

	private AnimationCurve curve;

	private Transform transform;

	private float time;

	public StepAnimation(IKTargetInfo from, IKTargetInfo to, float duration, float height, AnimationCurve curve, Transform transform)
	{
		this.from = from;
		this.to = to;
		this.duration = duration;
		this.height = height;
		this.curve = curve;
		this.transform = transform;
	}

	public IKTargetInfo Update(float dt, out bool isDone)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		time += dt;
		float num = ((duration != 0f) ? Mathf.Clamp(time / duration, 0f, 1f) : 1f);
		Vector3 position = Vector3.Lerp(from.position, to.position, num) + height * curve.Evaluate(num) * transform.up;
		Vector3 normal = Vector3.Lerp(from.normal, to.normal, num);
		isDone = time >= duration;
		bool isGround = isDone && to.isGround;
		return new IKTargetInfo(position, normal, isGround);
	}
}
