using UnityEngine;
using System;
namespace LSTools
{
	public static class GridTools
	{
		public static Vector3 GetLocalPosition(int x, int y, Vector2 size, float cellSize)
		{
			return GetLocalPosition(x, y, size, new Vector2(cellSize, cellSize), Vector2.zero);
		}

		public static Vector3 GetLocalPosition(int x, int y, Vector2 size, float cellSize, float cellOffset)
		{
			return GetLocalPosition(x, y, size, new Vector2(cellSize, cellSize), new Vector2(cellOffset, cellOffset));
		}

		public static Vector3 GetLocalPosition(int x, int y, Vector2 size, Vector2 cellSize)
		{
			return GetLocalPosition(x, y, size, cellSize, Vector2.zero);
		}

		public static Vector3 GetLocalPosition(int x, int y, Vector2 size, Vector2 cellSize, Vector2 cellOffset)
		{
			float num = size.x - cellSize.x;
			float num2 = size.y - cellSize.y;
			return new Vector3(cellSize.x * (float)x + cellOffset.x * (float)(x + 1) - num * 0.5f, num2 * 0.5f - (cellSize.y * (float)y + cellOffset.y * (float)(y + 1)), 0f);
		}

		public static Vector2 GetGridSize(int xCount, int yCount, float cellSize, float cellOffset)
		{
			return new Vector2((float)xCount * cellSize + (float)(xCount + 1) * cellOffset, (float)yCount * cellSize + (float)(yCount + 1) * cellOffset);
		}

		public static Vector2 GetGridSize(int xCount, int yCount, Vector2 cellSize, Vector2 cellOffset)
		{
			return new Vector2((float)xCount * cellSize.x + (float)(xCount + 1) * cellOffset.x, (float)yCount * cellSize.y + (float)(yCount + 1) * cellOffset.y);
		}
	}
}
