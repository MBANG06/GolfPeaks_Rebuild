using UnityEngine;
using System;using LSTools;
public class EnterMoveAction : AMoveAction
{
	public bool m_SlowDownMovement;

	protected bool m_FallDownMovement;

	protected int m_FallDownElevationDiff;

	protected int m_CurrentAir;

	protected bool m_CurrentIsLanding;

	protected override float m_Duration
	{
		get
		{
			if (m_SlowDownMovement)
			{
				return 0.45f;
			}
			if (m_FallDownMovement)
			{
				return (float)m_FallDownElevationDiff * 0.03f + 0.15f;
			}
			return 0.15f;
		}
	}

	public EnterMoveAction(ABlock block, Ball ball)
		: base(block, ball)
	{
		m_FromRoot = block.GetBallRootCornerPosition(DirectionHelper.GetReverseDirection(ball.Direction));
		m_ToRoot = block.GetBallRootMidPosition();
		m_StartAir = ball.InAir;
		if (ball.PrevLogicBlock != null)
		{
			int elevation = ball.PrevLogicBlock.Data.Elevation;
			if (elevation > block.Data.Elevation
				&& (!ball.PrevLogicBlock.IsSloped || ball.PrevLogicBlock.Data.Direction != block.Data.Direction)
				&& ball.Air == 0)
			{
				m_FallDownMovement = true;
				m_FallDownElevationDiff = elevation - block.Data.Elevation;
			}
		}
		m_SlowDownMovement = (!m_Block.IsSloped || m_Block.Data.Direction == m_Ball.Direction)
			&& (!(m_Block is IceBlock) || m_Ball.JustBouncedOffWall)
			&& !(m_Block is ConveyorBlock)
			&& m_Ball.Air == 0
			&& m_Ball.Roll == 0;
		m_CurrentAir = m_Ball.Air;
		m_CurrentIsLanding = m_StartAir && m_CurrentAir < 1;
	}

	public override void HandleStart()
	{
		m_Ball.SetCurrentTerrainType(m_Block.TerrainType, m_CurrentAir, m_CurrentIsLanding);
		base.HandleStart();
		if (m_FallDownMovement)
		{
			m_FromRoot = m_Ball.Transform.position;
		}
	}

	protected override void UpdateBallPosition(float posRatio)
	{
		float posRatio2 = posRatio;
		if (m_SlowDownMovement)
		{
			posRatio2 = EasingHelper.EaseOutCubic(0f, 1f, posRatio);
		}
		base.UpdateBallPosition(posRatio2);
	}

	protected override Vector3 GetLerpedPosition(float ratio)
	{
		float t = Mathf.Clamp01(ratio);
		float y;
		if (m_FallDownMovement)
		{
			if (m_Block.IsSloped || m_Block.IsHole)
			{
				y = EasingHelper.EaseInCirc(m_FromRoot.y, m_ToRoot.y, ratio);
			}
			else
			{
				y = EasingHelper.EaseOutBounce(m_FromRoot.y, m_ToRoot.y, ratio);
			}
		}
		else
		{
			y = Mathf.Lerp(m_FromRoot.y, m_ToRoot.y, t);
		}
		return new Vector3(
			Mathf.Lerp(m_FromRoot.x, m_ToRoot.x, t),
			y,
			Mathf.Lerp(m_FromRoot.z, m_ToRoot.z, t));
	}
}
