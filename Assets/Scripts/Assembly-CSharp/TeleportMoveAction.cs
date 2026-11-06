public class TeleportMoveAction : AMoveAction
{
	private ABlock m_TargetBlock;

	protected override float m_Duration => 0f;

	public TeleportMoveAction(ABlock startBlock, ABlock targetBlock, Ball ball)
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
