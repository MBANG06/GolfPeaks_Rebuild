public class SetBallShadowVisibilityActon : AAction
{
	private bool m_TargetVisibility;

	private Ball m_Ball;

	protected override float m_Duration => 0f;

	public SetBallShadowVisibilityActon(Ball ball, bool set)
	{
	}

	public override void HandleFinished()
	{
	}
}
