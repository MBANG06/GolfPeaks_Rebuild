using UnityEngine;

public class EndBlock : ABlock
{
	[SerializeField]
	private Animator m_Animator;

	[SerializeField]
	private ParticleSystem m_ConfettiParticles;

	private const string HIDE_PARAM = "Hide";

	public override bool CanBeSafe => false;

	protected override void HandleEnter(Ball ball)
	{
	}

	public void HideFlag()
	{
	}

	public void PlayConfetti()
	{
	}
}
