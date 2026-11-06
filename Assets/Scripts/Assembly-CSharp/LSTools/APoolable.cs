namespace LSTools
{
	public abstract class APoolable : CachedMonoBehaviour
	{
		private AComponentPool m_ParentPool;

		public bool IsSpawned { get; private set; }

		public void Create(AComponentPool pool)
		{
		}

		protected virtual void HandleCreation()
		{
		}

		public void Spawn()
		{
		}

		protected virtual void HandleSpawn()
		{
		}

		public void PoolDespawn()
		{
		}

		public void Despawn()
		{
		}

		protected virtual void HandleDespawn()
		{
		}

		private void Update()
		{
		}

		protected virtual void HandleUpdate()
		{
		}
	}
}
