using UnityEngine;

public static class DirectionHelper
{
	public static EDirection GetReverseDirection(EDirection dir)
	{
		return EDirection.NW;
	}

	public static EDirection GetDirectionFromVector(Vector2 v)
	{
		object obj = default;
		object obj2 = default;
		if ((nint)obj > 0)
		{
			if ((nint)obj2 > 0)
			{
				return EDirection.NE;
			}
			return EDirection.SE;
		}
		if ((nint)obj2 > 0)
		{
			return EDirection.NW;
		}
		return EDirection.SW;
	}

	public static EDirection GetRotatedDirection(EDirection dir, EDirection mod)
	{
		return EDirection.NW;
	}
}
