public class PortalMoveAction : TeleportMoveAction
{
	private PortalBlock m_StartBlock;

	private PortalBlock m_ExitBlock;

	protected override float m_Duration => 0f;

	public PortalMoveAction(PortalBlock start, PortalBlock exit, Ball ball)
		: base(null, null, null)
	{
	}

	public override void HandleStart()
	{
	}

	public override void HandleFinished()
	{
	}
}
