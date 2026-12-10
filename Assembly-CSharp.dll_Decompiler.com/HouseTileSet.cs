using System;
using UnityEngine;

[Serializable]
public class HouseTileSet
{
	public GameObject wallCorner;

	public GameObject wallSide;

	public GameObject wallBottomCorner;

	public GameObject wallBottomSide;

	public GameObject roofBottomCorner;

	public GameObject roofBottomSide;

	public GameObject roofFrontSide;

	public GameObject roofSide;

	public GameObject roofFrontTop;

	public GameObject roofTop;

	public GameObject PickObject(Vector3Int pos, BoundsInt bounds)
	{
		//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d6: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = null;
		int num = 0;
		bool flag = false;
		GameObject val2 = null;
		if (pos.x == bounds.xMin && pos.y == bounds.yMin && pos.z == bounds.zMin)
		{
			val = wallBottomCorner;
		}
		else if (pos.x == bounds.xMin && pos.y == bounds.yMin && pos.z == bounds.zMax)
		{
			val = wallBottomCorner;
			num = 1;
		}
		else if (pos.x == bounds.xMax && pos.y == bounds.yMin && pos.z == bounds.zMax)
		{
			val = wallBottomCorner;
			num = 2;
		}
		else if (pos.x == bounds.xMax && pos.y == bounds.yMin && pos.z == bounds.zMin)
		{
			val = wallBottomCorner;
			num = 3;
		}
		else if (pos.z == bounds.zMin && pos.y == bounds.yMin)
		{
			val = wallBottomSide;
		}
		else if (pos.x == bounds.xMin && pos.y == bounds.yMin)
		{
			val = wallBottomSide;
			num = 1;
		}
		else if (pos.z == bounds.zMax && pos.y == bounds.yMin)
		{
			val = wallBottomSide;
			num = 2;
		}
		else if (pos.x == bounds.xMax && pos.y == bounds.yMin)
		{
			val = wallBottomSide;
			num = 3;
		}
		else if (pos.x == bounds.xMin && pos.y <= bounds.yMax && pos.z == bounds.zMin)
		{
			val = wallCorner;
		}
		else if (pos.x == bounds.xMin && pos.y <= bounds.yMax && pos.z == bounds.zMax)
		{
			val = wallCorner;
			num = 1;
		}
		else if (pos.x == bounds.xMax && pos.y <= bounds.yMax && pos.z == bounds.zMax)
		{
			val = wallCorner;
			num = 2;
		}
		else if (pos.x == bounds.xMax && pos.y <= bounds.yMax && pos.z == bounds.zMin)
		{
			val = wallCorner;
			num = 3;
		}
		else if (pos.z == bounds.zMin && pos.y <= bounds.yMax)
		{
			val = wallSide;
		}
		else if (pos.x == bounds.xMin && pos.y <= bounds.yMax)
		{
			val = wallSide;
			num = 1;
		}
		else if (pos.z == bounds.zMax && pos.y <= bounds.yMax)
		{
			val = wallSide;
			num = 2;
		}
		else if (pos.x == bounds.xMax && pos.y <= bounds.yMax)
		{
			val = wallSide;
			num = 3;
		}
		else if (pos.y > bounds.yMax && pos.y - bounds.yMax - 1 == pos.x - bounds.xMin && pos.y - bounds.yMax - 1 == bounds.xMax - pos.x && pos.z == bounds.zMin)
		{
			val = roofFrontTop;
		}
		else if (pos.y > bounds.yMax && pos.y - bounds.yMax - 1 == pos.x - bounds.xMin && pos.y - bounds.yMax - 1 == bounds.xMax - pos.x && pos.z == bounds.zMax)
		{
			val = roofFrontTop;
			num = 2;
		}
		else if (pos.y > bounds.yMax && pos.y - bounds.yMax - 1 == pos.x - bounds.xMin && pos.y - bounds.yMax - 1 == bounds.xMax - pos.x)
		{
			val = roofTop;
		}
		else if (pos.x == bounds.xMin && pos.y == bounds.yMax + 1 && pos.z == bounds.zMin)
		{
			val = roofBottomCorner;
		}
		else if (pos.x == bounds.xMin && pos.y == bounds.yMax + 1 && pos.z == bounds.zMax)
		{
			val = roofBottomCorner;
			flag = true;
		}
		else if (pos.x == bounds.xMax && pos.y == bounds.yMax + 1 && pos.z == bounds.zMax)
		{
			val = roofBottomCorner;
			num = 2;
		}
		else if (pos.x == bounds.xMax && pos.y == bounds.yMax + 1 && pos.z == bounds.zMin)
		{
			val = roofBottomCorner;
			num = 2;
			flag = true;
		}
		else if (pos.x == bounds.xMin && pos.y == bounds.yMax + 1)
		{
			val = roofBottomSide;
		}
		else if (pos.x == bounds.xMax && pos.y == bounds.yMax + 1)
		{
			val = roofBottomSide;
			num = 2;
		}
		else if (pos.y > bounds.yMax + 1 && pos.y - bounds.yMax - 1 == pos.x - bounds.xMin && pos.z == bounds.zMin)
		{
			val = roofFrontSide;
		}
		else if (pos.y > bounds.yMax + 1 && pos.y - bounds.yMax - 1 == pos.x - bounds.xMin && pos.z == bounds.zMax)
		{
			val = roofFrontSide;
			flag = true;
		}
		else if (pos.y > bounds.yMax + 1 && pos.y - bounds.yMax - 1 == bounds.xMax - pos.x && pos.z == bounds.zMax)
		{
			val = roofFrontSide;
			num = 2;
		}
		else if (pos.y > bounds.yMax + 1 && pos.y - bounds.yMax - 1 == bounds.xMax - pos.x && pos.z == bounds.zMin)
		{
			val = roofFrontSide;
			flag = true;
			num = 2;
		}
		else if (pos.y > bounds.yMax + 1 && pos.y - bounds.yMax - 1 == pos.x - bounds.xMin)
		{
			val = roofSide;
		}
		else if (pos.y > bounds.yMax + 1 && pos.y - bounds.yMax - 1 == bounds.xMax - pos.x)
		{
			val = roofSide;
			num = 2;
		}
		else if (pos.y > bounds.yMax && pos.y - bounds.yMax - 1 < pos.x - bounds.xMin && pos.y - bounds.yMax - 1 < bounds.xMax - pos.x && pos.z == bounds.zMin)
		{
			val = wallSide;
		}
		else if (pos.y > bounds.yMax && pos.y - bounds.yMax - 1 < pos.x - bounds.xMin && pos.y - bounds.yMax - 1 < bounds.xMax - pos.x && pos.z == bounds.zMax)
		{
			val = wallSide;
			num = 2;
		}
		if ((Object)(object)val != (Object)null)
		{
			val2 = Object.Instantiate<GameObject>(val, Vector3.zero, Quaternion.identity);
			if (flag)
			{
				val2.transform.localScale = new Vector3(1f, 1f, -1f);
			}
			val2.transform.Rotate(Vector3.up * 90f * (float)num);
		}
		return val2;
	}
}
