using UnityEngine;

public abstract class AAction
{
	protected bool m_Started;

	protected float m_Timer;

	protected float m_Ratio;

	protected virtual float m_Duration => 0f;

	public bool Update()
	{
		if (!m_Started)
		{
			HandleStart();
			m_Started = true;
		}
		float duration = m_Duration;
		m_Ratio = m_Timer / duration;
		if (m_Timer >= duration)
		{
			m_Ratio = 1f;
			HandleFinished();
			return true;
		}
		HandleUpdate();
		m_Timer += Time.deltaTime;
		m_Timer = Mathf.Clamp(m_Timer, 0f, duration);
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
