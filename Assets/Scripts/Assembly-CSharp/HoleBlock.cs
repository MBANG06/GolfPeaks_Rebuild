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
	}

	protected override void HandleExit(Ball ball)
	{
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
