using UnityEngine;public class BrokenIceResetMoveAction : AResetMoveAction
{
	private BrokenIceBlock m_BrokenIceBlock;

	protected override float m_HeightDiff 	{
		get
		{
			return 1f;
		}
	}

	protected override float m_RollDuration => 0f;

	public BrokenIceResetMoveAction(ABlock block, Ball ball)
		: base(null, null)
	{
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
