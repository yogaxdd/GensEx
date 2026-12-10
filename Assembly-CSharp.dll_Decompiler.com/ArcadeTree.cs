using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArcadeTree : MonoBehaviour
{
	public ArcadePlayer target;

	public Arcade arcade;

	public float chaseSpeed = 5f;

	public float wanderSpeed = 0.5f;

	public float avoidSpeed = 2f;

	public float minStateTime = 1f;

	public float maxStateTime = 4f;

	private Vector3 startPos;

	private List<ArcadeTree> treesInRange = new List<ArcadeTree>();

	private bool chasing;

	private Vector3 wanderDir = Vector3.up;

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		startPos = ((Component)this).transform.position;
		((Component)this).gameObject.SetActive(false);
	}

	private void OnDisable()
	{
		((MonoBehaviour)this).StopAllCoroutines();
	}

	private void FixedUpdate()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		if (!((Component)target).gameObject.activeInHierarchy || arcade.stopped)
		{
			((Behaviour)this).enabled = false;
		}
		Vector3 val = Vector3.zero;
		Vector3 val2;
		foreach (ArcadeTree item in treesInRange)
		{
			val2 = ((Component)this).transform.localPosition - ((Component)item).transform.localPosition;
			Vector3 normalized = val2.normalized;
			val += normalized * avoidSpeed;
		}
		if (chasing)
		{
			val2 = ((Component)target).transform.localPosition - ((Component)this).transform.localPosition;
			Vector3 normalized2 = val2.normalized;
			val += normalized2 * chaseSpeed;
		}
		else
		{
			val += wanderDir * wanderSpeed;
		}
		Vector3 val3 = ((Component)this).transform.localPosition + val * Time.fixedDeltaTime;
		val3 = new Vector3(Mathf.Clamp(val3.x, 0f - target.maxDist.x, target.maxDist.x), Mathf.Clamp(val3.y, 0f - target.maxDist.y, target.maxDist.y), 0f);
		((Component)this).transform.localPosition = val3;
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		ArcadeTree component = ((Component)collision).gameObject.GetComponent<ArcadeTree>();
		if ((Object)(object)component != (Object)null && !treesInRange.Contains(component))
		{
			treesInRange.Add(component);
		}
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
		ArcadeTree component = ((Component)collision).gameObject.GetComponent<ArcadeTree>();
		if ((Object)(object)component != (Object)null && treesInRange.Contains(component))
		{
			treesInRange.Remove(component);
		}
	}

	public void Activate()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.position = startPos;
		((Behaviour)this).enabled = true;
		((Component)this).gameObject.SetActive(true);
		((MonoBehaviour)this).StartCoroutine(CycleStates());
	}

	private IEnumerator CycleStates()
	{
		chasing = Random.value > 0.5f;
		while (true)
		{
			chasing = !chasing;
			if (!chasing)
			{
				ArcadeTree arcadeTree = this;
				Vector2 insideUnitCircle = Random.insideUnitCircle;
				arcadeTree.wanderDir = Vector2.op_Implicit(insideUnitCircle.normalized);
			}
			float num = Random.Range(minStateTime, maxStateTime);
			yield return (object)new WaitForSeconds(num);
		}
	}

	public ArcadeTree()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
	}
}
