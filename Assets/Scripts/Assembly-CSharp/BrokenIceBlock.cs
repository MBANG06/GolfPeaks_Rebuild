using UnityEngine;

public class BrokenIceBlock : IceBlock
{
	[SerializeField]
	private SpriteRenderer m_IceBreakRenderer;

	[SerializeField]
	private Sprite m_ClosedSprite;

	[SerializeField]
	private Sprite m_OpenSprite;

	public bool IsBroken { get; private set; }

	public override bool AvoidBounceWhenLanding => false;

	protected override void HandleInitialization()
	{
	}

	protected override void HandleIceSlide(Ball ball)
	{
	}

	protected override void HandleReset()
	{
	}

	public void SetBrokenState(bool set)
	{
	}
}
