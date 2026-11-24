public class BallBlinkAction : AAction
{
	private float m_BlinkDuration = 0.9f;

	private int m_BlinkCount = 3;

	private Ball m_Ball;

	protected override float m_Duration
	{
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
		bool flag = m_Ratio * (float)m_BlinkCount * 2f % 2f > 1f;
		if (flag != m_Ball.IsOutOfBounds)
		{
			m_Ball.SetOutOfBounds(flag);
		}
	}

	public override void HandleFinished()
	{
		m_Ball.SetOutOfBounds(set: false);
	}
}
