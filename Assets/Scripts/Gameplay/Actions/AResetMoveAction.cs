using UnityEngine;
using System;

public abstract class AResetMoveAction : AMoveAction
{
	protected ABlock m_ResetBlock;

	protected int m_CurrentAir;

	protected bool m_CurrentIsLanding;

	protected virtual float m_HeightDiff => 8f;

	protected virtual float m_RollDuration => 0.3f;

	protected virtual float m_RollPause => 0.2f;

	protected override float m_Duration => m_RollDuration + m_RollPause;

	public AResetMoveAction(ABlock block, Ball ball)
		: base(block, ball)
	{
		m_ToRoot = block.GetBallRootMidPosition();
		m_ToRoot.y -= m_HeightDiff;
		m_StartAir = ball.InAir;
		m_ElevationRange = new Vector2(StartAirOrHigher ? 1f : 0f, 0f);
		m_ResetBlock = ball.StartMoveBlock;
		m_CurrentAir = ball.Air;
		m_CurrentIsLanding = ball.Air < 1 && ball.InAir;
	}

	public override void HandleStart()
	{
		base.HandleStart();
		if (m_Ball != null && m_Block != null)
		{
			m_Ball.SetCurrentTerrainType(m_Block.TerrainType, m_CurrentAir, m_CurrentIsLanding);
		}
	}

	public override void HandleUpdate()
	{
		if (m_Timer < m_RollDuration)
		{
			UpdateBallPosition(m_Timer / m_RollDuration);
		}
	}

	public override void HandleFinished()
	{
		if (m_Ball != null)
		{
			if (m_ResetBlock != null)
			{
				m_Ball.SetVisualPosition(m_ResetBlock.GetBallRootMidPosition(), 0f);
			}
			m_Ball.SetShadowVisibility(true);
		}
	}

	protected override Vector3 GetLerpedPosition(float ratio)
	{
		float t = Mathf.Clamp01(ratio);
		return new Vector3(
			m_FromRoot.x + t * (m_ToRoot.x - m_FromRoot.x),
			EasingHelper.EaseInSine(m_FromRoot.y, m_ToRoot.y, ratio),
			m_FromRoot.z + t * (m_ToRoot.z - m_FromRoot.z));
	}
}
