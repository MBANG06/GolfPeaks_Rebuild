using UnityEngine;

public class VoidBlock : ABlock
{
	[SerializeField]
	private ParticleSystem m_VoidParticles;

	public override bool CanBeSafe => false;

	public override bool IsHole => false;

	protected override void HandleEnter(Ball ball)
	{
	}

	public override bool CheckElevationDifference(ABlock block, EDirection direction)
	{
		return false;
	}

	public void PlayVoidParticles()
	{
	}
}
