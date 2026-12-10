using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LineTile", menuName = "3D Tile/Line Tile", order = 2)]
public class LineTile : TileType
{
	public GameObject endTile;

	public GameObject middleTile;

	public bool useEnds = true;

	public GameObject GetObject(Vector3Int pos, Vector3Int startPos, Vector3Int endPos, TileGroupData groupData = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = null;
		bool flag = pos == startPos;
		bool flag2 = pos == endPos;
		GameObject val2 = ((!useEnds && (flag | flag2)) ? endTile : middleTile);
		int num = 0;
		if (endPos.x > startPos.x)
		{
			num = 0;
		}
		else if (endPos.z < startPos.z)
		{
			num = 1;
		}
		else if (endPos.x < startPos.x)
		{
			num = 2;
		}
		else if (endPos.z > startPos.z)
		{
			num = 3;
		}
		if (useEnds & flag2)
		{
			num = (num + 2) % 4;
		}
		val = Object.Instantiate<GameObject>(val2);
		val.transform.rotation = Quaternion.Euler(Vector3.up * 90f * (float)num);
		if ((Object)(object)groupData == (Object)null)
		{
			val.AddComponent<TileGroupData>();
		}
		else
		{
			groupData.otherTilePositions.Add(pos);
		}
		return val;
	}

	public List<GameObject> GetObjects(Vector3Int startPos, Vector3Int endPos)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		List<GameObject> list = new List<GameObject>();
		TileGroupData component = GetObject(startPos, startPos, endPos).GetComponent<TileGroupData>();
		list.Add(((Component)component).gameObject);
		Vector3Int val = startPos;
		while (val != endPos)
		{
			if (endPos.x > startPos.x)
			{
				int x = val.x;
				val.x = x + 1;
			}
			else if (endPos.z < startPos.z)
			{
				int x = val.z;
				val.z = x - 1;
			}
			else if (endPos.x < startPos.x)
			{
				int x = val.x;
				val.x = x - 1;
			}
			else if (endPos.z > startPos.z)
			{
				int x = val.z;
				val.z = x + 1;
			}
			GameObject item = GetObject(val, startPos, endPos, component);
			list.Add(item);
		}
		return list;
	}
}
