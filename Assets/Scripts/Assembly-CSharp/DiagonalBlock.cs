using System;using LSTools;public class DiagonalBlock : ABlock
{
	protected override void HandleExit(Ball ball)
	{
		if (ball.Air <= 0)
		{
			EDirection reflectedDirection = GetReflectedDirection(ball.Direction);
			bool flag = ball.Direction == reflectedDirection;
			ball.Direction = reflectedDirection;
			if (!flag)
			{
				BallWallbounceAnimAction action = new BallWallbounceAnimAction(ball, EDirection.None);
				ball.AddAction(action);
			}
		}
		base.HandleExit(ball);
	}

	public override bool CheckElevationDifference(ABlock block, EDirection direction)
	{
		if (!base.CheckElevationDifference(block, direction))
		{
			return false;
		}
		if (block.Data.Direction == Data.Direction || ((int)block.Data.Direction - 1 == (int)Data.Direction && block.IsSloped))
		{
			return CheckAllowedDirection(direction);
		}
		return true;
	}

	private bool CheckAllowedDirection(EDirection ballDirection)
	{
		switch (Data.Direction)
		{
		case EDirection.NW:
			return ballDirection == EDirection.NW || ballDirection == EDirection.NE;
		case EDirection.NE:
			return ballDirection == EDirection.NE || ballDirection == EDirection.SE;
		case EDirection.SE:
			return ballDirection == EDirection.SE || ballDirection == EDirection.SW;
		case EDirection.SW:
			return ballDirection == EDirection.NW || ballDirection == EDirection.SW;
		}
		return false;
	}

	private EDirection GetReflectedDirection(EDirection ballDirection)
	{
		switch (Data.Direction)
		{
		case EDirection.NW:
			if (ballDirection == EDirection.NW)
			{
				return EDirection.SW;
			}
			if (ballDirection == EDirection.NE)
			{
				return EDirection.SE;
			}
			break;
		case EDirection.NE:
			if (ballDirection == EDirection.NE)
			{
				return EDirection.NW;
			}
			if (ballDirection == EDirection.SE)
			{
				return EDirection.SW;
			}
			break;
		case EDirection.SE:
			if (ballDirection == EDirection.SE)
			{
				return EDirection.NE;
			}
			if (ballDirection == EDirection.SW)
			{
				return EDirection.NW;
			}
			break;
		case EDirection.SW:
			if (ballDirection == EDirection.NW)
			{
				return EDirection.NE;
			}
			if (ballDirection == EDirection.SW)
			{
				return EDirection.SE;
			}
			break;
		}
		return ballDirection;
	}
}
