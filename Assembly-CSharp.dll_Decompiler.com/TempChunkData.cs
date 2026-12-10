using System;
using System.Collections.Generic;
using UnityEngine;

public class TempChunkData
{
	public Material mat;

	public uint layerMask;

	public List<Mesh> meshes = new List<Mesh>();

	public List<int> rotations = new List<int>();

	public List<Vector3> worldPos = new List<Vector3>();

	public Nullable[,,] colliderBounds;

	public string tag;
}
