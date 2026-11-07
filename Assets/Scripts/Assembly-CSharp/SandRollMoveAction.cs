using System;using UnityEngine;public class SandRollMoveAction : AMoveAction
{
	private const float SAND_BALL_OFFSET = 0.15f;

	protected override float m_Duration => 0f;

	public SandRollMoveAction(ABlock block, Ball ball)
		: base(block, ball)
	{
		Vector3 ballRootCornerPosition = block.GetBallRootCornerPosition(ball.Direction);
		Vector3 toRoot = default;
		m_ToRoot = toRoot;
	}

	public override void HandleStart()
	{
	}

	public override void HandleUpdate()
	{
	}

	public override void HandleFinished()
	{
	}
}
