using System;

[Serializable]
public class Rule
{
	public string label;

	public Adjacencies adjacencies;

	public bool rotate;

	public TileChunkData tileChunkData;
}
