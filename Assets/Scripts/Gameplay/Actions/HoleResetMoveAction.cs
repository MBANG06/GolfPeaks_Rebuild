using System;using UnityEngine;public class HoleResetMoveAction : AResetMoveAction
{
	private HoleBlock m_HoleBlock;

	public HoleResetMoveAction(ABlock block, Ball ball)
		: base(block, ball)
	{
		m_HoleBlock = block as HoleBlock;
		m_ToRoot = block.GetBallRootCornerPosition(ball.Direction);
		m_ToRoot.y -= m_HeightDiff;
	}

	public override void HandleStart()
	{
		base.HandleStart();
		if (m_HoleBlock != null)
		{
			m_HoleBlock.PlayHoleParticles();
		}
		GolfManager.PlaySFX(ESFXType.BallFallAbyss);
	}

	public override void HandleFinished()
	{
		m_Ball.SetOutOfBounds(set: true);
	}
}
