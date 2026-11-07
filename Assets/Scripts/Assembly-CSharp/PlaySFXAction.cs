public class PlaySFXAction : AAction
{
	private ESFXType m_Type;

	public PlaySFXAction(ESFXType type)
	{
		m_Type = type;
	}

	public override void HandleStart()
	{
		GolfManager.PlaySFX(m_Type);
	}
}
