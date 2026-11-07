using UnityEngine;
using System;
public class EndMoveAction : EnterMoveAction
{
	private const float BALL_SINK_DEPTH = 0.2f;

	public EndMoveAction(ABlock block, Ball ball)
		: base(null, null)
	{
	}

	protected override float GetElevationRatio(float value)
	{
		return 0f;
	}

	protected override Vector3 GetLerpedPosition(float ratio)
	{
		return default;
	}
}
