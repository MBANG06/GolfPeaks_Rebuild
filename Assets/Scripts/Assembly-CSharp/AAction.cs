public abstract class AAction
{
	protected bool m_Started;

	protected float m_Timer;

	protected float m_Ratio;

	protected virtual float m_Duration => 0f;

	public bool Update()
	{
		return false;
	}

	public virtual void HandleStart()
	{
	}

	public virtual void HandleUpdate()
	{
	}

	public virtual void HandleFinished()
	{
	}
}
