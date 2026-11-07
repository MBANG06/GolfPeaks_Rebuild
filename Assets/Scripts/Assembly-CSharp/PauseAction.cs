public class PauseAction : AAction
{
	private float m_PauseDuration= 0.1f;

	protected override float m_Duration 	{
		get
		{
			return m_PauseDuration;
		}
	}

	public PauseAction(float duration)
	{
		m_PauseDuration = duration;
	}
}
