using System;using UnityEngine;public class TeleportMoveAction : AMoveAction
{
	private ABlock m_TargetBlock;

	protected override float m_Duration 	{
		get
		{
			//IL_0006: Expected F4, but got I4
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
	}
}
