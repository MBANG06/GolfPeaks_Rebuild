using UnityEngine;
using LSTools;
public class ConveyorBlock : ABlock
{
	[SerializeField]
	private SpriteScroller m_ConveyorScroller;

	[SerializeField]
	private MeshRenderer m_ReducedMotionRenderer;

	protected override void HandleInitialization()
	{
	}

	protected override void HandleEnter(Ball ball)
	{
	}
}
