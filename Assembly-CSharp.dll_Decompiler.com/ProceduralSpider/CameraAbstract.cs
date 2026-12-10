using ProceduralSpider.Raycasting;
using UnityEngine;
using UnityEngine.Rendering;

namespace ProceduralSpider;

[RequireComponent(typeof(Camera))]
[DefaultExecutionOrder(-2)]
public abstract class CameraAbstract : MonoBehaviour
{
	public enum PositionInterpolation
	{
		Slerp,
		Lerp,
		SmoothDamp
	}

	[Header("Smoothness")]
	[Tooltip("The speed at which the camera will move to follow the target.")]
	public float translationSpeed = 4f;

	[Tooltip("The speed at which the camera will rotate to follow the target.")]
	public float rotationSpeed = 4f;

	[Header("Sensitivity")]
	[Tooltip("The sensitivity of horizontal mouse movement.")]
	[Range(1f, 5f)]
	public float XSensitivity = 2f;

	[Tooltip("The sensitivity of vertical mouse movement.")]
	[Range(1f, 5f)]
	public float YSensitivity = 2f;

	[Header("Interpolation")]
	[Tooltip("Determines how the translation should be interpolated smoothly.")]
	public PositionInterpolation positionInterpolationType;

	[Header("Angle Restrictions")]
	[Tooltip("The lower bound angle the camera should be constrained to.")]
	[Range(0.01f, 179.99f)]
	public float camUpperAngleMargin = 10f;

	[Tooltip("The upper bound angle the camera should be constrained to.")]
	[Range(0.01f, 179.99f)]
	public float camLowerAngleMargin = 80f;

	[Header("Camera Clip Zoom")]
	[Tooltip("Enables clip zoom. This will move the camera closer towards the target whenever an object obstructs sight.")]
	public bool enableClipZoom;

	[Tooltip("The layers used to determines obstructing objects for clip zoom.")]
	public LayerMask clipZoomLayer = LayerMask.op_Implicit(1);

	[Tooltip("Adds padding from camera position to obstructing object. Value of 0 means that camera will place itself directly at obstructing object.")]
	[Range(0f, 1f)]
	public float clipZoomPaddingFactor = 0.1f;

	[Tooltip("Determines the minimum distance the camera should keep from the target. Value of 0 means the camera can move into the target, value of 1 means the camera can not zoom at all.")]
	[Range(0f, 1f)]
	public float clipZoomMinDistanceFactor = 0.1f;

	[Header("Obstruction Hiding")]
	[Tooltip("Enables obstruction hiding. Will make all obstructing objects invisible.")]
	public bool enableObstructionHiding = true;

	[Tooltip("The layers used to determines obstructing objects for obstruction hiding.")]
	public LayerMask obstructionHidingLayer = LayerMask.op_Implicit(1);

	[Tooltip("The radius of the sphere cast used to determines obstructing objects.")]
	[Range(0f, 1f)]
	public float rayRadiusObstructionHiding = 0.05f;

	[Header("Debug")]
	[Tooltip("Enable this to draw debug drawings in the viewport.")]
	public bool showDebug;

	protected Transform observedObject;

	protected Transform camTarget;

	protected Camera cam;

	private Vector3 velocity = Vector3.zero;

	private float maxCameraDistance;

	private RaycastHit hitInfo;

	private int obstructionCount;

	private RaycastHit[] obstructionsHitInfos = new RaycastHit[50];

	private ShadowCastingMode[] obstructionsShadowCastingMode = new ShadowCastingMode[50];

	protected abstract Vector3 GetHorizontalRotationAxis();

	protected abstract Vector3 GetVerticalRotationAxis();

	protected virtual void Awake()
	{
		Initialize();
		SetupCamTarget();
		((Component)this).transform.parent = null;
	}

