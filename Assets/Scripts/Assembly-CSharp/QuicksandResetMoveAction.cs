public class QuicksandResetMoveAction : AResetMoveAction
{
	private QuicksandBlock m_QuicksandBlock;

	protected override float m_HeightDiff => 0f;

	protected override float m_RollDuration => 0f;

	public QuicksandResetMoveAction(ABlock block, Ball ball)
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
