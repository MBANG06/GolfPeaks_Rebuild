using System.Collections.Generic;
using UnityEngine;

namespace LSTools
{
	public class AComponentPool : CachedMonoBehaviour
	{
		[SerializeField]
		private APoolable m_Template;

		[SerializeField]
		private int m_InitialCount;

		[SerializeField]
		[Tooltip("If true, spawned objects will not be parented to any objects and will return to pool on despawn")]
		private bool m_SpawnAtRootLevel;

		private HashSet<APoolable> m_ActiveObjects;

		private Stack<APoolable> m_InactiveObjects;

		public const int DEFAULT_INITIAL_COUNT = 4;

		public APoolable Template => null;

		public bool IsInitialized { get; private set; }

		public void Initialize(APoolable template, int initialCount = 4, bool spawnAtRootLevel = false)
		{
		}

		public void Initialize()
		{
		}

		public void Uninitialize()
		{
		}

		public APoolable Spawn()
		{
			return null;
		}

		public void Despawn(APoolable obj)
		{
		}

		public void ForceDespawnAll()
		{
		}

		private void Create()
		{
		}
	}
}
