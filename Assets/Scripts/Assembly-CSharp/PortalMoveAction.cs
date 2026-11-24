using UnityEngine;public class PortalMoveAction : TeleportMoveAction
{
	private PortalBlock m_StartBlock;

	private PortalBlock m_ExitBlock;

	protected override float m_Duration => 0.3f;

	public PortalMoveAction(PortalBlock start, PortalBlock exit, Ball ball)
		: base(start, exit, ball)
	{
		m_StartBlock = start;
		m_ExitBlock = exit;
	}

	public override void HandleStart()
	{
		base.HandleStart();
		if (m_StartBlock != null)
		{
			GolfManager.PlaySFX(ESFXType.PortalEnter);
		}
	}

	public override void HandleFinished()
	{
		if (m_ExitBlock != null)
		{
			GolfManager.PlaySFX(ESFXType.PortalExit);
		}
		base.HandleFinished();
	}
}
