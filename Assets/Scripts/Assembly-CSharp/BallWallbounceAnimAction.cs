public class BallWallbounceAnimAction : AAction
{
	private Ball m_Ball;

	private EDirection m_Direction;

	protected override float m_Duration => 0f;

	public BallWallbounceAnimAction(Ball ball, EDirection dir)
	{
	}

	public override void HandleStart()
	{
	}
}
