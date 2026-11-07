using LSTools;
using System;using System.Runtime.CompilerServices;using UnityEngine;
public class Level
{
	public ABlock[,] Blocks;

	public StartBlock Start;

	public EndBlock End;

	public Ball Ball;

	public int XSize 	=> 0;
	public int YSize 	=> 0;
	public LevelData Data { get; private set; }

	public bool IsCompleted { get; private set; }

	public void Initialize(LevelData data)
	{
		Data = data;
	}

	public void Reset()
	{
	}

	public void SetCompleted(bool set)
	{
		IsCompleted = true;
	}

	public void SetBlock(ABlock block, int x, int y)
	{
	}

	public void SetBall(Ball ball)
	{
		if (Start != null)
		{
			Ball = ball;
			ball.Initialize(Start);
		}
	}

	public bool ValidateBlockCoords(int x, int y)
	{
		return false;
	}

	public static APair<int, int> GetOffsetInDirection(ABlock current, EDirection dir)
	{
		return default;
	}

	public ABlock GetBlockInDirection(ABlock current, EDirection dir)
	{
		return null;
	}
}
