using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ProcRoots : MonoBehaviour
{
	public BoxCollider bounds;

	public ProcRoots subRootPrefab;

	public float iterationTime = 1f;

	public float nodeDist = 0.2f;

	public int circleVerts = 8;

	public float radius = 0.1f;

	public float maxRadius = 0.2f;

	public float maxTurn = 10f;

	public int maxIterations = 20;

	public LayerMask growthLayerMask;

	public float chanceOfSubRoot = 0.2f;

	public int seed = 100;

	private MeshFilter mf;

	private Vector3 growDir = Vector3.forward;

	private List<Vector3> nodes = new List<Vector3>();

	private float fallAngle;

	private float fallAngleChange = 12f;

	private float maxFall = 20f;

	private float minFallHeight = 0.3f;

	private void Start()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		mf = ((Component)this).GetComponent<MeshFilter>();
		nodes.Add(Vector3.zero);
		((MonoBehaviour)this).StartCoroutine(SpreadRoots());
	}

	private IEnumerator SpreadRoots()
	{
		MeshCollider col = ((Component)this).gameObject.AddComponent<MeshCollider>();
		int i = 0;
		RaycastHit val4 = default;
		while (i < maxIterations)
		{
			TurnGrowthHorizontally();
			Vector3 val = nodes.Last() + growDir * nodeDist;
			Vector3 val2 = ((Component)this).transform.TransformPoint(val);
			if ((Object)(object)bounds != (Object)null)
			{
				Bounds val3 = ((Collider)bounds).bounds;
				if (!val3.Contains(val2))
				{
					goto IL_00b1;
				}
			}
			if (!Physics.CheckSphere(val2, 0.1f, LayerMask.op_Implicit(growthLayerMask), (QueryTriggerInteraction)1))
			{
				float groundDist = (Physics.Raycast(val2, Vector3.down, ref val4, 100f, LayerMask.op_Implicit(growthLayerMask), (QueryTriggerInteraction)1) ? (val2.y - radius - val4.point.y) : float.MaxValue);
				Vector3 val5 = TurnGrowthVertically(groundDist);
				Vector3 item = nodes.Last() + val5 * nodeDist;
				nodes.Add(item);
				RebuildMesh();
				col.sharedMesh = mf.sharedMesh;
				yield return (object)new WaitForSeconds(iterationTime);
				if (nodes.Count > 3)
				{
					TryMakingSubroots(nodes[nodes.Count - 3], i);
				}
				i++;
				continue;
			}
			goto IL_00b1;
			IL_00b1:
			if (nodes.Count < 2)
			{
				Object.Destroy((Object)(object)((Component)this).gameObject);
			}
			break;
		}
	}

	private void TryMakingSubroots(Vector3 pos, int iteration)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (PlayerData.activeFile.Kaizo)
		{
			Random.InitState(seed);
		}
		if (Random.value < chanceOfSubRoot && maxIterations > 4 && iteration < maxIterations - 3 && !Physics.CheckSphere(pos, 0.5f, LayerMask.op_Implicit(growthLayerMask), (QueryTriggerInteraction)1))
		{
			int num = Random.Range(-45, 45);
			Quaternion val = Quaternion.Euler(0f, (float)num, 0f) * ((Component)this).transform.rotation;
			ProcRoots procRoots = Object.Instantiate<ProcRoots>(subRootPrefab, ((Component)this).transform.TransformPoint(pos), val);
			procRoots.bounds = bounds;
			procRoots.maxIterations = (int)((float)maxIterations * 0.5f);
			procRoots.maxRadius = radius;
			procRoots.radius = radius * (radius / maxRadius);
		}
		seed = (int)(Random.value * 10000f);
	}

	private Vector3 TurnGrowthVertically(float groundDist)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (groundDist <= 0f)
		{
			return growDir;
		}
		if (groundDist > minFallHeight)
		{
			fallAngle = Mathf.Clamp(fallAngle + fallAngleChange, 0f, maxFall);
		}
		else
		{
			fallAngle = Mathf.Clamp(fallAngle - fallAngleChange, 0f, maxFall);
		}
		return Quaternion.Euler(fallAngle, 0f, 0f) * growDir;
	}

	private void TurnGrowthHorizontally()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (PlayerData.activeFile.Kaizo)
		{
			Random.InitState(seed);
		}
		float num = Random.Range(0f - maxTurn, maxTurn);
		growDir = Quaternion.Euler(0f, num, 0f) * growDir;
		seed = (int)(Random.value * 10000f);
	}

	private void RebuildMesh()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		Mesh val = new Mesh();
		Vector3[] array = new Vector3[circleVerts * (nodes.Count - 1) + 1];
		for (int i = 0; i < nodes.Count - 1; i++)
		{
			float num = Mathf.Lerp(radius, maxRadius, (float)(nodes.Count - i - 1) / (float)nodes.Count);
			for (int j = 0; j < circleVerts; j++)
			{
				Vector3 val2 = nodes[i + 1] - nodes[i];
				Vector3 normalized = val2.normalized;
				val2 = Vector3.Cross(normalized, ((Component)this).transform.up);
				Vector3 normalized2 = val2.normalized;
				float num2 = 360f / (float)circleVerts * (float)j;
				Vector3 val3 = nodes[i] + Quaternion.AngleAxis(num2, normalized) * normalized2 * num;
				array[i * circleVerts + j] = val3;
			}
		}
		array[^1] = nodes[nodes.Count - 1];
		val.vertices = array;
		int[] array2 = new int[circleVerts * (nodes.Count - 2) * 6 + circleVerts * 3];
		for (int k = 0; k < nodes.Count - 2; k++)
		{
			for (int l = 0; l < circleVerts; l++)
			{
				int num3 = k * circleVerts + l;
				int num4 = k * circleVerts + (l + 1) % circleVerts;
				int num5 = (k + 1) * circleVerts + l;
				int num6 = (k + 1) * circleVerts + (l + 1) % circleVerts;
				int num7 = (k * circleVerts + l) * 6;
				array2[num7] = num3;
				array2[num7 + 1] = num4;
				array2[num7 + 2] = num5;
				array2[num7 + 3] = num6;
				array2[num7 + 4] = num5;
				array2[num7 + 5] = num4;
			}
		}
		for (int m = 0; m < circleVerts; m++)
		{
			int num8 = (nodes.Count - 2) * circleVerts + m;
			int num9 = (nodes.Count - 2) * circleVerts + (m + 1) % circleVerts;
			int num10 = array.Length - 1;
			int num11 = (nodes.Count - 2) * circleVerts * 6 + m * 3;
			array2[num11] = num8;
			array2[num11 + 1] = num9;
			array2[num11 + 2] = num10;
		}
		val.triangles = array2;
		Vector2[] array3 = new Vector2[array.Length];
		for (int n = 0; n < array3.Length; n++)
		{
			array3[n] = new Vector2(0.5f, 0.5f);
		}
		val.uv = array3;
		val.RecalculateNormals();
		val.RecalculateBounds();
		val.RecalculateTangents();
		mf.mesh = val;
	}

	public ProcRoots()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
	}
}
