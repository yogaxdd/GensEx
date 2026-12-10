using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class Tilemap : MonoBehaviour
{
	public float levelHeight = 2f;

	public Vector3Int chunkSize = new Vector3Int(5, 5, 5);

	public Vector3Int gridSize = new Vector3Int(20, 5, 20);

	public TileSet tileSet;

	public HouseTileSet houseTileSet;

	public float tileWidth = 4f;

	[SerializeField]
	public TileData<int> data;

	[SerializeField]
	public TileData<GameObject> tiles;

	[SerializeField]
	public TileData<TileChunk> chunks;

	public List<GameObject> placeableObjects;

	public Transform mapContainer;

	public void InitializeData()
	{
		data = new TileData<int>(gridSize.x, gridSize.y, gridSize.z);
		tiles = new TileData<GameObject>(gridSize.x, gridSize.y, gridSize.z);
		chunks = new TileData<TileChunk>(Mathf.CeilToInt((float)gridSize.x / (float)chunkSize.x), Mathf.CeilToInt((float)gridSize.y / (float)chunkSize.y), Mathf.CeilToInt((float)gridSize.z / (float)chunkSize.z));
	}

	public void AddTileGroup(GameObject ob, List<Vector3Int> positions, int height = 1)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Vector3Int val = positions[0];
		int x = val.x;
		val = positions[0];
		int num = x + val.y * gridSize.x;
		val = positions[0];
		int value = -(num + val.z * gridSize.x * gridSize.y) - 1;
		for (int i = 0; i < height; i++)
		{
			foreach (Vector3Int position in positions)
			{
				Vector3Int current = position;
				if (current.y + i >= 0 && current.y + i < gridSize.y)
				{
					data[current.x, current.y + i, current.z] = value;
				}
			}
		}
		TileData<GameObject> tileData = tiles;
		val = positions[0];
		int x2 = val.x;
		val = positions[0];
		int y = val.y;
		val = positions[0];
		tileData[x2, y, val.z] = ob;
	}

	public void ChangeTile(Vector3Int position, int tileNum, bool rebuild = true, int rotation = 0)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			InitializeData();
		}
		if (position.x >= 0 && position.z >= 0 && position.x < tiles.xSize && position.z < tiles.zSize)
		{
			_ = data[position.x, position.y, position.z];
			if (data[position.x, position.y, position.z] < 0)
			{
				DestroyTileGroup(data[position.x, position.y, position.z]);
			}
			else if (data[position.x, position.y, position.z] >= 100)
			{
				DestroyTileGroup(position);
			}
			if (tileNum == -1)
			{
				data[position.x, position.y, position.z] = 0;
			}
			else
			{
				data[position.x, position.y, position.z] = ToTileCode(tileNum, rotation);
			}
			if (rebuild)
			{
				Vector3Int min = new Vector3Int(position.x - 1, position.y, position.z - 1);
				Vector3Int max = new Vector3Int(position.x + 1, position.y, position.z + 1);
				RebuildRange(min, max);
			}
		}
	}

	public int ToTileCode(int tileTypeIndex, int rotation)
	{
		return tileTypeIndex * 4 + rotation + 1;
	}

	public int ToTileTypeIndex(int tileCode, int rotation)
	{
		return (tileCode - 1 - rotation) / 4;
	}

	public void ChangeOverride(Vector3Int position, int tileNum, bool rebuild = true)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			InitializeData();
		}
		if (position.x >= 0 && position.z >= 0 && position.x < tiles.xSize && position.z < tiles.zSize)
		{
			if (data[position.x, position.y, position.z] < 0)
			{
				DestroyTileGroup(data[position.x, position.y, position.z]);
			}
			else if (data[position.x, position.y, position.z] >= 100 && data[position.x, position.y, position.z] < 1000)
			{
				DestroyTileGroup(position);
			}
			int num = data[position.x, position.y, position.z];
			if (num >= 1000)
			{
				num = (num - 1000) / 1000;
			}
			int value = num * 1000 + tileNum + 1000;
			data[position.x, position.y, position.z] = value;
			if (rebuild)
			{
				Vector3Int min = new Vector3Int(position.x - 1, position.y, position.z - 1);
				Vector3Int max = new Vector3Int(position.x + 1, position.y, position.z + 1);
				RebuildRange(min, max);
			}
		}
	}

	public void FillArea(Vector3Int min, Vector3Int max, int tileType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		ClearRange(min, max);
		for (int i = min.x; i <= max.x; i++)
		{
			for (int j = min.y; j <= max.y; j++)
			{
				for (int k = min.z; k <= max.z; k++)
				{
					if (i >= 0 && j >= 0 && k >= 0 && i < tiles.xSize && j < tiles.ySize && k < tiles.zSize)
					{
						ChangeTile(new Vector3Int(i, j, k), tileType, rebuild: false);
					}
				}
			}
		}
		Vector3Int min2 = new Vector3Int(min.x - 1, min.y, min.z - 1);
		Vector3Int max2 = new Vector3Int(max.x + 1, max.y, max.z + 1);
		RebuildRange(min2, max2);
	}

	public void ClearRange(Vector3Int min, Vector3Int max)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		for (int i = min.x; i <= max.x; i++)
		{
			for (int j = min.y; j <= max.y; j++)
			{
				for (int k = min.z; k <= max.z; k++)
				{
					if (i < 0 || j < 0 || k < 0 || i >= tiles.xSize || j >= tiles.ySize || k >= tiles.zSize)
					{
						continue;
					}
					if (data[i, j, k] < 0)
					{
						DestroyTileGroup(data[i, j, k]);
						continue;
					}
					if (data[i, j, k] >= 100 && data[i, j, k] < 1000)
					{
						DestroyTileGroup(new Vector3Int(i, j, k));
						continue;
					}
					int num = data[i, j, k];
					GameObject val = tiles[i, j, k];
					if (((num < 100 && num > 0) || num >= 1000) && (Object)(object)val != (Object)null)
					{
						Object.DestroyImmediate((Object)(object)val);
					}
				}
			}
		}
	}

	public void Regenerate()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Resize();
		RebuildRange(Vector3Int.zero, new Vector3Int(gridSize.x, gridSize.y, gridSize.z));
	}

	private void Resize()
	{
		TileData<int> tileData = new TileData<int>(gridSize.x, gridSize.y, gridSize.z);
		TileData<GameObject> tileData2 = new TileData<GameObject>(gridSize.x, gridSize.y, gridSize.z);
		for (int i = 0; i < gridSize.x; i++)
		{
			for (int j = 0; j < gridSize.y; j++)
			{
				for (int k = 0; k < gridSize.z; k++)
				{
					if (i < data.xSize && j < data.ySize && k < data.zSize)
					{
						tileData[i, j, k] = data[i, j, k];
					}
					if (i < tiles.xSize && j < tiles.ySize && k < tiles.zSize)
					{
						tileData2[i, j, k] = tiles[i, j, k];
					}
				}
			}
		}
		data = tileData;
		tiles = tileData2;
		if (chunks != null && chunks.data != null)
		{
			TileChunk[] array = chunks.data;
			foreach (TileChunk tileChunk in array)
			{
				if (!((Object)(object)tileChunk != (Object)null))
				{
					continue;
				}
				foreach (GameObject chunkPiece in tileChunk.chunkPieces)
				{
					if ((Object)(object)chunkPiece != (Object)null)
					{
						Object.DestroyImmediate((Object)(object)chunkPiece.gameObject);
					}
				}
			}
		}
		chunks = new TileData<TileChunk>(Mathf.CeilToInt((float)gridSize.x / (float)chunkSize.x), Mathf.CeilToInt((float)gridSize.y / (float)chunkSize.y), Mathf.CeilToInt((float)gridSize.z / (float)chunkSize.z));
	}

	public void RebuildRange(Vector3Int min, Vector3Int max)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		HashSet<Vector3Int> hashSet = new HashSet<Vector3Int>();
		for (int i = min.x; i <= max.x; i++)
		{
			for (int j = min.y; j <= max.y; j++)
			{
				for (int k = min.z; k <= max.z; k++)
				{
					if (i < 0 || j < 0 || k < 0 || i >= tiles.xSize || j >= tiles.ySize || k >= tiles.zSize)
					{
						continue;
					}
					hashSet.Add(new Vector3Int(i / chunkSize.x, j / chunkSize.y, k / chunkSize.z));
					int num = data[i, j, k];
					GameObject val = tiles[i, j, k];
					if ((num < 100 && num > 0) || num > 1000)
					{
						if ((Object)(object)val != (Object)null)
						{
							Object.DestroyImmediate((Object)(object)val);
						}
						if (num < 100)
						{
							Vector3 worldPos = new Vector3((float)i * tileWidth + tileWidth / 2f, (float)j * levelHeight + levelHeight / 2f, (float)k * tileWidth + tileWidth / 2f);
							TileType tileType = tileSet.tileTypes[(num - 1) / 4];
							GameObject val2 = null;
							if (((object)tileType).GetType() == typeof(BasicTile))
							{
								val2 = ((BasicTile)tileType).GetObject(worldPos, (num - 1) % 4);
							}
							tiles[i, j, k] = val2;
							if ((Object)(object)val2 != (Object)null)
							{
								val2.transform.parent = mapContainer;
							}
						}
					}
					else if (num == 0 && (Object)(object)val != (Object)null)
					{
						Object.DestroyImmediate((Object)(object)val);
					}
				}
			}
		}
		RebuildChunks(hashSet);
	}

	private void RebuildChunks(HashSet<Vector3Int> chunkPositions)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		foreach (Vector3Int chunkPosition in chunkPositions)
		{
			Vector3Int current = chunkPosition;
			Vector3Int min = new Vector3Int(current.x * chunkSize.x, current.y * chunkSize.y, current.z * chunkSize.z);
			Vector3Int max = new Vector3Int(Mathf.Clamp(min.x + chunkSize.x, 0, gridSize.x), Mathf.Clamp(min.y + chunkSize.y, 0, gridSize.y), Mathf.Clamp(min.z + chunkSize.z, 0, gridSize.z));
			if ((Object)(object)chunks[current.x, current.y, current.z] == (Object)null)
			{
				chunks[current.x, current.y, current.z] = ScriptableObject.CreateInstance<TileChunk>();
			}
			chunks[current.x, current.y, current.z].RebuildRange(this, min, max);
		}
	}

	private void DestroyTileGroup(int dataPt)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		int num = -(dataPt + 1);
		Vector3Int pos = new Vector3Int(num % gridSize.x, num / gridSize.x % gridSize.y, num / (gridSize.x * gridSize.y));
		DestroyTileGroup(pos);
	}

	private void DestroyTileGroup(Vector3Int pos)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = tiles[pos.x, pos.y, pos.z];
		if ((Object)(object)val != (Object)null)
		{
			TileGroupData component = val.GetComponent<TileGroupData>();
			if ((Object)(object)component != (Object)null)
			{
				foreach (Vector3Int otherTilePosition in component.otherTilePositions)
				{
					Vector3Int current = otherTilePosition;
					if ((Object)(object)tiles[current.x, current.y, current.z] != (Object)null)
					{
						Object.DestroyImmediate((Object)(object)tiles[current.x, current.y, current.z]);
					}
					data[current.x, current.y, current.z] = 0;
				}
			}
			Object.DestroyImmediate((Object)(object)val);
		}
		data[pos.x, pos.y, pos.z] = 0;
	}

	private void DestroyAt(Vector3Int pos)
	{
		Object.Destroy((Object)(object)tiles[pos.x, pos.y, pos.z]);
		data[pos.x, pos.y, pos.z] = 0;
	}

	public void SetObject(int level, Vector2Int position, int objectType)
	{
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		if (position.x >= 0 && position.y >= 0 && position.x < tiles.xSize && position.y < tiles.zSize)
		{
			if ((Object)(object)tiles[position.x, level, position.y] != (Object)null)
			{
				Object.DestroyImmediate((Object)(object)tiles[position.x, level, position.y]);
			}
			data[position.x, level, position.y] = 200 + objectType;
			GameObject val = Object.Instantiate<GameObject>(placeableObjects[objectType]);
			tiles[position.x, level, position.y] = val;
			Vector3 position2 = new Vector3((float)position.x * tileWidth + tileWidth / 2f, (float)level * levelHeight + levelHeight / 2f, (float)position.y * tileWidth + tileWidth / 2f);
			val.transform.position = position2;
		}
	}

	public Adjacencies GetAdjacencies(Vector3Int position)
	{
		int num = data[position.x, position.y, position.z];
		bool flag = num >= 1000;
		if (flag)
		{
			num = (num - 1000) % 1000;
		}
		else if (num != 0)
		{
			num = ToTileTypeIndex(num, 0);
			if (((object)tileSet.tileTypes[num]).GetType() == typeof(MatSwapTile))
			{
				SmartTile baseTile = ((MatSwapTile)tileSet.tileTypes[num]).baseTile;
				num = tileSet.tileTypes.IndexOf(baseTile);
			}
			num++;
		}
		return new Adjacencies
		{
			nw = ((position.x == 0 || position.z == data.zSize - 1 || TileTypePart(data[position.x - 1, position.y, position.z + 1], flag) != num) ? RuleType.No : RuleType.Yes),
			n = ((position.z == data.zSize - 1 || TileTypePart(data[position.x, position.y, position.z + 1], flag) != num) ? RuleType.No : RuleType.Yes),
			ne = ((position.x == data.xSize - 1 || position.z == data.zSize - 1 || TileTypePart(data[position.x + 1, position.y, position.z + 1], flag) != num) ? RuleType.No : RuleType.Yes),
			w = ((position.x == 0 || TileTypePart(data[position.x - 1, position.y, position.z], flag) != num) ? RuleType.No : RuleType.Yes),
			e = ((position.x == data.xSize - 1 || TileTypePart(data[position.x + 1, position.y, position.z], flag) != num) ? RuleType.No : RuleType.Yes),
			sw = ((position.x == 0 || position.z == 0 || TileTypePart(data[position.x - 1, position.y, position.z - 1], flag) != num) ? RuleType.No : RuleType.Yes),
			s = ((position.z == 0 || TileTypePart(data[position.x, position.y, position.z - 1], flag) != num) ? RuleType.No : RuleType.Yes),
			se = ((position.x == data.xSize - 1 || position.z == 0 || TileTypePart(data[position.x + 1, position.y, position.z - 1], flag) != num) ? RuleType.No : RuleType.Yes),
			above = ((position.y == data.ySize - 1 || TileTypePart(data[position.x, position.y + 1, position.z], flag) != num) ? RuleType.No : RuleType.Yes),
			a_nw = ((position.y == data.ySize - 1 || position.x == 0 || position.z == data.zSize - 1 || TileTypePart(data[position.x - 1, position.y + 1, position.z + 1], flag) != num) ? RuleType.No : RuleType.Yes),
			a_n = ((position.y == data.ySize - 1 || position.z == data.zSize - 1 || TileTypePart(data[position.x, position.y + 1, position.z + 1], flag) != num) ? RuleType.No : RuleType.Yes),
			a_ne = ((position.y == data.ySize - 1 || position.x == data.xSize - 1 || position.z == data.zSize - 1 || TileTypePart(data[position.x + 1, position.y + 1, position.z + 1], flag) != num) ? RuleType.No : RuleType.Yes),
			a_w = ((position.y == data.ySize - 1 || position.x == 0 || TileTypePart(data[position.x - 1, position.y + 1, position.z], flag) != num) ? RuleType.No : RuleType.Yes),
			a_e = ((position.y == data.ySize - 1 || position.x == data.xSize - 1 || TileTypePart(data[position.x + 1, position.y + 1, position.z], flag) != num) ? RuleType.No : RuleType.Yes),
			a_sw = ((position.y == data.ySize - 1 || position.x == 0 || position.z == 0 || TileTypePart(data[position.x - 1, position.y + 1, position.z - 1], flag) != num) ? RuleType.No : RuleType.Yes),
			a_s = ((position.y == data.ySize - 1 || position.z == 0 || TileTypePart(data[position.x, position.y + 1, position.z - 1], flag) != num) ? RuleType.No : RuleType.Yes),
			a_se = ((position.y == data.ySize - 1 || position.x == data.xSize - 1 || position.z == 0 || TileTypePart(data[position.x + 1, position.y + 1, position.z - 1], flag) != num) ? RuleType.No : RuleType.Yes),
			below = ((position.y == 0 || TileTypePart(data[position.x, position.y - 1, position.z], flag) != num) ? RuleType.No : RuleType.Yes),
			b_nw = ((position.y == 0 || position.x == 0 || position.z == data.zSize - 1 || TileTypePart(data[position.x - 1, position.y - 1, position.z + 1], flag) != num) ? RuleType.No : RuleType.Yes),
			b_n = ((position.y == 0 || position.z == data.zSize - 1 || TileTypePart(data[position.x, position.y - 1, position.z + 1], flag) != num) ? RuleType.No : RuleType.Yes),
			b_ne = ((position.y == 0 || position.x == data.xSize - 1 || position.z == data.zSize - 1 || TileTypePart(data[position.x + 1, position.y - 1, position.z + 1], flag) != num) ? RuleType.No : RuleType.Yes),
			b_w = ((position.y == 0 || position.x == 0 || TileTypePart(data[position.x - 1, position.y - 1, position.z], flag) != num) ? RuleType.No : RuleType.Yes),
			b_e = ((position.y == 0 || position.x == data.xSize - 1 || TileTypePart(data[position.x + 1, position.y - 1, position.z], flag) != num) ? RuleType.No : RuleType.Yes),
			b_sw = ((position.y == 0 || position.x == 0 || position.z == 0 || TileTypePart(data[position.x - 1, position.y - 1, position.z - 1], flag) != num) ? RuleType.No : RuleType.Yes),
			b_s = ((position.y == 0 || position.z == 0 || TileTypePart(data[position.x, position.y - 1, position.z - 1], flag) != num) ? RuleType.No : RuleType.Yes),
			b_se = ((position.y == 0 || position.x == data.xSize - 1 || position.z == 0 || TileTypePart(data[position.x + 1, position.y - 1, position.z - 1], flag) != num) ? RuleType.No : RuleType.Yes)
		};
	}

	private int TileTypePart(int tileCode, bool tileOverride = false)
	{
		if (tileCode > 1000)
		{
			if (tileOverride)
			{
				return (tileCode - 1000) % 1000;
			}
			return (tileCode - 1000) / 1000;
		}
		if (tileOverride || tileCode <= 0)
		{
			return 0;
		}
		int num = ToTileTypeIndex(tileCode, 0);
		try
		{
			if (((object)tileSet.tileTypes[num]).GetType() == typeof(MatSwapTile))
			{
				SmartTile baseTile = ((MatSwapTile)tileSet.tileTypes[num]).baseTile;
				num = tileSet.tileTypes.IndexOf(baseTile);
			}
			return num + 1;
		}
		catch (Exception ex)
		{
			Debug.LogError((object)ex);
			return 0;
		}
	}

	public Tilemap()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
	}
}
