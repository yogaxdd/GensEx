using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RectTile", menuName = "3D Tile/Rect Tile", order = 3)]
public class RectTile : TileType
{
	public GameObject endTile;

	public GameObject frontTile;

	public GameObject cornerTile;

	public GameObject middleTile;

	public GameObject GetObject(Vector3Int pos, Vector3Int minPos, Vector3Int maxPos, bool alongZ, TileGroupData groupData = null)
	{
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		bool flag2 = false;
		GameObject val;
		if (pos.x == minPos.x && pos.z == minPos.z)
		{
			val = cornerTile;
		}
		else if (pos.x == minPos.x && pos.z == maxPos.z)
		{
			val = cornerTile;
			flag2 = true;
		}
		else if (pos.x == maxPos.x && pos.z == minPos.z)
		{
			val = cornerTile;
			flag = true;
		}
		else if (pos.x == maxPos.x && pos.z == maxPos.z)
		{
			val = cornerTile;
			flag = true;
			flag2 = true;
		}
		else if (pos.x == minPos.x)
		{
			val = endTile;
		}
		else if (pos.x == maxPos.x)
		{
			val = endTile;
			flag = true;
		}
		else if (pos.z == minPos.z)
		{
			val = frontTile;
		}
		else if (pos.z == maxPos.z)
		{
			val = frontTile;
			flag2 = true;
		}
		else
		{
			val = middleTile;
		}
		GameObject val2 = Object.Instantiate<GameObject>(val);
		Vector3 localScale = new Vector3((float)((!flag) ? 1 : (-1)), 1f, (float)((!flag2) ? 1 : (-1)));
		val2.transform.localScale = localScale;
		if ((Object)(object)groupData == (Object)null)
		{
			val2.AddComponent<TileGroupData>();
		}
		else
		{
			groupData.otherTilePositions.Add(pos);
		}
		return val2;
	}

	public List<GameObject> GetObjects(Vector3Int minPos, Vector3Int maxPos)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		List<GameObject> list = new List<GameObject>();
		TileGroupData tileGroupData = null;
		int num = maxPos.x - minPos.x;
		int num2 = maxPos.z - minPos.z;
		for (int i = 0; i <= num; i++)
		{
			for (int j = 0; j <= num2; j++)
			{
				Vector3Int pos = new Vector3Int(minPos.x + i, minPos.y, minPos.z + j);
				GameObject val = GetObject(pos, minPos, maxPos, alongZ: false, tileGroupData);
				list.Add(val);
				if ((Object)(object)tileGroupData == (Object)null)
				{
					tileGroupData = val.GetComponent<TileGroupData>();
				}
			}
		}
		return list;
	}
}
