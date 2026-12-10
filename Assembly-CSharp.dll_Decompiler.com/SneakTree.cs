using UnityEngine;
using UnityEngine.Events;

public class SneakTree : MonoBehaviour
{
	public enum FollowState
	{
		Inactive,
		Following,
		Hiding
	}

	[SerializeField]
	private float maxSpeed = 10f;

	[SerializeField]
	private float timeToMaxSpeed = 3f;

	[SerializeField]
	private float hideSpeed = 20f;

	[SerializeField]
	private float hideSpotForgiveness = 0.2f;

	[SerializeField]
	private AnimationCurve speedCurve;

	[SerializeField]
	private Transform[] hideSpots;

	[SerializeField]
	private Transform followStart;

	[SerializeField]
	private Transform followEnd;

	[SerializeField]
	private UnityEvent OnHide;

	[SerializeField]
	private UnityEvent OnFollow;

	private FollowState state;

	private float followTimer;

	public void StartFollowing()
	{
		state = FollowState.Hiding;
	}

	private void Update()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		if (PlayerController.instance.dead || ((Component)PlayerController.instance).transform.position.z > followStart.position.z + 1f || ((Component)PlayerController.instance).transform.position.z < followStart.position.z - 1f)
		{
			return;
		}
		if (state == FollowState.Hiding && ((Component)PlayerController.instance).transform.forward.x >= 0f)
		{
			state = FollowState.Following;
			followTimer = 0f;
			OnFollow.Invoke();
		}
		else if (state == FollowState.Following && ((Component)PlayerController.instance).transform.forward.x < 0f)
		{
			state = FollowState.Hiding;
			OnHide.Invoke();
		}
		if (state == FollowState.Following && ((Component)this).transform.position.x < followEnd.position.x)
		{
			float num = speedCurve.Evaluate(followTimer / timeToMaxSpeed) * maxSpeed * Time.deltaTime;
			if (((Component)this).transform.position.z < followStart.position.z)
			{
				float num2 = Mathf.Clamp(((Component)this).transform.position.z + num, ((Component)this).transform.position.z, followStart.position.z);
				num -= num2 - ((Component)this).transform.position.z;
				((Component)this).transform.position = new Vector3(((Component)this).transform.position.x, ((Component)this).transform.position.y, num2);
			}
			else if (((Component)this).transform.position.z > followStart.position.z)
			{
				float num3 = Mathf.Clamp(((Component)this).transform.position.z - num, followStart.position.z, ((Component)this).transform.position.z);
				num -= ((Component)this).transform.position.z - num3;
				((Component)this).transform.position = new Vector3(((Component)this).transform.position.x, ((Component)this).transform.position.y, num3);
			}
			if (num > 0f)
			{
				((Component)this).transform.Translate(Vector3.right * num, (Space)0);
			}
			followTimer += Time.deltaTime;
		}
		else
		{
			if (state != FollowState.Hiding)
			{
				return;
			}
			Transform val = hideSpots[0];
			for (int i = 0; i < hideSpots.Length; i++)
			{
				if (hideSpots[i].position.x + hideSpotForgiveness > ((Component)this).transform.position.x)
				{
					val = hideSpots[i];
					break;
				}
			}
			((Component)this).transform.position = Vector3.MoveTowards(((Component)this).transform.position, val.position, hideSpeed * Time.deltaTime);
		}
	}
}