	private void Initialize()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		observedObject = ((Component)this).transform.parent;
		cam = ((Component)this).GetComponent<Camera>();
		maxCameraDistance = Vector3.Distance(observedObject.position, ((Component)this).transform.position);
		if (camUpperAngleMargin >= camLowerAngleMargin)
		{
			Debug.LogError((object)"Upper Angle has to be smaller than Lower Angle");
			camUpperAngleMargin = 45f;
			camLowerAngleMargin = 90f;
		}
	}

	private void SetupCamTarget()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(((Object)((Component)this).gameObject).name + " Target");
		camTarget = val.transform;
		camTarget.SetPositionAndRotation(((Component)this).transform.position, ((Component)this).transform.rotation);
	}

	protected virtual void Update()
	{
		RotateCameraHorizontal(Input.GetAxis("Mouse X") * XSensitivity, onlyTarget: false);
		RotateCameraVertical((0f - Input.GetAxis("Mouse Y")) * YSensitivity, onlyTarget: false);
		if (((Behaviour)cam).enabled)
		{
			if (enableClipZoom)
			{
				ClipZoom();
			}
			if (enableObstructionHiding)
			{
				UnhideObstructions();
				FindObstructions();
				HideObstructions();
			}
		}
	}

	protected virtual void FixedUpdate()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		switch (positionInterpolationType)
		{
		case PositionInterpolation.Lerp:
			((Component)this).transform.position = Vector3.Lerp(((Component)this).transform.position, camTarget.position, translationSpeed * Time.fixedDeltaTime);
			break;
		case PositionInterpolation.Slerp:
		{
			Vector3 val = observedObject.InverseTransformPoint(((Component)this).transform.position);
			Vector3 val2 = observedObject.InverseTransformPoint(camTarget.position);
			Vector3 val3 = Vector3.Slerp(val, val2, translationSpeed * Time.fixedDeltaTime);
			((Component)this).transform.position = observedObject.TransformPoint(val3);
			break;
		}
		case PositionInterpolation.SmoothDamp:
			((Component)this).transform.position = Vector3.SmoothDamp(((Component)this).transform.position, camTarget.position, ref velocity, 1f / translationSpeed);
			break;
		}
		((Component)this).transform.rotation = Quaternion.Slerp(((Component)this).transform.rotation, camTarget.rotation, rotationSpeed * Time.fixedDeltaTime);
	}

	public void RotateCameraHorizontal(float angle, bool onlyTarget = true)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Vector3 horizontalRotationAxis = GetHorizontalRotationAxis();
		camTarget.RotateAround(observedObject.position, horizontalRotationAxis, angle);
		if (!onlyTarget)
		{
			((Component)this).transform.RotateAround(observedObject.position, horizontalRotationAxis, angle);
		}
	}

	public void RotateCameraVertical(float angle, bool onlyTarget = true)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		ClampAngle(ref angle);
		float num = Vector3.SignedAngle(GetHorizontalRotationAxis(), camTarget.position - ((Component)observedObject).transform.position, camTarget.right);
		if (num + angle > 0f - camUpperAngleMargin)
		{
			angle = 0f - num - camUpperAngleMargin;
		}
		if (num + angle < 0f - camLowerAngleMargin)
		{
			angle = 0f - num - camLowerAngleMargin;
		}
		Vector3 verticalRotationAxis = GetVerticalRotationAxis();
		camTarget.RotateAround(observedObject.position, verticalRotationAxis, angle);
		if (!onlyTarget)
		{
			((Component)this).transform.RotateAround(observedObject.position, verticalRotationAxis, angle);
		}
	}

	private void ClampAngle(ref float angle)
	{
		angle %= 360f;
		if (angle == -180f)
		{
			angle = 180f;
		}
		if (angle > 180f)
		{
			angle -= 360f;
		}
		if (angle < -180f)
		{
			angle += 360f;
		}
	}

	private RayCast CreateClipZoomRay()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Vector3 direction = camTarget.position - observedObject.position;
		return new RayCast(observedObject.position, direction, maxCameraDistance);
	}

	private SphereCast CreateObstructionRay()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return new SphereCast(((Component)this).transform.position, observedObject.position, rayRadiusObstructionHiding);
	}

	private void ClipZoom()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		RayCast rayCast = CreateClipZoomRay();
		if (rayCast.CastRay(out hitInfo, clipZoomLayer, (QueryTriggerInteraction)1))
		{
			Vector3 direction = rayCast.GetDirection();
			Vector3 val = hitInfo.point - clipZoomPaddingFactor * maxCameraDistance * direction;
			Vector3 val2 = val - observedObject.position;
			float num = maxCameraDistance * clipZoomMinDistanceFactor;
			if (Vector3.Angle(val2, direction) > 45f || Vector3.Distance(observedObject.position, val) < num)
			{
				val = observedObject.position + direction * num;
			}
			((Component)this).transform.position = val;
			camTarget.position = val;
		}
		else
		{
			camTarget.position = rayCast.end;
		}
	}

	private void UnhideObstructions()
	{
		for (int i = 0; i < obstructionCount; i++)
		{
			MeshRenderer component = ((Component)obstructionsHitInfos[i].transform).GetComponent<MeshRenderer>();
			if (!((Object)(object)component == (Object)null))
			{
				((Renderer)component).shadowCastingMode = obstructionsShadowCastingMode[i];
			}
		}
	}

	private void FindObstructions()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		SphereCast sphereCast = CreateObstructionRay();
		obstructionCount = sphereCast.CastRayAllNonAlloc(obstructionHidingLayer, obstructionsHitInfos, (QueryTriggerInteraction)1);
	}

	private void HideObstructions()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected I4, but got Unknown
		for (int i = 0; i < obstructionCount; i++)
		{
			MeshRenderer component = ((Component)obstructionsHitInfos[i].transform).GetComponent<MeshRenderer>();
			if (!((Object)(object)component == (Object)null))
			{
				obstructionsShadowCastingMode[i] = (ShadowCastingMode)(int)((Renderer)component).shadowCastingMode;
				((Renderer)component).shadowCastingMode = (ShadowCastingMode)3;
			}
		}
	}

	public Transform GetCameraTarget()
	{
		return camTarget;
	}

	public Vector3 GetCamTargetPosition()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return camTarget.position;
	}

	public Quaternion GetCamTargetRotation()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return camTarget.rotation;
	}

	public void SetTargetPosition(Vector3 pos)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		camTarget.position = pos;
	}

	public void SetTargetRotation(Quaternion rot)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		camTarget.rotation = rot;
	}

	private void DrawDebug()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		GizmosDrawer.DrawLine(((Component)this).transform.position, observedObject.position, Color.gray);
		if (enableObstructionHiding)
		{
			CreateObstructionRay().Draw(Color.red);
		}
		if (enableClipZoom)
		{
			RayCast rayCast = CreateClipZoomRay();
			CreateClipZoomRay().Draw(Color.white);
			GizmosDrawer.DrawRay(rayCast.origin, rayCast.GetDirection(), clipZoomMinDistanceFactor * maxCameraDistance, Color.blue);
			GizmosDrawer.DrawRay(rayCast.end, -rayCast.GetDirection(), clipZoomPaddingFactor * maxCameraDistance, Color.red);
		}
		Vector3 horizontalRotationAxis = GetHorizontalRotationAxis();
		Vector3 val = Quaternion.AngleAxis(0f - camUpperAngleMargin, camTarget.right) * horizontalRotationAxis;
		Vector3 val2 = Quaternion.AngleAxis(0f - camLowerAngleMargin, camTarget.right) * horizontalRotationAxis;
		GizmosDrawer.DrawSolidArc(observedObject.position, camTarget.right, val2, Vector3.SignedAngle(val2, val, camTarget.right), maxCameraDistance / 4f, Color.white);
		GizmosDrawer.DrawCube(((Component)this).transform.position, 0.25f, Color.blue);
		GizmosDrawer.DrawRay(((Component)this).transform.position, ((Component)this).transform.forward, Color.blue);
		GizmosDrawer.DrawRay(((Component)this).transform.position, ((Component)this).transform.right, Color.red);
		GizmosDrawer.DrawRay(((Component)this).transform.position, ((Component)this).transform.up, Color.green);
		GizmosDrawer.DrawCube(camTarget.position, 0.25f, Color.magenta);
		GizmosDrawer.DrawRay(camTarget.position, camTarget.forward, Color.blue);
		GizmosDrawer.DrawRay(camTarget.position, camTarget.right, Color.red);
		GizmosDrawer.DrawRay(camTarget.position, camTarget.up, Color.green);
	}

	protected CameraAbstract()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
	}
}
