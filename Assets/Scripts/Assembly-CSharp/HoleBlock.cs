using UnityEngine;
using LSTools;
public class HoleBlock : ABlock
{
	[SerializeField]
	private ParticleSystem m_HoleParticles;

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
		if (ball.Air < 1)
		{
			ball.Air = 0;
			ball.Roll = 0;
			ball.PrevLogicBlock = ball.CurrentLogicBlock;
			ball.CurrentLogicBlock = ball.StartMoveBlock;
			ball.AddAction(new HoleResetMoveAction(this, ball));
		}
		else
		{
			ball.AddAction(new SetBallShadowVisibilityActon(ball, set: false));
			base.HandleEnter(ball);
		}
	}

	protected override void HandleExit(Ball ball)
	{
		base.HandleExit(ball);
		ball.AddAction(new SetBallShadowVisibilityActon(ball, set: true));
	}

	public override bool CheckElevationDifference(ABlock block, EDirection direction)
	{
		return true;
	}

	public void PlayHoleParticles()
	{
		if (m_HoleParticles != null)
		{
			m_HoleParticles.Play();
		}
	}
}
