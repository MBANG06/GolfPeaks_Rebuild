using System;using UnityEngine;public class SandRollMoveAction : AMoveAction
{
	private const float SAND_BALL_OFFSET = 0.15f;

	protected override float m_Duration => 0.15f;

	public SandRollMoveAction(ABlock block, Ball ball)
		: base(block, ball)
	{
		m_ToRoot = block.GetBallRootCornerPosition(ball.Direction);
		m_ElevationRange = Vector2.zero;
	}

	public override void HandleStart()
	{
		base.HandleStart();
		m_ToRoot = m_FromRoot + (m_ToRoot - m_FromRoot) * SAND_BALL_OFFSET;
		m_ElevationRange = Vector2.zero;
	}

	public override void HandleUpdate()
	{
		UpdateBallPosition(Mathf.Sin(m_Ratio * Mathf.PI));
	}

	public override void HandleFinished()
	{
		m_Ball.SetVisualPosition(m_FromRoot, 0f);
	}
}
