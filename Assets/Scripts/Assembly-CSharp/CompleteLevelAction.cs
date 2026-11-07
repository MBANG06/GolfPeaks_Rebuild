using UnityEngine;public class CompleteLevelAction : AAction
{
	private Ball m_Ball;

	private EndBlock m_EndBlock;

	protected override float m_Duration => 0f;

	public CompleteLevelAction(EndBlock block, Ball ball)
	{
		m_Ball = ball;
		m_EndBlock = block;
	}

	public override void HandleStart()
	{
	}
}
