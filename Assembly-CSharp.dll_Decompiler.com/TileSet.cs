using System.Collections.Generic;
using UnityEngine;

public class TileSet : ScriptableObject
{
	[SerializeReference]
	public List<TileType> tileTypes;
}
