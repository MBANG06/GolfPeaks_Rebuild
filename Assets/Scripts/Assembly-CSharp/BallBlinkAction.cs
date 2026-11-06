public class BallBlinkAction : AAction
{
	private float m_BlinkDuration;

	private int m_BlinkCount;

	private Ball m_Ball;

	protected override float m_Duration => 0f;

	public BallBlinkAction(Ball ball)
	{
	}

	public BallBlinkAction(Ball ball, float duration, int blinkCount)
	{
	}

	public override void HandleUpdate()
	{
	}

	public override void HandleFinished()
	{
	}
}
