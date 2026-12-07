using System;
using UnityEngine;

namespace LSTools
{
	public static class LSVectorExt
	{
		public static Vector2Int NormalizeValues(this Vector2Int v)
		{
			return new Vector2Int(Math.Sign(v.x), Math.Sign(v.y));
		}

		public static Vector2Int SwapValues(this Vector2Int v)
		{
			return new Vector2Int(v.y, v.x);
		}
	}
}
