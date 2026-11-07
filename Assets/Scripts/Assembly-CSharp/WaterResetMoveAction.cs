using System;using System.Runtime.CompilerServices;public class WaterResetMoveAction : AResetMoveAction
{
	private WaterBlock m_WaterBlock;

	private const float PARTICLE_DELAY = 0f;

	private bool m_BallSubmerged;

	protected override float m_HeightDiff 	{
		get
		{
			return 1f;
		}
	}

	protected override float m_RollDuration => 0f;

	public WaterResetMoveAction(ABlock block, Ball ball)
		: base(null, null)
	{
	}

	public override void HandleStart()
	{
		base.HandleStart();
		m_BallSubmerged = false;
		m_WaterBlock.PlayRippleParticles();
		GolfManager.PlaySFX(ESFXType.WaterSplash);
	}

	public override void HandleUpdate()
	{
	}

	public override void HandleFinished()
	{
		m_Ball.CreateNewTrail();
		m_Ball.SetOutOfBounds(set: false);
		Ball ball = m_Ball;
		ball.CurrentVisualBlock = m_ResetBlock;
		m_BallSubmerged = false;
		base.HandleFinished();
	}
}
