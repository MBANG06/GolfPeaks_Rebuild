using UnityEngine;
using System;using LSTools;
public class IceBlock : ABlock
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
	}

	protected virtual void HandleIceSlide(Ball ball)
	{
		if (ShouldSlide(ball))
		{
			int num = ball.Roll + 1;
			ball.Roll = num;
		}
	}

	public static bool ShouldSlide(Ball ball)
	{
		return false;
	}
}
