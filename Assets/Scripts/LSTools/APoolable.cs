using UnityEngine;

namespace LSTools
{
	public abstract class APoolable : CachedMonoBehaviour
	{
		private AComponentPool m_ParentPool;

		public bool IsSpawned { get; private set; }

		public void Create(AComponentPool pool)
		{
			m_ParentPool = pool;
			HandleCreation();
		}

		protected virtual void HandleCreation()
		{
		}

		public void Spawn()
		{
			HandleSpawn();
			IsSpawned = true;
		}

		protected virtual void HandleSpawn()
		{
		}

		public void PoolDespawn()
		{
			HandleDespawn();
			IsSpawned = false;
		}

		public void Despawn()
		{
			m_ParentPool.Despawn(this);
		}

		protected virtual void HandleDespawn()
		{
		}

		private void Update()
		{
			if (IsSpawned)
			{
				HandleUpdate();
			}
		}

		protected virtual void HandleUpdate()
		{
		}
	}
}
