public class BallBlinkAction : AAction
{
	private float m_BlinkDuration= 0.9f;

	private int m_BlinkCount;

	private Ball m_Ball;

	protected override float m_Duration 	{
		get
		{
			return m_BlinkDuration;
		}
	}

	public BallBlinkAction(Ball ball)
	{
		m_Ball = ball;
	}

	public BallBlinkAction(Ball ball, float duration, int blinkCount)
	{
		m_Ball = ball;
		m_BlinkDuration = duration;
		m_BlinkCount = blinkCount;
	}

	public override void HandleUpdate()
	{
	}

	public override void HandleFinished()
	{
		m_Ball.SetOutOfBounds(set: false);
	}
}
