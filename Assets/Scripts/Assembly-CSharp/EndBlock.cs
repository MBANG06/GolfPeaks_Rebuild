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
	}

	public void HideFlag()
	{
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
