using System;using UnityEngine;public class HoleResetMoveAction : AResetMoveAction
{
	private HoleBlock m_HoleBlock;

	public HoleResetMoveAction(ABlock block, Ball ball)
		: base(null, null)
	{
	}

	public override void HandleStart()
	{
		base.HandleStart();
		m_HoleBlock.PlayHoleParticles();
		GolfManager.PlaySFX(ESFXType.BallFallAbyss);
	}

	public override void HandleFinished()
	{
		m_Ball.SetOutOfBounds(set: true);
	}
}
