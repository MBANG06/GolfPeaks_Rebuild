using System;using UnityEngine;public class PortalExitMoveAction : ExitMoveAction
{
	private const float RATIO_MOD = 1.2f;

	private const float BOUNCE_HEIGHT = 0.3f;

	public PortalExitMoveAction(ABlock block, Ball ball)
		: base(block, ball)
	{
		m_ElevationRange = Vector2.zero;
	}

	protected override float GetElevationRatio(float value)
	{
		float num = Mathf.Sin(m_Ratio * Mathf.PI);
		num = Mathf.Min(num, 1f);
		num *= BOUNCE_HEIGHT;
		if (num < 0f)
		{
			num = 0f;
		}
		return num;
	}

	public override void HandleFinished()
	{
		m_Ball.SetVisualPosition(m_ToRoot, 0f);
	}
}
