using UnityEngine;
using LSTools;
public class BrokenIceBlock : IceBlock
{
	[SerializeField]
	private SpriteRenderer m_IceBreakRenderer;

	[SerializeField]
	private Sprite m_ClosedSprite;

	[SerializeField]
	private Sprite m_OpenSprite;

	public bool IsBroken { get; private set; }

	public override bool AvoidBounceWhenLanding 	{
		get
		{
			return true;
		}
	}

	protected override void HandleInitialization()
	{
		base.HandleInitialization();
		SetBrokenState(set: false);
	}

	protected override void HandleIceSlide(Ball ball)
	{
	}

	protected override void HandleReset()
	{
		SetBrokenState(set: false);
	}

	public void SetBrokenState(bool set)
	{
	}
}
