using System;

[Serializable]
public class TileData<T>
{
	public T[] data;

	public int xSize;

	public int ySize;

	public int zSize;

	public int xzSize => xSize * zSize;

	public T this[int x, int y, int z]
	{
		get
		{
			return data[xSize * zSize * y + xSize * z + x];
		}
		set
		{
			data[xSize * zSize * y + xSize * z + x] = value;
		}
	}

	public TileData(int xSize, int ySize, int zSize)
	{
		this.xSize = xSize;
		this.ySize = ySize;
		this.zSize = zSize;
		data = new T[xSize * ySize * zSize];
	}
}
