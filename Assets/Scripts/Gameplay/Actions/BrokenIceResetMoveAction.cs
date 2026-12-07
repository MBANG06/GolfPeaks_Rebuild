using UnityEngine;public class BrokenIceResetMoveAction : AResetMoveAction
{
	private BrokenIceBlock m_BrokenIceBlock;

	protected override float m_HeightDiff 	{
		get
		{
			return 1f;
		}
	}

	protected override float m_RollDuration => 0.3f;

	public BrokenIceResetMoveAction(ABlock block, Ball ball)
		: base(block, ball)
	{
		m_FromRoot = block.GetBallRootMidPosition();
		m_ToRoot = block.GetBallRootMidPosition();
		m_ToRoot.y -= m_HeightDiff;
		m_ElevationRange = Vector2.zero;
		m_BrokenIceBlock = block as BrokenIceBlock;
	}

	public override void HandleStart()
	{
		base.HandleStart();
		if (m_BrokenIceBlock != null)
		{
			m_Ball.UnparentCurrentTrail();
			m_BrokenIceBlock.SetBrokenState(set: true);
		}
	}

	public override void HandleFinished()
	{
		m_Ball.SetOutOfBounds(set: true);
	}
}
