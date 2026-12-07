using UnityEngine;

public class WaterBlock : ABlock
{
	[SerializeField]
	private SpriteScroller m_WaterSpriteScroller;

	[SerializeField]
	private ParticleSystem m_RippleParticles;

	public override bool CanBeSafe 	{
		get
		{
			return false;
		}
	}

	public override bool AvoidBounceWhenLanding 	{
		get
		{
			return true;
		}
	}

	protected override void HandleInitialization()
	{
		if (m_WaterSpriteScroller != null)
		{
			m_WaterSpriteScroller.Initialize(this);
		}
	}

	protected override void HandleEnter(Ball ball)
	{
		if (ball.InAir && ball.Air > 0)
		{
			base.HandleEnter(ball);
			return;
		}
		ball.AbsorbMove();
		ball.CurrentLogicBlock = ball.LastSafeBlock;
		ball.AddAction(new WaterResetMoveAction(this, ball));
		ball.AddAction(new BallBlinkAction(ball));
	}

	protected override void HandleReset()
	{
		base.HandleReset();
		if (m_RippleParticles != null && m_RippleParticles.isPlaying)
		{
			m_RippleParticles.Stop();
			m_RippleParticles.Clear();
		}
		GolfManager.StopSFX(ESFXType.WaterSplash);
	}

	public void PlayRippleParticles()
	{
		if (m_RippleParticles != null)
		{
			m_RippleParticles.Play();
		}
	}
}
