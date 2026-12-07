using System;using UnityEngine;public class SmallBounceMoveAction : AMoveAction
{
	private const float BOUNCE_HEIGHT = 0.3f;

	protected override float m_Duration => 0.35f;

	public SmallBounceMoveAction(ABlock block, Ball ball)
		: base(block, ball)
	{
		m_FromRoot = block.GetBallRootMidPosition();
		m_ToRoot = new Vector3(m_FromRoot.x, m_FromRoot.y + BOUNCE_HEIGHT, m_FromRoot.z);
		m_ElevationRange = Vector2.zero;
	}

	public override void HandleUpdate()
	{
		UpdateBallPosition(Mathf.Sin(m_Ratio * Mathf.PI));
	}

	public override void HandleFinished()
	{
		m_Ball.SetVisualPosition(m_FromRoot, 0f);
	}
}
