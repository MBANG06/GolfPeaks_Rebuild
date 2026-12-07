using System;
using UnityEngine;

public class TeleportMoveAction : AMoveAction
{
	private ABlock m_TargetBlock;

	protected override float m_Duration
	{
		get
		{
			return 0f;
		}
	}

	public TeleportMoveAction(ABlock startBlock, ABlock targetBlock, Ball ball)
		: base(startBlock, ball)
	{
		m_TargetBlock = targetBlock;
	}

	public override void HandleStart()
	{
		base.HandleStart();
		m_Ball.SetOutOfBounds(set: true);
		m_Ball.UnparentCurrentTrail();
	}

	public override void HandleFinished()
	{
		m_Ball.CurrentVisualBlock = m_TargetBlock;
		m_Ball.SetVisualPosition(m_TargetBlock.GetBallRootMidPosition(), 0f);
		m_Ball.SetOutOfBounds(set: false);
		m_Ball.CreateNewTrail();
	}
}
