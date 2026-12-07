using System;
using System.Runtime.CompilerServices;using LSTools;using UnityEngine;
public class PortalBlock : ABlock
{
	[NonSerialized]
	private PortalBlock m_ConnectedPortal;

	private bool m_HasBallExited;

	protected override void HandleSecondInitialization()
	{
		FindConnectedPortal();
	}

	protected override void HandleEnter(Ball ball)
	{
		if (m_ConnectedPortal != null && ball.Air < 1 && (ball.InAir || ball.Roll < 1))
		{
			EnterMoveAction enterMoveAction = new EnterMoveAction(this, ball);
			enterMoveAction.m_SlowDownMovement = false;
			enterMoveAction.m_ToRoot.y += -0.2f;
			ball.AddAction(enterMoveAction);
			ball.AddAction(new PortalMoveAction(this, m_ConnectedPortal, ball));
			ball.PrevLogicBlock = ball.CurrentLogicBlock;
			ball.CurrentLogicBlock = m_ConnectedPortal;
			if (ball.Roll != 0)
			{
				m_ConnectedPortal.m_HasBallExited = true;
				return;
			}
			ball.AddAction(new SmallBounceMoveAction(m_ConnectedPortal, ball));
			return;
		}
		base.HandleEnter(ball);
		if (ball.Air == 0)
		{
			ball.AddAction(new PlaySFXAction(ESFXType.BallRollover));
		}
	}

	protected override void HandleExit(Ball ball)
	{
		if (m_HasBallExited)
		{
			ball.AddAction(new PortalExitMoveAction(this, ball));
			m_HasBallExited = false;
		}
		else
		{
			base.HandleExit(ball);
		}
	}

	protected override void HandleReset()
	{
		base.HandleReset();
		m_HasBallExited = false;
	}

	private void FindConnectedPortal()
	{
		Level currentLevel = (GolfManager.Instance != null && GolfManager.Instance.Game != null && GolfManager.Instance.Game.LevelMgr != null) ? GolfManager.Instance.Game.LevelMgr.CurrentLevel : null;
		if (currentLevel == null || currentLevel.Blocks == null)
		{
			return;
		}
		for (int y = 0; y < currentLevel.YSize; y++)
		{
			for (int x = 0; x < currentLevel.XSize; x++)
			{
				PortalBlock portalBlock = currentLevel.Blocks[x, y] as PortalBlock;
				if (portalBlock != null && portalBlock != this && portalBlock.Data.Additional == Data.Additional)
				{
					m_ConnectedPortal = portalBlock;
					return;
				}
			}
		}
		Debug.LogErrorFormat("[PortalBlock] No connected portal found for block <{0},{1}>!", Data.X, Data.Y);
	}

	private void SetHasBallExited()
	{
		m_HasBallExited = true;
	}
}
