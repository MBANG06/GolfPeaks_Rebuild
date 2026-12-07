using LSTools;
using System;using System.Runtime.CompilerServices;using UnityEngine;
public class Level
{
	public ABlock[,] Blocks;

	public StartBlock Start;

	public EndBlock End;

	public Ball Ball;

	public int XSize 	=> Blocks.GetLength(0);
	public int YSize 	=> Blocks.GetLength(1);
	public LevelData Data { get; private set; }

	public bool IsCompleted { get; private set; }

	public void Initialize(LevelData data)
	{
		Data = data;
	}

	public void Reset()
	{
		IsCompleted = false;
		if (Blocks == null)
		{
			return;
		}
		for (int y = 0; y < YSize; y++)
		{
			for (int x = 0; x < XSize; x++)
			{
				ABlock block = Blocks[x, y];
				if (block != null)
				{
					block.Reset();
				}
			}
		}
	}

	public void SetCompleted(bool set)
	{
		IsCompleted = set;
	}

	public void SetBlock(ABlock block, int x, int y)
	{
		Blocks[x, y] = block;
		if (Start == null)
		{
			StartBlock startBlock = block as StartBlock;
			if (startBlock != null)
			{
				Start = startBlock;
			}
		}
		if (End == null)
		{
			EndBlock endBlock = block as EndBlock;
			if (endBlock != null)
			{
				End = endBlock;
			}
		}
	}

	public void SetBall(Ball ball)
	{
		if (Start != null && ball != null)
		{
			Ball = ball;
			ball.Initialize(Start);
		}
	}

	public bool ValidateBlockCoords(int x, int y)
	{
		return x >= 0 && x < XSize && y >= 0 && y < YSize;
	}

	public static APair<int, int> GetOffsetInDirection(ABlock current, EDirection dir)
	{
		switch (dir)
		{
		case EDirection.NW:
			return new APair<int, int>(-1, 0);
		case EDirection.NE:
			return new APair<int, int>(0, -1);
		case EDirection.SE:
			return new APair<int, int>(1, 0);
		case EDirection.SW:
			return new APair<int, int>(0, 1);
		default:
			return new APair<int, int>(0, 0);
		}
	}

	public ABlock GetBlockInDirection(ABlock current, EDirection dir)
	{
		if (current == null || Blocks == null || XSize < 1 || YSize < 1)
		{
			return null;
		}
		APair<int, int> offsetInDirection = GetOffsetInDirection(current, dir);
		int x = Mathf.Clamp(current.X + offsetInDirection.First, 0, XSize - 1);
		int y = Mathf.Clamp(current.Y + offsetInDirection.Second, 0, YSize - 1);
		return Blocks[x, y];
	}
}
