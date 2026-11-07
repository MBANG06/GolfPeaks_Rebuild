using UnityEngine;
using System;using LSTools;
public class EnterMoveAction : AMoveAction
{
	protected bool m_SlowDownMovement;

	protected bool m_FallDownMovement;

	protected int m_FallDownElevationDiff;

	protected int m_CurrentAir;

	protected bool m_CurrentIsLanding;

	protected override float m_Duration => 0f;

	public EnterMoveAction(ABlock block, Ball ball)
		: base(null, null)
	{
	}

	public override void HandleStart()
	{
	}

	protected override void UpdateBallPosition(float posRatio)
	{
		bool flag = (byte)(~(m_SlowDownMovement ? 1u : 0u)) != 0;
		float posRatio2 = posRatio;
		if (!flag)
		{
			float num = EasingHelper.EaseOutCubic(0f, 1f, posRatio);
			posRatio2 = num;
		}
		base.UpdateBallPosition(posRatio2);
	}

	protected override Vector3 GetLerpedPosition(float ratio)
	{
		return default;
	}
}
