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
		X = x;
		Y = y;
		if (data.Length == 0)
		{
			Type = -1;
			Elevation = 0;
			Direction = (EDirection)0;
			Additional = 0;
			return;
		}
		Type = int.Parse(data[0]);
		Elevation = ((data.Length >= 2) ? int.Parse(data[1]) : 0);
		if (data.Length > 2)
		{
			Direction = (EDirection)Enum.Parse(typeof(EDirection), data[2]);
			Additional = ((data.Length >= 4) ? int.Parse(data[3]) : 0);
		}
		else
		{
			Direction = (EDirection)0;
			Additional = 0;
		}
	}
}
