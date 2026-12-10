using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(fileName = "PathTile", menuName = "3D Tile/Path Tile", order = 3)]
public class PathTile : TileType
{
	public bool canBuildUpward;

	public PathTile upwardPaths;

	public TileChunkData start;

	public TileChunkData straight;

	public TileChunkData corner;

	public TileChunkData invertCorner;

	public TileChunkData end;

	private int GetRot(Vector3Int startPt, Vector3Int endPt)
	{
		if (endPt.x > startPt.x)
		{
			return 0;
		}
		if (endPt.z < startPt.z)
		{
			return 1;
		}
		if (endPt.x < startPt.x)
		{
			return 2;
		}
		return 3;
	}

	public (GameObject, List<Vector3Int>) GetObjects(Vector3Int[] pts, Tilemap tilemap, int height = 1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Expected Obj, but got Unknown
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Expected Obj, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		List<Vector3Int> list = new List<Vector3Int>();
		int num = -1;
		List<Nullable> list2 = new List<Nullable>();
		GameObject val = new GameObject();
		val.transform.SetParent(tilemap.mapContainer);
		((Object)val).name = "ObjectGroup";
		MeshFilter val2 = val.AddComponent<MeshFilter>();
		MeshRenderer val3 = val.AddComponent<MeshRenderer>();
		Dictionary<Material, List<CombineInstance>> dictionary = new Dictionary<Material, List<CombineInstance>>();
		CombineInstance val5;
		for (int i = 0; i < height; i++)
		{
			PathTile pathTile;
			if (i != 0)
			{
				pathTile = (((Object)(object)upwardPaths != (Object)null) ? upwardPaths : this);
			}
			else
			{
				pathTile = this;
			}
			for (int j = 0; j < pts.Length - 1; j++)
			{
				int rot = GetRot(pts[j], pts[j + 1]);
				TileChunkData tileChunkData;
				if (num == -1)
				{
					tileChunkData = pathTile.start;
				}
				else if ((rot + 1) % 4 == num)
				{
					tileChunkData = pathTile.corner;
				}
				else
				{
					tileChunkData = (((num + 1) % 4 != rot) ? pathTile.straight : pathTile.invertCorner);
				}
				Matrix4x4 val4 = Matrix4x4.Translate(new Vector3((float)pts[j].x * tilemap.tileWidth + tilemap.tileWidth / 2f, (float)(pts[j].y + i) * tilemap.levelHeight + tilemap.levelHeight / 2f, (float)pts[j].z * tilemap.tileWidth + tilemap.tileWidth / 2f)) * Matrix4x4.Rotate(Quaternion.Euler(Vector3.up * 90f * (float)rot));
				if ((Object)(object)tileChunkData != (Object)null)
				{
					list.Add(pts[j]);
					for (int k = 0; k < tileChunkData.meshFilter.sharedMesh.subMeshCount; k++)
					{
						Material key = ((Renderer)tileChunkData.rend).sharedMaterials[k];
						val5 = default;
						val5.mesh = ExtractSubmesh(tileChunkData.meshFilter.sharedMesh, k);
						val5.transform = val4;
						CombineInstance item = val5;
						if (!dictionary.ContainsKey(key))
						{
							dictionary.Add(key, new List<CombineInstance>());
						}
						dictionary[key].Add(item);
					}
					BoxCollider[] col = tileChunkData.col;
					foreach (BoxCollider val6 in col)
					{
						Bounds value = GeometryUtility.CalculateBounds(new Vector3[2]
						{
							((Component)val6).transform.TransformPoint(val6.center + val6.size / 2f),
							((Component)val6).transform.TransformPoint(val6.center - val6.size / 2f)
						}, val4);
						list2.Add(value);
					}
				}
				Vector3Int val7 = pts[j];
				while (val7 != pts[j + 1])
				{
					if (pts[j + 1].x > pts[j].x)
					{
						int l = val7.x;
						val7.x = l + 1;
					}
					else if (pts[j + 1].z < pts[j].z)
					{
						int l = val7.z;
						val7.z = l - 1;
					}
					else if (pts[j + 1].x < pts[j].x)
					{
						int l = val7.x;
						val7.x = l - 1;
					}
					else if (pts[j + 1].z > pts[j].z)
					{
						int l = val7.z;
						val7.z = l + 1;
					}
					if (val7 == pts[^1])
					{
						tileChunkData = pathTile.end;
					}
					else
					{
						if (val7 == pts[j + 1])
						{
							break;
						}
						tileChunkData = pathTile.straight;
					}
					if ((Object)(object)tileChunkData == (Object)null)
					{
						continue;
					}
					list.Add(val7);
					val4 = Matrix4x4.Translate(new Vector3((float)val7.x * tilemap.tileWidth + tilemap.tileWidth / 2f, (float)(val7.y + i) * tilemap.levelHeight + tilemap.levelHeight / 2f, (float)val7.z * tilemap.tileWidth + tilemap.tileWidth / 2f)) * Matrix4x4.Rotate(Quaternion.Euler(Vector3.up * 90f * (float)rot));
					for (int m = 0; m < tileChunkData.meshFilter.sharedMesh.subMeshCount; m++)
					{
						Material key2 = ((Renderer)tileChunkData.rend).sharedMaterials[m];
						val5 = default;
						val5.mesh = ExtractSubmesh(tileChunkData.meshFilter.sharedMesh, m);
						val5.transform = val4;
						CombineInstance item2 = val5;
						if (!dictionary.ContainsKey(key2))
						{
							dictionary.Add(key2, new List<CombineInstance>());
						}
						dictionary[key2].Add(item2);
					}
					BoxCollider[] col = tileChunkData.col;
					foreach (BoxCollider val8 in col)
					{
						Bounds value2 = GeometryUtility.CalculateBounds(new Vector3[2]
						{
							((Component)val8).transform.TransformPoint(val8.center + val8.size / 2f),
							((Component)val8).transform.TransformPoint(val8.center - val8.size / 2f)
						}, val4);
						list2.Add(value2);
					}
				}
				num = rot;
			}
			num = -1;
		}
		List<Material> list3 = new List<Material>();
		List<CombineInstance> list4 = new List<CombineInstance>();
		foreach (KeyValuePair<Material, List<CombineInstance>> item4 in dictionary)
		{
			Mesh val9 = new Mesh();
			val9.CombineMeshes(item4.Value.ToArray(), true);
			val5 = default;
			val5.mesh = val9;
			val5.transform = Matrix4x4.identity;
			CombineInstance item3 = val5;
			list4.Add(item3);
			list3.Add(item4.Key);
		}
		((Renderer)val3).sharedMaterials = list3.ToArray();
		Mesh val10 = new Mesh();
		val10.CombineMeshes(list4.ToArray(), false);
		val2.mesh = val10;
		MakeColliders(val, list2);
		return (val, list);
	}

