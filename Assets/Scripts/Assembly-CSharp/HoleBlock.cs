using UnityEngine;

public class HoleBlock : ABlock
{
	[SerializeField]
	private ParticleSystem m_HoleParticles;

	public override bool CanBeSafe => false;

	public override bool IsHole => false;

	protected override void HandleEnter(Ball ball)
	{
	}

	protected override void HandleExit(Ball ball)
	{
	}

	public override bool CheckElevationDifference(ABlock block, EDirection direction)
	{
		return false;
	}

	public void PlayHoleParticles()
	{
	}
}
