using System;using UnityEngine;public class PortalExitMoveAction : ExitMoveAction
{
	private const float RATIO_MOD = 1.2f;

	private const float BOUNCE_HEIGHT = 0.3f;

	public PortalExitMoveAction(ABlock block, Ball ball)
		: base(null, null)
	{
	}

	protected override float GetElevationRatio(float value)
	{
		return 0f;
	}

	public override void HandleFinished()
	{
	}
}
