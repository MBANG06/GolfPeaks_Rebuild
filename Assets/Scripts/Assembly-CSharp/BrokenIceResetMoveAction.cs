public class BrokenIceResetMoveAction : AResetMoveAction
{
	private BrokenIceBlock m_BrokenIceBlock;

	protected override float m_HeightDiff => 0f;

	protected override float m_RollDuration => 0f;

	public BrokenIceResetMoveAction(ABlock block, Ball ball)
		: base(null, null)
	{
	}

	public override void HandleStart()
	{
	}

	public override void HandleFinished()
	{
	}
}
