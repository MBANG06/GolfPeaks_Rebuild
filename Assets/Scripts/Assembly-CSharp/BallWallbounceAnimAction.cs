public class BallWallbounceAnimAction : AAction
{
	private Ball m_Ball;

	private EDirection m_Direction;

	protected override float m_Duration
	{
		get
		{
			return 0f;
		}
	}

	public BallWallbounceAnimAction(Ball ball, EDirection dir)
	{
		m_Ball = ball;
		m_Direction = dir;
	}

	public override void HandleStart()
	{
		GolfManager.PlaySFX(ESFXType.BallWallBounce);
		m_Ball.PlayWallBounceAnim(m_Direction);
	}
}
