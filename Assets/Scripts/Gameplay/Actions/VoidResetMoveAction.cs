using System;using UnityEngine;public class VoidResetMoveAction : AResetMoveAction
{
	private VoidBlock m_VoidBlock;

	public VoidResetMoveAction(ABlock block, Ball ball)
		: base(block, ball)
	{
		m_VoidBlock = block as VoidBlock;
		m_ToRoot = block.GetBallRootCornerPosition(ball.Direction);
		m_ToRoot.y -= m_HeightDiff;
	}

	public override void HandleStart()
	{
		base.HandleStart();
		if (m_VoidBlock != null)
		{
			m_VoidBlock.PlayVoidParticles();
		}
		GolfManager.PlaySFX(ESFXType.BallFallAbyss);
	}

	public override void HandleFinished()
	{
		m_Ball.SetOutOfBounds(set: true);
	}
}
