public class PauseAction : AAction
{
	private float m_PauseDuration;

	protected override float m_Duration => 0f;

	public PauseAction(float duration)
	{
	}
}
