using UnityEngine;

namespace LSTools
{
	public abstract class ATimeoutPoolable : APoolable
	{
		[SerializeField]
		protected float m_TimeoutDelay= 3f;

		protected float m_TimeoutTimer { get; private set; }

		protected override void HandleSpawn()
		{
			m_TimeoutTimer = 0f;
		}

		protected override void HandleUpdate()
		{
			UpdateTimeoutTimer();
		}

		private void UpdateTimeoutTimer()
		{
			float num = m_TimeoutTimer;
			if (m_TimeoutTimer > m_TimeoutDelay)
			{
				Despawn();
				num = m_TimeoutTimer;
			}
			float deltaTime = Time.deltaTime;
			float num2 = num + deltaTime;
			m_TimeoutTimer = num2;
		}
	}
}
