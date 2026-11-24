public class SetBallShadowVisibilityActon : AAction
{
	private bool m_TargetVisibility;

	private Ball m_Ball;

	protected override float m_Duration
	{
		get
		{
			return 0f;
		}
	}

	public SetBallShadowVisibilityActon(Ball ball, bool set)
	{
		m_Ball = ball;
		m_TargetVisibility = set;
	}

	public override void HandleFinished()
	{
		m_Ball.SetShadowVisibility(m_TargetVisibility);
	}
}
