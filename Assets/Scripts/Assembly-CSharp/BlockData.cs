using System;public struct BlockData
{
	public int X;

	public int Y;

	public int Type;

	public int Elevation;

	public EDirection Direction;

	public int Additional;

	private const int ELEVATION_DEFAULT = 0;

	private const int ADDITIONAL_DEFAULT = 0;

	public BlockData(int x, int y, int type, int elevation, EDirection direction, int additional = 0)
	{
		X = x;
		Y = y;
		Type = type;
		Elevation = elevation;
		Direction = direction;
		Additional = additional;
	}

	public BlockData(int x, int y, string[] data)
	{
		X = 0;
		Y = 0;
		Type = 0;
		Elevation = 0;
		Direction = EDirection.NW;
		Additional = 0;
	}
}
