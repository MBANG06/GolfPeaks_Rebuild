using UnityEngine;
using System;using LSTools;
public abstract class AMoveAction : ABlockAction
{
	protected Ball m_Ball;

	protected Vector3 m_FromRoot;

	protected Vector3 m_ToRoot;

	protected Vector2 m_ElevationRange;

	protected bool m_StartAir;

	protected bool m_StartHigherElevation;

	protected bool m_EndAir;

	protected static readonly Vector3 OOB_VECTOR;

	protected override float m_Duration => 0f;

	protected bool StartAirOrHigher 	{
		get
		{
			if (~(m_StartAir ? 1u : 0u) == 0)
			{
				return true;
			}
			bool flag = !m_StartHigherElevation;
			return !flag;
		}
	}

	public AMoveAction(ABlock block, Ball ball)
		: base(null)
	{
	}

	public override void HandleStart()
	{
	}

	public override void HandleUpdate()
	{
	}

	public override void HandleFinished()
	{
	}

	protected virtual void UpdateBallPosition(float posRatio)
	{
	}

	protected virtual Vector3 GetLerpedPosition(float ratio)
	{
		return default;
	}

	protected virtual float GetElevationRatio(float value)
	{
		return 0f;
	}
}
