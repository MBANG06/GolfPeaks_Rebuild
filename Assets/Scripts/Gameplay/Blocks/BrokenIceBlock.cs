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
		if (!ball.InAir || ball.Air > 0)
		{
			base.HandleIceSlide(ball);
			return;
		}
		ball.Air = 0;
		ball.Roll = 0;
		ball.AddAction(new BrokenIceResetMoveAction(this, ball));
	}

	protected override void HandleReset()
	{
		SetBrokenState(set: false);
	}

	public void SetBrokenState(bool set)
	{
		IsBroken = set;
		if (m_IceBreakRenderer != null)
		{
			m_IceBreakRenderer.sprite = (set ? m_OpenSprite : m_ClosedSprite);
		}
	}
}
