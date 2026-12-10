using System;
using System.Collections;
using System.Collections.Generic;
using CharacterCreator;
using DG.Tweening;
using MoreMountains.Feedbacks;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
	public CreatedCharacter createdChara;

	public float maxSpeed = 6f;

	public float acceleration = 10f;

	public Rigidbody rb;

	public float accelerate = 13f;

	public float raycastDistance = 0.5f;

	public LayerMask raycastLayerMask;

	public float maxStep = 0.15f;

	public DeathRagdoll ragdoll;

	public bool autoRespawn = true;

	public UnityEvent onDeath;

	public float maxRotPerSecond = 360f;

	public GameObject wornGlasses;

	public GameObject fallingGlasses;

	public SkinnedMeshRenderer mouth;

	public SkinnedMeshRenderer eyes;

	public Material deadEyes;

	public Material deadMouth;

	public HeldAxe[] axes;

	public Transform axeHoldPos;

	public Transform axeHoldPosPuppet;

	public Transform puppetHand;

	public float interactionFacingThreshold = 0.2f;

	[SerializeField]
	private Transform hatPos;

	private Vector3 lastMove = Vector3.zero;

	public Animator anim;

	public MMF_Player feedbacks;

	public static PlayerController instance;

	[NonSerialized]
	public List<Object> blockers = new List<Object>();

	[NonSerialized]
	public bool dead;

	private bool rootMotioning;

	private Vector3 impact = Vector3.zero;

	private PhysicsMaterial physicsMat;

	public Collider col;

	[NonSerialized]
	public bool usingGamepad;

	private InteractionTrigger currentTrigger;

	private List<InteractionTrigger> triggersInRange = new List<InteractionTrigger>();

	private List<Transform> treesInRange = new List<Transform>();

	[NonSerialized]
	public float speedMult = 1f;

	private Hat hatInst;

	private HeldAxe activeAxe;

	private bool tripping;

	private InputAction moveAction;

	private Vector3 rootMotion = Vector3.zero;

	private bool laddering;

	public bool blocked => blockers.Count > 0;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		GameManager.instance.audioMixer.SetFloat("MusicPitch", 1f);
		physicsMat = col.material;
		InputSystem.actions.FindAction("Interact", false).started += Interact;
		InputSystem.actions.FindAction("Chop", false).started += Chop;
		GameManager.instance.cineCam.Target.TrackingTarget = ((Component)this).transform;
		GameManager.instance.closeCam.Target.TrackingTarget = ((Component)this).transform;
		((CinemachineVirtualCameraBase)GameManager.instance.cineCam).PreviousStateIsValid = false;
		moveAction = InputSystem.actions.FindAction("Move", false);
		if (PlayerData.activeFile.checkpoint >= 0 && (Object)(object)SceneStuff.inst != (Object)null && SceneStuff.inst.checkpoints.Length > PlayerData.activeFile.checkpoint)
		{
			rb.MovePosition(SceneStuff.inst.checkpoints[PlayerData.activeFile.checkpoint].respawnPt.position);
		}
		if (PlayerData.activeFile.currentHat != -1)
		{
			SetHat(PlayerData.activeFile.currentHat);
		}
	}

	private void OnDestroy()
	{
		InputSystem.actions.FindAction("Interact", false).started -= Interact;
		InputSystem.actions.FindAction("Chop", false).started += Chop;
	}

	private void Chop(CallbackContext context)
	{
		if (!blocked && (Object)(object)activeAxe != (Object)null)
		{
			((MonoBehaviour)this).StartCoroutine(DoChop());
		}
	}

	private IEnumerator DoChop()
	{
		blockers.Add((Object)(object)this);
		((Component)activeAxe).transform.SetParent(axeHoldPosPuppet, false);
		if (activeAxe.Swing())
		{
			anim.SetBool("holdAxe", true);
			anim.SetTrigger("chop");
			yield return (object)new WaitForSeconds(0.5f);
		}
		if ((Object)(object)activeAxe != (Object)null)
		{
			((Component)activeAxe).transform.SetParent(axeHoldPos, false);
		}
		blockers.Remove((Object)(object)this);
	}

	private void FixedUpdate()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = ((blocked || tripping) ? Vector2.zero : moveAction.ReadValue<Vector2>());
		Vector3 move = new Vector3(val.x, 0f, val.y);
		Move(move);
		lastMove = move;
		ChooseInteract();
		FixEyes();
	}

	public void HoldAxe(int axeType)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)activeAxe != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)activeAxe).gameObject);
		}
		activeAxe = Object.Instantiate<HeldAxe>(axes[axeType], axeHoldPos);
		((Component)activeAxe).transform.localPosition = Vector3.zero;
		((Component)activeAxe).transform.localRotation = Quaternion.identity;
		anim.SetBool("holdAxe", true);
	}

	public void StopHoldingAxe(bool destroy = true)
	{
		if ((Object)(object)activeAxe != (Object)null)
		{
			if (destroy)
			{
				Object.Destroy((Object)(object)((Component)activeAxe).gameObject);
			}
			anim.SetBool("holdAxe", false);
			activeAxe = null;
		}
	}

	public void FixEyes()
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		Transform val = null;
		if (treesInRange.Count > 0)
		{
			float num = interactionFacingThreshold;
			for (int num2 = treesInRange.Count - 1; num2 >= 0; num2--)
			{
				if ((Object)(object)treesInRange[num2] == (Object)null)
				{
					treesInRange.RemoveAt(num2);
				}
				else
				{
					Transform val2 = treesInRange[num2];
					Vector3 val3 = ((Component)val2).transform.position - ((Component)this).transform.position;
					val3.y = 0f;
					val3.Normalize();
					float num3 = Vector3.Dot(val3, ((Component)this).transform.forward);
					if (num3 > num)
					{
						val = val2;
						num = num3;
					}
				}
			}
		}
		if ((Object)(object)val == (Object)null)
		{
			createdChara.LookAt(((Component)this).transform.TransformPoint(Vector3.forward));
		}
		else
		{
			createdChara.LookAt(val.position);
		}
	}

	public void Move(Vector3 move)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		if (dead)
		{
			return;
		}
		if (laddering)
		{
			anim.SetFloat("climbSpeed", move.z);
			rb.MovePosition(rb.position + Vector3.up * move.z * Time.fixedDeltaTime);
			return;
		}
		move = Vector3.MoveTowards(lastMove, move, accelerate * Time.deltaTime);
		if (impact.magnitude > 0.2f)
		{
			move += impact;
		}
		impact = Vector3.zero;
		Vector3 val = AdjustForSlope(move * maxSpeed * speedMult);
		Vector3 val2 = ((rootMotion.magnitude > 0f) ? rootMotion : val) - rb.linearVelocity;
		val2.y = 0f;
		rb.AddForce(val2, (ForceMode)2);
		anim.SetFloat("speed", move.magnitude * speedMult);
		if (move.magnitude > 0f && !blocked)
		{
			Quaternion val3 = Quaternion.LookRotation(new Vector3(move.x, 0f, move.z), Vector3.up);
			Quaternion rotation = Quaternion.RotateTowards(((Component)this).transform.rotation, val3, maxRotPerSecond * Time.fixedDeltaTime);
			((Component)this).transform.rotation = rotation;
		}
		col.material = ((move.magnitude < 0.001f) ? null : physicsMat);
		lastMove = move;
	}

	private void Interact(CallbackContext ctx)
	{
		GameManager.instance.SetInteractAction();
		if (!blocked && Object.op_Implicit((Object)(object)currentTrigger))
		{
			currentTrigger.Interact();
		}
	}

	private Vector3 AdjustForSlope(Vector3 vel)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit val = default;
		if (Physics.Raycast(((Component)this).transform.position + vel.normalized * raycastDistance + Vector3.up, Vector3.down, ref val, 1f + maxStep, LayerMask.op_Implicit(raycastLayerMask), (QueryTriggerInteraction)1) && 0f - (val.distance - 1f) < maxStep)
		{
			Vector3 val2 = val.point - ((Component)this).transform.position;
			return val2.normalized * vel.magnitude;
		}
		return vel;
	}

	private void OnAnimatorMove()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Vector3 velocity = anim.velocity;
		rootMotioning = velocity.magnitude > 0f;
		rootMotion = (rootMotioning ? velocity : Vector3.zero);
	}

	public void Kill()
	{
		if (!dead)
		{
			GameManager.instance.musicSource.pitch = 0.7f;
			GameManager.instance.audioMixer.SetFloat("MusicPitch", 1.4285715f);
			dead = true;
			if ((Object)(object)mouth != (Object)null)
			{
				((Renderer)mouth).material = deadMouth;
			}
			if ((Object)(object)eyes != (Object)null)
			{
				((Renderer)eyes).material = deadEyes;
			}
			if ((Object)(object)fallingGlasses != (Object)null && (Object)(object)wornGlasses != (Object)null && wornGlasses.activeInHierarchy)
			{
				fallingGlasses.transform.SetParent((Transform)null);
				fallingGlasses.SetActive(true);
			}
			if ((Object)(object)wornGlasses != (Object)null)
			{
				wornGlasses.SetActive(false);
			}
			((Behaviour)anim).enabled = false;
			rb.isKinematic = true;
			col.enabled = false;
			((MMFeedbacks)feedbacks).PlayFeedbacks();
			ragdoll.RagdollIn();
			onDeath.Invoke();
			if (autoRespawn)
			{
				GameManager.instance.Respawn();
			}
		}
	}

	public void Trip()
	{
		if (!tripping)
		{
			((MonoBehaviour)this).StartCoroutine(DoTrip());
		}
	}

	private IEnumerator DoTrip()
	{
		tripping = true;
		anim.SetTrigger("trip");
		AnimatorStateInfo currentAnimatorStateInfo;
		while (true)
		{
			currentAnimatorStateInfo = anim.GetCurrentAnimatorStateInfo(0);
			if (!currentAnimatorStateInfo.IsName("default"))
			{
				break;
			}
			yield return null;
		}
		yield return null;
		rootMotioning = true;
		while (true)
		{
			currentAnimatorStateInfo = anim.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.IsName("default"))
			{
				break;
			}
			yield return null;
		}
		rootMotioning = false;
		tripping = false;
	}

	public void ChooseInteract()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		currentTrigger = null;
		if (!blocked && triggersInRange.Count > 0)
		{
			float num = interactionFacingThreshold;
			for (int num2 = triggersInRange.Count - 1; num2 >= 0; num2--)
			{
				if ((Object)(object)triggersInRange[num2] == (Object)null || !((Behaviour)triggersInRange[num2]).enabled)
				{
					triggersInRange.RemoveAt(num2);
				}
				else
				{
					InteractionTrigger interactionTrigger = triggersInRange[num2];
					Vector3 val = ((Component)interactionTrigger).transform.position - ((Component)this).transform.position;
					val.y = 0f;
					val.Normalize();
					float num3 = Vector3.Dot(val, ((Component)this).transform.forward);
					if (num3 > num)
					{
						currentTrigger = interactionTrigger;
						num = num3;
					}
				}
			}
		}
		if (Object.op_Implicit((Object)(object)currentTrigger))
		{
			GameManager.instance.interactPrompt.Set(((Component)currentTrigger).transform, currentTrigger.promptLabel, currentTrigger.promptHeight);
		}
		else
		{
			GameManager.instance.interactPrompt.Hide();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		InteractionTrigger component = ((Component)other).GetComponent<InteractionTrigger>();
		if (Object.op_Implicit((Object)(object)component) && !triggersInRange.Contains(component))
		{
			triggersInRange.Add(component);
		}
		ChooseInteract();
		if ((((Component)other).tag == "Tree") & !treesInRange.Contains(((Component)other).transform))
		{
			treesInRange.Add(((Component)other).transform);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		InteractionTrigger component = ((Component)other).GetComponent<InteractionTrigger>();
		if (Object.op_Implicit((Object)(object)component) && triggersInRange.Contains(component))
		{
			triggersInRange.Remove(component);
		}
		ChooseInteract();
		if (((Component)other).tag == "Tree" && treesInRange.Contains(((Component)other).transform))
		{
			treesInRange.Remove(((Component)other).transform);
		}
	}

	public void DoGetItemPose()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		ShortcutExtensions.DORotate(((Component)this).transform, new Vector3(0f, 180f, 0f), 0.3f, (RotateMode)0);
		anim.SetBool("handsUp", true);
	}

	public void CancelItemPose()
	{
		anim.SetBool("handsUp", false);
	}

	public void SetHat(int hat)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)hatInst != (Object)null && ((Component)hatInst).transform.IsChildOf(((Component)this).transform))
		{
			Object.Destroy((Object)(object)((Component)hatInst).gameObject);
		}
		if (hat >= 0 && hat < GameManager.instance.settings.hats.Length)
		{
			hatInst = Object.Instantiate<Hat>(GameManager.instance.settings.hats[hat].prefab, hatPos);
			((Component)hatInst).transform.localPosition = Vector3.zero;
			((Component)hatInst).transform.localRotation = Quaternion.identity;
			createdChara.FixHairCutoff(hatInst);
		}
		else
		{
			createdChara.FixHairCutoff(null);
		}
	}

	public void DropHead()
	{
		((MonoBehaviour)this).StartCoroutine(DoHeadDrop());
	}

	private IEnumerator DoHeadDrop()
	{
		anim.CrossFade("sigh_head_drop", 0.1f);
		blockers.Add((Object)(object)this);
		yield return (object)new WaitForSeconds(1f);
		anim.CrossFade("default", 1f);
		yield return (object)new WaitForSeconds(0.3f);
		blockers.Remove((Object)(object)this);
	}

	public void StartLaddering(Ladder ladder)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		laddering = true;
		anim.SetBool("onLadder", true);
		anim.applyRootMotion = true;
		rb.isKinematic = true;
		Vector3 val = ((Component)this).transform.position + ((Component)ladder).transform.forward;
		ShortcutExtensions.DOLookAt(((Component)this).transform, val, 0.25f, (AxisConstraint)0, (Nullable)null);
		Vector3 val2 = ((Component)ladder).transform.position + ((Component)ladder).transform.forward * -0.5f;
		ShortcutExtensions.DOMoveX(((Component)this).transform, val2.x, 0.25f, false);
		ShortcutExtensions.DOMoveZ(((Component)this).transform, val2.z, 0.25f, false);
	}

	public void StopLaddering()
	{
		laddering = false;
		anim.SetBool("onLadder", false);
		anim.applyRootMotion = false;
		rb.isKinematic = false;
	}

	public PlayerController()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
	}
}
