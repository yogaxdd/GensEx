using UnityEngine;

namespace ProceduralSpider;

public class CameraSpectating : CameraAbstract
{
	private Vector3 lastPosition;

	protected override void Awake()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		base.Awake();
		lastPosition = observedObject.position;
	}

	protected override void Update()
	{
		base.Update();
		UpdateCameraTarget();
	}

	private void UpdateCameraTarget()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = observedObject.position - lastPosition;
		Transform val2 = camTarget;
		val2.position += val;
		lastPosition = observedObject.position;
		if (Vector3.ProjectOnPlane(observedObject.position - camTarget.position, Vector3.up) != Vector3.zero)
		{
			camTarget.rotation = Quaternion.LookRotation(observedObject.position - camTarget.position, Vector3.up);
		}
	}

	protected override Vector3 GetHorizontalRotationAxis()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Vector3.up;
	}

	protected override Vector3 GetVerticalRotationAxis()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return camTarget.right;
	}
}
