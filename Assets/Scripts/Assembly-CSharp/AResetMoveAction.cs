using UnityEngine;
using System;using System.Runtime.CompilerServices;
public abstract class AResetMoveAction : AMoveAction
{
	protected ABlock m_ResetBlock;

	protected int m_CurrentAir;

	protected bool m_CurrentIsLanding;

	protected virtual float m_HeightDiff 	{
		get
		{
			return 8f;
		}
	}

	protected virtual float m_RollDuration => 0f;

	protected virtual float m_RollPause => 0f;

	protected override float m_Duration 	{
		get
		{
			float rollDuration = m_RollDuration;
			float rollPause = m_RollPause;
			object obj = default;
			return (float)obj + (float)obj;
		}
	}

	public AResetMoveAction(ABlock block, Ball ball)
		: base(null, null)
	{
	}

	public override void HandleUpdate()
	{
	}

	public override void HandleFinished()
	{
	}

	protected override Vector3 GetLerpedPosition(float ratio)
	{
		return default;
	}
}
