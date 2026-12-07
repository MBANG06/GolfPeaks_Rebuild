using UnityEngine;

public static class DirectionHelper
{
	public static EDirection GetReverseDirection(EDirection dir)
	{
		return dir switch
		{
			EDirection.NE => EDirection.SW, 
			EDirection.SE => EDirection.NW, 
			EDirection.SW => EDirection.NE, 
			_ => EDirection.SE
		};
	}

	public static EDirection GetDirectionFromVector(Vector2 v)
	{
		if (v.x > 0f)
		{
			if (v.y > 0f)
			{
				return EDirection.NE;
			}
			return EDirection.SE;
		}
		if (v.y > 0f)
		{
			return EDirection.NW;
		}
		return EDirection.SW;
	}

	public static EDirection GetRotatedDirection(EDirection dir, EDirection mod)
	{
		return (EDirection)(((int)dir + (int)mod) % 4);
	}
}
