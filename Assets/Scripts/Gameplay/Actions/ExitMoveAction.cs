using UnityEngine;public class ExitMoveAction : AMoveAction
{
	public ExitMoveAction(ABlock block, Ball ball)
		: base(block, ball)
	{
		m_ToRoot = block.GetBallRootCornerPosition(ball.Direction);
		m_StartHigherElevation = ball.InAir && ball.Air > 0;
	}
}
