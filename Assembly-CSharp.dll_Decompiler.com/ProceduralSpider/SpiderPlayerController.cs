using UnityEngine;

namespace ProceduralSpider;

[RequireComponent(typeof(Spider))]
[DefaultExecutionOrder(-1)]
public class SpiderPlayerController : MonoBehaviour
{
	[Tooltip("The camera of this controller. The input will be relative to this camera.")]
	public CameraThirdPerson playerCamera;

	[Tooltip("The speed at which the spider will walk.")]
	[Range(0f, 20f)]
	public float walkSpeed = 4f;

	[Tooltip("The speed at which the spider will run.")]
	[Range(0f, 20f)]
	public float runSpeed = 6f;

	[Tooltip("The force at which the spider will jump.")]
	public float jumpForce = 7f;

	[Tooltip("The key code associated to making the spider run.")]
	public KeyCode keyCodeRun = (KeyCode)304;

	[Tooltip("The key code associated to making the spider jump.")]
	public KeyCode keyCodeJump = (KeyCode)32;

	private Spider spider;

	private void Awake()
	{
		spider = ((Component)this).GetComponent<Spider>();
		if ((Object)(object)playerCamera == (Object)null)
		{
			Debug.LogWarning((object)"SpiderController has no camera set. Input will be zero.");
		}
	}

	private void Update()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Vector3 input = GetInput();
		float num = (Input.GetKey(keyCodeRun) ? runSpeed : walkSpeed);
		spider.SetVelocity(input * num);
		if (Input.GetKeyDown(keyCodeJump))
		{
			spider.Jump(jumpForce);
		}
	}

	private Vector3 GetInput()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)playerCamera == (Object)null)
		{
			return Vector3.zero;
		}
		Vector3 val = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
		if (val.magnitude > 1f)
		{
			val.Normalize();
		}
		Vector3 up = ((Component)spider).transform.up;
		Vector3 val2 = Vector3.ProjectOnPlane(playerCamera.GetCameraTarget().forward, up);
		return Quaternion.LookRotation(val2.normalized, up) * val;
	}

	public SpiderPlayerController()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
	}
}
