using UnityEngine;public class QuicksandResetMoveAction : AResetMoveAction
{
	private QuicksandBlock m_QuicksandBlock;

	protected override float m_HeightDiff 	{
		get
		{
			return 1f;
		}
	}

	protected override float m_RollDuration => 1.2f;

	public QuicksandResetMoveAction(ABlock block, Ball ball)
		: base(block, ball)
	{
		m_FromRoot = block.GetBallRootMidPosition();
		m_ToRoot = block.GetBallRootMidPosition();
		m_ToRoot.y -= m_HeightDiff;
		m_ElevationRange = Vector2.zero;
		m_QuicksandBlock = block as QuicksandBlock;
	}

	public override void HandleStart()
	{
		base.HandleStart();
		if (m_QuicksandBlock != null)
		{
			m_Ball.UnparentCurrentTrail();
			m_QuicksandBlock.PlaySwallowAnim();
		}
	}

	public override void HandleFinished()
	{
		m_Ball.SetOutOfBounds(set: true);
	}
}
