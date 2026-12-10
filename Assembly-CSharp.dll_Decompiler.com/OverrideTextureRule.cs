using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class OverrideTextureRule
{
	public string label;

	public Adjacencies adjacencies;

	public bool rotate;

	public Vector2Int tilePos;

	public bool randomize;

	public List<Vector2Int> randomTilesPos = new List<Vector2Int>();
}
