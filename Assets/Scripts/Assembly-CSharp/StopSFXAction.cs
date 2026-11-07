public class StopSFXAction : AAction
{
	private ESFXType m_Type;

	public StopSFXAction(ESFXType type)
	{
		m_Type = type;
	}

	public override void HandleStart()
	{
		GolfManager.StopSFX(m_Type);
	}
}
