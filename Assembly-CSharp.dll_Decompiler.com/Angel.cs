using System.Collections;
using DG.Tweening;
using MoreMountains.Feedbacks;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;

public class Angel : MonoBehaviour
{
	[SerializeField]
	private CinemachineCamera focusCam;

	[SerializeField]
	private GameObject rightWall;

	[SerializeField]
	private float knockOffTime = 0.5f;

	[SerializeField]
	private UnityEvent onHit;

	[SerializeField]
	private MMF_Player feedback;

	[SerializeField]
	private Animator anim;

	[SerializeField]
	private FallingSequence fallingSequence;

	private bool sabotaging;

	private void Start()
	{
		((MonoBehaviour)this).StartCoroutine(FlyAway());
	}

	private IEnumerator FlyAway()
	{
		yield return (object)new WaitForSeconds(3f);
		anim.SetBool("fly", true);
		ShortcutExtensions.DOMoveY(((Component)this).transform, 30f, 10f, false);
		yield return (object)new WaitForSeconds(3f);
		((CinemachineVirtualCameraBase)focusCam).Priority = PrioritySettings.op_Implicit(-1);
	}

	public void Sabotage()
	{
		((MonoBehaviour)this).StartCoroutine(DoSabotage());
	}

	private IEnumerator DoSabotage()
	{
		PlayerController player = PlayerController.instance;
		((Component)this).transform.position = ((Component)player).transform.position + Vector3.left * 20f;
		ShortcutExtensions.DOMoveX(((Component)this).transform, -5f, 5f, false);
		for (float t = 0f; t < 5f; t += Time.fixedDeltaTime)
		{
			((Component)this).transform.position = new Vector3(((Component)this).transform.position.x, ((Component)player).transform.position.y, ((Component)player).transform.position.z);
			yield return (object)new WaitForFixedUpdate();
		}
		rightWall.SetActive(false);
		sabotaging = true;
		ShortcutExtensions.DOMoveX(((Component)this).transform, 2f, knockOffTime, false);
		for (float t = 0f; t < knockOffTime; t += Time.deltaTime)
		{
			((Component)this).transform.position = new Vector3(((Component)this).transform.position.x, ((Component)player).transform.position.y, ((Component)player).transform.position.z);
			yield return (object)new WaitForFixedUpdate();
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		PlayerController component = ((Component)collision.collider).GetComponent<PlayerController>();
		if ((Object)(object)component != (Object)null && !component.dead && sabotaging)
		{
			PlayerController.instance.autoRespawn = false;
			((Component)feedback).transform.SetParent((Transform)null);
			((Component)feedback).transform.position = collision.contacts[0].point;
			((MMFeedbacks)feedback).PlayFeedbacks();
			component.Kill();
			component.ragdoll.AddForce(Vector3.up * 10f + Vector3.right * 20f);
			fallingSequence.StartFall();
		}
	}
}
