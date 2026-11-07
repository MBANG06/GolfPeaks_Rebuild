using System;using LSTools;public class DiagonalBlock : ABlock
{
	protected override void HandleExit(Ball ball)
	{
	}

	public override bool CheckElevationDifference(ABlock block, EDirection direction)
	{
		return false;
	}

	private bool CheckAllowedDirection(EDirection ballDirection)
	{
		return false;
	}

	private EDirection GetReflectedDirection(EDirection ballDirection)
	{
		return EDirection.NW;
	}
}
