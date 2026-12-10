using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "BasicTile", menuName = "3D Tile/Basic Tile", order = 5)]
public class BasicTile : TileType
{
	public GameObject prefab;

	public bool randomize;

	public bool randomizeRotation;

	public GameObject[] prefabChoices;

	public bool[,,] occupiedSpace;

	public Vector3 maxOffset = Vector3.zero;

	public Vector3 origin = Vector3.zero;

	public GameObject GetObject(Vector3 worldPos, int rotation)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = prefab;
		if (randomize)
		{
			val = prefabChoices[Random.Range(0, prefabChoices.Length)];
		}
		Vector3 position = worldPos + origin + new Vector3(Random.Range(0f - maxOffset.x, maxOffset.x), Random.Range(0f - maxOffset.y, maxOffset.y), Random.Range(0f - maxOffset.z, maxOffset.z));
		GameObject val2 = Object.Instantiate<GameObject>(val);
		val2.transform.position = position;
		val2.transform.rotation = Quaternion.Euler(Vector3.up * 90f * (float)rotation);
		if (randomizeRotation)
		{
			Transform transform = val2.transform;
			transform.rotation *= Quaternion.Euler(0f, (float)Random.Range(0, 360), 0f);
		}
		return val2;
	}

	public BasicTile()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
	}
}