	public Mesh ExtractSubmesh(Mesh m, int meshIndex)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Expected Obj, but got Unknown
		Vector3[] vertices = m.vertices;
		Vector3[] normals = m.normals;
		Vector4[] tangents = m.tangents;
		List<Vector3> list = new List<Vector3>();
		List<Vector3> list2 = new List<Vector3>();
		List<Vector4> list3 = new List<Vector4>();
		List<int> list4 = new List<int>();
		int[] triangles = m.GetTriangles(meshIndex);
		List<Vector2> list5 = new List<Vector2>();
		for (int i = 0; i < triangles.Length; i += 3)
		{
			int num = triangles[i];
			int num2 = triangles[i + 1];
			int num3 = triangles[i + 2];
			list.Add(vertices[num]);
			list.Add(vertices[num2]);
			list.Add(vertices[num3]);
			list2.Add(normals[num]);
			list2.Add(normals[num2]);
			list2.Add(normals[num3]);
			list4.Add(list4.Count);
			list4.Add(list4.Count);
			list4.Add(list4.Count);
			list3.Add(tangents[num]);
			list3.Add(tangents[num3]);
			list3.Add(tangents[num3]);
			list5.Add(m.uv[num]);
			list5.Add(m.uv[num2]);
			list5.Add(m.uv[num3]);
		}
		Mesh val = new Mesh
		{
			indexFormat = (IndexFormat)(list.Count > 65536)
		};
		val.SetVertices(list);
		val.SetNormals(list2);
		val.SetTriangles(list4, 0, true);
		val.SetTangents(list3);
		val.SetUVs(0, list5);
		return val;
	}

	private List<Nullable> BoundsPass(List<Nullable> bounds)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		float num = 0.05f;
		List<Nullable> list = new List<Nullable>();
		for (int i = 0; i < bounds.Count; i++)
		{
			if (!bounds[i].HasValue)
			{
				continue;
			}
			Bounds value = bounds[i].Value;
			for (int j = i + 1; j < bounds.Count; j++)
			{
				if (bounds[j].HasValue)
				{
					float x = value.max.x;
					Bounds value2 = bounds[j].Value;
					bool flag = Mathf.Abs(x - value2.max.x) < num;
					float x2 = value.min.x;
					value2 = bounds[j].Value;
					bool flag2 = Mathf.Abs(x2 - value2.min.x) < num;
					float y = value.max.y;
					value2 = bounds[j].Value;
					bool flag3 = Mathf.Abs(y - value2.max.y) < num;
					float y2 = value.min.y;
					value2 = bounds[j].Value;
					bool flag4 = Mathf.Abs(y2 - value2.min.y) < num;
					float z = value.max.z;
					value2 = bounds[j].Value;
					bool flag5 = Mathf.Abs(z - value2.max.z) < num;
					float z2 = value.min.z;
					value2 = bounds[j].Value;
					bool flag6 = Mathf.Abs(z2 - value2.min.z) < num;
					float x3 = value.max.x;
					value2 = bounds[j].Value;
					int num2;
					if (!(Mathf.Abs(x3 - value2.min.x) < num))
					{
						float x4 = value.min.x;
						value2 = bounds[j].Value;
						num2 = ((Mathf.Abs(x4 - value2.max.x) < num) ? 1 : 0);
					}
					else
					{
						num2 = 1;
					}
					bool flag7 = (byte)num2 != 0;
					float y3 = value.max.y;
					value2 = bounds[j].Value;
					int num3;
					if (!(Mathf.Abs(y3 - value2.min.y) < num))
					{
						float y4 = value.min.y;
						value2 = bounds[j].Value;
						num3 = ((Mathf.Abs(y4 - value2.max.y) < num) ? 1 : 0);
					}
					else
					{
						num3 = 1;
					}
					bool flag8 = (byte)num3 != 0;
					float z3 = value.max.z;
					value2 = bounds[j].Value;
					int num4;
					if (!(Mathf.Abs(z3 - value2.min.z) < num))
					{
						float z4 = value.min.z;
						value2 = bounds[j].Value;
						num4 = ((Mathf.Abs(z4 - value2.max.z) < num) ? 1 : 0);
					}
					else
					{
						num4 = 1;
					}
					bool flag9 = (byte)num4 != 0;
					if ((flag & flag2 & flag3 & flag4 & flag9) || (flag3 & flag4 & flag5 & flag6 & flag7) || (flag & flag2 & flag5 & flag6 & flag8))
					{
						value.Encapsulate(bounds[j].Value);
						bounds[j] = null;
					}
				}
			}
			list.Add(value);
		}
		return list;
	}

	private void MakeColliders(GameObject ob, List<Nullable> b)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		List<Nullable> bounds = BoundsPass(b);
		foreach (Nullable item in BoundsPass(bounds))
		{
			BoxCollider val = ob.AddComponent<BoxCollider>();
			Bounds value = item.Value;
			val.center = value.center;
			value = item.Value;
			val.size = value.size;
		}
	}
}
