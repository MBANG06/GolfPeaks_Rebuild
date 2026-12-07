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

	protected override float m_RollDuration => 0.2f;

	public WaterResetMoveAction(ABlock block, Ball ball)
		: base(block, ball)
	{
		m_WaterBlock = block as WaterBlock;
		m_ResetBlock = ball.LastSafeBlock;
	}

	public override void HandleStart()
	{
		base.HandleStart();
		m_BallSubmerged = false;
		if (m_WaterBlock != null)
		{
			m_WaterBlock.PlayRippleParticles();
		}
		GolfManager.PlaySFX(ESFXType.WaterSplash);
	}

	public override void HandleUpdate()
	{
		base.HandleUpdate();
		if (m_Timer > m_RollDuration && !m_BallSubmerged)
		{
			m_Ball.UnparentCurrentTrail();
			m_Ball.SetOutOfBounds(set: true);
			m_BallSubmerged = true;
		}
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
