using System;using UnityEngine;public class SmallBounceMoveAction : AMoveAction
{
	private const float BOUNCE_HEIGHT = 0.3f;

	protected override float m_Duration => 0f;

	public SmallBounceMoveAction(ABlock block, Ball ball)
		: base(null, null)
	{
	}

	public override void HandleUpdate()
	{
	}

	public override void HandleFinished()
	{
	}
}
