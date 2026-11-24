using UnityEngine;
using System;
public class EndMoveAction : EnterMoveAction
{
	private const float BALL_SINK_DEPTH = 0.2f;

	public EndMoveAction(ABlock block, Ball ball)
		: base(block, ball)
	{
		m_SlowDownMovement = false;
		m_ToRoot.y -= BALL_SINK_DEPTH;
	}

	protected override float GetElevationRatio(float value)
	{
		return EasingHelper.EaseInCubic(m_ElevationRange.x, m_ElevationRange.y, value);
	}

	protected override Vector3 GetLerpedPosition(float ratio)
	{
		Vector3 result = base.GetLerpedPosition(ratio);
		if (m_Ball.Air < 1)
		{
			result.y = EasingHelper.EaseInExpo(m_FromRoot.y, m_ToRoot.y, ratio);
		}
		return result;
	}
}
