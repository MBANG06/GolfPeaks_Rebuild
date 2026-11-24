using UnityEngine;
using System;
using LSTools;

public abstract class AMoveAction : ABlockAction
{
	protected Ball m_Ball;

	protected Vector3 m_FromRoot;

	public Vector3 m_ToRoot;

	protected Vector2 m_ElevationRange;

	protected bool m_StartAir;

	protected bool m_StartHigherElevation;

	protected bool m_EndAir;

	protected static readonly Vector3 OOB_VECTOR;

	protected override float m_Duration => 0.15f;

	protected bool StartAirOrHigher => m_StartAir || m_StartHigherElevation;

	static AMoveAction()
	{
		OOB_VECTOR = new Vector3(10000f, 10000f, 10000f);
	}

	public AMoveAction(ABlock block, Ball ball)
		: base(block)
	{
		m_FromRoot = OOB_VECTOR;
		m_Ball = ball;
		ball.CurrentVisualBlock = block;
		m_EndAir = ball.Air > 0;
		float elevation = m_EndAir ? 1f : 0f;
		m_ElevationRange = new Vector2(ball.LastBaseMovementElevation, elevation);
		int visualElevation = block.GetVisualElevation();
		if (visualElevation > ball.HighestVisualElevation)
		{
			ball.HighestVisualElevation = visualElevation;
		}
		ball.LastBaseMovementElevation = elevation;
	}

	public override void HandleStart()
	{
		if ((m_FromRoot - OOB_VECTOR).sqrMagnitude < 1E-10f)
		{
			m_FromRoot = m_Ball.Transform.position;
		}
	}

	public override void HandleUpdate()
	{
		UpdateBallPosition(m_Ratio);
	}

	public override void HandleFinished()
	{
		m_Ball.SetVisualPosition(m_ToRoot, m_ElevationRange.y);
	}

	protected virtual void UpdateBallPosition(float posRatio)
	{
		m_Ball.SetVisualPosition(GetLerpedPosition(posRatio), GetElevationRatio(posRatio));
	}

	protected virtual Vector3 GetLerpedPosition(float ratio)
	{
		return Vector3.Lerp(m_FromRoot, m_ToRoot, ratio);
	}

	protected virtual float GetElevationRatio(float value)
	{
		if (!m_StartAir && !m_StartHigherElevation && m_EndAir)
		{
			return EasingHelper.EaseOutCubic(m_ElevationRange.x, m_ElevationRange.y, value);
		}
		if (m_EndAir || (!m_StartAir && !m_StartHigherElevation))
		{
			return m_ElevationRange.x + Mathf.Max(0f, value) * (m_ElevationRange.y - m_ElevationRange.x);
		}
		if (!m_Block.IsHole && !m_Block.AvoidBounceWhenLanding)
		{
			return EasingHelper.EaseOutBounce(m_ElevationRange.x, m_ElevationRange.y, value);
		}
		return EasingHelper.EaseInCubic(m_ElevationRange.x, m_ElevationRange.y, value);
	}
}
