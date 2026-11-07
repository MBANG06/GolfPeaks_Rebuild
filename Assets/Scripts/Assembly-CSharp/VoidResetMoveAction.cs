using System;using UnityEngine;public class VoidResetMoveAction : AResetMoveAction
{
	private VoidBlock m_VoidBlock;

	public VoidResetMoveAction(ABlock block, Ball ball)
		: base(null, null)
	{
	}

	public override void HandleStart()
	{
		base.HandleStart();
		m_VoidBlock.PlayVoidParticles();
		GolfManager.PlaySFX(ESFXType.BallFallAbyss);
	}

	public override void HandleFinished()
	{
		m_Ball.SetOutOfBounds(set: true);
	}
}
