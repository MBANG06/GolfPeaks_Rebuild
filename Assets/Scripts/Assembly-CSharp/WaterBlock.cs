using UnityEngine;

public class WaterBlock : ABlock
{
	[SerializeField]
	private SpriteScroller m_WaterSpriteScroller;

	[SerializeField]
	private ParticleSystem m_RippleParticles;

	public override bool CanBeSafe => false;

	public override bool AvoidBounceWhenLanding => false;

	protected override void HandleInitialization()
	{
	}

	protected override void HandleEnter(Ball ball)
	{
	}

	protected override void HandleReset()
	{
	}

	public void PlayRippleParticles()
	{
	}
}
