using UnityEngine;public class QuicksandResetMoveAction : AResetMoveAction
{
	private QuicksandBlock m_QuicksandBlock;

	protected override float m_HeightDiff 	{
		get
		{
			return 1f;
		}
	}

	protected override float m_RollDuration => 0f;

	public QuicksandResetMoveAction(ABlock block, Ball ball)
		: base(null, null)
	{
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
