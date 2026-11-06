using UnityEngine;

public abstract class AResetMoveAction : AMoveAction
{
	protected ABlock m_ResetBlock;

	protected int m_CurrentAir;

	protected bool m_CurrentIsLanding;

	protected virtual float m_HeightDiff => 0f;

	protected virtual float m_RollDuration => 0f;

	protected virtual float m_RollPause => 0f;

	protected override float m_Duration => 0f;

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
