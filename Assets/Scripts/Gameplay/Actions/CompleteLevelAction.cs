public class CompleteLevelAction : AAction
{
	private Ball m_Ball;

	private EndBlock m_EndBlock;

	protected override float m_Duration => 0.2f;

	public CompleteLevelAction(EndBlock block, Ball ball)
	{
		m_Ball = ball;
		m_EndBlock = block;
	}

	public override void HandleStart()
	{
		if (GolfManager.Instance != null && GolfManager.Instance.Game != null && GolfManager.Instance.Game.LevelMgr != null)
		{
			GolfManager.Instance.Game.LevelMgr.SetCurrentLevelCompleted();
		}
		if (m_Ball != null)
		{
			m_Ball.SetOutOfBounds(set: true);
		}
		GolfManager.PlaySFX(ESFXType.EndEnter);
		if (m_EndBlock != null)
		{
			m_EndBlock.HideFlag();
			m_EndBlock.PlayConfetti();
		}
		if (GolfManager.Instance != null && GolfManager.Instance.Vibrations != null)
		{
			GolfManager.Instance.Vibrations.HeavyImpact();
		}
	}
}
