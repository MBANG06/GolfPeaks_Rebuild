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
		bool isReduceMotionOn = GolfManager.Instance != null && GolfManager.Instance.Options != null && GolfManager.Instance.Options.IsReduceMotionOn;
		if (m_ConveyorScroller != null)
		{
			m_ConveyorScroller.gameObject.SetActive(!isReduceMotionOn);
			if (!isReduceMotionOn)
			{
				m_ConveyorScroller.Initialize(this);
			}
		}
		if (m_ReducedMotionRenderer != null)
		{
			m_ReducedMotionRenderer.gameObject.SetActive(isReduceMotionOn);
		}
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
