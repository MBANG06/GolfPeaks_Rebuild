public class VoidResetMoveAction : AResetMoveAction
{
	private VoidBlock m_VoidBlock;

	public VoidResetMoveAction(ABlock block, Ball ball)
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
