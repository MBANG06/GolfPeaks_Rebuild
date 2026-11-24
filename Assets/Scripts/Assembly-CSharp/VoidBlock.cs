using UnityEngine;

public class VoidBlock : ABlock
{
	[SerializeField]
	private ParticleSystem m_VoidParticles;

	public override bool CanBeSafe 	{
		get
		{
			return false;
		}
	}

	public override bool IsHole 	{
		get
		{
			return true;
		}
	}

	protected override void HandleEnter(Ball ball)
	{
		ball.AddAction(new SetBallShadowVisibilityActon(ball, set: false));
		ball.AbsorbMove();
		ball.CurrentLogicBlock = ball.StartMoveBlock;
		ball.AddAction(new VoidResetMoveAction(this, ball));
	}

	public override bool CheckElevationDifference(ABlock block, EDirection direction)
	{
		return true;
	}

	public void PlayVoidParticles()
	{
		if (m_VoidParticles != null)
		{
			m_VoidParticles.Play();
		}
	}
}
