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
		bool isReduceMotionOn = GolfManager.Instance.Options.IsReduceMotionOn;
		m_ConveyorScroller.gameObject.SetActive(!isReduceMotionOn);
		if (!isReduceMotionOn)
		{
			m_ConveyorScroller.Initialize(this);
		}
		m_ReducedMotionRenderer.gameObject.SetActive(isReduceMotionOn);
	}

	protected override void HandleEnter(Ball ball)
	{
		base.HandleEnter(ball);
		if (ball.Air == 0 && ball.Roll == 0)
		{
			ball.Roll = 1;
			ball.Direction = Data.Direction;
		}
	}
}
