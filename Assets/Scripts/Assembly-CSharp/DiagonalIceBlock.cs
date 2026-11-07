using UnityEngine;
using LSTools;
public class DiagonalIceBlock : DiagonalBlock
{
	[SerializeField]
	private SpriteScroller m_IcePatternScroller;

	protected override void HandleInitialization()
	{
		if (m_IcePatternScroller != null)
		{
			m_IcePatternScroller.Initialize(this);
		}
	}

	protected override void HandleEnter(Ball ball)
	{
		if (IceBlock.ShouldSlide(ball))
		{
			int num = ball.Roll + 1;
			ball.Roll = num;
		}
		base.HandleEnter(ball);
	}
}
