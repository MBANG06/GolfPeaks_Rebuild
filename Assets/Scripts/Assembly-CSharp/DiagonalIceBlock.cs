using UnityEngine;

public class DiagonalIceBlock : DiagonalBlock
{
	[SerializeField]
	private SpriteScroller m_IcePatternScroller;

	protected override void HandleInitialization()
	{
	}

	protected override void HandleEnter(Ball ball)
	{
	}
}
