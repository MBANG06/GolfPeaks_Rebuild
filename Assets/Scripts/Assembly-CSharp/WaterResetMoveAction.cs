public class WaterResetMoveAction : AResetMoveAction
{
	private WaterBlock m_WaterBlock;

	private const float PARTICLE_DELAY = 0f;

	private bool m_BallSubmerged;

	protected override float m_HeightDiff => 0f;

	protected override float m_RollDuration => 0f;

	public WaterResetMoveAction(ABlock block, Ball ball)
		: base(null, null)
	{
	}

	public override void HandleStart()
	{
	}

	public override void HandleUpdate()
	{
	}

	public override void HandleFinished()
	{
	}
}
