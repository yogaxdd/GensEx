using UnityEngine;

namespace ProceduralSpider;

public class CameraThirdPerson : CameraAbstract
{
	[Header("Observed Object Follow")]
	[Range(0f, 1f)]
	[Tooltip("If set to 0, camera will not follow any X-Axis rotation of the observed object. If set to 1, camera will fully follow it.")]
	public float rollIgnore = 0.5f;

	[Tooltip("If enabled, the camera will not follow any Y-Axis Rotation of the observed object.")]
	public bool yawIgnore = true;

	private Quaternion observedObjectPrevRotation;

	protected override void Awake()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		base.Awake();
		observedObjectPrevRotation = observedObject.rotation;
		camTarget.parent = observedObject;
	}

	protected override void Update()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		base.Update();
		if (yawIgnore)
		{
			Vector3 horizontalRotationAxis = GetHorizontalRotationAxis();
			Vector3 val = Vector3.ProjectOnPlane(observedObjectPrevRotation * Vector3.right, horizontalRotationAxis);
			Vector3 val2 = Vector3.ProjectOnPlane(observedObject.rotation * Vector3.right, horizontalRotationAxis);
			float num = Vector3.SignedAngle(val, val2, horizontalRotationAxis);
			RotateCameraHorizontal(0f - num);
		}
		if (rollIgnore > 0f)
		{
			Vector3 verticalRotationAxis = GetVerticalRotationAxis();
			Vector3 val3 = Vector3.ProjectOnPlane(observedObjectPrevRotation * Vector3.up, verticalRotationAxis);
			Vector3 val4 = Vector3.ProjectOnPlane(observedObject.rotation * Vector3.up, verticalRotationAxis);
			float num2 = Vector3.SignedAngle(val3, val4, verticalRotationAxis);
			RotateCameraVertical(rollIgnore * (0f - num2));
		}
		observedObjectPrevRotation = observedObject.rotation;
	}

	protected override Vector3 GetHorizontalRotationAxis()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)observedObject).transform.up;
	}

	protected override Vector3 GetVerticalRotationAxis()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return camTarget.right;
	}
}
