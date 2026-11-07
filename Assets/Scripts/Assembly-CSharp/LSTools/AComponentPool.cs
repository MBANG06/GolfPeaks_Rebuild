using System.Collections.Generic;
using UnityEngine;
using System;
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

		public APoolable Template 		{
			get
			{
				return m_Template;
			}
		}

		public bool IsInitialized { get; private set; }

		public void Initialize(APoolable template, int initialCount = 4, bool spawnAtRootLevel = false)
		{
			m_Template = template;
			Transform transform = template.Transform;
			Transform parent = Transform;
			transform.SetParent(parent);
			m_SpawnAtRootLevel = spawnAtRootLevel;
			Initialize();
		}

		public void Initialize()
		{
		}

		public void Uninitialize()
		{
			ForceDespawnAll();
			IsInitialized = false;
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
