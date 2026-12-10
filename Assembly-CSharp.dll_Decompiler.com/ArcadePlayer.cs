using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ArcadePlayer : MonoBehaviour
{
	[Serializable]
	public class WalkFrame
	{
		public Sprite sprite;

		public bool footstep;

		public float time = 0.2f;
	}

	public Arcade arcade;

	public float moveSpeed = 1f;

	public Vector2 maxDist = new Vector2(4f, 3f);

	public AudioSource aud;

	public SpriteRenderer rend;

	public WalkFrame[] walkCycle;

	private float walkTimer;

	private int walkState;

	[NonSerialized]
	public bool dead;

	private void FixedUpdate()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = InputSystem.actions.FindAction("Move", false).ReadValue<Vector2>();
		Move(Vector2.op_Implicit(val));
	}

	public void Move(Vector3 move)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		if (dead)
		{
			return;
		}
		if (move.magnitude > 0f)
		{
			walkTimer += Time.fixedDeltaTime;
			if (walkTimer > walkCycle[walkState].time)
			{
				walkTimer -= walkCycle[walkState].time;
				walkState = (walkState + 1) % walkCycle.Length;
				rend.sprite = walkCycle[walkState].sprite;
				if (walkCycle[walkState].footstep)
				{
					aud.Play();
				}
			}
		}
		Vector3 val = ((Component)this).transform.localPosition + move * moveSpeed * Time.fixedDeltaTime;
		val = Vector2.op_Implicit(new Vector2(Mathf.Clamp(val.x, 0f - maxDist.x, maxDist.x), Mathf.Clamp(val.y, 0f - maxDist.y, maxDist.y)));
		((Component)this).transform.localPosition = val;
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (!dead && ((Component)collision).tag == "Tree")
		{
			dead = true;
			arcade.DoDeath();
		}
	}

	public ArcadePlayer()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}
}
