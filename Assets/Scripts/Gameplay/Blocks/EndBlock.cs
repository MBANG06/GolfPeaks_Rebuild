using UnityEngine;
using LSTools;
public class EndBlock : ABlock
{
	[SerializeField]
	private Animator m_Animator;

	[SerializeField]
	private ParticleSystem m_ConfettiParticles;

	private const string HIDE_PARAM = "Hide";

	public override bool CanBeSafe 	{
		get
		{
			return false;
		}
	}

	protected override void HandleEnter(Ball ball)
	{
		if (ball.Air < 1 && (ball.InAir || ball.Roll < 1))
		{
			EnterMoveAction enterMoveAction = new EnterMoveAction(this, ball);
			enterMoveAction.m_SlowDownMovement = false;
			enterMoveAction.m_ToRoot.y += -0.2f;
			ball.AddAction(enterMoveAction);
			ball.Air = 0;
			ball.Roll = 0;
			ball.AddAction(new CompleteLevelAction(this, ball));
			return;
		}
		base.HandleEnter(ball);
		if (ball.Air == 0)
		{
			ball.AddAction(new PlaySFXAction(ESFXType.BallRollover));
		}
	}

	protected override void HandleReset()
	{
		base.HandleReset();
		if (m_Animator != null && m_Animator.isInitialized)
		{
			m_Animator.Rebind();
		}
		if (m_ConfettiParticles != null && m_ConfettiParticles.isPlaying)
		{
			m_ConfettiParticles.Stop();
			m_ConfettiParticles.Clear();
		}
		GolfManager.StopSFX(ESFXType.EndEnter);
		GolfManager.StopSFX(ESFXType.EndConfetti);
		GolfManager.StopSFX(ESFXType.CameraOutro);
	}

	public void HideFlag()
	{
		if (m_Animator != null)
		{
			m_Animator.SetTrigger(HIDE_PARAM);
		}
	}

	public void PlayConfetti()
	{
		if (m_ConfettiParticles != null)
		{
			m_ConfettiParticles.Play();
			GolfManager.PlaySFX(ESFXType.EndConfetti);
			GolfManager.PlaySFX(ESFXType.CameraOutro);
		}
	}
}
