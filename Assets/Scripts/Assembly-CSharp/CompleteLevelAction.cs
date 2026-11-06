public class CompleteLevelAction : AAction
{
	private Ball m_Ball;

	private EndBlock m_EndBlock;

	protected override float m_Duration => 0f;

	public CompleteLevelAction(EndBlock block, Ball ball)
	{
	}

	public override void HandleStart()
	{
	}
}
