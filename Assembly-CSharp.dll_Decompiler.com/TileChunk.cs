using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class TileChunk : ScriptableObject
{
	public List<GameObject> chunkPieces = new List<GameObject>();

	public void RebuildRange(Tilemap tilemap, Vector3Int min, Vector3Int max)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, TempChunkData> dictionary = new Dictionary<int, TempChunkData>();
		Vector3 val = new Vector3(tilemap.tileWidth, tilemap.levelHeight, tilemap.tileWidth);
		for (int i = min.x; i < max.x; i++)
		{
			for (int j = min.y; j < max.y; j++)
			{
				for (int k = min.z; k < max.z; k++)
				{
					int num = tilemap.data[i, j, k];
					if (num < 100 && num > 0)
					{
						int index = tilemap.ToTileTypeIndex(num, 0);
						TileType tileType = tilemap.tileSet.tileTypes[index];
						SmartTile smartTile = null;
						if (((object)tileType).GetType() == typeof(MatSwapTile))
						{
							smartTile = ((MatSwapTile)tileType).baseTile;
						}
						else if (((object)tileType).GetType() == typeof(SmartTile))
						{
							smartTile = (SmartTile)tileType;
						}
						if (!((Object)(object)smartTile != (Object)null))
						{
							continue;
						}
						Adjacencies adjacencies = tilemap.GetAdjacencies(new Vector3Int(i, j, k));
						Vector3 val2 = new Vector3((float)i * tilemap.tileWidth + tilemap.tileWidth / 2f, (float)j * tilemap.levelHeight + tilemap.levelHeight / 2f, (float)k * tilemap.tileWidth + tilemap.tileWidth / 2f);
						TempChunkObject tempChunkObject = smartTile.GetObject(adjacencies, val2);
						if (!dictionary.ContainsKey(num))
						{
							TempChunkData tempChunkData = new TempChunkData();
							tempChunkData.tag = tileType.tag;
							tempChunkData.layerMask = ((Renderer)smartTile.rules[0].tileChunkData.rend).renderingLayerMask;
							tempChunkData.colliderBounds = new Nullable[max.x - min.x, max.y - min.y, max.z - min.z];
							dictionary.Add(num, tempChunkData);
						}
						if (tempChunkObject != null)
						{
							if (((object)tileType).GetType() == typeof(MatSwapTile))
							{
								tempChunkObject.mat = ((MatSwapTile)tileType).newMaterial;
							}
							if ((Object)(object)dictionary[num].mat == (Object)null)
							{
								dictionary[num].mat = tempChunkObject.mat;
							}
							dictionary[num].meshes.Add(tempChunkObject.mesh);
							dictionary[num].worldPos.Add(val2);
							dictionary[num].rotations.Add(tempChunkObject.rot);
						}
						dictionary[num].colliderBounds[i - min.x, j - min.y, k - min.z] = new Bounds(val2, val);
					}
					else
					{
						if (num < 1000)
						{
							continue;
						}
						int index2 = (num - 1000) % 1000;
						OverrideTile overrideTile = (OverrideTile)tilemap.tileSet.tileTypes[index2];
						Adjacencies adjacencies2 = tilemap.GetAdjacencies(new Vector3Int(i, j, k));
						Vector3 val3 = new Vector3((float)i * tilemap.tileWidth + tilemap.tileWidth / 2f, (float)j * tilemap.levelHeight + tilemap.levelHeight / 2f, (float)k * tilemap.tileWidth + tilemap.tileWidth / 2f);
						if (!dictionary.ContainsKey(num))
						{
							TempChunkData tempChunkData2 = new TempChunkData();
							tempChunkData2.tag = overrideTile.tag;
							tempChunkData2.layerMask = ((Renderer)overrideTile.quad.rend).renderingLayerMask;
							tempChunkData2.colliderBounds = new Nullable[max.x - min.x, max.y - min.y, max.z - min.z];
							dictionary.Add(num, tempChunkData2);
						}
						TempChunkObject tempChunkObject2 = overrideTile.GetObject(adjacencies2);
						if (tempChunkObject2 != null)
						{
							if ((Object)(object)dictionary[num].mat == (Object)null)
							{
								dictionary[num].mat = tempChunkObject2.mat;
							}
							dictionary[num].meshes.Add(tempChunkObject2.mesh);
							dictionary[num].worldPos.Add(val3);
							dictionary[num].rotations.Add(tempChunkObject2.rot);
						}
						dictionary[num].colliderBounds[i - min.x, j - min.y, k - min.z] = new Bounds(val3, val);
					}
				}
			}
		}
		RebuildFromData(dictionary.Values.ToArray(), tilemap);
	}

	private List<Bounds> OptimizeBounds(Nullable[,,] b)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		List<Bounds> list = new List<Bounds>();
		for (int i = 0; i < b.GetLength(0); i++)
		{
			for (int j = 0; j < b.GetLength(1); j++)
			{
				for (int k = 0; k < b.GetLength(2); k++)
				{
					if (!b[i, j, k].HasValue)
					{
						continue;
					}
					Bounds value = b[i, j, k].Value;
					b[i, j, k] = null;
					Vector3Int one = Vector3Int.one;
					while (i + one.x < b.GetLength(0) && b[i + one.x, j, k].HasValue)
					{
						value.Encapsulate(b[i + one.x, j, k].Value);
						b[i + one.x, j, k] = null;
						int x = one.x;
						one.x = x + 1;
					}
					while (j + one.y < b.GetLength(1) && WholeRowNotNull(b, i, j + one.y, k, one.x))
					{
						value.Encapsulate(b[i, j + one.y, k].Value);
						for (int l = 0; l < one.x; l++)
						{
							b[i + l, j + one.y, k] = null;
						}
						int x = one.y;
						one.y = x + 1;
					}
					while (k + one.z < b.GetLength(2) && WholeSquareNotNull(b, i, j, k + one.z, one.x, one.y))
					{
						value.Encapsulate(b[i, j, k + one.z].Value);
						for (int m = 0; m < one.x; m++)
						{
							for (int n = 0; n < one.y; n++)
							{
								b[i + m, j + n, k + one.z] = null;
							}
						}
						int x = one.z;
						one.z = x + 1;
					}
					list.Add(value);
				}
			}
		}
		return list;
	}

	private bool WholeRowNotNull(Nullable[,,] b, int x, int y, int z, int width)
	{
		for (int i = 0; i < width; i++)
		{
			if (!b[x + i, y, z].HasValue)
			{
				return false;
			}
		}
		return true;
	}

	private bool WholeSquareNotNull(Nullable[,,] b, int x, int y, int z, int width, int height)
	{
		for (int i = 0; i < height; i++)
		{
			if (!WholeRowNotNull(b, x, y + i, z, width))
			{
				return false;
			}
		}
		return true;
	}

	private void RebuildFromData(TempChunkData[] chunkData, Tilemap tilemap)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected Obj, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		Clear();
		foreach (TempChunkData tempChunkData in chunkData)
		{
			GameObject val = new GameObject();
			val.transform.SetParent(tilemap.mapContainer);
			((Object)val).name = "MapChunk";
			if (tempChunkData.tag != null && tempChunkData.tag != "")
			{
				val.tag = tempChunkData.tag;
			}
			MeshFilter val2 = val.AddComponent<MeshFilter>();
			MeshRenderer val3 = val.AddComponent<MeshRenderer>();
			((Renderer)val3).material = tempChunkData.mat;
			((Renderer)val3).renderingLayerMask = tempChunkData.layerMask;
			CombineInstance[] array = new CombineInstance[tempChunkData.meshes.Count];
			for (int j = 0; j < tempChunkData.meshes.Count; j++)
			{
				array[j].mesh = tempChunkData.meshes[j];
				Quaternion val4 = Quaternion.Euler(Vector3.down * 90f * (float)tempChunkData.rotations[j]);
				Matrix4x4 transform = Matrix4x4.Translate(tempChunkData.worldPos[j]) * Matrix4x4.Rotate(val4);
				array[j].transform = transform;
			}
			Mesh val5 = new Mesh();
			val5.CombineMeshes(array);
			val2.sharedMesh = val5;
			chunkPieces.Add(val);
			foreach (Bounds item in OptimizeBounds(tempChunkData.colliderBounds))
			{
				Bounds current = item;
				BoxCollider val6 = val.AddComponent<BoxCollider>();
				val6.center = current.center;
				val6.size = current.size;
			}
		}
	}

	public void Clear()
	{
		foreach (GameObject chunkPiece in chunkPieces)
		{
			Object.DestroyImmediate((Object)(object)chunkPiece);
		}
		chunkPieces.Clear();
	}
}
