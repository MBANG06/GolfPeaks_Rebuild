using UnityEngine;

public class IceBlock : ABlock
{
	[SerializeField]
	private SpriteScroller m_IcePatternScroller;

	protected override void HandleInitialization()
	{
	}

	protected override void HandleEnter(Ball ball)
	{
	}

	protected virtual void HandleIceSlide(Ball ball)
	{
	}

	public static bool ShouldSlide(Ball ball)
	{
		return false;
	}
}
