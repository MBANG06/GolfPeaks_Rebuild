using UnityEngine;

namespace LSTools
{
	public abstract class ATimeoutPoolable : APoolable
	{
		[SerializeField]
		protected float m_TimeoutDelay;

		protected float m_TimeoutTimer { get; private set; }

		protected override void HandleSpawn()
		{
		}

		protected override void HandleUpdate()
		{
		}

		private void UpdateTimeoutTimer()
		{
		}
	}
}
